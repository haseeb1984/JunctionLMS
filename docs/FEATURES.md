# JunctionLMS / SeekerGateway — Implemented Feature Register

> Scope: capabilities evidenced by the repository structure and existing project documentation. This is an inventory, not a claim that every edge case has been freshly tested. The application is owner-reported as working; planned upgrades are not classified as broken functionality.

## Platform and architecture
- ASP.NET MVC / C# web application.
- Solution organized through Models, DataAccess and Repository layers.
- SQL Server persistence through Entity Framework.
- MVC controller-to-view request/response structure.
- Legacy Visual Studio/MSBuild project format targeting .NET Framework 4.5.1.

## Education and administration modules
- Student administration.
- Teacher administration.
- Attendance workflows.
- Examination workflows.
- Fees and finance workflows.
- Library management.
- Hostel management.
- Administrative operations across the education application.

## Runtime boundaries
- SQL Server is the persistence platform.
- Entity Framework is the data-access integration.
- No Python requirements manifest applies to this .NET solution.
- Exact controller actions, role matrix, entity fields, reports, notifications, import/export formats and business rules must be documented from the corresponding source files before being described as implemented.

## Verification note
This register captures every feature area currently evidenced in the reviewed project map. It deliberately does not invent sub-features such as online payments, parent portals, transport, timetable, SMS, biometric attendance, or specific report/export formats without source evidence.
