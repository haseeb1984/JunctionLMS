# JunctionLMS / SeekerGateway — Feature & Implementation Documentation

> Source audited: `haseeb1984/JunctionLMS`, branch `main`. This is a legacy ASP.NET MVC / Entity Framework application. Feature names below are derived from checked-in model and migration inventory; where controller/workflow evidence was not located, implementation status is marked schema/model evidenced rather than assumed complete.

## 1. Product architecture
A school/education administration system under the SeekerGateway solution. The repository contains .NET Framework project layers for web application, domain models, repository/data access, Entity Framework migration and SQL-backed persistence. It includes role/menu permission entities, a broad set of academic, finance, HR, communication, library, transport and hostel models.

## 2. Roles and actors
The model layer includes User, Role, RoleUser, Menu and MenuPermission. Expected actors include school administrator, academic/section staff, teacher, student, guardian, finance staff, HR/payroll staff, librarian, transport/hostel operator. Exact per-role action matrix must be verified from menu-permission seed/config and controller authorization; entity presence alone does not prove each screen is enabled.

## 3. Module inventory and likely workflows
- **Student/guardian:** student records, guardian relationships, gender, class/section/session-year and student attendance.
- **Academic setup:** classes, sections, subjects/subject types, syllabus, class routines, assignments, promotions and session-year configuration.
- **Examinations:** exam terms/schedules, attendance, marks, grades and exam suggestions.
- **Fees and finance:** fee heads, invoices, payment methods, income, expenses, ledger heads and financial records.
- **HR/payroll:** designations, salary grades/types, salary payments and user attendance.
- **Library:** books, library members, issue/return records.
- **Transport:** routes, vehicles and transport membership.
- **Hostel:** hostel types, hostels, rooms and hostel membership.
- **Communication/content:** events, holidays, notices, news, notifications, email messages/members/attachments and documents.
- **Administration:** users, roles, menu permissions, app settings and system settings.

Typical academic workflow: configure session/class/section/subject; register student and guardian; assign section; record attendance; create syllabus/routine/assignments; schedule exam; record marks/grades; produce student academic records. This is a domain workflow inferred from model relationships, not a claim that every transition is verified in UI.

Finance workflow: configure fee heads/payment methods; issue invoice; record income/expense/payment; reconcile ledger. Payroll workflow: configure designation/salary type/grade; record attendance; create salary payment. Library/transport/hostel workflows follow issue-return, route-vehicle assignment and room/member allocation models.

## 4. Settings and configuration
AppSetting, Setting, SessionYear, Menu, MenuPermission, Role and RoleUser models indicate system-level settings, active academic year, navigation and permission configuration. Legacy ASP.NET configuration and EF migration/config files define database connection and schema. Exact production connection strings must remain outside documentation and source control.

## 5. Database and integration
Entity Framework models/migration define relational entities for students, guardians, classes, sections, subjects, exams, attendance, finance, HR, library, transport, hostel, events and communication. Repository layer includes BaseRepository/IBaseRepository and data-access project. A large initial migration is checked in. No modern external API integration inventory should be assumed from model names alone.

## 6. Automation and financial rules
The repository model inventory establishes fee, invoice, income, expense, salary and payment records, but detailed commission, recurring billing, payroll formulas, late-fee rules, automated promotion or payment-gateway rules require controller/service and database procedure verification. No commission engine is evidenced by the inspected model list.

## 7. Errors and edge cases
- Legacy .NET Framework/EF stack may require compatible IIS/.NET Framework runtime and SQL Server version.
- Academic records should be scoped by active session year and class/section.
- Guardian/student relationships and role/menu permissions require integrity checks.
- Marks/grades should validate exam schedule, student and subject associations.
- Fee/payment records need duplicate-payment and reversal checks.
- Library issue/return, hostel capacity and transport seat allocation need boundary tests.
- Older bundled JavaScript/CSS libraries require security and compatibility review.
- Do not infer complete workflows from models alone.

## 8. Implementation and testing status
**Evidence found:** substantial model/domain layer, EF initial migration, repository abstraction and legacy ASP.NET MVC solution assets. A modern automated test suite or current CI verification was not established from the inspected repository listing. Before representing every module as fully working, inspect controllers/views, permission seeds, stored procedures and deployable solution configuration; run build, database migration and role-based workflow tests on compatible infrastructure.


---

## 9. Repository re-audit — 2026-12-06

**Audited main snapshot:** `main` at `59ad3c25884d1ececf41bce58a04395e5e523b76`. Reviewed the legacy MVC authentication/authorization path, user/student controllers and models, upload call sites, Web.config, EF6 data access, open pull requests and the active MySQL/modern-rebuild work branch. No production IIS site or database was accessed. A non-empty database password is present in the tracked main-branch `SeekerGateway/Web.config`; its value is deliberately not reproduced here.

### Additional findings — legacy SeekerGateway

| Priority | Finding | Evidence and impact | Recommended resolution |
|---|---|---|---|
| **P0 — credential exposure** | A database password is committed in the public repository | `SeekerGateway/Web.config` contains a SQL Server connection string with a non-empty password. Treat the credential as exposed even if it was intended for an old/test database. Anyone with repository access can retrieve it, including from Git history. | If the credential is or was valid, rotate it immediately and review database access logs. Remove secrets from current config and Git history; load them from protected deployment configuration/secrets. Use a least-privilege DB login. |
| **P0 — authentication security** | Legacy user passwords are stored and compared as plaintext | `AccountController.login()` queries `Users` using `Password == password`; `AccountController.register()` assigns the submitted password directly to `User.Password`; `UserController` creates/edits full User entities without a hashing service. The User model has a plain string Password property and no password-hash migration. A database leak exposes reusable passwords. | Introduce a supported password hasher, migrate existing values through a controlled reset/rehash flow, never return password fields, and enforce lockout/rate limits and generic login failures. |
| **P0 — sensitive data disclosure** | User and student grid JSON responses include password fields | `UserController.GetGrid()` serializes `c.Password`; `StudentController.GetGrid()` also serializes `c.Password`, and both return JSON with `JsonRequestBehavior.AllowGet`. This exposes stored credentials to any caller who can reach those actions under the current custom ACL. | Remove Password from every DTO/query/view response, invalidate exposed credentials, and add regression tests that assert password/hash fields never appear in JSON or HTML. |
| **P1 — authorization bypass** | Custom menu ACL can fail open on exceptions and explicitly skips denial for unlisted AJAX actions | `BaseController.OnActionExecuting()` wraps the entire permission evaluation in `catch (Exception) { }`; an exception in role parsing, menu-cache loading or permission lookup lets the action continue. In the branch where no role/user menu permission is found, `IsThisAjaxRequest() == true` does not call `UnAuthoRedirect()`, so the AJAX action proceeds. A missing menu entry also bypasses the outer check. | Replace the custom menu check with explicit server-side authorization attributes/policies on every action. Default deny on missing permission or any evaluation error; do not exempt AJAX requests. Add tests for unknown menu entries, malformed role context, cache/DB failures and AJAX calls. |
| **P1 — registration broken** | Public registration does not populate required User fields and assigns the role link before the database-generated user ID exists | `AccountController.register()` sets only `UserName` and `Password`, although the User model marks FullName, DesignationId, Phone, GenderId, RoleId, Email, DateOfBirth, DateOfJoining, SalaryGradeId and SalaryTypeId as required. It then sets `RoleUser.UserId = user.Id` before `SaveChanges()` generates the user ID. EF validation/foreign-key enforcement can reject registration. | Replace FormCollection with a validated registration view model, set only approved fields, create the user first and assign the role through a tracked relationship or after the generated ID exists. Add an end-to-end registration test. |
| **P1 — production configuration** | Main Web.config enables detailed errors and debug compilation on an unsupported legacy target | `SeekerGateway/Web.config` sets `customErrors mode="Off"`, `compilation debug="true"`, `trust level="Full"` and targets .NET Framework 4.5.1. Detailed exception output can disclose paths/configuration, debug mode adds production overhead, and 4.5.1 is long out of support. | Use a production Web.config transform with custom errors enabled, debug disabled, least-required trust and a supported .NET Framework target (prefer 4.8 where compatible). |
| **P2 — upload security verification** | Upload controllers delegate to an opaque helper without visible type/size validation | Student, user, email-attachment and document controllers pass `HttpPostedFileBase` directly to `MicrosoftHelper.MSHelper.StarkFileUploaderCSharp()`. The helper is supplied as a compiled DLL; the repository call sites do not enforce an extension/MIME/magic-byte allowlist, size limit, generated object name or malware scan. | Replace or wrap the helper with reviewed upload code: strict allowlist, size limits, content sniffing, generated names, storage outside executable web paths, malware scanning and download authorization. |
| **P2 — error disclosure** | CRUD actions return raw exception messages to the caller | Several controllers, including Student, User and MyDocument, catch exceptions and append `ex.Message` to their HTTP response. SQL/EF errors can reveal schema, paths and implementation details. | Return stable user-facing errors and log detailed exceptions server-side with correlation IDs. |

### Current modern rebuild and open-branch status

The repository's current `main` still contains the legacy ASP.NET MVC 5 / EF6 / SQL Server application. The modern rebuild and MySQL work are in open, dependent pull requests rather than merged main-branch functionality:

- [PR #4 — modern rebuild foundation](https://github.com/haseeb1984/JunctionLMS/pull/4) is an open draft. Its original `modern/rebuild-foundation` snapshot contains a health/root-only ASP.NET Core API and a React demo UI. The UI's student list is hard-coded in browser state; adding a student changes only React state and explicitly reports that it is temporary/not saved.
- [PR #5 — Phase 1 discovery](https://github.com/haseeb1984/JunctionLMS/pull/5), [PR #6 — legacy MySQL local setup](https://github.com/haseeb1984/JunctionLMS/pull/6) and [PR #7 — architecture/roadmap docs](https://github.com/haseeb1984/JunctionLMS/pull/7) are also open. PR #6 is based on the Phase 1 work branch, which itself is based on the modern rebuild branch; these changes are not present in main.
- On the PR #6 work branch, the modern API has a stronger security foundation: cookie flags, a fallback authenticated-user policy, antiforgery middleware, tenant-claim validation and deny-all bootstrap stores. However, `DenyAllTenantMembershipStore` rejects every tenant membership until a persistent authoritative store is implemented; `DenyAllTenantModuleEntitlementStore` keeps all modules disabled. The API has no persistent Identity store or login/registration endpoints; the Identity persistence document explicitly says design only.
- The PR #6 React UI remains demo-only and is not connected to the API/database. Its MySQL EF Core executable is an isolated compatibility spike, not the LMS's production persistence layer.
- The MySQL conversion guide on PR #6 states that `01-create-schema.sql` is a first-pass schema-only conversion (61 tables, 544 columns and 91 foreign keys), has not been executed against MySQL, and excludes all legacy data rows. Data import/conversion remains unfinished. The local guide also uses a root/blank-password placeholder; that is local-development documentation, not an acceptable production DB identity.
- The latest PR #6 runs inspected were [Legacy SeekerGateway build 47555745475](https://github.com/haseeb1984/JunctionLMS/actions/runs/47555745475) and [Modern scaffold build 47555745451](https://github.com/haseeb1984/JunctionLMS/actions/runs/47555745451); both concluded failure. All modern jobs and the legacy build job report no steps/log URL, and the step/log retrieval returned no diagnostic evidence. This does not prove a compiler/test command failed; the exact failure stage remains unknown.

### Release assessment

Do not treat the current main branch as a secure modern LMS. The highest-priority legacy blockers are the committed DB credential, plaintext password storage/JSON exposure and fail-open menu authorization. The modern rebuild is a promising isolated foundation, but its identity persistence, authoritative tenant membership/entitlements, actual academic modules, database-backed UI workflows, data migration and successful CI evidence are still required before it can replace the legacy application.
