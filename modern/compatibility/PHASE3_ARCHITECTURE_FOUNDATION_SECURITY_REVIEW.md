# Phase 3 — Architecture foundation security review

- Date: 2026-12-07
- Branch: `work/legacy-mysql-local-setup`
- Review scope: API authentication/antiforgery/tenant/module middleware foundation only
- Evidence commits: `962a584a7421f8b55af2e2c616e6203d2f105365` (pre-auth CSRF), `f58db1c6934c4f71c86b83749afbfaf5a02753ae` (structured telemetry), and `d17cba727693f3b31cf4487e812ac14e47683ef1` (rate-limit test API correction)
- Latest CI verification: modern workflow run #47906355066, commit `d17cba727693f3b31cf4487e812ac14e47683ef1` (all four jobs PASS; 45 API tests PASS; isolated Identity/Microting prototype PASS)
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
9. Default membership and module-entitlement stores deny access. Store exceptions do not permit the protected endpoint to proceed; tests in CI #414 cover fail-closed behavior and cancellation propagation.
10. Middleware ordering in `Program.cs` is authentication → antiforgery → tenant resolution → authorization → module entitlement enforcement.

## 3. Findings and required follow-up

### F-01 — Pre-authentication login CSRF defense
- Severity: HIGH before any login endpoint is introduced.
- Implemented foundation: `GET /security/pre-auth/antiforgery-token` is anonymous, issues the standard Secure/HttpOnly/SameSite=Strict antiforgery cookie plus request token, and sets no-store/no-cache headers. Unsafe anonymous endpoints are validated only when explicitly marked with `RequirePreAuthenticationAntiforgeryAttribute`; authenticated unsafe requests remain globally validated. Missing/invalid tokens return 400 before endpoint execution.
- Regression coverage: anonymous token issuance, missing token rejection, matching cookie+header acceptance, and opt-in behavior for unmarked anonymous endpoints. CI #414 passed all 42 API tests, including invalid pre-auth request-token rejection.
- Login endpoint contract: any future login POST must be `AllowAnonymous` and carry `RequirePreAuthenticationAntiforgeryAttribute`. The login page/client must fetch the pre-auth token and send it in `X-CSRF-TOKEN` with the cookie. Never exempt login from this metadata. Login must rotate/replace the anonymous session context on success and issue a fresh authenticated antiforgery token; do not reuse the pre-auth request token after authentication.
- Remaining before account endpoints: no login endpoint exists yet, so end-to-end login-CSRF, logout-CSRF, credential rate-limit, token/session rotation and account lifecycle tests remain release gates.

### F-02 — Persistent identity and tenant authority remain intentionally unavailable
- Severity: RELEASE BLOCKER.
- Current state: deny-all membership and module-entitlement stores remain the registered defaults; production API has no Identity persistence or account endpoints.
- Required action: preserve deny-all defaults until legal/operational provider gates are closed and a separately approved, tested persistence slice is implemented. Never substitute allow-all or frontend-controlled role/module data.

### F-03 — Deployment transport and reverse-proxy hardening
- Severity: HIGH before internet-facing deployment.
- Mitigation implemented: forwarded headers are processed before HTTPS middleware; only explicitly configured proxy IP addresses are trusted; forwarding is limited to one hop and requires symmetric headers. No proxy is trusted by default. HTTP redirects to HTTPS in all environments; HSTS is enabled outside Development.
- Regression coverage: production integration tests verify HTTP-to-HTTPS redirect, HSTS on HTTPS responses, and empty trusted-proxy defaults. CI run #367 passed all four jobs; the API suite passed 37 tests, including explicit proxy allowlist configuration.
- Deployment requirements documented: local/on-prem, VPS, shared-hosting and Azure/cloud guidance now appears in modern/README.md.
- Remaining action: each actual deployment must configure its real proxy source IP(s), TLS certificate/renewal and backend network restrictions, then verify health probes and forwarded-protocol behavior in that hosting environment. Code-level tests do not establish a live deployment's proxy topology or certificate correctness.

### F-04 — Endpoint metadata composition must be enforced by conventions/tests
- Severity: HIGH when tenant/module endpoints are added.
- Initial gap: tenant resolution runs only for `RequireTenantAttribute`; module checks run for `RequireModuleAttribute`. A module route without the tenant marker could rely on an ambient tenant context if one were populated by future middleware.
- Mitigation implemented: `TenantModuleEntitlementMiddleware` now requires both `RequireTenantAttribute` and a resolved tenant context before querying the entitlement store. A module route missing the tenant marker returns 403 and never reaches the endpoint or entitlement store.
- Regression coverage: added `Module_endpoint_fails_closed_when_tenant_metadata_is_missing`; normal module test endpoints explicitly carry both markers. Modern workflow #414 passed all 42 API tests.
- Remaining action: when real tenant/module route groups are introduced, add route-inventory/architecture tests to ensure every tenant-owned route declares both requirements; the middleware guard is not a substitute for reviewing future endpoint mappings.

### F-05 — Fail-closed store outages need operational observability
- Severity: MEDIUM before production persistence.
- Mitigation implemented: tenant membership and module entitlement middleware now emit structured warning/error events with stable EventIds. Store failures are logged without exception messages, stack traces, tenant/user identifiers, module keys, claims, cookies or tokens; only the exception type is included. Client-request cancellation is rethrown without being misclassified as a backend outage. Store exceptions still stop the request.
- Event catalog:
  - 2101 `TenantAuthenticationRequired`
  - 2102 `InvalidTenantClaim`
  - 2103 `InvalidUserIdentityClaim`
  - 2104 `TenantMembershipDenied`
  - 2199 `TenantMembershipStoreFailure`
  - 3101 `TenantContextRequiredForModule`
  - 3102 `TenantModuleNotEnabled`
  - 3199 `TenantModuleEntitlementStoreFailure`
- Regression coverage: tenant membership and module entitlement outage tests assert that the respective store-failure EventIds are emitted while the protected endpoint is not executed.
- Remaining action: production logging sinks/retention and alert rules are deployment-specific and not configured in this repository. Configure alerts on 2199 and 3199 with rate/window thresholds, route to the on-call owner, and verify alert delivery in each hosting profile. Avoid alerting on every 401/403; use aggregate rates for denial events.

### F-06 — Authentication endpoint protections remain design requirements only
- Severity: RELEASE BLOCKER before account lifecycle endpoints.
- Implemented foundation (not yet active on a route): `Program.cs` registers the named `login` fixed-window policy at five requests per effective remote IP per 15 minutes, with no queue, HTTP 429 rejection and `Retry-After`. It is deliberately opt-in: a future login endpoint must attach `.RequireRateLimiting("login")`. The key uses `Connection.RemoteIpAddress` after trusted forwarded-header processing; untrusted client-supplied forwarded headers are not used. Tests cover policy registration, the five-request threshold, retry metadata, and independent IP partitions; all passed in CI #47906355066 (45 API tests total).
- Remaining action: attach the policy to the actual login endpoint when implemented; add bounded-resource/abuse review and HTTP-pipeline integration coverage. Apply explicit rate limits and audit events to logout, reset, confirmation and MFA routes; use generic authentication failure responses; test enumeration resistance, account disablement/session invalidation, security-stamp validation, cancellation and credential/token redaction. Do not expose reset tokens or session material in URLs, logs or browser persistent storage.

## 4. Exit criteria for this review slice

- [x] Authentication/antiforgery/tenant/module pipeline implementation inspected.
- [x] Existing fail-closed defaults and middleware ordering recorded.
- [x] CI #313 technical baseline recorded.
- [x] Pre-authentication antiforgery token issuance and opt-in anonymous unsafe-request validation implemented and CI-tested (run #414); end-to-end login/logout CSRF and post-login token rotation remain gated until those endpoints exist.
- [x] Application HTTPS redirect/HSTS and fail-closed trusted-proxy defaults implemented and integration-tested; hosting-profile requirements documented.
- [ ] Live TLS/proxy topology verified separately for each actual deployment.
- [x] Module middleware rejects `RequireModule` endpoints missing `RequireTenant`; regression test passed in CI #335.
- [ ] Route-inventory architecture tests added before tenant/module feature routes.
- [x] Structured, secret-minimizing authority-store failure telemetry and regression tests implemented.
- [ ] Production log sink, retention, alert thresholds and on-call routing configured and exercised.
- [ ] Complete security review and owner sign-off.
- [x] CI-verify the opt-in login rate-limit policy and its threshold/IP-partition tests (run #47906355066, 45 API tests PASS); attach it to the login route when that endpoint is introduced.

## 5. Phase 3 guardrails

This review does not authorize production Identity integration, persistent tenant membership or entitlement stores, production migrations, customer-data access, deployment, or Phase 4. The Microting Path B legal review, accountable owners, security response policy, funded provider-exit contingency and final operational risk acceptance remain separate mandatory gates.


## 6. Latest isolated Identity verification — 2026-12-07

The separate disposable Identity compatibility harness was extended to exercise `SignInManager<IdentityUser>.PasswordSignInAsync`. It asserts identical generic `SignInResult.Failed` results for unknown usernames and incorrect passwords, then verifies the configured three-attempt lockout and persisted lockout state. CI initially exposed missing authentication services in the isolated host; registering `AddAuthentication()` corrected the harness dependency. This was not a change to the production API authentication pipeline.

Verification commit: `5764d407aca5442bfa4dd1e5e3cee5ebad9784d8`; workflow run #47915746770: https://github.com/haseeb1984/JunctionLMS/actions/runs/47915746770. All four workflow jobs passed: API build, React/TypeScript build, API authentication/tenancy tests, and isolated MySQL 8.4 / EF Core 10 / Microting / Identity compatibility.

This verifies generic Identity result semantics in the isolated harness only. There is still no HTTP login route; therefore end-to-end HTTP response uniformity, login CSRF, cookie/session rotation, security-stamp invalidation of live sessions, and account lifecycle protections remain unverified and gated. No production Identity persistence, tenant store, module entitlement store, or production migration is approved by this evidence.


## 7. Latest isolated password-reset lifecycle verification — 2026-12-08

The isolated Identity compatibility harness now verifies reset-token generation, successful password reset, rejection of the old password, acceptance of the new password, and rejection of replay of the same reset token. This exercises ASP.NET Core Identity APIs against the guarded disposable database; it does not implement or verify an HTTP reset endpoint, reset-token delivery, endpoint rate limiting, anti-enumeration response behavior, audit events, session invalidation, or production persistence.

Verification commit: a07851f6a7a4d83af28a277a3854a0191f5edad3; workflow run #47916270367: https://github.com/haseeb1984/JunctionLMS/actions/runs/47916270367. All four jobs passed: React/TypeScript build, ASP.NET Core API build, API authentication/tenancy tests, and MySQL 8.4 / EF Core 10 compatibility (including the isolated Microting and Identity harness checks).

No production Identity integration, persistent tenant membership/entitlement store, production migration, merge, deployment, or Phase 4 work is authorized by this evidence. Provider legal/operational gates remain open; Phase 3 remains IN PROGRESS.

## 8. Isolated email-confirmation token lifecycle verification — 2026-12-08

The Identity compatibility harness now verifies that an invalid email-confirmation token is rejected with `InvalidToken` and leaves the account unconfirmed; a generated valid token confirms the email, and the confirmed state persists after reloading the user from the disposable MySQL database.

Verification commit: `23ee6e3600f1d6b80df6ab3c70e38a92c96dc442`; workflow run #47922529384: https://github.com/haseeb1984/JunctionLMS/actions/runs/47922529384. All four modern workflow jobs passed: React/TypeScript build, ASP.NET Core API build, API authentication/tenancy tests, and isolated MySQL 8.4 / EF Core 10 / Microting / Identity compatibility.

This is Identity API harness evidence only. No HTTP confirmation endpoint, email delivery/resend workflow, throttling, anti-enumeration behavior, audit workflow, or production persistence is implemented or verified. No production integration, production migration, merge, deployment, or Phase 4 work is authorized by this evidence. Provider legal/operational gates remain open; Phase 3 remains IN PROGRESS.

## 8. Tenant/module route composition enforcement

A reusable `RequireTenantModule(moduleKey)` route-group convention now applies both `RequireTenantAttribute` and `RequireModuleAttribute` together. The Students route group uses this convention instead of manually listing the two metadata attributes.

The API test suite now inspects the actual mapped route endpoint metadata and verifies:
- Every endpoint carrying module entitlement metadata also carries tenant-resolution metadata.
- Every mapped Students endpoint carries both the tenant requirement and the exact `students` module key.

This is a route-registration regression guard. The runtime middleware remains the independent fail-closed enforcement layer; this convention and test do not replace tenant membership or module-entitlement persistence.

Implementation status: committed together as one feature-slice change. Build and CI status must be taken from the workflow run for the resulting exact commit; no pass is claimed before that run completes.
