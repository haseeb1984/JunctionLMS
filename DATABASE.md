# Database — Initial Inventory

## Sources
- EF context: `SeekerGateway.DataAccess/1 EF/SIContext.cs`
- SQL schema/script: `db script.sql`
- Configured EF connection name: `SIConnectionString` in `SeekerGateway/Web.config`

This document records the EF model inventory visible in the context. It is not a verified production schema or data dictionary. Table/column types, nullability, indexes, constraints, delete behaviors, and EF-to-SQL parity must be reconciled.

## Entity sets observed in SIContext
- Identity/access: Role, User, RoleUser, Menu, MenuPermission
- Configuration/academic calendar: AppSetting, Setting, Language, SessionYear
- Staff/reference data: Designation, Gender, SalaryGrade, SalaryType, PaymentMethod, GuardianRelation, SubjectType, ExamGrade, MDay
- Academic structure: Classes, Section, Subject, Syllabus, ClassRoutine
- Student/guardian: Student, Guardian
- Attendance/learning: UserAttendance, StudentAttendance, Assignment
- Exams/progression: ExamTerm, ExamSchedule, ExamSuggestion, ExamAttendance, ExamMark, Promotion, CertificateType
- Library: LibraryBook, LibraryMember, LibraryIssueAndReturn
- Transport: TransportVehicle, TransportRoute, TransportMember
- Hostel: HostelType, Hostel, HostelRoom, HostelMember
- Communications: Notice, News, Holiday, Event, Notification, EmailAttachment, EmailMember, EmailMessage
- Finance/HR: SalaryPayment, LedgerHead, Income, Expense, FeesHead, Invoice
- Documents/visitors: MyDocument, Visitor

Names above follow the context's DbSet/property names; some pluralization and legacy spelling (for example `Classess`, `Syllabuss`, `Newss`) exist in source and should not be normalized without checking conventions and compatibility.

## Known relationships indicated by mappings / SQL script
The SQL script contains foreign-key constraints across core entities, including student-to-class/section/guardian/role, staff-to-designation/gender/role/salary settings, attendance-to-student/user, class-to-section/subject/syllabus, library loans to book/member, transport members to routes/students/users, finance records to payment/session/student-related entities, and role/menu permission relationships. This is a partial, high-level summary; generate a complete relationship inventory from the full SQL script and mapping classes.

## Required next steps
1. Extract every `CREATE TABLE`, primary key, foreign key, index, default and check constraint from `db script.sql`.
2. Enumerate model properties and fluent mappings for each entity.
3. Compare EF model vs SQL script, noting missing tables/columns, type mismatches, required/optional relationships, and delete cascades.
4. Identify sensitive data (student records, guardians, staff, financial data, documents) and document access/retention requirements.
5. Verify whether migrations are used and whether the script matches the actual deployed database.
6. Plan a repeatable backup and restore test before schema changes.
7. Do not run destructive migrations against production. Test against a restored copy first.

## Data safety
- Never place real student/staff data or production credentials in this repository's documentation.
- Database migrations must include preconditions, backup point, post-migration validation, and rollback/restore guidance.
