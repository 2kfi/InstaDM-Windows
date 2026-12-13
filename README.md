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

The first native connection flow accepts an access token issued by your Meta
developer app. It does not ask for your Instagram password, and it does not
yet implement the OAuth redirect/consent flow. The app requires these Instagram
Login permissions for its current feature set:

- \`instagram_business_basic\`
- \`instagram_business_manage_messages\`

Meta controls app setup, review, permission grants, conversation eligibility,
rate limits, and messaging-window rules. Merely pasting a token does not bypass
those requirements.

## Features

- Native WinUI 3 inbox and conversation layout.
- Conversation list and local username filtering.
- Native message timeline with incoming/outgoing alignment.
- User-triggered text replies.
- Direct HTTPS requests to Meta's official \`graph.instagram.com\` API.
- Access token protected at rest using Windows DPAPI user scope.
- Settings stored locally under \`%LOCALAPPDATA%\\InstaDM\`.
- No embedded browser, WebView2 runtime, DOM scraping, analytics, or app
  backend.

### Current implementation limits

- Only Professional Instagram accounts are supported by Meta's official API.
- Connect currently uses a Meta-issued access token pasted by the user;
  automated OAuth sign-in and refresh-token lifecycle are not implemented.
- The current inbox implementation focuses on text conversations and text
  replies. Rich media/attachment support is not complete.
- Notifications, multi-account support, and background sync are not part of
  this initial native migration.
- Message content and conversation data are fetched for display and retained
  in memory only; they are not stored as an offline message database.

## Requirements

- Windows 10 version 1809+ or Windows 11, x64 or ARM64.
- .NET SDK pinned by \`global.json\`.
- A Meta developer app configured for Instagram Login.
- An Instagram Professional (Business or Creator) account with access to the
  app's required permissions.

## Connect an account

1. Configure a Meta developer app for Instagram Login and the Instagram API.
2. Enable the permissions \`instagram_business_basic\` and
   \`instagram_business_manage_messages\`, completing any review or access
   requirements Meta applies to your app.
3. Generate an access token for the Professional account using Meta's official
   developer tooling and consent flow.
4. Open InstaDM → Settings → paste the Meta-issued token → Connect.
5. InstaDM validates the token by requesting the connected profile. On success,
   it stores the token as a DPAPI-encrypted blob under your local app-data
   directory and loads the native inbox.

Do not share your token in GitHub issues, pull requests, screenshots, logs,
terminal output, or chat messages. Disconnect removes the encrypted token.

## Build and test

Core logic and synthetic API tests:

\`\`\`powershell
dotnet test tests/InstaDM.Core.Tests/InstaDM.Core.Tests.csproj -c Release
\`\`\`

Build the Windows application:

\`\`\`powershell
dotnet publish src/InstaDM.App/InstaDM.App.csproj -c Release -r win-x64 --self-contained true -p:Platform=x64
\`\`\`

The app is Windows-only; Core and tests can also be built on other .NET
platforms. CI builds the app on \`windows-latest\`.

## Privacy and security

- Access tokens are stored using Windows DPAPI user-scope protection.
- Tokens are sent only to Meta's official API as an Authorization bearer
  credential; never in the URL.
- Message text, usernames, participant identifiers, and API response bodies
  are not persisted or logged.
- No analytics, telemetry, third-party message backend, proxy, cloud sync,
  crash upload, or app-controlled update server.
- Tests use synthetic responses and never contact Instagram.

See [\`docs/PRIVACY_THREAT_MODEL.md\`](docs/PRIVACY_THREAT_MODEL.md),
[\`docs/NETWORK_AUDIT.md\`](docs/NETWORK_AUDIT.md), and
[\`SECURITY.md\`](SECURITY.md).

## Disclaimer

Not affiliated with Instagram or Meta. The Instagram name is used
descriptively. Use the official API in accordance with Meta's terms, developer
policies, and messaging rules. API access and account eligibility are
controlled by Meta.
