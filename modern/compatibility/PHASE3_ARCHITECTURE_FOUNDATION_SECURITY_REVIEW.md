# Phase 3 — Architecture foundation security review

- Date: 2026-12-18
- Branch: `work/legacy-mysql-local-setup`
- Review scope: API authentication/antiforgery/tenant/module middleware foundation only
- Evidence commits: `962a584a7421f8b55af2e2c616e6203d2f105365` (pre-auth CSRF), `f58db1c6934c4f71c86b83749bfaf5a02753ae` (structured telemetry), and `d17cba727693f3b31cf4487e812ac14e47683ef1` (rate-limit test API correction)
- Latest CI verification before current container slice: modern workflow run #50160579062, commit `4e2ad60e164f4b5e222aa4e76030da2bbaf2cb56` (all four jobs PASS; container runtime smoke test not yet included)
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
2. A fallback authorization policy requires authentication. Only the health and root information endpoints are anonymous.
3. Antiforgery uses a host-only, HttpOnly, Secure, SameSite=Strict cookie and the `X-CSRF-TOKEN` request header. Authenticated unsafe requests are validated before authorization; explicitly marked pre-authentication unsafe requests use the separate anonymous token flow.
4. Forwarded headers are limited to X-Forwarded-For and X-Forwarded-Proto, one hop, symmetric, and trusted only from explicitly configured proxy IPs. No proxy is trusted by default.
5. Tenant resolution requires a stable authenticated user identifier, exactly one valid tenant claim, and a positive authoritative membership-store result. Request headers do not establish tenant authority.
6. Module entitlement checks require both tenant metadata and a resolved tenant context. Missing context, disabled modules and store failures do not reach the protected endpoint.
7. Login rate limiting is registered as a named policy; login endpoints must explicitly opt into it when implemented.

## 3. Important limitations

- The default tenant membership and module entitlement stores deny all access. Persistent authoritative implementations are not integrated.
- Student persistence defaults to an unavailable adapter; student APIs return 503 until durable tenant-scoped storage is registered.
- No HTTP login/logout, registration, recovery, MFA or session lifecycle endpoints are implemented.
- No production database migration or production provider integration is approved.
- Runtime TLS certificates, proxy source-IP verification, monitoring, alert routing, secret management and hosting-profile smoke tests remain deployment responsibilities.
- The Microting provider legal and operational risk gates remain open.

## 4. Verification boundary

CI verifies builds, automated tests and the isolated disposable-MySQL compatibility harness. It does not establish production hosting compatibility, legal clearance, database backup/restore readiness, operational monitoring, or complete product workflows.

## 5. Latest route composition enforcement — 2026-12-18

A reusable `RequireTenantModule(moduleKey)` route-group convention applies both `RequireTenantAttribute` and `RequireModuleAttribute`. The Students route group uses the convention.

The API tests inspect the actual mapped endpoint metadata and verify that every module-protected endpoint also declares tenant resolution, and that every Students endpoint carries the exact `students` module key.

This is a route-registration regression guard. Runtime middleware remains the independent enforcement layer. The implementation commit is `5ad8ed7c35d3bb678ffcc50c7dab1e24e3cb7e17`; its modern CI run #50150604344 passed all four jobs (61 API tests passed) and the legacy build run #50150612428 passed.

## 6. Operational health endpoint separation — 2026-12-18

The API exposes separate liveness and readiness signals:

- `/health/live` confirms only that the API process can answer a request.
- `/health/ready` reports whether student persistence, authoritative tenant membership and platform-managed module entitlement adapters have replaced their fail-closed bootstrap implementations. It returns HTTP 503 and names the unconfigured capabilities while those defaults remain active.
- `/health` remains a backwards-compatible process liveness endpoint.

The readiness check is deliberately limited to dependency registration/wiring. It does not perform a database connectivity query, migration check, storage check, or hosting-profile smoke test. A 200 readiness response after future adapters are registered must not be treated as proof of those separate operational gates.

## 7. Containerized API hosting smoke — 2026-12-18

A multi-stage .NET 10 API Dockerfile now publishes the API into the ASP.NET runtime image, listens on container port 8080, and runs under the image's non-root application UID. Build context is `modern/api`; `.dockerignore` excludes local build output and IDE files.

The CI container job builds the image, starts it with Production environment settings, verifies the process runs as a numeric non-root UID, checks `/health/live` returns 200, and verifies `/health/ready` returns 503 with all three fail-closed platform dependencies identified. This is a repeatable container runtime smoke test, not proof of MySQL-backed production readiness, TLS termination, persistent storage, or a supported client hosting plan.


## 8. Browser-facing response security headers — 2026-12-18

The API now applies a centralized response-header middleware after trusted forwarded-header processing. It sets X-Content-Type-Options: nosniff, frame denial, a no-referrer policy, restrictive camera/geolocation/microphone permissions, a deny-by-default API Content Security Policy, and same-origin opener/resource policies. Headers are applied at response start so endpoint handlers cannot accidentally omit the baseline.

An integration test exercises the real /health/live endpoint through the production test host and asserts every configured header. These headers are defense-in-depth; they do not replace authentication, authorization, CSRF validation, tenant isolation, TLS, or a separately reviewed browser application CSP.


## API error boundary and request correlation

- The API registers ASP.NET Core Problem Details and a global exception handler. Unhandled exceptions produce a safe server error response rather than leaking exception messages or stack traces.
- Problem Details responses include the ASP.NET Core request trace identifier as `traceId` for operator correlation.
- Every response includes `X-Request-ID` with the same request trace identifier, including health endpoints and error responses.
- This is correlation plumbing, not a substitute for centralized log collection, alerting, or a retention policy; those operational controls remain open Phase 3 gates.

- The request-correlation middleware also opens a structured logging scope containing `RequestId` for the full request pipeline. Log providers can include this property in records without parsing message text. A centralized sink, retention, alert routing and operational response targets are still not configured or approved.

## 9. Consolidated API foundation CI evidence — 2026-12-18

The request-correlation and structured logging-scope changes are covered by the exact-head workflow run #50174386189 for commit `89df7ed67d06a402443925f31587ab44f2c00c7e`. All five jobs completed successfully:

- ASP.NET Core API (.NET 10) — PASS
- API authentication and tenancy tests — PASS
- React and TypeScript web build — PASS
- MySQL 8.4 and EF Core 10 compatibility — PASS
- API container build and non-root runtime smoke test — PASS

The container job verified liveness (HTTP 200) and the expected fail-closed readiness response (HTTP 503). The MySQL job used isolated disposable databases; it is compatibility evidence only and does not authorize production database use. These results do not close the legal, operational ownership, provider-exit, or production-hosting gates listed in the Phase 3 risk decision.


## 10. Production persistence boundary enforcement — 2026-12-18

The Phase 3 provider-exit boundary inspection has now been converted into an automated CI guard. The production API project is intentionally provider-neutral: it depends on ASP.NET Core OpenAPI and application abstractions, while MySQL/Microting-specific implementation remains isolated in compatibility projects.

The new `scripts/validate-production-provider-boundary.py` scans production API source and project files and rejects direct references to the Microting, Oracle, or Pomelo EF providers, MySqlConnector APIs, and provider-specific `UseMySql` configuration. The modern CI workflow runs this check as an independent required job whenever API or script paths change.

The current source inspection found no provider-specific package or API references in the production API. This closes the repeatable static boundary-inspection task only; it does not claim that a replacement provider has been selected, that a provider-exit rehearsal has passed, or that production persistence is ready. A complete exit rehearsal still requires a separately approved candidate and the disposable migration/data/restore comparison stages described in `PHASE3_PROVIDER_EXIT_REHEARSAL.md`.
