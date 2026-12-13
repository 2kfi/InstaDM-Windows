using InstaDM.Core.Instagram;

namespace InstaDM.Core.Tests;

[TestClass]
public sealed class SmokeTests
{
    [TestMethod]
    public void InstagramApiClient_UsesOfficialVersionedMetaHost()
    {
        Assert.AreEqual("v27.0", InstagramMessagingClient.ApiVersion);
        Assert.AreEqual("https://graph.instagram.com/", InstagramMessagingClient.ApiBaseAddress);
    }
}
