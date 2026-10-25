# Junction LMS — Full-File Review: EF6 Mapping Batch 5 (Transport, Attendance, Staff Identity & Visitors)

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Five complete EF6 mapping files. This batch closes the 61-file mapping inventory for `SeekerGateway.DataAccess/Maping/`.

## Files reviewed

- `TransportRouteMap.cs`
- `TransportVehicleMap.cs`
- `UserAttendanceMap.cs`
- `UserMap.cs`
- `VisitorMap.cs`

## Findings

### Transport route and vehicle

- TransportRoute maps TransportRouteTitle (100), RouteStart/RouteEnd (150 each), and AssignVehicle (500) as bounded strings.
- TransportVehicle maps VehicleNumber, VehicleModel, Driver, VehicleLicense and VehicleContact (100 each), plus Note (200).
- These mappings do not themselves prove vehicle-number uniqueness, license/registration expiry, route-to-vehicle referential integrity, vehicle capacity, driver qualification or active assignment overlap. `AssignVehicle` being a long string on the route is not a typed foreign key to TransportVehicle in this mapping.
- Target design should model vehicle assignment as a relationship with effective dates, validate capacity and license expiry, and retain an auditable assignment history.

### Staff identity profile

- User requires Designation, Gender, Role, SalaryGrade and SalaryType. Those relationships disable cascade delete.
- User.Password is mapped with max length 100; username max 100, email max 50, phone max 15, profile/resume fields max 100 and numerous bounded contact/social/profile fields.
- This reinforces the modernization requirement that credentials must be removed from staff profile records and managed by the identity subsystem. Modern APIs must not return passwords, hashes, reset tokens or authentication secrets.
- A required Role FK does not prevent privilege escalation if create/update endpoints allow the client to select RoleId. Privileged roles must be assigned through trusted server-side administrative workflows.
- No unique username/email declaration appears in this mapping constructor; inspect SQL/index declarations and define normalization and uniqueness rules for the target identity system.

### Staff attendance

- UserAttendance requires User and enables cascade delete from User. Deleting a staff user may therefore delete attendance records depending on actual database behavior.
- The mapping does not express a unique user/date/session key, status enum, clock-in/out consistency, timezone rules, correction approval or audit history.
- Preserve payroll/attendance evidence under controlled archival and retention. Define uniqueness and correction rules in the database and application.

### Visitor register

- Visitor maps Name (100), Phone (15), ComingFrom (150), MeetTo (100), ReasonToMeet (200), and Remarks (200).
- The mapping does not define tenant/branch scope, check-in/check-out state, host authorization, retention, access auditing or privacy safeguards. Collect only necessary visitor data and limit access/retention by policy.

## Target design controls

1. Replace route vehicle string assignment with a validated vehicle relationship and assignment history.
2. Centralize authentication credentials and enforce server-controlled role assignment.
3. Enforce unique normalized login identifiers based on product policy.
4. Preserve staff/student attendance and payroll evidence with explicit archival and retention controls.
5. Define attendance uniqueness, timezone, correction and audit behavior.
6. Scope visitor records to the tenant/site and apply least-privilege access and retention.

## Mapping inventory closure and verification limits

All **61/61** files under `SeekerGateway.DataAccess/Maping/` have now been read in full across five coherent batches and documented. This closes the static mapping-file inventory only; it does **not** mean the overall repository audit is complete. Cross-check against every SQL detail and actual deployed catalog, controller behavior, application build, tests, runtime behavior and security validation remain separate workstreams.

No build, tests, HTTP calls, database connection, migration or catalog query was performed. Overall weighted audit baseline remains **44% complete / 56% remaining**.
