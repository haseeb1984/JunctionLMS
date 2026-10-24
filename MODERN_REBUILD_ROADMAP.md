# Junction LMS — Modern Rebuild Roadmap

**Status:** Proposed plan; not implementation or production approval  
**Source baseline:** `main`, inspected 2026-10-24  
**Product decisions confirmed:** Modern rebuild; React + TypeScript frontend  
**Safety boundary:** Keep `main` unchanged. Do not merge branches or deploy to production without explicit approval.

## 1. What the repository tells us

The current application is a legacy Visual Studio solution:
- `SeekerGateway`: ASP.NET MVC web application with Razor views, controllers, Web API and OWIN startup.
- `SeekerGateway.Models`: legacy model/entity classes.
- `SeekerGateway.DataAccess`: EF6 context and explicit fluent mappings.
- `SeekerGateway.Repository`: repository layer.
- Target framework: .NET Framework 4.5.1.
- Data provider: SQL Server through `SIConnectionString`; schema artifact: `db script.sql`.
- `SIContext` contains entity sets spanning identity/access, students/guardians, staff, academic setup, attendance, assignments, exams, finance, library, transport, hostel, documents and communications.
- The current web project has many MVC controllers and server-rendered views. A modern rebuild therefore needs API contracts and new frontend workflows, not just a framework/package upgrade.
- The SQL script is a source artifact, not verified proof of the production database schema. EF mappings, database constraints, seed data and live data must be reconciled.
- The tracked web configuration contains a privileged SQL credential and development-style error/debug settings. The credential is intentionally not reproduced in this plan.
- `License.txt` contains jApCode-specific attribution and use/redistribution restrictions. Confirm purchase terms and written white-label/derivative-product rights before removing attribution or distributing the rebuilt product.

This assessment is based on source inspection. A clean build, full test run, live database comparison and production configuration have not been verified.

## 2. Proposed target architecture

### Backend
- ASP.NET Core Web API on **.NET 10 LTS**, subject to hosting and dependency checks.
- Entity Framework Core for data access and versioned migrations.
- OpenAPI/Swagger for documented API contracts.
- Modular monolith initially: clear module boundaries without introducing microservices prematurely.
- Structured logging, health checks, centralized exception handling, validation and audit events.
- Background processing for email/notifications only when workflow requirements justify it.

### Frontend
- React + TypeScript, using Vite for the application build.
- A typed API client generated from or checked against OpenAPI contracts.
- Accessible, responsive UI with shared design tokens, navigation, forms, tables, validation and error/loading states.
- Role-aware navigation is for usability only; API endpoints must enforce authorization independently.

### Identity and security
- Assess ASP.NET Core Identity versus an external OIDC provider before committing to the identity implementation.
- Treat legacy password-hash compatibility as an explicit migration spike; do not assume old credentials can be imported safely.
- Enforce server-side role/permission and record-level authorization, CSRF protections where cookie auth is used, secure cookies, rate limits on sensitive endpoints, safe uploads/downloads and secret-managed configuration.
- Keep student, guardian, staff and financial data out of logs, fixtures and public test environments.

### Database strategy
- **SQL Server first** for the initial production-capable vertical slice, because that is the repository's current provider and schema source.
- Design provider-specific persistence/migrations deliberately; do not promise MySQL or PostgreSQL support until each provider has a tested migration and integration-test suite.
- Revisit MySQL and PostgreSQL after the core domain and transaction behavior are stable. MongoDB is not a first target for this relational school-management domain.
- Decide tenant isolation before finalizing schema: one database per school and shared multi-tenant storage have different security, operations and cost trade-offs. No tenant boundary should be inferred from current entity names alone.

## 3. Delivery phases and exit criteria

### Phase 0 — Safety and ownership gates
1. Rotate/revoke the exposed database credential if it may still be active; review access and move secrets to deployment-managed configuration. History cleanup, if needed, must be coordinated; rewriting history does not replace rotation.
2. Confirm licensing and written rights for rebranding, derivative work and multi-customer distribution.
3. Record supported hosting/runtime, SQL Server version, current production status, backup owner, downtime tolerance and rollback process.
4. Identify the source of truth for production schema and data; do not use a live database for experiments.

**Exit:** Ownership/licensing path documented, credentials handled, and safe development/staging environment agreed.

### Phase 1 — Complete legacy discovery
1. Inventory all controllers/actions, Razor views, models, EF mappings, package versions, static assets, scheduled tasks, reports, uploads and integrations.
2. Generate a full schema inventory from `db script.sql`: tables, columns, keys, foreign keys, indexes, defaults, checks, cascades and seed data.
3. Reconcile the SQL script, EF model/mappings and a sanitized schema-only export from the actual database (if authorized).
4. Trace critical flows: login/password reset, roles/permissions, student admission, guardian linkage, academic year/class/section setup, attendance, exams/results/promotions, invoices/payments, documents and notifications.
5. Mark each feature as active, dormant, broken, duplicated or out of scope with a product-owner decision.
6. Capture representative current behavior and business rules as characterization tests or signed-off examples.

**Exit:** Feature inventory, data dictionary, workflow maps, integrations list and migration priorities reviewed by the product owner.

### Phase 2 — Product and tenancy decisions
1. Define user personas and permissions: school administrator, teacher, student, guardian, accountant and any library/transport/hostel roles actually required.
2. Decide tenant model, school provisioning, custom domains, tenant-specific settings, locale/time zone, academic year boundaries and data-retention rules.
3. Define MVP and later releases; identify workflows that must be correct before launch.
4. Define acceptance criteria for fees, balances, marks/results, attendance corrections, promotions and document access.
5. Define reports, imports/exports, email/SMS/payment integrations and migration expectations.

**Exit:** Signed-off MVP, tenant/security model and acceptance criteria.

### Phase 3 — Rebuild foundation
1. Create a new solution in a separate branch/directory; preserve legacy source as a reference until replacement acceptance.
2. Establish backend module boundaries, configuration by environment, dependency injection, API versioning policy, OpenAPI, validation and exception handling.
3. Establish React + TypeScript app structure, routing, design tokens, accessibility conventions and typed API client.
4. Add automated build/test pipelines, code-quality checks, dependency scanning and secret scanning.
5. Establish development, test and staging environments with non-production secrets and synthetic data.
6. Add observability, audit-event policy, health/readiness checks and backup/restore runbooks.

**Exit:** Repeatable local build, automated checks passing, secure test environment and documented developer setup.

### Phase 4 — First end-to-end vertical slice
Implement one thin but real workflow before building every module. Recommended slice:
1. Tenant/school provisioning decision and school context resolution.
2. Authentication and server-side permission enforcement.
3. Academic session/class/section read and setup.
4. Student admission with guardian association and validation.
5. React screens calling the API, with success/error/loading states.
6. EF Core migration, SQL Server integration tests, API tests and UI smoke tests.

**Exit:** A user can complete the slice in a test environment; tenant boundaries and permissions are tested; migration and rollback are demonstrated.

### Phase 5 — Feature migration order
Sequence may change after Phase 1/2:
1. Identity, users, roles, permissions, school settings and academic year.
2. Students, guardians, staff, classes, sections and subjects.
3. Attendance, timetable, assignments and syllabus.
4. Exams, marks, result calculations, promotion and certificates.
5. Fees, invoices, payments, income, expenses, salary and financial reconciliation.
6. Notices, events, holidays, email, notifications and secure documents.
7. Library, transport and hostel.
8. Reporting, exports, imports, accessibility, localization and admin operations.

Each module requires: agreed behavior, API contract, data mapping, authorization tests, integration tests, reconciliation evidence, documentation and rollback strategy.

### Phase 6 — Data migration and compatibility
1. Create explicit source-to-target mappings; preserve legacy identifiers where needed for reconciliation.
2. Define duplicate handling, invalid/orphan records, null/default behavior, time zones, monetary precision and file/attachment migration.
3. Build repeatable, restartable migration tooling with dry-run mode, row counts and exception reports.
4. Test on a sanitized copy; compare counts and business totals (for example invoices/payments and exam marks).
5. Test backup restoration and a rollback/forward-recovery plan.
6. Conduct a timed rehearsal and obtain explicit go-live approval before any production cutover.

**Exit:** Data reconciliation meets agreed tolerances; restore and cutover rehearsals are signed off.

### Phase 7 — Staging acceptance and release readiness
- Functional regression across all in-scope roles and modules.
- Authorization/tenant-isolation testing, upload/download security, dependency and configuration review.
- Load/performance checks using representative synthetic data.
- Accessibility and responsive UI checks.
- Backup/restore, monitoring/alerts, incident response, support documentation and rollback drill.
- Product-owner acceptance of known gaps and operational costs.

**Exit:** Release checklist approved. This plan itself authorizes no production deployment.

### Phase 8 — Optional database providers and future scale
- Add MySQL and/or PostgreSQL only after provider-specific schema/migration tests and CI jobs exist.
- Offer a provider selection only in supported deployment/provisioning flows, not as an unvalidated arbitrary connection string in the user-facing application.
- Reassess MongoDB only if a concrete non-relational workload justifies its operational and consistency trade-offs.
- Consider service extraction only when measured scale or team ownership justifies it.

## 4. Minimum test strategy

- Unit tests for domain rules and financial/result calculations.
- API integration tests against a real SQL Server test instance.
- Authorization tests for every role and sensitive object boundary.
- React component tests for forms, validation and error states; browser smoke tests for critical workflows.
- Migration tests against an empty database and a representative legacy-shaped dataset.
- Regression checks for totals, row counts, key relationships, duplicate submissions and date/session boundaries.
- Separate provider test matrix before claiming MySQL/PostgreSQL compatibility.

## 5. Initial risks and decisions

| Risk / open decision | Why it matters | Required action |
|---|---|---|
| License/white-label rights | May constrain attribution and redistribution | Confirm terms in writing before rebranding/distribution |
| Exposed database credential | Possible unauthorized database access | Rotate/revoke, review access, use least privilege and managed secrets |
| Unknown production schema | Script may differ from deployed database | Compare authorized schema export and document differences |
| Legacy password hashes | May not be compatible with new identity stack | Run a controlled compatibility spike and define reset/rehash plan |
| Tenant model unclear | Cross-school data exposure risk | Decide isolation model before schema/API design |
| Business rules embedded in controllers/views | Rebuild may accidentally change behavior | Trace workflows and record characterization tests |
| Multi-database ambition | Provider behavior and migrations differ | SQL Server first; prove each additional provider independently |
| Hosting/integrations unknown | Can constrain .NET, auth and deployment | Inventory environment before finalizing architecture |

## 6. Immediate next work items

1. Complete a structured inventory of controllers/actions and map them to feature areas.
2. Produce a machine-checkable SQL schema/data dictionary and compare it with EF mappings.
3. Create the first version of the feature acceptance matrix with product-owner review.
4. Run a feasibility spike for .NET 10 + EF Core + SQL Server and React + TypeScript in an isolated scaffold.
5. Decide tenant model, identity/password migration and hosting before implementing production domain logic.

## 7. Verification and safety status

- Repository files were inspected through GitHub source access.
- This document is a proposed roadmap, not an implemented rebuild.
- No application build, database execution, automated test, migration, merge or deployment was performed as part of this roadmap creation.
- `main` remains the source baseline; this document is on a separate documentation branch.
