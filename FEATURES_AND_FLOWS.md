# Features and Workflows — Initial Inventory

## Scope
This is a source inventory based on controller naming and EF entity sets. A controller or table indicates code/schema presence, not that a feature is complete, accessible, or working in production.

## Feature areas observed
| Area | Controller/entity examples | Workflow to inspect |
|---|---|---|
| Accounts and access | Account, Base, Role, RoleUser, Menu, MenuPermission | Sign-in/out, password lifecycle, role assignment, permission checks |
| Dashboard | Home, Dashboard | Role-specific summaries and dashboard query scope |
| Students and guardians | Student, Guardian, GuardianRelation | Admission, guardian association, profile updates, record visibility |
| Staff and visitors | User, Visitor, Designation, Gender | Staff lifecycle, visitor registration, HR data access |
| Academic setup | Classes, Section, Subject, SubjectType, SessionYear, Syllabus, ClassRoutine | Session setup, class/section assignment, timetable |
| Attendance | StudentAttendance, UserAttendance | Marking, correction, reporting, duplicate prevention |
| Assignments | Assignment | Creation, publishing, submission/attachment behavior (to verify) |
| Examinations | ExamTerm, ExamSchedule, ExamAttendance, ExamMark, ExamGrade, ExamSuggestion | Scheduling, attendance, marks, results and validation |
| Promotion/certificates | Promotion, CertificateType | Promotion eligibility, approval, certificate generation |
| Fees and accounting | FeesHead, Invoice, PaymentMethod, LedgerHead, Income, Expense, SalaryPayment | Billing, payments, balances, audit trail and reconciliation |
| Library | LibraryBook, LibraryMember, LibraryIssueAndReturn | Catalog, issuing, returns, overdue handling |
| Transport | TransportVehicle, TransportRoute, TransportMember | Route/vehicle setup and student/staff allocation |
| Hostel | HostelType, Hostel, HostelRoom, HostelMember | Room capacity and resident allocation |
| Communications | Notice, News, Holiday, Event, Notification, EmailMessage, EmailMember, EmailAttachment | Audience targeting, delivery status, attachment security |
| Documents | MyDocument | Upload, download, ownership and authorization |
| Settings/reference data | AppSetting, Setting, Language and master-data controllers | Configuration changes and access restrictions |

## Workflow mapping template
For each workflow, document:
1. Actor and required permission.
2. Entry point (route/controller/action).
3. Input model and validation.
4. Database reads/writes and transaction boundaries.
5. Side effects (email, notification, files, payment).
6. Success/failure behavior and error handling.
7. Audit/logging requirements.
8. Tests and evidence.

## Priority workflows for detailed tracing
1. Authentication, user creation, role assignment and menu/action authorization.
2. Student admission and guardian linkage.
3. Academic session/class/section assignment.
4. Attendance entry and corrections.
5. Examination marks, result calculation, promotion and certificates.
6. Invoice/payment and finance reconciliation.
7. File upload/download and document permissions.
8. Email/notification dispatch.

## Product questions
- Which modules are actively used today, and which are dormant?
- Who are the user roles (administrator, teacher, student, guardian, accountant, librarian, transport/hostel staff)?
- Are multiple schools/organizations supported in one installation?
- Which user-facing languages and accessibility requirements are required?
- Which workflows currently cause the most operational pain?
