# Phase 3 — Authentication and tenant security foundation record

Date: 2026-12-03
Branch: work/legacy-mysql-local-setup
Decision: ADR-0001 approved by owner on 2026-12-02 (ASP.NET Core Identity + first-party secure cookies).

## Implemented in the API scaffold

- Registered ASP.NET Core cookie authentication as the default authentication scheme.
- Configured an HttpOnly, Secure-only, SameSite=Lax __Host- authentication cookie, root path, eight-hour expiry and sliding expiration.
- Configured API-friendly authentication challenge/forbid responses (401/403; no HTML redirects).
- Added a fallback authorization policy requiring an authenticated user.
- Added an authenticated GET endpoint at /security/antiforgery-token. It stores the antiforgery cookie and returns the request token for the X-CSRF-TOKEN header.
- Added middleware that validates antiforgery tokens on authenticated unsafe methods (POST, PUT, PATCH, DELETE and other non-safe methods); failed validation returns HTTP 400 before endpoint execution. Safe methods bypass validation; unauthenticated requests continue to authorization and are not converted into CSRF errors.
- Configured the antiforgery cookie as Secure-only, HttpOnly, SameSite=Strict and Path=/.
- Corrected middleware order to authentication → antiforgery validation → tenant resolution → authorization → module entitlement.
- Added a server-side ITenantMembershipStore contract. Tenant resolution now requires a stable authenticated user identifier and validates the claimed tenant against this store before resolving request tenant context. Request-supplied X-Tenant-ID is not used as authority.
- Registered a deny-all membership store by default. This deliberately blocks all tenant-scoped endpoints until an authoritative persistent membership store is implemented; it is a secure bootstrap, not production membership functionality.
- Explicitly marked only the health and root informational endpoints anonymous.
- Removed permissive cross-origin CORS configuration. The approved browser architecture uses same-origin /api routing/proxying; do not introduce credentialed cross-origin cookies without a separate security review.

## Automated verification evidence

- Workflow run #93 (46834780082): API build PASS; React/TypeScript build PASS; MySQL 8.4 / EF Core 10 compatibility PASS. API tests initially failed at compile time due to missing RedirectContext constructor arguments.
- Corrected baseline verification in workflow run #98 (46838234061): all four jobs PASS, including API authentication/tenancy tests, API build, web build and MySQL provider smoke test.
- Workflow run #102 (47088769181) passed all four jobs for the preceding middleware/API update.
- Added CSRF middleware tests for safe methods, invalid-token rejection, valid-token continuation and unauthenticated requests. Added a real API integration test for authenticated antiforgery token issuance and Secure/HttpOnly/SameSite cookie attributes.
- Latest tenant membership tests cover active membership, inactive/nonmember rejection, missing stable user identifier and ignored spoofed tenant header.
- Tenant membership, its latest tests, and the token-issuance integration test were committed after run #102. CI for the current branch head has not yet been confirmed; these changes remain NOT VERIFIED until a workflow run checks out the current commit and passes.

## Deliberate non-claims / remaining work

- This is the security pipeline foundation, not a complete sign-in system. There are no Identity user tables/store, registration, invitation, login, logout, password reset, email verification, MFA, or session-revocation endpoints yet.
- No authentication cookie can be issued through a user-facing sign-in flow until the ASP.NET Core Identity store and credential workflows are implemented.
- The MySQL EF Core provider package licensing/maintenance review remains a prerequisite before production adoption of that provider for Identity persistence.
- The deny-all tenant membership store is intentionally nonfunctional for tenant access. It must be replaced only by a tested, authoritative persistent membership implementation; never by trusting a tenant claim alone.
- The current module entitlement store is also deny-all bootstrap behavior; no module should be exposed until a persistent, platform-admin-controlled entitlement store is implemented and tested.
- Secure-only cookies require HTTPS, including local development. Do not weaken the __Host- cookie security flags to make plain HTTP work.

## Remaining Phase 3 gates

- Run CI against the current branch head and fix any failures. Latest membership and token-issuance changes are NOT VERIFIED until this passes.
- Add a real API unsafe-method endpoint in the integration test host and verify missing/invalid tokens are rejected while valid cookie/header token pairs are accepted through the complete middleware pipeline.
- Implement and test the persistent tenant membership store, including active/inactive status, user-to-tenant boundaries, multi-tenant membership selection, revocation behavior and concurrency. Current deny-all store must remain until this is ready.
- Complete the MySQL provider legal/licensing and maintenance/support review before selecting it for Identity persistence.
- Only after these gates should Identity persistence and credential workflows be implemented. Phase 3 remains IN PROGRESS.
