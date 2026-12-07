# Phase 3 — Architecture foundation security review

- Date: 2026-12-07
- Branch: `work/legacy-mysql-local-setup`
- Review scope: API authentication/antiforgery/tenant/module middleware foundation only
- Evidence commit reviewed: current branch implementation as of 2026-12-07
- CI evidence: modern workflow run #335, commit `501f7bcc9dfb4b21120f9d18230c1a67fb4832a5` (all four jobs PASS; 33 API tests PASS; isolated Identity/Microting prototype PASS)
- Status: PARTIAL REVIEW — no production authentication or tenant persistence is approved

## 1. Files inspected

- `modern/api/JunctionLms.Api/Program.cs`
- `modern/api/JunctionLms.Api/Security/AntiforgeryValidationMiddleware.cs`
- `modern/api/JunctionLms.Api/Tenancy/TenantResolutionMiddleware.cs`
- `modern/api/JunctionLms.Api/Tenancy/TenantContext.cs`
- `modern/api/JunctionLms.Api/Modules/TenantModuleEntitlementMiddleware.cs`
- `modern/api/JunctionLms.Api/Modules/ModuleServiceCollectionExtensions.cs`
- `modern/compatibility/PHASE3_IDENTITY_PERSISTENCE_DESIGN.md`
- `modern/compatibility/PHASE3_MICROTING_PRODUCTION_RISK_DECISION.md`

This is a focused review of the security foundation, not a complete source-code audit, penetration test, or deployment assessment.

## 2. Verified controls

1. Cookie authentication uses a host-only `__Host-` cookie with HttpOnly, Secure, SameSite=Lax, Path=/, eight-hour expiry and sliding expiration. Authentication challenges and access-denied responses are API-style 401/403 rather than redirects.
2. A fallback authorization policy requires authentication. Only the health and root informational endpoints are explicitly anonymous.
3. Antiforgery uses a separate HttpOnly, Secure, SameSite=Strict cookie and the `X-CSRF-TOKEN` request header. Authenticated unsafe methods are validated before endpoint execution; an invalid/missing token returns 400.
4. The antiforgery request-token endpoint requires authentication and sets `Cache-Control: no-store` and `Pragma: no-cache`.
5. Tenant resolution applies only to endpoints carrying `RequireTenantAttribute`. It rejects missing, malformed, empty or duplicate tenant claims; it also rejects absent or conflicting stable user identifiers.
6. Tenant membership is checked by the server-side `ITenantMembershipStore` before the request tenant context is resolved. The client-supplied `X-Tenant-ID` header is not used as authority.
7. Module entitlements are checked after authorization against a separate platform-controlled store. A module endpoint without a resolved tenant returns 403.
8. Tenant context cannot be changed to a different tenant once resolved during the request.
9. Default membership and module-entitlement stores deny access. Store exceptions do not permit the protected endpoint to proceed; tests in CI #313 cover fail-closed behavior and cancellation propagation.
10. Middleware ordering in `Program.cs` is authentication → antiforgery → tenant resolution → authorization → module entitlement enforcement.

## 3. Findings and required follow-up

### F-01 — Pre-authentication login CSRF is not yet implemented
- Severity: HIGH before any login endpoint is introduced.
- Current state: there are no login/logout/registration endpoints. The middleware intentionally skips antiforgery validation for unauthenticated requests.
- Required action: before adding login, implement an explicit login-CSRF defense suitable for the unauthenticated flow (for example, a pre-authentication antiforgery token or equivalent strict origin-bound design), then test login CSRF, logout CSRF and token rotation. Do not assume the current authenticated-request middleware covers login.

### F-02 — Persistent identity and tenant authority remain intentionally unavailable
- Severity: RELEASE BLOCKER.
- Current state: deny-all membership and module-entitlement stores remain the registered defaults; production API has no Identity persistence or account endpoints.
- Required action: preserve deny-all defaults until legal/operational provider gates are closed and a separately approved, tested persistence slice is implemented. Never substitute allow-all or frontend-controlled role/module data.

### F-03 — Deployment transport and reverse-proxy hardening is not evidenced
- Severity: HIGH before internet-facing deployment.
- Current state: cookies are Secure-only, but this review did not find configured HSTS, HTTPS redirection, or an explicit trusted-proxy/forwarded-headers policy in the API startup file.
- Required action: define and test HTTPS enforcement, HSTS policy, and trusted proxy configuration for each hosting profile (local/on-prem, VPS/shared hosting, Azure). Do not blindly trust forwarded headers from arbitrary clients; trust only configured proxy networks/addresses. Verify health checks and deployment probes continue to work over the chosen TLS topology.

### F-04 — Endpoint metadata composition must be enforced by conventions/tests
- Severity: HIGH when tenant/module endpoints are added.
- Initial gap: tenant resolution runs only for `RequireTenantAttribute`; module checks run for `RequireModuleAttribute`. A module route without the tenant marker could rely on an ambient tenant context if one were populated by future middleware.
- Mitigation implemented: `TenantModuleEntitlementMiddleware` now requires both `RequireTenantAttribute` and a resolved tenant context before querying the entitlement store. A module route missing the tenant marker returns 403 and never reaches the endpoint or entitlement store.
- Regression coverage: added `Module_endpoint_fails_closed_when_tenant_metadata_is_missing`; normal module test endpoints explicitly carry both markers. Modern workflow #335 passed all 33 API tests.
- Remaining action: when real tenant/module route groups are introduced, add route-inventory/architecture tests to ensure every tenant-owned route declares both requirements; the middleware guard is not a substitute for reviewing future endpoint mappings.

### F-05 — Fail-closed store outages need operational observability
- Severity: MEDIUM before production persistence.
- Current state: membership/entitlement exceptions stop execution (fail closed), but this focused review does not establish structured alerting, health diagnostics, or safe operator-facing outage telemetry.
- Required action: add structured, secret-free logs/metrics and operational alerts for store failures. Do not expose tenant identifiers, claims, cookies, tokens or credential data in public error responses.

### F-06 — Authentication endpoint protections remain design requirements only
- Severity: RELEASE BLOCKER before account lifecycle endpoints.
- Required action: apply explicit rate limits and audit events to login, logout, reset, confirmation and MFA routes; use generic authentication failure responses; test enumeration resistance, account disablement/session invalidation, security-stamp validation, cancellation and credential/token redaction. Do not expose reset tokens or session material in URLs, logs or browser persistent storage.

## 4. Exit criteria for this review slice

- [x] Authentication/antiforgery/tenant/module pipeline implementation inspected.
- [x] Existing fail-closed defaults and middleware ordering recorded.
- [x] CI #313 technical baseline recorded.
- [ ] Pre-authentication CSRF design and tests completed before login endpoints.
- [ ] HTTPS/HSTS/trusted-proxy deployment design tested for all supported hosting profiles.
- [x] Module middleware rejects `RequireModule` endpoints missing `RequireTenant`; regression test passed in CI #335.
- [ ] Route-inventory architecture tests added before tenant/module feature routes.
- [ ] Structured operational telemetry for authority-store outages implemented.
- [ ] Complete security review and owner sign-off.

## 5. Phase 3 guardrails

This review does not authorize production Identity integration, persistent tenant membership or entitlement stores, production migrations, customer-data access, deployment, or Phase 4. The Microting Path B legal review, accountable owners, security response policy, funded provider-exit contingency and final operational risk acceptance remain separate mandatory gates.
