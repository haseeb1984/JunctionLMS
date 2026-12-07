# Focused Full-File Review — Modern React Frontend and ASP.NET Core API Scaffold

**Branch:** `work/phase-1-discovery`  
**Method:** Static source/configuration review only. No build, tests, package installation, runtime, or database activity.

## Files reviewed

### React / TypeScript frontend
- `modern/web/package.json`
- `modern/web/src/App.tsx`
- `modern/web/src/main.tsx`
- `modern/web/src/styles.css`
- `modern/web/vite.config.ts`
- `modern/web/tsconfig.app.json`
- `modern/web/.env.example`

### ASP.NET Core API
- `modern/api/JunctionLms.Api/Program.cs`
- `modern/api/JunctionLms.Api/JunctionLms.Api.csproj`
- `modern/api/JunctionLms.Api/appsettings.json`

Tenancy/module middleware source files are tracked in the earlier implementation-artifact note and require separate unverified status; their existence does not establish working security.

## Frontend findings

1. `App.tsx` is a standalone demo UI with hard-coded sample student records, demo dashboard statistics, fixed school identity, and temporary React state. It does not call the API, persist records, authenticate users, load tenant configuration, or enforce real permissions.
2. Adding a student changes only local component state and explicitly displays that it is not saved to a database. This is a prototype interaction, not a working admissions feature.
3. Navigation entries for Academics, Attendance, Staff, Fees & Finance, Transport, Library and Settings mostly render placeholder/roadmap messaging. There are no module implementations in this UI file.
4. Dashboard values (student totals, attendance, fees, staff counts, activity) are illustrative constants, not database-derived facts. They must never be interpreted as production analytics.
5. `VITE_API_BASE_URL` is declared in `.env.example`, but no API request is present in the reviewed `App.tsx`. API URL configuration is therefore not wired into a client.
6. `package.json` defines Vite dev/build/preview scripts and React 19, TypeScript 5.8, Vite 6.3, lucide-react. Dependency support and vulnerability status have not been checked because no install/build/audit was run.
7. The page imports Google Fonts remotely through CSS. If deployments need offline/on-premises operation or strict external-request/privacy controls, font hosting and CSP should be considered.
8. A11y details: several icon-only controls have labels, but keyboard focus states, modal focus trapping/restoration, Escape handling, and full keyboard behavior were not established from this single-file review. Include accessibility review during implementation.
9. Demo-only hard-coded student names/IDs and school label are sample content. Do not treat them as actual customer records or migrate them into a real database.

## API scaffold findings

1. The API targets `net10.0`, enables nullable/implicit usings, and treats compiler warnings as errors. Installed SDK/runtime and hosting support were not verified.
2. The currently visible HTTP endpoints in `Program.cs` are `GET /` and `GET /health`. Both return static scaffold/health payloads; there are no business APIs, persistence registrations, authentication scheme, token validation, or database context registration in this file.
3. `AddAuthorization()` registers authorization services, but this file does not register an authentication scheme or call `UseAuthentication()`. Authorization services alone do not authenticate requests.
4. Middleware order places `UseAuthorization()` before tenant resolution and module entitlement middleware. This ordering must be reviewed before real protected endpoints are introduced; the authenticated principal and trusted tenant context must be established before authorization decisions.
5. CORS policy is applied only in Development and allows the two local Vite origins. Production CORS policy is not defined here; do not add broad origins by default.
6. OpenAPI is mapped only in Development. The root endpoint references `/openapi/v1.json`, so that URL is not necessarily available in non-development environments.
7. Health endpoint is a static liveness-like response; it does not check database, migrations, storage, or dependency readiness. Do not call it a readiness check.
8. `AllowedHosts` is set to localhost/127.0.0.1. Deployment hostnames must be deliberately configured rather than blindly broadened.
9. No business endpoint, identity store, tenant entitlement persistence, or module registry is visible in the reviewed `Program.cs` and project file. Current middleware helper files are unverified artifacts, not evidence of end-to-end multi-tenancy.

## Owner requirements still governing the rebuild

- React + TypeScript frontend and modern ASP.NET Core backend.
- Multi-tenant identity and authorization are core, not optional.
- Platform Super Admin alone configures each customer's module entitlements.
- Tenant/customer admins cannot self-enable modules or change platform entitlements.
- A module toggle cannot activate an unimplemented module.
- No legacy/sample data migration is required; legacy credentials/sample records are dummy data.
- Do not implement until the owner explicitly authorizes implementation.

## Review boundary

This is static source/configuration review. No code changes, build, tests, package install, DB operation, deployment, or merge were performed.
