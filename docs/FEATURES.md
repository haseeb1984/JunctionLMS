# JunctionLMS / SeekerGateway — Implemented Feature Register

> Reconciled against the solution tree, MVC controller inventory, Entity Framework models/mappings and existing project context. This is a source inventory, not a fresh runtime test report. Feature areas are listed at the level evidenced by controllers and domain entities; exact per-action rules should be checked in the relevant controller.

## Platform architecture
- ASP.NET MVC / C# application in `SeekerGateway.sln`.
- Separate SeekerGateway web, Models, DataAccess and Repository projects.
- SQL Server persistence through Entity Framework.
- Entity Framework model mappings and an initial migration.
- MVC routing, bundles, authentication startup and Unity dependency-injection configuration.
- Legacy Visual Studio/MSBuild project format targeting .NET Framework 4.5.1.

## Identity, roles and application navigation
- Account and user management.
- Role and user-role management.
- Menu management.
- Menu-permission management.
- Application layout and dashboard/home surfaces.
- Application settings and general settings.
- Designation, gender, guardian relation, language, session year and other master-data management.

### Authentication implementation details (source-verified)
- OWIN cookie authentication is configured with the application-cookie authentication type and `/Account/login` as the login path.
- The login action checks the submitted username/password against active and login-enabled user records, then issues Name, Role and SID claims and signs in through the OWIN cookie middleware.
- The role claim is populated from the first related `RoleUser` entry; this is a single-role selection behavior in the reviewed login action.
- A registration action exists and assigns the newly created account the fixed role ID 1. The action does not visibly establish the remaining required profile fields in the reviewed code path; successful registration therefore depends on the actual model/database constraints and must not be described as a complete self-service onboarding flow without runtime verification.
- Third-party Microsoft, Twitter, Facebook and Google authentication providers appear only as commented configuration examples; they are not enabled by the reviewed startup configuration.
- Global MVC filters register `HandleErrorAttribute` only. This is an implementation detail, not a substitute for the action-level authorization and anti-forgery checks documented in the security register.

## Students, guardians, staff and visitors
- Student records and administration.
- Guardian records and guardian relationships.
- User/staff records and administration.
- Visitor records.
- Student-related data models include class/section/session relationships and attendance associations.

## Academic structure and learning operations
- Class management.
- Section management.
- Subject management.
- Subject-type master data.
- Class routine/timetable records.
- Assignment management.
- Syllabus management.
- Session-year management.

## Attendance
- Student attendance management.
- User/staff attendance management.
- Attendance domain models and data mappings.

## Examinations, grading and progression
- Exam terms.
- Exam schedules.
- Exam attendance.
- Exam marks.
- Exam grades.
- Exam suggestions.
- Certificate types.
- Student promotion workflow.
- Related exam master data and mappings.

## Fees, accounting and payroll
- Fee-head management.
- Invoice management.
- Income records.
- Expense records.
- Ledger-head management.
- Salary payment records.
- Salary grade and salary type master data.
- Payment-method master data.
- Accounting entities and Entity Framework mappings.

## Library
- Library book records.
- Library member records.
- Library issue and return records.

## Hostel
- Hostel management.
- Hostel type records.
- Hostel room records.
- Hostel member records.

## Transport
- Transport route records.
- Transport vehicle records.
- Transport member records.

## Communication, notices and documents
- Email member management.
- Email message management.
- Email attachment management.
- News management.
- Notice management.
- Event management.
- Holiday management.
- Notification management.
- My Document/file-manager workflow.

## Other master and operational records
- App settings and settings.
- Promotion records.
- Certificate-type, exam-grade, salary-grade, salary-type and payment-method masters.
- Gender, language, guardian-relation, designation, subject-type and session-year masters.

## Evidence and scope notes
- The controller inventory confirms the module surfaces listed above; the model/mapping inventory confirms corresponding domain and persistence structures.
- A controller/entity existing in the repository proves a code path or data model exists, not that every conceivable workflow, report, notification channel or integration is present.
- Do not add unsupported claims such as parent portal, online payment gateway, biometric attendance, transport GPS tracking, SMS provider, mobile app or multi-tenant SaaS unless verified in source.
- The application is owner-reported as working; modernization and test coverage items belong in the roadmap, not as claims that existing modules are broken.
