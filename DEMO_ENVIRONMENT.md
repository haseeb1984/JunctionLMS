# Junction LMS demo environment

## Purpose
This guide is for an isolated local/development database used to inspect the existing LMS modules and walk through the current role-based menus. It is not a production migration.

## Branding changes
- Junction Systems SVG assets live in `SeekerGateway/Content/branding/`.
- Login branding: Junction LMS, “Powered by Junction Systems”, linking to https://juncsys.com.
- Shared application footer includes the Junction Systems link and retains the legacy software attribution pending written white-label/licensing confirmation.
- No production deployment or database changes have been performed.

## Database setup
1. Create an isolated SQL Server database for development.
2. Restore the repository's existing `db script.sql` into that database; it creates the legacy `dbSeekerGatewaySchool` schema and includes sample/master records.
3. Point a local-only configuration at that database. Do not use the committed privileged SQL login; rotate it if it has ever been active and use a least-privilege local account or integrated security.
4. Run `demo-data.sql` only against that isolated database. It adds idempotent demo Mathematics/English subjects, assignments, a mid-term exam schedule, one sample mark, and a tuition invoice using the base script's seeded class/student/master records.
5. Log in using an existing local demo account from the base database. Credentials are intentionally not repeated here; do not reuse the legacy seed credentials outside an isolated demo environment.

## Roles found in the seed script
- Super Admin
- Admin
- Guardian
- Student
- Teacher
- Accountant
- Librarian
- Receptioniast (spelling retained from source data)
- Staff
- Servent
- Office Management
- Clark
- Marketing
- Office Assistant

The base SQL script contains sample/master records in areas including roles and permissions, classes/sections, students/guardians, library, transport, hostel, notices/news, and documents. Several academic workflow tables such as Subject, Assignment, ExamTerm, ExamSchedule, ExamMark, and Invoice have no seeded rows in the source script; the additive demo script covers a minimal path through these modules.

## Safety and verification
- Never run demo SQL against production.
- No database connection was made during this work, so data insertion has not been executed or verified against a live SQL Server.
- The project targets legacy ASP.NET MVC 5 / .NET Framework 4.5.1. Build and UI smoke tests still need to be run in a compatible Windows/.NET Framework environment.
- The repository's Web.config currently contains a privileged SQL credential and development error settings. Keep secrets out of source control, rotate exposed credentials, and configure safe production error handling before deployment.
