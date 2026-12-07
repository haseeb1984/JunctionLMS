# JunctionLMS / SeekerGateway — Project Context

> Source-based project map, reviewed 2026-11-13. This documents the existing enterprise application and a possible modernization path; it does not imply the application is non-working.

## Purpose
Enterprise education management solution with student, teacher, attendance, examinations, fees, library, hostel and administration workflows.

## Stack and dependencies
- ASP.NET MVC / C# solution.
- Solution file: `SeekerGateway.sln`.
- SQL Server and Entity Framework data access.
- Existing project format targets .NET Framework 4.5.1 in the inspected solution.
- Legacy Visual Studio/MSBuild project structure; no modern `requirements.txt` applies.

## Architecture
```mermaid
flowchart TB
 U[Students / Teachers / Admin / Staff] --> WEB[ASP.NET MVC web application]
 WEB --> C[Controllers]
 C --> S[Application / business services]
 S --> R[Repository layer]
 R --> D[Data access / Entity Framework]
 D --> DB[(SQL Server)]
 C --> V[Views / UI]
 S --> MOD[Education modules]
 MOD --> ST[Students / Teachers]
 MOD --> AT[Attendance / Exams]
 MOD --> FE[Fees / Finance]
 MOD --> LI[Library / Hostel]
 MOD --> AD[Administration]
```

## Flow
1. User authenticates and opens an authorized module.
2. MVC controller validates the request and delegates business logic.
3. Services coordinate domain operations.
4. Repository/data-access layer reads or writes SQL Server through Entity Framework.
5. Controller returns the relevant view/result.

## Feature inventory

The complete module-level inventory is maintained in [FEATURES.md](FEATURES.md). Source-tree/controller evidence includes:

- Identity and application administration: accounts, users, roles, role assignments, menus, menu permissions, dashboard/layout, application settings.
- People: students, guardians, staff/users and visitors.
- Academic setup: classes, sections, subjects, subject types, session years, routines/timetables, assignments and syllabi.
- Attendance: student attendance and user/staff attendance.
- Examinations: terms, schedules, attendance, marks, grades, suggestions, certificate types and student promotion.
- Finance: fee heads, invoices, income, expenses, ledger heads, salary payments, salary grades/types and payment methods.
- Library: books, members, issue and return.
- Hostel: hostels, types, rooms and members.
- Transport: routes, vehicles and members.
- Communication/content: email members/messages/attachments, news, notices, events, holidays and notifications.
- Documents and masters: document/file manager plus designation, gender, guardian relation, language and other master records.
- Persistence: Entity Framework models/mappings, SQL Server and an initial migration.

Controller/model presence is documented as a code-backed module surface; detailed per-action permissions, business rules and integrations remain subject to direct source verification.

## Roadmap
1. Inventory supported Visual Studio, MSBuild, .NET Framework and SQL Server versions.
2. Add automated build and smoke-test pipeline using a compatible Windows runner.
3. Add integration tests around repositories and core student/fee/attendance workflows.
4. Review authentication, role authorization, validation and audit logging across controllers.
5. Plan staged modernization: dependency inventory, framework upgrade feasibility, then API/UI separation only where justified.
6. Document database schema, migrations/backup and deployment procedure.

## Gaps and verification register
- The inspected solution targets legacy .NET Framework 4.5.1; assess OS/runtime support and security patch implications.
- No dedicated automated test suite was identified in the repository tree.
- Verify authorization and tenant/organization boundaries for all controllers and repository queries.
- Record current build instructions and required Visual Studio/MSBuild workloads.
- Modernization is a roadmap, not a statement that existing functionality is broken.
