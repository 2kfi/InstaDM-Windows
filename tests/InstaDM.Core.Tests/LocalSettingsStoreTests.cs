using InstaDM.Core.Settings;

namespace InstaDM.Core.Tests;

[TestClass]
public sealed class LocalSettingsStoreTests
{
    private static string TempDir()
    {
        var dir = Path.Combine(Path.GetTempPath(), "instadm-settings-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    [TestMethod]
    public void Load_MissingFile_ReturnsDefaults()
    {
        var store = new LocalSettingsStore(TempDir());
        var settings = store.Load();

        Assert.AreEqual(AppearancePreference.System, settings.Appearance);
        Assert.IsFalse(settings.ImmersiveChrome);
    }

    [TestMethod]
    public void Save_ThenLoad_RoundTrips()
    {
        var store = new LocalSettingsStore(TempDir());
        store.Save(new AppSettings
        {
            Appearance = AppearancePreference.Dark,
            ImmersiveChrome = true,
        });

        var loaded = store.Load();
        Assert.AreEqual(AppearancePreference.Dark, loaded.Appearance);
        Assert.IsTrue(loaded.ImmersiveChrome);
    }

    [TestMethod]
    public void Normalize_ClampsUnknownAppearance()
    {
        var settings = new AppSettings { Appearance = (AppearancePreference)999 };
        settings.Normalize();
        Assert.AreEqual(AppearancePreference.System, settings.Appearance);
    }

    [TestMethod]
    public void ResetToDefaults_RemovesFile()
    {
        var store = new LocalSettingsStore(TempDir());
        store.Save(new AppSettings { Appearance = AppearancePreference.Light });
        Assert.IsTrue(File.Exists(store.FilePath));

        store.ResetToDefaults();

        Assert.IsFalse(File.Exists(store.FilePath));
        Assert.AreEqual(AppearancePreference.System, store.Load().Appearance);
    }

    [TestMethod]
    public void File_ContainsNoSecretOrAccountDataFieldNames()
    {
        var store = new LocalSettingsStore(TempDir());
        store.Save(new AppSettings());
        var json = File.ReadAllText(store.FilePath).ToLowerInvariant();

        foreach (var banned in new[] { "sessionid", "cookie", "password", "token", "csrf", "message", "username" })
        {
            Assert.IsFalse(json.Contains(banned), banned);
        }
    }
}

[TestClass]
public sealed class AppLifecycleCoordinatorTests
{
    private sealed class Flag : IDisposable
    {
        public bool Disposed;
        public void Dispose() => Disposed = true;
    }

    [TestMethod]
    public void Shutdown_DisposesOwnedResources_Idempotent()
    {
        var life = new InstaDM.Core.Lifecycle.AppLifecycleCoordinator();
        var a = new Flag();
        var b = new Flag();
        life.Own(a);
        life.Own(b);
        life.Shutdown();
        life.Shutdown();
        Assert.IsTrue(a.Disposed);
        Assert.IsTrue(b.Disposed);
        Assert.IsTrue(life.IsShuttingDown);
    }

    [TestMethod]
    public void Own_AfterShutdown_DisposesImmediately()
    {
        var life = new InstaDM.Core.Lifecycle.AppLifecycleCoordinator();
        life.Shutdown();
        var flag = new Flag();
        life.Own(flag);
        Assert.IsTrue(flag.Disposed);
    }
}
