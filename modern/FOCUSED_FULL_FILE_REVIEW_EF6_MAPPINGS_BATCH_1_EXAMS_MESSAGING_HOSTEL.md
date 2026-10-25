# Junction LMS — Full-File Review: EF6 Mapping Batch 1 (Exams, Messaging, Fees, Events, Hostel)

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** 12 complete EF6 mapping source files read from `SeekerGateway.DataAccess/Maping/`, then compared with the related model-class findings. Static review only.

## Files reviewed in full

- `EmailMessageMap.cs`
- `ExamAttendanceMap.cs`
- `ExamGradeMap.cs`
- `ExamMarkMap.cs`
- `ExamScheduleMap.cs`
- `ExamSuggestionMap.cs`
- `ExamTermMap.cs`
- `FeesHeadMap.cs`
- `EventMap.cs`
- `HolidayMap.cs`
- `HostelMap.cs`
- `HostelMemberMap.cs`

## Cross-file findings

### Exam data relationships and delete behavior

- ExamAttendance requires Student, ExamTerm and Subject. Student and Subject relationships explicitly disable cascade delete; ExamTerm enables cascade delete.
- ExamMark requires Student, ExamTerm, Class, Subject, Section and ExamGrade. All links are required; ExamTerm enables cascade delete, while the other relationships disable it.
- ExamSchedule requires ExamTerm, Class and Subject; ExamTerm enables cascade delete while Class and Subject disable it.
- ExamSuggestion requires ExamTerm, Class and Subject; ExamTerm enables cascade delete while Class and Subject disable it.
- ExamTerm requires SessionYear and explicitly disables cascade delete on that relationship.
- These mappings confirm that deleting an ExamTerm can cascade into several exam child tables, subject to actual deployed schema/runtime behavior. This is a high-impact historical-data retention risk: the modern design should prefer controlled archive/soft-delete and immutable result history, with explicit retention rules.
- Required foreign keys prevent orphan rows for those individual relationships, but they do not prove that Student, Class, Section, Subject and Term are mutually consistent, belong to the same tenant, or are valid for the same session. Validate these combinations in domain services and appropriate constraints.

### Mark/grade and fee data

- ExamGrade mapping constrains GradeName to 20 characters and Note to 200. The mapping does not define mark-range ordering, non-overlap, grading policy version or effective dates.
- ExamMark mapping constrains Remark to 100 characters but does not itself establish allowed marks range, grade consistency or a unique student/term/subject business key.
- ExamSchedule constrains RoomNumber to 100 and Note to 200, but schedule overlap and start/end validation remain application rules unless implemented elsewhere.
- ExamSuggestion constrains SuggestionTitle to 100, Suggestion to 100 and Note to 500. The model/mapping combination should be checked against intended content length and publication workflow.
- FeesHead constrains Name to 100 and Note to 100; it does not show a database uniqueness rule for fee-head names or effective-dated pricing in this mapping.
- Preserve issued invoice/fee snapshots when fee-head configuration changes; don't infer accounting integrity from the mapping alone.

### Email message

- EmailMessageMap configures Id as identity, Subject max length 200, and MailText, but no relationships are configured in this mapping constructor.
- The model defines sender, approval fields, recipient collection and attachment collection; the absence of explicit relationships in this particular mapping is not enough to conclude relationships do not exist elsewhere (conventions or other configuration may apply).
- Full body and attachment authorization must be enforced through message sender/recipient/tenant relationships; approval must be a server-enforced lifecycle, not a UI-only flag.

### Events and holidays

- Event requires a Role relationship with cascade delete disabled and limits title/place/image to 100 and details to 1000.
- Holiday constrains title and note to 100 each; date-range and tenant/calendar uniqueness rules are not expressed in these mapping constructors.
- Role-targeted events are not tenant-scoped solely by this role relationship. Define tenant-aware audience and date validity separately.

### Hostel relationships and deletion

- Hostel requires HostelType with cascade delete disabled.
- HostelMember requires HostelRoom and explicitly enables cascade delete from the room relationship; User and Student links are optional.
- Combined with the model shape, HostelMember permits neither a database-level exactly-one-principal invariant nor a guaranteed same-tenant relationship through these mapping declarations. A room delete may remove member allocations; assess retention requirements before permitting destructive deletion.
- The target should enforce exactly one principal (student or staff/user, according to product policy), tenant consistency, active-allocation uniqueness and capacity under transaction/locking.

## Rebuild requirements

1. Avoid destructive cascade deletion for published exams/results, attendance and accommodation history; use archival and explicit retention workflows.
2. Validate cross-entity tenant/session/class/section/subject relationships on every write and sensitive read.
3. Define unique business keys and grading policy/range validation.
4. Treat schedule overlap, date ranges, capacity and exactly-one-principal as domain invariants.
5. Make tenant-aware recipient/audience checks mandatory for email and event access.
6. Preserve issued financial values as snapshots; configuration edits must not rewrite history.
7. Validate all configured string limits against product requirements and return safe validation errors.

## Verification limits

- This batch covers 12 mapping files. It does not close the other 49 mapping files, all controllers, or runtime/database behavior.
- No build, test, HTTP request, DB connection, migration or catalog query was performed.
- Weighted audit baseline remains 44% complete / 56% remaining. Static mapping review adds evidence but does not close executable verification.
