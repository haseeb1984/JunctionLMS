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

The frontend expects the API base URL in `VITE_API_BASE_URL`; default local API URL is `http://localhost:5080`. Configure the API's actual URL via ASP.NET Core launch settings or environment variables. Do not put credentials in source control.

## Current status / limitations

This is a foundation scaffold, **not a complete LMS**.

### Implemented and covered by CI
- ASP.NET Core cookie-authentication pipeline with secure host-only HttpOnly cookies, 401/403 API responses, fallback authorization, and antiforgery validation for authenticated unsafe requests.
- Tenant-resolution middleware that requires an authenticated, unambiguous user identity and tenant claim, then checks membership through an authoritative store.
- Module-entitlement middleware that checks platform-controlled tenant/module allocations.
- Secure bootstrap defaults: tenant membership and module-entitlement stores deny access until a persistent, authoritative implementation is deliberately added.
- Automated API tests cover authentication pipeline behavior, antiforgery cases, tenant claim ambiguity, membership denial/outage behavior, module entitlement denial/outage behavior, and cancellation propagation.
- Isolated MySQL 8.4 / EF Core 10 provider compatibility harnesses, including the selected Microting 10.0.14 candidate.
- An isolated ASP.NET Core Identity + Microting disposable-database prototype covering user/password hashing, normalized username/email uniqueness (including database-level duplicate-email rejection), security-stamp rotation, lockout, role persistence, and generated EF migration apply/rollback/recovery. The harness is restricted to loopback MySQL database `junction_lms_identity_compat`; CI verifies all seven Identity tables are removed by migration Down and recreated by migration Up. The exact run and limitations are recorded in `compatibility/PHASE3_MYSQL_PROVIDER_REVIEW_AND_CI_EVIDENCE.md`. Dependency license-metadata presence is gated in CI but is not legal approval.

### Not yet implemented / production-gated
- ASP.NET Core Identity persistence, login/logout, registration, password reset, MFA, and account lifecycle.
- Persistent tenant membership and platform-admin-controlled module-entitlement stores.
- Production API database provider integration, application schema/migrations, and production data access.
- File-storage adapters, student/guardian/staff workflows, fee collection, SaaS billing, backup/restore implementation, and production hosting/deployment.
- Final Microting production risk acceptance. The owner selected Path B on 2026-12-05, but independent legal review, named operational owners, approved security-response controls, and funded provider-exit contingency remain mandatory prerequisites.

No production database or storage account is accessed. Secure deny-all defaults must not be replaced with permissive placeholders. CI results are recorded against their exact commits; a failed or unavailable workflow is not treated as a pass.

### Latest Phase 3 verification — 2026-12-07
- Modern CI run #313 on commit `140b25d6c8cc537c417b1a724ed61e9bd5cf39c8`: all four jobs PASS (API build, React/TypeScript build, API authentication/tenancy tests, and MySQL 8.4 / EF Core 10 compatibility including Microting and Identity migration recovery).
- The isolated Identity migration Down and Up assertions both PASS; this is disposable-database evidence only and is not production migration authorization.
- The earlier runner-allocation blocker is resolved for run #313, but its historical evidence file is retained. The latest successful run must not be interpreted as legal clearance or final operational risk acceptance.
- Focused API security-foundation review is recorded in `compatibility/PHASE3_ARCHITECTURE_FOUNDATION_SECURITY_REVIEW.md`; it identifies pre-auth login-CSRF, HTTPS/HSTS/trusted-proxy hardening, endpoint metadata conventions, and outage observability as follow-up gates.
- Phase 3 remains IN PROGRESS. Phase 4 remains gated pending the outstanding Path B legal/operational controls, architecture-foundation exit review, and explicit owner sign-off.

## Engineering guardrails
- Keep production secrets outside the repository.
- Enforce authorization server-side; frontend route hiding is not security.
- Define the tenant-isolation model before adding tenant-owned data.
- Add real integration tests against every database and storage provider before claiming support.
- Never run schema changes against production without explicit approval and a tested backup/rollback plan.
- Do not merge into `main` or deploy production without explicit approval.
