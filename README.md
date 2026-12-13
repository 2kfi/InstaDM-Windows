# InstaDM for Windows

A focused **native Windows Instagram inbox**: direct messages in a WinUI 3
desktop interface, without the feed, Reels, Explore, or Stories.

The application no longer embeds Instagram's website. It uses Meta's
documented Instagram Messaging API with Instagram Login, and the message
experience is rendered by native WinUI controls.

## Account support and important limitation

The official Instagram Messaging API is available to **Professional accounts
(Business or Creator)**. It does **not** provide messaging access for ordinary
personal consumer accounts. A Meta developer app and the relevant permissions
are required.

The current branch contains a temporary developer token-entry flow. It is not
the required sign-in experience. The final app must provide a **Sign in with
Instagram** OAuth flow, including consent, callback validation, token exchange,
refresh, sign-out, and reauthorization. Meta requires the Instagram App Secret
for the token exchanges and explicitly says the long-lived-token exchange must
run server-side; that secret must not be embedded in this Windows app or stored
on the user's device. A small confidential token-exchange component needs an
explicit architecture decision before OAuth can be completed.

The app requires these Instagram Login permissions for the current API
prototype:

- `instagram_business_basic`
- `instagram_business_manage_messages`

Meta controls app setup, review, permission grants, conversation eligibility,
rate limits, and messaging-window rules. Merely pasting a token does not bypass
those requirements.

## Features

- Native WinUI 3 inbox and conversation layout.
- Conversation list and local username filtering.
- Native message timeline with incoming/outgoing alignment.
- User-triggered text replies.
- Direct HTTPS requests to Meta's official `graph.instagram.com` API.
- Access token protected at rest using Windows DPAPI user scope.
- Settings stored locally under `%LOCALAPPDATA%\InstaDM`.
- No embedded browser, WebView2 runtime, DOM scraping, analytics, or message
  backend in this API-only prototype.

### Current implementation limits

- Only Professional Instagram accounts are supported by Meta's official API.
- **Interactive Instagram login is not implemented yet.** The token textbox
  is developer bootstrap only; a secure OAuth broker is needed so the
  Instagram App Secret is not shipped in the desktop binary.
- **Group chats are not supported by Meta's official Instagram Messaging API.**
  Meta's official API collection describes one customer per conversation.
  The current API-only prototype therefore does not preserve group chat
  behavior from the original product.
- The official API is Professional-account-only (Business or Creator), so it
  also does not preserve ordinary personal-account coverage.
- The current inbox implementation focuses on supported one-to-one text
  conversations and text replies. Rich media/attachment support is not complete.
- Notifications, multi-account support, and background sync are not part of
  this initial native migration.
- Message content and conversation data are fetched for display and retained
  in memory only; they are not stored as an offline message database.

## Requirements

- Windows 10 version 1809+ or Windows 11, x64 or ARM64.
- .NET SDK pinned by `global.json`.
- A Meta developer app configured for Instagram Login.
- An Instagram Professional (Business or Creator) account with access to the
  app's required permissions.

## Connect an account

The final sign-in flow is not implemented in this prototype. The required design
is Meta's Business Login for Instagram: open the authorization page in the
system browser, validate the OAuth `state` value at the registered callback,
exchange the authorization code and tokens through a confidential
server-side component, then hand the resulting user token to the native app
for DPAPI-protected local storage.

The current token-entry control exists only for development and testing. Do not
ship it as the completed account-login experience.

Do not share your token in GitHub issues, pull requests, screenshots, logs,
terminal output, or chat messages. Disconnect removes the encrypted token.

## Build and test

Core logic and synthetic API tests:

```powershell
dotnet test tests/InstaDM.Core.Tests/InstaDM.Core.Tests.csproj -c Release
```

Build the Windows application:

```powershell
dotnet publish src/InstaDM.App/InstaDM.App.csproj -c Release -r win-x64 --self-contained true -p:Platform=x64
```

The app is Windows-only; Core and tests can also be built on other .NET
platforms. CI builds the app on `windows-latest`.

## Privacy and security

- Access tokens are stored using Windows DPAPI user-scope protection.
- Tokens are sent only to Meta's official API as an Authorization bearer
  credential; never in the URL.
- Message text, usernames, participant identifiers, and API response bodies
  are not persisted or logged.
- No analytics, telemetry, third-party message backend, proxy, cloud sync,
  crash upload, or app-controlled update server.
- Tests use synthetic responses and never contact Instagram.

See [`docs/PRIVACY_THREAT_MODEL.md`](docs/PRIVACY_THREAT_MODEL.md),
[`docs/NETWORK_AUDIT.md`](docs/NETWORK_AUDIT.md), and
[`SECURITY.md`](SECURITY.md).

## Disclaimer

Not affiliated with Instagram or Meta. The Instagram name is used
descriptively. Use the official API in accordance with Meta's terms, developer
policies, and messaging rules. API access and account eligibility are
controlled by Meta.
