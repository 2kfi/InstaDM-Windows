using InstaDM.Core.Instagram;
using InstaDM.Core.Lifecycle;
using InstaDM.Core.Settings;
using System.ComponentModel;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.Graphics;
using Windows.System;
using CoreVirtualKeyStates = Windows.UI.Core.CoreVirtualKeyStates;

namespace InstaDM.App;

public sealed partial class MainWindow : Window
{
    private const int VkOemComma = 0xBC;
    private readonly LocalSettingsStore _store;
    private readonly AppLifecycleCoordinator _lifecycle;
    private AppSettings _settings;
    private bool _windowActivated;
    private bool _immersiveApplied;

    public MainWindow(LocalSettingsStore store, AppLifecycleCoordinator lifecycle, AppSettings settings)
    {
        _store = store;
        _lifecycle = lifecycle;
        _settings = settings;

        InitializeComponent();
        AppWindow.Title = "InstaDM";
        AppWindow.Resize(new SizeInt32(1200, 800));
        ApplyMinSize();
        ApplyAppearance(_settings.Appearance);

        SettingsPane.Bind(_settings, App.Current.ConnectedProfile is { } profile
            ? "@" + profile.Username
            : null);
        SettingsPane.SettingsChanged += OnSettingsChanged;
        SettingsPane.ConnectRequested += OnConnectRequested;
        SettingsPane.DisconnectRequested += OnDisconnectRequested;
        SettingsPane.ResetSettingsRequested += OnResetSettings;
        MessagesPane.OpenSettingsRequested += (_, _) => SelectNavTag("settings");

        if (Content is UIElement root)
        {
            root.KeyDown += OnRootKeyDown;
        }

        var immersiveAccel = new KeyboardAccelerator { Key = VirtualKey.F11 };
        immersiveAccel.Invoked += OnToggleImmersiveAccelerator;
        Content.KeyboardAccelerators.Add(immersiveAccel);

        Activated += OnFirstActivated;
        Closed += OnClosed;
    }

    private async void OnFirstActivated(object sender, WindowActivatedEventArgs args)
    {
        if (_windowActivated)
        {
            return;
        }

        _windowActivated = true;
        Activated -= OnFirstActivated;
        ApplyImmersiveChrome(_settings.ImmersiveChrome);
        await MessagesPane.RefreshAsync();
        if (App.Current.ConnectedProfile is { } profile)
        {
            SettingsPane.SetAccountStatus("@" + profile.Username);
        }
    }

    private void ApplyMinSize()
    {
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.PreferredMinimumWidth = 900;
            presenter.PreferredMinimumHeight = 620;
        }
    }

    private void OnRootKeyDown(object sender, KeyRoutedEventArgs e)
    {
        var controlDown = InputKeyboardSource
            .GetKeyStateForCurrentThread(VirtualKey.Control)
            .HasFlag(CoreVirtualKeyStates.Down);

        if (controlDown && (int)e.Key == VkOemComma)
        {
            SelectNavTag("settings");
            e.Handled = true;
        }
    }

    private void OnToggleImmersiveAccelerator(
        KeyboardAccelerator sender,
        KeyboardAcceleratorInvokedEventArgs args)
    {
        _settings.ImmersiveChrome = !_settings.ImmersiveChrome;
        _store.Save(_settings);
        SettingsPane.Bind(_settings, App.Current.ConnectedProfile is { } profile
            ? "@" + profile.Username
            : null);
        ApplyImmersiveChrome(_settings.ImmersiveChrome);
        args.Handled = true;
    }

    private void SelectNavTag(string tag)
    {
        foreach (var item in Nav.MenuItems.OfType<NavigationViewItem>())
        {
            if (string.Equals(item.Tag as string, tag, StringComparison.Ordinal))
            {
                Nav.SelectedItem = item;
                return;
            }
        }
    }

    private void OnNavSelectionChanged(
        NavigationView sender,
        NavigationViewSelectionChangedEventArgs args)
    {
        var tag = (args.SelectedItem as NavigationViewItem)?.Tag as string;
        var showSettings = tag == "settings";
        SettingsPane.Visibility = showSettings ? Visibility.Visible : Visibility.Collapsed;
        MessagesPane.Visibility = showSettings ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnSettingsChanged(object? sender, EventArgs e)
    {
        _store.Save(_settings);
        ApplyAppearance(_settings.Appearance);
        ApplyImmersiveChrome(_settings.ImmersiveChrome);
    }

    private async void OnConnectRequested(string token)
    {
        SettingsPane.SetConnecting(true);
        try
        {
            var profile = await App.Current.ConnectInstagramAsync(token);
            SettingsPane.SetAccountStatus("@" + profile.Username);
            SelectNavTag("inbox");
            await MessagesPane.RefreshAsync();
        }
        catch (Exception ex) when (ex is InstagramApiException or
                                   HttpRequestException or InvalidDataException or
                                   System.Security.Cryptography.CryptographicException or
                                   Win32Exception or IOException or UnauthorizedAccessException)
        {
            SettingsPane.SetConnectionError(ex.Message);
        }
        finally
        {
            SettingsPane.SetConnecting(false);
        }
    }

    private async void OnDisconnectRequested(object? sender, EventArgs e)
    {
        App.Current.DisconnectInstagram();
        SettingsPane.Bind(_settings, null);
        await MessagesPane.RefreshAsync();
    }

    private void OnResetSettings(object? sender, EventArgs e)
    {
        _store.ResetToDefaults();
        _settings = _store.Load();
        App.Current.ReplaceSettings(_settings);
        SettingsPane.Bind(_settings, App.Current.ConnectedProfile is { } profile
            ? "@" + profile.Username
            : null);
        ApplyAppearance(_settings.Appearance);
        ApplyImmersiveChrome(_settings.ImmersiveChrome);
    }

    private void ApplyAppearance(AppearancePreference preference)
    {
        if (Content is FrameworkElement root)
        {
            root.RequestedTheme = preference switch
            {
                AppearancePreference.Light => ElementTheme.Light,
                AppearancePreference.Dark => ElementTheme.Dark,
                _ => ElementTheme.Default,
            };
        }
    }

    private void ApplyImmersiveChrome(bool immersive)
    {
        if (!_windowActivated)
        {
            return;
        }

        var want = immersive
            ? AppWindowPresenterKind.FullScreen
            : AppWindowPresenterKind.Overlapped;
        if (_immersiveApplied && AppWindow.Presenter.Kind == want)
        {
            return;
        }

        AppWindow.SetPresenter(want);
        _immersiveApplied = true;
        if (!immersive)
        {
            ApplyMinSize();
        }
    }

    private void OnClosed(object sender, WindowEventArgs args)
    {
        _lifecycle.Shutdown();
        App.Current.Shutdown();
        Application.Current.Exit();
    }
}
