# Phase 3 — Authentication and tenant security foundation record

Date: 2026-12-04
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
- Added CSRF middleware unit tests for safe methods, invalid-token rejection, valid-token continuation and unauthenticated requests.
- Added HTTP-pipeline integration coverage against the real application pipeline: authenticated unsafe request without a token returns 400; an invalid request token returns 400; a matching antiforgery cookie/request-header pair passes validation and reaches endpoint routing (the GET-only token endpoint then correctly returns 405 to POST).
- Added an integration test for authenticated antiforgery token issuance and Secure/HttpOnly/SameSite cookie attributes.
- Latest tenant membership tests cover active membership, inactive/nonmember rejection, missing stable user identifier and ignored spoofed tenant header.
- Workflow run #128 (47096966622) completed successfully with all four jobs PASS: API build, API authentication/tenancy tests, React/TypeScript build and MySQL 8.4 / EF Core 10 compatibility smoke test.
- Workflow run #130 (47315966212), for commit 5d3ffbd0bb261fccfee8d4be6b7de916461fe0e7, verified the latest HTTP-pipeline CSRF tests: API authentication/tenancy test job PASS (23 passed, 0 failed), API build PASS and React/TypeScript build PASS. The full run subsequently completed successfully (conclusion: success).

## Deliberate non-claims / remaining work

- This is the security pipeline foundation, not a complete sign-in system. There are no Identity user tables/store, registration, invitation, login, logout, password reset, email verification, MFA, or session-revocation endpoints yet.
- No authentication cookie can be issued through a user-facing sign-in flow until the ASP.NET Core Identity store and credential workflows are implemented.
- Microting.EntityFrameworkCore.MySql 10.0.14 is now the owner-approved preferred provider (ADR-007); its legal/dependency-closure and maintenance/support qualification remains a prerequisite before production adoption for Identity persistence.
- The deny-all tenant membership store is intentionally nonfunctional for tenant access. It must be replaced only by a tested, authoritative persistent membership implementation; never by trusting a tenant claim alone.
- The current module entitlement store is also deny-all bootstrap behavior; no module should be exposed until a persistent, platform-admin-controlled entitlement store is implemented and tested.
- Secure-only cookies require HTTPS, including local development. Do not weaken the __Host- cookie security flags to make plain HTTP work.

## Remaining Phase 3 gates

- Complete and record the full CI run #130, including the MySQL compatibility job; All four jobs in run #130 are now PASS: API build, API authentication/tenancy tests (23 passed, 0 failed), React/TypeScript build and MySQL 8.4 / EF Core 10 compatibility smoke test.
- Implement and test the persistent tenant membership store, including active/inactive status, user-to-tenant boundaries, multi-tenant membership selection, revocation behavior and concurrency. Keep the deny-all store until an authoritative implementation is ready.
- Complete and record the MySQL provider legal/licensing and maintenance/support review before production use for Identity or tenant-membership persistence. Provider preference has been selected in ADR-007; production qualification remains gated.
- Only after these gates should Identity persistence and credential workflows be implemented. Phase 3 remains IN PROGRESS.


## Verification update — 2026-12-05 (workflow #153)

- Workflow run [#153](https://github.com/haseeb1984/JunctionLMS/actions/runs/47484662364), for commit `c6f06aa84f0845ccc9be7d31bec80691f9e21f2a`, completed successfully with all four jobs PASS.
- API authentication and tenancy tests: PASS.
- ASP.NET Core API (.NET 10) restore/build: PASS.
- React/TypeScript production build: PASS.
- MySQL 8.4 / EF Core 10 provider job: PASS for both isolated provider harnesses.
- The Microting NuGet signature verification step now fails the job if the package is missing or verification exits non-zero. This enforcement is verified by workflow #153; the preceding run #151 had a successful signature check but its shell step did not enforce a non-zero exit code.
- The Microting restore inventory reported 15 resolved packages with explicit MIT license expressions and no missing license metadata in the isolated harness dependency closure. This is automated metadata screening, not a legal determination.
- Tenant membership remains deny-all by design. No persistent membership store, Identity user store, credential workflows or production MySQL provider integration is implemented.
- Phase 3 remains IN PROGRESS. The preferred provider is now selected by explicit owner approval in ADR-007. Production rollout remains gated on documented legal/dependency-closure and maintenance/support qualification. Do not bypass this gate.


## Module entitlement middleware verification — 2026-12-05

Added focused middleware tests in `modern/api/JunctionLms.Tests/TenantModuleEntitlementMiddlewareTests.cs`:
- module-protected endpoint with unresolved tenant fails closed (403) without querying entitlement storage;
- disabled module fails closed (403);
- enabled module proceeds only after authoritative store approval;
- endpoint without module requirement continues without an entitlement lookup;
- request-aborted cancellation token is forwarded to the entitlement store.

Commit: `dac62260c2c8cf783f3bda61517609d267e86dbd`.
CI workflow run: [#171](https://github.com/haseeb1984/JunctionLMS/actions/runs/47485335399) — pending at documentation time. Do not mark these new tests as passed until this run completes.


## Antiforgery token cache protection — 2026-12-05

- The authenticated `/security/antiforgery-token` endpoint now sets `Cache-Control: no-store` and `Pragma: no-cache`. Request tokens are session-specific and must not be retained by browsers, shared proxies or CDNs.
- The HTTP integration test asserts both response headers in addition to token issuance and secure cookie attributes.
- API implementation commit: `4a4753a0b1b9719fe4dc16e79baebc5e457fe81b`.
- Test commit: `4d380ab9c5899f559f78fc63f8a7bdf2d1c96d1f`.
- CI workflow #179: https://github.com/haseeb1984/JunctionLMS/actions/runs/47486186370 — IN PROGRESS at documentation time. Do not claim the new test has passed until the workflow completes.


## Cache-control assertion correction — 2026-12-05

- First verification run #179 (commit `4d380ab9c5899f559f78fc63f8a7bdf2d1c96d1f`) exposed a test expectation mismatch: ASP.NET Core antiforgery token issuance also contributes a `no-cache` directive, so the parsed Cache-Control value was `no-store, no-cache`, not the single literal `no-store`.
- The implementation was correct; the test was tightened to assert the semantic directives `CacheControl.NoStore` and `CacheControl.NoCache` rather than exact header serialization.
- Corrected test commit: `6a9fac7281d0364872c4ef45667d0d0bd6ba0f33`.
- Corrected CI workflow #183: https://github.com/haseeb1984/JunctionLMS/actions/runs/47486276452 — queued at documentation time. Previous run #179 API test job failed (24 passed, 1 failed); do not mark this change as verified until #183 completes.


## Tenant membership cancellation propagation — 2026-12-05

- Added an integration-foundation unit test proving `TenantResolutionMiddleware` forwards `HttpContext.RequestAborted` unchanged to `ITenantMembershipStore.IsActiveMemberAsync`.
- This prevents a future persistent membership lookup from continuing unnecessary database work after the client disconnects or the request is cancelled.
- Test commit: `aa29e8bfe842daff45893fc27be82b2132dd1c03`.
- CI verification for preceding cache-control correction: workflow #183 https://github.com/haseeb1984/JunctionLMS/actions/runs/47486276452 — all four jobs PASS, including API tests and MySQL/Microting compatibility.
- The cancellation-propagation test is a subsequent commit and its own CI run has not yet been observed; treat this new test as pending verification until CI reports its result.


## Default tenant-membership fail-closed verification — 2026-12-05

- Added a service-registration test resolving the actual default `ITenantMembershipStore` from the application service provider and asserting that an arbitrary user/tenant pair is denied.
- This guards against accidental replacement of the secure bootstrap implementation with permissive behavior before authoritative persistent membership storage is approved and implemented.
- Test commit: `4a7c677dfbd0d452274555f9cce7998dcd4093c8`.
- CI #187 https://github.com/haseeb1984/JunctionLMS/actions/runs/47486402809 completed successfully: API build, API authentication/tenancy tests, React/TypeScript build, and isolated MySQL 8.4/Microting EF Core 10 compatibility all PASS.
- The newly added default-store test is covered by CI #191, which was queued/running at documentation time; do not mark that individual test verified until its workflow completes.


## Host-only cookie configuration verification — 2026-12-05

- Added explicit authentication-cookie option assertions for the `__Host-` requirements: `Domain` is unset, `Path=/`, Secure-only transport and HttpOnly; also verifies the cookie is marked essential and retains SameSite=Lax and the configured eight-hour sliding lifetime.
- Added antiforgery-cookie option assertions for no `Domain`, root path, Secure-only, HttpOnly and SameSite=Strict.
- Test commit: `d1103b4f9b95ce7ff1b4bb44fa3b7fbba886577b`.
- CI workflow #195: https://github.com/haseeb1984/JunctionLMS/actions/runs/47486641189 — all four jobs completed successfully: API authentication/tenancy tests, ASP.NET Core API build, React/TypeScript web build, and isolated MySQL 8.4 / EF Core 10 Microting compatibility and package signature checks.
- The CI result verifies configuration-level invariants. There is not yet a user-facing sign-in flow that emits an authentication cookie; do not describe cookie issuance, login or session lifecycle as implemented.

## Current Phase 3 status

- The default tenant-membership deny-all test and host-only cookie configuration tests have passed their respective CI runs (#191 and #195).
- The API remains an authentication/security foundation only; persistent Identity and tenant-membership stores remain gated by the written Microting licensing/dependency and maintenance/support qualification.
- Phase 3 remains IN PROGRESS. No Phase 4 work or merge to main is authorized by this verification.


## Module entitlement default-store fail-closed verification — 2026-12-05

- Added a service-registration regression test that calls `AddTenantModuleEntitlements()`, resolves the actual registered `ITenantModuleEntitlementStore` from a DI provider, and verifies an arbitrary tenant/module pair is denied by default.
- Test commit: `901d34e9a525603fcce5425add3e0783c9633c9a`.
- CI workflow #198: https://github.com/haseeb1984/JunctionLMS/actions/runs/47487166177 — all four jobs PASS: API authentication/tenancy tests, API build, React/TypeScript build, and isolated MySQL 8.4 / EF Core 10 Microting compatibility with package signature verification.

## Phase 3 gate clarification — supersedes older checklist wording

- Persistent tenant membership and persistent module entitlements are deliberately **not** prerequisites to close the architecture/security foundation slice while the provider legal/support qualification is unresolved. The secure deny-all implementations remain active.
- The old checklist item suggesting immediate implementation of persistent membership before the provider qualification gate is superseded by ADR-007 and the provider review document.
- The remaining authentication work is not authorized to bypass the Microting legal/dependency-closure and maintenance/support review. No login workflow, persistent Identity store, tenant membership database or production provider integration is claimed complete.
- Phase 3 remains IN PROGRESS; these CI results do not constitute phase sign-off or authorization to begin Phase 4.


## Corrected module entitlement test verification — 2026-12-05

- The CI merge-ref compile error was traced to a missing `using Microsoft.Extensions.DependencyInjection;` in `TenantModuleEntitlementMiddlewareTests.cs`. The namespace import was added in corrective commit `9ce2e62a1ad95fa1c64cd24e5d1f648e63afbe0a`.
- Modern workflow [#47490123365](https://github.com/haseeb1984/JunctionLMS/actions/runs/47490123365) on that exact commit completed successfully: all four jobs PASS (API authentication/tenancy tests, ASP.NET Core API build, React/TypeScript web build, and MySQL 8.4 / EF Core 10 Microting compatibility including package signature verification).
- A second modern workflow [#47490118187](https://github.com/haseeb1984/JunctionLMS/actions/runs/47490118187) on the same commit also completed with all four jobs PASS.
- Legacy SeekerGateway workflow [#47490123388](https://github.com/haseeb1984/JunctionLMS/actions/runs/47490123388) on the same commit completed successfully.
- This confirms the corrective compile fix and current CI state; it does not close Phase 3, qualify Microting for production, implement persistent Identity/tenant membership, or authorize Phase 4.


## Ambiguous identity-claim rejection — 2026-12-05

- `TenantResolutionMiddleware` now requires exactly one `tenant_id` claim. Multiple tenant selectors are rejected with 403 before the membership store is queried or tenant context is resolved.
- Stable user identity is accepted from `ClaimTypes.NameIdentifier` and/or `sub` only when the combined non-duplicate values resolve to exactly one nonblank identifier. Conflicting identifiers are rejected with 403 before membership lookup.
- Added regression tests for duplicate tenant claims and conflicting stable user identifiers. Existing active-membership, inactive-membership, missing-identifier, spoofed-header and cancellation-propagation tests remain in the same suite.
- Implementation commit: `13171fdae70608791f148bd90a0c369044d33651`.
- Test commit: `b07bd974f1f733d8bb0ca7925f6c3115166f8884`.
- Modern CI workflow [#47525540510](https://github.com/haseeb1984/JunctionLMS/actions/runs/47525540510): all four jobs PASS (API authentication/tenancy tests, .NET 10 API build, React/TypeScript build, MySQL 8.4 / EF Core 10 compatibility).
- Legacy workflow [#47525540524](https://github.com/haseeb1984/JunctionLMS/actions/runs/47525540524): PASS.
- A follow-up comment-only clarification is commit `a00d25a37db449fd7ee6a6c64a420cef432ae46e`; its modern workflows are still running at the time of this note.

