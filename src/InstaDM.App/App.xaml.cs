using InstaDM.App.Services;
using InstaDM.Core.Instagram;
using InstaDM.Core.Lifecycle;
using InstaDM.Core.Settings;
using Microsoft.UI.Xaml;

namespace InstaDM.App;

public partial class App : Application
{
    private MainWindow? _window;
    private InstagramMessagingClient? _messagingClient;
    private InstagramProfile? _connectedProfile;

    public static new App Current => (App)Application.Current;

    public LocalSettingsStore SettingsStore { get; }
    public LocalSecretStore SecretStore { get; }
    public AppSettings Settings { get; private set; }
    public AppLifecycleCoordinator Lifecycle { get; } = new();

    public InstagramMessagingClient? MessagingClient => _messagingClient;
    public InstagramProfile? ConnectedProfile => _connectedProfile;

    public App()
    {
        InitializeComponent();

        var dataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "InstaDM");
        SettingsStore = new LocalSettingsStore(dataDir);
        SecretStore = new LocalSecretStore(dataDir);
        Settings = SettingsStore.Load();

        try
        {
            var token = SecretStore.Read();
            if (!string.IsNullOrWhiteSpace(token))
            {
                _messagingClient = new InstagramMessagingClient(token);
            }
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or
                                   IOException or UnauthorizedAccessException)
        {
            // A DPAPI blob can become unreadable after a Windows account
            // migration. Drop it and require a fresh user-authorized token.
            SecretStore.Clear();
        }
    }

    public async Task<InstagramProfile> GetInstagramProfileAsync(
        CancellationToken cancellationToken = default)
    {
        if (_messagingClient is null)
        {
            throw new InvalidOperationException("No Instagram account is connected.");
        }

        _connectedProfile ??= await _messagingClient.GetProfileAsync(cancellationToken);
        return _connectedProfile;
    }

    public async Task<InstagramProfile> ConnectInstagramAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        var candidate = new InstagramMessagingClient(accessToken);
        try
        {
            var profile = await candidate.GetProfileAsync(cancellationToken);
            SecretStore.Save(accessToken);
            _messagingClient?.Dispose();
            _messagingClient = candidate;
            _connectedProfile = profile;
            return profile;
        }
        catch
        {
            candidate.Dispose();
            throw;
        }
    }

    public void DisconnectInstagram()
    {
        _messagingClient?.Dispose();
        _messagingClient = null;
        _connectedProfile = null;
        SecretStore.Clear();
    }

    public void ReplaceSettings(AppSettings settings)
    {
        Settings = settings;
        SettingsStore.Save(settings);
    }

    public void Shutdown()
    {
        _messagingClient?.Dispose();
        _messagingClient = null;
        _connectedProfile = null;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new MainWindow(SettingsStore, Lifecycle, Settings);
        _window.Activate();
    }
}
