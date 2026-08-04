# InstaDM for Windows — Active Handoff

1. **Last updated:** 2026-08-04 (UTC-7)
2. **Phase / milestone / task:** v1.1.2 shipped (startup crash hotfix)
3. **Current objective:** User confirms Windows app opens after upgrade.
4. **Repository state:** tag **v1.1.2** Latest on
   `rquader/InstaDM-Windows`.
5. **Working tree:** may have CHANGELOG tidy pending.
6. **Files changed:** none critical.
7. **Completed since last checkpoint:** Root cause = WinUI OEM-comma
   KeyboardAccelerator crash (#708); shipped KeyDown + deferred
   SetPresenter as v1.1.2 (v1.1.1 publish never completed).
8. **Recent commands:** release CI success for v1.1.2.
9. **Test/build status:** release publish PASSED; assets on GitHub.
10. **Decisions:** ADR-009.
11. **Privacy/safety status:** unchanged.
12. **Known residual risks:** Ctrl+, may not fire while WebView2 focused.
13. **Next action:** await user confirmation on Windows.
14. **Recovery:** https://github.com/rquader/InstaDM-Windows/releases/tag/v1.1.2
15. **Next commit boundary:** changelog tidy if dirty.
16. **Handoff synchronization status:** sync after this write.
