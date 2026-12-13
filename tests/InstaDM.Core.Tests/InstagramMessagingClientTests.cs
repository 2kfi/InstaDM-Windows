using System.Net;
using System.Text;
using InstaDM.Core.Instagram;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InstaDM.Core.Tests;

[TestClass]
public sealed class InstagramMessagingClientTests
{
    [TestMethod]
    public async Task GetProfile_ParsesInstagramLoginProfile()
    {
        var handler = new StubHandler(_ =>
            JsonResponse("""{"user_id":"17840001","username":"sample_business"}"""));
        using var http = new HttpClient(handler);
        var client = new InstagramMessagingClient("synthetic-token", http);

        var profile = await client.GetProfileAsync();

        Assert.AreEqual("17840001", profile.Id);
        Assert.AreEqual("sample_business", profile.Username);
        Assert.AreEqual("graph.instagram.com", handler.LastRequestUri!.Host);
    }

    [TestMethod]
    public async Task GetConversations_UsesProfessionalMessagingEdgeAndFindsOtherParticipant()
    {
        var handler = new StubHandler(_ => JsonResponse(
            """
            {
              "data": [{
                "id": "conversation-1",
                "updated_time": "2026-12-12T10:30:00+0000",
                "participants": {
                  "data": [
                    {"id":"17840001","username":"sample_business"},
                    {"id":"90001","username":"customer_one"}
                  ]
                }
              }]
            }
            """));
        using var http = new HttpClient(handler);
        var client = new InstagramMessagingClient("synthetic-token", http);

        var conversations = await client.GetConversationsAsync("17840001");

        Assert.AreEqual(1, conversations.Count);
        Assert.AreEqual("conversation-1", conversations[0].Id);
        Assert.AreEqual("90001", conversations[0].ParticipantId);
        Assert.AreEqual("customer_one", conversations[0].Username);
        StringAssert.Contains(handler.LastRequestUri!.AbsolutePath, "/17840001/conversations");
        StringAssert.Contains(handler.LastRequestUri.Query, "platform=instagram");
    }

    [TestMethod]
    public async Task GetMessages_MapsDirectionAndAttachments()
    {
        var handler = new StubHandler(_ => JsonResponse(
            """
            {
              "data": [
                {
                  "id":"m1",
                  "created_time":"2026-12-12T10:00:00+0000",
                  "from":{"id":"90001"},
                  "message":"Hello"
                },
                {
                  "id":"m2",
                  "created_time":"2026-12-12T10:01:00+0000",
                  "from":{"id":"17840001"},
                  "attachments":{"data":[{"type":"image"}]}
                }
              ]
            }
            """));
        using var http = new HttpClient(handler);
        var client = new InstagramMessagingClient("synthetic-token", http);

        var messages = await client.GetMessagesAsync("conversation-1", "17840001");

        Assert.AreEqual(2, messages.Count);
        Assert.IsFalse(messages[0].IsOutgoing);
        Assert.AreEqual("Hello", messages[0].Text);
        Assert.IsTrue(messages[1].IsOutgoing);
        Assert.IsTrue(messages[1].HasAttachments);
        Assert.AreEqual("Attachment", messages[1].DisplayText);
    }

    [TestMethod]
    public async Task SendTextMessage_UsesBearerHeaderAndJsonBodyWithoutTokenInUrl()
    {
        var handler = new StubHandler(_ => JsonResponse("""{"recipient_id":"90001","message_id":"m3"}"""));
        using var http = new HttpClient(handler);
        var client = new InstagramMessagingClient("synthetic-token", http);

        await client.SendTextMessageAsync("17840001", "90001", "  Native inbox  ");

        Assert.AreEqual("Bearer synthetic-token", handler.LastAuthorization);
        Assert.AreEqual("graph.instagram.com", handler.LastRequestUri!.Host);
        Assert.IsFalse(handler.LastRequestUri.Query.Contains("synthetic-token", StringComparison.Ordinal));
        Assert.IsTrue(handler.LastBody!.Contains(""" "text":"Native inbox" """.Trim(), StringComparison.Ordinal));
        Assert.AreEqual(HttpMethod.Post, handler.LastMethod);
    }


    [TestMethod]
    public void Constructor_RejectsNonMetaBaseAddress()
    {
        using var http = new HttpClient { BaseAddress = new Uri("https://example.invalid/") };
        Assert.ThrowsException<ArgumentException>(
            () => new InstagramMessagingClient("synthetic-token", http));
    }

    [TestMethod]
    public void Constructor_RejectsAnEmptyToken()
    {
        Assert.ThrowsException<ArgumentException>(() => new InstagramMessagingClient(" "));
    }

    private static HttpResponseMessage JsonResponse(string json) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };

    private sealed class StubHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        public Uri? LastRequestUri { get; private set; }
        public string? LastAuthorization { get; private set; }
        public string? LastBody { get; private set; }
        public HttpMethod? LastMethod { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            LastRequestUri = request.RequestUri;
            LastAuthorization = request.Headers.Authorization?.ToString();
            LastMethod = request.Method;
            LastBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return responder(request);
        }
    }
}
