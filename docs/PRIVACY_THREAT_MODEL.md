# InstaDM for Windows — Privacy Threat Model

Status: LIVING DOCUMENT. This model describes the native WinUI + Meta API
architecture introduced by ADR-010. Earlier WebView-specific ADRs remain as
historical context and are superseded where they conflict with ADR-010.

## 1. Assets to protect

| ID | Asset | Sensitivity |
| --- | --- | --- |
| A1 | Meta access token | Critical |
| A2 | Instagram message text and attachments | Critical |
| A3 | Contact usernames and participant identifiers | High |
| A4 | Instagram account identity | High |
| A5 | Local app settings | Low |
| A6 | DPAPI-encrypted access-token blob | Critical |
| A7 | Diagnostics and error messages | Must be sanitized |
| A8 | Local app binaries and configuration | Medium |

## 2. Trust boundaries

```
[User]
  ⇅
[Native WinUI 3 application]
  ├── DPAPI user-scope token blob under %LOCALAPPDATA%\InstaDM
  └── HTTPS Authorization: Bearer <token>
          ⇅
   [graph.instagram.com — Meta official Instagram API]
```

- **B1 — App ⇄ Meta API:** Instagram data requests go directly to the
  documented `graph.instagram.com` endpoint over HTTPS.
- **B2 — Token ⇄ local storage:** plaintext access tokens exist only in app
  memory while connecting/requesting; at-rest storage uses Windows DPAPI with
  user scope. Never use roaming settings or sync folders.
- **B3 — API response ⇄ UI:** messages, usernames, participant IDs, and media
  metadata are held in memory only to render the selected inbox/conversation.
  They are not written to application settings, logs, or diagnostics.
- **B4 — App ⇄ other services:** no app-owned proxy, relay, telemetry provider,
  analytics service, developer backend, cloud sync, crash upload, or remote
  logging endpoint is permitted.
- **B5 — Development/CI:** only synthetic tokens and fake HTTP responses are
  used. CI has no Instagram credentials or account access.

## 3. Threats and mitigations

| ID | Threat | Mitigation | Verified by |
| --- | --- | --- | --- |
| T1 | Access token leaks to disk in plaintext | DPAPI user-scope protected blob; no token in settings JSON | Code review + Windows tests |
| T2 | Access token leaks through URL/query | Authorization bearer header only; API client constructs fixed host/path | API client tests + static scan |
| T3 | Message/contact data is exfiltrated | Direct Meta API only; no third-party services; no content logging/persistence | Code review + runtime audit |
| T4 | User enters Instagram password into app | UI accepts only a Meta-issued access token; no password/2FA fields | UI review |
| T5 | Unofficial endpoints used to bypass permissions | Only documented Meta endpoints and scopes; no scraping/private APIs | Code review + dependency review |
| T6 | Token or messages appear in diagnostics | Status messages omit request headers/body; static logging scan | Static scan + review |
| T7 | Malicious API response causes UI errors/crash | JSON schema validation, bounded requests, safe error handling | Synthetic API tests |
| T8 | Unauthorized app dependency adds egress | Small allowlisted dependency set; dependency review | CI + release review |
| T9 | Token remains after disconnect | Disconnect deletes DPAPI blob and disposes client | Windows integration test |
| T10 | Process retains token after shutdown | Dispose client and clear app references on exit | Code review + process audit |
| T11 | Real account data enters CI or Git | No credentials in CI; fake handlers; secret/data scan | Workflow review + scanner |

## 4. Data minimization and retention

- The access token is the only credential persisted by the application. It is
  stored as a DPAPI user-scope encrypted blob, separate from settings JSON.
- Message text, usernames, participant identifiers, conversation identifiers,
  and attachment metadata are not persisted by the application.
- The current UI fetches data when opening/refreshing a conversation. In-memory
  objects are discarded when views/app are disposed.
- No message data is sent to an AI model, analytics provider, diagnostics
  service, cloud database, or developer-controlled endpoint.
- Never place account data in tests, screenshots, issue/PR descriptions, logs,
  crash reports, or handoff files.

## 5. Release-blocking security gates

1. **G1:** Runtime Release audit shows application-owned network traffic only
   to Meta's official Instagram API endpoints required by the feature set.
2. **G2:** Access token remains DPAPI-protected at rest, is never present in
   URLs/logs/settings JSON, and is removed on disconnect.
3. **G3:** Synthetic API tests and privacy scans pass.
4. **G4:** No telemetry SDK, third-party backend, proxy, or automatic update
   service is introduced.
5. **G5:** Process shutdown disposes HTTP clients and clears app-held token
   references as far as managed runtime semantics permit.
6. **G6:** No real account data or credentials are present in Git history,
   test fixtures, CI variables, or release artifacts.
7. **G7:** Meta app permissions, review state, and messaging policy compliance
   are documented before public release.

## 6. Proposed OAuth broker boundary — NOT IMPLEMENTED

Meta's Business Login token exchanges require the Instagram App Secret, and
Meta explicitly requires the long-lived-token exchange to run server-side.
The App Secret must not be embedded in the desktop binary or stored on the
client device.

A future confidential token-exchange component would receive OAuth
authorization codes and temporarily handle access tokens. Before implementation
it requires a documented trust boundary, strict retention limit, single-use
handoff to the desktop app, TLS, state validation, and a data-deletion policy.
It must not proxy message requests or store message/contact content. No broker
is currently implemented or approved.

## 7. Known limitations

- The Meta API supports Professional accounts (Business or Creator), not
  personal consumer accounts.
- The official Instagram Messaging API does not support group messaging; the
  API-only prototype cannot preserve the previous product's group-chat feature.
- The current setup uses a manually supplied Meta-issued access token; this
  is developer bootstrap only. Full OAuth sign-in and token refresh are not
  implemented because a server-side App Secret boundary must first be designed.
- Text messages are the first supported UI feature; rich media and attachment
  sending/display need separate API and UX work.
- Runtime network audit and Windows DPAPI integration tests still require a
  Windows environment. Do not claim those gates passed until measured.
