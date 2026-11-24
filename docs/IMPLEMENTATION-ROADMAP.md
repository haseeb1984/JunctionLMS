# Junction LMS — Implementation & Modernization Roadmap

**Status:** Phase 0 in progress  
**Working branch:** work/legacy-mysql-local-setup  
**Database:** MySQL (XAMPP local development)  
**Execution policy:** Sequential phase gates; no next phase starts until the current phase is implemented, tested, audited, and verified.

## Mission

Evolve the existing Junction LMS into a secure, privacy-preserving, maintainable, production-ready school management platform while preserving verified business behavior and data. Modernization will use an incremental strangler approach; no blind rewrite and no destructive database changes.

## Confirmed repository baseline (initial inspection)

- Existing web application: classic ASP.NET MVC 5 / System.Web.
- Project target framework: .NET Framework 4.6.2.
- ORM: Entity Framework 6.4.4.
- Authentication dependencies include OWIN 3.0.1.
- Dependency injection: Unity 5 / Unity.Mvc5.
- Database provider: MySQL.Data and MySQL.Data.EntityFramework 8.0.21.
- Local database configured as dbseekergatewayschool on localhost:3306.
- Existing solution is a legacy .NET Framework project; it is not an ASP.NET Core application.
- Demo SQL seed contains role/user/student/guardian/class/section/subject/attendance/exam data. Demo credentials are not production-safe and must never be reused in production.
- Initial repository inspection is not a complete code, schema, runtime, or security audit. These are hypotheses/baseline facts to verify during Phase 1 and 2.

## Target architecture (decision proposal; validate in Phase 1)

- Target runtime: ASP.NET Core on .NET 10 LTS, subject to package/provider compatibility and deployment-host support verification.
- Persistence: EF Core 10 with a maintained MySQL provider selected after compatibility spike and benchmark.
- Architecture: Modular Monolith with Clean Architecture boundaries (Domain, Application, Infrastructure, Web/API).
- Organization: feature/vertical-slice structure; CQRS only where it adds clear value.
- DI: built-in Microsoft.Extensions.DependencyInjection.
- Security: ASP.NET Core Identity or a reviewed equivalent, secure password hashing, policy-based authorization, resource-level checks, audit logging, CSRF protections, secure cookies, rate limiting, and strict file-upload validation.
- Data access: explicit tenant/school scoping on every applicable query and command; database constraints and transactions.
- UI: accessible responsive UI; select server-rendered or SPA approach after requirements and hosting constraints are documented.
- Operations: structured logs, health checks, metrics, secrets outside source control, automated CI, repeatable migrations, tested backups and rollback.
- Avoid microservices initially. Keep deployable modular boundaries and extract services only with measured need.

## Sequential phases and deliverables

### Phase 0 — Governance and baseline (IN PROGRESS)
Deliverables:
- This roadmap and phase-gate policy.
- Architecture decision log and risk register.
- Definition of Done, test strategy, evidence/report template.
- Baseline branch/commit and local environment notes.
Exit gate:
- Scope, target direction, safety rules and sequential approval policy documented.

### Phase 1 — System discovery and requirements
Inventory every project, module, route, controller, view, API, background process, table, relationship, stored procedure, scheduled task, role, permission, and workflow.
Capture current behavior and business rules; map workflows by role; identify school/tenant boundaries; classify data sensitivity; document integrations and hosting constraints.
Tests: inventory consistency, route/module coverage, schema export/review, representative workflow walkthroughs.
Exit gate: requirements traceability matrix and approved functional baseline; unresolved critical unknowns = fail.

### Phase 2 — Security, privacy and authorization audit
Threat model; authentication/session review; password storage; authorization at UI, controller/API, service and data layers; IDOR checks; school/tenant isolation; file upload/download; secrets; CSRF/XSS/SQL injection; PII exposure; audit trail and retention.
Define role/resource/action matrix for Super Admin, School Admin, Teacher, Student, Guardian and other configured roles. Do not assume role names imply access. Confirm policy with actual workflows.
Tests: positive and negative authorization tests, cross-school access tests, unauthenticated access, session expiry, upload abuse, sensitive-field exposure.
Exit gate: no unresolved critical/high security issue; documented approved access matrix.

### Phase 3 — Legacy stabilization
Fix verified functional defects without changing intended business rules. Add regression coverage before refactoring. Address build/runtime issues, null handling, DataTables contracts, validation, exception handling, query correctness, and broken workflows.
Tests: build, unit/integration, UI smoke, role-wise regression and error-path tests.
Exit gate: agreed legacy baseline workflows pass; known issues explicitly accepted or resolved.

### Phase 4 — Database and data integrity
ERD and schema audit; data dictionary; key/relationship validation; nullability; indexes; duplicate/orphan detection; transaction boundaries; migration/versioning; backup/restore rehearsal; data classification and retention.
Tests: migration up/down where safe, referential integrity, reconciliation counts, restore into isolated database, query plans for critical workloads.
Exit gate: verified backup and restore, approved schema/data migration plan, no unexplained data loss.

### Phase 5 — Modern architecture foundation
Create modern solution alongside legacy, establish Domain/Application/Infrastructure/Web boundaries, DI, configuration/secrets, logging, validation, error handling, health checks, authentication foundation, database connectivity, migrations, API conventions and CI pipeline.
Tests: clean build, architecture dependency rules, unit/integration tests, database smoke tests, security baseline.
Exit gate: deployable skeleton, repeatable CI, architecture decisions recorded.

### Phase 6 — Incremental module migration
Migrate one bounded module at a time, in dependency order determined by Phase 1. Candidate sequence: identity/school context; school settings; users/roles; students/guardians; staff/teachers; classes/sections/subjects; timetable; attendance; exams/results; fees/payments; accounts; library; HR/payroll; communications; reports.
For each module: contract, data mapping, implementation, authorization, UI/API, migration compatibility, observability, tests, parity comparison, rollback.
Exit gate per module: all module checks pass and business owner acceptance recorded before starting next module.

### Phase 7 — UI/UX modernization
Responsive and accessible design system, role-specific navigation, consistent forms/tables/filters, validation feedback, localization, keyboard support and mobile usability.
Tests: accessibility checks, responsive viewport tests, browser smoke, role-based UI tests.
Exit gate: all approved journeys usable and accessible to agreed standard.

### Phase 8 — Non-functional hardening
Performance baselines and budgets; load/soak tests; caching; query optimization; resilience; observability; security retest; accessibility; dependency and vulnerability scans.
Exit gate: agreed performance/security targets met with evidence.

### Phase 9 — Deployment and cutover
Staging parity, environment config, secrets, TLS, domain/DNS, CI/CD, database migration rehearsal, backup, monitoring/alerts, rollback and cutover runbook.
Tests: staging end-to-end, restore/rollback rehearsal, smoke tests and post-deploy verification.
Exit gate: deployment and rollback rehearsed successfully; operational owner sign-off.

### Phase 10 — Final acceptance and handover
Full end-to-end regression across roles and modules, data reconciliation, security audit, performance evidence, documentation, support runbooks, known-issues register and production readiness review.
Exit gate: signed acceptance; no unresolved critical/high defects; all evidence archived.

## Strict phase-gate / Definition of Done

A phase is **not complete** because code was written or the app appears to work locally. Every phase must satisfy all applicable items:

1. Requirements and acceptance criteria mapped to implementation.
2. Code review and architecture review completed.
3. Automated unit, integration, regression and security tests appropriate to scope pass.
4. Build succeeds from a clean checkout using documented tooling.
5. Database changes are repeatable and non-destructive; backup/restore verified when data is affected.
6. Manual role-wise workflow tests pass where UI behavior is involved.
7. Privacy and authorization checks pass, including negative tests.
8. No unresolved critical/high defects; medium/low issues documented and dispositioned.
9. Audit report contains commands, environment, commit SHA, test results, limitations and evidence.
10. Phase exit checklist is explicitly marked PASS. Otherwise status remains BLOCKED/IN PROGRESS and work stays in that phase.

Never claim 100% verification when a test could not be run. Distinguish PASS, FAIL, NOT RUN, and BLOCKED. Do not proceed to the next phase without explicit gate completion.

## Safety and change-control rules

- Never run demo seed/import scripts against production or an unknown database.
- Never drop, truncate, overwrite, or bulk-update user data without a reviewed migration, backup and explicit approval.
- Never commit passwords, tokens, connection secrets, production data, or personal data.
- Preserve existing working behavior until its replacement passes parity tests.
- Keep legacy and modern application side-by-side during migration where feasible; use feature flags/routing for controlled cutover.
- Each phase/module change should be isolated in reviewable commits and preferably pull requests.
- Keep MySQL as the required database unless requirements and explicit approval change this.
- Document every deliberate behavior change and obtain approval before changing privacy/access semantics.

## Phase 0 initial risk register

| Risk | Initial level | Mitigation |
|---|---|---|
| Legacy framework and old dependencies | High | Inventory dependencies; compatibility spikes; incremental migration |
| Unverified authorization and school isolation | Critical until audited | Threat model and cross-school negative tests before feature expansion |
| Demo credentials/plain-text seed passwords | Critical for production | Restrict to local demo; replace with secure hashing and remove from production |
| Unknown data relationships and schema constraints | High | ERD, orphan/duplicate audit, backup/restore rehearsal |
| Hosting may not support target runtime | High | Verify hosting/runtime before final target commitment |
| Legacy business rules undocumented | High | Role-wise workflow discovery and parity tests |

## Architecture decision log

- ADR-001: Prefer modular monolith over microservices for the initial modernization.
- ADR-002: Prefer incremental strangler migration over big-bang rewrite.
- ADR-003: Preserve MySQL as the database.
- ADR-004: Proposed target is ASP.NET Core / .NET 10 LTS; finalize only after runtime, hosting and provider compatibility checks.
- ADR-005: Authorization must be enforced server-side and scoped to the active school/resource, not merely hidden in menus or UI.

## Current status

- Phase 0: roadmap authored; governance baseline started.
- Phase 1: not started.
- No application source-code behavior has been changed by this roadmap document.
