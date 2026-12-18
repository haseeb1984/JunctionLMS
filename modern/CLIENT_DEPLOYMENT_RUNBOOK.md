# Junction LMS — Client Deployment Runbook

**Audience:** junior deployment engineers, implementation partners, and support staff  
**Purpose:** repeatable client-side installation, configuration, validation, handover, and rollback  
**Status:** operational template for the planned modern rebuild. It is not evidence that all listed product features already exist.

> **Important:** The current modern app is still under development and is not a production-ready LMS. Identity persistence, one-time Super Admin bootstrap, cookie login/session/logout, and the student persistence foundation are implemented in source; production migration execution, end-to-end authentication, full tenant workflows, provider adapters, backup/restore and deployment verification remain outstanding.

## 0. Prerequisites (verify before scheduling deployment)

### A. People, access, and approvals
- [ ] Deployment engineer has the correct skill level and access for the chosen environment.
- [ ] Client has nominated a technical contact and an authorized decision-maker.
- [ ] Approved release/version, change window, acceptance criteria, and rollback owner are documented.
- [ ] Client has approved data handling, retention, region/residency, and maintenance arrangements.
- [ ] Secure channel or secrets manager is available; passwords, API keys, certificates, and connection strings will not be sent in the runbook or committed to Git.

### B. Required tools for the deployment engineer
- [ ] Supported workstation with current security updates and administrator rights only where needed.
- [ ] Access to the approved source/release artifacts and release notes.
- [ ] Git and the deployment method required by the release (for example, approved CI/CD pipeline, hosting panel, or Azure deployment tooling).
- [ ] Network/DNS tools and a browser for HTTPS, health checks, and smoke testing.
- [ ] Approved secure method to transfer artifacts and configuration.
- [ ] Database client/tools compatible with the selected provider, where needed.
- [ ] Log/monitoring access and a way to capture test evidence without exposing secrets or personal data.

### C. Application prerequisites (confirm against the exact release)
- [ ] Supported operating system and architecture are documented.
- [ ] Required .NET runtime/hosting bundle and any other runtime dependencies are installed at the documented versions.
- [ ] Frontend build artifact and backend deployment artifact are available and version-matched.
- [ ] Required ports, DNS names, HTTPS/TLS certificates, CORS origins, and reverse-proxy settings are known.
- [ ] Environment-specific configuration values are documented; secrets are supplied separately.
- [ ] Email/SMS or other integrations are provisioned only if the client requires them.
- [ ] Health endpoint, log location, support contact, and maintenance mode procedure are known.

### D. Database prerequisites
- [ ] Chosen database engine and version are explicitly supported by the approved release and integration tests.
- [ ] Database host/service is provisioned, reachable from the application, and has adequate capacity.
- [ ] Database, schema, runtime account, and separate migration/admin credentials are prepared with least privilege.
- [ ] TLS/network restrictions are configured where supported.
- [ ] For this fresh rebuild, no legacy sample database or seed records are migrated. Schema creation and approved reference-data seeding are handled by the release procedure.
- [ ] If a future, separately approved migration is added to scope, migration scripts/tooling, source-data validation, pre-migration backup, rehearsal, and tested rollback/recovery are mandatory.

### E. File storage and backup prerequisites
- [ ] Chosen storage backend (local disk, persistent server volume, or Azure Blob) is supported by the release.
- [ ] Persistent storage path/container, permissions, quota, encryption, and retention are configured.
- [ ] Backup destination is available and preferably independent from the primary machine/storage failure domain.
- [ ] A supported scheduler is available: application worker, host scheduler/cron, or approved external scheduler.
- [ ] Backup and restore procedure has been tested in a safe non-production environment.
- [ ] Admin alert channel is configured and a test alert can be received.
- [ ] Recovery objectives (RPO/RTO), retention period, and the person responsible for checking backup health are agreed.

### F. Client data and security prerequisites
- [ ] Confirm this release uses a fresh data store and does not import the purchased repository's dummy/sample records. Any later migration requires explicit scope approval and a separate validated plan.
- [ ] Test/UAT uses synthetic or explicitly approved data.
- [ ] Initial super-admin identity and MFA/recovery process are agreed; no shared default password will be used.
- [ ] Privacy, access roles, tenant/school boundaries, and audit requirements are documented.
- [ ] No production student/guardian/financial data will be copied to developer devices or logs without explicit authorization and protection.

**Prerequisite gate:** mark each item Pass / Fail / N/A with a note. Any mandatory failure blocks deployment. Do not invent minimum CPU/RAM/disk or supported runtime versions: use the release-specific sizing and compatibility matrix. If the current release does not document these requirements or does not actually support a selected provider, stop and escalate to engineering rather than proceeding.

## 1. Deployment record (complete before work)

- Client / school:
- Environment: Development / UAT / Production
- Deployment type: Local PC / On-premises server / Shared hosting / VPS / Azure / Other cloud
- Approved release version / commit:
- Deployment engineer:
- Client technical contact:
- Planned date and maintenance window:
- Database provider: MySQL (owner-approved target; deploy only after this release's EF Core/MySQL integration and migration tests pass)
- File storage: Local / Server volume / Azure Blob
- Backup destination:
- Rollback owner:
- Approval / change ticket:
- Data classification and retention requirements:
- Confirm client has authority to install/use this software: Yes / No
- Legacy sample-data migration in scope: No (default); any exception requires written approval

**Stop** if there is no approved release, no authorized client contact, no backup/rollback owner for an existing installation, or required secrets are being sent in chat/email or committed to source control.

## 2. Pre-deployment readiness gate

- [ ] Confirm the requested features are implemented and tested in the exact release.
- [ ] Confirm release notes, known limitations, supported OS/runtime, database versions, and storage requirements.
- [ ] Confirm the release was built from the approved branch/commit and its artifacts/checksums are recorded.
- [ ] Confirm automated unit, integration, security, migration, and smoke tests passed for this release.
- [ ] Confirm the MySQL EF Core provider and selected storage provider are supported by actual integration tests (not merely listed in configuration).
- [ ] Confirm client acceptance criteria and UAT sign-off.
- [ ] Confirm license/attribution and client deployment rights have been reviewed.
- [ ] Confirm production credentials are unique, least-privilege, and stored in a secrets manager or protected environment configuration.
- [ ] Confirm monitoring, support contacts, maintenance window, recovery target (RPO/RTO), and rollback plan.

If a mandatory item fails, mark deployment **Blocked** and escalate to the release owner. Do not improvise on production.

## 3. Choose the deployment profile

### A. Local PC / single-machine installation
- [ ] Confirm the supported OS and machine ownership.
- [ ] Confirm CPU, RAM, disk space, network access, and OS updates meet the release requirements.
- [ ] Install the approved .NET runtime/hosting prerequisites and database engine/version, if self-hosted.
- [ ] Decide whether the application and database are both local or the app connects to a remote database.
- [ ] Configure persistent data, upload, logs, and backup directories outside temporary/build folders.
- [ ] Restrict local service and file permissions to the dedicated application/service account.
- [ ] Configure startup/restart behavior and local firewall rules.
- [ ] Document who patches the PC, checks disk space, and performs recovery.

### B. Website hosting / VPS
- [ ] Confirm the hosting plan supports the required .NET hosting model, persistent writable storage, outbound connections, TLS, and background/scheduled jobs.
- [ ] For shared hosting, verify provider-specific restrictions before promising scheduler, filesystem, or database features.
- [ ] Confirm domain/DNS ownership, TLS certificate, reverse proxy/IIS configuration, firewall rules, and health-check path.
- [ ] Confirm whether local filesystem storage persists across deploys/restarts and whether the app has multiple instances.
- [ ] Configure host cron/scheduler or an approved external scheduler if background jobs are not supported by the app host.
- [ ] Never expose a public unauthenticated endpoint to run backups or maintenance jobs.

### C. Azure / other cloud
- [ ] Select approved hosting service and region based on data residency, latency, cost, and client requirements.
- [ ] Configure managed identity where supported; otherwise use a secret manager for credentials.
- [ ] Configure managed database networking, firewall/private endpoint, TLS, backups, and maintenance policy.
- [ ] Configure Azure Blob Storage (or the approved provider) with private access, least privilege, lifecycle/retention, and encryption.
- [ ] Configure monitoring, alerts, logs, availability/health probes, and cost budgets.
- [ ] Confirm storage/database backups are independent of the app instance and recovery has been tested.

## 4. Machine and network preparation

- [ ] Apply supported OS security updates and time synchronization.
- [ ] Create a dedicated non-admin service identity for the app where applicable.
- [ ] Open only necessary inbound ports; do not expose database ports publicly unless explicitly approved and protected.
- [ ] Configure DNS and TLS/HTTPS for web deployments.
- [ ] Verify outbound access to required database, mail, storage, and monitoring endpoints.
- [ ] Configure firewall/IP allowlists and private networking where possible.
- [ ] Confirm disk capacity, log rotation, time zone, locale, and file permissions.
- [ ] Record hostnames and service names, but never record passwords or tokens in this runbook.

## 5. Database setup

- [ ] Confirm selected provider is supported in the approved release: PostgreSQL / MySQL / SQL Server.
- [ ] Provision a new database/schema for this client; never point a test installation at production by accident.
- [ ] Create a dedicated application login with only required privileges; separate migration/admin credentials from runtime credentials.
- [ ] Configure connection settings through environment variables or protected secret configuration.
- [ ] Verify encrypted database connections where supported and restrict network access.
- [ ] This rebuild starts with a new database; do not import the legacy sample database or its seed rows.
- [ ] If a separately approved future migration applies, take a pre-migration backup and review the plan/downtime with client approval.
- [ ] Apply only release-approved migrations using the documented deployment mechanism.
- [ ] Verify schema/version and seed only approved reference data.
- [ ] Run database connectivity, CRUD, transaction, and tenant-isolation checks.
- [ ] Record database engine/version, schema version, and backup location (no secrets).

**Never** use a development database credential in production, run destructive scripts without a tested rollback, or manually change schema without recording the change.

## 6. File and document storage setup

- [ ] Select Local filesystem, persistent server volume, or Azure Blob according to the approved deployment profile.
- [ ] Confirm the chosen provider is implemented and integration-tested in this release.
- [ ] Set storage connection/directory through protected configuration.
- [ ] For filesystem storage, verify directory exists, persistent volume is mounted, permissions are least-privilege, and path traversal is prevented.
- [ ] For Azure Blob, verify container access is private, identity/credentials are least-privilege, and public access is disabled unless explicitly approved.
- [ ] Configure maximum upload size, allowed file types, generated object keys, and content-type validation.
- [ ] Confirm uploaded files are authorized by tenant and user; do not rely on obscure URLs as access control.
- [ ] Test upload, download, unauthorized access denial, deletion, and recovery from a storage error.
- [ ] Ensure file metadata and file bytes can be reconciled during backup/restore.
- [ ] Document storage quota, lifecycle, retention, and client data deletion policy.

**Caution:** Local/server disk is not a resilient shared store for multi-instance hosting and may be ephemeral on some plans. Confirm persistence before go-live.

## 7. First-run / super-admin configuration

Complete every item in the actual application setup wizard where implemented; until then, use this runbook and record evidence.

- [ ] Set client/school identity, locale, time zone, academic year, and regional formats.
- [ ] Configure a random bootstrap secret of at least 32 bytes through protected environment configuration (`PlatformBootstrap__Token`).
- [ ] Obtain a pre-authentication token from `/security/pre-auth/antiforgery-token` and use it with `POST /auth/bootstrap` to create the first Platform Super Admin. This endpoint is one-time and becomes unavailable after the first Identity account exists.
- [ ] Use the new Super Admin account email as the login username at `/auth/login`; verify `/auth/session` and `/auth/logout`.
- [ ] During each customer/tenant configuration, the platform Super Admin explicitly allocates/enables only the modules included for that customer; customer/school admins cannot change module allocation.
- [ ] Verify module entitlement is enforced server-side across APIs, background jobs, exports, files and integrations; hiding navigation alone is insufficient.
- [ ] Verify password reset and account recovery route.
- [ ] Enable MFA where supported and required by policy.
- [ ] Remove or disable default/demo accounts and default credentials.
- [ ] Configure role permissions and least privilege; verify school/tenant isolation.
- [ ] Confirm module allocation and user-role permissions are separate controls; tenant admins cannot grant themselves an unallocated module.
- [ ] Configure email/SMS provider only if required; store credentials securely.
- [ ] Configure notification recipients, escalation contacts, and alert delivery tests.
- [ ] Configure database and file storage providers, then verify connectivity.
- [ ] Configure backup schedule, time zone, destination, retention, encryption, and alert recipients.
- [ ] Run and verify a test backup; test restore in a separate safe environment before production go-live.
- [ ] Configure logging, monitoring, and support contacts.
- [ ] Save a redacted configuration report. Never export secrets into the report.

Do not mark setup complete when mandatory security, storage, or backup items are unconfigured. A disposable demo environment may use an explicitly approved exception; it must be labelled non-production.

## 8. Scheduled backup and disaster recovery

- [ ] Confirm what the backup covers: database, uploaded files, and required configuration references.
- [ ] Select a backup destination independent of the primary server/disk where practical.
- [ ] Configure daily/weekly schedule, time zone, retention, capacity limits, and encryption.
- [ ] Confirm the scheduler actually runs on the server; browser timers are not acceptable.
- [ ] Configure alerts for no schedule, missed/overdue run, failed run, destination failure, low capacity, and failed integrity verification.
- [ ] Run a backup and verify artifact integrity and size.
- [ ] Restore into a separate test environment and verify database records and uploaded files.
- [ ] Record last successful backup, next run, retention policy, restore evidence, RPO/RTO, and owner.
- [ ] Ensure backup jobs do not overwrite the only good backup on failure.
- [ ] Confirm access to backup files is restricted and restore actions are audited.
- [ ] Schedule periodic restore drills and review alert delivery.

A successful backup job alone is not proof of recoverability. Backups on the same failed disk/server are not adequate disaster recovery.

## 9. Deploy application release

- [ ] Obtain the immutable, approved build artifact for the recorded release; do not build ad hoc on a client machine unless documented.
- [ ] Verify artifact source, version, and checksum/signature if provided.
- [ ] Back up the existing app/configuration and confirm rollback artifacts are available.
- [ ] Apply environment-specific configuration without editing secrets into source files.
- [ ] Deploy backend and frontend using the documented hosting-specific process.
- [ ] Set production environment mode; disable development diagnostics and public debug/OpenAPI endpoints unless explicitly secured and approved.
- [ ] Configure HTTPS, secure cookies, CORS allowlist, headers, and trusted proxy settings as applicable.
- [ ] Start/restart the app and confirm health endpoint from the expected network location.
- [ ] Verify static assets, API routing, database connection, and storage access.
- [ ] Confirm logs do not reveal credentials, personal data, or internal stack traces.

## 10. Post-deployment smoke test

Use a dedicated test account and synthetic data unless the client has approved a controlled production test.

- [ ] Login/logout and session expiration work.
- [ ] Role permissions prevent unauthorized actions.
- [ ] School/tenant A cannot read or modify school/tenant B data.
- [ ] Create, read, update, and delete a permitted test record.
- [ ] Required validation and duplicate handling work.
- [ ] Upload, download, and delete a test file using the configured storage provider.
- [ ] Notifications/email are delivered if configured.
- [ ] Scheduled job is registered and next run is visible.
- [ ] Backup runs, verifies, and triggers expected success/failure status.
- [ ] Restore procedure was tested in a separate environment.
- [ ] Monitoring and alerts reach the assigned team.
- [ ] Performance, browser compatibility, mobile layout, and accessibility pass agreed acceptance criteria.
- [ ] No critical/high unresolved security findings or failed release gates remain.
- [ ] Client signs off on UAT and production acceptance.

Do not enter fake student data into a live client tenant without permission. Use synthetic test data and remove it after validation.

## 11. Go-live decision

Go live only when all required tests pass and the authorized release owner/client approves.

- [ ] Client acceptance recorded.
- [ ] Backup and restore evidence recorded.
- [ ] Monitoring and on-call ownership confirmed.
- [ ] Known limitations and support SLA shared with client.
- [ ] Rollback procedure reviewed by the engineer and rollback owner.
- [ ] Final change record includes release, time, operator, outcome, and deviations.

If any critical gate fails, do not go live; roll back or remain in UAT.

## 12. Rollback / failed deployment

- [ ] Stop further rollout and notify the incident owner/client contact.
- [ ] Preserve relevant logs and deployment identifiers without exposing secrets or student data.
- [ ] Assess whether a schema migration or data write occurred.
- [ ] Follow the release-specific rollback plan; do not blindly restore an old database over new writes.
- [ ] Restore the previous application artifact/configuration where safe.
- [ ] Restore data only under an approved recovery decision after validating backup timestamp and impact.
- [ ] Verify app, database, files, authentication, and tenant isolation after rollback.
- [ ] Record root cause, data loss risk, recovery time, and corrective actions.

## 13. Client handover

Provide a client-approved handover pack containing:
- [ ] Deployment topology and component/version inventory.
- [ ] Admin account handover through an approved secure channel; never send passwords in this document.
- [ ] Redacted environment/configuration inventory and secret rotation instructions.
- [ ] Database provider/version and migration/schema version.
- [ ] File storage provider, quota, retention, and upload policy.
- [ ] Backup schedule, destination, retention, last successful run, restore steps, and responsible owner.
- [ ] Monitoring dashboard/alert recipients and support escalation route.
- [ ] Routine maintenance: patching, certificate renewal, disk/quota checks, backup review, restore drills.
- [ ] Recovery objectives (RPO/RTO), incident contacts, and rollback notes.
- [ ] Client sign-off and unresolved limitations.

## 14. Ongoing operations checklist

### Daily / automated monitoring
- [ ] Application health and error rate
- [ ] Last successful backup and missed-job alerts
- [ ] Database/storage availability and capacity
- [ ] Security alerts and failed login patterns

### Weekly
- [ ] Review backup failures, storage/disk growth, job status, and error logs
- [ ] Verify notification delivery and resolve stale alerts

### Monthly or policy-defined interval
- [ ] Review access, admin accounts, dependency/OS updates, costs, and capacity
- [ ] Perform a restore drill at the agreed interval
- [ ] Review retention and data deletion requirements
- [ ] Review certificate expiry and incident contacts

## 15. Deployment completion record

- Release/commit:
- Deployment environment:
- Database provider/version:
- File storage provider:
- Migration/schema version:
- Backup test timestamp/result:
- Restore test timestamp/result:
- Smoke-test result:
- Open issues / accepted risks:
- Rollback artifact/location:
- Engineer sign-off:
- Reviewer/release-owner sign-off:
- Client sign-off:
- Final status: Blocked / UAT / Approved for production

---
**Productization note:** The long-term goal is to turn environment checks, provider setup, super-admin configuration, backup scheduling, health checks, and evidence capture into a guided setup wizard wherever safe and technically supported. This document is the manual fallback and standard operating procedure. Keep the checklist versioned with each release and update it whenever deployment requirements change.

## Security, Trust, Compliance and Accessibility Release Gate

Do not mark an environment production-ready until this gate is completed for the specific release and customer.

### Security and tenant isolation
- [ ] Production secrets are supplied through approved secret management/environment configuration; repository and deployment artifacts are checked for exposed secrets.
- [ ] Database and service identities follow least privilege; credentials are unique per environment and rotation/revocation procedure is documented.
- [ ] HTTPS/TLS, secure cookies, security headers, session expiry, CSRF protections where applicable, authentication throttling and safe error handling are verified.
- [ ] Authorization is enforced server-side for each protected action, API, export, file operation and background task; tenant boundary tests cover cross-tenant reads and writes.
- [ ] Password hashing/reset/migration strategy is approved; no plaintext passwords appear in storage, logs, exports, UI or API payloads.
- [ ] Dependency, secret, static-analysis and targeted security checks are reviewed; critical/high findings are fixed or formally accepted by the authorized owner with expiry and compensating controls.
- [ ] Security-sensitive changes and admin actions produce appropriately protected audit records.

### Privacy, compliance and trust
- [ ] Customer jurisdiction, contract and data categories have been assessed; applicable legal/regulatory obligations and responsible owner are documented.
- [ ] Data collection, access, retention, deletion/export, backup retention and incident-response procedures are documented for this deployment.
- [ ] Third-party services, subprocessors, telemetry, email/SMS/payment providers and data locations are disclosed and reviewed as applicable.
- [ ] Legacy license/redistribution rights and third-party asset/dependency licenses are cleared before product distribution.
- [ ] RPO/RTO, backup retention, off-site copy strategy and restore-test evidence are recorded; backup completion alone is not accepted as restore proof.

### WCAG 2.2 AA accessibility
- [ ] Automated accessibility checks are reviewed for key screens and workflows.
- [ ] Manual keyboard-only navigation, visible focus, focus order, form labels/instructions/errors, contrast, zoom/reflow and screen-reader checks are completed.
- [ ] Authentication, tables, dialogs, menus, status messages and validation feedback are checked for accessible operation.
- [ ] Accessibility issues have severity, owner and remediation/retest evidence; no claim of full WCAG conformance is made from automated scanning alone.

### Release evidence and sign-off
- [ ] API/schema/migration compatibility and rollback plan reviewed.
- [ ] Required proportionate tests, security checks and accessibility checks passed with retained evidence; unrelated/redundant tests are avoided.
- [ ] SBOM/dependency inventory, release notes, known limitations and accepted-risk register updated.
- [ ] Security/privacy/accessibility reviewer and release owner sign off; customer UAT/approval is recorded where required.
- [ ] Final status is explicit: Blocked / UAT / Approved for production. A scaffold or demo is not production-ready by default.

Record evidence links, tool/version, date, scope, result, reviewer, exceptions and retest outcome. Standards are targets until verified; this checklist does not itself constitute a legal opinion, certification or compliance attestation.



## Security deployment gate — legacy findings and rebuild controls

The reference `SeekerGateway/Web.config` contains a hard-coded privileged SQL credential, `customErrors=Off`, debug compilation enabled and a legacy .NET Framework 4.5.1 target. Its Release transform is not evidence of a complete safe production configuration. Do not copy those values into any new environment. If the credential is live or reused, rotate/revoke it and inspect repository history, forks, artifacts and distributed copies; a source edit alone cannot remove historical copies. Use least-privilege database identities, environment-specific secret injection, supported runtimes, production-safe errors and debug-disabled release configuration.

Before a client deployment can be called production-ready, verify from the actual deployment artifact (not just source config):
- no committed or bundled credentials/secrets; required secrets are injected and not logged;
- least-privilege database permissions and TLS/network boundaries are in place;
- production debug is disabled and remote errors do not reveal stack traces, SQL or configuration;
- backups are encrypted, off-host, monitored and a restore drill is recorded;
- tenant-isolation and authorization negative tests pass against the release candidate;
- module entitlements are enforced server-side; disabled/unallocated modules cannot be reached through direct APIs/jobs/files;
- upload storage is non-executable, access-controlled and tested for malicious/oversized/invalid files.

This checklist is a gate, not a claim that these controls have been implemented or tested. No production deployment or database operation was performed in this audit.
