# InstaDM for Windows — Active Handoff

1. **Last updated:** 2026-08-03 (UTC-7)
2. **Phase / milestone / task:** Ship v1.1.0 (UX fixes + upgrade docs)
3. **Current objective:** Commit, push, tag `v1.1.0`, watch release workflow.
4. **Repository state:** public `rquader/InstaDM-Windows`, branch `main`.
5. **Working tree:** v1.1.0 bump + reel silent-cancel, story rings, immersive,
   Ctrl+,, README/release upgrade directions.
6. **Files changed:** Core recovery, App settings/UI/Web CSS, tests, README,
   CHANGELOG, release.yml, csproj Version 1.1.0, HANDOFF.
7. **Completed since last checkpoint:** Implemented UX plan; Core 254 + guard
   25 green on macOS.
8. **Recent commands:** version bump; preparing commit/tag.
9. **Test/build status:** Core 254 + guard 25 pass locally. Windows App /
   release zip via `release.yml` on tag push.
10. **Decisions:** Semver **1.1.0** (features + fix). Upgrade = replace whole
    unzipped folder; LocalAppData session/settings preserved.
11. **Privacy/safety status:** unchanged; no new egress.
12. **Known residual risks:** unsigned SmartScreen; story CSS drift; Ctrl+,
    may need focus outside WebView2; live Windows reel verify still useful.
13. **Next action:** commit → push main → tag/push `v1.1.0` → watch release.
14. **Recovery:** `gh release list --repo rquader/InstaDM-Windows`.
15. **Next commit boundary:** fix VirtualKey comma compile error; retag v1.1.0.
16. **Handoff synchronization status:** sync after this write.
