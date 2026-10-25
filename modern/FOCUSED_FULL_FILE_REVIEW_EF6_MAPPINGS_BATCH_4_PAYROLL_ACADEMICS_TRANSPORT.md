# Junction LMS — Full-File Review: EF6 Mapping Batch 4 (Payroll, Student/Academic Structure, Settings & Transport Membership)

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Twelve complete EF6 mapping files cross-checked against reviewed domain model definitions. Static review only.

## Files reviewed

- `SalaryGradeMap.cs`
- `SalaryPaymentMap.cs`
- `SalaryTypeMap.cs`
- `SectionMap.cs`
- `SessionYearMap.cs`
- `SettingMap.cs`
- `StudentAttendanceMap.cs`
- `StudentMap.cs`
- `SubjectMap.cs`
- `SubjectTypeMap.cs`
- `SyllabusMap.cs`
- `TransportMemberMap.cs`

## Findings

### Payroll and salary setup

- SalaryGrade maps Name and ShortNote with max length 100; SalaryType maps Name with max length 100.
- SalaryPayment requires SalaryGrade, PaymentMethod and LedgerHead (ExpenseId). Cascade delete is enabled from SalaryGrade but disabled from PaymentMethod and LedgerHead. Note is max length 100.
- A required FK to a grade does not guarantee salary calculation correctness, period uniqueness, approval, payment settlement, accounting reconciliation or protection from recalculation after payment. Cascade from SalaryGrade may delete SalaryPayment rows when a grade is deleted; verify SQL migration behavior and ensure posted payroll history is not destructively removed.
- Target payroll must define a period and unique employee-period identity, effective-dated salary terms, server-side arithmetic, approval workflow, payment idempotency, reversals and immutable audit history. Monetary precision/currency should be explicit.

### Academic structure and destructive cascades

- Section requires Class and Teacher (User); cascade delete is enabled from Class and disabled from Teacher. SectionName max 50 and Note max 500.
- Subject requires SubjectType, Class and Teacher; cascade delete is enabled from Class and disabled from SubjectType and Teacher. SubjectName max 100, SubjectCode max 50, AuthorName max 100, PassMark and FullMark are mapped as strings max 50, Note max 200.
- Syllabus requires Class, Subject and RunningYear (SessionYear); cascade delete is enabled from Class, disabled from Subject and SessionYear. Title max 100, SyllabusFile max 100, ExtraNote max 500.
- Student requires Guardian, Role, Gender, Class and Section. All these shown relationships disable cascade delete. Student profile fields include Password (max 100), Email (max 50), PhoneNumber (max 15), RollNumber/RegistrationNo (max 100), and other bounded contact/profile fields.
- StudentAttendance requires Student and enables cascade delete from Student. This is a potentially destructive lifecycle choice for historical attendance; target design should preserve academic records through controlled archival/retention, not accidental cascade deletion.
- Subject PassMark/FullMark strings require parsing/validation in legacy code and are unsuitable as typed numeric rules in the modern domain. Student's required Class and Section FKs do not guarantee that the selected Section belongs to that Class; enforce this cross-record invariant.
- Syllabus's required Class, Subject and SessionYear references do not ensure that the Subject belongs to that Class or that the session is active/valid. Enforce academic consistency and define the active session explicitly.

### Session and settings

- SessionYear maps Name (max 50) and Details (max 100); no active/default-session uniqueness is expressed in this mapping.
- Setting maps SettingKey (100), SettingValue (500) and SettingGroup (100). No unique key scope is expressed in the mapping.
- Do not treat generic SettingValue as a secret store. Define whether settings are platform-level or tenant-level, enforce unique keys within that scope, validate values by setting type, and keep secrets in a dedicated secret-management mechanism.

### Transport membership

- TransportMember requires TransportRoute and enables cascade delete from that route. User and Student references are both optional.
- The mapping does not enforce exactly one of UserId/StudentId, tenant alignment, seat capacity, route eligibility or effective dates. Route deletion may cascade to membership history; confirm actual database behavior and protect historical assignments in the target design.

## Target design controls

1. Centralize identity credentials; Student profile must not own a password field.
2. Validate Class–Section and Class–Subject consistency and session applicability in every relevant command.
3. Avoid cascading deletion of attendance, payroll and other financial/academic history; use audited archival and explicit retention.
4. Use typed numeric values and currency/precision for marks and money, with server-side validation.
5. Define payroll periods, approvals, idempotent posting and reversal records.
6. Scope settings explicitly by platform or tenant; never store secrets in generic settings.
7. Enforce exactly-one-principal ownership and capacity/eligibility for transport memberships.
8. Verify legacy SQL constraints and actual runtime behavior before asserting that a constraint is absent.

## Verification limits and progress

Mapping review is now **48/61** files across batches 1–4. No build, tests, HTTP calls, database connection, migration or catalog query was performed. Weighted audit baseline remains **44% complete / 56% remaining**.
