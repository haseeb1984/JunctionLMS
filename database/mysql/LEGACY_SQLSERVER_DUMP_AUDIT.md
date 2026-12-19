# Legacy SQL Server Dump Audit (MySQL Conversion Input)

## Scope and method

Static inventory of the checked-in `db script.sql` and EF6 initial migration. This report does not copy user/password values from the dump and does not claim that the dump is executable on MySQL.

## Inventory summary

- Application tables in SQL dump: **61** (plus the EF `__MigrationHistory` table).
- EF6 initial migration table declarations: **61**.
- Foreign-key constraints found in the SQL dump: **91**.
- Foreign-key declarations found in the EF migration: **91**.
- INSERT statements: **332**, across **36** tables (including `__MigrationHistory`).
- `IDENTITY_INSERT` ON statements: **35**.
- SQL Server binary date casts such as `CAST(0x... AS DateTime)`: **44**.
- Unicode string prefixes (`N'...'`): **468**.
- `GO` batch separators: **371**.

## Table/data statement inventory

| Table | INSERT statements |
|---|---:|
| `LibraryBook` | 3 |
| `LedgerHead` | 0 |
| `Language` | 3 |
| `HostelType` | 5 |
| `Role` | 16 |
| `Menu` | 92 |
| `MDay` | 0 |
| `PaymentMethod` | 4 |
| `Notification` | 0 |
| `CertificateType` | 6 |
| `__MigrationHistory` | 1 |
| `EmailMessage` | 0 |
| `Gender` | 4 |
| `FeesHead` | 0 |
| `ExamGrade` | 9 |
| `Designation` | 10 |
| `Holiday` | 0 |
| `GuardianRelation` | 9 |
| `TransportVehicle` | 4 |
| `TransportRoute` | 3 |
| `Visitor` | 3 |
| `SubjectType` | 4 |
| `Setting` | 0 |
| `SessionYear` | 4 |
| `SalaryGrade` | 4 |
| `News` | 4 |
| `SalaryType` | 4 |
| `SalaryPayment` | 0 |
| `User` | 5 |
| `Guardian` | 3 |
| `Expense` | 0 |
| `ExamTerm` | 0 |
| `EmailMember` | 0 |
| `EmailAttachment` | 0 |
| `AppSetting` | 3 |
| `Notice` | 3 |
| `Income` | 0 |
| `Event` | 0 |
| `Hostel` | 3 |
| `HostelRoom` | 3 |
| `Classes` | 3 |
| `UserAttendance` | 0 |
| `MenuPermission` | 92 |
| `RoleUser` | 3 |
| `Section` | 4 |
| `Subject` | 0 |
| `Assignment` | 0 |
| `ExamSuggestion` | 0 |
| `ExamSchedule` | 0 |
| `ClassRoutine` | 0 |
| `Student` | 3 |
| `Syllabus` | 0 |
| `TransportMember` | 3 |
| `StudentAttendance` | 0 |
| `MyDocument` | 3 |
| `ExamAttendance` | 0 |
| `ExamMark` | 0 |
| `Invoice` | 0 |
| `HostelMember` | 3 |
| `LibraryMember` | 3 |
| `Promotion` | 0 |
| `LibraryIssueAndReturn` | 3 |

A zero here means no explicit `INSERT [dbo].[Table]` statement was found for that table in this dump; it does not mean that application workflows never populate it.

## Conversion risks

1. This is SQL Server DDL/DML: bracket-quoted identifiers, `GO`, `IDENTITY(1,1)`, `nvarchar`, SQL Server index/constraint syntax, and `IDENTITY_INSERT` are not a drop-in MySQL script.
2. 44 date values are represented as SQL Server binary date casts and require semantic conversion, not a blind text replacement.
3. The dump includes user-related rows (`User`, `Student`, and role/permission tables). Treat those as sensitive; do not publish values or import them into shared environments without authorization and a password/authentication review.
4. `__MigrationHistory` is SQL Server EF migration metadata. Do not blindly import it into a MySQL EF6 database; its model blob and provider/schema assumptions need separate handling.
5. The login action compares `UserName` and `Password` directly and builds its role claim from the user's first `RoleUser` relation. The legacy design therefore appears to store/compare passwords as plain text and can fail if the user has no role-link row. This needs a security review; do not publish or reuse credentials from the dump.
6. `UserController.GetGrid` originally included `c.Password` in its JSON result. This exposure has now been removed from `UserController.GetGrid` and the matching Employee grid column/header on branch `work/legacy-mysql-local-setup`. Verify the grid column alignment in a running app; other endpoints and views still require a repository-wide password-exposure audit.
7. The `User` entity requires related Designation, Gender, Role, SalaryGrade, and SalaryType records, in addition to core fields. A valid local login seed must satisfy those foreign keys and include a `RoleUser` relation.
8. The EF migration and dump both describe a broadly matching table inventory, but that alone does not validate MySQL column types, index lengths, foreign-key engine compatibility, cascade behavior, or application queries.

## Initial schema-only conversion created

`database/mysql/01-create-schema.sql` is now a first-pass schema-only conversion generated from the dump. Static comparison confirmed:

- 61/61 application tables present.
- 544/544 source columns matched by table and column name.
- 61/61 primary keys present.
- 91/91 foreign keys match the source table/column/reference pairs, including the source's `ON DELETE CASCADE` settings.
- No row INSERTs or `__MigrationHistory` table are included.

This is a structural text comparison only. It does **not** prove that MySQL accepts the DDL or that MySQL runtime semantics exactly match SQL Server. The generated file has not been executed against a MySQL server. Validate it against a fresh disposable MySQL database, then compare actual column types, indexes, constraints, and application behavior before considering any real data import.
