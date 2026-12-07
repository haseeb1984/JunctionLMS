# Junction LMS — Complete Module Review: Attendance

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Complete-file review of both attendance controllers as one module.

## Files reviewed in full

- `SeekerGateway/Controllers/Attendance/StudentAttendanceController.cs`
- `SeekerGateway/Controllers/Attendance/UserAttendanceController.cs`

Both controllers inherit `BaseController` and implement Index/GetGrid/Details/Create/Edit/Delete/DeleteConfirmed/MultiViewIndex. Each owns an `SIContext`; writes mostly use `[HttpPost]` and `[ValidateAntiForgeryToken]`, while Create/Edit/MultiViewIndex also use `[ValidateInput(false)]`. Both bind complete EF entities; Edit/MultiViewIndex mark the entity Modified; Delete directly removes rows; exceptions are returned as response text.

## Student attendance findings

- GetGrid materializes the entire StudentAttendances table using `ToArray()` and returns student name, IsPresent and audit metadata.
- Create binds a full StudentAttendance entity, including the supplied StudentId and IsPresent value.
- Edit/MultiViewIndex mark the submitted entity Modified rather than loading the authorized row and updating a field allow-list.
- Details/Edit/Delete use `Find(id)`; explicit tenant/resource authorization is not visible in these action bodies.
- Delete physically removes attendance history. There is no controller-level correction reason, approval, audit trail or reversal model.
- StudentAttendance's legacy data shape uses a Boolean `IsPresent`. A Boolean cannot represent late, excused, absent, remote, school closure or other policy-specific states without overloading semantics.

## Staff attendance findings

- GetGrid materializes all UserAttendances and returns user name, IsPresent and audit metadata.
- Create accepts a full UserAttendance entity, including submitted UserId and IsPresent.
- Edit/MultiViewIndex mark the full submitted entity Modified.
- Details/Edit/Delete use `Find(id)`; the action body does not visibly enforce the caller's permission to view or alter that staff member's attendance.
- Delete physically removes a row and does not record correction reason or an immutable before/after audit.
- A Boolean status does not model leave, late arrival, early departure, remote work, shift assignment, approved correction or attendance source/device.

## Cross-cutting findings

1. **No visible tenant predicate:** list actions query the full attendance table; ID-based actions do not visibly scope rows to trusted tenant context.
2. **No visible uniqueness/idempotency rule:** controller code does not prevent duplicate attendance for the same person/date/session/period. Actual schema constraints have to be checked separately.
3. **Date/session semantics unresolved:** neither controller exposes an explicit date/period parameter in the reviewed CRUD flow; how the attendance date is assigned and validated must be traced through model fields, views and data paths.
4. **No visible correction workflow:** direct edit/delete does not establish who changed a mark, why, what it was before, or whether approval is needed after a cutoff.
5. **No visible bulk attendance transaction:** the controllers do not implement a purpose-built class/session marking operation with atomic validation and per-student results.
6. **Over-posting risk:** binding EF entities lets clients submit fields beyond the intended mark/status, including relationship/audit properties, unless separately constrained.
7. **Unbounded grids:** whole-table materialization creates performance and data-exposure risk.
8. **Error handling:** raw exception messages may expose internals; `ValidateInput(false)` is unnecessary for ordinary attendance fields unless a specific rich-text need is established.
9. **Authorization dependency:** shared BaseController checks must be inspected/tested, but menu CRUD flags cannot replace tenant and resource-level authorization.

## Recommended modern attendance domain

- Separate student attendance and staff attendance policies while sharing safe infrastructure.
- Tenant-scoped records; optional campus scope only when the optional Branch/Campus module is enabled.
- Explicit local attendance date, academic session/term as applicable, person ID, status enum, source, marked-by identity, timestamps and version/concurrency token.
- Unique business key per tenant/person/date/session or shift as applicable, with idempotent bulk marking.
- Server-authorized class/roster membership; never trust a submitted StudentId/UserId without verifying tenant and assignment.
- Correction workflow with reason, old/new values, actor, timestamp and optional approval after a configured lock/cutoff.
- Controlled void/correction instead of deleting attendance history.
- Policy-configured states for present, absent, late, excused/approved leave and other required states; define how holidays, closures, weekends and partial days interact.
- Bulk marking endpoint with atomic validation, duplicate handling and a clear per-row result; protect against concurrent edits.
- Server-side paging, tenant filters, minimal DTOs and restricted exports.
- Tests for duplicate submissions, cross-tenant IDs, roster mismatch, date/session boundaries, status transitions, concurrency, correction audit and unauthorized export.

## Verification limits

Static controller review only. No build, tests, HTTP requests, DB operations or runtime authorization checks were performed. Views, model/date behavior, actual database uniqueness constraints and BaseController runtime enforcement remain to be verified. Overall weighted audit baseline remains **44% complete / 56% remaining**.
