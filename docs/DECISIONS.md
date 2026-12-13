# InstaDM for Windows — Decision Log (ADRs)

Format: newest last. Each entry: context, decision, evidence, alternatives,
privacy impact, status.

---

## ADR-001 — Repository bootstrap order and continuity protocol

- **Date:** 2026-07-22
- **Status:** Accepted
- **Context:** Model sessions can stop at any time; private reference material
  (macOS source, Obsidian notes) must never leak into the repo.
- **Decision:** Ignore rules (`.gitignore`, `.cursorignore`) and the ignored
  `.instadm-local.env` (holding personal absolute paths) are created before any
  other artifact. Continuity docs (`AGENTS.md`, Cursor rule, `docs/*`) are
  committed before implementation. Two synchronized handoff copies are
  maintained: `docs/HANDOFF.md` (authoritative, committed) and
  `Windows App/HANDOFF.md` (private Obsidian journal copy).
- **Privacy impact:** Prevents accidental commit/index of secrets, personal
  paths, and runtime user data.

---

## ADR-002 — Repository name and visibility

- **Date:** 2026-07-22
- **Status:** Accepted (updated)
- **Context:** Local folder is `InstagramDMOnlyAppForWindows`; the prompt
  suggests `InstaDM-Windows` as the default repository name. Default was
  private until the user explicitly requested a public repository.
- **Decision:** GitHub repository name `InstaDM-Windows`. Visibility is
  **public** by explicit user request (2026-07-22). Description mirrors the
  macOS InstaDM wording with WinUI 3 / WebView2 accuracy. Secret scanning and
  push protection should stay enabled. No personal paths, live account data,
  captures, or `.instadm-local.env` may ever be pushed.
- **Privacy impact:** Public source requires honest pre-release network claims
  (`README.md` / `SECURITY.md`) and strict ignore rules.

---

## ADR-003 — Source evidence hierarchy and local/public reconciliation

- **Date:** 2026-07-22
- **Status:** Accepted
- **Context:** The prompt requires comparing the local macOS source with the
  public GitHub repository and resolving differences.
- **Decision:** Verified the local source working tree is clean at tag
  `v1.0.1` (HEAD `009252f`) and identical to `origin/main` of
  https://github.com/rquader/InstaDM — **no divergence exists**. Evidence
  hierarchy used for `docs/SOURCE_BEHAVIOR.md`: notes = product intent,
  local code at `v1.0.1` = implemented behavior, public README/CHANGELOG/git
  history = supporting evidence.
- **Privacy impact:** none; only sanitized distillations recorded.

---

## ADR-004 — Port behavior, not defects: known macOS bugs fixed by design

- **Date:** 2026-07-22
- **Status:** Accepted
- **Context:** A read-only audit of the macOS source (2026-06-04, recorded in
  the reference notes) verified 17 code findings. The Windows port must not
  faithfully reproduce known defects.
- **Decision:** The Windows implementation fixes by construction: boundary-
  anchored matching everywhere including DM paths and the generated JS guard
  (findings L1/L3); one lowercasing host canonicalizer (M1); popup scheme
  checks (L2); comma-grouped and malformed title parsing (M2/L9); heal
  actions gated to explicit link activations, background prefetches dropped
  silently (H1); guard installs unconditionally with runtime auth stand-down
  rather than skipping installation (L5 — decide finally in M5 with harness
  evidence); weak/cancellable timers and disposal (L6/L7); SharedPosts
  default-disabled at both compile-time and runtime (L11); debug diagnostics
  log redacted paths/enums, never full thread URLs (L12 nit).
- **Privacy impact:** positive — several findings are privacy/containment
  hardening.

## ADR-005 — Architecture: C# + WinUI 3 (Windows App SDK stable) + WebView2, with WPF as fallback

- **Date:** 2026-07-22
- **Status:** Accepted
- **Context:** Compared three options on the required axes (native feel,
  document-start injection, navigation/popup/download/permission interception,
  local cookie persistence, auth reliability, privacy/diagnostics, telemetry
  disablement, lifecycle, notifications/taskbar, packaging, testability
  without a live account, dependency footprint, accessibility/DPI/theme,
  single-developer + small-model maintainability).

  1. **C# + WinUI 3 + Windows App SDK + WebView2** — modern native chrome
     (Fluent, Mica, dark/light), first-party toast notification APIs, current
     stable Windows App SDK is 2.3.x (July 2026; min OS Windows 10 1809);
     WebView2 supplies every needed hook: explicit
     `CoreWebView2Environment.CreateWithOptionsAsync` with a dedicated
     user-data folder, `AddScriptToExecuteOnDocumentCreatedAsync`
     (document-start, before page scripts), `NavigationStarting` /
     `FrameNavigationStarting` / `SourceChanged` / `HistoryChanged` /
     `NewWindowRequested` / `DownloadStarting` / `PermissionRequested` /
     `ProcessFailed`, `CookieManager` (existence-only checks are expressible),
     `Profile.ClearBrowsingDataAsync`. All first-party; zero third-party
     packages needed.
  2. **C# + WPF + WebView2** — same WebView2 privacy posture and hooks; older
     but extremely stable tooling; less native-modern feel (no Mica, manual
     dark-mode title bar work); equal testability. Kept as the documented
     fallback if WinUI 3 tooling friction (packaging, CI) becomes a real
     blocker — the swap cost is deliberately kept low because all policy/state
     logic lives in `InstaDM.Core` and the host layer is thin.
  3. **Alternative engine (CEF/Chromium-embedded, Tauri/WRY, Electron)** —
     rejected. Electron: bundles a second browser engine, large third-party
     surface, contradicts the zero-dependency privacy posture. CEF: huge
     supply-chain and update burden for one developer; no privacy advantage
     (Chromium services still need disabling). Tauri/WRY on Windows wraps the
     same WebView2 runtime with an extra non-first-party layer and a Rust
     toolchain — added surface, no benefit. Reconsidered only if the WebView2
     privacy gate (ADR-006/G1–G2) fails.

- **Decision:** WinUI 3 (Windows App SDK, current stable 2.x line) + WebView2,
  packaged app, .NET current LTS; exact SDK/TFM pinned in M3 from installed
  tooling per the working rules. `InstaDM.Core` (policy, auth, notifications,
  recovery state machines) targets plain `net` TFM so it builds and tests on
  the macOS dev host; only `InstaDM.App` is Windows-targeted.
- **Fallback plan:** if WinUI 3 blocks (packaging/CI/API defect), move the
  thin host layer to WPF + WebView2 without touching `InstaDM.Core`. If
  WebView2 itself fails the privacy gate, do not release; re-evaluate engines
  with the audit evidence in hand.
- **Privacy caveats:** carried in ADR-006.

---

## ADR-006 — WebView2 privacy configuration and release gate

- **Date:** 2026-07-22
- **Status:** Accepted (configuration plan); runtime verification pending (M11)
- **Context:** WebView2 is a Chromium/Edge runtime with Microsoft-connected
  features. Microsoft's data-privacy documentation states apps do not control
  *overall* diagnostic data collection (it follows Windows diagnostic-data
  settings), while specific features are app-controllable. The absolute
  privacy invariant forbids app-owned processes from contacting non-
  Instagram/Meta endpoints during normal operation.
- **Decision — configure all of the following before first navigation:**
  - **SmartScreen/reputation:** disabled via BOTH
    `CoreWebView2EnvironmentOptions.AdditionalBrowserArguments =
    "--disable-features=msSmartScreenProtection"` (environment-level, cannot
    be re-enabled at runtime) and `Settings.IsReputationCheckingRequired =
    false` (belt and suspenders). Security tradeoff accepted and documented:
    the app navigates only to Instagram's own site by policy; SmartScreen's
    protection value here is minimal and its URL-reporting cost violates the
    invariant.
  - **Crash reporting:** `CoreWebView2EnvironmentOptions.
    IsCustomCrashReportingEnabled = true` — per Microsoft docs this stops
    Windows sending WebView2 crash dumps to Microsoft; dumps stay local in
    the user-data folder and are documented in the storage inventory.
  - **Password autosave:** `Settings.IsPasswordAutosaveEnabled = false`.
  - **General autofill:** `Settings.IsGeneralAutofillEnabled = false`.
  - **Browser extensions:** `CoreWebView2EnvironmentOptions.
    AreBrowserExtensionsEnabled = false` (default, set explicitly).
  - **OS single sign-on:** `CoreWebView2EnvironmentOptions.
    AllowSingleSignOnUsingOSPrimaryAccount = false` (default, set explicitly).
  - **Tracking prevention:** keep enabled (privacy-positive, local);
    level set explicitly; verify it makes no external calls in the audit.
  - **DevTools / debugging:** `Settings.AreDevToolsEnabled` true only in
    DEBUG; remote debugging never enabled in Release (no
    `--remote-debugging-port`; scanner enforces).
  - **User-data folder:** dedicated `%LOCALAPPDATA%\InstaDM\WebView2` — local,
    non-roaming, app-exclusive, deleted by clear-data flow where supported.
  - **Additional Chromium service hardening (verify each in audit):**
    disable via `AdditionalBrowserArguments` candidates —
    `--disable-domain-reliability`, `--disable-background-networking`,
    `--disable-component-update` — exact final set determined empirically in
    M11 on Windows; flags must not break Instagram function.
- **Release gate (binding):** the M11 runtime network audit of a Release
  build must show **no app-owned process contacting any non-Instagram/Meta
  endpoint** during normal operation. Any remaining Microsoft-bound
  diagnostics/telemetry from WebView2 processes that cannot be eliminated is
  a release blocker on this runtime — not a disclosure footnote. The
  WebView2 Evergreen runtime's own updater (scheduled task/service installed
  with the runtime, runs independently of the app) is categorized as
  independent OS activity: documented separately, never fed app data, and
  never used to excuse app-process egress.
- **Privacy impact:** this ADR is the concrete implementation of threat-model
  gates G1/G2.

---

## ADR-007 — Authentication completion is cookie existence only

- **Date:** 2026-07-22
- **Status:** Accepted
- **Context:** macOS learned that Instagram login (fresh, one-tap, 2FA,
  checkpoint, auth_platform) hops through unpredictable routes; guessing
  redirects caused loops. Cookie *values* must never enter app-owned state.
- **Decision:**
  - Pure `AuthenticationStateMachine` in `InstaDM.Core` is the only authority
    for auth lifecycle transitions.
  - Inputs are coarse and privacy-safe: session-cookie **existence** (never
    the value) and committed **surface category** (never the URL).
  - `ISessionCookieProbe` / `WebViewSessionCookieProbe` enumerate cookies for
    the name `sessionid` only and must never read, log, or retain `.Value`.
  - `AuthSessionWatcher` is single-flight with backoff; Stop is immediate.
  - Process-failure budget lives in the state machine (max 3); clear-data is
    the escape hatch from `FatalWebRuntimeFailure` and resets the budget.
  - Host clear-data stops pollers before wiping the WebView profile.
- **Privacy impact:** eliminates credential/cookie-value/URL leakage from the
  auth path by construction; synthetic fakes keep tests account-free.
- **Alternatives rejected:** redirect-URL heuristics; reading cookie values
  “just for debugging”; parallel failure counters in the UI host.

---

## ADR-008 — Navigation recovery without Stop()/reload

- **Date:** 2026-07-22
- **Status:** Accepted
- **Context:** macOS oscillation war (SOURCE_BEHAVIOR B7): `stopLoading()`
  aborted pagination XHR; reacting to incidental prefetches caused heal-
  thrash; same-thread re-nav snapped scroll; rebound loops needed cooldowns.
- **Decision:** Pure `NavigationRecoveryCoordinator` owns last-valid DM URL
  (in-memory), settled-state gate for same-thread suppression, 750ms bounce
  cooldown, and a 5-rebound/5s loop cap that fails closed to the inbox.
  Host maps WebView2 `IsUserInitiated` → initiator; Cancel* never calls
  Stop(). Guard-blocked SPA transitions are absorbed without rebound.
- **Privacy impact:** rebound URLs stay in memory only; diagnostics use
  coarse surfaces. Persistence of last-valid DM deferred to M9 with privacy
  review (prefer coarse destination over thread id if persisted).

---

## ADR-009 — Never use OEM-comma KeyboardAccelerator (v1.1.0 regression)

- **Date:** 2026-08-04
- **Status:** Accepted
- **Context:** v1.1.0 registered `Ctrl+,` as `KeyboardAccelerator` with
  `(VirtualKey)0xBC` (VK_OEM_COMMA). On Windows this crashes WinUI inside
  `GetResourceStringIdFromVirtualKey` while building the accelerator’s
  localized label ([microsoft-ui-xaml#708](https://github.com/microsoft/microsoft-ui-xaml/issues/708)).
  Symptom: title bar “InstaDM”, black client area, then process exit.
- **Decision:**
  - Never attach a `KeyboardAccelerator` whose `Key` is an OEM virtual-key
    missing from `Windows.System.VirtualKey` (especially comma).
  - Settings shortcut (`Ctrl+,`) is handled via root `KeyDown` (and the
    left-nav Settings item). Named keys such as `F11` may still use
    `KeyboardAccelerator`.
  - Do not call `AppWindow.SetPresenter` before the window’s first
    `Activated` event.
- **Privacy impact:** none.
- **Alternatives rejected:** MenuFlyoutItem + `KeyboardAcceleratorTextOverride`
  ghost host (fragile outside a real flyout); keep crashing accelerator.


---

## ADR-010 — Native WinUI inbox backed by Meta Instagram Messaging API

- **Date:** 2026-12-13
- **Status:** Accepted at the user's direction; implementation and runtime verification in progress.
- **Context:** The prior app rendered Instagram's website inside WebView2. The user requested removing the webview-only architecture and building a native inbox to reduce browser-runtime overhead and application footprint.
- **Decision:**
  - Keep WinUI 3 for the native Windows UI; remove WebView2 and the embedded Instagram website entirely.
  - Use Meta's documented Instagram Messaging API with Instagram Login and direct HTTPS requests to graph.instagram.com (API version v27.0).
  - Support only eligible Instagram Professional accounts (Business or Creator). Personal consumer accounts are not supported by this API.
  - The first connection flow accepts a Meta-issued access token from the user. It does not collect an Instagram password or 2FA code and does not yet implement OAuth redirect/consent or automatic token refresh.
  - Store the access token separately from settings using Windows DPAPI user-scope protection under %LOCALAPPDATA%\InstaDM. Send it only as an Authorization bearer credential to Meta's official API; never in a URL.
  - Keep messages, usernames, participant identifiers, and attachment metadata in memory for the native UI only; do not persist or log them.
  - Keep tests synthetic and use an injectable HttpClient handler.
- **Alternatives rejected:**
  - Retaining WebView2: conflicts with the user's explicit request for a native client and reduced browser-runtime dependency.
  - Reading Instagram's page DOM or reverse-engineering private endpoints: undocumented, brittle, and outside the supported API boundary.
  - Adding a relay/backend: unnecessary and expands the privacy and operational attack surface.
- **Consequences and limitations:**
  - Professional-account eligibility, Meta app configuration, permissions, App Review, messaging rules, recipient eligibility, and rate limits remain controlled by Meta.
  - The current implementation is a native text-first foundation. OAuth onboarding, token refresh, rich media/attachments, notifications, multi-account support, and complete Windows runtime validation remain follow-up work.
  - The earlier WebView architecture and its ADRs remain in this log as historical decisions; ADR-010 supersedes ADR-005 through ADR-008 where they conflict with the native API architecture.
- **Privacy impact:** Removes the browser runtime and makes the app's network integration explicit and narrow. It introduces local token storage, which is protected at rest with DPAPI and covered by the updated threat model.


---

## ADR-011 — Preserve real login and group-chat requirements

- **Date:** 2026-12-13
- **Status:** Requirements accepted; architecture resolution pending.
- **Context:** The product must retain its real Instagram login flow and group
  chats. The native API prototype replaced the old session-based web client
  with a pasted-token control and a Professional-account messaging API.
- **Verified constraints:**
  - Meta's Business Login for Instagram redirects an authorization code to a
    registered redirect URI. Code exchange requires the Instagram App ID and
    App Secret.
  - The long-lived-token exchange explicitly must run in server-side code;
    Meta says the App Secret must not be exposed in client code, shipped in an
    app binary, or stored on a device.
  - Meta's official Instagram Messaging API collection states that group
    messaging is not supported and a Professional account can converse with
    one customer per conversation.
  - Instagram API with Instagram Login is for Professional (Business or
    Creator) accounts, not ordinary personal consumer accounts.
- **Decision:**
  - A pasted token is not accepted as the final sign-in UX. Implement
    official Business Login with state validation, token exchange, expiry,
    refresh, disconnect, and reauthorization.
  - Do not embed the Instagram App Secret in the Windows app. A confidential
    token-exchange component is required if this OAuth flow is selected.
  - Group chats and intended consumer-account coverage remain required product
    features; the API-only branch is not considered feature-complete.
  - Keep PR #1 in draft until a supported feature-preserving architecture is
    selected.
  - Do not use scraping, DOM extraction, private endpoints, or
    reverse-engineered APIs to evade Meta's documented limitations.
- **Options requiring a product decision:**
  1. Hybrid native/API + official Instagram web experience for the account
     types and group conversations the API cannot expose. This keeps a
     browser runtime available and reduces the performance win.
  2. Stay API-only and consciously accept the loss of personal-account and
     group-chat support. This does not preserve the existing product feature
     set.
  3. Pause the native API migration until Meta supports the required account
     and conversation types through an official API.
- **Privacy impact:** A token-exchange component would receive authorization
  codes and temporarily handle tokens. Its purpose, retention, trust boundary,
  single-use token handoff, and data deletion must be specified and reviewed
  before implementation. It must not proxy message traffic or retain message
  content.
