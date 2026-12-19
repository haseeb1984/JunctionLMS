# Junction LMS — System Analysis & Rebuild Blueprint

**Purpose:** Canonical, evidence-backed handoff for the owner, current agent, and any future engineer/AI agent. Read this before inspecting the repository. It is designed to prevent repeated discovery and to separate facts, decisions, assumptions, risks, and unfinished work.

**Repository:** `haseeb1984/JunctionLMS`  
**Single working branch:** `work/legacy-mysql-local-setup`  
**Branch policy:** all phases use this same working branch; no additional phase/feature branches.  
**Reference application:** `SeekerGateway.sln` (purchased legacy code; behavior/reference only)  
**Modern application:** `modern/`  
**Last inspected branch tree SHA:** `2e9809cdb8a399e5dcf452e6983115209bde77c1`  
**Status:** Working system analysis; not yet 100% closed. This document is the consolidated map and execution plan, not a claim that every source action/runtime behavior has been verified.

## 1. Rules every future agent must follow

1. Read this file first. Then read the linked evidence docs in §15 only where needed; do not restart repository discovery from zero.
2. Work from the current branch and verify the latest commit/tree before making assumptions. Update this blueprint and the action matrix whenever new source evidence or decisions are found.
3. Never claim a feature works because a controller, model, view, mock UI, or endpoint exists. Separate **present in source**, **statically reviewed**, **implemented**, **built**, **integration-tested**, and **runtime-verified**.
4. Do not merge to `main`, deploy production, access live customer systems, migrate production data, or make destructive/production DB changes without explicit owner approval.
5. The owner has confirmed legacy database and seed records are dummy/sample data. The rebuild starts with a fresh database; no legacy sample records/passwords need migration. This does **not** make hard-coded source credentials or unsafe password handling acceptable.
6. Do not invent business rules. Record unresolved choices as questions/decisions for the owner. Do not add arbitrary test-per-line work; test complete workflows and high-risk boundaries.
7. Do not expose credentials, tokens, connection strings, or secret values in docs, logs, examples, outputs, or commits. A previously found privileged SQL credential is intentionally omitted from this document.
8. Keep changes reviewable on feature/work branches. No merge/deploy without owner approval.
9. When reporting progress, give evidence and distinguish repository/documentation progress from implementation and runtime verification. Current weighted audit estimate is 44%, not product completion. The owner has explicitly directed that the current phase is analysis/documentation only; do not implement further application code until explicitly authorized.
10. Update `modern/AUDIT_PROGRESS_AND_ACTION_MATRIX.md` and this blueprint after material work. Update `modern/AGENT_HANDOFF_AND_SYSTEM_GUIDE.md` if the starting instructions or read order change.

## 1A. Current phase boundary — owner clarification

The owner has approved the **fresh modern rebuild direction and initial stack** (React + TypeScript, ASP.NET Core targeting .NET 10, MySQL as the initial database target). This approval resolves the strategy choice; it does not waive phase gates. Phase 0 discovery/governance remains open. Until Phase 0 is complete and its exit gate is signed off:
- Do not begin feature implementation or database migrations.
- Continue source/route/action/view/model/mapping/schema/configuration discovery and reconcile evidence into requirements and acceptance criteria.
- Do not equate file reads with functional/runtime verification.
- MySQL provider compatibility and .NET 10 hosting support remain explicit verification gates before foundation lock.
- Keep premature tenant/module artifacts documented as unverified; do not extend or claim them as production-ready.

### Premature implementation artifacts present on the discovery branch

The following files were added in prior turns before the owner clarified the phase boundary. They are **not verified and must not be treated as approved/complete architecture**. No build or tests were run:
- `modern/api/JunctionLms.Api/Tenancy/ITenantContext.cs`
- `modern/api/JunctionLms.Api/Tenancy/TenantContext.cs`
- `modern/api/JunctionLms.Api/Tenancy/RequireTenantAttribute.cs`
- `modern/api/JunctionLms.Api/Tenancy/TenantResolutionMiddleware.cs`
- `modern/api/JunctionLms.Api/Tenancy/TenantServiceCollectionExtensions.cs`
- `modern/api/JunctionLms.Api/Modules/RequireModuleAttribute.cs`
- `modern/api/JunctionLms.Api/Modules/ITenantModuleEntitlementStore.cs`
- `modern/api/JunctionLms.Api/Modules/DenyAllTenantModuleEntitlementStore.cs`
- `modern/api/JunctionLms.Api/Modules/TenantModuleEntitlementMiddleware.cs`
- `modern/api/JunctionLms.Api/Modules/ModuleServiceCollectionExtensions.cs`
- `modern/api/JunctionLms.Api/Program.cs` was modified to register these services/middleware.

Known limitations: no authentication handler/token validation, no persistent platform-managed entitlement store (default is deny-all), no business endpoint or database tenant scoping, and no automated tests/build/runtime validation. These artifacts remain in the working branch; do not silently delete/rewrite history. Owner can decide later whether to retain, revise, or revert them in a separately authorized implementation step.

## 2. Product decisions confirmed by the owner

- Product: **Junction LMS**, powered by Junction Systems; company site: https://juncsys.com.
- Build strategy: **modern rebuild**, not an incremental upgrade of the legacy MVC application.
- Frontend: **React + TypeScript**.
- Backend: **ASP.NET Core targeting .NET 10**. The target is approved; installed SDK/runtime and each intended deployment profile must still pass the compatibility gate.
- Multi-tenancy, tenant identity, tenant-scoped authorization and data isolation are mandatory core architecture, never an optional module.
- Branch/Campus Management is an optional advanced module. It must not be confused with the mandatory tenant boundary.
- **Only platform Super Admin controls customer module allocation**, during tenant provisioning/configuration. A customer/school administrator cannot self-enable modules, buy/grant entitlements, or elevate to platform-level privileges.
- Modules must be plug-and-play in architecture, but a switch can only activate functionality that is implemented, migrated/configured, tested and supported. No “toggle means magically complete” claim.
- Keep separate: platform module catalogue/availability, tenant entitlement/allocation, runtime enabled state, and the logged-in user's permission to perform an action.
- Legacy DB/seed records are dummy/sample data; use a fresh schema and controlled development seed data. Do not migrate legacy demo rows or passwords.
- Architecture direction and constraints are recorded in `ADR-006-FRESH-MODERN-REBUILD.md` and `docs/IMPLEMENTATION-ROADMAP.md`.
- **Database decision:** MySQL is the owner-approved initial target. Use EF Core 10 with a maintained MySQL provider only after the compatibility spike proves runtime/design-time support, migrations, transactions and required queries. Do not claim PostgreSQL, SQL Server or MongoDB support unless separately approved and verified.
- Hosting targets to evaluate independently: local/on-prem PC or server, VPS/conventional web hosting, and Azure/cloud.
- File storage should be abstracted for local persistent storage, configured server volume, and Azure Blob. Private files must be accessed through authorized, tenant-scoped flows.
- School/student fee collection and Junction's SaaS subscription billing are separate domains and must never be conflated.
- Credentials are not profile fields. Use framework identity/adaptive password hashing; never store/return plaintext passwords or credential material.
- Account recovery must use verified channels, expiring single-use tokens, rate limits, non-enumerating responses, notification, tenant-safe admin recovery and session revocation.
- Secrets must be supplied through environment-specific configuration/secret management, least-privilege credentials and rotation; never hard-code them.
- Backup/restore is a first-class capability: consistent DB + file recovery, retention, off-site destination where appropriate, verification, alerts, restore drills, documented RPO/RTO. A backup on the same server alone is not disaster recovery.
- Security/accessibility targets: risk-appropriate OWASP ASVS verification and WCAG 2.2 AA. These are targets, not a current compliance/certification claim.
- Check the purchased source license and written rights before removing attribution, white-labelling or redistributing derivative code.

## 3. Repository map and actual baseline

### Legacy reference source

Projects observed in solution: `SeekerGateway`, `SeekerGateway.Models`, `SeekerGateway.DataAccess`, `SeekerGateway.Repository`, with solution `SeekerGateway.sln`.

Legacy technology observed in project/config source: ASP.NET MVC 5, .NET Framework 4.5.1, Entity Framework 6.2, ASP.NET Identity 1.0 / OWIN 3.0.1, old Newtonsoft.Json, Bootstrap 3, jQuery, Unity and Web API 2-style routing. These are reference facts, not target stack recommendations.

Branch-tree snapshot inventory: 1,814 blob entries; 209 C# files; 380 Razor views; 61 DbSet declarations; 61 explicit EF mapping registrations; SQL script with 62 CREATE TABLE declarations including EF migration history (61 domain tables); static scan previously counted 91 FK additions. There are many static assets and legacy package binaries as well. Counts are inventory aids, not proof every runtime route/flow has been covered.

Main legacy entry/config files:
- `SeekerGateway/Global.asax.cs`: registers MVC areas, Web API, MVC filters, MVC routes, bundles and Unity.
- `SeekerGateway/App_Start/RouteConfig.cs`: conventional MVC `{controller}/{action}/{id}` route.
- `SeekerGateway/App_Start/WebApiConfig.cs`: attribute routes plus `api/{controller}/{id}` Web API route. Therefore the API endpoint inventory is not closed merely because no `*ApiController.cs` filename was found.
- `SeekerGateway/Controllers/BaseIdentity/BaseController.cs`: legacy controller base; permission/menu handling and exception suppression require action/route tracing.
- `SeekerGateway/Controllers/BaseIdentity/AccountController.cs`: separate MVC Controller (not BaseController), login/register/signout paths.
- `SeekerGateway.DataAccess/1 EF/SIContext.cs`: EF6 DbSets and mappings.
- `db script.sql`: legacy SQL schema/seed reference.
- `License.txt`: jApCode Software Public License v1.1 text; it states interface/footer attribution restrictions and contains derivative-work/redistribution terms. Do not remove attribution or redistribute/white-label until rights are clarified in writing.

### Modern rebuild scaffold

- `modern/api/JunctionLms.Api/JunctionLms.Api.csproj`: ASP.NET Core Web SDK, `net10.0`, nullable enabled, implicit usings enabled, warnings as errors, OpenAPI package.
- `modern/api/JunctionLms.Api/Program.cs`: currently only development CORS for local Vite origins, development OpenAPI, `/health`, and root scaffold endpoint. No authentication, tenant middleware, persistence, domain APIs, module entitlements, authorization policies or business workflows are implemented there yet.
- `modern/web/package.json`: React 19, TypeScript 5.8, Vite 6 and lucide-react. Build script is `tsc -b && vite build`; it has not been executed in this audit.
- `modern/web/src/App.tsx`: demo dashboard with hard-coded Greenfield Academy/student/activity data and in-memory Add Student flow. Add Student is temporary; state resets on reload. It is not a real API-backed/persistent workflow.
- `modern/README.md`: intended database providers (PostgreSQL proposed first, MySQL, SQL Server after verification), storage abstraction targets and backup/restore requirements. These are plans, not implemented/verified integrations.
- Modern scaffold is isolated from legacy source; keep the reference application unchanged unless a specific, approved documentation or safety change is needed.

## 4. Legacy functional/domain inventory (source presence ≠ working modern feature)

The legacy MVC source inventory currently lists 65 controller files. Domains found in controller/model/view/schema source include:

| Domain | Observed reference concepts | Modern rebuild interpretation / mandatory review |
|---|---|---|
| Platform/identity | Account login/register/signout, users, roles, RoleUser, menu, menu permissions | New identity store, safe provisioning, session lifecycle, MFA/SSO extension points if needed; one canonical role assignment model; no self-assigned platform roles |
| Tenant/school configuration | AppSetting, generic Setting, session year | Separate platform configuration from tenant settings; tenant context trusted server-side; tenant-specific settings scoped and audited |
| People | Students, guardians, staff/users, visitors, guardian relations | Separate credentials from profiles; explicit student-guardian relationships; ownership/relationship authorization; sensitive DTO allowlists |
| Academic structure | Classes, sections, subjects/types, syllabus, class routine/day | Define uniqueness, effective academic session, timetable collision and assignment constraints |
| Attendance | Student and staff attendance, exam attendance | Explicit status model, date/session, duplicate keys, correction/approval audit, class/subject eligibility |
| Assignments | Assignment metadata, uploaded file/note/deadline | Define teacher publishing, learner submissions/resubmissions, safe upload, feedback/grading and due-date rules |
| Exams/results | Terms, schedules, grades, marks, suggestions, certificates, promotions | Eligibility, mark boundaries, totals/grade calculation, schedule collision, publication states, transactional promotion and audit |
| School finance | FeesHead, invoices, payment methods, income, expenses, ledger heads, salary/payroll | Separate invoice from transaction ledger; idempotent payments, receipts, refunds/reversals, immutable audit, server-calculated payroll, approval and period closing |
| Announcements | Events, holidays, news, notices | Draft/scheduled/published states, audience and tenant targeting, publish authorization and audit |
| Communications | Email messages, members/recipients, attachments, notifications | Actual provider/delivery state, retry and failure handling, private attachments, authorized recipients, typed notification targets; URL text alone is not authorization |
| Documents/files | MyDocument, assignment/email uploads, logo/image paths | Storage adapter, server-generated object keys, content/size validation, tenant ownership, authorized downloads, retention and malware-scanning policy |
| Library | Book/title, member, issue/return | Distinguish catalogue title from physical copies, circulation limits, due/overdue/renewal/fine rules, concurrency and audit |
| Transport | Routes, vehicles, transport members | Route/vehicle capacity, assignments, driver credential expiry and privacy |
| Hostel | Hostel, type, room, hostel member | Room capacity/occupancy, dates, allocation/release, billing if required; legacy master data does not prove complete accommodation workflow |
| Dashboard/layout | Home/dashboard, layout, menus | Tenant-scoped aggregate queries; no demo metrics in production; navigation is not authorization |
| Operations/security | Settings, upload folders, errors, caches, routing, deployment config | Secure configuration, health/readiness, audit logs, monitoring, backup/restore, dependency and license review |

Controller names, model properties and screens should be treated as evidence of legacy intent only. The modern product requirements must be written as complete user workflows and validated with the owner where business semantics are ambiguous.

## 5. Static source findings that materially affect the rebuild

All items below are static source observations; reachable exploitability and runtime behavior have not been demonstrated in this audit.

1. **Legacy credential handling:** Account login compares the stored password string directly with submitted password; registration assigns submitted password directly. User/Student/Guardian grid projections include Password fields in source. Modern APIs must never expose passwords, hashes, recovery tokens or secrets; use vetted identity and adaptive hashing.
2. **Hard-coded privileged DB credential:** a SQL connection string in legacy Web.config includes a privileged SQL login and hard-coded password. Secret value intentionally excluded. If it is valid/reused, rotate/revoke and review Git history, forks, distributed copies and backups. Removing it from current source alone does not erase history.
3. **Legacy configuration:** debug enabled, detailed errors/customErrors disabled and .NET Framework 4.5.1 target in legacy configuration.
4. **Account lifecycle risks:** MVC AccountController is outside BaseController; registration accepts form collection and assigns a fixed role ID; inspected POSTs lacked visible anti-forgery attributes/model validation. Signout is GET. Confirm actual filters/routes, but modern implementation must use explicit policies, antiforgery protection for cookie-auth state changes, safe provisioning and POST signout.
5. **Exception suppression:** BaseController auth/menu checks suppress exceptions in inspected paths. Could undermine fail-closed behavior; runtime bypass is not proven. Modern authorization must deny by default on authorization-store/cache failure.
6. **Authorization model ambiguity:** Role is directly linked from User while RoleUser also joins User/Role; MenuPermission can be role-level or user-specific. Precedence, multi-role semantics and deny behavior are unresolved. Modern design should choose a canonical model and document precedence.
7. **Navigation is not authorization:** legacy menu CRUD flags and URL checks are coarse, may differ for AJAX URLs, and can be cached. Every API/action/resource must have explicit policy and ownership checks; direct requests must be denied even if UI is hidden.
8. **Tenant boundary:** static scan did not find conventional tenant/school/customer/organization ID columns in the legacy SQL script. The old sample schema does not visibly encode the required tenant boundary. New schema and all query/write paths must enforce tenant scope, including unique constraints, jobs, files, exports, caches and audit events.
9. **Over-posting/broad queries:** sampled CRUD actions bind broad ORM entities and/or materialize broad DbSet results before projection. Use request DTO allowlists, server-derived tenant IDs, validated relationships, pagination and safe error responses.
10. **File uploads:** assignment/document/email attachments use legacy upload directories and some paths use permissive input handling or return exception text. Modern upload requires size/type/content checks, generated keys, private storage, safe errors and authorized download.
11. **Finance:** Invoice status/amount fields do not establish immutable payment ledger, gateway idempotency, refund/reversal or reconciliation. Salary/income/expense math and approvals require explicit rules and audit.
12. **Academic integrity:** attendance uses a simple nullable present flag in a sampled model; exam, promotion, timetable and circulation constraints are not fully established. Define status, uniqueness, eligibility, conflict, transaction and correction rules.
13. **Email/notification:** stored message, recipient, attachment or process URL does not prove actual delivery or authorization. Require provider integration, retry/receipt state and re-authorize target resource at access time.
14. **DES helper:** legacy Env Encrypt/Decrypt uses DES with fixed key/IV. Search results did not prove all call sites or live use; do not carry it into the modern system.
15. **License:** checked-in license text appears to require visible jApCode attribution and restrict derivative redistribution. Legal/contractual rights must be clarified before removing attribution or reselling derivative source.

## 6. Data model/schema reconciliation status

- `SIContext.cs`: 61 DbSet declarations and 61 explicit mapping registrations were counted.
- `db script.sql`: 62 CREATE TABLE declarations including `__MigrationHistory`; 61 domain tables.
- Static reconciliation previously found broad name/count alignment, 91 FK clauses versus 91 migration FK calls, and no differences in parsed column nullability/common base types/comparable string lengths/identity declarations across 61 shared tables.
- Previous static report says 61/61 domain tables have a primary key and no parsed FK endpoint/cascade mismatches were found. These are text-parser results only.
- Not yet established by actual database execution: full precision/scale/default/index/unique semantics, actual catalog equivalence, migration order/execution, constraints under writes, concurrency and provider-specific behavior.
- No database was connected or modified in this audit. No legacy seed/sample records need to be migrated into the rebuild.

## 7. Required modern architecture (target design, not yet implemented)

### 7.1 Tenant and request security

- Establish tenant context from trusted host/subdomain or validated authenticated identity and server-side tenant membership; never trust arbitrary client-provided tenant IDs.
- Platform Super Admin operations are explicitly platform-scoped and separately authorized. Tenant requests must not silently fall back to platform-wide data.
- Apply tenant filters in data access and reinforce them in domain/resource authorization. Add tenant-aware foreign keys/unique constraints where supported.
- Tenant scope must propagate to HTTP requests, background jobs, scheduled work, exports, file metadata/storage, caches, notifications, audit logs and integrations.
- Fail closed if identity, tenant membership, entitlement, permission store or policy evaluation is missing/unavailable.
- Test negative cases with two tenants for list/detail/create/update/delete, search, exports, attachments, notifications, background jobs and administrative operations.

### 7.2 Module entitlement and plug-and-play

Keep distinct entities/configuration for:
1. Platform module catalogue: module key, display metadata, dependencies, lifecycle/support status.
2. Tenant module allocation/entitlement: tenant, module, enabled/disabled, effective dates, configured by, reason and audit.
3. Runtime module capability/state: whether implementation and required infrastructure are available/healthy.
4. User permissions: actions a user may perform within the enabled module and tenant scope.

Only platform Super Admin can allocate/change customer modules. Tenant Admin manages only tenant data/users and only within allocated modules. Enforce entitlement server-side at request/job/export/file/integration boundaries. UI navigation is merely a presentation of server-authorized capabilities. Disabling a module must define behavior for existing data, inbound API calls, queued jobs, reports and dependencies; never delete customer data implicitly. If module dependency is unmet or implementation is absent, do not allow activation.

### 7.3 Identity and authorization

- Use ASP.NET Core Identity or equivalent vetted identity framework; secure adaptive password hashes.
- Separate User/Identity from Student, Guardian, Staff/Employee and other domain profiles.
- Define explicit roles/policies and resource permissions; decide if role-based permissions plus exceptions are needed. Avoid duplicate ambiguous role models.
- Provision platform Super Admin securely outside public self-registration. Initial bootstrap secret must be one-time/rotatable and not committed.
- Recovery: verified email/phone or authorized support flow, hashed/expiring single-use tokens, rate limits, non-enumerating responses, alerts and session revocation.
- State-changing cookie-auth endpoints require CSRF/antiforgery protection. Signout should be a state-changing POST where cookie auth is used.
- Audit role grants, module allocation, account disable/reset, permission changes and platform actions.

### 7.4 Persistence and database providers

- Start with one relational provider that can be tested in CI and developer environments; README proposes PostgreSQL first. Owner wants provider choice for cost/hosting flexibility.
- Add MySQL and SQL Server only with provider-specific EF Core packages, migrations, schema checks, integration test matrix, transaction/concurrency verification and documented limitations.
- Do not claim MongoDB support in initial scope without an explicit use case and a designed data model.
- Keep domain logic provider-neutral where practical but do not hide dialect/migration differences behind a false universal abstraction.
- Use transactions and constraints for critical invariants; never rely solely on client validation.
- Do not use production credentials/data during discovery or testing.

### 7.5 File storage

- Define an interface for Local persistent storage, configured Server volume, and Azure Blob adapter.
- Store metadata in DB (tenant, owner/resource, storage provider, generated object key, content type, byte size, checksum, created time, status); do not store user-supplied physical paths.
- Authorize every upload/download/delete, validate size and content, generate safe object names, prevent path traversal, keep private objects private, and define retention/cleanup and backup consistency.
- Shared/multi-instance deployments need shared durable storage; local ephemeral container storage is not sufficient.

### 7.6 Finance, audit and reliability

- Separate school fees from Junction SaaS subscription billing.
- Define invoice snapshots, payment attempts/transactions, receipts, idempotency keys, webhook signature validation, reconciliation, refunds/reversals and immutable audit records.
- Payroll uses server-calculated formulas, explicit pay periods, approvals, disbursement state and correction/reversal rather than silent overwrite.
- Critical bulk actions (promotion, payroll, imports, payment capture) require transactions, validation, safe retries and audit.
- Use structured logs without secrets, correlation IDs, health/readiness checks, monitored background jobs and deduplicated alerts.
- Backup must include DB plus files and configuration needed for recovery, with off-site copy as appropriate, retention, integrity verification, alerting, restore drill and documented RPO/RTO.

## 8. Hosting and setup expectations

Intended deployment profiles: (a) local/on-prem PC/server, (b) VPS/conventional web host, (c) Azure/cloud. Verify each independently; do not claim universal compatibility.

A setup wizard/runbook should validate:
- Supported OS/runtime and required SDK/runtime distinction.
- Chosen DB engine/version, connection and least-privilege DB account, migration permissions.
- Secrets/configuration, TLS/domain/proxy, CORS and allowed origins.
- Persistent storage permissions/capacity and selected file adapter.
- Super Admin bootstrap and first tenant provisioning.
- Module allocation, initial tenant settings and safe sample/demo data distinction.
- SMTP/notification provider credentials and delivery test if enabled.
- Backup destination, schedule/timezone, retention, destination access, test backup and readable artifact; clearly warn about same-server-only backups.
- Health checks, logs, alert destination, restore procedure and operator access.
- A fresh-install path that does not rely on legacy DB, manually edited files or undocumented steps.

Detailed operational checklist: `CLIENT_DEPLOYMENT_RUNBOOK.md` and modern README. Verify they stay aligned with actual implementation.

## 9. Functional test strategy — workflow-level, not line-level

No build or runtime/integration/security/restore test has been verified in the current audit. When implementation is ready, run a focused test suite in a clean disposable environment.

### Critical test groups

1. **Tenant isolation:** Tenant A cannot list/read/change/delete/export Tenant B records or files; verify all relevant domains and background jobs.
2. **Platform vs tenant admin:** only platform Super Admin can allocate modules, create platform operators or change platform-wide settings; tenant admins cannot elevate.
3. **Module enforcement:** disabled/unimplemented module APIs/jobs/files/integrations are denied server-side; re-enable behavior and existing data are explicit.
4. **Identity:** password hashing, login throttling, recovery token expiry/single use, non-enumeration, session revocation, antiforgery, safe signout, inactive account behavior.
5. **Authorization failure:** missing claims, missing tenant membership, stale permissions, cache/DB failure all deny by default.
6. **CRUD correctness:** DTO over-posting, required fields, relationships across tenants, pagination, validation, optimistic concurrency and safe errors.
7. **Academic rules:** duplicate attendance, invalid marks, exam schedule conflict, promotion/roll uniqueness, assignment due date/submission and correction audit.
8. **Finance:** amount calculation, duplicate webhook/payment retry, idempotency, refund/reversal, receipt integrity, payroll calculation and closed period behavior.
9. **Files:** invalid type/oversize, traversal, spoofed content type, unauthorized/cross-tenant download, deletion/retention and storage outage.
10. **Communications:** recipient authorization, provider failure/retry, duplicate sends, attachment permissions and typed notification targets.
11. **Database:** clean migrations on disposable instance for each claimed provider, actual catalog inspection, transaction and concurrency behavior.
12. **Backup/restore:** DB and files restore to isolated environment; verify integrity and document measured recovery time/data loss.
13. **Frontend:** API error/loading/empty states, accessible keyboard flows, no hardcoded production-looking metrics, tenant/module-aware navigation that reflects backend capabilities.
14. **Deployment:** fresh install per supported profile, configuration validation, no secret leakage, health/readiness and rollback procedure.

Tests must be tied to commit SHA, exact command, environment/provider and pass/fail evidence. Do not create tests unrelated to real behavior just to increase counts.

## 10. Known open decisions (do not silently invent answers)

- Confirm .NET 10 SDK/runtime and hosting support in the intended build/deploy environment.
- Confirm first supported database and exact support matrix. README proposes PostgreSQL first, MySQL and SQL Server after verification.
- Confirm tenant resolution strategy (subdomain/custom domain/header only for trusted internal contexts) and whether a user can belong to multiple tenants.
- Define platform Super Admin bootstrap, MFA requirement and emergency access process.
- Define role/policy matrix for school admin, staff/teacher, student, guardian, finance and other personas.
- Define module catalogue/dependencies, default allocations, disable semantics, data retention and audit.
- Confirm detailed business rules for fee plans/discounts/fines, payment gateways, refunds, payroll, grading, promotion, attendance, assignment submissions, library, transport, hostel and notification channels.
- Confirm email/SMS providers and data retention/privacy requirements.
- Confirm hosting profiles and whether local/server file storage is expected for multi-instance installs.
- Confirm license/attribution and white-label/redistribution rights with written evidence.
- Confirm backup destination options, schedule/retention defaults and RPO/RTO per hosting profile.
- Confirm localization/time zone/currency and accessibility acceptance criteria.

## 11. Current status and what “complete analysis” means

### Status snapshot

- Legacy repository/file inventory and initial static discovery: substantial, but not all route/action behavior is closed.
- 65 legacy MVC controller files found and file-level static pattern pass previously marked complete.
- Focused action inventories exist for multiple high-risk controller groups, but **no controller is marked action-level closed**.
- MVC routing and Web API routing source are identified. Full enumeration of API controller types, action selectors, attribute routes, inherited/global filters and other endpoint surfaces remains a required gate.
- SQL/EF reconciliation has substantial static comparison; actual migrations/catalog/runtime remain unverified.
- Modern API is scaffold-only (health/root/OpenAPI); modern frontend is demo/in-memory UI.
- Build, DB migrations, integration/security tests, backup/restore drills and deployment have not been run/verified in this audit.
- Current weighted audit estimate in `AUDIT_PROGRESS_AND_ACTION_MATRIX.md`: **42% complete / 58% remaining**. Weights: static discovery/schema (35% weight × 85% completion), action-level authorization/tenant/business-rule evidence (35% × 35%), runtime/build/database/security/recovery (30% × 0%) = 42%. Do not inflate this percentage without new evidence.

### Completion gate A — source inventory and behavior analysis

For every endpoint/action (MVC, Web API, route attributes, filters, file handlers, jobs, exports and integration callbacks), record:
- File/class/method, route/verb and route resolution.
- Inherited/global authorization/filter behavior and whether exceptions fail open/closed.
- Actor/role/policy and tenant-context source.
- Tenant predicate and object/relationship ownership checks.
- Module entitlement enforcement.
- Request DTO/over-posting exposure and validation.
- Sensitive output fields and pagination.
- DB writes, transactions, external side effects and idempotency.
- Error handling, logging and audit.
- Required positive/negative tests and actual evidence.
- Status: open / partial static review / action-level reviewed / runtime verified.

No action is “closed” because a source file has been read; all fields and test evidence must be addressed.

### Completion gate B — data and business rules

- Reconcile all entities, mappings, SQL tables, relationships, constraints, indexes, seeds and domain invariants.
- Map legacy workflows to modern target workflows and mark preserve/change/drop decisions.
- Record unresolved rules for owner decision; do not guess.
- Distinguish optional modules from core cross-cutting security/tenant foundations.

### Completion gate C — executable verification

- Clean build in supported environment.
- Fresh migrations against disposable DB and catalog inspection.
- Workflow tests including negative authorization/tenant/module cases.
- Provider-specific integration tests for every claimed DB/storage provider.
- Security checks for dependency versions, secrets, configuration, license and upload boundaries.
- Backup/restore drill for DB and files.
- Fresh setup/deployment verification per supported hosting profile.
- Evidence tied to commit and environment.

**Only when all applicable gates are evidenced can the analysis be called complete.** Runtime verification can remain separate from static analysis, but must be explicitly reported as such.

## 12. Execution order after analysis (implementation plan)

1. Close source inventory gaps: MVC and Web API action/route inventory, filters, endpoint surfaces, authorization/tenant/module matrix.
2. Record owner decisions for open architecture/business rules without blocking on speculative extras.
3. Confirm SDK and database provider baseline in a safe environment; do not touch production.
4. Build core platform foundations first: configuration/secret validation, identity, tenant model/context, platform-vs-tenant authorization, module catalogue/tenant allocation, audit/logging.
5. Add relational persistence and migrations with tenant-aware constraints and tests.
6. Complete one vertical slice end-to-end (suggested first slice: platform Super Admin provisions tenant, assigns modules, tenant admin signs in and manages one scoped resource; every request persists in DB and negative cross-tenant/module tests pass).
7. Add academic and operational modules incrementally using the agreed entitlement and storage patterns.
8. Implement finance and communications only with explicit business rules, transactions, idempotency and audit.
9. Implement backup/restore and setup wizard before claiming install/production readiness.
10. Complete accessible responsive UI and API integration; remove demo hardcoded data from any path presented as functional.
11. Verify each advertised database/storage/hosting profile.
12. Produce a final audit report with evidence, unresolved exceptions and owner approval gates; do not merge/deploy without approval.

## 13. Reporting standard

Every progress update must answer:
- What exact files/code were inspected or changed?
- What concrete behavior or decision is now established?
- What remains open?
- Were build/tests/migrations actually run? Which command/environment/result?
- What is the updated weighted estimate and why?
- Which commit/branch contains the work?

Avoid updates that merely say “continued,” add a list of signatures without reviewing method bodies, or create a new document that duplicates existing facts without closing a gap.

## 14. Immediate next source-review tasks

1. Enumerate every `ApiController` subclass, attribute-routed action and non-MVC endpoint in the full project, starting from `WebApiConfig.cs`, project references and source types—not filenames alone.
2. Finish controller/action-body reviews for the remaining domains (academic structure, announcements, library, masters, visitor/layout/dashboard, transport/hostel) and reconcile each with the matrix.
3. Inspect repositories, model validation, global/inherited filters, upload/download endpoints, background jobs, exports, AJAX actions and all external side effects.
4. Trace schema/entity relationships and seed dependencies; resolve role model and tenant boundary in target design.
5. Only after these source gates are documented, start safe build/database/runtime verification. Do not mislabel static source work as runtime testing.

## 15. Evidence document index

- [Agent handoff and system guide](AGENT_HANDOFF_AND_SYSTEM_GUIDE.md)
- [Master system flow and functionality map](MASTER_SYSTEM_FLOW_FUNCTIONALITY_MAP.md)
- [Phase 1 discovery and requirements register](PHASE_1_DISCOVERY_AND_REQUIREMENTS_REGISTER.md)
- [Audit progress and action-level coverage matrix](AUDIT_PROGRESS_AND_ACTION_MATRIX.md)
- [Consolidated static audit report](PHASE_1_STATIC_AUDIT_REPORT.md)
- [Legacy controller inventory](LEGACY_CONTROLLER_INVENTORY.md)
- [Schema reconciliation: SQL vs EF6](SCHEMA_RECONCILIATION_SQL_EF6.md)
- [Legacy authorization/routing trace](LEGACY_AUTHORIZATION_ROUTING_TRACE.md)
- [Identity and authorization audit](IDENTITY_AUTHORIZATION_AUDIT.md)
- [Tenant/data-isolation audit](TENANCY_AND_DATA_ISOLATION_AUDIT.md)
- [Action review: identity and people](ACTION_LEVEL_ACCESS_REVIEW_IDENTITY_AND_PEOPLE.md)
- [Action review: finance, documents and uploads](ACTION_LEVEL_REVIEW_FINANCE_DOCUMENTS_UPLOADS.md)
- [Action review: income, expenses and fee heads](ACTION_LEVEL_REVIEW_INCOME_EXPENSES_FEE_HEADS.md)
- [Action review: payroll, ledger, events and holidays](ACTION_LEVEL_REVIEW_PAYROLL_LEDGER_EVENTS_HOLIDAYS.md)
- [Action review: communications, settings and facility masters](ACTION_LEVEL_REVIEW_COMMUNICATIONS_SETTINGS_FACILITY_MASTERS.md)
- [Action review: login, registration and sessions](ACTION_LEVEL_REVIEW_LOGIN_REGISTRATION_SESSIONS.md)
- [Action review: uploads and API baseline](ACTION_LEVEL_REVIEW_UPLOADS_API_BASELINE.md)
- [Focused high-risk action inventory](FOCUSED_ACTION_INVENTORY_HIGH_RISK_CONTROLLERS.md)
- [Action review: authorization, academic and communications](ACTION_LEVEL_REVIEW_AUTHZ_ACADEMIC_COMMUNICATIONS.md)
- [Action review: events, holidays, news and notices](ACTION_LEVEL_REVIEW_ANNOUNCEMENTS_EVENTS_HOLIDAYS_NEWS_NOTICES.md)
- [Action review: academic structure classes, sections, subjects and routines](ACTION_LEVEL_REVIEW_ACADEMIC_STRUCTURE_CLASSES_SECTIONS_SUBJECTS.md)
- [Focused security review: legacy BaseController authorization](FOCUSED_SECURITY_REVIEW_LEGACY_BASECONTROLLER_AUTHORIZATION.md)
- [Action review: library and visitor register](ACTION_LEVEL_REVIEW_LIBRARY_AND_VISITOR_REGISTER.md)
- [Action review: transport and hostel](ACTION_REVIEW_TRANSPORT_HOSTEL.md)
- [Client deployment runbook](CLIENT_DEPLOYMENT_RUNBOOK.md)

## Change log

- 2026-10-25: Consolidated owner-approved product decisions, repository inventory, modern scaffold reality, legacy static findings, target architecture, verification gates, open decisions, execution order and evidence links into a single canonical agent handoff. This is a living document; update it only when new source evidence, verified implementation, or owner decisions justify the change.


### Endpoint surface and repository boundary update — 2026-10-25

See `ENDPOINT_SURFACE_AND_REPOSITORY_SECURITY_REVIEW.md` for source-specific findings. Both MVC and legacy Web API routing are registered; the Web API has attribute routes plus `api/{controller}/{id}`. The MVC global filter file inspected registers `HandleErrorAttribute`, not a global authorization filter. Generic repository helpers do not inherently apply tenant/resource filters, and `ExecuteSqlQuery(string sql)` needs call-site classification. The modern API's inspected Program.cs maps only root and static health endpoints and has no visible auth/tenant/module/persistence registration. These are static findings; route execution, full API controller absence/presence, build and runtime behavior remain unverified. The audit estimate remains 42%.


### Email, attendance, exam marks and repository review — 2026-10-25

See `ACTION_LEVEL_REVIEW_EMAIL_ATTENDANCE_EXAM_REPOSITORY.md`. Modern application services must apply trusted tenant/resource scope, narrow DTO mapping, bounded queries, validation of linked academic records, explicit attendance/mark business keys, and auditable status changes. The generic legacy repository is SQL Server-specific and exposes unrestricted query helpers plus raw-string SQL execution; all call sites remain to be classified. Email content/recipients require relationship-based authorization and safe rich-text handling. These are source-derived design requirements; runtime behavior remains unverified.


### Uploads, finance and staff attendance review — 2026-10-25

See `ACTION_LEVEL_REVIEW_UPLOADS_FINANCE_STAFF_ATTENDANCE.md`. Modern file storage must use opaque server-generated IDs and private storage with relationship-based download authorization; finance must use server-calculated values, immutable issued-invoice snapshots, idempotent payment posting and auditable reversals; attendance must define unique business keys, statuses and corrections. Helper implementation, complete download route inventory and end-to-end financial behavior remain open.

## Focused review — MVC authorization, output encoding and API surface (2026-10-25)

Added [Focused Review: MVC Authorization, Output Encoding and API Surface](FOCUSED_REVIEW_MVC_AUTHORIZATION_OUTPUT_ENCODING_API_SURFACE.md).

- MVC global filter registration inspected here adds only error handling; Web API routing is enabled, but branch-local endpoint inventory is still not conclusive.
- Legacy `BaseController` catches broad exceptions around identity/menu checks; this can permit execution to continue after authorization logic errors and needs default-deny redesign plus isolated tests.
- Shared layout uses `Html.Raw` for tenant school name/footer; selected DataTables views concatenate database values into HTML strings. These are output-encoding/stored-XSS sinks to remediate and test, not runtime-confirmed exploits.
- GET sign-out and login POST anti-forgery posture require modernization/verification.
- Generic repository raw SQL method has no parameter interface; call sites still need conclusive enumeration.
- No build/tests/HTTP/database operations occurred. Weighted audit estimate remains 42%.


## Focused review — identity claims, role grids and permission cache (2026-10-25)

Added [Focused Review: Identity, Role and Permission Cache](FOCUSED_REVIEW_IDENTITY_ROLE_PERMISSION_CACHE.md).

- Legacy role administration grids project `Password` from user, guardian and student records. This confirms a sensitive-field response projection in source, not unauthenticated exposure; effective authorization needs isolated verification.
- Identity helpers use `SingleOrDefault()` for claims and callers parse claim values; duplicate/malformed claims can throw. Base controller swallows broad exceptions around identity and menu permission checks, a fail-closed redesign requirement.
- Navigation helper concatenates database-backed menu icon/text/URL into a hand-built `MvcHtmlString`, another output-encoding sink.
- Per-user menu permission cache lasts 50 minutes, alongside a separate global cache; permission invalidation requires a consistent server-side policy, not UI-only checks.
- Legacy DES utility uses a fixed key/IV constant; all call sites remain to be enumerated.
- No build, tests, HTTP requests or database operations. Weighted estimate remains 42%; action-level and runtime gates remain open.


## Full-file batch reviewed — EF6 core/finance/operations mappings (2026-10-25)

Added [Focused Full-File Review — EF6 Mappings: Core, Finance and Operations](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_CORE_FINANCE_OPERATIONS.md). This batch reviewed 20 complete mapping files: User, Student, Guardian, Role, RoleUser, MenuPermission, Invoice, SalaryPayment, MyDocument, EmailAttachment, Setting, student/staff attendance, exam marks/schedule, promotion, library circulation, transport/hostel memberships and notifications.

Key architectural evidence:
- Credentials are represented directly on User/Student/Guardian profiles in legacy mappings; rebuild must centralize credentials in identity and never expose them in profile DTOs.
- User has direct RoleId while RoleUser separately maps user-role assignments; choose one canonical authorization model after confirming semantics.
- No explicit tenant FK is visible in these 20 mapping constructors. This is not proof that the whole legacy system has no indirect scoping, but modern tenant ownership must be explicit.
- Cascades can remove attendance, exam, email, membership and salary-payment history; deletion/retention rules must be designed per entity.
- Optional principal links for documents/transport/hostel require ownership invariants; stored file URLs and notification process URLs are not authorization.
- Finance, attendance, exam and promotion constraints require server-side business validation plus appropriate DB constraints/transactions/idempotency.

This is a 20-file batch, not closure of all 61 mappings. No DB catalog query, migration, build or tests were run. Progress estimate stays 42% until action-level and runtime exit criteria have measurable evidence.


## Latest full-file review — all EF6 mappings (2026-10-25)

All **61/61** files under `SeekerGateway.DataAccess/Maping/` have received focused full-file static inspection. Read the two evidence reports:
- [Core, finance and operations mappings](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_CORE_FINANCE_OPERATIONS.md)
- [Academic, finance and facilities mappings](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_ACADEMIC_FINANCE_FACILITIES.md)

Do not interpret this as a complete database/runtime audit. The remaining work includes model and migration reconciliation, actual database catalog verification on a disposable database, full action-level tenant/permission/module/business-rule evidence, build/runtime checks, and risk-based integration/security tests. Key mapping-derived design requirements: central identity rather than profile passwords, one canonical role model, explicit tenant ownership, deliberate delete/archive rules, typed and constrained academic/financial data, transactional/idempotent business operations, and authorized private-file access.

Weighted audit estimate is now **44%**: repository discovery/static source/schema 90% of 35%; action-level authorization/tenant/module/business-rule evidence 35% of 35%; build/database/runtime/security/recovery verification 0% of 30%. The rounded total is 44%. No build, DB operation, migration, HTTP/runtime test, merge or deployment has been performed in this review.


## Full-file review — domain models batch 1 (2026-10-25)

Added [Focused Full-File Review — Domain Models Batch 1](FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_1.md). Twenty complete model files were read: identity/people, roles/menu permissions, tenant school settings, classes/routines/assignments/certificate templates, invoice/income/expense/payroll, student attendance and email recipients/attachments.

Evidence-based conclusions:
- Legacy User, Student and Guardian model classes contain Password fields; modern identity credentials must be centralized and excluded from profile DTOs.
- User has RoleId and a RoleUser collection; RoleUser is a separate user-role join, so target authorization needs one canonical role assignment model.
- AppSetting has school-level configuration but no TenantId property in this class; modern tenant-owned configuration needs explicit tenant association.
- Attendance uses nullable IsPresent without a richer status/business key in this model; academic and finance invariants need explicit domain validation, constraints and transactional handling.
- Invoice and payroll model properties do not by themselves establish immutable transaction history, idempotency, reconciliation or audited reversals.
- Menu metadata, certificate templates, school footer and stored file URLs are untrusted content/resource references, not safe HTML or authorization.

This is 20 model files, not all 62 model files or a closed controller audit. No build, test, HTTP, database or migration work was performed. The weighted overall estimate remains **44% complete / 56% remaining**: static discovery/schema 90% of 35%; action-level evidence 35% of 35%; executable verification 0% of 30%. Historical entries above retain their original as-of snapshots; this is the latest baseline.


## Full-file review — domain models batch 2 (2026-10-25)

Added [Focused Full-File Review — Domain Models Batch 2](FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_2.md). Sixteen complete model files were reviewed: exam term/schedule/marks/grades/attendance/suggestions, fee heads, events, holidays, hostel/rooms/members and reference lookups.

Key evidence-based requirements:
- ExamMark contains student, term, class, subject, section, marks and grade links; the class itself does not enforce those linked records are consistent or that marks follow configured bounds.
- ExamGrade mark ranges require ordering/non-overlap rules; ExamSchedule requires time and room-conflict validation.
- Event and Holiday need tenant/calendar/audience scope and valid date ranges.
- HostelMember has optional UserId and StudentId while requiring a room; the target needs an exactly-one-principal rule, capacity checks, effective dates and transactional occupancy.
- FeesHead changes must not silently alter historical issued invoices; use effective dating and invoice snapshots.
- Lookup models require an explicit decision about platform-global versus tenant-configurable ownership.

This is a further 16-file batch, not closure of all model classes or related controllers. No build, test, HTTP, database or migration work was performed. Weighted audit baseline remains **44% complete / 56% remaining**; runtime verification remains 0%. Historical status entries retain their original as-of snapshots.


## Full-file review — domain models batch 3 (2026-10-25)

Added [Focused Full-File Review — Domain Models Batch 3](FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_3.md). Twenty-two complete model files were reviewed in this batch (Income/Invoice were re-read for cross-check and are not new-file count): library book/member/circulation, documents, notifications, news/notices, ledger/payment methods/payroll grades, academic session/subject/section/syllabus/promotion, generic settings and transport.

Key cross-file requirements:
- Library title/catalogue and physical copies must be distinguished if copy-level circulation is required; issue/return must be transactional and prevent concurrent duplicate issue.
- Document and notification URL fields are references, not authorization. Use private storage, typed resource IDs and relationship/tenant-aware checks.
- News/notice need tenant-scoped audience and explicit publication lifecycle, with safe HTML handling.
- Session uniqueness, class/section/subject consistency, exam-mark relationships and student promotion require transactional business validation.
- Payroll and finance values need typed numeric fields, server-side calculations and immutable snapshots/reversals.
- Transport route vehicle assignment should be relational, not a free-form string; membership needs exactly-one-principal and capacity/eligibility rules.
- Generic key/value settings are not a secret store and need separation between platform and tenant configuration.

No build, tests, HTTP requests, database access, migrations or catalog queries were performed. Weighted baseline remains **44% complete / 56% remaining**; action-level and runtime verification gates remain open.


## Domain model full-file inventory closure — 2026-10-25

Added [Focused Full-File Review — Domain Models Batch 4](FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_4.md). The final three model classes reviewed were EmailMessage, UserAttendance and Visitor.

**File-pass status:** all **61/61** C# files under `SeekerGateway.Models/Models/` have now received full-file static review across four batch reports:
- [Batch 1 — identity, permissions, academic basics and finance](FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_1.md)
- [Batch 2 — exams, fees, events, holidays and hostel](FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_2.md)
- [Batch 3 — library, documents, communications, settings, promotion and transport](FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_3.md)
- [Batch 4 — final three model files](FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_4.md)

This closes the model-class *file-reading* inventory only. It does not establish runtime safety, close controller actions, prove all database constraints or complete route/tenant/module authorization evidence. No build, tests, HTTP requests, database operations, migrations, merge or deployment were performed. Weighted audit baseline remains **44% complete / 56% remaining**.


## Full-file EF6 mapping review — batch 1 (2026-10-25)

Added [Focused Full-File Review — EF6 Mappings Batch 1: Exams, Messaging, Fees, Events & Hostel](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_1_EXAMS_MESSAGING_HOSTEL.md). Twelve complete mapping files were reviewed and compared with model-class observations.

Important confirmed mapping details:
- ExamAttendance, ExamMark, ExamSchedule and ExamSuggestion all have required ExamTerm relationships configured with cascade delete enabled; this can affect historical exam child records if a term is deleted, subject to deployed schema/runtime behavior.
- ExamMark requires Student, Term, Class, Subject, Section and Grade relationships, but those FKs do not establish that the linked records are mutually consistent or tenant/session aligned.
- HostelMember requires HostelRoom with cascade delete enabled and has optional User and Student relationships; the mapping does not declare an exactly-one-principal or occupancy-capacity invariant.
- Event targets a Role relationship; this alone does not establish tenant-aware audience scope.
- Mapping-level constraints include several text max lengths; business invariants such as grading ranges, schedule conflicts, fee snapshots and date validity remain unproven by these mapping files.

This is 12/61 mapping files in the current mapping review sequence. No build, tests, HTTP requests, DB access, migrations, catalog queries, merge or deployment were performed. Weighted audit baseline remains **44% complete / 56% remaining**.


## Full-file EF6 mapping review — batch 2 (2026-10-25)

Added [Focused Full-File Review — EF6 Mappings Batch 2: Finance, Identity, Library & Hostel](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_2_FINANCE_IDENTITY_LIBRARY.md). Twelve more complete mapping files were read and cross-checked: Expense, Gender, Guardian, GuardianRelation, HostelRoom, HostelType, Income, Invoice, Language, LedgerHead, LibraryBook and LibraryIssueAndReturn.

Key observations:
- Expense/Income require ledger-head and payment-method references; Income also requires a session. These FKs do not establish tenant/accounting-period alignment, idempotency, settlement or reversals.
- Invoice requires Student, PaymentMethod is optional, and the mapping does not by itself provide immutable invoice/payment ledger semantics.
- Guardian requires GuardianRelation and Role; legacy Guardian.Password is mapped with max length 100. Modern credentials must be centralized, and role assignment must be server-controlled.
- LibraryBook.Price is mapped as a bounded string; target design should use typed monetary values and distinguish catalogue from physical copies when circulation requires it.
- HostelRoom requires Hostel but mapping does not encode room-number uniqueness or occupancy/capacity rules.
- LedgerHead has a self-referencing parent; prevent cycles and unsafe mutation/deletion of posted-account references.

Mapping review progress: **24/61** files across batches 1–2. No build, tests, HTTP requests, database access, migrations or catalog queries were performed. Weighted audit baseline remains **44% complete / 56% remaining**.


## Full-file EF6 mapping review — batch 3 (2026-10-25)

Added [Focused Full-File Review — EF6 Mappings Batch 3: Permissions, Documents, Promotion](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_3_PERMISSIONS_DOCUMENTS_PROMOTION.md). Twelve complete mapping files reviewed: LibraryMember, MDay, Menu, MenuPermission, MyDocument, News, Notice, Notification, PaymentMethod, Promotion, Role and RoleUser.

Important findings:
- LibraryMember and MyDocument each have optional User and Student FKs but no invariant in the mapping requiring exactly one owner; confirm SQL constraints and enforce the intended owner rule in the modern model.
- MenuPermission requires Role and cascades on role deletion; RoleUser cascades on role and user deletion. Menu metadata is not complete authorization enforcement. Legacy direct role fields plus RoleUser join still need canonical semantics.
- Notification stores table-name/resource-like and URL fields; a stored URL is not access authorization. Modern design should use typed references and authorize when opened.
- Promotion has required student/session/class/section/exam-mark relationships, but these FKs alone do not guarantee cross-record consistency or unique destination roll numbers.
- News/Notice mappings do not themselves establish tenant audience, publication workflow or recipient-level authorization.

Mapping review progress: **36/61** across batches 1–3. No build, tests, HTTP calls, database operations or migrations have been run. Weighted audit baseline remains **44% complete / 56% remaining**.


## EF6 mapping inventory closure — batch 5 (2026-10-25)

Added [Focused Full-File Review — EF6 Mappings Batch 5: Transport, Attendance & Identity](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_5_TRANSPORT_ATTENDANCE_IDENTITY.md).

**Static mapping inventory: 61/61 files reviewed in full across five batches.** Reports:
- `FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_1_EXAMS_MESSAGING_HOSTEL.md`
- `FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_2_FINANCE_IDENTITY_LIBRARY.md`
- `FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_3_PERMISSIONS_DOCUMENTS_PROMOTION.md`
- `FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_4_PAYROLL_ACADEMICS_TRANSPORT.md`
- `FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_5_TRANSPORT_ATTENDANCE_IDENTITY.md`

Batch 5 findings include: route-to-vehicle assignment is a string field rather than a mapped TransportVehicle FK in TransportRouteMap; staff User profile still maps Password; staff attendance cascades on User deletion; and visitor mapping does not establish tenant/site scope or retention rules. Verify the actual SQL catalog and application behavior before treating any missing mapping-level constraint as absent from the deployed schema.

This closes only the **static EF6 mapping-file inventory**, not the repository audit. No build, tests, HTTP calls, database connection, migration or catalog query was performed. Weighted overall audit baseline remains **44% complete / 56% remaining**.


## Full-file EF6 migration/context/SQL review (2026-10-25)

Added [Focused Full-File Review — EF6 Initial Migration, Context & SQL Script](FOCUSED_FULL_FILE_REVIEW_EF6_INITIAL_MIGRATION_CONTEXT_SQL_SCRIPT.md). Complete static reads covered `SIContext.cs`, the initial migration, its generated designer metadata, `Configuration.cs`, and `db script.sql`.

Static text counts:
- SIContext: 61 DbSets and 61 explicit mapping registrations.
- Initial migration: 61 CreateTable, 61 primary keys, 91 foreign keys, 91 index declarations, 18 cascade-delete FKs, and 61 DropTable operations in Down().
- SQL script: 62 tables (61 domain tables plus `__MigrationHistory`), 91 FK additions, 18 cascade-delete clauses, and 332 INSERT statements.
- Parsed migration/script table names align: same 61 domain tables; SQL script additionally includes `__MigrationHistory`.

Key operational cautions: migration rollback drops all domain tables; SQL script selects a fixed database and contains SQL Server-specific syntax and sample data; migration configuration disables automatic migrations and Seed() is empty. These files were not executed and no database catalog was queried. The counts describe checked-in source only, not a live database. Overall weighted audit baseline remains 44% complete / 56% remaining.


## DataAccess project/configuration review (2026-10-25)

Added [Focused Full-File Review — DataAccess Project Configuration, Packages & Metadata](FOCUSED_FULL_FILE_REVIEW_DATAACCESS_PROJECT_CONFIG_PACKAGES_METADATA.md). Complete static reads covered `SeekerGateway.DataAccess.csproj`, `packages.config`, `App.config` and the initial migration's embedded `.resx`.

Key findings:
- Legacy non-SDK MSBuild project targets .NET Framework 4.5.1 and explicitly includes 61 mapping files, EF6 6.2.0 and SQL Server provider references.
- DataAccess packages.config declares EntityFramework 6.2.0 targeting net451.
- App.config configures EF6 SQL Server and LocalDB; it does not configure MySQL/PostgreSQL or a portable provider switch.
- The context's named connection string is supplied by the consuming application's effective config; library App.config itself does not prove production connection configuration.
- The .resx contains generated compressed target-model metadata and dbo default schema, not an independently executable migration or proof of application.

No build, restore, vulnerability scan, database connection or migration was performed. Overall weighted audit baseline remains 44% complete / 56% remaining.


## Legacy repository abstraction full-file review (2026-10-25)

Added [Focused Full-File Review — Legacy Repository Abstraction](FOCUSED_FULL_FILE_REVIEW_LEGACY_REPOSITORY_ABSTRACTION.md). Complete reads covered BaseRepository, IBaseRepository, project/config/package files, AssemblyInfo and repository notes.

Key findings:
- Repository notes say this generic repository is optional/not currently used; confirm audited-branch call sites before assuming it is a live universal access path.
- GetAll/GetAllCustom/GetAllIncluding/GetById provide no built-in tenant/resource authorization scope.
- Edit(T entity) marks the full entity Modified, which is risky when combined with direct client entity binding.
- ExecuteSqlQuery(string sql) uses SQL Server SqlCommand with no parameter API at this boundary; injection depends on upstream call sites, which still require tracing. Connection/command cleanup is not exception-safe.
- Legacy repository project targets .NET Framework 4.5.1 and EF6/SQL Server.

No build, tests, HTTP/runtime trace, database operation or exploit attempt was performed. Weighted overall audit baseline remains 44% complete / 56% remaining.


## MVC/Web API bootstrap and effective configuration review (2026-10-25)

Added [Focused Full-File Review — MVC/Web API Bootstrap and Web.config](FOCUSED_FULL_FILE_REVIEW_MVC_WEBAPI_BOOTSTRAP_AND_WEB_CONFIG.md). Complete reads covered MVC/Web API route registration, OWIN startup/auth, Global.asax, web project/package manifest and Web.config.

Key findings:
- Both MVC conventional routes and Web API conventional/attribute routes exist; MVC filename inventory alone cannot prove the API endpoint surface is complete.
- OWIN cookie auth is configured, but startup itself does not establish global API authorization or trusted tenant-resolution policy. MVC global filters previously inspected include HandleError rather than global authorization; per-endpoint protection remains to be inventoried.
- Web.config has source-controlled privileged SQL credentials (secret intentionally omitted here), debug enabled, customErrors off and Full trust. Rotate/review any live or reused credentials; remove secrets from code/history and harden production configuration.
- Project targets .NET Framework 4.5.1 and uses legacy MVC/Web API/Identity/OWIN/EF packages. The csproj has two Newtonsoft.Json reference HintPaths (6.0.4 and 5.0.6), while packages.config declares 6.0.4; actual resolution requires build verification.
- SQL Server provider is configured; no provider-neutral MySQL/PostgreSQL support is established.

No build, restore, advisory scan, HTTP/runtime test or DB operation was performed. Overall weighted audit baseline remains 44% complete / 56% remaining.


## Controller route/inheritance surface sweep (2026-10-25)

Added [Controller Surface Sweep — Route and Inheritance Inventory](CONTROLLER_SURFACE_SWEEP_ROUTE_INHERITANCE_INVENTORY.md). The branch tree has 65 C# controller paths. Source sweeps in coherent batches classified common inheritance/routing patterns and checked for direct repository raw-SQL helper calls.

Key observations:
- Web API route registration exists, but no controller filename in the MVC controller directory contains “Api”; this does not conclusively prove there are no API controller classes elsewhere.
- `AccountController` and `LayoutController` inherit directly from MVC `Controller`, not `BaseController`; their protection and output behavior require separate review.
- Controller batches reviewed predominantly use `BaseController` and scaffolded `[HttpPost]` write actions; verb attributes alone do not prove authorization, anti-forgery, tenant scope or validation.
- No direct `ExecuteSqlQuery(`, `SqlCommand`, `ExecuteSqlCommand` or `FromSql` token was found in the controller files scanned; this does not exclude raw SQL in services/helpers or alternate APIs.
- Full C# API-type scan, action-by-action matrix and file-serving route inventory remain outstanding.

No build, HTTP/runtime test, database operation or exploit attempt was performed. Overall weighted audit baseline remains 44% complete / 56% remaining.


## Complete module review — Accounting & Finance (2026-10-25)

Added [Full Module Review — Accounting & Finance](FULL_MODULE_REVIEW_ACCOUNTING_FINANCE.md). All six controllers in `SeekerGateway/Controllers/Accounting/` were read in full as one module: Expense, FeesHead, Income, Invoice, LedgerHead and SalaryPayment.

Key cross-module findings:
- List grids commonly materialize full tables with `ToArray()`, without visible paging or tenant predicates.
- Detail/edit/delete paths use `Find(id)`; controller actions do not visibly enforce tenant/resource ownership.
- Writes bind ORM entities directly; Edit/MultiViewIndex often mark the full entity Modified.
- Many write actions have anti-forgery attributes, but also `ValidateInput(false)`; actions return raw exception messages.
- Financial deletes are direct EF removals; no controller-level reversal/void/immutable audit workflow is visible.
- Invoice controller accepts entity fields including subtotal/discount/status/due/total; server-side reconciliation/payment ledger is not established by this controller.
- Payroll controller accepts salary components/totals and does not visibly recalculate gross/net or enforce period uniqueness.
- LedgerHead child grids filter by parent ID but do not visibly enforce tenant ownership or tree cycle rules.

This report is a complete controller-file review, not a runtime/security certification. No build, tests, HTTP requests or DB operations were performed. Overall weighted audit baseline remains 44% complete / 56% remaining.


## Complete module review — Identity, People & Access Control (2026-10-25)

Added [Full Module Review — Identity, People & Access Control](FULL_MODULE_REVIEW_IDENTITY_PEOPLE_ACCESS_CONTROL.md). Complete-file review covered nine controllers together: Student, Guardian, User, Visitor, Account, Role, RoleUser, MenuPermission and Menu.

Key findings:
- Student/User/Guardian grid projections include legacy Password fields; Account login directly compares submitted password with stored value and registration assigns submitted password to user.Password. This plaintext-password pattern must not be reused.
- AccountController directly inherits MVC Controller, outside BaseController; route exposure/runtime behavior is not proven and needs independent verification.
- User role assignment appears to have two mechanisms (direct RoleId and RoleUser join); effective precedence remains unresolved.
- Student and other profile controllers use direct entity binding and full-entity Modified state, and list/detail paths do not visibly enforce tenant/resource ownership in the action body.
- Student linked grids expose related attendance, exam, promotion, library, transport, hostel, document and invoice data by supplied StudentId; filtering by ID is not authorization.
- Menu CRUD flags are not a complete endpoint authorization policy; modern system requires default-deny endpoint and resource policies, trusted tenant context and relationship-based guardian access.
- Student image updates accept a client-provided hidden filename when no upload is supplied; file ownership cannot rely on that field.

No build, tests, HTTP/runtime auth tests or DB operations were performed. Overall weighted audit baseline remains 44% complete / 56% remaining.


## Complete module review — Announcements & Calendar (2026-10-25)

Added [Full Module Review — Announcements & Calendar](FULL_MODULE_REVIEW_ANNOUNCEMENTS_CALENDAR.md). Read all four controllers in full as one module: Event, Holiday, News and Notice.

Key findings:
- All four grids materialize the full table; explicit tenant scope and pagination are not visible in the action body.
- Event/News image handling accepts a client-supplied hidden filename when no new upload is supplied.
- Event/News/Notice accept free text, and write actions use `ValidateInput(false)`; safe rendering/sanitization is not established by the controller.
- Direct entity binding and full-entity updates create over-posting risk; raw exception messages are returned.
- Publication lifecycle, audience enforcement, schedule/expiry, delivery receipts and content revision/audit rules are not established by these controllers.
- Holiday/event date validation and tenant/session/optional campus scope require explicit domain rules.

No build, tests, HTTP/runtime verification or DB operations were performed. Overall weighted audit baseline remains 44% complete / 56% remaining.


## Complete module review — Attendance (2026-10-25)

Added [Full Module Review — Attendance](FULL_MODULE_REVIEW_ATTENDANCE.md). Both attendance controllers were reviewed in full together: StudentAttendance and UserAttendance.

Key findings:
- Both GetGrid actions materialize the complete table; explicit tenant scope and paging are not visible in the action body.
- Create binds full entities with submitted StudentId/UserId; Edit/MultiViewIndex mark the whole entity Modified.
- Details/Edit/Delete use Find(id) with no visible resource ownership predicate in these actions.
- Delete physically removes attendance rows; no correction reason or immutable before/after audit is implemented in these controllers.
- Boolean IsPresent is insufficient for richer policy states without defined semantics; date/session/shift and unique business key rules require explicit modeling.
- No controller-level duplicate/idempotent bulk marking, concurrency handling or correction approval flow is established.
- POST anti-forgery attributes are present, but do not replace authorization, tenant checks or safe DTO binding.

No build, tests, HTTP/runtime verification or DB operations were performed. Overall weighted audit baseline remains 44% complete / 56% remaining.


## Complete module review — Academic Structure, Timetable & Assignments (2026-10-25)

Added [Full Module Review — Academic Structure, Timetable & Assignments](FULL_MODULE_REVIEW_ACADEMIC_STRUCTURE_TIMETABLE_ASSIGNMENTS.md). Complete-file review covered Classes, Section, Subject, ClassRoutine, Syllabus and Assignment controllers together.

Key findings:
- ClassesController contains numerous child grids for students, subjects, sections, routines, syllabus, assignments, exam records and promotions; child grids filter by supplied class ID but do not visibly authorize the parent/resource tenant in the action.
- StudentGetGrid includes the legacy Password field; never reproduce credential material in modern DTOs.
- Teacher filtering uses magic `RoleId == 3`; use named roles/policies.
- Timetable conflict checks (teacher, room, class/section, time overlap) are not established by CRUD actions.
- Syllabus/Assignment file handling accepts a client-supplied hidden filename if no new file is uploaded; private storage and authorized download required.
- Assignment controller manages metadata/file only; student submissions, resubmission, feedback/grading and submission audit are not established.
- Direct entity binding, whole-entity Modified updates, physical deletes, unbounded grids and raw exception text recur across these controllers.
- Class fee fields are not a substitute for student-specific fee assessment/invoices/ledger.

No build, tests, HTTP/runtime verification, file upload tests or DB operations were performed. Overall weighted audit baseline remains 44% complete / 56% remaining.


## Complete module review — Examinations, Results & Promotion (2026-10-25)

Added [Full Module Review — Examinations, Results & Promotion](FULL_MODULE_REVIEW_EXAMINATIONS_RESULTS_PROMOTION.md). Complete-file review covered CertificateType, ExamAttendance, ExamMark, ExamSchedule, ExamSuggestion, ExamTerm and Promotion controllers.

Key findings:
- ExamTerm child grids filter by supplied term ID but do not visibly validate tenant/resource ownership.
- ExamSchedule CRUD does not visibly enforce time range, room/class/subject consistency or collision prevention.
- ExamMark accepts entity fields for maximum/obtained mark and grade; range validation, server-side grade calculation, versioned grading policy, finalization lock and correction audit are not established by the controller.
- ExamAttendance uses Boolean IsPresent; duplicate prevention and correction audit are not established.
- Promotion does not visibly verify source student/session/class, exam-mark consistency, destination class/section or unique destination roll number, nor does the controller show an atomic enrollment update.
- CertificateType accepts rich text and a client-controlled hidden background filename; safe rendering and upload validation require view/helper review.
- Common issues: unbounded grids, direct EF entity binding, full-entity Modified writes, physical deletes, raw exception text.

No build, tests, HTTP/runtime checks or DB operations were performed. Keep overall weighted audit estimate at 44% until the full evidence rubric is recalculated; controller/report counts alone must not be substituted for weighted audit completion.
