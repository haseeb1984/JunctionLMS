# Junction LMS — Full-File Review: Domain Models Batch 2

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** 16 complete source files read from `SeekerGateway.Models/Models/`. This is static source review only.

## Files reviewed in full

- `Event.cs`
- `ExamAttendance.cs`
- `ExamGrade.cs`
- `ExamMark.cs`
- `ExamSchedule.cs`
- `ExamSuggestion.cs`
- `ExamTerm.cs`
- `FeesHead.cs`
- `Gender.cs`
- `GuardianRelation.cs`
- `Holiday.cs`
- `Hostel.cs`
- `HostelMember.cs`
- `HostelRoom.cs`
- `HostelType.cs`
- `Language.cs`

## Findings

### Exam and assessment models

- `ExamTerm` has title, start date and running year; it relates to schedules, suggestions, attendance and marks. It does not itself define a complete date range, publication lifecycle or locked/finalized state.
- `ExamSchedule` stores term, class, subject, exam date, start/end times and room. Model-level rules do not guarantee start precedes end, subject belongs to class, or that room/teacher/student exam schedules do not conflict.
- `ExamMark` stores student, term, class, subject, section, total mark, mark obtained and grade. Cross-entity consistency is not encoded in the class: the student must belong to the expected tenant/class/section/session, subject and term must be valid, marks must be within configured bounds, and grade must follow the grading policy.
- `ExamAttendance` stores student, term, subject and nullable Boolean IsPresent. It needs a defined unique business key, explicit attendance statuses if required, eligibility checks and auditable corrections.
- `ExamGrade` stores grade name, grade point, mark-from and mark-to values. Validate non-overlapping ranges, ordering, bounds, rounding and policy/version effective dates server-side and in appropriate constraints.
- `ExamSuggestion` stores title, term, class, subject, suggestion and note; audience, draft/published state and student access policy are not represented explicitly by these properties.
- These model definitions do not demonstrate promotion eligibility, final result publication, recalculation history or immutable result snapshots.

### Fees

- `FeesHead` contains name, amount and note. A default fee-head amount should not silently mutate already-issued invoices; define effective dating, fee-plan/student binding, discount rules and invoice line snapshots.

### Events and holidays

- `Event` has title, role audience, place, from/to dates, image and details. Validate FromDate <= ToDate, tenant scope, audience membership, image safety and publication lifecycle. Role targeting alone does not establish tenant-specific audience authorization.
- `Holiday` has title, from/to dates and note. Define date ordering, calendar scope (tenant/campus/session), overlap handling and publication/approval rules.

### Hostel and occupancy

- `Hostel` has type, address and contact; `HostelRoom` links to a hostel and stores room number, AC flag, total seats and price per seat; `HostelMember` has optional UserId and optional StudentId linked to a required room.
- The model shape does not require exactly one occupant identity (user XOR student), prevent a person from having conflicting active allocations, enforce positive capacity/pricing, ensure room numbers are unique within a hostel, or prevent occupancy exceeding capacity. Implement transactional allocation and release, effective dates, tenant ownership and audit.
- A room's current capacity and price must not rewrite historical accommodation charges; use an auditable allocation/charge record if billing is in scope.
- Validate that a member, room and hostel belong to the same tenant and that any student assignment matches the intended school context.

### Reference/master data

- `Gender`, `GuardianRelation`, `HostelType` and `Language` are lookup/master entities referenced by people, hostel or settings. Define whether values are platform-global or tenant-configurable and protect platform-managed records from tenant mutation.
- `Language` is linked to AppSetting. Localization support also needs culture/time-zone/date/currency formatting decisions; a language lookup alone does not establish full localization.

## Target design requirements

1. Enforce cross-entity and tenant ownership rules in application services and appropriate database constraints.
2. Use explicit exam/result/attendance statuses and immutable audit history for published or corrected academic records.
3. Validate grade-range ordering/non-overlap and marks against server-owned grading policies.
4. Use transaction-safe room occupancy with capacity and exactly-one-principal invariants.
5. Keep fee-head changes versioned/effective-dated; issued invoices preserve their original line values.
6. Define tenant/calendar/audience scope for events and holidays.
7. Separate platform-global lookups from tenant-specific configurable data.
8. Add realistic positive and negative tests only after domain rules are decided.

## Limits and next steps

- This batch covers 16 model files; it does not close corresponding controllers, mappings, SQL constraints or runtime behavior.
- No build, tests, HTTP requests, database connections, migrations or catalog queries were performed.
- The weighted audit estimate remains **44%**; additional file reading increases evidence coverage but does not close action-level or executable verification gates.
- Continue with remaining model files, then reconcile each model with EF6 mapping, SQL schema and complete controller actions.
