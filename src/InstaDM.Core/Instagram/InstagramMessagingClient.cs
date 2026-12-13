using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace InstaDM.Core.Instagram;

/// <summary>
/// Thin client for Meta's official Instagram API with Instagram Login.
/// It intentionally supports professional accounts only and never sends
/// tokens in query strings or writes response data to logs or disk.
/// </summary>
public sealed class InstagramMessagingClient : IDisposable
{
    public const string ApiVersion = "v27.0";
    public const string ApiBaseAddress = "https://graph.instagram.com/";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;

    public InstagramMessagingClient(string accessToken, HttpClient? httpClient = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

        _ownsHttpClient = httpClient is null;
        _httpClient = httpClient ?? new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            UseProxy = false,
        })
        {
            Timeout = TimeSpan.FromSeconds(30),
        };

        var expectedBase = new Uri(ApiBaseAddress + ApiVersion + "/");
        if (_httpClient.BaseAddress is not null && _httpClient.BaseAddress != expectedBase)
        {
            throw new ArgumentException(
                "The Instagram API client must use the fixed Meta API base address.",
                nameof(httpClient));
        }

        _httpClient.BaseAddress ??= expectedBase;
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<InstagramProfile> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        using var document = await GetDocumentAsync(
            "me?fields=user_id,username", cancellationToken).ConfigureAwait(false);

        var root = document.RootElement;
        var id = ReadString(root, "user_id") ?? ReadString(root, "id");
        var username = ReadString(root, "username");

        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(username))
        {
            throw new InvalidDataException("Meta returned an incomplete Instagram profile.");
        }

        return new InstagramProfile(id, username);
    }

    public async Task<IReadOnlyList<InstagramConversation>> GetConversationsAsync(
        string instagramUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instagramUserId);
        var path = $"{Escape(instagramUserId)}/conversations" +
                   "?platform=instagram&fields=id,participants,updated_time&limit=50";

        using var document = await GetDocumentAsync(path, cancellationToken).ConfigureAwait(false);
        var result = new List<InstagramConversation>();

        foreach (var item in ReadData(document.RootElement))
        {
            var id = ReadString(item, "id");
            if (string.IsNullOrWhiteSpace(id))
            {
                continue;
            }

            var (participantId, username) = ReadOtherParticipant(item, instagramUserId);
            result.Add(new InstagramConversation(
                id,
                participantId,
                username,
                ReadDateTime(item, "updated_time")));
        }

        return result;
    }

    public async Task<IReadOnlyList<InstagramMessage>> GetMessagesAsync(
        string conversationId,
        string instagramUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(conversationId);
        ArgumentException.ThrowIfNullOrWhiteSpace(instagramUserId);

        var path = $"{Escape(conversationId)}/messages" +
                   "?fields=id,created_time,from,to,message,attachments&limit=50";

        using var document = await GetDocumentAsync(path, cancellationToken).ConfigureAwait(false);
        var result = new List<InstagramMessage>();

        foreach (var item in ReadData(document.RootElement))
        {
            var id = ReadString(item, "id") ?? string.Empty;
            var text = ReadString(item, "message") ?? string.Empty;
            var senderId = ReadNestedString(item, "from", "id") ?? string.Empty;
            var hasAttachments = HasData(item, "attachments");

            result.Add(new InstagramMessage(
                id,
                text,
                string.Equals(senderId, instagramUserId, StringComparison.Ordinal),
                hasAttachments,
                ReadDateTime(item, "created_time")));
        }

        // The API returns oldest-first inconsistently across edge versions;
        // order explicitly for a stable native timeline.
        result.Sort(static (left, right) => left.CreatedAt.CompareTo(right.CreatedAt));
        return result;
    }

    public async Task SendTextMessageAsync(
        string instagramUserId,
        string recipientId,
        string message,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instagramUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(recipientId);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        var payload = JsonSerializer.Serialize(new
        {
            recipient = new { id = recipientId },
            message = new { text = message.Trim() },
        }, JsonOptions);

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"{Escape(instagramUserId)}/messages")
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json"),
        };

        using var response = await _httpClient.SendAsync(
            request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);
    }

    private async Task<JsonDocument> GetDocumentAsync(
        string relativePath,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, relativePath);
        using var response = await _httpClient.SendAsync(
            request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken)
            .ConfigureAwait(false);
        return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    private static Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (response.IsSuccessStatusCode)
        {
            return Task.CompletedTask;
        }

        // Do not surface or log arbitrary response bodies. Meta error bodies
        // can contain account-specific information; the UI gets status only.
        throw new InstagramApiException(
            $"Instagram API request failed (HTTP {(int)response.StatusCode}).",
            response.StatusCode);
    }

    private static IEnumerable<JsonElement> ReadData(JsonElement root)
    {
        if (root.ValueKind == JsonValueKind.Object &&
            root.TryGetProperty("data", out var data) &&
            data.ValueKind == JsonValueKind.Array)
        {
            return data.EnumerateArray().ToArray();
        }

        return [];
    }

    private static (string ParticipantId, string Username) ReadOtherParticipant(
        JsonElement conversation,
        string ownUserId)
    {
        if (conversation.ValueKind != JsonValueKind.Object ||
            !conversation.TryGetProperty("participants", out var participants) ||
            participants.ValueKind != JsonValueKind.Object ||
            !participants.TryGetProperty("data", out var data) ||
            data.ValueKind != JsonValueKind.Array)
        {
            return (string.Empty, "Instagram user");
        }

        foreach (var participant in data.EnumerateArray())
        {
            var id = ReadString(participant, "id") ?? string.Empty;
            if (string.Equals(id, ownUserId, StringComparison.Ordinal))
            {
                continue;
            }

            var username = ReadString(participant, "username");
            return (id, string.IsNullOrWhiteSpace(username) ? "Instagram user" : username);
        }

        return (string.Empty, "Instagram user");
    }

    private static bool HasData(JsonElement item, string propertyName) =>
        item.ValueKind == JsonValueKind.Object &&
        item.TryGetProperty(propertyName, out var value) &&
        value.ValueKind == JsonValueKind.Object &&
        value.TryGetProperty("data", out var data) &&
        data.ValueKind == JsonValueKind.Array &&
        data.GetArrayLength() > 0;

    private static string? ReadNestedString(JsonElement item, string parent, string child)
    {
        return item.ValueKind == JsonValueKind.Object &&
               item.TryGetProperty(parent, out var nested)
            ? ReadString(nested, child)
            : null;
    }

    private static string? ReadString(JsonElement item, string propertyName)
    {
        if (item.ValueKind != JsonValueKind.Object ||
            !item.TryGetProperty(propertyName, out var value))
        {
            return null;
        }

        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number => value.GetRawText(),
            _ => null,
        };
    }

    private static DateTimeOffset ReadDateTime(JsonElement item, string propertyName)
    {
        var raw = ReadString(item, propertyName);
        return DateTimeOffset.TryParse(
            raw,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out var value)
            ? value
            : default;
    }

    private static string Escape(string value) => Uri.EscapeDataString(value);

    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _httpClient.Dispose();
        }
    }
}
