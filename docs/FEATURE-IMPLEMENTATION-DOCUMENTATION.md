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
