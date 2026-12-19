# Phase 3 — API authentication, tenant and module security foundation

**Status:** DESIGN COMPLETE; implementation and tests PENDING authentication-mechanism decision  
**Date:** 2026-11-29  
**Scope:** Modern ASP.NET Core API scaffold only. This checklist is not a claim of implemented or verified security.

## Evidence-based scaffold findings

1. Program.cs registers AddAuthorization(), but no authentication scheme or AddAuthentication(...) registration is present.
2. The pipeline does not call UseAuthentication().
3. UseAuthorization() currently runs before UseTenantResolution(). Any authorization policy/handler that depends on the resolved tenant would therefore execute before tenant context is established.
4. TenantResolutionMiddleware checks HttpContext.User and a tenant_id claim only for endpoints marked with RequireTenantAttribute; it returns 401 for an unauthenticated principal and 403 for a missing/invalid/empty tenant claim.
5. TenantModuleEntitlementMiddleware requires a resolved tenant for endpoints marked with RequireModuleAttribute, then consults ITenantModuleEntitlementStore.
6. DenyAllTenantModuleEntitlementStore safely denies every module by default. It is a bootstrap fail-closed implementation, not a persistent platform entitlement service.
7. The currently mapped root and health endpoints are scaffold operations; no protected school/business endpoint is present. Do not infer that tenant isolation or authentication is production-ready.

## Required pipeline design before protected endpoints

After selecting and approving the actual authentication mechanism, the intended request sequence is:

1. Routing selects the endpoint and its metadata.
2. CORS policy executes where required.
3. Authentication validates credentials/tokens and establishes a trusted principal.
4. Tenant resolution validates the authenticated principal's trusted tenant identity for tenant-required endpoints.
5. Authorization evaluates endpoint policies with the authenticated principal and resolved tenant context available.
6. Module entitlement enforcement checks the platform-managed module allocation for the resolved tenant.
7. Endpoint executes.

The exact middleware arrangement must be confirmed against the selected ASP.NET Core authentication/authorization design and integration tests. Do not trust tenant IDs from request bodies, query strings, route values or arbitrary client headers. The tenant claim must originate from a validated, trusted identity issuer. Platform Super Admin allocation remains authoritative; School Admin cannot self-enable modules.

## Required test matrix

| ID | Scenario | Expected result |
|---|---|---|
| API-AUTH-001 | Anonymous request to an authenticated endpoint | 401; endpoint handler not invoked |
| API-AUTH-002 | Invalid, expired or incorrectly signed credential | 401; endpoint handler not invoked |
| API-TEN-001 | Authenticated principal reaches a tenant-required endpoint without tenant_id | 403; endpoint handler not invoked |
| API-TEN-002 | tenant_id is malformed or empty GUID | 403; endpoint handler not invoked |
| API-TEN-003 | Valid trusted tenant claim | Request-scoped tenant context resolves to that tenant |
| API-TEN-004 | Client supplies a different tenant ID in body/query/header | It cannot override the authenticated tenant context |
| API-TEN-005 | Two requests for different tenants execute concurrently | Each request sees only its own scoped tenant context |
| API-TEN-006 | Public endpoint without tenant metadata | No tenant context is fabricated or required |
| API-MOD-001 | Module-required endpoint with no resolved tenant | 403; endpoint handler cannot run |
| API-MOD-002 | Resolved tenant with module disabled | 403; endpoint handler not invoked |
| API-MOD-003 | Resolved tenant with module enabled by authoritative platform store | Request may proceed subject to normal authorization |
| API-MOD-004 | School Admin attempts to alter its own entitlement | Denied; no tenant-admin self-grant path |
| API-MOD-005 | Entitlement store cancellation/failure | Request fails closed; no implicit allow |
| API-PIPE-001 | Tenant-aware authorization policy executes | It observes tenant context already resolved |
| API-PIPE-002 | Protected endpoint is missing required tenant/module metadata | Architecture test or endpoint convention check flags the configuration |

## Implementation and verification gates

- [ ] Select and document the authentication mechanism, token/cookie validation settings, trusted issuer/audience, key rotation and secret handling.
- [ ] Configure authentication services and middleware; do not invent or hard-code signing secrets.
- [ ] Correct middleware order so authentication precedes tenant resolution and tenant-aware authorization.
- [ ] Confirm all protected endpoint conventions require the appropriate authorization, tenant and module metadata.
- [ ] Keep module entitlements fail-closed until a platform-managed authoritative store is implemented and verified.
- [ ] Add automated unit tests for tenant context and middleware decision paths.
- [ ] Add API integration tests for every matrix row above, including cross-tenant negative cases.
- [ ] Verify no tenant ID can be selected or changed by school-admin-controlled request data.
- [ ] Run API build, test suite and relevant security regression tests in CI; record run URLs and artifacts.
- [ ] Update architecture and operator documentation; obtain Phase 3 sign-off before Phase 4.

## Current execution status

The repository's Modern and independent legacy GitHub Actions workflows have repeatedly failed before job steps start (job records have no executed steps/logs). Therefore this checklist is a static design/test plan only. No API build, authentication integration test or tenant-isolation test is claimed as run or passed. Do not begin protected feature implementation until CI execution is restored and the foundation is implemented and verified.


## CI evidence refresh — 2026-11-30

A fresh repository Actions read after the checklist commits found:

- Modern scaffold workflow run [46259518576](https://github.com/haseeb1984/JunctionLMS/actions/runs/46259518576), head SHA `a0a99f38ae9eff98edbf0dbba3e1707e46e0b155`: API, Web and MySQL jobs all completed with failure and `steps: null`.
- Independent legacy workflow run [46259518593](https://github.com/haseeb1984/JunctionLMS/actions/runs/46259518593), same head SHA: build job completed with failure and `steps: null`.
- These are pull-request runs associated with PR #6. They still provide no executed step, compiler output or application test result. The platform/runner root cause remains unknown.
- The working branch currently points to `a0a99f38ae9eff98edbf0dbba3e1707e46e0b155`. No workflow dispatch was possible through the connected GitHub actions.
- Consequently all build, restore, MySQL runtime and API security tests remain NOT RUN / NOT VERIFIED. This refresh changes evidence only; it does not pass or close any Phase 3 gate.


## CI recovery update — 2026-12-02

- CI execution is now working for the Modern scaffold. Run [46825050381](https://github.com/haseeb1984/JunctionLMS/actions/runs/46825050381) passed the API restore/build, Web production build and isolated MySQL 8.4 / EF Core 10 compatibility smoke test.
- This removes the prior CI availability blocker for implementing and testing this checklist.
- No authentication scheme has been selected or configured. The product requirements/architecture must establish the approved identity issuer and credential model before adding token validation, signing keys, issuer/audience values or cookie/session behavior. Do not hard-code secrets or invent a local identity provider.
- The middleware-order issue remains present in Program.cs: authorization currently executes before tenant resolution, and no authentication middleware is configured. No security behavior is claimed as implemented or tested.
- Next Phase 3 work is to reconcile the approved identity requirements, document the authentication decision, implement authentication → tenant resolution → tenant-aware authorization → module entitlement ordering, and add the listed negative integration tests. Keep module entitlements fail-closed until the authoritative platform-managed store exists.
- CI result validates only the existing scaffold builds and isolated MySQL probe; it does not validate authentication, tenant isolation, module entitlements, production database integration or hosting.
