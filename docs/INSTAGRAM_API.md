# Instagram API integration

## Current integration

InstaDM uses Meta's documented Instagram API with Instagram Login, directly from the Windows app. The request host is `graph.instagram.com`; the API version is `v27.0`.

The current native inbox needs these Instagram Login permissions:

- `instagram_business_basic` — identify the connected Professional account.
- `instagram_business_manage_messages` — list conversations, read messages, and send replies.

Meta's current Instagram API separates Instagram Login from the Facebook Login flow. Do not copy Facebook Page requirements from the Facebook Login docs into the Instagram Login flow. The correct supported account class for the Messaging API is an eligible Professional account (Business or Creator); personal consumer accounts are not supported.

## Implemented API edges

- `GET /v27.0/me?fields=user_id,username` — identify the connected Instagram account.
- `GET /v27.0/{ig-user-id}/conversations?platform=instagram&fields=id,participants,updated_time&limit=50` — list conversations.
- `GET /v27.0/{conversation-id}/messages?fields=id,created_time,from,to,message,attachments&limit=50` — load a conversation's recent messages.
- `POST /v27.0/{ig-user-id}/messages` — user-initiated text reply using a recipient ID and message text.

The exact fields/scopes must be rechecked against the current Meta documentation and app configuration before release. Permissions, access levels, app review, rate limits, recipient eligibility, and conversation-window requirements remain Meta-controlled.

## Token handling

- The first UI flow accepts a token issued by the user's Meta developer app.
- Store the token using Windows DPAPI user-scope protection under `%LOCALAPPDATA%\\InstaDM`.
- Send the token only as an Authorization bearer header to `graph.instagram.com`.
- Never place the token in URL parameters, settings JSON, logs, diagnostics, CI, or Git.
- Do not collect Instagram passwords or 2FA codes.
- OAuth redirect onboarding and token refresh are not implemented in the initial migration.

## References

- Meta Instagram API documentation: https://developers.facebook.com/docs/instagram-platform/instagram-api-with-instagram-login/
- Instagram Messaging API overview: https://developers.facebook.com/docs/instagram-platform/instagram-api-with-instagram-login/messaging-api/
- Meta Instagram API changelog: https://developers.facebook.com/docs/instagram-platform/changelog/

These docs evolve. Verify the latest reference, permission names, API version, fields, and endpoint behavior before a release; do not treat synthetic tests as proof of live API compatibility.
