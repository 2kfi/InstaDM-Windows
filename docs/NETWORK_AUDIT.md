# InstaDM for Windows — Network Audit

Status: METHOD DEFINED — native API runtime audit not executed yet.

The native application replaces the embedded web client with direct HTTPS
requests to Meta's official Instagram API. This document defines the expected
network boundary; it does not claim runtime verification has completed.

## Expected app-owned traffic

- **Allowed:** HTTPS API requests to \`graph.instagram.com\` for profile,
  conversation, and message operations supported by the current feature set.
- **Not allowed:** Instagram website pages, WebView2/Edge runtime traffic,
  Facebook Graph API traffic not required by Instagram Login, third-party API
  providers, app-controlled backends, proxy/relay hosts, telemetry, analytics,
  remote logging, cloud sync, or automatic updates.

Access tokens must be sent only in the Authorization bearer header and never
as query parameters.

## Repeatable method

1. Start with a clean Windows test environment and a Release build.
2. Use a dedicated Meta test app and eligible test Professional account only
   with explicit user consent. Never capture payloads or credentials.
3. Observe process tree and outbound destination metadata only (process,
   hostname, port, coarse timestamp). Do not record message text, usernames,
   tokens, headers, full URLs, or response bodies.
4. Exercise profile validation, inbox refresh, conversation selection, and a
   user-initiated text reply.
5. Confirm all app-originated API traffic reaches the approved Meta hostname
   over HTTPS and no third-party destination is contacted.
6. Confirm disconnect removes the local encrypted token and shutdown ends
   app-owned requests.
7. Delete raw traces after extracting sanitized destination findings.

## Findings

### A. Meta Instagram API endpoints

None recorded yet — expected: \`graph.instagram.com\`. Validate against the
actual API version and permissions used by the release build.

### B. Non-Meta app-owned destinations

None recorded yet. Any unexpected destination is a release blocker until
explained and removed or explicitly reviewed.

### C. Independent OS activity

Windows OS activity is not considered app-owned traffic only when the app did
not launch it and did not provide it with account data. Do not use OS activity
to excuse a connection initiated by the application.

## Current request configuration

- API host: \`https://graph.instagram.com/\`
- Graph API version: \`v27.0\`
- Authentication: Authorization bearer header.
- Token storage: DPAPI user scope, local app-data directory.
- No browser runtime or embedded website is used.

## Limitations

Static scans and synthetic HttpClient tests cannot prove runtime network
behavior. Complete the Windows Release audit before publishing a release.
