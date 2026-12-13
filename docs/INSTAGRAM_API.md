# Instagram API integration

## Current integration prototype

InstaDM currently has a prototype native client for Meta's Instagram API with
Instagram Login. Requests are intended to go directly to
`https://graph.instagram.com/v27.0/`.

The native API supports Instagram Professional accounts (Business or Creator).
It does not provide messaging access for ordinary personal consumer accounts.

Current prototype permissions:

- `instagram_business_basic` — identify the connected Professional account.
- `instagram_business_manage_messages` — messaging operations.

## Important unsupported feature: group chats

Meta's official Instagram API collection states that group messaging is not
supported; an Instagram Professional account can converse with one customer
per conversation. The current API-only prototype therefore cannot fetch,
display, or send messages in ordinary Instagram group chats.

This is a product blocker, not a missing UI component. Do not represent the
existing one-to-one API conversation as a group thread or claim group-chat
support. See `docs/PRODUCT_REQUIREMENTS.md` for the architecture options.

## Implemented API prototype

- `GET /v27.0/me?fields=user_id,username` — identify the connected account.
- `GET /v27.0/{ig-user-id}/conversations?platform=instagram&fields=id,participants,updated_time&limit=50` — list supported conversations.
- `GET /v27.0/{conversation-id}/messages?fields=id,created_time,from,to,message,attachments&limit=50` — load recent messages.
- `POST /v27.0/{ig-user-id}/messages` — user-initiated text reply.

These are prototype request shapes, not live-account verification. Recheck
current fields, supported edge behavior, paging, permissions, rate limits,
recipient eligibility, and messaging-window rules against the active Meta
documentation before release.

## Required login flow — not implemented yet

The current token textbox is a development bootstrap only. It is not the
required end-user sign-in experience and must not be treated as complete login.

The official Business Login flow is:

1. Launch Meta's Instagram authorization URL in the system browser using the
   Instagram App ID, registered redirect URI, `response_type=code`, requested
   scopes, and a cryptographically random `state`.
2. Receive the one-time authorization code at the exact registered redirect
   URI and validate `state`. The code is short-lived and single-use.
3. Exchange the code at `https://api.instagram.com/oauth/access_token` for a
   short-lived token.
4. Exchange the short-lived token at
   `https://graph.instagram.com/access_token` for a long-lived token.
5. Refresh eligible long-lived tokens using
   `https://graph.instagram.com/refresh_access_token` before expiry.
6. Store the final user token in the Windows app using DPAPI user-scope
   protection and send it to `graph.instagram.com` only as a bearer token.

**The Instagram App Secret must not be embedded in the Windows executable or
stored on the client device.** Meta's documentation explicitly says the
long-lived token exchange must run in server-side code and that the App Secret
must never be exposed in client-side code or an app binary. The authorization
code exchange also requires the App Secret.

A confidential token-exchange broker is therefore required for a distributable
OAuth sign-in flow. It should exchange authorization codes/tokens and hand the
user token back to the native app through a short-lived, single-use handoff.
It must not proxy message traffic or store message/contact content. The broker
introduces a new trust boundary and requires explicit architecture approval,
retention rules, and security review before it is built.

## Current temporary token handling

- The prototype accepts a Meta-issued token pasted by the developer/user.
- The prototype stores that token in a DPAPI user-scope encrypted file under
  `%LOCALAPPDATA%\InstaDM`.
- The prototype sends it as an Authorization bearer header to Meta.
- This is a developer bootstrap, not a substitute for interactive login.
- Never put the token or App Secret in source, URLs, logs, settings JSON, CI,
  screenshots, Git history, or issue/PR text.

## References

- Meta Business Login for Instagram:
  https://developers.facebook.com/documentation/instagram-platform/instagram-api-with-instagram-login/business-login
- Meta Instagram API with Instagram Login:
  https://developers.facebook.com/documentation/instagram-platform/instagram-api-with-instagram-login
- Meta Instagram API collection (limitations, including no group messaging):
  https://www.postman.com/meta/instagram/documentation/6yqw8pt/instagram-api

These references evolve. Check them again before implementation and release.
