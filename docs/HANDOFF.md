# InstaDM for Windows — Active Handoff

1. **Last updated:** 2026-08-04 (UTC-7)
2. **Phase / milestone / task:** Hotfix v1.1.1 — black-window startup crash
3. **Current objective:** Ship v1.1.1; user replaces v1.1.0 zip.
4. **Repository state:** public `rquader/InstaDM-Windows`, branch `main`.
5. **Working tree:** MainWindow OEM-accel removal + deferred SetPresenter;
   version 1.1.1; CHANGELOG/README/DECISIONS/HANDOFF.
6. **Files changed:** MainWindow.xaml.cs, csproj, CHANGELOG, README,
   SettingsView.xaml, DECISIONS ADR-009, HANDOFF.
7. **Completed since last checkpoint:** Root-caused v1.1.0 black window to
   WinUI OEM-comma KeyboardAccelerator crash (microsoft-ui-xaml#708).
8. **Recent commands:** code fix; preparing commit/tag v1.1.1.
9. **Test/build status:** Core suite pending this commit; App via release CI.
10. **Decisions:** ADR-009 — never OEM KeyboardAccelerator; KeyDown for
    Ctrl+,; SetPresenter only after Activated.
11. **Privacy/safety status:** unchanged.
12. **Known residual risks:** Ctrl+, may not reach KeyDown while WebView2
    has focus — use left-nav Settings; unsigned SmartScreen.
13. **Next action:** commit → push → tag `v1.1.1` → watch release.
14. **Recovery:** download v1.1.1 zip; replace whole app folder (LocalAppData
    session kept).
15. **Next commit boundary:** now.
16. **Handoff synchronization status:** sync after this write.
