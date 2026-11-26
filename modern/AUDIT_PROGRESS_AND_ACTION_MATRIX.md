# Junction LMS — Audit Progress & Action-Level Coverage Matrix

**Last reconciled:** 2026-11-26  
**Branch:** `work/legacy-mysql-local-setup`  
**Purpose:** A truthful coverage ledger; source-file review is not the same as action-level verification.

## Progress percentage (estimate, not certification)

The **44%** figure below is a historical estimate from 2026-10-25. It is not a current completion measure and must not be used as today's progress without a fresh evidence-based recalculation.

| Workstream | Weight | Estimated completion | Weighted contribution |
|---|---:|---:|---:|
| Repository discovery, requirements and static source/schema review | 35% | 90% | 31.50% |
| Action-by-action authorization, tenant, module and business-rule evidence | 35% | 35% | 12.25% |
| Build, database execution, integration/security and recovery verification | 30% | 0% | 0% |
| **Total** | **100%** |  | **43.75% (rounded to 44%)** |

Historical baseline only: **44% as of 2026-10-25**. Current weighted completion: **NOT RECALCULATED**. Runtime verification remains **NOT RUN** based on the work recorded in this audit; no build, DB migration, app runtime, integration/security or restore test is evidenced.

## Focused high-risk Razor view review (2026-10-25)

Added [Focused View Review — Authentication, Shared Layout and Data Grids](FOCUSED_VIEW_REVIEW_AUTH_LAYOUT_DATA_GRIDS.md). Read representative authentication, shared layout, documents/assignment, people, settings and financial grid views. Confirmed `Html.Raw` on stored tenant/school branding/footer, GET sign-out link, login/registration forms requiring server-side CSRF/policy verification, DataTables action/cell HTML string construction, financial export controls and file metadata links. This is a representative focused pass, **not** individual closure of all 380 Razor views or all corresponding action/view pairs.

## Scope and coverage caveat

Current tree snapshot has 1,865 blob entries (tree SHA `fc8c6f4c00745f785c2e6c623b958af0c461d61f`). Functional audit excludes `.vs/`, IDE state/cache, package binaries and generated output. The 1,212 extension-filtered source/config/markup candidates are only a broad candidate set that includes vendor assets and generated files; do not report that number as first-party files fully reviewed. A complete source audit still needs a path-level disposition list for first-party code and a specific route/action/download coverage matrix.

## Owner scope clarification and latest source inventory

The owner clarified: inspect **project source-code files only**; do not spend time on `.vs/`, IDE caches, package binaries, generated output, or indiscriminate third-party assets. Latest tree snapshot `3ccdffd580c43ce70f4fa7bc3acc1b3bb345adc8` contains 1,864 blobs, including 219 C# files, 65 legacy MVC controllers, 380 Razor views, 61 domain models and 61 EF mappings. The 821-file `SeekerGateway/Content/` subtree is mostly bundled static/vendor assets and is not equivalent to 821 first-party business-code files.

Added [Modern Frontend & API Scaffold Review](FOCUSED_FULL_FILE_REVIEW_MODERN_FRONTEND_API_SCAFFOLD.md). The React UI is currently a hard-coded demo with local-only state and no API calls. The API `Program.cs` only maps `/` and `/health`; no real business endpoints, authentication scheme or persistence are visible there. Tenant/module middleware artifacts remain unverified and must not be represented as a complete security implementation.

## Additional full-module batches reviewed

- Email, Hostel, Library & Transport: 12 controllers; report `FULL_MODULE_REVIEW_EMAIL_HOSTEL_LIBRARY_TRANSPORT.md`.
- Masters, Settings & Dashboard: 14 controllers; report `FULL_MODULE_REVIEW_MASTERS_SETTINGS_DASHBOARD.md`.

Key confirmed source patterns: whole-table materialization in grids, direct `Find(id)`, full entity modification, caller-supplied parent IDs in child grids, unscoped settings/dashboard aggregates, and legacy magic role threshold. These are static concerns; exploitability/runtime behavior not tested.

## Latest reviewed source batch — files and uploads

Added static review of document/attachment/assignment upload flows, notification routes, student/guardian/user related grids, shared layout, bundles and DI setup. Report: `FOCUSED_FULL_FILE_REVIEW_DOCUMENTS_UPLOADS_LAYOUT_NOTIFICATIONS.md`. Major evidence-backed risks: upload helper source is only in a compiled DLL; hidden posted filenames are accepted; upload destinations use `~/Uploads`; sensitive grids lack visible tenant/owner filters; layout uses `Html.Raw` for stored school name/footer; sign-out is GET. No runtime validation performed.

## Latest reviewed source batch

Completed static full-file review of 12 files: `Env.cs`, `ModalDialogExtensions.cs`, `BaseRepository.cs`, `IBaseRepository.cs`, `RouteConfig.cs`, `WebApiConfig.cs`, `FilterConfig.cs`, `Startup.Auth.cs`, `Startup.cs`, `Global.asax.cs`, `BaseController.cs`, and `LayoutController.cs`. Findings recorded in `FOCUSED_FULL_FILE_REVIEW_STARTUP_AUTHORIZATION_HELPERS_REPOSITORY.md`. High-priority items include empty catch blocks around authorization, cache invalidation/tenant-awareness, fixed DES crypto, raw HTML/script construction, and raw SQL API boundary. Call-site/runtime exploitability remains unverified.

## Owner clarification — audit/documentation only

The owner has approved the fresh rebuild direction. Phase 0 remains discovery/governance work: do not start feature implementation or database migrations until the Phase 0 exit gate is complete. Continue all work on the single approved working branch `work/legacy-mysql-local-setup`; after a phase's full exit gate and evidence-backed sign-off, merge that phase into `main`, then continue the next phase on this same working branch. Do not create additional phase/feature branches. Documentation and source-audit work continues.

During the previous turn, tenant-context and module-entitlement source files were added under `modern/api/JunctionLms.Api/Tenancy/` and `Modules/`, and `Program.cs` was changed. These changes were made prematurely relative to the clarified phase. Treat them as **unverified, unapproved implementation artifacts**, not owner-approved architecture and not evidence of working authentication, tenant isolation, or module allocation. Document their paths and limitations; do not extend them or silently present them as production-ready. No build or tests were run.

## Owner-approved architecture update — 2026-11-24

The owner has now selected a **fresh modern rebuild**, not incremental modernization. Initial target stack: React + TypeScript, ASP.NET Core targeting .NET 10, and MySQL. See `ADR-006-FRESH-MODERN-REBUILD.md` and `docs/IMPLEMENTATION-ROADMAP.md`. Phase 0 remains open; this decision does not mark discovery complete or authorize feature implementation before the Phase 0 exit gate. MySQL provider compatibility and .NET 10 hosting/runtime support are NOT RUN until the dedicated compatibility spike. The 44% weighted audit estimate below is the historical 2026-10-25 estimate and has not been recalculated by this architecture decision.

## Definitions

- **File pass complete:** source file was located/read and common patterns were reviewed. This does not mean every method is secured.
- **Focused static review:** controller is covered in a focused action-level document or direct source trace, but may still have actions with incomplete route/auth/tenant/business-rule evidence.
- **Action-level closed:** not assigned to any controller yet. It requires every route/action to have actor, verb, inherited/global auth, tenant predicate, module entitlement, resource ownership, DTO allowlist, side effects, failure behavior and tests recorded.
- **Runtime verified:** not assigned. Requires safe environment, actual build/migration/runtime/test evidence.

## MVC controller file inventory

**Controller source files discovered:** 65. No separate legacy file named `*ApiController.cs` was found under the legacy Controllers tree; Web API route configuration still exists, so confirm API controller types and non-Controller endpoint surfaces from the full project tree before declaring endpoint inventory complete.

| Controller source file | File pass | Focused static review | Action-level status |
|---|---|---|---|
| `SeekerGateway/Controllers/Accounting/ExpenseController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Accounting/FeesHeadController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Accounting/IncomeController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Accounting/InvoiceController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Accounting/LedgerHeadController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Accounting/SalaryPaymentController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Announcement/EventController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Announcement/HolidayController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Announcement/NewsController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Announcement/NoticeController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Attendance/StudentAttendanceController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Attendance/UserAttendanceController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/BaseIdentity/AccountController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/BaseIdentity/BaseController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/BaseIdentity/LayoutController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/BaseIdentity/MenuController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/BaseIdentity/MenuPermissionController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/BaseIdentity/RoleController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/BaseIdentity/RoleUserController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Class/AssignmentController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Class/ClassRoutineController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Class/ClassesController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Class/SectionController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Class/SubjectController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Class/SyllabusController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Dashboard/HomeController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Email/EmailAttachmentController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Email/EmailMemberController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Email/EmailMessageController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Exam/CertificateTypeController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Exam/ExamAttendanceController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Exam/ExamMarkController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Exam/ExamScheduleController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Exam/ExamSuggestionController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Exam/ExamTermController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Exam/PromotionController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/FileManager/MyDocumentController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Hostel/HostelController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Hostel/HostelMemberController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Hostel/HostelRoomController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Hostel/HostelTypeController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Library/LibraryBookController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Library/LibraryIssueAndReturnController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Library/LibraryMemberController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Masters/DesignationController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Masters/ExamGradeController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Masters/GenderController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Masters/GuardianRelationController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Masters/LanguageController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Masters/MDayController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Masters/PaymentMethodController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Masters/SalaryGradeController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Masters/SalaryTypeController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Masters/SessionYearController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Masters/SubjectTypeController.cs` | Complete | Pattern pass only | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Notification/NotificationController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Setting/AppSettingController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Setting/SettingController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Transport/TransportMemberController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Transport/TransportRouteController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Transport/TransportVehicleController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Users/GuardianController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Users/StudentController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Users/UserController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |
| `SeekerGateway/Controllers/Users/VisitorController.cs` | Complete | Partial / documented | Open — route/action evidence and tests pending |

## Cross-cutting areas

| Area | Static status | Remaining evidence |
|---|---|---|
| Legacy SQL vs EF6 schema | Static text comparison completed for documented dimensions | Disposable SQL Server migration/catalog check; unsupported/less-common type/default/index semantics |
| MVC authorization pipeline | Focused source trace documented | Runtime route table, inherited attributes, direct URL/verb tests, fail-closed exception tests |
| Web API | Route registration inspected | Enumerate API controller classes/actions and effective auth policies |
| Identity/password/session | High-risk source findings documented | Safe login/recovery/role/session/CSRF tests and all credential call-site tracing |
| Tenant isolation | Legacy schema/controller evidence indicates no standard tenant key/predicate | Modern architecture proof and cross-tenant negative tests for every resource and async path |
| Module entitlement | Product requirement documented | Server-side policy implementation and disabled-module negative tests across APIs/jobs/files/exports |
| Uploads/downloads | Shared external helper dependency identified | Helper guarantee review, file validation, storage ACL and unauthorized-download tests |
| Finance/payroll | Focused static reviews documented | Transaction semantics, idempotency, reversal, concurrency and accounting invariant tests |
| Build/runtime | Not run | Supported toolchain/dependency audit, clean build and runtime smoke tests |
| Backup/restore | Runbook requirements documented | Actual backup and restore drill, file consistency and recovery measurements |

## Exit criteria for 100% audit closure

1. Inventory all MVC and Web API routes/actions including inherited/global filters and verbs; produce a machine-readable action matrix.
2. For every action, record role/actor, module entitlement, trusted tenant context, object/relationship ownership, input DTO allowlist, sensitive output fields, side effects, fail-closed behavior and evidence.
3. Review all model binding, repository/query methods, background tasks, exports, uploads/downloads and integrations—not only controller methods.
4. Build in a clean supported environment; run migrations against a disposable DB and compare the live catalog with intended schema.
5. Run risk-based automated tests for authentication, tenant isolation, module disabling, permissions, CSRF, over-posting, uploads, academic rules, finance idempotency/reversal, and concurrent updates.
6. Execute and record backup/restore drill, deployment configuration review, secret scan/history response, and dependency/license review.
7. Keep all results tied to commit SHA, command, environment and pass/fail output. No checklist item is closed by assumption.

## Safety / boundaries

- No production DB access/writes, production deployment or merge to `main`.
- Legacy SQL sample inserts are dummy data and are not a migration source.
- Static source patterns do not alone establish exploitability or absence of protections elsewhere.


## Latest continuation update (2026-10-25)

A separate [Focused Action Inventory — High-Risk Legacy MVC Controllers](FOCUSED_ACTION_INVENTORY_HIGH_RISK_CONTROLLERS.md) now lists **155 public action-like signatures across 12 controllers** and records nearby HTTP/anti-forgery attributes plus limited static class-level scans. This improves endpoint inventory visibility, but does not close action-level review: route inheritance, effective policies, query ownership, module entitlement, DTO allowlists and negative-test evidence remain open. The weighted overall estimate stays **42%** until workstream completion criteria are evidenced; do not raise the percentage merely because more signatures were enumerated.


## Continuation update — 2026-10-25 (second focused review)

Added [Action-Level Review — Authorization Administration, Academic Operations & Communications](ACTION_LEVEL_REVIEW_AUTHZ_ACADEMIC_COMMUNICATIONS.md): 12 additional controllers, 142 public action-like signatures catalogued, with prioritized design requirements and negative-test cases. This extends source inventory and risk analysis but does not close the action-level workstream: every action remains open for full call-path, tenant/resource policy, module entitlement and test evidence. The weighted estimate remains **42% complete** pending exit-criteria evidence; no build or runtime tests were run.


## Canonical handoff consolidation — 2026-10-25

Added `modern/SYSTEM_ANALYSIS_AND_REBUILD_BLUEPRINT.md` and linked it as the first-read document in `modern/AGENT_HANDOFF_AND_SYSTEM_GUIDE.md`.

This work consolidates existing evidence and verified scaffold facts; it **does not close additional controller actions or change the weighted audit estimate**. Overall remains 42% complete / 58% remaining under the existing model. Runtime/build/database/security/recovery verification remains 0% verified.

Newly stated explicitly in the canonical blueprint:
- The legacy Web API route is registered at `api/{controller}/{id}` in addition to MVC routing; API controller types/action selectors and endpoint surfaces must be inventoried by source type and route, not filenames alone.
- The modern API currently contains only root, health and development OpenAPI scaffolding; identity, tenant context, persistence, module entitlement and domain workflows are not implemented there yet.
- The modern React dashboard uses hard-coded demo data and in-memory student creation; this is not persistent functionality.
- The license text has visible attribution/derivative distribution terms requiring written rights clarification before white-labeling or redistribution.
- Full action-level source analysis and all executable verification gates remain open.

No build, test, database migration, runtime security test, backup/restore drill, merge to `main`, or production deployment was performed as part of this documentation update.


## Additional focused source review — announcements (2026-10-25)

Reviewed the full public action bodies in `EventController`, `HolidayController`, `NewsController`, and `NoticeController`. Added [Action-Level Review — Announcements](ACTION_LEVEL_REVIEW_ANNOUNCEMENTS_EVENTS_HOLIDAYS_NEWS_NOTICES.md).

- 4 controllers / 44 public action signatures (11 per controller, counting overloads) reviewed at method-body level in this pass.
- Concrete findings documented: unpaged full-table grids, full news body in grid, broad entity binding and EF Modified updates, `ValidateInput(false)`, legacy upload plus client-controlled hidden image path, exception message returned to client, no visible tenant predicate in these action bodies, and publication/audience rules not demonstrated by CRUD methods.
- This is static review only. Effective inherited authorization, view encoding, reachability, runtime behavior and exploitability remain open. No controller marked closed.
- This adds evidence but does not change the weighted estimate: **42% complete / 58% remaining**. No build, test, migration or runtime verification was performed.


## Additional focused source review — academic structure (2026-10-25)

Reviewed public action signatures and source patterns in ClassRoutine, Classes, Section and Subject controllers. Added [Academic Structure Action-Level Review](ACTION_LEVEL_REVIEW_ACADEMIC_STRUCTURE_CLASSES_SECTIONS_SUBJECTS.md).

- 4 controllers / 65 public signatures inventoried; 26 grid/list helpers across those controllers.
- Concrete concerns: full-table `ToArray()` grids, student personal data in nested grids, direct ORM entity binding, EF Modified updates, numeric role ID assumptions, related resource lookups by ID, and no visible tenant predicates in these action files. Timetable conflicts and academic relationship invariants need explicit rules.
- Source static only; inherited authorization and runtime reachability remain open. No action closed and no tests run.
- Overall weighted estimate remains **42% complete / 58% remaining**; executable verification remains unperformed.


## Further source-review continuation — authorization, library and visitor (2026-10-25)

- Added [Focused Security Review — Legacy BaseController Authorization](FOCUSED_SECURITY_REVIEW_LEGACY_BASECONTROLLER_AUTHORIZATION.md). Direct source trace confirms empty catch blocks around login-presence and permission checks, and a missing-menu AJAX branch that does not redirect to unauthorized. This is a high-priority fail-closed design concern; no runtime exploit test has been performed.
- Added [Library and Visitor Register Action Review](ACTION_LEVEL_REVIEW_LIBRARY_AND_VISITOR_REGISTER.md), covering 35 public action signatures across LibraryBook, LibraryMember and Visitor controllers.
- New concrete items: library cover uploads accept a hidden client-provided image path, library circulation child-grid authorization/concurrency must be explicit, and visitor grids include personal contact/visit details requiring strict access and retention.
- All items are static evidence; no action marked closed, no build or runtime tests run. Weighted estimate remains **42% complete / 58% remaining** pending evidence-based recalculation.


## Additional source review — transport and hostel (2026-10-25)

Added `ACTION_REVIEW_TRANSPORT_HOSTEL.md` after reviewing four controller files: TransportRoute (12 signatures), TransportVehicle (11), Hostel (12), HostelMember (11), total 46 signatures. Static concerns include broad entity binding, EF Modified updates, full-table grids, exception-text responses, and unproven tenant scoping/relationship authorization. Business rules such as capacity, occupancy and expiry alerts are recorded as owner decisions rather than invented requirements. Runtime tests remain unrun; no actions closed. Overall estimate remains 42% complete / 58% remaining.


## Endpoint-surface and repository review — 2026-10-25

Added [Endpoint Surface and Repository Security Review](ENDPOINT_SURFACE_AND_REPOSITORY_SECURITY_REVIEW.md).

- Confirmed source registration of both MVC and legacy Web API routing; legacy Web API enables attribute routing and `api/{controller}/{id}`.
- Confirmed MVC global filter registration shows `HandleErrorAttribute`, not a global authorization filter in that file. Effective auth may still come from controller attributes/other layers and remains open.
- Repository base class has unrestricted generic query helpers and a raw-string `ExecuteSqlQuery(string sql)`; call-site trace is required before deciding exploitability.
- Modern minimal API source currently exposes root and static liveness-style health only; no auth, tenant, module entitlement or domain persistence is visible in the inspected `Program.cs`.
- This adds source evidence only. **Overall weighted estimate remains 42% complete / 58% remaining**; runtime/build/database/security/recovery verification remains 0%. No build, test, HTTP request, DB operation, merge or deployment was performed.


## Project/dependency baseline cross-check — 2026-10-25

The endpoint review now records project-file evidence: the legacy MVC project targets .NET Framework 4.5.1 and references older MVC/Web API/EF6/Identity/OWIN/JQuery packages; the modern API project targets `net10.0` and treats warnings as errors. This strengthens the clean-environment/toolchain and dependency-scan requirements but does not prove a specific package is exploitable. No SDK check, build, or dependency scan was run. Overall weighted audit estimate remains **42%**.


## Focused review — email, attendance, exam marks and repository boundaries (2026-10-25)

Added [Action-Level Review: Email, Attendance, Exam, Repository](ACTION_LEVEL_REVIEW_EMAIL_ATTENDANCE_EXAM_REPOSITORY.md).

- Repository: generic reads do not enforce tenant/ownership/pagination; `Edit` marks whole entities Modified; raw SQL helper is SQL Server-specific and lacks a parameterized interface at this boundary. All call sites still need classification.
- Email: broad message grid includes full body; recipient grid materializes all recipient rows; child grids rely on parent IDs; exception details are returned in some write paths; full delivery workflow is not established.
- Student attendance: full-table grid and entity binding; business key/status semantics and relationship validation need explicit rules.
- Exam marks: full-table grid and entity binding; linked-record consistency, marks range, publication/correction and duplicate prevention need server-side enforcement.
- This expands static evidence, not runtime closure. Weighted estimate stays **42% complete / 58% remaining**. Runtime/build/database/security/recovery verification remains 0%.


## Focused review — uploads, finance, staff attendance (2026-10-25)

Added [Action-Level Review: Uploads, Finance and Staff Attendance](ACTION_LEVEL_REVIEW_UPLOADS_FINANCE_STAFF_ATTENDANCE.md).

- File/document controllers use a legacy upload helper targeting `~/Uploads`; hidden form values can supply the stored filename when no new upload is submitted. Helper implementation and all file-serving routes remain open.
- Document and email attachment grids materialize all rows; parent resource and tenant authorization must be enforced separately from file identifiers/URLs.
- Finance CRUD patterns need DTOs, server-calculated amounts, scoped/paginated reads, idempotent payment handling, immutable invoice snapshots and explicit reversal/reconciliation workflows.
- Staff attendance needs a defined business key, status model, tenant/user validation and correction audit.
- This is source evidence, not runtime verification. Weighted estimate remains **42%**; build/runtime/database/security/recovery verification remains 0%.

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


## New evidence — all EF6 mapping files reviewed (2026-10-25)

- [Core/finance/operations mappings review](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_CORE_FINANCE_OPERATIONS.md): first 20 mapping files.
- [Academic/finance/facilities mappings review](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_ACADEMIC_FINANCE_FACILITIES.md): remaining 41 mapping files.
- Combined coverage: all **61/61** files in `SeekerGateway.DataAccess/Maping/` have received focused full-file static inspection. This closes the mapping-file reading inventory, not actual SQL catalog/migration semantics, domain model validation, controller authorization or runtime verification.
- Static source/schema workstream estimate moved from 85% to 90% based on closure of this inventory; action-level evidence remains 35%, runtime/build/database/recovery verification remains 0%. Weighted total = 35%×90% + 35%×35% + 30%×0% = 43.75%, displayed as 44%.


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


## Progress-accounting correction — 2026-10-25

The prior **44%** headline was repeatedly carried forward without recalculating newly completed static-review coverage. That made the reported progress look stuck and is not a useful representation of the owner's requested work. The old weighted figure mixed static analysis with build/runtime/DB verification, even though the owner explicitly excluded test/build/DB execution from this phase. Do not reuse 44% as the static-audit completion figure.

### Separate completion tracks from this point forward

- **Static analysis/documentation track (in scope):** judge only by first-party source/config files and routes/actions actually inspected, with an explicit reviewed/partial/not-reviewed ledger. A file pass is not action-level closure. Report a percentage only after deduplicating covered paths/actions against the current branch tree and updating the denominator.
- **Runtime/build/database verification track (out of scope by owner instruction):** leave marked **Not performed / intentionally excluded**, not as unfinished work that blocks completion of the requested static audit. Do not run tests, builds, migrations, DB operations or deployment unless separately authorized.
- **Production readiness:** cannot be inferred from a completed static audit; retain explicit limitations and unverified assumptions.

### Immediate next closure work

1. Deduplicate the existing module reports against all 65 legacy controller source paths; report the number of unique files with full-file review evidence, not the sum of report counts.
2. For each controller, record its public action names and relevant HTTP/route attributes, inherited authorization source, tenant/resource predicate evidence, module gate evidence, data mutation/export/upload side effects, and status. Use **Partial** or **Not reviewed** where source evidence is missing; never treat a finding list as proof every action was checked.
3. Inspect branch-local Web API/minimal endpoints, repository raw-SQL call sites and first-party views/download handlers that are not covered by the existing reports.
4. Reconcile this ledger and the canonical handoff guide once the path/action table is actually complete. Do not claim 100% until every in-scope first-party path has a disposition and every discovered action/endpoint has a recorded status.

This correction changes the progress-reporting method; it does not claim new audit coverage by itself.


## CI evidence update — 2026-11-24

The GitHub Actions lookup for working-branch commit `93044adec324fef6d7d97981538fb77acb3c0503` returned a **Legacy SeekerGateway build** workflow run (`45308262060`, job `138157300700`) with conclusion **failure**. The job-step endpoint returned no steps, the log download returned BlobNotFound/404, and the run had no artifacts. The combined commit-status endpoint returned an empty status list. The available evidence does not identify the failure cause; do not guess or mark the legacy build as passing. Status: **FAIL (workflow conclusion); diagnosis BLOCKED (logs unavailable)**. No rerun was initiated.

The workflow file is path-filtered to legacy solution/project/configuration paths and runs on Windows with NuGet restore and MSBuild. This CI result concerns the legacy build workflow, not a build/test of the fresh modern application. The modern React/.NET/MySQL stack has not been built, migrated or runtime-tested in this session.


## Action-level review batch — Attendance and examinations (2026-11-24)

**Evidence type:** static inspection of the eight controller source files listed below. No build, database, browser, HTTP, or runtime authorization test was performed. This batch improves source-action coverage only; it does not change the historical weighted audit estimate until the complete coverage model is recalculated.

| Controller | Source blob SHA | Actions identified | Source observations |
|---|---|---|---|
| `Attendance/StudentAttendanceController.cs` | `0f56a515fa800a5bd6c7ecf05bfb3d5660d87d33` | Index, GetGrid, Details, Create GET/POST, Edit GET/POST, Delete GET/POST, MultiViewIndex GET/POST | Grid materializes the full attendance set; Details/Edit/Delete use direct ID lookup; POST binds full entity; broad exception response. No tenant predicate is visible in reviewed actions. |
| `Attendance/UserAttendanceController.cs` | `7486e69658697c23989deeac04be1f0b06aff48c` | Same CRUD/MultiView pattern | Full grid materialization; direct ID lookups; full entity binding; broad exception response. No tenant predicate is visible in reviewed actions. |
| `Exam/ExamMarkController.cs` | `daeb69cfef3fd234ccd9331da92ec378edbfd3b8` | Index, GetGrid, Details, Create GET/POST, Edit GET/POST, Delete GET/POST, MultiViewIndex GET/POST, PromotionGetGrid | Two full materializations identified; direct ID lookups; full entity updates; no tenant identifier/check visible in controller source. Exam/student/class/section/subject/term consistency and mark calculation/locking rules are not established by these actions. |
| `Exam/ExamScheduleController.cs` | `7c3ca677788d2baf7fced1bad3ba529b596610bd` | Index, GetGrid, Details, Create GET/POST, Edit GET/POST, Delete GET/POST, MultiViewIndex GET/POST | Full grid materialization; direct ID lookups; full entity updates; no tenant predicate visible. Schedule conflict, room/resource, class/subject and exam-term validation rules require explicit definition. |
| `Exam/ExamAttendanceController.cs` | `7508618a00755f322206644ef70e2606dff8440e` | Index, GetGrid, Details, Create GET/POST, Edit GET/POST, Delete GET/POST, MultiViewIndex GET/POST | Full grid materialization; direct ID lookups; full entity updates; no tenant predicate visible. Candidate/student eligibility, duplicate attendance, correction and locking rules remain unverified. |
| `Exam/ExamTermController.cs` | `07d3321938451890187bd81d085b9f7283467555` | Index, GetGrid, Details, Create GET/POST, Edit GET/POST, Delete GET/POST, MultiViewIndex GET/POST, ExamScheduleGetGrid | Full term grid materialization; direct ID lookups; full entity updates. The subordinate schedule grid filters by supplied ExamTermId, but tenant ownership of that term and its schedules is not established in the action. |
| `Exam/ExamSuggestionController.cs` | `95e6544b660264297b6acb3b13cd676ac2a2737e` | Index, GetGrid, Details, Create GET/POST, Edit GET/POST, Delete GET/POST, MultiViewIndex GET/POST | Full grid materialization; direct ID lookups; full entity updates; upload helper writes to shared `~/Uploads`; hidden existing filename is accepted. Upload helper internals are unavailable in source and tenant/file ownership validation is not established. |
| `Exam/PromotionController.cs` | `35d416b9cef33ae1a40fad09e98bf9a8fddbc483` | Index, GetGrid, Details, Create GET/POST, Edit GET/POST, Delete GET/POST, MultiViewIndex GET/POST | Full grid materialization; direct ID lookups; full entity updates; no tenant predicate visible. Source does not establish atomic promotion, duplicate prevention, eligibility, historical snapshot, or rollback/correction rules. |

### Cross-cutting findings and required modern acceptance

1. **Tenant/resource scope:** every list, detail, mutation and subordinate lookup must apply trusted tenant scope before returning or changing records. Cross-tenant ID substitution must fail closed.
2. **DTO allowlists:** do not bind EF entities directly from client requests. Derive audit actor, tenant, timestamps and protected fields on the server.
3. **Pagination and projection:** grid queries must be paginated and project only fields permitted for the caller; avoid whole-table `ToArray()` before filtering.
4. **Attendance invariants:** define school calendar/session, class/section membership, duplicate prevention, attendance correction windows, authorized override, audit history and any period/daily rules before implementation.
5. **Examination invariants:** define exam-term lifecycle, schedule conflict rules, eligible student roster, marks maximum/weighting/grade calculation, moderation, publish/lock, correction history and promotion eligibility/atomicity.
6. **File safety:** exam suggestion uploads require opaque storage keys, server-side ownership checks, size/type/content validation and authorized downloads. Do not trust hidden filenames or expose physical paths.
7. **Safe errors and audit:** return stable non-sensitive errors; log diagnostic detail server-side. Record privileged changes and attendance/mark/promotion corrections with actor, reason and before/after evidence as appropriate.
8. **Testing required later:** role/action positive and negative tests, cross-tenant read/write tests, duplicate and invalid relationship tests, concurrent/duplicate submission tests, correction/locking tests, and upload/download authorization tests.

### Status

- Source files fetched and action signatures/patterns inspected: **PASS (static review only)** for this batch.
- Business-rule completeness: **OPEN**.
- Runtime behavior, build, DB integration, security tests: **NOT RUN**.
- No application code, database, branch, or production environment was changed by this audit batch.


## Action-level review batch — Accounting and salary controllers (2026-11-24)

**Evidence type:** static source inspection of five legacy accounting controllers. No build, database, payment, payroll, browser, HTTP or runtime authorization test was performed.

| Controller | Source blob SHA | Actions identified | Source observations |
|---|---|---|---|
| `Accounting/ExpenseController.cs` | `262705ef7881646a34007c20b69fdcf504e77153` | Index, GetGrid, Details, Create GET/POST, Edit GET/POST, Delete GET/POST, MultiViewIndex GET/POST | Grid materializes all expenses; direct ID lookup and full-entity create/edit; financial entry includes amount/date/expense head/payment method/session; no tenant predicate visible. |
| `Accounting/FeesHeadController.cs` | `bcc108673e0744695bcaac9b2a7b59a33191336c` | Standard CRUD and MultiViewIndex GET/POST | Grid materializes all fee heads; direct ID lookup and full-entity create/edit; no tenant predicate visible. Whether fee heads are global templates or tenant-owned school configuration is a product rule still to define. |
| `Accounting/IncomeController.cs` | `1816fe45794a8f183ac4009179266d075b04c86f` | Standard CRUD and MultiViewIndex GET/POST | Grid materializes all income rows; direct ID lookup and full-entity create/edit; income references ledger head, payment method and session; no tenant predicate visible. |
| `Accounting/LedgerHeadController.cs` | `fbfdb94e9c8cf964fe1a0da09381863f8e14db26` | Standard CRUD and MultiViewIndex GET/POST; SalaryPaymentGetGrid, IncomeGetGrid, ExpenseGetGrid | Main and related grids materialize whole tables; related grids accept a caller-supplied parent ID. Parent/child ownership and tenant scope are not established by the controller actions. |
| `Accounting/SalaryPaymentController.cs` | `ed9cf4f027f55a2d6b9519340a00282b0af4e187` | Standard CRUD and MultiViewIndex GET/POST | Grid materializes all salary payment rows and returns detailed salary components (basic salary, allowances, deductions, gross/net, overtime, bonus, penalty, month, payment method and expense ledger). Direct ID lookup and full-entity updates; no tenant predicate visible. |

### Cross-cutting findings and required modern acceptance

1. **Tenant and actor scope:** all finance/payroll reads, details, mutations, aggregates and exports must be tenant-scoped and role/resource-authorized server-side. A menu permission is not sufficient.
2. **Finance data model:** fee heads, ledger heads, income and expenses need explicit ownership, accounting period, currency/precision, numbering, status and audit rules. Determine whether ledger hierarchy supports only parent/child categorization or a real double-entry ledger; do not infer accounting guarantees from these CRUD tables.
3. **Immutable financial history:** posted transactions must not be silently overwritten/deleted. Define draft, post, void/reversal, correction reason, approval and audit history. Student fee collection remains separate from Junction SaaS subscription billing.
4. **Salary calculation:** salary components are represented in the grid, but the reviewed controller does not establish authoritative server-side calculation, effective-dated salary structures, attendance/leave inputs, overtime approval, payslip locking, tax/statutory treatment or payment reconciliation. These require explicit requirements before implementation.
5. **Validation and idempotency:** validate that ledger/payment method/session/employee relationships belong to the same tenant and are valid for the accounting period. Payment processing needs duplicate prevention/idempotency and reconciliation where applicable.
6. **DTOs and query safety:** replace entity binding with command DTOs; paginate before materialization; return only fields the current role may see. Salary and financial values are sensitive and require field-level access rules.
7. **Error handling and audit:** do not return raw exception details. Record actor, timestamp, tenant, operation, reason and before/after values for privileged financial and payroll changes.

### Status

- Five controller files and their public action signatures/patterns inspected: **PASS (static review only)**.
- Accounting model semantics and complete end-to-end workflows: **OPEN**.
- Runtime behavior, build, DB integration, payment/payroll tests and security tests: **NOT RUN**.
- No application code, database, branch, or production environment was changed by this audit batch.


## Action-level review batch — Core academic setup and timetable (2026-11-24)

**Evidence type:** static inspection of five legacy MVC controllers. No build, database, browser, HTTP or runtime authorization test was performed.

| Controller | Source blob SHA | Actions identified | Source observations |
|---|---|---|---|
| `Class/ClassRoutineController.cs` | `a9feceed1048328d071a2567ced6fd4f4b000024` | Standard CRUD and MultiViewIndex GET/POST | Grid materializes all routines and exposes class, section, subject, teacher, day, start/end time and room. Direct ID lookup and full-entity updates; no tenant predicate visible. Time/teacher/room conflict rules are not established. |
| `Class/ClassesController.cs` | `510f427e420761e95d5f6e99e728062a38749c5b` | Standard CRUD and related Section, Subject, Syllabus, ClassRoutine, Student, Assignment, ExamSchedule, ExamSuggestion, ExamMark and Promotion grids | Controller contains numerous child-grid actions (12 whole-table materializations detected across the file). Related grids accept caller-supplied class IDs; tenant ownership and relationship authorization are not established in these actions. Class grid includes fee amounts; no tenant predicate visible. |
| `Class/SectionController.cs` | `8a4a86ed59f8adef070d4a41beec647ca036b3d8` | Standard CRUD and related ClassRoutine, Student, ExamMark and Promotion grids | Main/child grids materialize full sets; child grids filter by caller-supplied IDs. Parent class and linked teacher ownership/tenant consistency are not established in the controller. |
| `Class/SubjectController.cs` | `e7882a2a53caeb4571419a4a81d5cdce08f74977` | Standard CRUD and related Syllabus, ClassRoutine, Assignment, ExamSchedule, ExamSuggestion, ExamAttendance and ExamMark grids | Multiple whole-table materializations (8 detected); related grids accept supplied IDs. Subject/class/teacher/subject-type compatibility and tenant ownership are not established in the reviewed controller. |
| `Class/SyllabusController.cs` | `ea0b93c197c87fa695d5677da7a1bdf789f7daad` | Standard CRUD and MultiViewIndex GET/POST with file input | Grid materializes all syllabus rows and returns file-name metadata. Upload helper is invoked for file writes; hidden existing filename is accepted in create/edit paths. No tenant or file ownership validation visible. |

### Cross-cutting findings and required modern acceptance

1. **Academic hierarchy:** validate that class, section, subject, teacher, session and student relationships belong to the same tenant and valid academic year. Child-grid parent IDs must never be treated as authorization.
2. **Timetable integrity:** define school time zone, day/period model, duration, break handling, teacher/class/section/room conflicts, substitution and authorized override with audit history.
3. **Class/section lifecycle:** define section capacity, class teacher assignment, student enrollment/transfer, promotion and archival behavior; avoid destructive deletes when academic history references the entity.
4. **Subject and syllabus rules:** define subject type, class applicability, pass/full marks, teacher assignment, syllabus versioning, publication and file retention.
5. **Query and DTO safety:** tenant-scope and authorize before filtering/projecting; paginate at the database; expose only permitted fields and stable IDs.
6. **File pipeline:** syllabus files require server-generated opaque storage keys, content/size validation, private storage and authorized downloads. Hidden filenames are not trusted inputs.
7. **Audit and error handling:** record who changed academic setup and why; do not return raw exception text to clients.

### Status

- Five controller files and their public action signatures/patterns inspected: **PASS (static review only)**.
- Academic setup/timetable business rules and workflow completeness: **OPEN**.
- Runtime behavior, build, DB integration and security tests: **NOT RUN**.
- No application code, database, branch, or production environment was changed by this audit batch.


## Action-level review batch — Visitors, transport, hostel, library, announcements and settings (2026-11-24)

**Evidence type:** static inspection of ten legacy MVC controllers. No build, database, browser, HTTP or runtime authorization test was performed.

| Controller | Source blob SHA | Actions identified | Source observations |
|---|---|---|---|
| `Users/VisitorController.cs` | `9ee556179f3eeab730d621f7332fd17631899c77` | Standard CRUD and MultiViewIndex GET/POST | Grid materializes all visitor records; direct ID lookups and full-entity updates. Visitor identity/contact, visit purpose, host and visit time require tenant scoping, retention and privacy rules. |
| `Transport/TransportMemberController.cs` | `8ba1f1dbfaae0cd18c04daef2081234ff36db0f7` | Standard CRUD and MultiViewIndex GET/POST | Grid materializes all route-member links and includes optional user/student associations. Same-tenant route and member ownership, route capacity and effective dates are not established. |
| `Transport/TransportVehicleController.cs` | `eff5b0903cda07a79f849598142c938da5fce386` | Standard CRUD and MultiViewIndex GET/POST | Grid materializes all vehicles and exposes registration/license, driver and contact fields. Vehicle/driver ownership, document expiry, assignment and capacity rules remain undefined. |
| `Hostel/HostelMemberController.cs` | `195c9fde5d8bf68a918ecb05e3f2e5d27880dd16` | Standard CRUD and MultiViewIndex GET/POST | Grid materializes all hostel assignments with room and optional user/student data. Room/hostel tenant ownership, occupancy/capacity, date overlap and checkout history are not established. |
| `Library/LibraryBookController.cs` | `67e0656fe731910ce3bfd19d25bfe09db7379f43` | Standard CRUD, MultiViewIndex GET/POST, LibraryIssueAndReturnGetGrid | Two whole-table materializations detected; book cover upload helper used. Issue/return grid is linked by caller-supplied book ID. Copy-level inventory, availability, borrower eligibility, due date, fine and return rules require definition. |
| `Announcement/NoticeController.cs` | `1f09f34a105f1c407f1a25de6324c84f13d08633` | Standard CRUD and MultiViewIndex GET/POST | Grid returns notice details and role-target metadata after whole-table materialization. Audience role alone does not establish tenant or recipient membership; publication, expiry and visibility rules remain open. |
| `Announcement/EventController.cs` | `52d7fb02cdd3d53eda361ccb748b8e1f413ee642` | Standard CRUD and MultiViewIndex GET/POST with image upload | Whole-table grid and upload helper; event audience role and date range are returned. Tenant scope, publication state, date validation and private/public image delivery are not established. |
| `Announcement/HolidayController.cs` | `447ee2ea42bcbd032e5363165ac1e77f332c7ee6` | Standard CRUD and MultiViewIndex GET/POST | Whole-table grid; date range and note. School calendar scope, overlap, academic year, recurring holidays and downstream attendance/scheduling impact need explicit rules. |
| `Setting/SettingController.cs` | `9b1671823126f8b9dfec3ec1fb8d8b42500368ad` | Standard CRUD and MultiViewIndex GET/POST | Whole-table key/value grid. Setting values are returned to the client; no tenant scope or key-level sensitivity classification visible. Secrets and operational configuration must not be exposed through generic CRUD. |
| `Setting/AppSettingController.cs` | `79f02dff750b4621ecc8c408de586bdceb7fb3c8` | Standard CRUD and MultiViewIndex GET/POST with logo upload | Whole-table grid exposes school identity/contact/currency/language/logo fields. Logo upload helper used. This singleton-like school configuration must become tenant-owned settings with validated currency/timezone/locale and private/public asset policy. |

### Cross-cutting findings and required modern acceptance

1. **Tenant and audience isolation:** all visitor, transport, hostel, library, notice, event, holiday and setting queries/mutations must derive tenant scope from trusted authenticated context. Related IDs and role audiences must be checked against that tenant.
2. **Personal data:** visitor and transport/hostel records contain or link to contact and student/staff data. Define least-privilege field visibility, retention, audit access and deletion/anonymization policy.
3. **Capacity and time invariants:** transport route/vehicle/member and hostel room/member assignments need capacity, effective date, overlap, eligibility and lifecycle validation. Library issues need copy-level availability and borrower/due/return/fine policy.
4. **Announcements and calendars:** define draft/published/expired states, recipient resolution, tenant-specific audience, attachments, time zone, date overlap and calendar effects.
5. **Settings security:** classify settings into public tenant branding, tenant-admin configuration, platform-only configuration and secrets. Secrets must use protected configuration/secret storage, never a generic list/edit API.
6. **File pipeline:** event, book-cover and school-logo files require server-generated storage keys, validated content and size, private storage where appropriate, and authorized retrieval. Existing filename fields are not proof of file ownership.
7. **DTO/query safety:** replace entity binding, use allowlisted commands, server-derived audit fields, DB-side pagination and explicit projections. Avoid returning entire tables or raw setting values.
8. **Operational audit:** sensitive configuration, visitor access, assignment changes and publication actions require actor/time/reason audit; raw exceptions must not be returned.

### Status

- Ten controller files and public action signatures/patterns inspected: **PASS (static review only)**.
- Complete workflows and domain invariants: **OPEN**.
- Runtime behavior, build, DB integration and security tests: **NOT RUN**.
- No application code, database, branch, or production environment was changed by this audit batch.


## Action-level review batch — Library circulation, transport/hostel masters, email and assignments (2026-11-24)

**Evidence type:** static inspection of seven legacy MVC controllers. No build, database, mail-delivery, browser, HTTP or runtime authorization test was performed.

| Controller | Source blob SHA | Actions identified | Source observations |
|---|---|---|---|
| `Library/LibraryIssueAndReturnController.cs` | `462ce5df043282c4fb2b04ff47c7e62f97a5128d` | Standard CRUD and MultiViewIndex GET/POST | Grid materializes all circulation rows; exposes book, borrower/library ID and issue/due/return dates. Direct ID lookups and full-entity updates. Copy availability, borrower eligibility, overdue/fine calculation, renewals, lost/damaged handling and return authorization are not established. |
| `Transport/TransportRouteController.cs` | `c43eba84fc9377575175c1fb6fcf818d384720b4` | Standard CRUD, MultiViewIndex GET/POST, TransportMemberGetGrid | Two full materializations; member subgrid uses supplied route ID. Route fare, endpoints and vehicle assignment are exposed; tenant ownership, vehicle capacity, member eligibility and route/member assignment integrity are not established. |
| `Hostel/HostelRoomController.cs` | `def4ccdc566c3f1c9ec23ff16171d6ac4b1acc51` | Standard CRUD, MultiViewIndex GET/POST, HostelMemberGetGrid | Two full materializations; member subgrid uses supplied room ID. Room/hostel relation, seats and per-seat price exposed; tenant ownership, capacity enforcement and date-overlap checks are not established. |
| `Email/EmailMemberController.cs` | `354f5728b0d4001272af8a6676f331cfb543a5a5` | Standard CRUD and MultiViewIndex GET/POST | Whole-table recipient grid exposes message subject, recipient user ID, read state and update date. Recipient membership and message visibility are not established by the controller. |
| `Email/EmailMessageController.cs` | `091ee6cd84f04208ade73cf64eaa7e8318674436` | Standard CRUD, MultiViewIndex GET/POST, EmailMemberGetGrid, EmailAttachmentGetGrid | Three whole-table materializations detected. Grid exposes sender, subject, message body, send date, student flag and approval metadata. Recipient/attachment child grids accept message ID. Tenant/recipient authorization, approval state machine, sender impersonation protection, delivery and read receipts are not established. |
| `Email/EmailAttachmentController.cs` | `706d170bc12f71390c5a980248d1931731f92674` | Standard CRUD and MultiViewIndex GET/POST with file input | Whole-table attachment grid exposes message subject, file URL and deleted flag; upload helper used. Attachment ownership, content scanning, private download authorization and deletion/retention are not established. |
| `Class/AssignmentController.cs` | `2e24f42eb4cf79079db18ea7b339f7055fccc1ba` | Standard CRUD and MultiViewIndex GET/POST with file input | Whole-table assignment grid exposes title, class, subject, deadline, file, session and audit metadata; upload helper used. Student submission/marking workflow is not in this controller and must be separately mapped; class/subject/session consistency and file access are not established. |

### Cross-cutting findings and required modern acceptance

1. **Recipient authorization:** every email/message read, attachment download, mark-as-read and mutation must prove the authenticated recipient is an intended tenant member; message IDs must not grant access by themselves.
2. **Approval and delivery lifecycle:** define draft, pending approval, approved, scheduled, sent, failed, cancelled and retried states; define who can approve whose messages and protect sender/approver identities server-side.
3. **Private attachments:** use opaque storage keys, strict size/type/content validation, malware scanning where available, tenant/message ownership checks and authorized download endpoints. Do not expose physical paths or trust a client-provided file URL.
4. **Library circulation:** model individual copies/assets, not only aggregate book quantity, if circulation requires concurrent issues; enforce one active issue per copy, borrower limits, due dates, renewals, fines and audited corrections.
5. **Transport/hostel integrity:** enforce tenant ownership, vehicle/room capacity, member eligibility, effective dates, overlapping assignments and lifecycle changes atomically.
6. **Assignment lifecycle:** define publish/visibility, due date/time zone, eligible class/section/student roster, submission versioning, late policy, grading/feedback and teacher/student file permissions.
7. **Data minimization:** message body, recipient identity, student status and attachments are sensitive; use scoped DTOs and avoid generic whole-table grids.
8. **General API safety:** server-derived tenant and audit actor, allowlisted command DTOs, DB-side pagination, non-sensitive errors and audit events for privileged changes.

### Status

- Seven controller files and public action signatures/patterns inspected: **PASS (static review only)**.
- Complete email delivery, assignment submission and library/transport/hostel domain workflows: **OPEN**.
- Runtime behavior, build, DB integration, mail delivery and security tests: **NOT RUN**.
- No application code, database, branch, or production environment was changed by this audit batch.


## Action-level review batch — Identity administration, dashboard and notifications (2026-11-24)

**Evidence type:** static inspection of seven legacy MVC controllers. No build, database, browser, HTTP, authentication or runtime authorization test was performed.

| Controller | Source blob SHA | Actions / source observations |
|---|---|---|
| `BaseIdentity/RoleController.cs` | `06ded957a7c0dea3ad3b2418d75fd23202366a4c` | Standard role CRUD plus RoleUser, MenuPermission, User, Guardian, Student, Notice and Event child grids. Main role grid materializes all roles. Related grids filter by caller-supplied role ID. **UserGetGrid and GuardianGetGrid and StudentGetGrid explicitly serialize Password values**; user and student/guardian profile/contact data are also returned. No tenant boundary or resource authorization is visible in these actions. |
| `BaseIdentity/RoleUserController.cs` | `2feeed96772ef090c26412c2694e9a9de73cd2f0` | Role-user list and CRUD; full-table grid, direct ID lookup, entity binding and full-entity update. RoleId/UserId are supplied through editable fields. Membership uniqueness, protected role assignment and tenant-consistent user/role ownership are not established. |
| `BaseIdentity/MenuController.cs` | `d55c2883b32b06fab67a29da5930d423cec801e2` | Menu CRUD and MenuPermissionGetGrid. Menu grid materializes all menus; create/edit accepts a full Menu entity. Child permissions are filtered by supplied menu ID. Menu hierarchy validation, cycle prevention, tenant/platform ownership and privileged mutation policy are not established. |
| `BaseIdentity/MenuPermissionController.cs` | `028aad0a9a0912fd0643702bfcef6567516729e1` | Permission CRUD; grid materializes all permission rows and exposes role/user/menu plus CRUD flags. Create/edit accepts full entity and caller-supplied MenuId/RoleId/UserId. This is a security-critical authorization data write surface; no independent platform-admin/tenant-admin authorization is visible in these actions. |
| `Dashboard/HomeController.cs` | `cca0db7b2950fd6cd2d82c15a5848245fd4718b2` | Dashboard counts and sums query Roles, Users, Assignments, EmailMessages, Employees, Expenses, Documents, Guardians, HostelMembers, Incomes, LibraryMembers, News, Notices, Students, TransportMembers and Visitors; LineChart materializes matching users for a caller-supplied lastDay. No tenant predicate is visible in these aggregate queries. |
| `Notification/NotificationController.cs` | `0223903ffc702ad9a1be4827d0dea424802607e7` | Standard notification CRUD; grid materializes all notifications, direct ID lookup, full entity create/edit, and delete. The reviewed action signatures do not establish recipient ownership, tenant scope, delivery/read state transitions or notification authorization. |
| `Users/StudentController.cs` | `53303ee0b5e022e58b41e6d50f79f03f20830e97` | Standard student CRUD plus attendance, exam, promotion, library, transport, hostel, document and invoice child grids. Main grid materializes all students and serializes Password. Create/edit bind full Student entities and accept profile-image input; related grids accept caller-supplied student IDs. Class/section/guardian/session ownership and student/guardian self-service access are not established. |
| `Users/GuardianController.cs` | `decac138edf3b4985e0eb52bb31129e662c27d7c` | Standard guardian CRUD and StudentGetGrid. Main grid and child student grid serialize Password values; guardian/student personal data is returned. Full entity binding and profile-image input are used; child grid accepts caller-supplied GuardianId. Parent-child relationship authorization and tenant scope are not established. |

### Cross-cutting findings and required modern acceptance

1. **Credential exposure — critical design gap:** legacy role, student and guardian grids return password properties in JSON. The modern system must never serialize password hashes, password verifiers, reset tokens or credential material in list/detail DTOs. Treat any historical plaintext credential exposure as a security incident requiring credential reset/rotation policy if the legacy system is still in use; this static audit does not establish current deployment or exploitation.
2. **Role and permission authority:** distinguish platform roles from tenant roles. Only the Junction platform Super Admin may allocate tenant modules or change platform-level entitlements; tenant School Admin must not self-grant platform roles, permissions or modules. Define protected role catalog, assignment boundaries, separation of duties and audited break-glass access.
3. **Authorization is not navigation:** menus are presentation metadata only. Every endpoint and resource operation must enforce server-side policy/resource/tenant authorization independent of whether a menu item is visible. Permission edits must be privileged commands with immutable audit history and cache invalidation/versioning.
4. **Tenant-safe dashboards:** every count, sum, chart, notification and dashboard widget must apply tenant and role scope before aggregation; prevent cross-tenant totals and timing/data leakage. Date ranges and timezone semantics must be validated and bounded.
5. **Identity/profile separation:** separate authentication credentials from Student, Guardian and Employee domain profiles. Define account linking, multiple roles, guardian-to-child relationships, account lifecycle, invite/activation, recovery, MFA and session revocation.
6. **Notification ownership:** notifications must have explicit recipient, tenant, channel, delivery/read state and retention semantics. A notification ID alone must not authorize read, update or delete.
7. **Input and data safety:** replace entity binding with allowlisted command DTOs; derive actor/tenant and protected role fields server-side; validate related IDs against tenant ownership; paginate and project in the database; do not return raw exception details.
8. **Audit and privacy:** role/permission changes, identity linking, profile access, notification delivery and privileged dashboard exports require actor, tenant, timestamp, reason and before/after audit data with least-privilege access.

### Status

- Eight controller files and selected action/query/data-flow patterns inspected: **PASS (static review only)**.
- Full identity lifecycle, platform-vs-tenant authorization matrix, role catalogue and notification delivery workflow: **OPEN**.
- Credential exposure, tenant isolation, build, DB integration, browser/API and security tests: **NOT RUN**.
- No application code, database, branch, or production environment was changed by this audit batch.


## Action-level review batch — Accounts, employee profiles, documents, invoices and remaining support modules (2026-11-24)

**Evidence type:** static inspection of nine legacy MVC controllers. No build, file download/upload, database, browser, HTTP, authentication or runtime authorization test was performed.

| Controller | Source blob SHA | Actions / source observations |
|---|---|---|
| `BaseIdentity/AccountController.cs` | `5cb28b94f64cbd5be6f095a3393bebd2abf67568` | Login compares submitted password directly to `User.Password`; role claim is taken from the first RoleUser row. Registration accepts FormCollection values, assigns a fixed RoleId=1 and creates a RoleUser association; signout is an ActionResult with no visible HttpPost attribute. These confirm and extend the identity audit: credential hashing, registration authorization/validation, multi-role semantics and POST-only logout are required. |
| `BaseIdentity/LayoutController.cs` | `6d991f184b6eb05b4f07541b07081caa129bc004` | Five CSS/JS partial-content actions (header, footer, datatable, multi-view and dashboard assets). No data persistence actions identified. Confirm response content type, caching, CSP/integrity and asset versioning in the modern UI pipeline. |
| `Users/UserController.cs` | `ee571def3e792feeecdf8d220968718493c2a9fa` | Employee/user CRUD and child grids for role membership, permissions, classes, sections, subjects, routines, attendance, library, transport, hostel and documents. Grid filters by role name or a role threshold and materializes results; create/edit bind full User entity and upload profile/resume to shared `~/Uploads`. Teacher/employee child grids accept caller-supplied UserId. Salary grade/type, contact and employment details require field-level access and tenant-scoped relationships. |
| `FileManager/MyDocumentController.cs` | `1371a51f0119067f531fe5f107ea4fadeff9da1e` | Document CRUD; whole-table grid, direct ID lookup, user/student select lists, full entity binding and shared `~/Uploads` upload helper. Ownership is assignable through UserId/StudentId fields; no document owner/tenant authorization or download authorization is established by this controller. |
| `Accounting/InvoiceController.cs` | `0badc96ce49e8e65afb70a61ce7648cc4f9695f1` | Invoice CRUD; whole-table grid and full-entity updates; student and payment method are selected through editable IDs. No tenant scope, invoice numbering, immutable issued state, payment allocation, receipt, reversal or reconciliation lifecycle is established. |
| `Library/LibraryMemberController.cs` | `b93d7745d6e0dc041a080f0791101cae1c385462` | Library membership CRUD and issue/return child grid filtered by caller-supplied member ID. Whole-table grid and editable UserId/StudentId association. Member eligibility, tenant ownership, membership validity and link uniqueness require validation. |
| `Hostel/HostelController.cs` | `3ef3a274e6f18c5305b59e0134759dbb1782e67a` | Hostel CRUD and HostelRoomGetGrid filtered by caller-supplied hostel ID. Whole-table grid, direct ID lookup and full-entity updates. Hostel type ownership, room capacity and member assignment lifecycle are not established. |
| `Hostel/HostelTypeController.cs` | `bcd340438cd0f4cddefa8f390e62ba574c91a2bb` | Hostel type CRUD and HostelGetGrid filtered by supplied type ID. Whole-table grid and full-entity updates. Whether hostel types are reusable tenant templates or tenant-owned records must be specified; no tenant scope visible. |
| `Announcement/NewsController.cs` | `eb9a1861d321a85c7872d78c834348cb56ff5ccf` | News CRUD with image upload to shared `~/Uploads`; whole-table grid, direct ID lookup and full-entity binding. Audience, publication lifecycle, tenant visibility, image privacy and upload validation are not established. |

### Cross-cutting findings and required modern acceptance

1. **Authentication and registration:** use a vetted adaptive password hasher and constant-time verification through the identity framework; registration must use an explicit invitation/provisioning policy and must never assign privileged roles from client input. Support multiple roles only through a deliberate authorization model. Logout must be a state-changing POST with antiforgery protection in cookie-authenticated browser flows.
2. **Employee access:** separate Employee profile data from credentials and authorization. Restrict salary, contact, resume and personal fields by tenant, role and field-level policy; validate teacher/class/subject assignments within the same tenant.
3. **Document ownership and private storage:** documents and resumes must use opaque storage identifiers, private-by-default storage, server-side ownership checks on every read/write/download, content/size validation and malware scanning where available. Client-submitted UserId/StudentId or a hidden filename must not establish ownership.
4. **Invoice lifecycle:** define draft/issued/part-paid/paid/void/reversed states, unique tenant invoice numbers, currency/precision, payment allocations, receipt generation, corrections, audit trail and reconciliation. Student fee invoices/collections remain distinct from Junction SaaS subscription invoices.
5. **Library and hostel membership:** enforce one valid member identity, tenant ownership, effective dates, eligibility and no conflicting active assignments; validate all linked records before write.
6. **News and static assets:** define tenant audience and draft/published/archived states. Validate image content and storage policy; do not serve private uploads as unrestricted static files. Static UI assets need versioning and secure response headers.
7. **General persistence controls:** replace full-entity binding with allowlisted DTOs, derive tenant and audit actor server-side, paginate in SQL, prevent destructive deletion of referenced academic/financial history and return non-sensitive errors.

### Status

- Nine controller files and selected action/query/data-flow patterns inspected: **PASS (static review only)**.
- Complete authentication lifecycle, employee permissions, document access, invoice/payment and membership workflows: **OPEN**.
- Runtime behavior, build, DB integration, file security, authentication and tenant-isolation tests: **NOT RUN**.
- No application code, database, branch, or production environment was changed by this audit batch.


## Action-level review batch — Academic structure, scheduling, curriculum, sessions and configuration (2026-11-24)

**Evidence type:** static inspection of ten legacy MVC controllers. No build, database, browser, HTTP, upload/download or runtime authorization test was performed.

| Controller | Source blob SHA | Actions / source observations |
|---|---|---|
| `Class/ClassesController.cs` | `510f427e420761e95d5f6e99e728062a38749c5b` | Class CRUD and child grids for sections, subjects, syllabus, routines, students, assignments, exams and promotions. Whole-table class grid; child grids accept caller-supplied class ID. Student child grid serializes Password. Teacher dropdown filters by hard-coded RoleId=3. No tenant scope or linked-record consistency is established. |
| `Class/SectionController.cs` | `8a4a86ed59f8adef070d4a41beec647ca036b3d8` | Section CRUD and child grids for routines, students, exam marks and promotions. Whole-table grid; child grids accept section ID. Student child grid serializes Password. Create/edit dropdowns expose all classes and users, without visible tenant/teacher eligibility filtering. |
| `Class/SubjectController.cs` | `e7882a2a53caeb4571419a4a81d5cdce08f74977` | Subject CRUD and child grids for syllabus, routines, assignments, exams and exam attendance/marks. Whole-table grid; child grids accept subject ID. Class, subject type and teacher are client-selectable; teacher/class/subject ownership and session consistency are not established. |
| `Class/ClassRoutineController.cs` | `a9feceed1048328d071a2567ced6fd4f4b000024` | Routine CRUD; whole-table grid and editable ClassId, SectionId, SubjectId, TeacherId and DayId. No schedule overlap, teacher/room availability, class-section-subject consistency or tenant ownership checks are evident in reviewed actions. |
| `Class/SyllabusController.cs` | `ea0b93c197c87fa695d5677da7a1bdf789f7daad` | Syllabus CRUD with file upload to shared `~/Uploads`; whole-table grid and editable class/subject/session references. No private file access, upload validation or class-subject-session consistency is established. |
| `Class/AssignmentController.cs` | `2e24f42eb4cf79079db18ea7b339f7055fccc1ba` | Assignment CRUD with shared upload path; whole-table grid and editable class/subject/session references. No student submission/teacher grading endpoints were found in this controller; lifecycle remains open for wider route/model inventory. |
| `Exam/CertificateTypeController.cs` | `e53c86f4b546671a5b5ea9797a9c78dcc433121b` | Certificate template CRUD with background image upload to shared `~/Uploads`; whole-table grid and full entity updates. Template ownership, file validation, render safety and issued-certificate immutability are not established. |
| `Masters/SessionYearController.cs` | `dd3695c36baa405112da161c65df6acaeedbaec7` | Session/year CRUD and child grids for app settings, syllabus, assignments, exam terms, promotions and income. Whole-table session grid; child grids accept caller-supplied session ID. Active-session uniqueness, date overlap, closed-session protection, promotion consistency and financial period locking are not established. |
| `Setting/SettingController.cs` | `9b1671823126f8b9dfec3ec1fb8d8b42500368ad` | Generic settings CRUD; whole-table grid and full entity create/edit. Key/value sensitivity, tenant vs platform scope, secret handling, validation and change audit are not established. |
| `Setting/AppSettingController.cs` | `79f02dff750b4621ecc8c408de586bdceb7fb3c8` | App settings CRUD with logo upload; whole-table grid and editable language/session references. Logo uses shared `~/Uploads`; branding/settings tenant scope, active-session semantics and upload validation are not established. |

### Cross-cutting findings and required modern acceptance

1. **Credential minimization:** class and section student child grids also serialize Student.Password. This expands the previously identified credential exposure beyond the Student/Guardian/Role controllers. No modern list, nested grid, export or API DTO may include password hashes/verifiers or authentication secrets.
2. **Academic hierarchy integrity:** tenant-owned Class, Section, Subject, Teacher, Session, Assignment, Syllabus and Exam relationships must be validated together on every command. A valid ID in isolation is not proof that the related record belongs to the same tenant, academic year or class.
3. **Timetable correctness:** enforce no conflicting class/section, teacher and room slots; define period duration, timezone, effective dates and substitutions. Conflict checks must be transactional to prevent concurrent duplicate scheduling.
4. **Session lifecycle:** define draft/current/closing/closed/archived sessions, a single active session policy per tenant, promotion and carry-forward rules, financial period lock, and correction/reopen authority with audit.
5. **Assignment lifecycle:** specify publication, target roster, deadline/timezone, submission attempts, late rules, private student uploads, grading/feedback, moderation and retention. A CRUD-only assignment entity does not demonstrate a complete assignment workflow.
6. **Private files:** syllabus, assignment, certificate background and app logo uploads need explicit allowed types, byte limits, content inspection, opaque storage keys, malware scanning where available and authorized read/download. Never trust the posted filename or hidden image field as ownership evidence.
7. **Configuration separation:** distinguish platform configuration, tenant settings, academic-year settings and secrets. Secret values must not be returned in generic grids or logs; changes require least privilege, validation, versioning and audit.
8. **Stable identifiers and role policy:** replace hard-coded numeric role checks (e.g. RoleId=3) with stable permission/policy identifiers and tenant-aware staff eligibility checks.
9. **Query safety:** replace unbounded whole-table grids and in-memory materialization with scoped, projected, paginated database queries; ensure exports and child grids use identical authorization predicates.

### Status

- Ten controller files and selected action/query/data-flow patterns inspected: **PASS (static review only)**.
- Complete timetable, academic session, assignment submission, certificate issuance, configuration ownership and academic relationship rules: **OPEN**.
- Credential exposure remediation, build, runtime, database, upload and tenant-isolation tests: **NOT RUN**.
- No application code, database, branch, or production environment was changed by this audit batch.


## Action-level review batch — Reference masters and HR/finance lookup controllers (2026-11-24)

**Evidence type:** static inspection of ten legacy MVC controllers. No build, database, browser, HTTP or runtime authorization test was performed.

| Controller | Source blob SHA | Actions / source observations |
|---|---|---|
| `Masters/DesignationController.cs` | `6b96383aabd46ad984c04319280831598d2aca02` | Designation CRUD and UserGetGrid; employee child grid serializes Password. Whole-table master grid and caller-supplied designation ID filter. |
| `Masters/GenderController.cs` | `4be7bfae79686146d30efe0e33791e3b666bddbc` | Gender CRUD; UserGetGrid and StudentGetGrid both serialize Password. Whole-table master grid and caller-supplied gender ID filters. |
| `Masters/GuardianRelationController.cs` | `0ce081207b0dc1547abf10e283432bbea90fbe0b` | Guardian relation CRUD and GuardianGetGrid; guardian child grid serializes Password. Whole-table master grid and caller-supplied relation ID filter. |
| `Masters/LanguageController.cs` | `cfe17aca6a0d64c480054fcca52596bc4f5c5616` | Language CRUD and AppSettingGetGrid filtered by caller-supplied language ID. No tenant scope is evident. |
| `Masters/MDayController.cs` | `024da53409ecfe91a928e51a0e8f597649782c3b` | Day-of-week CRUD and ClassRoutineGetGrid filtered by caller-supplied day ID. Calendar semantics and tenant-owned routine scope are not established. |
| `Masters/PaymentMethodController.cs` | `f57d06dcf85ec326045a020c429e03434c0d7407` | Payment method CRUD plus salary, income, expense and invoice child grids. The child grids materialize financial records by caller-supplied PaymentMethodId; no tenant or financial-role scoping is visible. |
| `Masters/SalaryGradeController.cs` | `ef311199ce77e59ae45018f374e593ffbf92e945` | Salary grade CRUD; UserGetGrid serializes Password and salary payment grid exposes payroll records. Salary grade membership and payroll visibility require strict tenant/field-level authorization. |
| `Masters/SalaryTypeController.cs` | `84f51f7e5eb01192d776a30cd5037744ec9545f1` | Salary type CRUD; UserGetGrid serializes Password. Employee/payroll classification and access policy are not established. |
| `Masters/SubjectTypeController.cs` | `6bb9506b8f70aec569bac30672e5a849a2af225b` | Subject type CRUD and SubjectGetGrid filtered by caller-supplied subject type ID. Subject ownership and tenant scope are not established. |
| `Masters/ExamGradeController.cs` | `ebe6b3bc28361fa05738040348d298cb85544c16` | Exam grade CRUD and ExamMarkGetGrid filtered by caller-supplied grade ID. Grade-band overlap, grading scale versioning and published-result immutability are not established. |

### Cross-cutting findings and required modern acceptance

1. **Credential exposure is widespread:** User/Student/Guardian child grids in Designation, Gender, GuardianRelation, SalaryGrade and SalaryType controllers also serialize Password values. This is further static evidence that credential leakage is systemic across legacy grid projections, not isolated to one controller. Modern response DTOs, nested resources, exports and logs must categorically exclude credential material.
2. **Reference data ownership:** explicitly classify each lookup as platform-global immutable catalog, tenant-customizable catalog or tenant-owned record. Never allow a tenant to mutate a platform catalog or use another tenant's IDs.
3. **Financial/payroll privacy:** payment method child grids expose invoice, income, expense and salary payment rows. Enforce tenant scope, job-role authorization and field-level restrictions; salary and payroll data must not be visible to ordinary staff or students/guardians.
4. **Reference integrity and lifecycle:** prevent deletion or unsafe mutation of lookup values referenced by historical transactions, grades, employees or published results. Prefer deactivation/versioning over destructive deletion.
5. **Grading rules:** define grade scale ownership, score boundaries, inclusive/exclusive thresholds, decimal precision, effective academic session, moderation and recalculation policy. Published grades/results need controlled correction and audit.
6. **Query controls:** all master and child grids need bounded pagination, server-side projection, tenant-scoped filters and authorization applied before count/aggregation. Caller-supplied parent IDs must be revalidated against the authenticated tenant and parent-child relationship.
7. **Baseline CRUD pattern:** these controllers repeat whole-table materialization, direct Find and full-entity binding. Modern implementation must use command DTOs, validation, concurrency handling, audit events and domain-level invariants.

### Status

- Ten reference/master controller files and selected action/query/data-flow patterns inspected: **PASS (static review only)**.
- Platform-vs-tenant catalog ownership, payroll visibility, grading policy and reference-data lifecycle: **OPEN**.
- Credential exposure remediation, build, runtime, database and authorization tests: **NOT RUN**.
- No application code, database, branch, or production environment was changed by this audit batch.


## View-to-controller caller trace — identity, academic, finance and document grids (2026-11-24)

This is a focused static caller trace on `work/legacy-mysql-local-setup`, not a complete review of all 380 Razor views. Exact view/controller source revisions were fetched from the working branch.

| View | Data endpoint / caller contract | Evidence and status |
|---|---|---|
| `Views/User/Index.cshtml` | `GET /User/GetGrid/Admin` | View supplies literal route value `Admin`; `UserController.GetGrid(string Id="")` interprets it as `RoleName == Id`. With no Id, controller instead filters `RoleId > 4`. This is a legacy role-name filter, not an authorization boundary. Grid header has 29 columns; projection currently emits 29 string values. Static shape appears aligned in this file only. |
| `Views/Student/Index.cshtml` | `GET /Student/GetGrid` | View explicitly labels a Password column; controller projection includes `Convert.ToString(c.Password)`. DataTables offers copy, Excel, CSV, PDF and print exports. Credential exposure is directly evidenced in the response/UI/export path. |
| `Views/Guardian/Index.cshtml` | `GET /Guardian/GetGrid` | View explicitly labels a Password column; controller projection includes `Convert.ToString(c.Password)`. DataTables export controls are enabled. Credential exposure is directly evidenced in the response/UI/export path. |
| `Views/Role/Index.cshtml` | `GET /Role/GetGrid` | Role administration grid has copy/Excel/CSV/PDF/print exports. Its controller's related Student/Guardian/User child-grid projections were separately found to include Password; inspect the parent/child view wiring and response DTOs as one authorization boundary. |
| `Views/Invoice/Index.cshtml` | `GET /Invoice/GetGrid` | Invoice list uses DataTables exports and action links for Full Edit, Quick Edit, Details and Delete. The invoice controller exposes corresponding MVC actions; static review does not establish actor authorization, tenant scoping, or whether the UI route is reachable under all roles. |
| `Views/MyDocument/Index.cshtml` | `GET /MyDocument/GetGrid` | Document list exposes standard DataTables exports and CRUD action links. Owner-scoping and private download authorization remain unverified; do not treat view visibility as access control. |
| `Views/Assignment/Index.cshtml` | `GET /Assignment/GetGrid` | Assignment list displays uploaded file metadata and enables exports. File access must be separately authorized; a visible filename/path is not proof of safe download handling. |
| `Views/EmailMessage/Index.cshtml` | `GET /EmailMessage/GetGrid` | List renders message subject/body-related fields and approval metadata in the grid; exports are enabled. Recipient-level and message-level visibility remain open. |
| `Views/Shared/_Layout.cshtml` | Shared navigation and sign-out | Sign-out remains a GET anchor to `/Account/signout`; stored footer is rendered through `Html.Raw`. These are static source observations; exploitability and deployed configuration are not tested. |

### Caller-trace findings

1. **Credential data reaches browser-facing grids:** Student and Guardian view headers request Password, and their controller JSON projections serialize the stored Password property. The export buttons make the same grid data available to browser-side export operations. This is a confirmed source-level data disclosure path; whether stored values are plaintext or hashed does not make credential material appropriate for a list DTO.
2. **UI actions are not authorization:** the repeated DataTables action menus construct direct URLs for Edit, Details and Delete. They are navigation affordances only. Every endpoint must independently enforce actor, tenant, module and resource authorization; GET Delete links in the UI do not prove the server accepts deletion on GET, because the controllers also expose POST confirmation actions.
3. **Legacy role filter is caller-controlled:** `/User/GetGrid/Admin` maps to a role-name filter in the query. A route parameter supplied by the browser must never select an authorization scope or grant access. Server-side authorization must derive allowed roles/resources from trusted identity and tenant context.
4. **Exports are a second output surface:** DataTables copy/Excel/CSV/PDF/print controls appear across sampled sensitive grids. Modern export endpoints must reapply the same authorization, tenant filters, field allowlists, row limits and audit policy as the interactive grid.
5. **File links and metadata need distinct treatment:** User profile/resume and assignment/document paths are rendered from `/Uploads/` in sampled views or exposed as metadata. Modern files must be private by default, with opaque identifiers, ownership checks, malware/content validation and authorized download endpoints; never rely on unguessable URLs or hidden fields.
6. **View coverage remains partial:** the Account/Login view path tested in this pass was not present at `Views/Account/Login.cshtml`; login view discovery must use actual route/view resolution rather than assuming conventional folder names. This absence alone does not prove the login page is missing.

### Trace evidence (working-branch blob SHAs)

- `Views/User/Index.cshtml`: `3f4c05c03c46f605691c53cd8372db911555f785`
- `Views/Student/Index.cshtml`: `d1af0b1e87077f095657fa4329e0b36a7f9edaab`
- `Views/Guardian/Index.cshtml`: `90858c48d8bee87064d1fa8b6435940169826cd7`
- `Views/Role/Index.cshtml`: `13a44ec93599e40c1bef2d755619ef26d83cefc5`
- `Views/Invoice/Index.cshtml`: `21f82c43b8d6487a7e0d31cf54accba554d4df03`
- `Views/MyDocument/Index.cshtml`: `d9618714aeb4e73d5f87dbf422ef0a20e88a0af4`
- `Views/Assignment/Index.cshtml`: `8f105fa6a7b3ae7b41643549c8df0b4a6878f7f7`
- `Views/EmailMessage/Index.cshtml`: `615d563b604d02e34f1ea9865e347ee91f0da6fb`
- `Views/Shared/_Layout.cshtml`: `1a9b985ae9e40f10889938f0ccf1be1341e457d2`
- `Controllers/Users/StudentController.cs`: `53303ee0b5e022e58b41e6d50f79f03f20830e97`
- `Controllers/Users/GuardianController.cs`: `decac138edf3b4985e0eb52bb31129e662c27d7c`
- `Controllers/Users/UserController.cs`: `ee571def3e792feeecdf8d220968718493c2a9fa`
- `Controllers/Accounting/InvoiceController.cs`: `0badc96ce49e8e65afb70a61ce7648cc4f9695f1`

### Status

- Eight representative grid views and three matching controller contracts inspected: **PASS (focused static caller trace only)**.
- Student/Guardian credential projection and browser-grid exposure: **CONFIRMED SOURCE FINDING — remediation required in the modern DTO/API design**.
- Role/action/tenant/resource authorization, export authorization, file download ownership, and full 380-view mapping: **OPEN**.
- Build, browser, runtime, API, database and negative authorization tests: **NOT RUN**.
- No application code or database was changed; this commit updates audit documentation only.


## Expanded view trace — student/guardian profiles and academic workflows (2026-11-24)

A second focused view batch traced 13 additional Razor views plus shared layout. This remains static source inspection; no browser or runtime execution.

| View | Caller / form contract | Verified source observations |
|---|---|---|
| `Views/Student/Index.cshtml` | `GET /Student/GetGrid` | Password header, DataTables copy/Excel/CSV/PDF/print exports, and profile image URL assembled under `/Uploads/`. |
| `Views/Student/Create.cshtml` | multipart `POST /Student/Create` | Anti-forgery token present; form binds Password and ProfilePicture file input. |
| `Views/Student/Edit.cshtml` | multipart `POST /Student/Edit` | Anti-forgery token present; form binds Password, ProfilePicture and hidden `HideImage1` containing the existing profile image value. |
| `Views/Student/Details.cshtml` | `GET /Student/Details/{id}` | Details view renders `Model.Password` and profile image from `/Uploads/`. |
| `Views/Student/MultiViewIndex.cshtml` | multipart `POST /Student/MultiViewIndex`; child grids | Anti-forgery token present; Password and ProfilePicture are editable; hidden existing-image value is posted. The same page exposes child grids for attendance, exam attendance, marks, promotion, library membership, transport membership, hostel membership, documents and invoices. Child-grid URLs pass `ViewBag.IsWorking` as a route value to Student controller methods. |
| `Views/Guardian/Index.cshtml` | `GET /Guardian/GetGrid` | Password header and DataTables export controls. |
| `Views/Guardian/Create.cshtml` | multipart `POST /Guardian/Create` | Anti-forgery token present; Password editor and ProfilePicture file input. |
| `Views/Guardian/Edit.cshtml` | multipart `POST /Guardian/Edit` | Anti-forgery token present; Password editor, ProfilePicture file input and hidden existing-image value. |
| `Views/Guardian/Details.cshtml` | `GET /Guardian/Details/{id}` | Details view renders `Model.Password` and profile image from `/Uploads/`. |
| `Views/Guardian/MultiViewIndex.cshtml` | multipart `POST /Guardian/MultiViewIndex`; child student grid | Anti-forgery token present; Password editor and profile upload. Embedded student grid calls `/Guardian/StudentGetGrid/{ViewBag.IsWorking}`; its header explicitly includes Password. |
| `Views/StudentAttendance/Index.cshtml` | `GET /StudentAttendance/GetGrid` | DataTables export controls and Edit/Details/Delete action URLs. |
| `Views/StudentAttendance/Create.cshtml` | multipart `POST /StudentAttendance/Create` | Anti-forgery token present. |
| `Views/StudentAttendance/Edit.cshtml` | multipart `POST /StudentAttendance/Edit` | Anti-forgery token present. |
| `Views/ExamMark/Index.cshtml` | `GET /ExamMark/GetGrid` | DataTables export controls and Edit/Details/Delete action URLs. |
| `Views/ExamSchedule/Index.cshtml` | `GET /ExamSchedule/GetGrid` | DataTables export controls and Edit/Details/Delete action URLs. |
| `Views/Classes/Index.cshtml` | `GET /Classes/GetGrid` | DataTables export controls and CRUD action URLs. |
| `Views/Section/Index.cshtml` | `GET /Section/GetGrid` | DataTables export controls and CRUD action URLs. |
| `Views/ClassRoutine/Index.cshtml` | `GET /ClassRoutine/GetGrid` | DataTables export controls and CRUD action URLs. |
| `Views/TransportMember/Index.cshtml` | `GET /TransportMember/GetGrid` | DataTables export controls and CRUD action URLs. |
| `Views/LibraryIssueAndReturn/Index.cshtml` | `GET /LibraryIssueAndReturn/GetGrid` | DataTables export controls and CRUD action URLs. |
| `Views/Shared/_Layout.cshtml` | Shared shell | SchoolName and Footer rendered using `Html.Raw`; logo served from `/Uploads/`; sign-out is a GET anchor to `/Account/signout`. |

### Additional confirmed risks and design requirements

1. **Credential exposure is broader than grid JSON:** Student and Guardian detail views render the model Password property directly. Their Create/Edit/MultiView forms also expose a Password editor. This confirms that the legacy UI treats credential material as ordinary profile data in multiple paths. Modern identity credentials must be separated from profile DTOs and never returned or rendered by profile, detail, export or nested-grid endpoints.
2. **Guardian-to-student nested grid exposes credentials:** Guardian MultiView page declares a Password column for linked students and calls a parent-keyed child grid endpoint. The controller projection was separately observed to serialize `Student.Password`. Modern nested resources must verify both the guardian relationship and tenant boundary server-side, and return only explicitly allowlisted student fields.
3. **Hidden image fields are untrusted input:** Student/Guardian edit forms submit the existing image name in `HideImage1`. Hidden fields are client-controlled and cannot be treated as trusted file ownership or path references. Modern file references must be opaque IDs resolved through authorization checks.
4. **Shared uploads are directly web-addressable in views:** Student/Guardian profile images and tenant logo are rendered from `/Uploads/`. This confirms the UI assumes a public static upload path. Modern private student/guardian documents and sensitive files must be served via authenticated authorization-aware endpoints; public branding assets need an explicit separate visibility policy.
5. **Raw HTML rendering requires content provenance:** the shared layout emits configurable SchoolName and Footer through `Html.Raw`. Static source alone does not prove stored content is attacker-controlled or exploitable. Modern settings must distinguish plain text from sanitized rich content, enforce privileged editing and apply a vetted sanitizer/CSP policy where HTML is intentionally supported.
6. **Anti-forgery coverage is visible in sampled write forms:** sampled Student/Guardian/StudentAttendance/ExamMark forms include `@Html.AntiForgeryToken()`. This is positive view-level evidence only; it does not establish that every POST action validates tokens, that AJAX flows transmit tokens, or that authorization and input validation are correct.
7. **Student MultiView is a high-value workflow hub:** one view composes nine separate child-resource grids under a student record. Each child endpoint must authorize the student parent and the child resource independently, prevent cross-tenant ID substitution, and apply domain-specific rules (attendance corrections, exam result locking, membership lifecycle, document ownership and invoice integrity).

### Additional source revisions inspected

- `Views/Student/Index.cshtml`: `d1af0b1e87077f095657fa4329e0b36a7f9edaab`
- `Views/Student/Create.cshtml`: `5436943586410f8a9db77c665b8a243944e43b7a`
- `Views/Student/Edit.cshtml`: `38501dc91ed496c0ca9bddfcf43ac2eddc95d16a`
- `Views/Student/Details.cshtml`: `9ff1cdf70d2467e4bb597b756d06198c0f2d7bcd`
- `Views/Student/MultiViewIndex.cshtml`: `4aa463f01886d0b664183a4c18f9b6334ac655dc`
- `Views/Guardian/Create.cshtml`: `e7293c4a1cbd597f871b58d9d7d3e3a3380a7a25`
- `Views/Guardian/Edit.cshtml`: `b938a026fc1e725d44d247423b44d5e84f49e0b6`
- `Views/Guardian/Details.cshtml`: `d4838e11683b245be79bdf5bc9feb0f7d9c0f8bc`
- `Views/Guardian/MultiViewIndex.cshtml`: `ed4be3f15e9bfa3edf50edd50f26aacc634295b7`
- `Views/StudentAttendance/Index.cshtml`: `0da15b2ce9ff83c63226cb74cbd15d06db94f62a`
- `Views/StudentAttendance/Create.cshtml`: `c49854a38bb6934db48a09a73824aa7275efc004`
- `Views/StudentAttendance/Edit.cshtml`: `5bac9682abeeefc2e5cb335fc5364ae09968ba24`
- `Views/ExamMark/Index.cshtml`: `ba88c6cd94cece4c911565a5be4773ac6f6ee3a4`
- `Views/ExamSchedule/Index.cshtml`: `8245148108d410d31be6c21bc8b37006696dcdb2`
- `Views/Classes/Index.cshtml`: `1600168e751aafd6b8502af5d6e06a1a67203b3a`
- `Views/Section/Index.cshtml`: `5a2b5140dc5edaa65ae0f9bba99eeca9f2478f30`
- `Views/ClassRoutine/Index.cshtml`: `d152e5aeacda5c63c7290b2ed9b18e1e98d8a8ca`
- `Views/TransportMember/Index.cshtml`: `ea59039e119a967887e597c928b94e3a9c482da1`
- `Views/LibraryIssueAndReturn/Index.cshtml`: `8e933ecc669e966ca3eb837f7ab25354899319be`
- `Views/Shared/_Layout.cshtml`: `1a9b985ae9e40f10889938f0ccf1be1341e457d2`

### Status

- 20 additional view artifacts inspected in this batch (including shared layout and nested student/guardian workflows): **PASS (static inspection only)**.
- Password rendering/editing in Student/Guardian list, detail and form views: **CONFIRMED SOURCE FINDING**.
- Guardian-to-student child-grid credential exposure and parent/tenant authorization: **CONFIRMED SOURCE FINDING / MODERN ACCEPTANCE REQUIRED**.
- Full view inventory, complete controller action × view × role × tenant trace and file download authorization: **OPEN**.
- Build, browser, runtime, database and negative authorization tests: **NOT RUN**.
- Documentation-only change; no application code or database modified.


## Student/guardian nested endpoint and deletion-method verification (2026-11-24)

Follow-up inspection of controller action bodies clarifies several UI-level observations:

- Student child-grid actions filter directly on the supplied `id` for StudentAttendance, ExamAttendance, ExamMark, Promotion, LibraryMember, TransportMember, HostelMember, MyDocument and Invoice, then materialize with `ToArray()`. The methods do not visibly first resolve the student under a trusted tenant/guardian scope. No pagination is present in these reviewed methods.
- Guardian `StudentGetGrid(int id = 0)` filters `Students` by supplied `GuardianId`, materializes all matches, and serializes the linked student's Password, ProfilePicture, email, contact/address and academic fields. The corresponding Guardian MultiView view declares a Password column. This is a direct source-level parent-keyed child-grid data exposure.
- Student and Guardian Delete actions use GET to load a confirmation view; the actual deletion method is decorated `[HttpPost, ActionName("Delete")]` and `[ValidateAntiForgeryToken]`. Therefore the sampled code does **not** establish that GET performs deletion. However, the POST action looks up by raw ID and calls Remove/SaveChanges without a visible tenant/relationship authorization check; exception details are returned in response content. Authorization and safe error handling remain required.
- Student/Guardian sampled Create/Edit POST methods also carry anti-forgery attributes, but anti-forgery does not replace authorization, over-post protection, credential lifecycle controls or server-side file ownership validation.

Required modern acceptance: resolve the parent resource inside the authenticated tenant/authorized guardian scope before any child query; enforce child ownership and tenant filters in the query itself; paginate and project explicit safe DTOs; prohibit credential fields; use audited soft-delete/deactivation or domain-safe deletion rules; return generic errors with correlation IDs rather than exception details.

Evidence:
- `StudentController.cs` blob `53303ee0b5e022e58b41e6d50f79f03f20830e97`, actions `StudentAttendanceGetGrid` through `InvoiceGetGrid` and `DeleteConfirmed`.
- `GuardianController.cs` blob `decac138edf3b4985e0eb52bb31129e662c27d7c`, `StudentGetGrid` and `DeleteConfirmed`.
- `Views/Guardian/MultiViewIndex.cshtml` blob `ed4be3f15e9bfa3edf50edd50f26aacc634295b7`.

Status: source-level parent-keyed query and credential exposure findings **CONFIRMED**; no runtime exploitability or cross-tenant access test has been run. Build, browser, database and authorization tests remain **NOT RUN**.


## Finance, messaging, notification and permission UI-to-controller trace (2026-11-24)

This batch traced four list/create view pairs to their controller actions. Findings below are static source observations, not proof of a deployed exploit.

### Invoice workflow
- `Views/Invoice/Index.cshtml` blob `21f82c43b8d6487a7e0d31cf54accba554d4df03` exposes a DataTables grid populated by `GET /Invoice/GetGrid`, with copy/Excel/CSV/PDF/print exports and CRUD action links.
- `Views/Invoice/Create.cshtml` blob `0eec53878d04780cac536a6dcfa0fa411d9f7976` exposes editable FromSchool, ToStudentId, Dated, PaymentMethodId, SubTotal, Discount, PaymentStatus, DueAmount, Total and FeesHead fields. AddedBy/DateAdded/ModifiedBy/DateModified are posted as hidden client fields. Anti-forgery token is present.
- `InvoiceController.cs` blob `0badc96ce49e8e65afb70a61ce7648cc4f9695f1`: GetGrid materializes all invoices with `ToArray()`; Create accepts a bound Invoice entity; Edit marks the posted entity entirely Modified; DeleteConfirmed removes by raw ID. The reviewed actions do not visibly scope records to a tenant or verify the selected student/payment method belongs to the same tenant. Exceptions are returned in response content.
- Modern acceptance: server-derived tenant/audit fields, student ownership validation, explicit input DTOs, server-calculated totals and balances, immutable posted financial records with reversal/void lifecycle, transaction/reconciliation rules, pagination, and resource authorization.

### Email/message workflow
- `Views/EmailMessage/Index.cshtml` blob `615d563b604d02e34f1ea9865e347ee91f0da6fb` exposes message list/export and CRUD links.
- `Views/EmailMessage/Create.cshtml` blob `6ee60864bae2220d71e364e580ec8abe59c16308` posts FromUserId, DateSend, IsApproved, ApprovedBy and ApprovedDate (several as hidden or directly editable values), plus Subject and rich-text MailText. Anti-forgery token is present.
- `EmailMessageController.cs` blob `091ee6cd84f04208ade73cf64eaa7e8318674436`: GetGrid serializes message body and approval metadata for all rows after whole-table materialization; Create accepts the full entity; Edit marks the posted entity Modified. No visible tenant, sender-ownership, approver-authority or recipient-scope enforcement in the reviewed actions. The controller's message grid does not show recipient ownership controls; separate recipient/attachment controllers were audited earlier.
- Modern acceptance: server-derived sender and approval identity, distinct compose/approve/send permissions, explicit recipient membership checks, audience/tenant scoping, safe rich-text sanitization, delivery state/audit trail, and private attachment authorization.

### Notification workflow
- `Views/Notification/Index.cshtml` blob `67097b39f954c7ea82b83ae3069b31f02b891e40` lists and exports notification details, process URL, read state and target user/role.
- `Views/Notification/Create.cshtml` blob `a74a942e79bb4a9b555fd538ecf0f5b77777956a` allows direct editing of TableName, TableId, Details, ProcessToUrl, IsRead, ToUserId and ToRoleId; AddedBy/ModifiedBy/timestamps are hidden client fields. Anti-forgery token is present.
- `NotificationController.cs` blob `0223903ffc702ad9a1be4827d0dea424802607e7`: GetGrid materializes all notifications and returns their details and target identifiers; Create/Edit bind full entities; Edit marks the posted entity Modified. No visible recipient ownership or tenant filtering in the reviewed actions.
- Modern acceptance: notification creation from trusted domain events, immutable recipient identity, tenant-scoped inbox queries, recipient-only read state mutation, safe internal route identifiers rather than arbitrary client URLs, and retention/audit rules.

### Role/menu permission workflow
- `Views/MenuPermission/Index.cshtml` blob `7230e00b0edb609a9a25dbdd3d1394cc02c3652d` exposes Menu, Role, User and CRUD permission flags in an exportable DataTables grid.
- `Views/MenuPermission/Create.cshtml` blob `d28d4fd4c44180094a823389a6c74aaef7671835` lets the form submit MenuId, RoleId, UserId, SortOrder and IsCreate/Read/Update/Delete. Anti-forgery token is present.
- `MenuPermissionController.cs` blob `028aad0a9a0912fd0643702bfcef6567516729e1` was reviewed for the standard direct-ID/full-entity CRUD pattern; the sampled source does not establish a separate policy/permission administration boundary or tenant-aware role/user relationship checks. Menu permissions remain a legacy UI concern and cannot be treated as the modern authorization enforcement layer.
- Modern acceptance: policy-based server-side authorization independent of navigation visibility; platform-vs-tenant role authority; prohibit tenant admins from assigning platform privileges; validate role/user/menu relationships in the same tenant; audit permission changes; deny by default.

### Cross-cutting form observation
All four sampled Create forms include `@Html.AntiForgeryToken()`. This is positive evidence for those four forms only. It does not establish coverage of every write endpoint or AJAX request, and it does not mitigate over-posting, missing authorization, tenant ID substitution, or client-controlled audit/approval fields.

### Status and limits
- Four list/create view pairs and their principal controller write/list actions inspected: **PASS (static trace only)**.
- Whole-table exports/materialization, client-controlled financial/audit/approval/notification fields, full-entity binding and missing visible tenant/resource checks in sampled methods: **CONFIRMED SOURCE FINDINGS**.
- Full action inventory, edit/delete view trace, message recipient/attachment lifecycle, and permission boundary remain **OPEN**.
- Build, runtime, browser, database, integration and negative authorization tests: **NOT RUN**.
- Documentation-only change; no application code or database modified.


## Finance, messaging, notification and permission detail/edit/delete view trace (2026-11-24)

Follow-up inspection completed the corresponding detail/edit/delete view set for the four workflows in the previous batch.

### Invoice
- `Views/Invoice/Edit.cshtml` blob `06e8da2f947d4c5ef49f15ac344737937ade2e0e` repeats the editable student, payment method, subtotal, discount, payment status, due, total and fee-head fields. AddedBy/DateAdded/ModifiedBy/DateModified are again posted as hidden values; anti-forgery token is present.
- `Views/Invoice/Details.cshtml` blob `c60e60c71425ce3267221d355f7907e3b01d81d1` renders invoice financial and audit fields, with an Edit action.
- `Views/Invoice/Delete.cshtml` blob `e478cf31a25c6e8f129a2c8bb9259ec94405ec22` is a confirmation view and submits a POST form with anti-forgery token. The controller's DeleteConfirmed action was previously inspected as raw-ID lookup followed by physical Remove/SaveChanges; no visible tenant/resource authorization or posted-state/settlement guard was found in that action.
- Requirement: financial documents should not be physically deleted once posted/settled; require explicit lifecycle, reversal/void, audit and permission rules.

### Email message
- `Views/EmailMessage/Edit.cshtml` blob `a6acae372d3879fbc5cbcd07197a257be57713e2` allows Subject, rich-text MailText, IsForStudent and IsApproved to be edited. FromUserId, DateSend, ApprovedBy and ApprovedDate are supplied through hidden fields; anti-forgery token is present.
- `Views/EmailMessage/Details.cshtml` blob `16cfeb58ee96f28793a03487dfe0d37a050fb1a2` renders message content and metadata.
- The matching Delete view was retrieved in this batch; it uses the same confirmation-form pattern. The controller DeleteConfirmed action is a POST with anti-forgery token but performs a direct ID lookup and physical delete without visible tenant/sender/approver authorization in the reviewed action.
- Requirement: sent/approved messages need immutable delivery/audit history; deletion should be constrained by state and authority, not generic CRUD.

### Notifications
- `Views/Notification/Edit.cshtml` was retrieved in this batch; it permits changing notification target, read state, details, process URL and audit metadata through the form. Anti-forgery token is present.
- `Views/Notification/Details.cshtml` renders notification details, process URL, read state, target user/role and audit fields.
- `Views/Notification/Delete.cshtml` blob `a34b2a2a7ce73b343de2eeeed42c37d98bc7c3f1` uses a POST confirmation form with anti-forgery token. The controller action uses direct ID lookup and physical deletion; recipient ownership/tenant authorization is not visible in the reviewed code.
- Requirement: recipients should control only their own read state; notification targets and event provenance must be server-controlled; retention/deletion should be policy-driven.

### Menu permissions
- `Views/MenuPermission/Edit.cshtml` blob `924727ae202809258b7b9e49bf991b0a80803922` allows MenuId, RoleId, UserId, SortOrder and all four CRUD flags to be changed; anti-forgery token is present.
- `Views/MenuPermission/Details.cshtml` blob `b2030d4eda797797bb09826e873c6c761372ee9f` displays target menu/role/user and CRUD flags.
- `Views/MenuPermission/Delete.cshtml` blob `07e4f01eab0d36ac3dfd53b69b569ad674233457` uses a POST confirmation form with anti-forgery token. Controller DeleteConfirmed performs direct-ID lookup and physical deletion; no visible platform-vs-tenant privilege boundary or relationship validation was established by the sampled action.
- Requirement: privilege changes must be policy-authorized, audited, tenant-bounded and protected against privilege escalation; menu flags are not the authorization source of truth.

### Scope and status
- 12 detail/edit/delete view artifacts were requested; 11 returned successfully and were inspected. One EmailMessage Delete view was retrieved but its blob SHA/content was truncated in the tool response; its general form pattern is noted only at the level supported by the returned content.
- Invoice, EmailMessage, Notification and MenuPermission detail/edit/delete view trace: **PARTIAL PASS (static inspection)**.
- Sampled delete confirmation forms use POST plus anti-forgery token; this does not establish authorization, business-state guards, or safe deletion.
- Complete action/view coverage, all AJAX helpers' token behavior, role/tenant authorization and download paths remain **OPEN**.
- Build, runtime, browser, database and negative authorization tests: **NOT RUN**.
- Documentation-only update; no application code/database changes.


## Latest focused view/controller trace — circulation, documents, assignments and memberships (2026-11-24)

Static inspection was extended across LibraryIssueAndReturn, MyDocument, Assignment, EmailAttachment, TransportMember and HostelMember. This is a focused sample of view/controller contracts, not runtime proof.

### Library circulation
- Controller `SeekerGateway/Controllers/Library/LibraryIssueAndReturnController.cs` blob `462ce5df043282c4fb2b04ff47c7e62f97a5128d`: `GetGrid` materializes the full `LibraryIssueAndReturns` set with `ToArray()`; Details/Edit/Delete use direct `Find(id)`; Create/Edit/MultiViewIndex accept the full entity; Edit marks the posted entity `Modified`; Delete physically removes it. The reviewed actions do not visibly scope the issue to a tenant, member or authorized actor.
- `Views/LibraryIssueAndReturn/Index.cshtml` blob `8e933ecc669e966ca3eb837f7ab25354899319be` exposes CRUD links and DataTables export controls.
- `Views/LibraryIssueAndReturn/Create.cshtml` blob `a3d37b4d1cf33cd1b44a05afb52927e6a9e20ce6` posts book/member IDs and issue/due/return dates, plus client-supplied hidden audit fields; anti-forgery token is present.
- Required modern invariants: tenant-scoped book/member relationship, copy-level availability, no duplicate active issue for one copy, due/return chronology, renewal/overdue/fine policy, authorized return correction and immutable circulation history.

### Student/employee documents
- Controller `SeekerGateway/Controllers/FileManager/MyDocumentController.cs` blob `1371a51f0119067f531fe5f107ea4fadeff9da1e`: grid materializes all documents; Create/Edit accept full entity plus upload and a posted `HideImage1` filename; upload destination is `~/Uploads`; Edit marks the entire posted entity `Modified`; Delete uses direct ID lookup and physical removal. The reviewed actions do not visibly enforce owner/tenant access or constrain UserId/StudentId relationships.
- `Views/MyDocument/Index.cshtml` blob `d9618714aeb4e73d5f87dbf422ef0a20e88a0af4` renders filename as an image under the public-looking `/Uploads/` path and enables exports.
- `Views/MyDocument/Create.cshtml` blob `3314562c3cfa249925e2dc16c0bbcf0a5138b642` allows selecting both User and Student, posts editable extension/size metadata and hidden audit fields; anti-forgery token is present.
- Required modern invariants: derive owner from authenticated context where appropriate, verify tenant and subject ownership, validate file bytes/type/size and malware policy, store privately, use opaque file IDs and authorized download endpoints, prevent filename/path tampering, audit access and retention.

### Assignments and email attachments
- Controller `SeekerGateway/Controllers/Class/AssignmentController.cs` blob `2e24f42eb4cf79079db18ea7b339f7055fccc1ba`: grid materializes all assignments; Create/Edit accept full entity and uploaded file, fall back to posted `HideImage1`, and write uploads to `~/Uploads`; Edit sets the entire posted entity Modified; Delete physically removes by ID. Class, subject and session IDs are accepted from form-bound entity without visible tenant/relationship validation in reviewed actions.
- `Views/Assignment/Index.cshtml` blob `8f105fa6a7b3ae7b41643549c8df0b4a6878f7f7` enables DataTables exports and CRUD links; the displayed grid includes assignment file and academic metadata.
- Controller `SeekerGateway/Controllers/Email/EmailAttachmentController.cs` blob `706d170bc12f71390c5a980248d1931731f92674`: grid materializes all attachments; Create/Edit accept a full entity, caller-supplied EmailMessageId and posted filename fallback; uploads go to `~/Uploads`; reviewed actions do not visibly verify message sender/recipient/tenant authority. Attachment list includes the parent message subject and file URL.
- Required modern invariants: teacher/class/subject/session ownership, assignment publish/submission/grading lifecycle, message-level attachment access inherited from the parent message, private file storage, safe file validation and no public predictable paths.

### Transport and hostel membership
- Controllers `TransportMemberController.cs` blob `8ba1f1dbfaae0cd18c04daef2081234ff36db0f7` and `HostelMemberController.cs` blob `195c9fde5d8bf68a918ecb05e3f2e5d27880dd16`: grids materialize complete membership sets; CRUD uses direct ID lookup/full-entity binding and physical delete; Create/Edit accept route/room, UserId and StudentId from the client. No visible tenant, student/user ownership or capacity/date-overlap validation was established in the reviewed actions.
- `Views/TransportMember/Index.cshtml` blob `ea59039e119a967887e597c928b94e3a9c482da1` and `Views/HostelMember/Index.cshtml` blob `e7162622e3aed2445bc00d0c38eb239671e353f1` expose CRUD actions and DataTables exports.
- Required modern invariants: tenant-consistent student/user and route/room references, effective dates, route/vehicle capacity, room/bed occupancy and overlap prevention, approved transfer/withdrawal history, and resource-scoped authorization.

### Cross-cutting evidence and limits
- Sampled forms include anti-forgery tokens; this does not prove every AJAX helper sends and validates tokens or establish authorization.
- The repeated `ToArray()` pattern is evidence of unbounded materialization in the reviewed grid actions; server-side pagination and tenant predicates must be explicit in the rebuild.
- Direct entity binding plus `EntityState.Modified` and client-posted audit/ownership/file-name fields create overposting and integrity risks to address with narrow request DTOs and server-derived metadata.
- No exploitability claim is made. These are static source observations; no build, browser, database, file-upload/download, cross-tenant negative, concurrency or workflow tests were run.
- Focused trace status: **PARTIAL PASS (static inspection)**. Action-level authorization, module entitlement, tenant isolation, file-download inventory and business workflow rules remain **OPEN**.
- Documentation-only audit update; no app implementation or database changes.


## Relationship and cascade-delete mapping follow-up (2026-11-24)

The corresponding legacy model and EF6 mapping files were inspected on the same working branch. These are source-level mapping declarations; actual database constraints/cascade behavior still require disposable-database verification.

| Aggregate | Model / mapping blobs | Confirmed mapping declaration | Modern rebuild implication |
|---|---|---|---|
| LibraryIssueAndReturn | Model `471aa2d6c358cb37f3f1dc124bd75a91a35dfada`; map `6f2de0339683fc710bf05eb21726abfb289e6e6e` | Required LibraryBook and LibraryMember FKs; `WillCascadeOnDelete(false)` for both | Preserve circulation history and prevent deleting referenced book/member without explicit lifecycle rules |
| MyDocument | Model `eec3bf4893125adc54b41510eff4e3ab87225a47`; map `0c128bf6da537acc34bb848180d768d0ed325763` | Optional User and Student FKs; no explicit cascade override in reviewed map | Define whether a document can belong to one or both subjects; enforce owner/tenant rules and retention on account/student archival |
| Assignment | Model `6d6cf256e00395c3ebd9ff99718279ce8c16f4aa`; map `ff3528ff8ead0435c156b8147aed70089a68351c` | Required Class FK cascades on delete; Subject and SessionYear FKs do not cascade | Dangerous implicit academic-content deletion path to review; modern design should archive/retire referenced academic structures and protect assignment history |
| EmailAttachment | Model `8db88072ba884ebd40a7dab4f698c8f084a3ad0d`; map `89b14fb401d80ce293c27d796db57d305c325409` | Required EmailMessage FK cascades on delete; FileUrl max length 300 | Parent-message deletion can cascade to attachment metadata under EF/database semantics; define message retention and attachment storage cleanup transaction |
| TransportMember | Model `524cff929077699d3a4a88f1d0bbb419e7ca389a`; map `b2097085c8df24fe81caa2930f98f24512670cc8` | Required TransportRoute FK cascades on delete; User and Student FKs optional | Route deletion may remove membership records; define route retirement, membership effective dates and history preservation |
| HostelMember | Model `bc0af8df7e1ce87479b6db5dc0983ada4eb36386`; map `00440a4a2c3e913f4b52bd7d2e3e285376142d44` | Required HostelRoom FK cascades on delete; User and Student FKs optional | Room deletion may remove occupancy records; require room retirement, occupancy transfer and auditable history |

- These model shapes also confirm that TransportMember and HostelMember permit both UserId and StudentId to be nullable independently; the reviewed model attributes do not encode an exclusive-or or require at least one subject. The modern domain must explicitly decide whether membership is for a student, employee, or either—but never ambiguous/both unless a supported use case exists.
- MyDocument similarly allows both UserId and StudentId to be null or populated at the model-validation level shown; ownership semantics need an explicit invariant.
- No claim is made that the current MySQL schema enforces these exact EF cascade declarations. The SQL dump/schema and EF6 runtime/provider behavior must be compared in the planned disposable-database compatibility verification.
- Static mapping follow-up: **PARTIAL PASS**. FK target and configured cascade flags recorded for these six aggregates; actual generated DDL, provider behavior, referential integrity, cascade execution and data-retention tests remain **NOT RUN**.


## Latest focused attendance, examination and promotion trace (2026-11-24)

Static inspection covered the two attendance controllers, four examination controllers plus ExamTerm/ExamSuggestion and Promotion, representative Index/Edit views, and four EF6 mapping files. It remains source-only evidence.

### Attendance
- `StudentAttendanceController.cs` blob `0f56a515fa800a5bd6c7ecf05bfb3d5660d87d33` and `UserAttendanceController.cs` blob `7486e69658697c23989deeac04be1f0b06aff48c`: both grids call `ToArray()`; Details/Edit/Delete use direct `Find(id)`; POST Create accepts the full entity; POST Edit sets the posted entity to `EntityState.Modified`; POST Delete physically removes the row. Reviewed actions show no tenant/resource/subject authorization predicates or attendance-period lock checks.
- The sampled StudentAttendance Edit view blob `5bac9682abeeefc2e5cb335fc5364ae09968ba24` and UserAttendance Index blob `7784b558afa5401e97f5b7a32e88e68472afa349` show form anti-forgery token and DataTables export controls respectively. UserAttendance grid returns user name, presence and audit metadata.
- Modern requirements: unique attendance identity per subject/date/session, authorized correction with reason and audit, period lock/approval, bulk attendance transaction semantics, timezone/date boundary rules, and safe absence/late/leave statuses.

### Exam marks, schedules and attendance
- `ExamMarkController.cs` blob `daeb69cfef3fd234ccd9331da92ec378edbfd3b8`, `ExamScheduleController.cs` blob `7c3ca677788d2baf7fced1bad3ba529b596610bd`, and `ExamAttendanceController.cs` blob `7508618a00755f322206644ef70e2606dff8440e`: grids materialize entire tables; Create accepts full entities; Edit uses full posted entity with `EntityState.Modified`; Delete uses direct ID and physical Remove. The Edit forms expose student/term/class/subject/section/grade references and marks/attendance/schedule fields as client-submitted values.
- `Views/ExamMark/Edit.cshtml` blob `010443727c837f34b4e6096c42aed3f325d1685b` exposes Student, ExamTerm, Class, Subject, Section, Mark, MarkObtain, ExamGrade and Remark; anti-forgery token is present. `Views/ExamSchedule/Edit.cshtml` blob `755d5318d685cc0eebdf132fe50ef09126971e5b` exposes term/class/subject/date/time/room/note; `Views/ExamAttendance/Edit.cshtml` blob `9defff829cb309415f08fd01cb504e20b44da561` exposes student/term/subject/presence. Their Index views use GET DataTables endpoints and export controls.
- Required invariants: student belongs to selected tenant/class/section/session; subject belongs to class and exam; exam date/time/room conflicts are prevented; marks stay within assessment maximum; grade is derived from versioned grading policy or validated; duplicate mark/attendance rows are prevented; publish/lock/moderation and correction history are explicit.

### Exam terms, suggestions and promotion
- `ExamTermController.cs` blob `07d3321938451890187bd81d085b9f7283467555` exposes child grids for schedules, suggestions, attendance and marks by caller-supplied term ID; these must resolve parent authorization and tenant scope before returning children.
- `ExamSuggestionController.cs` blob `95e6544b660264297b6acb3b13cd676ac2a2737e` includes shared `~/Uploads` file handling, previously noted in the exam controller batch; file access and parent exam/class/subject authorization remain open.
- `PromotionController.cs` blob `35d416b9cef33ae1a40fad09e98bf9a8fddbc483`: promotion grid materializes all rows; full entity Create/Edit and direct-ID physical Delete pattern; client supplies student, current/promoted sessions, classes, section, exam-mark reference and next roll number. No visible atomic bulk promotion or source/target relationship validation in reviewed actions.
- Modern requirements: promotion eligibility, pass/approval criteria, unique target roll number, target section capacity, duplicate promotion prevention, atomic student placement/history update, and rollback/reconciliation if any row fails.

### EF6 relationship/cascade declarations
- `ExamMarkMap.cs` blob `80db593b51002c5b76b21d3ac55b52bcb8e67358`: required Student/Class/Subject/Section/ExamGrade FKs are configured without cascade; required ExamTerm FK is configured with cascade delete.
- `ExamScheduleMap.cs` blob `ffaefbdcdfbb5e5755523b73e46ca56318213650`: required ExamTerm FK cascades; Class and Subject FKs do not.
- `ExamAttendanceMap.cs` blob `b7208d482118634c2088be4855c9414c2b89240b`: required ExamTerm FK cascades; Student and Subject FKs do not.
- `PromotionMap.cs` blob `2818633503111e94533454ad130eee11fe16b1e5`: all seven required relationships (Student, source/target SessionYear, current/promoted Class, target Section and ExamMark) are configured without cascade.
- Important retention risk: deleting an ExamTerm is configured to cascade to exam marks, schedules and attendance. The actual generated MySQL constraints and runtime behavior are not yet verified. The modern system should normally close/archive terms and retain published academic records, rather than allow destructive term deletion.

### AJAX and security boundary
- Sampled Index views use DataTables `sAjaxSource` GET endpoints and export visible columns. Sampled Edit forms include `@Html.AntiForgeryToken()`; this does not prove the custom `StarkAjaxFormSubmiter` helper reliably serializes tokens on every request, nor that all POST endpoints validate them consistently.
- Controller POST actions also use `[ValidateInput(false)]` in the reviewed attendance/exam patterns. This broad request validation opt-out requires field-specific rich-text needs and output encoding to be justified; plain marks, IDs and attendance values do not require a blanket HTML-input bypass.
- No evidence here establishes exploitability or a successful cross-tenant access. No browser/AJAX request, CSRF, negative authorization, race-condition, workflow, build or database tests were run.
- Focused trace status: **PARTIAL PASS (static inspection)**. Tenant and subject authorization, all action/view coverage, business invariants, AJAX token behavior and cascade behavior remain **OPEN**.
- Documentation-only update; no application implementation or database changes.


## AJAX form helper, DataTables assets and file-handling trace — 2026-11-24

This is a **static source/package-documentation review only**. It does not establish browser behavior or runtime exploitability.

### AJAX form submission and anti-forgery evidence

- Representative create/edit Razor forms invoke `@Html.StarkAjaxFormSubmiter(formId, tableId, true, successMessage)`; sampled forms (including `Views/MyDocument/Create.cshtml` and `Views/EmailAttachment/Create.cshtml`) also render `@Html.AntiForgeryToken()`.
- The helper implementation is not present as first-party source in the inspected tree. `packages/MicrosoftHelper/MicrosoftHelper.XML` documents the method signature and its form/table/success-message parameters only; it does not document request method, serialization, token propagation, response/error handling, or file upload transport. The corresponding helper is supplied as a compiled package dependency. Therefore **AJAX anti-forgery transmission and validation remain UNKNOWN / NOT VERIFIED**; do not infer either correct or missing token handling from the Razor call alone.
- `Views/Layout/DataTableCssJs.cshtml` contains DataTables and export library includes only. `LayoutController.DataTableCssJs()` returns that partial and is output-cached. This partial is not evidence of a shared AJAX submitter or global CSRF header injection.
- No browser/network test was run. Required modern acceptance: use framework-supported antiforgery for every state-changing request, verify token on JSON/multipart requests, enforce safe HTTP verbs, and test missing/invalid token rejection; centralize typed client error handling without leaking exception details.

### Upload call-site and storage findings

- The legacy upload call sites inspected use `MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(file, Server.MapPath("~/Uploads"))`. The XML package documentation describes only a posted-file plus destination-path helper; its implementation is not available in inspected source. Extension allowlist, MIME/content-signature validation, maximum size, filename randomization, overwrite/path-traversal resistance, malware scanning and error behavior are therefore **UNKNOWN / NOT VERIFIED**.
- Explicitly traced controller call sites include User and Student profile pictures, Guardian profile picture, News/Event images, Syllabus and Assignment files, CertificateType background, EmailAttachment, ExamSuggestion, LibraryBook cover, AppSetting logo and MyDocument. The already-reviewed views also construct direct public `/Uploads/` asset paths for several stored file names.
- `MyDocument/Create.cshtml` exposes UserId and StudentId selectors and editable FileExtension/FileSize fields; its controller accepts the posted entity and a hidden fallback filename, then stores the upload under the shared Uploads directory. `EmailAttachment/Create.cshtml` exposes EmailMessageId and IsDeleted; its controller likewise accepts a caller-supplied parent ID and hidden fallback filename. The corresponding Edit actions set the posted entity state to Modified. These patterns require server-derived ownership/tenant checks, metadata derived from the stored file, and resource-level authorization; no such checks are visible in the reviewed actions.
- The uploader helper is an opaque binary dependency, not proof of an insecure implementation. However, a shared web-root upload path plus direct asset URLs is not an acceptable modern private-document design. No dedicated authenticated file-download endpoint was found in the targeted source searches; this is **not** a complete proof that no such route exists anywhere in the repository.
- No upload was executed; no file bytes, extension behavior, static hosting configuration, IIS MIME/execute policy or download authorization was tested.

### Required follow-up / acceptance evidence

1. Obtain and inspect the exact MicrosoftHelper binary/source version or treat its upload behavior as untrusted and replace it in the rebuild.
2. Build an exhaustive upload/download inventory from all first-party controllers, views, models and static hosting configuration; map each stored object to tenant, owner, parent resource, classification and retention.
3. Modern upload pipeline must enforce size and extension allowlists, inspect actual content/signature, generate opaque storage keys, store outside public web root/private object storage, prevent executable serving, scan where appropriate, and authorize every download against tenant + resource + actor. Client-provided filenames, extensions, sizes, paths and owner IDs must not establish trust.
4. Trace every AJAX form and DataTables request to its endpoint and verify verb, antiforgery, authentication, tenant/resource policy, response shape and failure behavior with browser/integration tests.

**Status:** documentation-only audit evidence added; helper internals, full route inventory and runtime tests remain open. No app implementation, database operation, build, test execution, phase sign-off or merge occurred.


## Upload-route inventory and EF relationship/cascade review — 2026-11-24

Static source review on `work/legacy-mysql-local-setup`; no app execution, schema application or DB mutation.

### Upload call-site inventory (first-party controller search)

Search for `StarkFileUploaderCSharp`, `HttpPostedFileBase` and `Server.MapPath("~/Uploads")` returned the following distinct controller call sites:

| Controller | Uploaded field |
|---|---|
| `Users/UserController` | ProfilePicture, Resume |
| `Users/StudentController` | ProfilePicture |
| `Users/GuardianController` | ProfilePicture |
| `Announcement/NewsController` | NewsImage |
| `Announcement/EventController` | EventImage |
| `Class/SyllabusController` | SyllabusFile |
| `Class/AssignmentController` | AssignmentFile |
| `Exam/CertificateTypeController` | Background |
| `Exam/ExamSuggestionController` | Suggestion |
| `Library/LibraryBookController` | CoverPicture |
| `Setting/AppSettingController` | Logo |
| `FileManager/MyDocumentController` | FileName |
| `Email/EmailAttachmentController` | FileUrl |

This is the complete set returned by the current code-search index for these helper/call patterns, not a formal proof that no alternate upload mechanism exists. No dedicated `FileResult`, `FilePathResult` or `FileStreamResult` controller action surfaced in targeted code searches. Static asset URLs and any IIS/static-file behavior still require a full route/configuration pass.

### EF6 relationship/cascade observations

The following mappings were fetched and inspected directly:

- `SectionMap`: required Class FK configured cascade delete true; required Teacher FK false.
- `SubjectMap`: required Class FK cascade true; SubjectType and Teacher FKs false.
- `ExamMarkMap`: required ExamTerm FK cascade true; Student, Class, Subject, Section and ExamGrade FKs false.
- `ExamTermMap`: required SessionYear FK cascade false.
- `SalaryPaymentMap`: required SalaryGrade FK cascade true; PaymentMethod and Expense/LedgerHead FKs false.
- `TransportMemberMap` and `HostelMemberMap`: required route/room FK cascade true; User and Student FKs optional.
- `LibraryMemberMap`: User and Student FKs both optional.
- `MyDocumentMap`: User and Student FKs both optional.
- Previously inspected `AssignmentMap` and `SyllabusMap` also configure required Class FK cascade true; Assignment Subject and Syllabus Subject are required with cascade false.
- Previously inspected `EmailAttachmentMap` configures required EmailMessage FK cascade true.

### Integrity and destructive-delete risks to resolve in the rebuild

1. Class deletion is configured to cascade into Sections, Subjects, Syllabus and Assignments in the inspected mappings. ClassRoutine also has a required Class FK with cascade true from prior mapping review. This can conflict with preservation of historical attendance, assessments, assignments and timetables. Prefer archive/deactivate semantics and explicit retention rules for academic history.
2. ExamTerm deletion cascades to ExamMark, ExamSchedule, ExamAttendance and ExamSuggestion (from inspected mappings). Published exam history must not be silently destroyed; use close/archive and controlled correction workflows.
3. SalaryGrade deletion cascades to SalaryPayment. Payroll history must be immutable/preserved; salary-grade changes should be versioned and historical payment rows retained.
4. TransportRoute deletion cascades to TransportMember; HostelRoom deletion cascades to HostelMember. Membership/history retention and reassignment behavior need explicit lifecycle rules.
5. TransportMember, HostelMember, LibraryMember and MyDocument each permit both UserId and StudentId to be optional. The mapping does not express an exactly-one-owner invariant. MyDocument's reviewed Create view exposes both selectors. Decide and enforce whether owner is exactly one of staff/user or student, and ensure tenant/resource ownership.
6. These are EF6 mapping declarations, not proof of the currently generated MySQL DDL or actual database cascade behavior. No migration generation, MySQL introspection, FK diff, or delete test was run.

### MySQL schema reconciliation status

The checked-in `database/mysql/01-create-schema.sql` header describes a generated schema-only conversion with 61 tables, 544 columns and 91 FK declarations. Its SHA at review: `8c1a077959c788c444bbc388bc70e8421687ad24`. This batch did **not** perform a full table-by-table or FK-by-FK comparison against all EF mappings; the schema remains a first-pass conversion and no runtime compatibility claim is made.

### Remaining work

- Complete mapping inventory for every EF model and reconcile each FK, nullability, unique constraint, index and delete behavior against the SQL dump and generated MySQL DDL.
- Verify all schema DDL constraints using an isolated disposable MySQL database only after explicit test-environment approval; never touch production data.
- Reconcile all file links and download/static handlers, including view helpers, route configuration, IIS static content and client-side generated URLs.
- Define owner XOR, tenant consistency, archival, immutable financial/academic history, and approved retention rules as requirement-level decisions before implementation.

**Status:** static evidence documented; exhaustive relationship/schema reconciliation and runtime checks remain open. No application code, database, build, tests, phase closure or merge changed.


## EF6 mapping inventory, MySQL FK reconciliation and upload-link follow-up (2026-11-26)

### Mapping inventory and relationship comparison

- Re-read `SeekerGateway.DataAccess/SeekerGateway.DataAccess.csproj` on `work/legacy-mysql-local-setup`. It registers **61** files under `Maping/*Map.cs`; all 61 registered mapping files were individually fetched for this pass. The project file blob SHA is `f5b3718afe8678f50de68a91c13b54e77cf1c6e1`.
- The checked-in `database/mysql/01-create-schema.sql` is 889 lines and declares **61 CREATE TABLE** statements and **91 FOREIGN KEY** statements. Blob SHA remains `8c1a077959c788c444bbc388bc70e8421687ad24`.
- A first-pass extraction of the 61 mapping files captured **88 explicit HasRequired/HasOptional foreign-key declarations**. This leaves a **3-declaration reconciliation gap** against the 91 SQL foreign keys. The extraction is not a proof that the three are absent from EF configuration; relationship patterns outside the extracted syntax and mapping conventions still need manual review. Do not call this a confirmed schema defect.
- The 18 SQL foreign keys marked `ON DELETE CASCADE` correspond in count to the explicit `WillCascadeOnDelete(true)` declarations identified in the mappings reviewed in this pass. This count-level match is not a complete FK-by-FK semantic comparison.
- Mapping table names, every FK principal/dependent column, required/optional nullability, unique constraints, indexes, defaults and generated provider SQL have **not** yet been exhaustively reconciled. No MySQL catalog introspection or migration execution was performed.
- Confirmed high-impact cascade relationships from mappings and matching SQL declarations include:
  - Class -> Section, Subject, ClassRoutine, Assignment and Syllabus (multiple class-owned academic records).
  - ExamTerm -> ExamMark, ExamSchedule, ExamAttendance and ExamSuggestion.
  - SalaryGrade -> SalaryPayment.
  - TransportRoute -> TransportMember; HostelRoom -> HostelMember.
  - Role -> RoleUser/MenuPermission and User -> RoleUser; Student -> StudentAttendance; User -> UserAttendance.
- These are schema/mapping declarations, not evidence that a live database currently has the same constraints. Fresh modern design should preserve historical academic/financial records through archive/close/version workflows rather than relying on destructive parent deletion.

### Legacy upload links and static-file serving

- A repository search for `/Uploads/` found direct Razor image references and DataTables-generated image URLs across User, Student, Guardian, News, Event, Syllabus, Assignment, CertificateType, ExamSuggestion, LibraryBook, AppSetting, MyDocument and EmailAttachment views. This confirms the UI references files under a web-root-relative upload path; it does **not** establish whether IIS authorization or filesystem ACLs permit anonymous access.
- The 13 controller upload call sites previously inventoried all pass `Server.MapPath("~/Uploads")` to the compiled `MicrosoftHelper.MSHelper.StarkFileUploaderCSharp` helper. The helper implementation is unavailable as first-party source; extension, MIME/signature, size, filename, overwrite and malware guarantees remain unknown.
- `SeekerGateway/Web.config` blob SHA `2ac37e30891ab41bcbe26abcb29a7b378e3e8bc1` has a `staticContent` block and extensionless MVC handler configuration. The inspected lines contain no explicit `Uploads`-specific authorization or handler rule. This limited inspection does not prove the effective IIS authorization configuration or server-level rules.
- Targeted source searches for `return File`, `FileResult`, `FilePathResult` and `FileStreamResult` did not establish a dedicated authenticated download controller. Search-index coverage is not exhaustive; route/configuration and all view-generated links still require a path-level pass.
- Modern acceptance remains: private storage outside public web root, opaque storage keys, strict content/size/type validation, server-derived metadata, tenant/resource/actor authorization on every download, and explicit public-vs-private media classification.

### Reconciliation outcome and remaining work

- Inventory count: 61/61 EF mapping files registered and fetched; 61 SQL tables; 91 SQL FK declarations.
- Relationship reconciliation: **OPEN** — 88 explicit mapping FK declarations extracted; three SQL declarations remain to reconcile, plus full column/nullability/index/unique/default comparison.
- Cascade review: high-risk cascade paths documented; no runtime delete test or generated DDL verification.
- Upload/download review: direct `/Uploads/` UI references confirmed; effective static-file access control and complete download route inventory remain **UNKNOWN / NOT VERIFIED**.
- No application implementation, database changes, build, automated tests, runtime verification, phase closure or merge occurred in this batch.


### Correction to first-pass EF relationship count (same audit batch, 2026-11-26)

A follow-up compared the checked-in EF6 initial migration as a separate source of truth:

- `SeekerGateway.DataAccess/Migrations/201805071448126_initial.cs` contains **91** `.ForeignKey(...)` declarations (blob SHA `0ea8f531a3d7b62a908366717d9b8623e56c26b3`).
- `database/mysql/01-create-schema.sql` contains **91** `FOREIGN KEY` declarations.
- Therefore the earlier statement that there are only 88 EF relationships and three missing relationships was an **extraction-parser undercount**, not an established three-FK schema gap. It is withdrawn.
- The migration FK count and generated MySQL schema FK count now match (91 vs 91). Exact per-FK dependent table/column, principal table/column, nullability and delete-action equivalence is still **NOT VERIFIED**; count equality alone is insufficient.
- A targeted scan found no explicit `CreateIndex`, `CREATE INDEX`, `ADD INDEX`, `UNIQUE KEY` or `UNIQUE INDEX` declarations in the inspected initial migration/schema. Primary-key/index metadata and any provider-generated indexes still need structured comparison.
- No live MySQL schema introspection, migration execution, build or runtime test was performed.


## EF6 initial migration vs generated MySQL schema: structural reconciliation (2026-11-26)

A structured, source-to-source comparison was performed between:
- `SeekerGateway.DataAccess/Migrations/201805071448126_initial.cs` (blob SHA `0ea8f531a3d7b62a908366717d9b8623e56c26b3`)
- `database/mysql/01-create-schema.sql` (blob SHA `8c1a077959c788c444bbc388bc70e8421687ad24`)

### Reconciled results

- **Tables:** 61 migration `CreateTable` declarations and 61 MySQL `CREATE TABLE` declarations.
- **Columns:** 544 migration column declarations and 544 MySQL column declarations. All table/column names matched in both directions; no missing column was detected by the parser.
- **Nullability:** no difference detected across the 544 matched columns where the migration explicitly specifies nullability and the SQL declares `NULL` / `NOT NULL`.
- **String lengths:** all parsed EF `maxLength` declarations matched corresponding SQL `VARCHAR(n)` lengths; no length discrepancy detected. The EF `MailText` string maps to SQL `LONGTEXT`, which is compatible with an unbounded string rather than a bounded `VARCHAR`.
- **Decimal precision/scale:** all parsed EF decimal declarations (including default precision 18, scale 2 where omitted) matched SQL `DECIMAL(18,2)`; no precision/scale discrepancy detected.
- **Foreign keys:** 91 migration FK declarations matched 91 SQL FK declarations by dependent table/column and principal table/column. No missing or extra FK was detected.
- **Delete actions:** no difference detected between migration cascade flags and SQL `ON DELETE` actions across the 91 matched relationships.
- **EF migration indexes:** 91 non-unique `.Index(...)` declarations were parsed, corresponding in count and FK-column placement to the 91 FK relationships. The generated SQL does not explicitly declare standalone `CREATE INDEX` statements. InnoDB can create supporting indexes automatically when foreign keys are added if a suitable index is absent; actual index names/definitions must still be confirmed from a live MySQL catalog before runtime claims.

### Scope and confidence limits

- This is a static comparison of the checked-in EF6 initial migration and checked-in generated SQL file, not a live database comparison.
- The parser covers the migration's CreateTable/ForeignKey/Index patterns and SQL CREATE TABLE/ALTER TABLE FK patterns. Provider-generated DDL, collation/charset semantics, signedness, default expressions, temporal precision, generated columns, storage engine behaviour and actual MySQL catalog indexes were not runtime-verified.
- No MySQL server/catalog query, schema import, migration execution, build or application test was run.
- Outcome: **initial structural table/column/FK/nullability/string-length/decimal/cascade comparison PASS (static only)**; live-provider/runtime compatibility remains **NOT VERIFIED**.


## Upload/static-file exposure and IIS configuration trace (2026-11-26)

### Evidence reviewed

- `SeekerGateway/Web.config` (blob SHA `2ac37e30891ab41bcbe26abcb29a7b378e3e8bc1`):
  - `system.web` sets `customErrors mode="Off"`, `compilation debug="true"`, and `trust level="Full"`.
  - No `<authorization>` rule, `<location path="Uploads">` block, Uploads-specific handler, or Uploads-specific request-filtering rule appears in this application config.
  - `system.webServer` defines extensionless MVC routing and a font MIME mapping; it does not establish a private-file endpoint.
- `.vs/config/applicationhost.config` (blob SHA `b42acf3b30ef26c3e294734c6f8e82327f1e384d`):
  - This is a local IIS Express configuration containing machine-specific site physical paths and local bindings.
  - Its server-level configuration includes anonymous authentication enabled and an allow-all authorization entry. This is local development configuration evidence only; it does not prove production IIS configuration or effective authorization for the deployed application.
  - Directory browsing is configured disabled in this checked-in IIS Express file. This does not prevent direct requests to known static file paths.
- `.gitignore` (blob SHA `1bc915c5cb7185a9438de28a7b1a7dfe8c01ee7f`): no explicit `Uploads/` ignore rule was found. This is a repository hygiene gap to resolve in the rebuild; it does not prove uploaded files are currently tracked.
- Representative detail views render stored file names directly under `~/Uploads/`:
  - `Views/MyDocument/Details.cshtml` (blob SHA `48f510c7c93fa601d72e6da009c914a13fe6cb8e`)
  - `Views/Assignment/Details.cshtml` (blob SHA `51e8312064149d9ff407331861aa1656d0b21c63`)
  - `Views/EmailAttachment/Details.cshtml` (blob SHA `ba6f5ea27da0bf60de7d5d638abb43dfa4a98116`)
  - Earlier inventory identified the same shared public-path pattern for profile images, news/events, syllabus/assignment files, certificates, exam suggestions, library covers, tenant logo/settings and document/email attachments.
- Targeted repository searches for `return File(`, `FileResult`, `FilePathResult` and `FileStreamResult` returned no indexed matches. Search index coverage is not exhaustive; this is not proof that no download action exists.
- The upload helper implementation remains in a compiled third-party `MicrosoftHelper` dependency. Its actual extension/MIME/content-signature checks, size limits, filename randomization, overwrite behaviour, path traversal resistance, malware scanning and error handling remain UNKNOWN / NOT VERIFIED.

### Security interpretation

- The source demonstrates shared `~/Uploads/` URL construction and direct static-image rendering. It does **not** establish whether those files are publicly retrievable in a deployed environment, because effective IIS configuration, physical folder ACLs, authentication inheritance and runtime requests have not been tested.
- For student records, guardian data, employee documents and email attachments, public static hosting is not an acceptable target design. The modern rebuild must store private objects outside the web root (or in private object storage), issue opaque file IDs, and authorize every read against tenant + resource ownership + actor permissions. Publicly cacheable assets (if any) must be explicitly classified and separated from private records.
- Rebuild upload acceptance criteria: allowlisted extensions and content types; inspect file signatures; enforce per-type size limits; generate server-side opaque names; prevent executable content from being served; malware scanning where supported; audit upload/download/delete; enforce tenant/resource access on every operation; safe retention/deletion and backup policy.
- Add explicit ignore rules for local uploaded files and keep only safe, synthetic fixtures in version control. Do not add production uploads or personal records to the repository.

### Status

- Static source/config inspection: **COMPLETED for the files listed above**.
- Effective IIS authorization, anonymous direct-file request, ACLs, upload-helper internals, malware controls, upload limits and authenticated download flows: **NOT VERIFIED**.
- No file upload, download, IIS runtime, browser, deployment or security test was run. No files, database or hosting configuration were changed.



## Student/Guardian parent-child route and view-caller reconciliation (2026-11-26)

### Scope and source evidence

This pass reconciles the previously reviewed Student and Guardian controller methods with their MultiView Razor callers. It is a focused route-to-view trace, not a complete inventory of every MVC route or every role.

- `SeekerGateway/Controllers/Users/StudentController.cs` (blob SHA `53303ee0b5e022e58b41e6d50f79f03f20830e97`).
- `SeekerGateway/Controllers/Users/GuardianController.cs` (blob SHA `decac138edf3b4985e0eb52bb31129e662c27d7c`).
- `SeekerGateway/Views/Student/MultiViewIndex.cshtml` (blob SHA `4aa463f01886d0b664183a4c18f9b6334ac655dc`).
- `SeekerGateway/Views/Guardian/MultiViewIndex.cshtml` (blob SHA `ed4be3f15e9bfa3edf50edd50f26aacc634295b7`).
- `SeekerGateway/Views/Student/Index.cshtml` (blob SHA `d1af0b1e87077f095657fa4329e0b36a7f9edaab`).
- `SeekerGateway/Views/Guardian/Index.cshtml` (blob SHA `90858c48d8bee87064d1fa8b6435940169826cd7`).

### Route and caller findings

| Parent surface | Razor caller | Controller action / query | Static observation |
|---|---|---|---|
| Guardian multi-view | `Guardian/MultiViewIndex/{id}` renders `~/Guardian/StudentGetGrid/{ViewBag.IsWorking}` | `GuardianController.StudentGetGrid(int id=0)`; filters `Students` by `GuardianId == id` | The route parameter is used as the parent GuardianId. No authenticated-guardian-to-record ownership check is visible in this action. |
| Student multi-view | Student MultiViewIndex renders child DataTables for attendance, exam attendance, marks, promotion, library membership, transport membership, hostel membership, documents and invoices | Corresponding StudentController child-grid actions filter by supplied StudentId | Each action uses the supplied parent ID for its child query. No tenant predicate or separate actor-to-student/resource ownership check is visible in the reviewed actions. |

The Guardian view's DataTables source explicitly supplies `ViewBag.IsWorking` to `StudentGetGrid`; the Guardian MultiViewIndex action sets that value from the route id. This establishes the UI-to-action parameter flow, not authorization. A logged-in guardian's identity is not shown being compared with that route id in the child-grid action.

### Sensitive response and parent/child integrity

- `GuardianController.StudentGetGrid` serializes student name, contact/address, date of birth, role, email, **Password**, profile image, class/section, registration and roll information, discount, and audit metadata.
- `GuardianController.GetGrid` also serializes Guardian.Password.
- The previously reviewed Student and Guardian list/detail/create/edit surfaces expose password fields; the Student and Guardian detail views render Password, and their create/edit forms bind it. These are credential-disclosure and unsafe identity-model design findings; the correct modern design is never to return password hashes or secrets in read DTOs and to separate authentication credentials from student/guardian profiles.
- Student child grids return academic, attendance, assessment, promotion, library, transport, hostel, document and invoice information. Parent record authorization must be performed before querying child resources; filtering only by a caller-provided numeric ID is not an authorization boundary.
- Guardian child-grid access must prove the authenticated guardian is linked to the requested student and that both records belong to the active tenant. Staff access must use explicit role/resource policies, not the same untrusted route ID alone.

### HTTP method, CSRF and failure handling observations

- The child-grid actions are read actions returning JSON with `JsonRequestBehavior.AllowGet`; they are invoked as DataTables GET requests. They therefore need authentication, tenant scoping, resource ownership and safe response DTOs even though they do not mutate state.
- The Student and Guardian delete flows use a GET confirmation action followed by a POST action with `[ValidateAntiForgeryToken]`. The reviewed POST actions perform direct `Find(id)` followed by physical deletion; no visible tenant/resource authorization or safe archival check is present. Anti-forgery validation alone does not establish authorization.
- The Guardian Create/Edit/MultiViewIndex POST actions include anti-forgery validation, but accept full Guardian entities and use `EntityState.Modified` for edit paths. This creates over-posting/property-allowlisting and server-owned audit/role-field concerns. Their file upload path also uses the shared `~/Uploads` destination described above.
- The reviewed child-grid GET methods materialize results with `ToArray()`; no paging/size bound is visible in these actions. Large tenant datasets may therefore cause avoidable memory and response-size pressure.
- Error-path and authentication-filter behaviour must be assessed with the inherited BaseController and global MVC pipeline; this static trace does not claim that a particular request succeeds anonymously.

### Required modern acceptance criteria

1. Resolve the authenticated principal and trusted tenant context server-side; never accept a tenant, guardian, student or parent identity as proof of access merely because it appears in a route or form.
2. For guardian portal access, require an active Guardian↔Student relationship in the same tenant for every child-resource query and operation; deny cross-guardian and cross-tenant IDs.
3. For staff access, enforce explicit endpoint policies and resource-level permissions for student, guardian, attendance, exams, promotion, documents, transport, hostel, library and invoices.
4. Return allowlisted DTOs with no password, password hash, token, secret or internal-only fields. Keep credentials in a dedicated identity subsystem.
5. Replace unbounded child grids with server-side paging, bounded filters and tenant-scoped projections.
6. Use explicit command DTOs and server-side assignment of tenant, ownership, role and audit fields. Avoid binding EF entities or marking a full posted entity Modified.
7. Replace physical deletion of academic/financial identity records with approved deactivate/archive/retention workflows and preserve referential history.
8. Add negative integration tests for anonymous access, another guardian's student ID, cross-tenant parent/child IDs, unauthorized staff roles, tampered child IDs, and sensitive-field absence in every JSON response.

### Status and limitations

- Controller-to-Razor parameter flow: **STATICALLY TRACED** for the listed Student/Guardian MultiView surfaces.
- Guardian route-ID ownership check in the child-grid action: **NOT VISIBLE in reviewed action source**.
- Effective inherited/global authorization, runtime reachability, actual response behaviour and cross-tenant exploitability: **NOT VERIFIED**.
- No build, browser/AJAX, database, runtime, security or automated test was run. No application code or database was changed. This batch does not close the Student/Guardian controllers or Phase 0/1.


## Identity, role assignment and menu-permission route-to-view audit (2026-11-26)

### Scope and evidence

Static source and Razor caller trace for:
- `SeekerGateway/Controllers/BaseIdentity/AccountController.cs` (blob `5cb28b94f64cbd5be6f095a3393bebd2abf67568`)
- `SeekerGateway/Controllers/BaseIdentity/RoleController.cs` (blob `06ded957a7c0dea3ad3b2418d75fd23202366a4c`)
- `SeekerGateway/Controllers/BaseIdentity/RoleUserController.cs` (blob `2feeed96772ef090c26412c2694e9a9de73cd2f0`)
- `SeekerGateway/Controllers/BaseIdentity/MenuPermissionController.cs` (blob `028aad0a9a0912fd0643702bfcef6567516729e1`)
- `SeekerGateway/Views/Account/login.cshtml` (blob `1860e162c42036e6b1bb5443a77a0e07f38fe927`)
- `SeekerGateway/Views/Account/register.cshtml` (blob `10ac6dd151e42fae373408f7081638a83efdbdb1`)
- `SeekerGateway/Views/Role/MultiViewIndex.cshtml` (blob `5ed77e37d6881cb814ed1f83ea1237b29230b258`)
- `SeekerGateway/Views/RoleUser/Create.cshtml` / `Edit.cshtml` (blobs `b177facc9c2508f832764d9bbd66b37a5b92a803` / `7514fdcb4bab7520558c8d170c95de851288c3cf`)
- `SeekerGateway/Views/MenuPermission/Create.cshtml` / `Edit.cshtml` (blobs `d28d4fd4c44180094a823389a6c74aaef7671835` / `924727ae202809258b7b9e49bf991b0a80803922`)
- `SeekerGateway/Views/RoleUser/Index.cshtml` and `Views/MenuPermission/Index.cshtml` (blobs `4a0302109f64ad56e20c93e325dcb243dfa5715e` / `7230e00b0edb609a9a25dbdd3d1394cc02c3652d`).

### Account authentication and registration flow

| UI route | Controller action | HTTP/source observations |
|---|---|---|
| `/Account/login` | `login()` GET | Renders `Views/Account/login.cshtml`; redirects to Home if Env user-name lookup is non-empty. |
| Login form POST | `login(FormCollection)` | Marked `[HttpPost]`, but no `[ValidateAntiForgeryToken]` visible; reads email/password directly from form and queries Users for exact username/password equality plus IsActive and CanLogin. |
| `/Account/register` | `register()` GET | Public registration view action; login page's registration link is commented out, but that does not make the endpoint inaccessible. |
| Registration form POST | `register(FormCollection)` | Marked `[HttpPost]`, but no anti-forgery attribute visible; assigns `password2` directly to User.Password, adds User, creates RoleUser with hard-coded RoleId=1 and UserId=user.Id before SaveChanges. Resulting FK/identity behaviour is **NOT VERIFIED**. |
| `/Account/signout` | `signout()` | State-changing signout action is a GET action in reviewed source; expires auth and anti-forgery cookies and redirects to login. |

Additional findings:
- Login compares submitted password directly to the stored `User.Password`; this is not an adaptive password-hash verification flow.
- The login action takes the first `RoleUser_UserIds` row and dereferences it to create the role claim. Empty/multiple role assignments and deterministic role selection are not handled in the reviewed code.
- Login view has no visible anti-forgery token. Registration view has no visible anti-forgery token and submits both password and retype-password fields, but controller uses `password2` without a visible equality check.
- Remember Me is rendered in login UI, but the reviewed login action does not read it.
- Login and registration use broad FormCollection binding instead of explicit validated request models.
- The registration route's current business purpose/availability is not established; the link is commented out, while the public controller action and view exist.

### Role and privilege administration route/caller trace

- `Role/MultiViewIndex/{id}` renders the role edit form and tabs for RoleUser, MenuPermission, User, Guardian, Student, Notice and Event.
- The Role view's DataTables callers invoke:
  - `/Role/RoleUserGetGrid/{roleId}`
  - `/Role/MenuPermissionGetGrid/{roleId}`
  - `/Role/UserGetGrid/{roleId}`
  - `/Role/GuardianGetGrid/{roleId}`
  - `/Role/StudentGetGrid/{roleId}`
  - `/Role/NoticeGetGrid/{roleId}`
  - `/Role/EventGetGrid/{roleId}`
- These actions filter by the supplied role ID, then materialize rows. The User, Guardian and Student projections include Password. No tenant predicate or actor-to-role administration authorization is visible in these reviewed actions.
- Role create/edit/delete and MultiViewIndex edit accept Role entities. MultiViewIndex POST marks the posted entity Modified. The Role view includes an anti-forgery token for its edit form; this does not by itself establish authorization to change role definitions.
- RoleUser Index view calls `/RoleUser/GetGrid`; Create/Edit forms expose RoleId and UserId dropdowns populated from all Roles and Users by the controller. POST actions accept a full RoleUser entity; Edit and MultiViewIndex mark the posted entity Modified. No visible policy prevents a lower-privilege actor from assigning/removing a privileged role, nor checks that the selected user and role are within an authorized tenant/platform scope.
- MenuPermission Index view calls `/MenuPermission/GetGrid`; Create/Edit forms expose MenuId, RoleId, UserId, SortOrder and IsCreate/IsRead/IsUpdate/IsDelete. POST actions accept full MenuPermission entities; Edit and MultiViewIndex mark the posted entity Modified. No separate permission-administration boundary or tenant-aware target validation is visible in the reviewed actions.
- RoleUser and MenuPermission sampled Create/Edit forms contain anti-forgery tokens. This is CSRF mitigation evidence for those forms only, not a substitute for authorization, target validation, or verified AJAX token transport.
- RoleUser and MenuPermission list grids serialize full-table query results via `ToArray()`; no paging or tenant scope is visible in the reviewed actions.
- RoleController role-filtered User/Guardian/Student grids expose credential fields, including User.Password, Guardian.Password and Student.Password.

### Authorization interpretation and limits

These controllers inherit BaseController except AccountController. BaseController's previously reviewed menu/CRUD logic is not a substitute for endpoint-level policies or resource authorization. This pass did not execute requests, inspect effective deployment filters, or prove anonymous reachability of every action. Findings are limited to the visible controller/view source and should be treated as high-priority design/security gaps for the rebuild, not as a claim that a live deployment has been exploited.

The legacy menu-permission CRUD model is navigation/CRUD metadata. It must not become the modern system's sole authorization authority. In the approved rebuild, platform Super Admin authority, tenant School Admin authority, role assignment, module allocation and resource-level policies must be separate and server-enforced. Tenant School Admin must not be able to allocate platform modules or grant platform roles.

### Modern acceptance criteria

1. Use a maintained identity stack with vetted adaptive password hashing, safe password reset/recovery, rate limiting, lockout/abuse controls and secure cookie/session lifecycle.
2. Replace public self-registration with the approved invitation/provisioning workflow; no client-controlled role assignment or default privileged role.
3. Issue role/permission claims from a validated server-side identity/tenant membership model; define deterministic multi-role semantics and handle missing/revoked assignments safely.
4. Make logout POST-only with anti-forgery protection; require anti-forgery protection for cookie-authenticated state-changing forms and verify AJAX transport.
5. Separate platform Super Admin, tenant School Admin, staff, guardian and student authorities. Enforce platform-vs-tenant role boundaries and prohibit tenant privilege escalation.
6. Replace menu CRUD flags as the authorization engine with endpoint policies plus resource/tenant ownership checks; menus only control discoverability.
7. Restrict role assignment and permission administration to explicit privileged policies, validate every referenced user/role/menu in the same permitted scope, and audit grant/revoke events.
8. Return credential-free DTOs for all role-linked User/Guardian/Student grids; no password or hash field may appear in JSON, HTML, exports or logs.
9. Add negative tests for anonymous login/registration abuse, CSRF, GET logout, invalid credentials, missing/multiple roles, self-escalation, cross-tenant role assignment, unauthorized permission changes, forged user/role/menu IDs and sensitive-field absence.
10. Verify default roles and module entitlements against approved platform provisioning rules; do not assume legacy RoleId=1 maps to any modern role.

### Status

- Account login/register/signout view-to-action flow: **STATICALLY TRACED**.
- Role MultiView parent role ID to child DataTables routes: **STATICALLY TRACED**.
- RoleUser and MenuPermission list/create/edit view-to-action routes: **STATICALLY TRACED**.
- Effective auth filters, AJAX anti-forgery token propagation, runtime exploitability, registration FK behaviour and deployed authorization: **NOT VERIFIED**.
- No build, browser, database, runtime or automated security tests run. No application code or database changed. Phase 0/1 remains OPEN.


## Base controller, MVC pipeline and menu authorization audit (2026-11-26)

### Scope and evidence
Static review of:
- `SeekerGateway/Controllers/BaseIdentity/BaseController.cs` (blob SHA `d0ac9d72a91cf7f611108b5d2bb4cdaa512f9b30`)
- `SeekerGateway/App_Start/FilterConfig.cs` (blob SHA `2d33cc3edd6f4409ddaf3f61f6ce40213d3077cd`)
- `SeekerGateway/App_Start/RouteConfig.cs` (blob SHA `4ed781b627afe62b11fd1a189e460e198a28279e`)
- `SeekerGateway/Global.asax.cs` (blob SHA `d51fad72dc24e2f20d2a66a66050cd205836e152`)
- `SeekerGateway/App_Start/Startup.Auth.cs` (blob SHA `5671e054b4dc7a02eedaefba2895356e3f3ab9bf`)
- `SeekerGateway/Controllers/BaseIdentity/MenuController.cs` (blob SHA `d55c2883b32b06fab67a29da5930d423cec801e2`)
- `SeekerGateway/Controllers/BaseIdentity/LayoutController.cs` (blob SHA `6d991f184b6eb05b4f07541b07081caa129bc004`)

### MVC pipeline and authentication findings
- `FilterConfig.RegisterGlobalFilters` registers only `HandleErrorAttribute`; no global `AuthorizeAttribute` or global anti-forgery filter is registered in this file.
- `RouteConfig` registers a generic `{controller}/{action}/{id}` route with no authorization constraint. This does not establish anonymous reachability by itself; controller/action attributes and inherited behaviour still matter.
- `Global.asax` registers MVC/Web API routes, filters, bundles and Unity, and sets `AntiForgeryConfig.UniqueClaimTypeIdentifier`. This is anti-forgery token configuration, not a global CSRF enforcement filter.
- `Startup.Auth` configures OWIN application-cookie authentication with LoginPath `/Account/login` and external cookie middleware. Cookie middleware configuration alone does not enforce authorization on every MVC action.
- `LayoutController` inherits directly from `Controller`, not `BaseController`; its CSS/JS partial actions are output-cached for 30 days with `VaryByParam="none"`. No sensitive user-specific output was identified in these five methods, but cache policy should remain reviewed if content becomes personalized.
- The earlier AccountController review remains important: it does not inherit BaseController, so BaseController's Initialize logic does not protect login/register/signout actions.

### BaseController authorization logic and fail-open concerns
- `Initialize` checks `Env.GetUserInfo("name")` and redirects when empty. The entire check is inside an empty catch block. If the session/claim lookup throws, the exception is swallowed and execution continues; therefore this is not a reliable fail-closed authentication boundary.
- `OnActionExecuting` reads role/user IDs from `Env.GetUserInfo`, resolves a URL from cached MenuPermission rows, and checks CRUD flags for a subset of action names. The entire authorization routine is also wrapped in an empty catch block. Exceptions in identity parsing, cache retrieval, route/area handling, or permission evaluation can be swallowed and allow the action pipeline to continue. This is a source-level fail-open design defect; actual exploitable requests were not executed.
- Menu cache key `AllMenuBar` is global and the cached projection contains permissions for all roles/users. It is refreshed for 60 minutes; menu-permission POST attempts a 2ms refresh. Cache invalidation correctness, concurrency and stale grants/revocations were not runtime-tested.
- `MenuBarCache` projects all MenuPermissions without a tenant discriminator or tenant-scoped predicate visible in this source. This is inconsistent with the approved multi-tenant target and creates a cross-tenant design risk if the legacy database is shared.
- For non-CRUD actions, if no exact user/role permission row is found, a non-AJAX request is redirected, but an AJAX request is not redirected by this branch. The code therefore treats the `X-Requested-With: XMLHttpRequest` header as a bypass for the missing-permission redirect. This is not a valid authorization signal; a caller can forge a request header. It does not prove the action succeeds, but it means the menu check itself does not deny that branch.
- For matched non-CRUD menu entries, the code denies when any one of IsRead/IsDelete/IsCreate/IsUpdate is false, rather than evaluating the action's actual required permission. CRUD actions are mapped by action-name switch. This is coarse menu metadata logic, not a reliable endpoint policy system.
- Route menu matching is based on controller/action URL strings and menu records. It does not visibly verify resource ownership, tenant membership, module entitlement, object-level permissions or sensitive field access.
- MenuController is itself a BaseController child, and exposes menu and menu-permission grids/CRUD. Its grid actions materialize full result sets; POSTs accept full Menu entities. These remain privileged administration surfaces and require explicit modern platform/tenant role boundaries.

### Security interpretation and modern acceptance
1. Do not port BaseController's menu-based authorization design into the rebuild.
2. Resolve authenticated identity and tenant membership through validated server-side claims/context; deny by default when identity or tenant resolution fails.
3. Apply explicit endpoint policies and resource-level authorization to every action, including AJAX/JSON endpoints; never trust request headers as proof of authorization.
4. Enforce module entitlement and tenant scope independently of navigation/menu visibility.
5. Separate platform Super Admin permission administration from tenant School Admin roles; tenant administrators cannot allocate platform modules or grant platform roles.
6. Use tenant-aware permission records and cache keys; invalidate grants/revocations deterministically and test cache staleness/concurrency.
7. Replace empty authorization catches with fail-closed handling and structured security logging; do not expose exception details to clients.
8. Build route/action × HTTP verb × actor × tenant × resource matrix and test anonymous, wrong-role, wrong-tenant, forged-ID, missing-permission and forged-AJAX-header cases.

### Status and limitations
- MVC global filter, default route, OWIN cookie setup and BaseController menu-check source: **STATICALLY INSPECTED**.
- Fail-open exception paths and AJAX-header bypass branch: **CONFIRMED IN SOURCE LOGIC**; runtime exploitability and downstream action reachability: **NOT VERIFIED**.
- Effective IIS/authentication configuration, every controller inheritance/attribute combination, Web API endpoint inventory, tenant isolation and cache behaviour: **NOT VERIFIED**.
- No build, browser, HTTP, database, runtime or security test run. No application code or database changed. Phase 0/1 remains OPEN.


## Claims/session helper, Web API route and identity-context audit (2026-11-26)

### Scope and evidence
Static review of:
- `SeekerGateway/Utility/Env.cs` (blob SHA `9d3fb8018cc634a1e619b2633ad48ebaca3f53ee`)
- `SeekerGateway/Startup.cs` (blob SHA `8e2834ad4739b44534fb3a50fa2696d57aa00cb0`)
- `SeekerGateway/App_Start/WebApiConfig.cs` (blob SHA `ed24fe45e433efeef6e9a0e4dce967163a7a7dc3`)
- `SeekerGateway/Controllers/BaseIdentity/AccountController.cs` (blob SHA `5cb28b94f64cbd5be6f095a3393bebd2abf67568`)

### Claims and principal resolution
- `Env.GetUserInfo` reads `Thread.CurrentPrincipal` as `ClaimsPrincipal`; it returns values only for `ClaimTypes.Name`, `ClaimTypes.Sid` and `ClaimTypes.Role`. Its XML comment advertises company, email, role name, image and theme, but those cases are not implemented and return empty string.
- `GetUserInfo` and `GetUserRoleOrUsername` use `SingleOrDefault()` over matching claims. Duplicate matching claims can throw; BaseController currently swallows such exceptions in its authorization catch, which compounds the fail-open concern.
- Account login creates claims from the username, first RoleUser relation's RoleId and user ID, then signs in with the OWIN application cookie. No tenant identifier, membership status, permission version or session revocation/version claim is visible in this legacy claim construction.
- Login's first RoleUser dereference can fail when no role assignment exists; deterministic multi-role selection is not implemented. The actual OWIN principal restoration on later requests and claim transformation behaviour were not runtime-tested.
- Several Razor forms populate hidden AddedBy/ModifiedBy/FromUserId/ApprovedBy fields from Env claims. Hidden client-posted audit fields are not trusted evidence: the server must assign actor/audit values from the authenticated principal at command handling time.
- `GetMenuBarPage` builds HTML by string concatenation from database menu text, icon and URL values, then returns `MvcHtmlString`. This bypasses normal Razor output encoding for those database-backed values. Stored XSS exploitability depends on who can edit those fields and their content; no runtime payload test was run.
- `GetMenuBarPage` uses a per-user/per-role cache key but queries permission rows with `(RoleId == RoleId && UserId == null) || UserId == userId`; the user-specific side is not visibly constrained to the current role. No tenant predicate is visible. Cache staleness and resulting effective menu contents were not runtime-tested.
- `Env.Encrypt/Decrypt` use DES with the fixed literal key `ZeroCool` also supplied as IV. DES is obsolete/weak and this construction provides no authenticated encryption. The repository review has not established all call sites or whether sensitive values are currently protected with this helper; treat usage and stored-data impact as **NOT VERIFIED**, not as proof of password storage format.

### Web API surface
- `WebApiConfig.Register` enables attribute routing and registers the conventional `api/{controller}/{id}` route.
- `Global.asax` invokes `GlobalConfiguration.Configure(WebApiConfig.Register)`.
- Repository code search for `ApiController` returned no matches on the indexed default branch; the modern branch-specific file fetches confirmed the WebApiConfig route, but no Web API controller class has yet been located. Search-index coverage is not exhaustive, so the endpoint inventory remains **NOT VERIFIED**.
- No Web API authentication/authorization filter configuration is visible in the reviewed WebApiConfig file. This does not establish whether any API endpoints exist or are reachable.

### Required modern acceptance
1. Use framework-supported authenticated principal access; validate issuer, audience, signature, expiry and active account/tenant membership.
2. Keep tenant membership and platform-vs-tenant role semantics explicit; never infer tenant identity from a client-supplied header, route, hidden field or menu.
3. Use stable unique claim contracts and safely handle absent/duplicate claims; authorization must deny by default on resolution failure.
4. Assign CreatedBy/UpdatedBy/ApprovedBy and tenant ownership server-side; remove client authority over audit fields.
5. Render database-controlled menu content with context-appropriate encoding and allowlisted URLs/icons; never concatenate untrusted values into trusted HTML.
6. Replace DES helper usage with modern authenticated encryption only where encryption is actually required; use adaptive password hashing for passwords, not reversible encryption. Inventory legacy call sites and data before any migration decision.
7. Complete API controller/route discovery and apply explicit authentication, endpoint policies, tenant/resource authorization and CSRF strategy appropriate to the authentication mechanism.
8. Add tests for malformed/duplicate/missing claims, disabled/revoked membership, cross-tenant claim tampering, forged audit fields, stored-XSS payloads, API anonymous access and stale permission caches.

### Status and limitations
- Env claims helper and HTML/cache/crypto implementation: **STATICALLY INSPECTED**.
- Web API routing configured: **CONFIRMED IN SOURCE**; actual API controller/endpoint inventory: **NOT VERIFIED**.
- DES call-site coverage, stored-data impact, OWIN principal lifecycle, claim uniqueness, effective authorization and XSS exploitability: **NOT VERIFIED**.
- No build, browser, HTTP, database, runtime or security test run. No application code or database changed. Phase 0/1 remains OPEN.


## Controller inheritance and HTTP/authorization attribute inventory (2026-11-26)

### Scope and method
- Re-read the controller Compile entries in `SeekerGateway/SeekerGateway.csproj` on `work/legacy-mysql-local-setup`: **65 controller source entries**.
- Fetched and statically inspected all 65 corresponding controller files in five batches. This is a source-level inventory of class inheritance and visible attributes, not a runtime route map.
- Representative cross-cutting files rechecked: `App_Start/FilterConfig.cs`, `App_Start/WebApiConfig.cs`, `Global.asax.cs`, and the project file.

### Inventory results
- **62 of 65** controller source entries inherit `BaseController`.
- The three exceptions are:
  - `BaseIdentity/AccountController.cs` → `Controller`
  - `BaseIdentity/LayoutController.cs` → `Controller`
  - `BaseIdentity/BaseController.cs` → `Controller` (the base class itself)
- Across the 65 fetched controller files, the attribute scan found **no visible `[Authorize]` or `[AllowAnonymous]` attributes**.
- The Web API route configuration enables attribute routing and the conventional `api/{controller}/{id}` route. No fetched controller class was an `ApiController`; this inventory is consistent with no Web API controller among the 65 MVC project Compile entries. It does not rule out dynamically loaded/other assemblies or endpoints outside this project.
- The CRUD-style controllers commonly show paired `[HttpPost]` and `[ValidateAntiForgeryToken]` attributes for create/edit/delete and related POST handlers. The scan does not establish complete CSRF protection for AJAX requests because the helper is a compiled dependency and browser/network behaviour has not been tested.
- Explicit `[HttpGet]` attributes were not found in the scanned attribute set. Many read actions therefore rely on MVC's default action selection; exact verb acceptance must be established from each method signature and route/action map rather than inferred from this attribute scan.
- This scan found no explicit endpoint-level authorization attributes. BaseController's menu/CRUD check is inherited application code, but prior source review identified fail-open exception handling and an AJAX-header branch that does not deny missing-menu-permission requests. AccountController and LayoutController do not inherit that code.

### Security interpretation
1. Do not treat the 62/65 BaseController inheritance ratio as proof that those actions are protected. The inherited authorization implementation is not a robust endpoint policy and has identified fail-open branches.
2. AccountController's login/register/signout actions and LayoutController actions are outside BaseController initialization/action checks. Their effective exposure still depends on IIS, middleware and action behaviour, which was not tested.
3. The absence of visible `[Authorize]` attributes means this source set has no explicit declarative MVC authorization boundary. Do not claim every route is anonymously reachable; that requires HTTP tests against a configured deployment.
4. Anti-forgery attributes on sampled POST actions are useful evidence but do not authorize the actor, enforce tenant/resource ownership, or prove AJAX token propagation.
5. Build a definitive action matrix from every public action method: route, verb, inherited filters, CSRF, actor policy, tenant scope, resource ownership, module entitlement, data sensitivity and negative test. Modern implementation must use explicit policies and deny-by-default resource authorization.

### Status and limitations
- Controller source inventory: **65/65 fetched and statically scanned**.
- Inheritance counts and visible authorization attribute scan: **COMPLETE FOR THE 65 PROJECT COMPILE ENTRIES**.
- Full action-by-action HTTP verb mapping and Razor/AJAX caller reconciliation: **OPEN**.
- Effective IIS/OWIN authorization, deployed endpoint reachability, AJAX CSRF, tenant/resource access and runtime exploitability: **NOT VERIFIED**.
- No build, browser, HTTP, database, runtime or automated security tests run. No application code or database changed. Phase 0/1 remains OPEN.


## Action-method, HTTP verb and view-caller trace (combined batch, 2026-11-26)

### Source evidence rechecked
- `App_Start/FilterConfig.cs`: global filter registration adds only `HandleErrorAttribute`.
- `App_Start/WebApiConfig.cs`: attribute routing enabled; conventional `api/{controller}/{id}` route registered.
- `Global.asax.cs`: registers Web API, MVC filters/routes, bundles, anti-forgery claim identifier and Unity components.
- `Controllers/BaseIdentity/BaseController.cs`: Initialize checks identity name; OnActionExecuting derives controller/action and checks cached menu permission entries. Both outer checks contain broad exception swallowing. If a menu URL is not found, the AJAX-request branch does not call the denial redirect. The implementation is therefore not a deny-by-default endpoint authorization policy.
- `Controllers/BaseIdentity/AccountController.cs`: public action signatures include login GET/POST overloads, register GET/POST overloads, signout and unauthorized. This controller inherits MVC `Controller`, not BaseController.
- `Views/Shared/_Layout.cshtml`: sign-out is rendered as a GET anchor to `/Account/signout`.
- Representative business controllers inspected with line-level method signatures: Student, Invoice and ExamMark.

### Action and request-method observations
- Representative Student, Invoice and ExamMark controllers expose Index, GetGrid, Details, Create, Edit, Delete, DeleteConfirmed and MultiViewIndex actions, plus module-specific child-grid endpoints.
- Create/Edit/DeleteConfirmed mutation overloads carry `[HttpPost]` and `[ValidateAntiForgeryToken]` in the inspected examples. Their GET form/display counterparts are unannotated GET-style overloads.
- Read actions and JSON grids are commonly unannotated MVC actions. Student.GetGrid returns JSON with `JsonRequestBehavior.AllowGet`; its projection includes Student.Password. Invoice and ExamMark grids materialize full DbSets before projection; no paging/tenant predicates are visible in these inspected methods.
- Student child-grid endpoints accept a caller-supplied student ID and query related rows. The earlier parent-child audit found no visible tenant or guardian/actor ownership check in those methods.
- The route config uses conventional MVC routing (previously inspected `{controller}/{action}/{id}`) and the conventional Web API route. Attribute route registration alone does not mean API controllers exist.
- No explicit `[Authorize]` attribute was found in the 65-controller scan. Global MVC filters do not add an authorization filter.

### Findings / modern acceptance criteria
1. Every modern endpoint must declare its HTTP method explicitly; mutations must not be reachable through GET.
2. Enforce authentication and authorization through endpoint/resource policies, not menu presence, UI visibility, or AJAX headers.
3. Resolve tenant and actor from trusted server-side identity; scope parent and child resources before querying or mutating.
4. Replace full-table materialization with tenant-scoped, bounded pagination and credential-free DTO projections.
5. Sign-out must be POST with CSRF protection. Verify all cookie-authenticated mutations, including multipart/AJAX requests, with actual integration tests.
6. Maintain explicit action → route → HTTP verb → policy → tenant/resource rule → DTO/data classification → negative test traceability.
7. API route configuration is not proof of a live API surface. Confirm endpoint assemblies/controllers and deployed route table before declaring the API inventory closed.

### Status and limitations
- Combined action-method trace: **COMPLETE FOR THE REPRESENTATIVE ACCOUNT, STUDENT, INVOICE AND EXAM-MARK FLOWS LISTED ABOVE**.
- All-65 action-by-action method and caller matrix: **OPEN**; the previous 65-file attribute scan was class/attribute inventory, not a full action matrix.
- AJAX token propagation, effective IIS/OWIN filters, deployed route reachability, anonymous access, tenant/resource authorization and runtime exploitability: **NOT VERIFIED**.
- No build, browser, HTTP, database or runtime tests run. No app code/database changed. Phase 0/1 remains OPEN.


## Razor/AJAX caller and upload integration trace (combined batch, 2026-11-26)

### Direct source evidence
- `Views/Layout/HeaderCssJs.cshtml` configures global jQuery `ajaxSetup` only to show/hide the loader. No anti-forgery header or token injection is visible in this shared setup.
- Representative Student and Invoice Create views include `@Html.AntiForgeryToken()`, use multipart `Html.BeginForm`, and invoke `@Html.StarkAjaxFormSubmiter(...)`. Student MultiViewIndex also includes an anti-forgery token and the same helper.
- Representative controller mutation overloads use `[ValidateAntiForgeryToken]`. The helper implementation is in the referenced compiled `MicrosoftHelper.dll`; its request serialization, multipart transport, token inclusion and error handling are not available from the inspected source.
- `Views/Student/MultiViewIndex.cshtml` binds Student.Password, RoleId and caller-editable hidden AddedBy/DateAdded/ModifiedBy/DateModified fields. The corresponding Student grid projection includes Password. This confirms a concrete sensitive-field UI/DTO exposure and audit-field overposting surface in the inspected flow.
- `Views/Shared/_Layout.cshtml` renders configurable SchoolName and Footer through `Html.Raw`. Whether only trusted administrators can set these values, and whether they are sanitized on write, is not established by this view inspection.
- The same shared layout directly references uploaded logo files under `~/Uploads`; earlier source inventory found multiple modules save user-provided files into that shared web-root directory.
- Student MultiViewIndex links multiple related grids using a route ID from `ViewBag.IsWorking`. Corresponding controller methods query by supplied parent ID. This is a UI relationship, not proof of server-side parent ownership or tenant isolation.

### Confirmed vs unknown
- Confirmed: server-rendered forms contain anti-forgery tokens in the inspected samples; sampled mutation actions validate them; shared AJAX setup itself does not add a token header.
- Unknown: whether the compiled AJAX helper serializes the hidden token correctly for standard and multipart requests; whether all forms use the same helper; effective CSRF protection on deployed endpoints. Do not label AJAX CSRF as either exploitable or verified until helper behavior and an HTTP integration test are available.
- Confirmed: Student edit UI accepts role/password and client-supplied audit fields; server-side allow-listing and authorization are not visible in the inspected action.
- Confirmed: `Html.Raw` is used for configurable SchoolName/Footer; exploitability depends on write permissions and sanitization, neither established here.
- Confirmed: upload destinations are shared `~/Uploads`; helper's extension/content/size/random-name/path validation is unknown because implementation is in a compiled dependency.
- No upload abuse, CSRF, stored-XSS, authorization or HTTP tests were executed.

### Modern acceptance criteria
1. Use framework-native antiforgery support on every cookie-authenticated state change; cover fetch/AJAX and multipart uploads with integration tests.
2. Replace entity-bound forms with purpose-built request DTOs and explicit allow-lists; derive tenant, actor, role and audit timestamps server-side.
3. Never return credential hashes/secrets in list/detail DTOs or render password fields in administrative grids.
4. Encode configurable text by default; allow sanitized, policy-controlled rich text only where explicitly required.
5. Store uploads outside the public web root or behind authorized download endpoints; validate extension, content signature, size, ownership, malware status and generated storage key.
6. Test parent-child ownership and tenant isolation server-side; never trust a route ID or hidden field as authorization.

### Status
- Representative Razor/AJAX caller trace: **COMPLETE FOR STUDENT, INVOICE AND SHARED LAYOUT SAMPLES**.
- All views/helper call paths: **OPEN**; compiled helper internals and complete view inventory remain unverified.
- Runtime/HTTP/browser tests: **NOT RUN**. Phase 0/1 remains OPEN; no application code or database changed.


## EF relationship integrity and domain-invariant reconciliation (2026-11-26)

### Mapping evidence rechecked
- `SIContext` declares the legacy DbSets and registers the entity maps for the reviewed domains. This confirms the EF6 model surface; it does not establish tenant isolation.
- `InvoiceMap`: Invoice requires Student; PaymentMethod is optional. Student deletion is explicitly non-cascading.
- `TransportMemberMap`: Route is required and configured to cascade delete; User and Student are independently optional.
- `HostelMemberMap`: Room is required and configured to cascade delete; User and Student are independently optional.
- `LibraryMemberMap`: User and Student are independently optional; no exactly-one-owner constraint is expressed in this mapping.
- `MyDocumentMap`: User and Student are independently optional; no exactly-one-owner constraint is expressed in this mapping.
- `StudentAttendanceMap`: Student is required and configured to cascade delete.
- `ExamMarkMap`: Student, ExamTerm, Class, Subject, Section and ExamGrade are required; ExamTerm is configured to cascade delete while the other listed relationships are non-cascading.
- `PromotionMap`: Student, source/destination sessions, current/destination classes, destination section and ExamMark are required; these relationships are configured non-cascading.

### Data integrity risks / decisions required
1. TransportMember, HostelMember, LibraryMember and MyDocument allow both UserId and StudentId to be independently optional. The mappings do not express the intended ownership rule. Modern domain validation must decide whether exactly one owner is required, whether any exceptions exist, and enforce it in both application and database constraints where supported.
2. Cascading delete from TransportRoute to TransportMember and HostelRoom to HostelMember may erase operational history when a parent is deleted. Confirm retention/audit policy; prefer archival/deactivation or restrictive deletes for historical assignments unless an approved rule says otherwise.
3. Cascading StudentAttendance deletion from Student and ExamMark deletion from ExamTerm can remove academic history. Confirm retention and student withdrawal/term archival requirements before carrying forward any cascade behavior.
4. Promotion has several required cross-entity references, but mapping constraints alone do not prove that those references belong to the same tenant, student, class/session context or valid academic progression. Enforce aggregate consistency in a transaction.
5. Invoice's required Student relation and optional PaymentMethod relation do not establish tenant ownership, fee calculation integrity, paid/void/refund lifecycle or immutable financial audit.

### Cross-check against approved Phase 1 requirements
- The Phase 1 register explicitly requires server-side tenant isolation across relationships, files, exports, cache and background jobs; Super Admin-only module allocation; explicit domain rules and negative cross-tenant tests.
- It identifies unresolved attendance session/date and correction semantics, exam grading/publication/correction, promotion eligibility/transactionality, finance posting/reversal/period locking, library copy inventory, transport capacity/effective dates and hostel bed-level occupancy.
- These are requirements gaps, not defects proven by runtime. Preserve them as decision/acceptance items in the fresh rebuild rather than guessing legacy behavior.

### Verification boundary
- Static EF6 mapping inspection only. No MySQL connection, generated SQL, database catalog, migration, cascade execution or transaction test was run.
- No production data/schema was changed. No app code changed. Phase 0/1 remains OPEN.
