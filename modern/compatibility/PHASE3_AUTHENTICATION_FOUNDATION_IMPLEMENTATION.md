# Phase 3 — Authentication foundation implementation record

Date: 2026-12-02
Branch: work/legacy-mysql-local-setup
Decision: ADR-0001 approved by owner on 2026-12-02 (ASP.NET Core Identity + first-party secure cookies).

## Implemented in the API scaffold

- Registered ASP.NET Core cookie authentication as the default authentication scheme.
- Configured an HttpOnly, Secure-only, SameSite=Lax __Host- authentication cookie, root path, eight-hour expiry and sliding expiration.
- Configured API-friendly authentication challenge/forbid responses (401/403; no HTML redirects).
- Added a fallback authorization policy requiring an authenticated user.
- Registered antiforgery services with the X-CSRF-TOKEN request header and a Secure, HttpOnly, SameSite=Strict __Host- antiforgery cookie.
- Corrected middleware order to authentication → tenant resolution → authorization → module entitlement.
- Explicitly marked only the health and root informational endpoints anonymous.
- Removed permissive cross-origin CORS configuration. The approved browser architecture uses same-origin /api routing/proxying; do not introduce credentialed cross-origin cookies without a separate security review.

## Deliberate non-claims / remaining work

- This is the authentication pipeline foundation, not a complete sign-in system. There are no Identity user tables/store, registration, invitation, login, logout, password reset, email verification, MFA, session-revocation endpoints, or antiforgery-token issuance endpoint yet.
- No authentication cookie can be issued through a user-facing sign-in flow until the ASP.NET Core Identity store and credential workflows are implemented.
- The MySQL EF Core provider package licensing/maintenance review is still a prerequisite before production adoption of that provider for Identity persistence.
- The current tenant middleware still reads tenant_id from the authenticated principal. A later identity implementation must issue that claim only from verified active tenant membership, never from untrusted request input. Multi-membership tenant switching needs an explicit server-side membership validation flow.
- The current module entitlement store is deny-all bootstrap behavior; no module should be exposed until a persistent, platform-admin-controlled entitlement store is implemented and tested.
- Secure-only cookies require HTTPS, including local development. Do not weaken the __Host- cookie security flags to make plain HTTP work.

## Verification status

- Source change committed; automated build and security tests are pending the CI run triggered by this change.
- Required tests: anonymous fallback denial; explicit anonymous health/root; authenticated API success; unauthenticated challenge returns 401 without redirect; authorization forbid returns 403 without redirect; cookie flags and expiry; antiforgery validation on unsafe methods; tenant context resolved before authorization; cross-tenant membership spoofing denied; module entitlement fail-closed.
- Until those tests pass, this foundation is implemented but NOT VERIFIED and Phase 3 remains open.