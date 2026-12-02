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

## Automated verification evidence

Workflow run #93 (46834780082) on commit 8851585e5828aae0ac517e6122e2c823c531a124 completed:
- ASP.NET Core API (.NET 10) build: PASS.
- React and TypeScript web build: PASS.
- MySQL 8.4 / EF Core 10 compatibility smoke test: PASS.
- API authentication and tenancy tests: FAIL at compile time because the two RedirectContext test instances omitted required AuthenticationProperties and target URL constructor arguments.

The test-constructor issue was corrected in commit 8e67be07bf6a768d7f4ea3da063d11f76bdbb651. A successful rerun of the corrected test suite is still required; the authentication foundation remains NOT VERIFIED until then.

## Deliberate non-claims / remaining work

- This is the authentication pipeline foundation, not a complete sign-in system. There are no Identity user tables/store, registration, invitation, login, logout, password reset, email verification, MFA, session-revocation endpoints, or antiforgery-token issuance endpoint yet.
- No authentication cookie can be issued through a user-facing sign-in flow until the ASP.NET Core Identity store and credential workflows are implemented.
- The MySQL EF Core provider package licensing/maintenance review is still a prerequisite before production adoption of that provider for Identity persistence.
- The current tenant middleware still reads tenant_id from the authenticated principal. A later identity implementation must issue that claim only from verified active tenant membership, never from untrusted request input. Multi-membership tenant switching needs an explicit server-side membership validation flow.
- The current module entitlement store is deny-all bootstrap behavior; no module should be exposed until a persistent, platform-admin-controlled entitlement store is implemented and tested.
- Secure-only cookies require HTTPS, including local development. Do not weaken the __Host- cookie security flags to make plain HTTP work.

## Remaining verification and implementation

- Required tests: anonymous fallback denial; explicit anonymous health/root; authenticated API success; unauthenticated challenge returns 401 without redirect; authorization forbid returns 403 without redirect; cookie flags and expiry; antiforgery validation on unsafe methods; tenant context resolved before authorization; cross-tenant membership spoofing denied; module entitlement fail-closed.
- Implement antiforgery token issuance and enforce token validation on unsafe methods before claiming CSRF protection is active.
- Implement server-side active tenant membership validation before tenant identity claims are trusted.
- Until the corrected test suite passes and remaining security controls are implemented and verified, Phase 3 remains open.
