# Junction LMS Modern Rebuild

This directory is a **new, isolated application scaffold**. The legacy ASP.NET MVC 5 solution remains untouched and is kept as the behavior/data reference.

## Stack
- API: ASP.NET Core on .NET 10 LTS
- Frontend: React + TypeScript + Vite
- Database target: MySQL. EF Core 10 + MySQL provider compatibility is a required pre-implementation spike; no database provider is considered supported until its migrations and integration tests pass.
- File-storage architecture target: local filesystem, server/web-host filesystem, and Azure Blob Storage through one storage abstraction.

MySQL is the owner-approved initial database target, **not a claim that its EF Core integration is already implemented or tested**. The Phase 3 compatibility spike must verify the selected EF Core/MySQL provider, design-time and runtime connectivity, migrations, transactions, indexes and critical query behavior. Additional database providers are not in scope unless separately approved. Each selected file-storage provider needs integration tests for upload, download, deletion, permissions and failure handling.

## Layout
- `api/JunctionLms.Api` — API host and health/OpenAPI endpoints
- `web` — React + TypeScript frontend

## Database configuration plan
- **MySQL is the sole owner-approved initial database target.**
- PostgreSQL, SQL Server and MongoDB are not approved implementation targets for this rebuild. Do not add provider packages, migrations or support claims for them without a separate owner decision.
- No legacy database/sample-record migration is planned; create a fresh schema and controlled development seed data.
- The selected EF Core 10 + MySQL provider must pass the Phase 3 compatibility spike before database-backed feature implementation is accepted. Verify supported .NET/EF versions, design-time and runtime connectivity, migrations, transactions, indexes, concurrency and representative critical queries in an isolated disposable database.
- Configure provider and connection string through environment-specific configuration/secrets; never commit credentials.
- Do not claim MySQL production readiness until provider-specific migrations and integration tests pass against MySQL.

## File-storage configuration plan
Expose a storage provider setting with these modes:
1. **Local** — files on the same machine as a self-hosted/on-premises installation. Suitable for development and single-server installations.
2. **Server** — files on a configured directory/volume on the web/application host. This can suit conventional hosting, provided the host permits persistent writable storage and backups.
3. **Azure Blob** — files in an Azure Storage Blob container for cloud deployments.

Use a common storage interface so LMS features do not depend directly on a provider SDK. Store file metadata (owner/tenant, storage provider, object key, content type, size, checksum, timestamps) in the database; store file bytes in the configured storage backend. Avoid saving arbitrary physical paths or Azure credentials in user-controlled records. Validate file type/size, generate server-side object keys, enforce authorization and tenant isolation on every operation, and keep storage secrets in environment/secret configuration.

**Deployment caveat:** local/server filesystem storage is not automatically shared across multiple application instances and may be ephemeral on some hosting plans. For multi-instance or cloud deployments, use shared persistent storage or Azure Blob Storage. Configure backup/retention and malware scanning policies appropriate to the deployment.


## Backup, restore, and setup checklist requirements

Backup is a first-class product feature, not merely a manual note to the administrator. The implementation must include a setup wizard checklist and ongoing backup monitoring.

### Setup wizard checklist
- Require the installer/super-admin to choose and configure a backup destination before declaring setup complete.
- Configure a scheduled backup frequency, time, and time zone; allow daily and weekly schedules at minimum.
- Configure retention (how many days or copies to keep) and a destination with sufficient capacity.
- Validate destination permissions and connectivity, then perform a test backup and verify that the resulting artifact is readable.
- Clearly warn that local/host filesystem backups on the same disk or server do not protect against disk/server failure. Encourage a separate drive, remote destination, or cloud destination.
- Show incomplete setup as a blocking warning in the setup checklist; allow a documented, explicitly acknowledged exception only for disposable demo/dev environments.

### Ongoing operations
- Run scheduled backups using a reliable server-side scheduler/worker, not a browser timer.
- Track last attempt, last successful backup, duration, artifact size, destination, verification result, and failure reason.
- Alert the configured administrator/super-admin when no schedule exists, a backup fails, a backup is overdue, the destination is unavailable/near capacity, or verification fails.
- Show backup status and next scheduled run in the admin dashboard. Provide in-app notifications and support configured email notifications when email delivery is set up.
- Avoid noisy repeated alerts: deduplicate incidents and send a reminder/escalation according to configurable policy.
- Provide a controlled restore workflow with authorization, confirmation, audit logging, and pre-restore safety checks. Test restores periodically; a backup that has never been restored is not proven recoverable.
- Protect backup files with encryption in transit and at rest where supported, least-privilege access, tenant-aware handling, and secrets outside source control. Backups may contain sensitive student, guardian, financial, and staff data.
- Define what is included: database plus uploaded files and relevant configuration/secrets references. Do not write raw secrets into a backup manifest. Keep database and file backup consistency in mind.
- Support backup destinations independently from primary file storage where practical. A copy on the same server/disk is not an adequate disaster-recovery strategy.
- Document limitations for shared hosting: if the host does not allow persistent background workers or scheduled jobs, use a supported host scheduler/cron or external scheduler to trigger a secured backup job. Never expose an unauthenticated public backup endpoint.
- Add automated tests for scheduling, failures, alerts, retention, access control, backup integrity, and restore workflows before claiming the feature is production-ready.

This section describes implementation requirements. Backup scheduling, reminders, verification, and restore are **not implemented in the current scaffold yet**.

## HTTPS and reverse-proxy deployment configuration

The API applies forwarded headers before HTTPS middleware, accepts forwarded client/protocol values only from explicitly configured proxy IPs, redirects HTTP to HTTPS in every environment, and enables HSTS outside Development. No proxy is trusted by default. Never set a wildcard or trust arbitrary client-supplied forwarded headers.

Configure trusted proxy addresses through application configuration/environment variables. Example for a single fixed proxy:

```text
ReverseProxy:KnownProxies:0=10.20.0.10
```

Equivalent environment variable:

```text
ReverseProxy__KnownProxies__0=10.20.0.10
```

Use only the actual private/source IP observed by the API connection. Keep the backend reachable only from the trusted proxy network, and configure the proxy to overwrite (not append blindly to) the forwarded headers it sends. The API accepts one forwarding hop and requires symmetric forwarded headers.

Hosting profile requirements:

- **Local/on-prem:** terminate TLS at Kestrel or a local reverse proxy. The development launch profile exposes HTTPS at `https://localhost:7081` (install/trust the local .NET development certificate). HTTP on port 5080 redirects to HTTPS. Production installations must supply a managed certificate and renewal process.
- **VPS:** prefer Nginx/Apache/Caddy TLS termination with a fixed private proxy address; add only that address to `ReverseProxy:KnownProxies`, restrict direct access to the API backend, and renew the public certificate at the proxy.
- **Shared web hosting:** use the host's HTTPS termination. Configure a trusted proxy IP only if the provider documents the source address reaching the app and preserves the forwarded protocol header. If the provider cannot document a stable trusted source, do not trust forwarded headers; request a supported HTTPS integration from the host.
- **Azure/cloud:** terminate TLS at the selected gateway/front door or use direct Kestrel TLS. If trusting a gateway, configure only its documented private/source IP addresses and keep that list maintained as infrastructure changes. Do not trust broad public cloud address ranges or arbitrary internet clients.

HSTS is enabled only outside Development and does not enable `includeSubDomains` or preload automatically. Add those policies only after every affected hostname is guaranteed HTTPS. Deployment verification must cover TLS certificate renewal, proxy source-IP behavior, forwarded-protocol handling, HTTP redirect, HSTS, health probes, and direct-backend network restrictions. The application code does not provision certificates, firewalls, proxy rules, or cloud networking.

## Prerequisites
- .NET 10 SDK
- Node.js LTS and npm

## Run locally
Terminal 1:
```sh
cd modern/api/JunctionLms.Api
dotnet restore
dotnet run
```

Terminal 2:
```sh
cd modern/web
npm install
npm run dev
```

The frontend expects the API base URL in `VITE_API_BASE_URL`; local development API HTTPS URL is `https://localhost:7081` (HTTP `http://localhost:5080` redirects to HTTPS). Configure the API's actual URL via ASP.NET Core launch settings or environment variables. Do not put credentials in source control.

## Current status / limitations

This is a foundation scaffold, **not a complete LMS**.

### Implemented and covered by CI
- ASP.NET Core cookie-authentication pipeline with secure host-only HttpOnly cookies, 401/403 API responses, fallback authorization, and antiforgery validation for authenticated unsafe requests.
- Pre-authentication CSRF: anonymous `GET /security/pre-auth/antiforgery-token` issues a no-store request token. Login and first-run bootstrap require that token in `X-CSRF-TOKEN`; missing or invalid tokens fail with 400. Authenticated unsafe requests remain protected by the global antiforgery middleware.
- Tenant-resolution middleware that requires an authenticated, unambiguous user identity and tenant claim, then checks membership through an authoritative store.
- Module-entitlement middleware that checks platform-controlled tenant/module allocations.
- Production HTTPS redirection, HSTS outside Development, and fail-closed forwarded-header handling that trusts no reverse proxy until its IP is explicitly configured; 37 API tests cover redirect, HSTS, trusted-proxy configuration, and security middleware.
- Secure bootstrap defaults: tenant membership and module-entitlement stores deny access until a persistent, authoritative implementation is deliberately added.
- Automated API tests cover authentication pipeline behavior, antiforgery cases, tenant claim ambiguity, membership denial/outage behavior, module entitlement denial/outage behavior, and cancellation propagation.
- Tenant membership/module entitlement middleware emits structured security events (2101–2104, 2199, 3101–3102, 3199); backend store outage events omit exception messages and user/tenant identifiers. Regression tests assert outage event IDs while preserving fail-closed behavior. Production log sinks and alert routing remain deployment work.
- Isolated MySQL 8.4 / EF Core 10 provider compatibility harnesses, including the selected Microting 10.0.14 candidate.
- Production Identity integration now has a dedicated `JunctionLmsIdentityDbContext`, separate migration-history table, MySQL Identity schema migration, ASP.NET Core Identity stores, strong password policy, confirmed-email requirement, and lockout after five failed attempts. API endpoints and React screens provide one-time first Super Admin bootstrap, cookie sign-in, current session, and sign-out. Cookie security stamps are revalidated every five minutes to revoke sessions after credential/security-stamp changes. The earlier isolated Identity compatibility harness remains separate from this production integration.

### Not yet implemented / production-gated
- Account recovery/password reset delivery, email confirmation workflow, MFA, and controlled provisioning of additional platform/school accounts.
- Persistent tenant membership and platform-admin-controlled module-entitlement stores.
- Production API database provider integration, application schema/migrations, and production data access.
- File-storage adapters, student/guardian/staff workflows, fee collection, SaaS billing, backup/restore implementation, and production hosting/deployment.


No production database or storage account is accessed. Secure deny-all defaults must not be replaced with permissive placeholders. CI results are recorded against their exact commits; a failed or unavailable workflow is not treated as a pass.

### Latest Phase 3 verification — 2026-12-07
- Modern CI run #381 on commit `f58db1c6934c4f71c86b83749afbfaf5a02753ae`: all four jobs PASS (API build, React/TypeScript build, 41 API authentication/tenancy/security tests, and MySQL 8.4 / EF Core 10 compatibility including Microting and Identity migration recovery).
- The isolated Identity migration Down and Up assertions both PASS; this is disposable-database evidence only and is not production migration authorization.
- The earlier runner-allocation blocker is resolved for run #313, but its historical evidence file is retained.
- Focused API security-foundation review is recorded in `compatibility/PHASE3_ARCHITECTURE_FOUNDATION_SECURITY_REVIEW.md`; HTTPS/HSTS/trusted-proxy code-level hardening and module/tenant metadata enforcement are implemented and CI-tested. Remaining gates include pre-auth login-CSRF design, live deployment TLS/proxy verification, route-inventory architecture tests, production log sink/alert configuration, end-to-end account-flow CSRF/rate-limit tests, and final security sign-off.
- Phase 3 and Phase 4 remain IN PROGRESS pending production persistence verification, end-to-end authentication tests, and completion of the approved implementation scope.

## Engineering guardrails
- Keep production secrets outside the repository.
- Enforce authorization server-side; frontend route hiding is not security.
- Define the tenant-isolation model before adding tenant-owned data.
- Add real integration tests against every database and storage provider before claiming support.
- Never run schema changes against production without explicit approval and a tested backup/rollback plan.
- Do not merge into `main` or deploy production without explicit approval.


### Database migration command

The API does not change the schema automatically during normal startup. After configuring the MySQL connection string and taking the required backup, run the published API once with:

```sh
dotnet JunctionLms.Api.dll --migrate-database
```

This applies the platform and Identity migrations using their separate migration-history tables, then exits without starting the web server. Run it as a deployment step with a database account permitted to apply schema changes; use the normal least-privilege runtime account for the application afterward.

### Authentication configuration

- Set the MySQL connection string through `ConnectionStrings__JunctionLms` or `JUNCTIONLMS_MYSQL_CONNECTION_STRING`.
- Before the first platform administrator is created, supply a unique random bootstrap secret of at least 32 bytes through `PlatformBootstrap__Token`. Keep it in protected environment/secret configuration; never commit it.
- Obtain a pre-authentication token from `GET /security/pre-auth/antiforgery-token`, then send it with the antiforgery cookie and `X-CSRF-TOKEN` header to `POST /auth/bootstrap`. The bootstrap operation is one-time, creates only the `PlatformSuperAdmin` role/account, and is disabled after any Identity user exists.
- Login uses the account email as the username. `POST /auth/login` also requires the pre-authentication antiforgery token. Use `GET /auth/session` for the signed-in account and `POST /auth/logout` to end the cookie session.
- CI now builds the API and React app, passes API authentication/tenancy tests, and applies both production contexts' migrations to disposable MySQL 8.4, verifying all 10 tables and both migration-history records. Full interactive login/bootstrap/lockout/security-stamp tests against a provisioned database and verification on the target deployment remain before production use.
