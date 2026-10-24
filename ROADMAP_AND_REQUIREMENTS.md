# Roadmap and Requirements

## Phase 0 — Containment and project alignment
- [ ] Rotate the committed database credential; confirm current status and affected environments.
- [ ] Confirm license/purchase terms and whether written white-label permission exists.
- [ ] Confirm production status, hosting/IIS/Windows versions, SQL Server version, backup/restore owner and downtime tolerance.
- [ ] Avoid branding changes until licensing is clear.

## Phase 1 — Complete baseline (current phase)
- [x] Create documentation branch and initial baseline documents.
- [x] Record framework/config/license/database-context observations.
- [ ] Inventory all controllers/actions, views, models, mapping classes, packages, assets and deployment files.
- [ ] Compare EF mappings with SQL schema and document constraints/indexes.
- [ ] Trace critical authorization and business workflows.
- [ ] Run or arrange a reproducible baseline build and tests; record environment and exact outcome.

## Phase 2 — Stabilize and secure
- [ ] Establish separate development/staging/production configuration.
- [ ] Make production errors safe and disable debug compilation in production.
- [ ] Review authentication, authorization, CSRF, validation, file access, secrets and logging.
- [ ] Add tests around high-risk business rules and permissions.
- [ ] Establish backup/restore and deployment rollback procedures.

## Phase 3 — Product requirements and target architecture
- [ ] Confirm active features, user roles, tenant model, integrations and priority pain points.
- [ ] Agree on supported target .NET version and application architecture based on hosting and integration constraints.
- [ ] Compare incremental upgrade vs side-by-side migration.
- [ ] Define migration boundaries, API contracts, identity strategy, data migration and observability.
- [ ] Set acceptance criteria and measurable outcomes for each vertical slice.

## Phase 4 — Incremental delivery
Potential order, subject to owner priorities:
1. Identity and authorization foundation.
2. Student/guardian and academic setup.
3. Attendance and exams/results.
4. Fees/invoicing/accounting.
5. Communications, documents and notifications.
6. Library, transport, hostel and remaining modules.
7. Admin UX, reporting, accessibility, localization and operational tooling.

Each slice must include implementation, tests, security review, data compatibility checks, deployment notes, and rollback strategy.

## Target architecture decision criteria
Evaluate supported .NET options only after checking:
- Required hosting platform and runtime support
- Existing SQL Server compatibility and schema complexity
- Authentication and password migration constraints
- Reports, exports, file storage, email/SMS/payment integrations
- Team skills and operating cost
- Tenant isolation and data protection
- Required uptime, release cadence and rollback options

## Acceptance gates
- No production migration without a tested backup/restore path.
- No destructive data changes without explicit approval and validation plan.
- No credential copied into source, docs, logs or tickets.
- No rebranding/redistribution until license rights are confirmed.
- No feature declared complete without code review and relevant verification evidence.
