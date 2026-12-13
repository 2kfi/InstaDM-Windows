# Security Policy

## Reporting a vulnerability

Open a private GitHub security advisory where possible. Do not put secrets or account information in a public issue or pull request.

Never include:
- Instagram passwords or 2FA codes
- Meta access tokens, refresh tokens, app secrets, or Authorization headers
- Message text, usernames, participant IDs, media, or account screenshots
- Packet captures, HAR files, raw API response bodies, or local app-data files

Describe problems using synthetic API payloads and fake identifiers.

## Scope

In scope: native WinUI views, Meta API request handling, token storage, local settings, dependency/build configuration, and privacy/security documentation.

The application uses Meta's documented Instagram Messaging API with Instagram Login. It does not embed the Instagram website, inspect DOM content, or use private/reverse-engineered endpoints.

## Token and message handling

- Access tokens are stored at rest using Windows DPAPI user-scope protection.
- Tokens must never appear in query strings, settings JSON, logs, diagnostics, support bundles, Git history, or CI.
- Message data is fetched directly from Meta and held in memory for display; it is not persisted or logged by the application.
- No third-party backend, proxy, analytics, telemetry, cloud sync, or crash upload is permitted.

## Supported accounts

The official API supports eligible Professional Instagram accounts (Business or Creator), not ordinary personal consumer accounts. Report API permission and access issues without including token or account data.
