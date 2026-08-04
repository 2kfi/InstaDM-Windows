# InstaDM for Windows — Active Handoff

1. **Last updated:** 2026-08-04 (UTC-7)
2. **Phase / milestone / task:** Ship v1.1.2 (startup crash hotfix)
3. **Current objective:** Release CI for v1.1.2; user upgrades from v1.1.0.
4. **Repository state:** public `rquader/InstaDM-Windows`, branch `main`.
5. **Working tree:** ambiguous WindowActivatedEventArgs fix; version 1.1.2.
6. **Files changed:** MainWindow.xaml.cs, csproj, CHANGELOG, HANDOFF.
7. **Completed since last checkpoint:** OEM-accel root cause; v1.1.1 publish
   failed on ambiguous WindowActivatedEventArgs — bumping to v1.1.2.
8. **Recent commands:** type disambiguation; preparing v1.1.2 tag.
9. **Test/build status:** Core 254 + guard 25; App via release CI.
10. **Decisions:** ADR-009; do not rewrite failed tags — ship v1.1.2.
11. **Privacy/safety status:** unchanged.
12. **Known residual risks:** Ctrl+, KeyDown may miss under WebView2 focus.
13. **Next action:** commit → push → tag `v1.1.2` → watch release.
14. **Recovery:** https://github.com/rquader/InstaDM-Windows/releases/latest
15. **Next commit boundary:** now.
16. **Handoff synchronization status:** sync after this write.
