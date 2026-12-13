# InstaDM — Messaging Product Requirements

Status: REQUIRED FEATURES, not yet satisfied by the native API migration.

This file separates product requirements from the capabilities of any one
Instagram integration path. A migration is not feature-complete merely because
a native inbox compiles.

## Required user experience

1. **Real Instagram sign-in**
   - The user selects **Sign in with Instagram** from the native app.
   - Sign-in uses Meta's official Instagram Business Login / OAuth consent
     flow, not a pasted access token as the final user experience.
   - The app handles cancellation, denied permissions, invalid/expired
     authorization, reconnect, and sign-out.
   - Access and refresh lifecycle must not require the user to copy tokens
     from developer tools.
   - Never ask for the user's Instagram password or 2FA code inside InstaDM.

2. **One-to-one conversations**
   - List, open, refresh, and reply to direct conversations.
   - Keep message direction, timestamps, unread state, and supported attachments
     correct.

3. **Group conversations**
   - Group chats are an existing product requirement and must not be silently
     dropped from a UI migration.
   - The native UI must represent multiple participants and a group identity,
     display a group timeline, and send replies to the group thread.
   - Do not falsely label a one-to-one customer conversation as a group.

4. **Account compatibility**
   - Preserve the app's intended account coverage where possible; a
     Professional-only restriction is a material product regression from
     ordinary personal-account DM usage.

## Verified Meta API constraints

The current official Instagram Messaging API integration path has two material
limitations:

- Instagram API with Instagram Login is for Instagram Professional accounts
  (Business or Creator), not personal consumer accounts.
- Meta's official Instagram Messaging API reference collection states group
  messaging is not supported and a Professional account can converse with one
  customer per conversation.

Therefore the API-only architecture currently in PR #1 cannot satisfy
requirements 3 and 4. No UI-only change can remove that platform limitation.

## Login security constraint

Meta's Business Login flow returns a one-time authorization code to a
registered redirect URI. Exchanging it for a short-lived token requires the
Instagram App ID and App Secret. Exchanging the short-lived token for a
long-lived token also requires the App Secret; Meta explicitly requires this
long-lived-token exchange to run in server-side code and forbids shipping the
secret in an app binary or storing it on the client device.

The desktop app must not contain the shared Instagram App Secret. A secure
login design therefore needs a confidential token-exchange component under
the maintainer's control. That component should be limited to OAuth code/token
exchange and a one-time handoff to the desktop app; message traffic should
continue directly from the desktop app to Meta if the product keeps its
local-first/direct-API boundary. Its data retention and security boundary must
be documented before implementation.

## Architecture decision still required

Before treating the native API migration as complete, choose a supported way
to preserve group chats and intended account coverage:

- Keep the API-only client and accept that group chats/personal accounts are
  unavailable (this does **not** satisfy the product requirements above).
- Use a hybrid mode that keeps the official Instagram web experience available
  for unsupported account types and group conversations, while using native
  WinUI surfaces where the official API supports them. This retains a browser
  runtime for those modes and needs a fresh privacy/performance review.
- Pause the API-only migration until Meta provides an official API capable of
  the required account and group-chat coverage.

Private endpoints, DOM scraping, reverse-engineered APIs, or other
undocumented workarounds are not acceptable substitutes.

## Acceptance gate

The feature migration is not complete until the user can sign in through the
intended official login flow and the group-chat/product-account-coverage
decision is implemented and tested. Keep PR #1 as a draft while these
requirements remain unresolved.
