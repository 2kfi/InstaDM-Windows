using InstaDM.Core.Lifecycle;
using InstaDM.Core.Settings;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.Graphics;
using Windows.System;
using CoreVirtualKeyStates = Windows.UI.Core.CoreVirtualKeyStates;

namespace InstaDM.App;

/// <summary>
/// Single main window: Messages + Settings. Closing it shuts down owned
/// timers/watchers and ends the process — no tray residual.
/// </summary>
public sealed partial class MainWindow : Window
{
    /// <summary>Win32 VK_OEM_COMMA — not a named <see cref="VirtualKey"/> member.</summary>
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
        AppWindow.Resize(new SizeInt32(1100, 760));
        ApplyMinSize();
        ApplyAppearance(_settings.Appearance);
        RequestsItem.Visibility = _settings.FollowRequestsEnabled
            ? Visibility.Visible
            : Visibility.Collapsed;

        SettingsPane.Bind(_settings);
        SettingsPane.SettingsChanged += OnSettingsChanged;
        SettingsPane.ClearInstagramDataRequested += async (_, _) =>
            await MessagesHost.ClearInstagramDataAsync();
        SettingsPane.ResetSettingsRequested += OnResetSettings;

        // Never register KeyboardAccelerator for OEM comma (VK 0xBC).
        // WinUI crashes in GetResourceStringIdFromVirtualKey for that key
        // (microsoft-ui-xaml#708) — v1.1.0 black title-bar-only window.
        // Ctrl+, is handled in KeyDown instead. F11 is a named VirtualKey.
        if (Content is UIElement root)
        {
            root.KeyDown += OnRootKeyDown;
        }

        var immersiveAccel = new KeyboardAccelerator { Key = VirtualKey.F11 };
        immersiveAccel.Invoked += OnToggleImmersiveAccelerator;
        Content.KeyboardAccelerators.Add(immersiveAccel);

        // SetPresenter before Activate can black-screen / tear down chrome.
        // Apply immersive only after the first Activated.
        Activated += OnFirstActivated;
        Closed += OnClosed;
    }

    private void OnFirstActivated(object sender, Microsoft.UI.Xaml.WindowActivatedEventArgs args)
    {
        if (_windowActivated)
        {
            return;
        }

        _windowActivated = true;
        Activated -= OnFirstActivated;
        ApplyImmersiveChrome(_settings.ImmersiveChrome);
    }

    private void ApplyMinSize()
    {
        // ~800x600 baseline from the macOS app; WinUI OverlappedPresenter.
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.PreferredMinimumWidth = 800;
            presenter.PreferredMinimumHeight = 600;
        }
    }

    private void OnRootKeyDown(object sender, KeyRoutedEventArgs e)
    {
        // Ctrl+, — OEM comma must not use KeyboardAccelerator (WinUI #708).
        var controlDown = InputKeyboardSource
            .GetKeyStateForCurrentThread(VirtualKey.Control)
            .HasFlag(CoreVirtualKeyStates.Down);

        if (controlDown && (int)e.Key == VkOemComma)
        {
            SelectNavTag("settings");
            e.Handled = true;
        }
    }

    private void OnToggleImmersiveAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        _settings.ImmersiveChrome = !_settings.ImmersiveChrome;
        _store.Save(_settings);
        SettingsPane.Bind(_settings);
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

    private void OnNavSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        var tag = (args.SelectedItem as NavigationViewItem)?.Tag as string;
        var showSettings = tag == "settings";
        SettingsPane.Visibility = showSettings ? Visibility.Visible : Visibility.Collapsed;
        MessagesHost.Visibility = showSettings ? Visibility.Collapsed : Visibility.Visible;

        if (tag == "requests" && _settings.FollowRequestsEnabled)
        {
            MessagesHost.NavigateToFollowRequests();
            MessagesHost.Visibility = Visibility.Visible;
            SettingsPane.Visibility = Visibility.Collapsed;
        }
    }

    private async void OnSettingsChanged(object? sender, EventArgs e)
    {
        _store.Save(_settings);
        ApplyAppearance(_settings.Appearance);
        ApplyImmersiveChrome(_settings.ImmersiveChrome);
        RequestsItem.Visibility = _settings.FollowRequestsEnabled
            ? Visibility.Visible
            : Visibility.Collapsed;
        await MessagesHost.ApplyStoryBlockCssAsync(_settings.BlockStoriesInDm);
    }

    private void OnResetSettings(object? sender, EventArgs e)
    {
        _store.ResetToDefaults();
        _settings = _store.Load();
        App.Current.ReplaceSettings(_settings);
        SettingsPane.Bind(_settings);
        ApplyAppearance(_settings.Appearance);
        ApplyImmersiveChrome(_settings.ImmersiveChrome);
        RequestsItem.Visibility = Visibility.Collapsed;
        _ = MessagesHost.ApplyStoryBlockCssAsync(_settings.BlockStoriesInDm);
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

    /// <summary>Fullscreen covers the Windows title bar and taskbar while
    /// focused. Windowed restores the standard overlapped chrome. The OS
    /// taskbar cannot be permanently removed outside fullscreen. Must not
    /// run before the window's first <see cref="Activated"/>.</summary>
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
        // Closing the last window ends the app (no tray).
        Application.Current.Exit();
    }
}
