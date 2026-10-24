# Junction LMS — Client Deployment Runbook

**Audience:** junior deployment engineers, implementation partners, and support staff  
**Purpose:** repeatable client-side installation, configuration, validation, handover, and rollback  
**Status:** operational template for the planned modern rebuild. It is not evidence that all listed product features already exist.

> **Important:** The current modern app is a foundation scaffold, not a production-ready LMS. Authentication, tenant isolation, persistent student workflows, provider adapters, backup jobs, restore flows, and production deployment are not implemented yet. Do not use this runbook to claim production readiness until the relevant gates below pass and the release owner approves the deployment.

## 0. Deployment record (complete before work)

- Client / school:
- Environment: Development / UAT / Production
- Deployment type: Local PC / On-premises server / Shared hosting / VPS / Azure / Other cloud
- Approved release version / commit:
- Deployment engineer:
- Client technical contact:
- Planned date and maintenance window:
- Database provider: PostgreSQL / MySQL / SQL Server
- File storage: Local / Server volume / Azure Blob
- Backup destination:
- Rollback owner:
- Approval / change ticket:
- Data classification and retention requirements:
- Confirm client has authority to install and migrate this software: Yes / No

**Stop** if there is no approved release, no authorized client contact, no backup/rollback owner for an existing installation, or required secrets are being sent in chat/email or committed to source control.

## 1. Pre-deployment readiness gate

- [ ] Confirm the requested features are implemented and tested in the exact release.
- [ ] Confirm release notes, known limitations, supported OS/runtime, database versions, and storage requirements.
- [ ] Confirm the release was built from the approved branch/commit and its artifacts/checksums are recorded.
- [ ] Confirm automated unit, integration, security, migration, and smoke tests passed for this release.
- [ ] Confirm database provider and storage provider are supported by actual integration tests (not merely listed in configuration).
- [ ] Confirm client acceptance criteria and UAT sign-off.
- [ ] Confirm license/attribution and client deployment rights have been reviewed.
- [ ] Confirm production credentials are unique, least-privilege, and stored in a secrets manager or protected environment configuration.
- [ ] Confirm monitoring, support contacts, maintenance window, recovery target (RPO/RTO), and rollback plan.

If a mandatory item fails, mark deployment **Blocked** and escalate to the release owner. Do not improvise on production.

## 2. Choose the deployment profile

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

## 3. Machine and network preparation

- [ ] Apply supported OS security updates and time synchronization.
- [ ] Create a dedicated non-admin service identity for the app where applicable.
- [ ] Open only necessary inbound ports; do not expose database ports publicly unless explicitly approved and protected.
- [ ] Configure DNS and TLS/HTTPS for web deployments.
- [ ] Verify outbound access to required database, mail, storage, and monitoring endpoints.
- [ ] Configure firewall/IP allowlists and private networking where possible.
- [ ] Confirm disk capacity, log rotation, time zone, locale, and file permissions.
- [ ] Record hostnames and service names, but never record passwords or tokens in this runbook.

## 4. Database setup

- [ ] Confirm selected provider is supported in the approved release: PostgreSQL / MySQL / SQL Server.
- [ ] Provision a new database/schema for this client; never point a test installation at production by accident.
- [ ] Create a dedicated application login with only required privileges; separate migration/admin credentials from runtime credentials.
- [ ] Configure connection settings through environment variables or protected secret configuration.
- [ ] Verify encrypted database connections where supported and restrict network access.
- [ ] Take a pre-migration backup if this is an upgrade or data migration.
- [ ] Review the migration plan and expected downtime; obtain client approval.
- [ ] Apply only release-approved migrations using the documented deployment mechanism.
- [ ] Verify schema/version and seed only approved reference data.
- [ ] Run database connectivity, CRUD, transaction, and tenant-isolation checks.
- [ ] Record database engine/version, schema version, and backup location (no secrets).

**Never** use a development database credential in production, run destructive scripts without a tested rollback, or manually change schema without recording the change.

## 5. File and document storage setup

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

## 6. First-run / super-admin configuration

Complete every item in the actual application setup wizard where implemented; until then, use this runbook and record evidence.

- [ ] Set client/school identity, locale, time zone, academic year, and regional formats.
- [ ] Create the first named super-admin using a unique account and strong authentication.
- [ ] Verify password reset and account recovery route.
- [ ] Enable MFA where supported and required by policy.
- [ ] Remove or disable default/demo accounts and default credentials.
- [ ] Configure role permissions and least privilege; verify school/tenant isolation.
- [ ] Configure email/SMS provider only if required; store credentials securely.
- [ ] Configure notification recipients, escalation contacts, and alert delivery tests.
- [ ] Configure database and file storage providers, then verify connectivity.
- [ ] Configure backup schedule, time zone, destination, retention, encryption, and alert recipients.
- [ ] Run and verify a test backup; test restore in a separate safe environment before production go-live.
- [ ] Configure logging, monitoring, and support contacts.
- [ ] Save a redacted configuration report. Never export secrets into the report.

Do not mark setup complete when mandatory security, storage, or backup items are unconfigured. A disposable demo environment may use an explicitly approved exception; it must be labelled non-production.

## 7. Scheduled backup and disaster recovery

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

## 8. Deploy application release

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

## 9. Post-deployment smoke test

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

## 10. Go-live decision

Go live only when all required tests pass and the authorized release owner/client approves.

- [ ] Client acceptance recorded.
- [ ] Backup and restore evidence recorded.
- [ ] Monitoring and on-call ownership confirmed.
- [ ] Known limitations and support SLA shared with client.
- [ ] Rollback procedure reviewed by the engineer and rollback owner.
- [ ] Final change record includes release, time, operator, outcome, and deviations.

If any critical gate fails, do not go live; roll back or remain in UAT.

## 11. Rollback / failed deployment

- [ ] Stop further rollout and notify the incident owner/client contact.
- [ ] Preserve relevant logs and deployment identifiers without exposing secrets or student data.
- [ ] Assess whether a schema migration or data write occurred.
- [ ] Follow the release-specific rollback plan; do not blindly restore an old database over new writes.
- [ ] Restore the previous application artifact/configuration where safe.
- [ ] Restore data only under an approved recovery decision after validating backup timestamp and impact.
- [ ] Verify app, database, files, authentication, and tenant isolation after rollback.
- [ ] Record root cause, data loss risk, recovery time, and corrective actions.

## 12. Client handover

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

## 13. Ongoing operations checklist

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

## 14. Deployment completion record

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
