# InstaDM for Windows — Release Checklist

A release must not ship until each item has recorded evidence. A green static
scan does not replace Windows runtime validation or Meta permission review.

## Build and test

- [ ] Fresh clone restores and builds Core, tests, and WinUI app.
- [ ] All synthetic Core API/client/settings tests pass.
- [ ] WinUI app builds on Windows x64 and ARM64 targets where supported.
- [ ] Windows UI smoke test covers inbox, conversation, settings, and shutdown.
- [ ] No real account data or credentials are used in CI.

## Meta API readiness

- [ ] Meta developer app configured for Instagram Login.
- [ ] Required permissions enabled and any Meta app-review requirements met.
- [ ] Group-chat requirement is either supported through an approved path or
      explicitly addressed by a consciously approved product decision.
- [ ] Ordinary personal-account coverage is either supported through an
      approved path or the product regression is explicitly accepted.
- [ ] Supported account type clearly documented: Professional (Business or
      Creator) only; personal accounts are not supported.
- [ ] Token lifecycle, expiration, revocation, and reauthorization behavior
      tested and documented.
- [ ] Messaging rules, recipient eligibility, and conversation-window policy
      compliance reviewed.
- [ ] Rich media and unsupported features accurately labeled.

## Privacy and security

- [ ] Access token stored with DPAPI user scope; never in plaintext at rest.
- [ ] Token never appears in URLs, settings JSON, logs, CI, or Git history.
- [ ] Disconnect deletes the encrypted token and releases the client.
- [ ] Message/contact data is not persisted or logged.
- [ ] Static privacy scan and dependency review pass.
- [ ] Windows Release runtime network audit shows only approved Meta API
      destinations.
- [ ] No proxy, third-party backend, analytics, telemetry, cloud sync, crash
      upload, or automatic update service exists.
- [ ] Process shutdown releases app-owned HTTP resources.

## Distribution

- [ ] README and release notes describe the Professional account limitation.
- [ ] Manual-token onboarding and token expiry limitations are clear.
- [ ] App signing and Windows distribution requirements documented.
- [ ] Repository visibility and release permissions reviewed.
