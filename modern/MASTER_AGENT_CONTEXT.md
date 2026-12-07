# JunctionLMS — Master Agent Context

> **Purpose:** This is the fast-entry context for Copilot/AI agents. Read this before exploring the repository. It consolidates confirmed project decisions, the codebase map, the current state, and links to deeper reviews so agents do not repeatedly rediscover the system.
>
> **Scope:** Documentation and analysis only unless the owner explicitly authorizes implementation. Do not run tests/builds, migrations, database scripts, deployments, or make code changes as part of context discovery.

## 1. Read this first

1. [`AGENT_HANDOFF_AND_SYSTEM_GUIDE.md`](AGENT_HANDOFF_AND_SYSTEM_GUIDE.md) — existing handoff and navigation.
2. [`SYSTEM_ANALYSIS_AND_REBUILD_BLUEPRINT.md`](SYSTEM_ANALYSIS_AND_REBUILD_BLUEPRINT.md) — target architecture and rebuild plan.
3. [`MASTER_SYSTEM_FLOW_FUNCTIONALITY_MAP.md`](MASTER_SYSTEM_FLOW_FUNCTIONALITY_MAP.md) — business flows and functional map.
4. [`PHASE_1_DISCOVERY_AND_REQUIREMENTS_REGISTER.md`](PHASE_1_DISCOVERY_AND_REQUIREMENTS_REGISTER.md) — requirements and decisions.
5. [`REPOSITORY_WIDE_INVENTORY_SNAPSHOT.md`](REPOSITORY_WIDE_INVENTORY_SNAPSHOT.md) — repository inventory.
6. [`AUDIT_PROGRESS_AND_ACTION_MATRIX.md`](AUDIT_PROGRESS_AND_ACTION_MATRIX.md) and [`PHASE_1_STATIC_AUDIT_REPORT.md`](PHASE_1_STATIC_AUDIT_REPORT.md) — static findings and action matrix.

Module-level reviews are indexed in [Section 8](#8-existing-module-review-reports). Prefer these existing reports over rereading every source file unless a specific claim must be verified or the code has changed.

## 2. Owner decisions — treat as requirements

- The product is a multi-tenant school/education management SaaS, provisioned and configured by a platform **Super Admin**.
- Tenant identity, tenant authorization, and tenant data isolation are **core architecture**, not optional modules.
- **Only the platform Super Admin** enables/configures modules for a customer during provisioning. A customer must not self-enable entitlements.
- Branch/Campus Management is an optional advanced module; it is not a prerequisite for core tenant isolation.
- Modules should be plug-and-play: enabling an entitled module should make its supported UI, APIs, permissions, and workflows available without bespoke code changes. Entitlement must be enforced server-side, not only by hiding navigation.
- Use a fresh database for the new system. Existing records/seeds are dummy/sample data; no legacy customer data or plaintext passwords should be migrated.
- School fee collection and Junction's own SaaS subscription billing are separate business domains.
- Avoid inventing features, assumptions, tests, or requirements. Record unknowns as unknowns and ask the owner only when a decision is genuinely blocking.
- The owner asked for module-level/whole-functionality review rather than line-by-line test cycles. Do not ask the owner to run tests or validate speculative changes.

## 3. What exists today — do not confuse legacy with the rebuild

### Legacy application (purchased source)

| Path | Purpose |
|---|---|
| `SeekerGateway.sln` | Legacy Visual Studio solution. |
| `SeekerGateway/` | ASP.NET MVC 5 / .NET Framework web application; controllers, Razor views, startup/configuration, Web API and web assets. |
| `SeekerGateway/Controllers/` | About 65 controller files covering business workflows. |
| `SeekerGateway/Views/` | About 380 Razor views. |
| `SeekerGateway.Models/Models/` | About 61 domain/entity model files. |
| `SeekerGateway.DataAccess/1 EF/SIContext.cs` | EF6 database context and DbSet registrations. |
| `SeekerGateway.DataAccess/Maping/` | About 61 explicit EF mapping files (folder spelling is literally `Maping`). |
| `SeekerGateway.DataAccess/Migrations/` | Legacy EF migrations. |
| `SeekerGateway.Repository/Repository/` | Repository abstraction and base implementation. |
| `db script.sql` | SQL Server schema and sample inserts; treat all supplied data as dummy. Never execute without explicit authorization. |

The legacy stack includes MVC 5, .NET Framework 4.5.1, EF6, ASP.NET Identity/OWIN, older JavaScript/UI libraries and Unity. It is a reference for discovering existing domain functionality, not proof that the modern rebuild already implements those features.

### Modern rebuild

| Path | Purpose / current understanding |
|---|---|
| `modern/web/` | React + TypeScript + Vite frontend scaffold. `src/App.tsx`, `src/main.tsx`, `src/styles.css`, package/TypeScript/Vite configuration. Previously reviewed as demo/local-state UI, not a complete persisted application. |
| `modern/api/JunctionLms.Api/` | ASP.NET Core API scaffold; `Program.cs` and `.csproj` (target shown as `net10.0`). Previously reviewed as having basic startup/health surface, not a complete business API, production authentication, or database persistence. Compatibility has not been verified. |
| `modern/` | Architecture, requirements, inventory, module review, audit and deployment/runbook documentation. |

**Critical distinction:** Legacy functionality may exist in MVC controllers/views while the corresponding modern React/API functionality remains unimplemented. Never mark a feature as implemented in the modern system just because a legacy equivalent exists or a report describes the intended design.

## 4. Legacy business module map

Controller inventory groups include:

- Accounting / Finance
- Announcements / Calendar
- Attendance
- Base identity / Users / role and access control
- Academic structure / Class / timetable / assignments
- Exams / Results / promotion
- Dashboard / Masters / Settings
- Email / Notifications
- File manager / documents and uploads
- Hostel
- Library
- Transport

Use the module review reports below to understand the full workflows, controller actions, views, entities, mappings, and known gaps. Confirm a source file only when a decision depends on current code; do not restart a repository-wide audit by default.

## 5. Important architecture and operational requirements

- Authentication must use a modern framework-supported identity/password hashing and recovery approach; do not carry forward legacy raw-string password handling.
- Do not hardcode credentials/secrets. The legacy `Web.config` was reported to contain a privileged SQL login and unsafe production-oriented settings; do not copy those values into documentation or modern configuration. If credentials are valid/reused, rotate them and review repository history/copies.
- Tenant scoping must apply consistently to reads, writes, background jobs, exports, files, integrations, and administrative operations. A missing tenant must not silently become a cross-tenant query.
- Module entitlements are server-enforced and controlled by platform provisioning; fail closed when entitlement cannot be verified.
- Support local/on-premises PC/server, VPS/conventional hosting, and cloud deployment as explicit profiles in the runbook.
- Abstract file storage so local persistent storage and a cloud object store can be supported; uploaded files should be private and served only after authorization.
- Plan backup/restore for both database and files and document recovery objectives.
- Database-provider choices require verification. PostgreSQL has been proposed first; SQL Server/MySQL should only be declared supported after provider-specific validation. MongoDB was deferred unless justified.
- WCAG 2.2 AA and OWASP ASVS are targets, not claims of achieved compliance.
- Verify purchased-code licensing and white-label/redistribution rights before product distribution.

## 6. Static findings — context, not runtime proof

Existing static reviews report areas requiring deliberate remediation before production, including legacy raw-string password handling and password fields in grids, mixed role representations, broad entity binding, unbounded grids, direct ID lookups, raw exception output, shared upload paths and filename trust, permissive input/HTML rendering, fail-open exception paths, GET sign-out, and cache behavior without verified user/tenant variation. These are static code-review observations; do not describe them as confirmed runtime exploits without evidence.

Database review was static only: the legacy context/mappings and SQL script were compared; no live database query or SQL execution was performed. Existing reports record approximately 61 domain tables/mappings and sample data inserts. Do not run scripts or migrations during documentation work.

## 7. Unverified scaffold additions

Earlier work introduced tenant-context and module-entitlement scaffold files under `modern/api/JunctionLms.Api/Tenancy/` and `Modules/`, with implementation logs under `modern/`. Treat these as **unverified implementation work**, not automatically approved or production-ready. Before relying on them, read the related logs and inspect actual source. Do not expand implementation unless explicitly asked.

## 8. Existing module review reports

These are the existing detailed reviews; open only the relevant ones for a task, rather than rereading the entire repository.

- [`FULL_MODULE_REVIEW_ACCOUNTING_FINANCE.md`](FULL_MODULE_REVIEW_ACCOUNTING_FINANCE.md)
- [`FULL_MODULE_REVIEW_IDENTITY_PEOPLE_ACCESS_CONTROL.md`](FULL_MODULE_REVIEW_IDENTITY_PEOPLE_ACCESS_CONTROL.md)
- [`FULL_MODULE_REVIEW_ANNOUNCEMENTS_CALENDAR.md`](FULL_MODULE_REVIEW_ANNOUNCEMENTS_CALENDAR.md)
- [`FULL_MODULE_REVIEW_ATTENDANCE.md`](FULL_MODULE_REVIEW_ATTENDANCE.md)
- [`FULL_MODULE_REVIEW_ACADEMIC_STRUCTURE_TIMETABLE_ASSIGNMENTS.md`](FULL_MODULE_REVIEW_ACADEMIC_STRUCTURE_TIMETABLE_ASSIGNMENTS.md)
- [`FULL_MODULE_REVIEW_EXAMINATIONS_RESULTS_PROMOTION.md`](FULL_MODULE_REVIEW_EXAMINATIONS_RESULTS_PROMOTION.md)
- [`FULL_MODULE_REVIEW_EMAIL_HOSTEL_LIBRARY_TRANSPORT.md`](FULL_MODULE_REVIEW_EMAIL_HOSTEL_LIBRARY_TRANSPORT.md)
- [`FULL_MODULE_REVIEW_MASTERS_SETTINGS_DASHBOARD.md`](FULL_MODULE_REVIEW_MASTERS_SETTINGS_DASHBOARD.md)
- [`FOCUSED_FULL_FILE_REVIEW_STARTUP_AUTHORIZATION_HELPERS_REPOSITORY.md`](FOCUSED_FULL_FILE_REVIEW_STARTUP_AUTHORIZATION_HELPERS_REPOSITORY.md)
- [`FOCUSED_FULL_FILE_REVIEW_DOCUMENTS_UPLOADS_LAYOUT_NOTIFICATIONS.md`](FOCUSED_FULL_FILE_REVIEW_DOCUMENTS_UPLOADS_LAYOUT_NOTIFICATIONS.md)
- [`FOCUSED_VIEW_REVIEW_AUTH_LAYOUT_DATA_GRIDS.md`](FOCUSED_VIEW_REVIEW_AUTH_LAYOUT_DATA_GRIDS.md)
- [`FOCUSED_FULL_FILE_REVIEW_MODERN_FRONTEND_API_SCAFFOLD.md`](FOCUSED_FULL_FILE_REVIEW_MODERN_FRONTEND_API_SCAFFOLD.md)
- [`FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_1.md`](FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_1.md) through [`FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_4.md`](FOCUSED_FULL_FILE_REVIEW_DOMAIN_MODELS_BATCH_4.md)
- [`FOCUSED_FULL_FILE_REVIEW_EF6_INITIAL_MIGRATION_CONTEXT_SQL_SCRIPT.md`](FOCUSED_FULL_FILE_REVIEW_EF6_INITIAL_MIGRATION_CONTEXT_SQL_SCRIPT.md)
- [`FOCUSED_FULL_FILE_REVIEW_DATAACCESS_PROJECT_CONFIG_PACKAGES_METADATA.md`](FOCUSED_FULL_FILE_REVIEW_DATAACCESS_PROJECT_CONFIG_PACKAGES_METADATA.md)
- [`FOCUSED_FULL_FILE_REVIEW_LEGACY_REPOSITORY_ABSTRACTION.md`](FOCUSED_FULL_FILE_REVIEW_LEGACY_REPOSITORY_ABSTRACTION.md)
- [`FOCUSED_FULL_FILE_REVIEW_MVC_WEBAPI_BOOTSTRAP_AND_WEB_CONFIG.md`](FOCUSED_FULL_FILE_REVIEW_MVC_WEBAPI_BOOTSTRAP_AND_WEB_CONFIG.md)
- [`CONTROLLER_SURFACE_SWEEP_ROUTE_INHERITANCE_INVENTORY.md`](CONTROLLER_SURFACE_SWEEP_ROUTE_INHERITANCE_INVENTORY.md)
- [`SCHEMA_RECONCILIATION_SQL_EF6.md`](SCHEMA_RECONCILIATION_SQL_EF6.md)
- [`IDENTITY_AUTHORIZATION_AUDIT.md`](IDENTITY_AUTHORIZATION_AUDIT.md)
- [`TENANCY_AND_DATA_ISOLATION_AUDIT.md`](TENANCY_AND_DATA_ISOLATION_AUDIT.md)

Additional focused review files and action-level notes are available in `modern/`; use repository search/listing only when a relevant report is missing.

## 9. Working protocol for the next agent

1. Read this file first, then only the linked canonical doc(s) relevant to the task.
2. Treat explicit owner decisions in Section 2 as requirements; distinguish them from proposals and unknowns.
3. Start from existing reports. Re-scan source only to verify a specific uncertain or changed claim, not to reproduce the full audit.
4. Clearly label every feature as **legacy present**, **modern scaffold**, **modern implemented and verified**, **planned**, or **unknown**. Do not infer completion from file names or documentation alone.
5. Do not invent endpoints, modules, schema, behavior, tests, deployment results, or compliance status.
6. Unless the owner explicitly authorizes it, do not implement application code, run tests/builds, execute SQL/migrations, or deploy.
7. When making authorized documentation updates, preserve existing reports, update this context index, and report exactly which files changed and what remains unknown.

## 10. Current status caveat

This context is a consolidated navigation and decision document based on prior repository inventory/review notes. It is not a claim that the modern rebuild is complete, that every legacy line has been re-read in this turn, or that any tests/runtime checks have passed. Use the dated/current reports and source control history to resolve discrepancies.

## Mandatory continuation task

The previous agent did not personally read every repository file. The next agent must follow [`REMAINING_FILE_BY_FILE_REVIEW_INSTRUCTIONS.md`](REMAINING_FILE_BY_FILE_REVIEW_INSTRUCTIONS.md) and review the remaining repository files **one complete file at a time**, maintaining a resumable per-file checklist. Do not claim full coverage until every in-scope file is reviewed or explicitly excluded with a reason.
