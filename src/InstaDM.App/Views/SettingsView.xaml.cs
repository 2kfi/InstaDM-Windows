using InstaDM.Core.Settings;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace InstaDM.App.Views;

public sealed partial class SettingsView : UserControl
{
    private AppSettings _settings = new();
    private bool _suppress;
    private bool _isConnected;

    public event EventHandler? SettingsChanged;
    public event EventHandler? ResetSettingsRequested;
    public event Action<string>? ConnectRequested;
    public event EventHandler? DisconnectRequested;

    public SettingsView()
    {
        InitializeComponent();
    }

    public void Bind(AppSettings settings, string? accountStatus)
    {
        _suppress = true;
        _settings = settings;
        SelectTag(appearanceBox, settings.Appearance.ToString());
        immersiveToggle.IsOn = settings.ImmersiveChrome;
        _isConnected = !string.IsNullOrWhiteSpace(accountStatus);
        SetAccountStatus(accountStatus);
        DisconnectButton.IsEnabled = _isConnected;
        _suppress = false;
    }

    public void SetAccountStatus(string? accountStatus)
    {
        if (string.IsNullOrWhiteSpace(accountStatus))
        {
            AccountStatusBar.IsOpen = false;
            return;
        }

        AccountStatusBar.Severity = InfoBarSeverity.Success;
        AccountStatusBar.Title = "Connected";
        AccountStatusBar.Message = accountStatus;
        AccountStatusBar.IsOpen = true;
        _isConnected = true;
        DisconnectButton.IsEnabled = true;
    }

    public void SetConnectionError(string message)
    {
        _isConnected = false;
        AccountStatusBar.Severity = InfoBarSeverity.Error;
        AccountStatusBar.Title = "Could not connect";
        AccountStatusBar.Message = message;
        AccountStatusBar.IsOpen = true;
        DisconnectButton.IsEnabled = false;
    }

    public void SetConnecting(bool connecting)
    {
        ConnectButton.IsEnabled = !connecting;
        DisconnectButton.IsEnabled = !connecting && _isConnected;
    }

    private static void SelectTag(ComboBox box, string tag)
    {
        foreach (var item in box.Items.OfType<ComboBoxItem>())
        {
            if (string.Equals(item.Tag as string, tag, StringComparison.Ordinal))
            {
                box.SelectedItem = item;
                return;
            }
        }
    }

    private void OnAppearanceChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppress || appearanceBox.SelectedItem is not ComboBoxItem item)
        {
            return;
        }

        if (Enum.TryParse<AppearancePreference>(item.Tag as string, out var value))
        {
            _settings.Appearance = value;
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnImmersiveToggled(object sender, RoutedEventArgs e)
    {
        if (_suppress)
        {
            return;
        }

        _settings.ImmersiveChrome = immersiveToggle.IsOn;
        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnConnectClicked(object sender, RoutedEventArgs e)
    {
        var token = AccessTokenBox.Password.Trim();
        AccessTokenBox.Password = string.Empty;
        if (string.IsNullOrWhiteSpace(token))
        {
            AccountStatusBar.Severity = InfoBarSeverity.Warning;
            AccountStatusBar.Title = "Access token required";
            AccountStatusBar.Message = "Paste a Meta-issued Instagram access token.";
            AccountStatusBar.IsOpen = true;
            return;
        }

        AccountStatusBar.IsOpen = false;
        _isConnected = false;
        DisconnectButton.IsEnabled = false;
        ConnectRequested?.Invoke(token);
    }

    private void OnDisconnectClicked(object sender, RoutedEventArgs e)
    {
        _isConnected = false;
        AccountStatusBar.IsOpen = false;
        DisconnectButton.IsEnabled = false;
        DisconnectRequested?.Invoke(this, EventArgs.Empty);
    }

    private async void OnResetSettings(object sender, RoutedEventArgs e)
    {
        var dialog = new ContentDialog
        {
            Title = "Reset app settings?",
            Content = "Restores appearance and window preferences. Your Instagram connection is not changed.",
            PrimaryButtonText = "Reset",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = XamlRoot,
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            ResetSettingsRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
