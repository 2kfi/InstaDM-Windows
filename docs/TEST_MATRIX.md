# InstaDM for Windows — Test Matrix

Status legend: \`PASS\` | \`FAIL\` | \`NOT RUN\` |
\`NOT RUN - WINDOWS ENVIRONMENT REQUIRED\` | \`MANUAL ONLY\`

All automated tests use synthetic tokens, fake HTTP handlers, and fabricated
responses. No test signs into Instagram or accesses real account data.

## 1. Core API client tests

| Area | Cases | Status |
| --- | --- | --- |
| Profile | Parse Instagram Login profile; reject incomplete profile | NOT RUN |
| Conversations | Parse conversation IDs, participants, usernames, timestamps | NOT RUN |
| Messages | Incoming/outgoing direction; attachment placeholder; timeline order | NOT RUN |
| Send | Text payload; bearer header; token absent from URL | NOT RUN |
| Errors | HTTP status errors; malformed/non-JSON responses | NOT RUN |
| Network boundary | Fixed HTTPS Meta base host; injected fake handler | NOT RUN |

## 2. Local settings and token storage

| Area | Cases | Status |
| --- | --- | --- |
| Settings | Default load, normalization, atomic local save, reset | Existing tests — NOT RUN |
| DPAPI | User-scope protection, reload, invalid/corrupt blob handling | NOT RUN - WINDOWS ENVIRONMENT REQUIRED |
| Disconnect | Encrypted token file removed; HttpClient disposed | NOT RUN - WINDOWS ENVIRONMENT REQUIRED |
| Shutdown | App releases client and clears app-held references | NOT RUN - WINDOWS ENVIRONMENT REQUIRED |

## 3. Native UI — Windows required

| Area | Status |
| --- | --- |
| WinUI build and XAML compilation | NOT RUN - WINDOWS ENVIRONMENT REQUIRED |
| Inbox selection/filter interactions | NOT RUN - WINDOWS ENVIRONMENT REQUIRED |
| Message timeline alignment/scrolling | NOT RUN - WINDOWS ENVIRONMENT REQUIRED |
| Text send and refresh flow with Meta test account | MANUAL ONLY |
| Settings connect/disconnect validation | NOT RUN - WINDOWS ENVIRONMENT REQUIRED |
| Keyboard shortcuts, DPI, light/dark theme, accessibility | NOT RUN - WINDOWS ENVIRONMENT REQUIRED |

## 4. Security and network audit

| Area | Status |
| --- | --- |
| Static privacy scan | NOT RUN |
| No token in URL/query or logs | NOT RUN |
| Release network destination audit | NOT RUN - WINDOWS ENVIRONMENT REQUIRED |
| Dependency/license review | NOT RUN |
| Secret/history scan | NOT RUN |

## 5. Manual account acceptance — only with explicit user consent

Eligible Professional test account only. Never provide real access tokens to an
agent/model or put account data in issue/PR comments. User enters the token
locally in the app. Test connection, inbox listing, opening a conversation,
receiving messages, user-initiated text replies, invalid/expired permission,
disconnect, and reconnect.
