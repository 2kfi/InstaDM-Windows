using System.Collections.ObjectModel;
using InstaDM.Core.Instagram;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.System;
using Windows.UI;

namespace InstaDM.App.Views;

public sealed partial class MessagesView : UserControl
{
    private readonly ObservableCollection<InstagramConversation> _visibleConversations = [];
    private List<InstagramConversation> _allConversations = [];
    private InstagramConversation? _selectedConversation;
    private bool _refreshing;

    public event EventHandler? OpenSettingsRequested;

    public MessagesView()
    {
        InitializeComponent();
        ConversationList.ItemsSource = _visibleConversations;
    }

    public async Task RefreshAsync()
    {
        var app = App.Current;
        var client = app.MessagingClient;
        if (client is null)
        {
            ShowDisconnected();
            return;
        }

        if (_refreshing)
        {
            return;
        }

        _refreshing = true;
        LoadingIndicator.IsActive = true;
        StatusBar.IsOpen = false;

        try
        {
            var profile = await app.GetInstagramProfileAsync();
            AccountNameText.Text = "@" + profile.Username;
            InboxPanel.Visibility = Visibility.Visible;
            DisconnectedPanel.Visibility = Visibility.Collapsed;

            var previousId = _selectedConversation?.Id;
            var conversations = await client.GetConversationsAsync(profile.Id);
            _allConversations = conversations.ToList();
            ApplyConversationFilter();

            if (!string.IsNullOrEmpty(previousId))
            {
                var replacement = _allConversations.FirstOrDefault(c => c.Id == previousId);
                if (replacement is not null)
                {
                    _selectedConversation = replacement;
                    ConversationList.SelectedItem = replacement;
                    await LoadSelectedMessagesAsync(profile.Id);
                }
                else
                {
                    ClearSelectedConversation();
                }
            }
        }
        catch (InstagramApiException ex)
        {
            ShowError(ex.Message);
        }
        catch (HttpRequestException)
        {
            ShowError("Could not reach Meta. Check your connection and try again.");
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or
                                   System.Security.Cryptography.CryptographicException)
        {
            ShowError("The saved account connection could not be read. Reconnect it in Settings.");
        }
        finally
        {
            LoadingIndicator.IsActive = false;
            _refreshing = false;
        }
    }

    private void ShowDisconnected()
    {
        InboxPanel.Visibility = Visibility.Collapsed;
        DisconnectedPanel.Visibility = Visibility.Visible;
        ClearSelectedConversation();
    }

    private void ApplyConversationFilter()
    {
        var query = SearchBox.Text?.Trim();
        _visibleConversations.Clear();

        foreach (var conversation in _allConversations)
        {
            if (string.IsNullOrEmpty(query) ||
                conversation.Username.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                _visibleConversations.Add(conversation);
            }
        }
    }

    private async void OnConversationSelected(object sender, SelectionChangedEventArgs e)
    {
        if (ConversationList.SelectedItem is not InstagramConversation conversation)
        {
            return;
        }

        _selectedConversation = conversation;
        ConversationTitle.Text = "@" + conversation.Username;
        NoConversationPanel.Visibility = Visibility.Collapsed;
        ConversationPanel.Visibility = Visibility.Visible;

        try
        {
            var profile = App.Current.ConnectedProfile ??
                          await App.Current.GetInstagramProfileAsync();
            await LoadSelectedMessagesAsync(profile.Id);
        }
        catch (InstagramApiException ex)
        {
            ShowError(ex.Message);
        }
        catch (HttpRequestException)
        {
            ShowError("Could not load the connected account. Check your connection.");
        }
    }

    private async Task LoadSelectedMessagesAsync(string profileId)
    {
        var conversation = _selectedConversation;
        var client = App.Current.MessagingClient;

        if (conversation is null || client is null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(conversation.ParticipantId))
        {
            ShowError("Meta did not return a recipient ID for this conversation.");
            return;
        }

        try
        {
            var messages = await client.GetMessagesAsync(conversation.Id, profileId);
            MessageList.ItemsSource = messages.Select(message => new MessageBubbleViewModel(message)).ToList();
            MessageScroll.ChangeView(null, MessageScroll.ScrollableHeight, null, true);
            StatusBar.IsOpen = false;
        }
        catch (InstagramApiException ex)
        {
            ShowError(ex.Message);
        }
        catch (HttpRequestException)
        {
            ShowError("Could not load messages. Check your connection and try again.");
        }
    }

    private async void OnRefreshClicked(object sender, RoutedEventArgs e) =>
        await RefreshAsync();

    private async void OnReloadMessagesClicked(object sender, RoutedEventArgs e)
    {
        try
        {
            var profile = App.Current.ConnectedProfile ??
                          await App.Current.GetInstagramProfileAsync();
            await LoadSelectedMessagesAsync(profile.Id);
        }
        catch (InstagramApiException ex)
        {
            ShowError(ex.Message);
        }
        catch (HttpRequestException)
        {
            ShowError("Could not load messages. Check your connection.");
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e) =>
        ApplyConversationFilter();

    private async void OnSendClicked(object sender, RoutedEventArgs e) =>
        await SendMessageAsync();

    private async void OnMessageInputKeyDown(object sender, KeyRoutedEventArgs e)
    {
        var shiftDown = Microsoft.UI.Input.InputKeyboardSource
            .GetKeyStateForCurrentThread(VirtualKey.Shift)
            .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
        if (e.Key == VirtualKey.Enter && !shiftDown)
        {
            e.Handled = true;
            await SendMessageAsync();
        }
    }

    private async Task SendMessageAsync()
    {
        var conversation = _selectedConversation;
        var text = MessageInput.Text?.Trim();
        var client = App.Current.MessagingClient;
        var profile = App.Current.ConnectedProfile;

        if (conversation is null || client is null || profile is null ||
            string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(conversation.ParticipantId))
        {
            ShowError("Meta did not return a recipient ID for this conversation.");
            return;
        }

        try
        {
            await client.SendTextMessageAsync(profile.Id, conversation.ParticipantId, text);
            MessageInput.Text = string.Empty;
            await LoadSelectedMessagesAsync(profile.Id);
        }
        catch (InstagramApiException ex)
        {
            ShowError(ex.Message);
        }
        catch (HttpRequestException)
        {
            ShowError("The message could not be sent. Check your connection and try again.");
        }
    }

    private void ClearSelectedConversation()
    {
        _selectedConversation = null;
        ConversationList.SelectedItem = null;
        ConversationPanel.Visibility = Visibility.Collapsed;
        NoConversationPanel.Visibility = Visibility.Visible;
        MessageList.ItemsSource = null;
    }

    private void ShowError(string message)
    {
        StatusBar.Severity = InfoBarSeverity.Error;
        StatusBar.Title = "Instagram connection";
        StatusBar.Message = message;
        StatusBar.IsOpen = true;
    }

    private void OnOpenSettingsRequested(object sender, RoutedEventArgs e) =>
        OpenSettingsRequested?.Invoke(this, EventArgs.Empty);

    private sealed class MessageBubbleViewModel
    {
        public MessageBubbleViewModel(InstagramMessage message)
        {
            Text = message.DisplayText;
            TimeLabel = message.TimeLabel;
            Alignment = message.IsOutgoing ? HorizontalAlignment.Right : HorizontalAlignment.Left;
            BubbleBrush = message.IsOutgoing
                ? new SolidColorBrush(Color.FromArgb(255, 51, 110, 76))
                : new SolidColorBrush(Color.FromArgb(255, 55, 58, 63));
        }

        public string Text { get; }
        public string TimeLabel { get; }
        public HorizontalAlignment Alignment { get; }
        public Brush BubbleBrush { get; }
    }
}
