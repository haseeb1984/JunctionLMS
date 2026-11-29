# Junction LMS — Agent Handoff & System Guide

**Purpose:** Single starting point for any future engineer or AI agent. Read this file first, then the linked evidence documents before touching code. It records what is known, what is only suspected, what is decided, and what must happen next so discovery is not restarted from zero.

## Owner continuity instruction — 2026-11-27

The owner confirms that the comprehensive legacy-project review/audit and the writing of the new requirements were completed before the current rebuild request. **Do not restart the legacy review or re-run requirements discovery from zero.** Use the existing audit documents and approved requirements as the baseline. Investigate only a specific unresolved contradiction or implementation-critical gap.

Older status entries in this handoff and linked historical audit reports are snapshots from earlier dates. Where they say Phase 0/1 is open or discovery is incomplete, read them as historical evidence status, not an instruction to repeat the entire audit. The current roadmap records the owner's clarification and identifies Phase 3 technology compatibility as the next engineering gate.

The fresh rebuild direction remains React + TypeScript, ASP.NET Core targeting .NET 10, and MySQL as the sole approved initial database target. PostgreSQL/SQL Server/MongoDB support and legacy sample-data migration are not approved. The compatibility spike is still required; no SDK/runtime, provider, migration, build or end-to-end result may be claimed until actually run. Continue on the single working branch `work/legacy-mysql-local-setup`; do not create another branch.


**Repository:** `haseeb1984/JunctionLMS`  
**Single working branch:** `work/legacy-mysql-local-setup`  
**Branch policy:** all phases use this branch; do not create phase/feature/documentation branches.  
**Current active work: Phase 3 technology compatibility spike — IN PROGRESS / BLOCKED at GitHub Actions job startup.** The isolated MySQL provider harness and modern CI workflow are authored but have not executed. Do not begin feature implementation or claim runtime compatibility until the gate passes. Do not merge to `main`, deploy production, connect to production systems, migrate live data, or make production database changes without explicit owner approval.

## 0. Current owner instruction — mandatory phase boundary

The owner has approved the **fresh modern rebuild** using React + TypeScript, ASP.NET Core targeting .NET 10, and MySQL as the initial database target. The accepted decision is recorded in `ADR-006-FRESH-MODERN-REBUILD.md`. The owner also confirms that the legacy audit and requirements work were completed before the rebuild request; use those artifacts as the baseline and do not restart them. Phase 0 governance baseline is recorded. **Current active phase: Phase 3 — technology compatibility spike, IN PROGRESS / BLOCKED at CI job startup.** The provider candidate, isolated harness and CI workflow are authored, but builds and MySQL runtime checks remain NOT RUN / NOT VERIFIED. Do not start feature implementation until Phase 3's compatibility, hosting and CI exit gates pass and the phase is signed off.

The discovery branch currently contains premature, unverified tenant-context/module-entitlement implementation files from earlier turns. They are documented in `SYSTEM_ANALYSIS_AND_REBUILD_BLUEPRINT.md`; do not treat them as verified or owner-approved architecture. No build/tests were run.

## 1. Read order — canonical project context

Owner scope correction: audit first-party project source/configuration and actual code paths only. Skip `.vs/`, IDE cache/state, package binaries, generated output and bulk third-party assets unless directly relevant to a code path. See `REPOSITORY_WIDE_INVENTORY_SNAPSHOT.md` for the corrected inventory and source/vendor distinction. Read `FOCUSED_FULL_FILE_REVIEW_MODERN_FRONTEND_API_SCAFFOLD.md` for the current React demo and API scaffold status, and `FOCUSED_VIEW_REVIEW_AUTH_LAYOUT_DATA_GRIDS.md` for high-risk Razor layout/auth/data-grid observations. and actual code paths only. Skip `.vs/`, IDE cache/state, package binaries, generated output and bulk third-party assets unless directly relevant to a code path. See `REPOSITORY_WIDE_INVENTORY_SNAPSHOT.md` for the corrected inventory and source/vendor distinction. Read `FOCUSED_FULL_FILE_REVIEW_MODERN_FRONTEND_API_SCAFFOLD.md` for the current React demo and API scaffold status.

New static review: [Masters, Settings & Dashboard](FULL_MODULE_REVIEW_MASTERS_SETTINGS_DASHBOARD.md) documents tenant-global configuration risks, generic settings exposure, salary/grade/session invariants, and unscoped dashboard aggregates.

New static review: [Email, Hostel, Library & Transport](FULL_MODULE_REVIEW_EMAIL_HOSTEL_LIBRARY_TRANSPORT.md) documents CRUD and tenant-scope risks across those 12 controllers.

New static review: [Documents, Uploads, Layout & Notifications](FOCUSED_FULL_FILE_REVIEW_DOCUMENTS_UPLOADS_LAYOUT_NOTIFICATIONS.md) covers public upload directory usage, hidden filename trust, sensitive document grids, notification destinations, raw HTML in the shared layout, GET sign-out, and DI limitations.

New static review:  [Startup, Authorization, Helpers & Repository](FOCUSED_FULL_FILE_REVIEW_STARTUP_AUTHORIZATION_HELPERS_REPOSITORY.md). This covers startup/route configuration, BaseController's fail-open risks, Env's claim/cache/crypto/HTML behavior, modal script injection sink, generic repository unrestricted access/raw SQL boundary, and LayoutController long-lived output cache.

1. [**System Analysis & Rebuild Blueprint — read this first**](SYSTEM_ANALYSIS_AND_REBUILD_BLUEPRINT.md)
2. [**ADR-006 — Fresh Modern Rebuild**](ADR-006-FRESH-MODERN-REBUILD.md) — owner-approved strategy and stack direction. — consolidated source facts, current scaffold reality, owner-approved decisions, known risks, open questions, completion gates and implementation order. This is the canonical handoff; use the documents below as supporting evidence rather than restarting discovery.
2. [Repository-Wide Inventory Snapshot](REPOSITORY_WIDE_INVENTORY_SNAPSHOT.md) — latest tree SHA, file counts, source areas and inventory discrepancies.
3. [Master System Flow & Functionality Map](MASTER_SYSTEM_FLOW_FUNCTIONALITY_MAP.md) — end-to-end product lifecycle, domains, workflows, target controls and evidence status.
4. [Phase 1 Discovery & Requirements Register](PHASE_1_DISCOVERY_AND_REQUIREMENTS_REGISTER.md) — discovery findings, requirements and unresolved questions.
5. [Legacy Controller Inventory](LEGACY_CONTROLLER_INVENTORY.md) — actual inventory of 65 legacy controller files and action-review checklist.
6. [Identity & Authorization Audit](IDENTITY_AUTHORIZATION_AUDIT.md) — legacy identity, roles, permission concerns and rebuild requirements.
7. [Tenancy & Data Isolation Audit](TENANCY_AND_DATA_ISOLATION_AUDIT.md) — tenant-boundary requirements and evidence gaps.
8. [Action-Level Access Review: Identity & People](ACTION_LEVEL_ACCESS_REVIEW_IDENTITY_AND_PEOPLE.md) — source review of account, role, student, guardian and staff actions.
9. [Action-Level Review: Finance, Documents & Uploads](ACTION_LEVEL_REVIEW_FINANCE_DOCUMENTS_UPLOADS.md) — source review of invoices, assignments, documents and attachments.
10. [Client Deployment Runbook](CLIENT_DEPLOYMENT_RUNBOOK.md) — environment prerequisites and fresh-install/deployment procedure.

The master map and this guide are indexes, not proof that a feature works. When a document link or status is uncertain, verify the actual file on the current branch. Do not assume a document exists merely because it was proposed in chat.

## 2. Product and architecture decisions already made

- Product name: **Junction LMS**, powered by Junction Systems; website: https://juncsys.com.
- Strategy: **modern rebuild**, not a legacy framework upgrade. Treat purchased legacy source as a behavior/reference inventory, not the architecture to preserve.
- Frontend: **React + TypeScript**.
- Backend: **ASP.NET Core**. .NET 10 is a candidate baseline but must be confirmed against installed SDK, supported hosting and deployment requirements before being locked.
- Multi-tenancy is core, never an optional module. Tenant identity, tenant-scoped authorization, data isolation and tenant context propagation are required from the start.
- Branch/Campus Management is an optional advanced feature; do not confuse it with the mandatory tenant boundary.
- Plug-and-play modules: **only platform Super Admin** chooses module allocation for each customer during configuration. Customer/School Admin cannot enable modules or grant themselves platform privileges. Entitlement must be enforced server-side for APIs, jobs, exports, files and integrations—not only navigation.
- Distinguish platform-wide module availability, per-tenant allocation/entitlement, runtime module state, and the user's permission to perform actions. Enabling a module cannot activate functionality that has not been implemented and verified.
- Purchased database/seed records are dummy/sample data. The rebuild starts with a fresh database; no legacy passwords or sample records need migration.
- SQL Server appears in the legacy source, but modern provider support must be explicitly declared. MySQL/PostgreSQL should be advertised only after provider-specific migrations and integration tests pass. MongoDB is deferred unless a real requirement justifies it.
- Intended hosting profiles include local/on-prem PC or server, VPS/web hosting, and Azure/cloud. Each profile must be verified independently; do not claim universal hosting compatibility prematurely.
- File storage should use an abstraction supporting an appropriate local/persistent volume or Azure Blob adapter. Private files must use authorized download endpoints.
- Keep **school/student fee collection** separate from **Junction SaaS subscription billing**.
- Modern authentication credentials must be separate from student/staff/guardian profiles. Use framework-supported identity and adaptive password hashing; never store or return plaintext passwords.
- Do not commit secrets. Use environment variables or a suitable secret manager, least-privilege credentials and rotation procedures.
- Backups must cover database and files consistently, include off-site copies where required, alerts, retention, restore verification and documented RPO/RTO. A backup on the same server alone is not disaster recovery.
- Target WCAG 2.2 AA and an appropriately scoped OWASP ASVS security verification baseline. These are targets, not current compliance claims.
- Verify licensing and written rights before removing legacy attribution, white-labelling or redistributing modified source.

## 3. Legacy system — known source facts

The reference projects include `SeekerGateway.sln`, `SeekerGateway`, `SeekerGateway.Models`, `SeekerGateway.DataAccess` and `SeekerGateway.Repository`. Static inspection identified ASP.NET MVC 5 / .NET Framework 4.5.1, EF 6.2, ASP.NET Identity 1.0, OWIN 3.0.1, older Newtonsoft.Json, Bootstrap and jQuery dependencies. These are legacy facts, not recommended versions for the rebuild.

Inventory counts previously recorded: 65 controller files, 380 Razor views, 61 EF DbSet declarations, 61 explicit mappings, 62 SQL CREATE TABLE declarations including EF migration history, and 91 detected foreign-key constraint additions. Counts are first-pass static scans, not a completed schema parity audit.

Domain source references cover identity/roles, students/guardians/staff, classes/sections/subjects, attendance, assignments, exams/marks/schedules/promotion, invoices/fee heads/income/expenses/payroll, notices/news/notifications, email/attachments, documents, library, transport and hostel. A controller/entity/view is evidence of source presence only; it does not prove an end-to-end working feature.

### Confirmed source-level security/design concerns

These are static-source findings; effective runtime exploitability has not been tested:
- Legacy `Web.config` contains a hard-coded privileged SQL credential. The secret is intentionally not copied into documentation. If valid or reused, rotate/revoke it and inspect repository history, forks and distributed copies; changing a file does not erase Git history.
- Legacy account code compares and stores password strings directly; student/staff/guardian grid projections include password fields. The rebuild must not migrate these credentials or expose passwords, hashes, reset tokens or secrets in APIs.
- The legacy context/schema review did not establish a tenant-aware persistence boundary; no conventional tenant/school/organization/customer ID columns were found in the inspected SQL script. This does not prove no check exists in any other layer. Treat legacy multi-tenant safety as unproven.
- `User.RoleId` and a `RoleUser` join table are both present; canonical role semantics are unresolved. Choose one explicit modern role-assignment model.
- Menu permissions and CRUD flags do not constitute API/resource authorization. Base-controller auth/menu code suppresses exceptions in inspected paths, so fail-closed behavior is unproven.
- Sampled actions use broad entity binding, unbounded `ToArray()` queries and/or raw exception text in responses. Use DTO allowlists, tenant-scoped query services, pagination, safe errors and explicit relationship checks.
- Upload controllers use a shared `~/Uploads` helper. Its content validation, generated filenames, size limits, malware scanning and download authorization have not been verified.
- Invoice/status fields do not establish a transaction ledger, idempotent payments, refunds/reversals or reconciliation.
- Assignment metadata/upload does not establish complete learner submission, resubmission, feedback, grading and progress workflows.
- Sampled attendance, exams, timetable and promotion actions do not establish duplicate prevention, grading rules, conflict checks, eligibility or transactional bulk processing.
- Email/message/attachment records do not prove actual provider delivery, recipient authorization, retries or delivery receipts. Notification URLs/resource IDs are not authorization.
- Legacy debug/error configuration is unsafe as a modern production baseline.

Do not restate any of the above as a proven live exploit or as proof that all other layers lack controls. Trace routes, filters, services and data paths before deciding effective exposure.

## 4. Required modern security and tenant model

Every request must establish a trusted actor and, where applicable, trusted tenant context from authenticated claims/session and server-side tenant membership—not from a client-supplied tenant ID alone. Every tenant-owned read, write, search, report, export, background job, cache entry, file and audit event must preserve that tenant boundary.

For each action, document and enforce:
- authentication and account/session state;
- platform role versus tenant role;
- tenant membership and object ownership/relationship;
- module entitlement and action permission;
- allowed request fields and server-side validation;
- tenant-scoped related-record checks (student/guardian/class/section/session/invoice/document/transport/hostel);
- response-field allowlist and sensitive-data handling;
- audit event and safe error behavior.

Guardian access must be limited to linked students and permitted data categories. Knowing an identifier or stored URL is never authorization. Platform Super Admin is the only actor who provisions tenants and allocates modules. Tenant administrators operate only within their own tenant. Fail closed when authorization stores/services fail. Privileged changes, financial actions and access-policy changes need audit history and cache/session invalidation.

## 5. Functional scope map

The product lifecycle is: install/configure environment → first-start health/configuration checks → platform Super Admin provisions tenant and allocates modules → tenant admin configures school and academic setup → users are provisioned → daily school operations → reports/audit → monitoring/backups → restore drills → staged upgrades/releases.

Functional areas to assess and implement according to approved release scope:
1. Platform administration, tenant lifecycle, module entitlements and audit.
2. Identity, accounts, roles, permissions, recovery and session lifecycle.
3. School profile, academic sessions/terms, classes, sections, subjects, rooms and grading setup.
4. Admissions, student records, guardian links, staff profiles and lifecycle changes.
5. Attendance, corrections, summaries and timetable conflict management.
6. Teaching content, assignments, submissions/resubmissions, feedback and progress.
7. Exams, schedules, marks, moderation, result publication/locking, report cards and promotion.
8. School fees, invoices, partial payments, receipts, discounts, refunds/reversals and reconciliation.
9. Income/expenses/payroll only after calculation, approval, period-lock and accounting rules are decided.
10. Notices/events/news, notification delivery, email/SMS integrations and secure documents.
11. Optional library, transport, hostel and advanced campus/branch functionality.
12. Search, pagination, reports/exports, imports, data correction and audit review.
13. Database/storage adapters, deployment profiles, monitoring, backup/restore and upgrade recovery.

For each workflow capture actor/permission, preconditions, UI/API, validations, persistence changes, file/external side effects, notifications, audit events, failure/retry behavior, reporting impact and acceptance evidence. Do not infer complete workflow coverage from legacy screens.

## 6. Action-level audit status and next work

The current audit is **static source discovery, incomplete; no build or runtime tests claimed**. Existing focused documents cover identity/people and finance/documents/uploads. The controller inventory lists all 65 controller files and prioritizes the remaining action review. Academic actions were inspected in source (student attendance, exam marks, exam schedules, promotion, class routine), but the proposed standalone academic-review document was blocked and must not be described as committed unless checked and confirmed.

Academic requirements surfaced:
- attendance status, duplicate prevention, corrections and audit history;
- exam mark limits, eligibility, grading, moderation/publication and locking;
- timetable teacher/class/room conflicts;
- promotion eligibility, destination roll uniqueness and transactional bulk behavior;
- tenant/guardian relationship authorization on every related record.

Continue in this order:
1. Inspect the actual tree and verify which docs currently exist on this branch.
2. Complete action-by-action review of remaining accounting/fees/payroll, masters/settings, announcements/events/holidays, hostel, transport, library, notifications/email, reports/exports, delete actions and upload/download endpoints.
3. Trace global filters, controller inheritance, route configuration, authorization checks, shared upload helpers, repository/service calls and background jobs before concluding whether an action is exposed or safe.
4. Reconcile SQL schema, EF entities/maps, primary/foreign keys, nullability, indexes/unique constraints and seed dependencies. No database connection or writes are authorized by this audit.
5. Convert findings into a route → actor/role → module entitlement → tenant/resource scope → input DTO → response fields → side effects → negative tests matrix.
6. Resolve product-owner decisions before coding: tenant storage model (shared DB with tenant keys vs database per tenant), initial database/hosting profiles, first-release module/persona scope, academic grading/promotion rules, fee/refund/payroll rules, integrations, retention, RPO/RTO, and license/white-label rights.
7. Only after discovery and architecture gates, implement the complete module slice with persistence, authorization, meaningful module/E2E tests and documentation; do not test every line or create redundant tests.
8. Run only relevant, justified tests; record exact command, environment, result and evidence. Never state build/test success without executing it.

Critical future negative tests: anonymous access; direct URL/API call without permission; cross-tenant CRUD/search/export/file access; guardian accessing an unlinked student; tenant admin trying to allocate a module or grant platform role; disabled module invoked through API/job/export/file; authorization-store outage; stale permission/session after revocation; upload spoofing; duplicate payment/retry; and database+file restore consistency.

## 7. Product decisions still open

Record a decision and rationale before locking:
- shared database with tenant keys vs database per tenant;
- supported initial DB provider(s) and each deployment profile;
- initial release personas/modules and whether student/guardian self-service or mobile apps are in scope;
- grading, attendance correction, exam publication, promotion, fees, discounts/refunds, payroll and financial period rules;
- identity verification and notification/payment/document integrations;
- retention/deletion/export requirements and applicable customer jurisdictions;
- RPO/RTO, backup retention and recovery ownership;
- legal rights to remove attribution, white-label and redistribute.

## 8. Evidence vocabulary and agent rules

Use only these status labels: **Legacy source found**, **Planned**, **Modern demo**, **Implemented—unverified**, **Verified with evidence**, **Decision required**, **Out of scope**, **Not assessed**, **Exception accepted**. A menu item, controller, entity, table or UI mock is never enough to mark a feature complete.

Every future agent must:
- read this guide and linked documents first; inspect only the unresolved areas rather than restarting the full audit;
- verify the current branch, working tree and document contents before editing;
- update this guide, master map, requirements register, relevant domain audit, deployment runbook and change/release log when decisions or findings change;
- record source path + symbol, exact scope, confidence, unanswered questions and required evidence;
- distinguish source observation from runtime verification; do not hallucinate missing features or claim tests that were not run;
- avoid production data, secrets, unnecessary tests and unrelated changes;
- never merge to `main` or deploy production without explicit owner approval;
- keep this guide as the canonical handoff index and preserve links to detailed evidence rather than duplicating conflicting versions.

**Last recorded discovery state:** 2026-10-25. Re-check current branch/commit and actual file existence before relying on any status in this guide.

## 9. Latest action-review update — communications, settings and facility masters

New source-review record: [Action-Level Review: Communications, Settings and Facility Masters](ACTION_LEVEL_REVIEW_COMMUNICATIONS_SETTINGS_FACILITY_MASTERS.md).

This review covers email attachments, notices/news, platform and school settings, hostel rooms/types, transport vehicles and library members. It records static observations and rebuild requirements; it does **not** establish runtime exploitability or test results. Continue by tracing route/filter/BaseController enforcement and the shared upload helper, then review remaining reports/downloads/deletion flows and reconcile schema relationships. Keep the status as static discovery until evidence supports a stronger claim.


## 10. Latest authorization/routing trace

New source-review record: [Legacy Authorization and Routing Trace](LEGACY_AUTHORIZATION_ROUTING_TRACE.md). The review inspected `BaseController`, MVC global filters, default routing, application startup and selected `Web.config` settings. Broad empty catches around identity/permission checks and AJAX-based exception paths create fail-closed concerns in the inspected code, but effective exposure remains unverified. The next step is controlled authorization testing after a runnable environment exists, alongside tracing Web API/OWIN filters and upload/download endpoints. No tests were run in this review.


The authorization trace was subsequently extended to include `Env.GetUserInfo` claim parsing, fixed-key DES `Encrypt/Decrypt` helpers, Web API route registration, and OWIN startup. Call sites for the DES helper and the full `ConfigureAuth`/Web API pipeline remain to be inventoried; no runtime conclusion has been made.


## 11. Latest login/session review

New source-review record: [Action-Level Review: Login, Registration and Sessions](ACTION_LEVEL_REVIEW_LOGIN_REGISTRATION_SESSIONS.md). It documents the inspected login's plaintext-style password comparison, registration's direct password assignment/fixed role ID, GET sign-out, and OWIN cookie configuration gaps. These are source observations; effective runtime exposure and exact role-link persistence remain unverified. The repository code-search index returned no results for `Env.Encrypt`/`Env.Decrypt` call sites, which is not proof that no call sites exist. Perform a complete local source search when a checkout is available. No tests were run.


## 12. Latest upload/file-access and modern API baseline review

New source-review record: [Action-Level Review: Upload Paths, File Access & API Baseline](ACTION_LEVEL_REVIEW_UPLOADS_API_BASELINE.md). The checked-in legacy upload controllers call the external `MicrosoftHelper.MSHelper.StarkFileUploaderCSharp` helper into `~/Uploads`; the helper implementation was not found as checked-in source and is referenced as a DLL, so its validation guarantees remain unknown. Hidden existing-file references, disabled MVC request validation on some actions, shared upload destination, and raw exception responses are recorded as design concerns—not proven runtime exploits.

The modern `JunctionLms.Api/Program.cs` remains a scaffold with development-only CORS/OpenAPI plus health/root endpoints. Authentication, tenant context, persistence, module entitlement and business APIs are not present in that inspected file. Do not mark the modern LMS backend implemented based on the health check. Next: inspect/obtain the helper source or package safely; inventory every file renderer and download route; trace Web API controllers/attributes/base classes; then reconcile SQL DDL, EF mappings and model relationships. No build, tests, uploads, database access or runtime checks were performed.


## 13. Latest static schema reconciliation

New record: [Static Schema Reconciliation: SQL Script, EF6 Migration, DbSets and Mappings](SCHEMA_RECONCILIATION_SQL_EF6.md). A scripted text comparison found 62 SQL table declarations (including `__MigrationHistory`), 61 initial-migration tables, 61 DbSets and 61 explicit mapping registrations. All 61 domain table names matched between SQL and migration; all common tables had matching column names in this pass; both SQL and migration showed 91 FK declarations/calls. This is **name/count reconciliation only**, not full semantic schema validation: types, nullability, defaults, indexes, exact FK endpoints/cascade behavior and database execution remain unverified.

The SQL script contains 332 sample insert statements across 36 tables. Per owner direction these are dummy/sample data and must not be migrated as customer data. The scan found no conventional tenant ownership columns; values such as school name or invoice “FromSchool” are not tenant keys. The legacy User/RoleUser structure has separate role relationships, and User, Student and Guardian profile models include password properties. The modern rebuild must use an explicit tenant model, a canonical identity/role design, and separate profile records. Continue with per-table type/nullability/index/FK semantic comparison and controller-level relationship rules. No database was accessed and no build/tests were run.


The schema reconciliation document was extended with a second static pass: across the 61 shared domain tables, the scripted comparison found zero differences for parsed nullability, common mapped SQL base types, explicit string max lengths where comparable, and identity declarations. This remains source-text analysis; exact FK endpoint/cascade parity, index/unique constraints, all precision/scale details, SQL catalog state and migration execution are not yet verified.


## 14. Latest SQL/EF6 semantic constraint reconciliation

The schema reconciliation record now includes a third static pass comparing SQL foreign-key endpoints and cascade-delete behavior against the initial EF6 migration, plus primary-key and foreign-key-index coverage. The parser found 91 SQL FKs and 91 migration FKs, no unmatched endpoint shapes, no cascade mismatches, primary keys for all 61 domain tables, and no SQL FK column missing its migration index call. No standalone CREATE INDEX, explicit unique-index call, CHECK/DEFAULT constraint, trigger or stored procedure was detected in the inspected script. See [Static Schema Reconciliation](SCHEMA_RECONCILIATION_SQL_EF6.md) for scope and caveats.

This completes the **static text comparison dimensions documented there**, not a 100% runtime/system audit. No database connection/catalog inspection, migration execution, build, application runtime, security tests, end-to-end tests, backup/restore drills or production checks were performed. A true completion gate requires a local checkout, supported SDK/runtime and disposable database; run migrations and catalog comparison, build the modern app, then execute risk-based automated tests for tenant isolation, module entitlements, identity/authorization, finance/payment idempotency, uploads/downloads, and backup/restore. Do not access production or migrate the legacy sample rows. Do not merge PR #5 or deploy without explicit owner approval.


## 15. Phase 1 static audit report and controller source pass

New consolidated report: [Phase 1 Static Audit Report](PHASE_1_STATIC_AUDIT_REPORT.md). The 65 legacy controller source files in the controller inventory have now all been located and included in a static source-pattern pass; the inventory checkboxes indicate file-level review only, not action-level security closure. The report distinguishes completed static work from runtime/action-level gates and consolidates priority risks and rebuild requirements. Do not describe the project as fully audited or production-ready until the listed per-action matrix, safe-environment build/tests, disposable database migration/catalog verification, and risk-based security/recovery tests are completed. PR #5 remains unmerged; main and production remain untouched.


## 16. Follow-up authorization pipeline findings

The authorization/routing trace now records direct reads of `Global.asax.cs`, `Startup.cs`, `Startup.Auth.cs`, `WebApiConfig.cs`, `FilterConfig.cs` and `AccountController.cs`: global MVC filters register only `HandleErrorAttribute`; OWIN config shown sets cookie authentication type/login path; Web API route registration itself does not add an auth filter; and AccountController does not inherit BaseController, while its inspected login/register POSTs lack visible anti-forgery attributes and signout is GET. These are source facts, not proof of endpoint reachability or runtime bypass. See [Legacy Authorization Routing Trace](LEGACY_AUTHORIZATION_ROUTING_TRACE.md). The complete runtime route table, inherited attribute resolution, Web API controller inventory, and per-action tenant/entitlement tests remain open.


## 17. Quantified audit progress ledger

Added [Audit Progress & Action-Level Coverage Matrix](AUDIT_PROGRESS_AND_ACTION_MATRIX.md). It provides a transparent weighted estimate: repository/static review 85% of its 35% workstream; action-level evidence 35% of its 35% workstream; runtime/build/database/security/recovery verification 0% of its 30% workstream. Weighted arithmetic baseline is **42% complete / 58% remaining**. This is a planning estimate, not a security score or certification. All 65 legacy MVC controller files have a file-level source pass; 37 are tagged as receiving focused static review, but no controller is marked action-level closed and runtime verified remains 0%. Update the ledger only when evidence is added. The report explicitly notes that the existence of Web API route registration means endpoint-type inventory must be confirmed before claiming all endpoint surfaces are enumerated.


## 18. Focused action inventory — 2026-10-25

Added [Focused Action Inventory — High-Risk Legacy MVC Controllers](FOCUSED_ACTION_INVENTORY_HIGH_RISK_CONTROLLERS.md). It records 155 public action-like signatures across 12 controllers (invoice, income, expense, salary payment, student, guardian, staff/user, student attendance, exam marks, assignment, personal documents, menu permissions), nearby HTTP/anti-forgery attributes, direct `[Authorize]` presence, and conventional tenant-key token scan. This is an inventory and static triage only: all listed actions remain open for full body/query/route/authorization/ownership/side-effect review. The document notes that standard CRUD POSTs in this batch generally show anti-forgery attributes, so do not generalize the distinct AccountController finding. No tests were run.


## 19. Second focused action review — 2026-10-25

Added [Action-Level Review — Authorization Administration, Academic Operations & Communications](ACTION_LEVEL_REVIEW_AUTHZ_ACADEMIC_COMMUNICATIONS.md). It covers 12 additional controllers and 142 public action-like signatures: role/menu administration, role-user assignments, promotions, library issue/return, email messages/attachments, notifications, transport/hostel memberships, exam schedules and staff attendance. Priorities include privileged role assignment, cross-tenant relationship checks, cache revocation, transactional academic promotions, circulation concurrency, private attachment access, typed notification targets and scheduling conflicts. All conclusions remain static triage; no runtime/database tests were run and no action is marked closed.


## Canonical analysis handoff update (2026-10-25)

The consolidated [System Analysis & Rebuild Blueprint](SYSTEM_ANALYSIS_AND_REBUILD_BLUEPRINT.md) is now the first-read document for all future agents. It records actual legacy and modern scaffold state, owner-approved decisions, source-level risks, module/tenant architecture, provider and hosting constraints, open business decisions, test gates and the ordered implementation plan. It explicitly states that analysis is not yet 100% complete and that the modern API is still a scaffold and the UI still demo/in-memory. Do not report the blueprint's creation as completion of source review or runtime verification.


## Continued source analysis checkpoint — 2026-10-25

Continue from `SYSTEM_ANALYSIS_AND_REBUILD_BLUEPRINT.md` and `AUDIT_PROGRESS_AND_ACTION_MATRIX.md`. New focused evidence docs: `ACTION_LEVEL_REVIEW_ANNOUNCEMENTS_EVENTS_HOLIDAYS_NEWS_NOTICES.md`, `ACTION_LEVEL_REVIEW_ACADEMIC_STRUCTURE_CLASSES_SECTIONS_SUBJECTS.md`, `FOCUSED_SECURITY_REVIEW_LEGACY_BASECONTROLLER_AUTHORIZATION.md`, and `ACTION_LEVEL_REVIEW_LIBRARY_AND_VISITOR_REGISTER.md`. These are static reviews only. The legacy BaseController source has empty catches around identity/permission checks and a missing-menu AJAX branch without an unauthorized redirect; runtime exploitability remains unverified. Overall weighted audit estimate stays 42%; no build, migration or runtime test was run in this continuation. Do not repeat these reviews; continue with remaining controller groups and full route/endpoint inventory.


## Handoff update — endpoint surfaces and repository boundary (2026-10-25)

Read `SeekerGateway/App_Start/WebApiConfig.cs`, `RouteConfig.cs`, `FilterConfig.cs`, `Global.asax.cs`, `SeekerGateway.Repository/Repository/BaseRepository.cs`, and `modern/api/JunctionLms.Api/Program.cs`. Detailed evidence and remaining gates are in [Endpoint Surface and Repository Security Review](ENDPOINT_SURFACE_AND_REPOSITORY_SECURITY_REVIEW.md).

Key confirmed points:
- Both MVC and legacy Web API routing are registered; Web API supports attribute routes plus conventional `api/{controller}/{id}`.
- The inspected MVC global filter file registers error handling only; this is not proof that controllers lack auth, but no global auth filter is shown there.
- Generic repository helpers do not automatically scope by tenant or resource owner; raw-string SQL execution needs call-site tracing.
- The modern API remains scaffold-only with root and static health endpoints in the inspected Program.cs. Do not represent it as secured or persistence-backed.
- This is static review only. Audit estimate remains 42%; no tests/build/DB/runtime operations were run.


### Project baseline note — 2026-10-25

The endpoint review also cross-checked the project files: legacy `SeekerGateway.csproj` targets .NET Framework 4.5.1 with classic MVC/Web API, EF6 and Identity/OWIN package references; the modern API targets `net10.0`. Treat the former as legacy-only, and verify .NET 10 SDK/runtime and hosting compatibility in the intended environment. Dependency age alone is not a package-specific vulnerability finding. No build, SDK check or dependency scan has been performed.


## Latest continuation — email/attendance/exam/repository review (2026-10-25)

Read the repository base/interface and focused action bodies in `EmailMessageController`, `EmailMemberController`, `StudentAttendanceController`, and `ExamMarkController`. See [Action-Level Review: Email, Attendance, Exam, Repository](ACTION_LEVEL_REVIEW_EMAIL_ATTENDANCE_EXAM_REPOSITORY.md) for detailed source findings and modernization controls.

Do not infer confirmed runtime vulnerabilities from these source patterns alone. Inherited authorization, database constraints, and remaining call sites need inspection. The raw SQL helper's call sites have **not** yet been fully enumerated. No build, tests, HTTP requests or DB operations were run; overall estimate remains 42%.


## Latest continuation — uploads, finance and staff attendance

Added [Action-Level Review: Uploads, Finance and Staff Attendance](ACTION_LEVEL_REVIEW_UPLOADS_FINANCE_STAFF_ATTENDANCE.md). It records the inspected legacy upload patterns, hidden file-reference risk, full-table document/attachment grids, financial CRUD design gaps requiring verification, and staff attendance business-rule requirements. The upload helper implementation and all file-serving/download routes are still open; do not infer exploitability from source patterns alone. No build/tests/HTTP/database operations were performed. Audit estimate remains 42%.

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


## Latest full-file batch — EF6 mapping inventory completed (2026-10-25)

All 61 files under `SeekerGateway.DataAccess/Maping/` have now received focused full-file static inspection across two reports:
- [Core, finance and operations mappings](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_CORE_FINANCE_OPERATIONS.md)
- [Academic, finance and facilities mappings](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_ACADEMIC_FINANCE_FACILITIES.md)

Key cross-cutting design issues: credential fields embedded in profiles; duplicate role representation (User.RoleId and RoleUser); no explicit universal tenant FK visible in these mapping constructors; potentially destructive cascade paths; optional principal relationships needing ownership invariants; academic cross-entity validity not enforced by mapping alone; and finance maps not proving accounting integrity. These are static observations; validate SQL constraints, controller behavior and actual catalog before treating any apparent missing constraint as confirmed absence.

Updated weighted audit estimate: **44%** (static discovery/schema 90% of its 35% weight; action-level 35% of its 35% weight; runtime/build/database/recovery 0% of its 30% weight). No build, DB operations, migrations, HTTP/runtime tests, merge or deployment have been performed.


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

## 10. Modern API implementation progress (source-only; verification pending)

- [Tenant context implementation log](MODERN_API_TENANT_CONTEXT_IMPLEMENTATION_LOG.md): scoped tenant context, trusted `tenant_id` claim resolution, and fail-closed behavior for endpoints marked with `[RequireTenant]`.
- [Module entitlement implementation log](MODULE_ENTITLEMENT_IMPLEMENTATION_LOG.md): endpoint metadata and fail-closed module entitlement middleware. Current entitlement store denies all modules until a platform-controlled persistent store is implemented.
- These are foundation commits, not a completed authentication system. No authentication handler/token validation, tenant-scoped business persistence, module entitlement database, build, or automated test verification is claimed. Do not expose protected endpoints as functional until these gaps are closed.
