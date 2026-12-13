# InstaDM for Windows — Agent Operating Manual

Every agent/model session working in this repository MUST follow this document.

## Product and supported account type

InstaDM is a focused, native Windows direct-messaging client. The UI is WinUI 3;
Instagram data is obtained through Meta's documented Instagram Messaging API
using Instagram Login. There is no embedded browser, WebView2 host, DOM access,
or web-client scraping.

The official API is for Instagram **Professional accounts (Business or
Creator)**. Personal consumer accounts are not supported. A Meta developer app
and the required Instagram Login permissions are needed. The current first
connection flow accepts a Meta-issued access token; it does not collect an
Instagram password or implement the full OAuth consent redirect.

## Mandatory session procedure

1. Read this file, \`.cursor/rules/instadm-windows.mdc\`, \`docs/HANDOFF.md\`,
   \`docs/IMPLEMENTATION_PLAN.md\`, \`docs/DECISIONS.md\`, and
   \`docs/PRIVACY_THREAT_MODEL.md\`.
2. Inspect the current branch, recent commits, working tree, and existing
   changes before editing.
3. Treat code and tests as authoritative over stale status prose.
4. Keep the app buildable after each logical change; run the Core tests and
   static privacy scanner before committing.
5. Update the handoff and architecture/security docs whenever a change
   materially changes account, storage, or network behavior.
6. Never claim Windows-only UI/build validation ran unless Windows CI or a
   Windows machine actually completed it.

## Security and privacy invariants

- Use only Meta's documented Instagram APIs for Instagram data. No private,
  reverse-engineered, scraped, or undocumented endpoints.
- Instagram API traffic must go directly from the app to the official
  \`graph.instagram.com\` host over HTTPS. No proxy, relay, developer server,
  third-party backend, or tunnel.
- Never collect Instagram passwords or 2FA codes.
- Never log, print, serialize, or transmit access tokens except as the
  Authorization bearer credential on requests to Meta's official API.
- Never put access tokens in URLs, query strings, diagnostics, crash reports,
  settings JSON, command arguments, CI variables, Git commits, or support logs.
- Persist a user-provided access token only as a Windows DPAPI user-scope
  protected blob under \`%LOCALAPPDATA%\\InstaDM\`. Plaintext must not be written
  to disk. Keep token handling out of view models and logs.
- Message text, usernames, contact identifiers, attachments, and API response
  bodies may exist in memory only as required to display or send the selected
  conversation. Do not write conversation data to local files, diagnostics,
  telemetry, tests, handoffs, or issue reports.
- Do not add analytics, telemetry, cloud sync, remote logging, crash upload,
  push backend, remote config, or an app-controlled update service.
- Do not add third-party packages to the shipped application without an
  explicit dependency/privacy review.
- Use synthetic fixtures and fake HTTP handlers for tests. Never use live
  accounts, real access tokens, real conversations, or captured API traffic.

## API and product boundaries

- The native client initially supports inbox listing, reading text messages,
  and sending user-composed text replies.
- Attachment rendering/sending, OAuth redirect onboarding, broader account
  flows, and notifications are not complete unless implemented and tested.
- Respect Meta's scopes, app-review requirements, messaging policies, rate
  limits, and conversation eligibility rules. Never add bulk messaging,
  unsolicited automation, scraping, or account-action workarounds.
- Explain API permission errors without exposing raw credentials or sensitive
  response payloads.

## Code organization

- Pure models, API request/response handling, and policy logic belong in
  \`src/InstaDM.Core\` where practical and testable without Windows.
- WinUI views, DPAPI, and Windows-only integration belong in
  \`src/InstaDM.App\`.
- Keep HTTP request construction injectable through \`HttpClient\` so tests can
  use synthetic handlers and never reach the network.
- Keep local preferences in \`LocalSettingsStore\`; keep secrets in
  \`LocalSecretStore\`. Never merge those stores.

## Validation and release

- Core tests run cross-platform with \`dotnet test\`.
- The WinUI app must build on \`windows-latest\` CI.
- CI must not receive Instagram credentials, tokens, message data, or account
  state; no such secrets are needed for any test.
- Static scanning is a tripwire, not proof of runtime behavior. Complete the
  runtime network audit on a Windows Release build before release.
- Record unavailable validation honestly as \`NOT RUN - WINDOWS ENVIRONMENT
  REQUIRED\`.
