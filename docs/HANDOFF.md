# InstaDM for Windows — Active Handoff

1. **Last updated:** 2026-12-13
2. **Current architecture:** WinUI 3 native UI + Meta Instagram Messaging API
   with Instagram Login. The former WebView2 implementation has been removed.
3. **Current branch:** `feat/native-instagram-inbox` (in `2kfi/InstaDM-Windows`).
   **Pull request:** draft PR #1 — https://github.com/2kfi/InstaDM-Windows/pull/1.
4. **Product scope:** Professional Instagram accounts (Business or Creator)
   only; personal consumer accounts are not supported by the official API.
5. **Implemented in this migration:** native inbox/conversation views; API
   models/client for profile, conversation list, message list, and user-driven
   text replies; DPAPI user-scope token storage; synthetic API client tests.
6. **Known incomplete work:** full OAuth redirect and token refresh lifecycle;
   richer attachments; notifications; Windows DPAPI and WinUI runtime tests;
   runtime network audit; Meta app configuration/review.
7. **Security invariants:** direct HTTPS to Meta's official API only; token in
   Authorization bearer header; DPAPI at rest; never log or persist message
   content/contact data; no proxy or third-party backend.
8. **Build/test status:** not run in this environment. Container has no .NET
   SDK and Windows XAML compilation requires Windows. Validate through
   windows-latest CI; do not represent this as passed.
9. **CI status:** no Actions run or check status has been reported for this commit yet.
10. **Next action:** get Windows CI running, fix compiler/test issues, then complete the
   Windows-only UI/DPAPI/network checks before release.
