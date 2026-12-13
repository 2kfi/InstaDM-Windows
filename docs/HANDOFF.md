# InstaDM for Windows — Active Handoff

1. **Last updated:** 2026-12-13
2. **Current architecture prototype:** WinUI 3 native UI + Meta Instagram
   Messaging API. WebView2 and the browser-only code are removed from the
   current branch.
3. **Current branch:** `feat/native-instagram-inbox` in
   `2kfi/InstaDM-Windows`.
   **Draft PR:** https://github.com/2kfi/InstaDM-Windows/pull/1
4. **Required product behavior:** full Instagram sign-in (not a pasted token)
   and preservation of group chats. These are not complete in the prototype.
5. **Verified platform blockers:** Meta's official Instagram API is for
   Professional accounts (Business/Creator), and its Instagram Messaging API
   does not support group messaging. The API-only prototype is therefore not
   feature-equivalent to the previous DM client.
6. **Login security blocker:** Meta's token exchange requires the Instagram
   App Secret; Meta says the long-lived-token exchange must run server-side
   and the secret must not be shipped in the app binary or stored on the
   device. A confidential token-exchange component is required for real OAuth
   sign-in. No broker has been implemented or approved yet.
7. **Implemented in this migration:** native inbox/conversation views; API
   models/client for supported one-to-one conversations and text replies;
   DPAPI token storage; synthetic API tests.
8. **Known incomplete work:** real OAuth login and token lifecycle; secure
   broker design/approval; group-chat compatibility decision; personal-account
   compatibility decision; rich attachments; Windows DPAPI and WinUI tests;
   runtime network audit; Meta app configuration/review.
9. **Validation:** not run locally. The environment has no .NET SDK or Windows
   XAML toolchain. GitHub Actions has not reported a run/check for the current
   PR head yet.
10. **Next action:** keep PR #1 draft; agree on a supported architecture that
    preserves group chats and intended account coverage, then implement the
    official login/token-exchange design.
