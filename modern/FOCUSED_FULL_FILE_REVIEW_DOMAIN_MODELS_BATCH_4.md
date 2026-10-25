# Junction LMS — Full-File Review: Domain Models Batch 4 (Closure of Model-Class File Pass)

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`

This final small batch reads the last three model class files in full and closes the *file-read inventory* for `SeekerGateway.Models/Models/*.cs`.

## Files reviewed

- `EmailMessage.cs`
- `UserAttendance.cs`
- `Visitor.cs`

## Findings

### EmailMessage

- Stores FromUserId, subject, full MailText, send date, a student-target flag, nullable approval state/approver/date, plus recipient and attachment collections.
- Nullable IsApproved makes the meaning of pending/approved/rejected ambiguous unless the application defines it consistently. Modern messaging should use explicit lifecycle states, authorized approver policy, recipient scoping, provider delivery status, retries/idempotency and immutable audit.
- Full message bodies should not be returned in broad grids; message body and attachment access must be authorized through sender/recipient/tenant relationships.
- Rich text requires explicit sanitization and safe output handling; the model itself does not demonstrate a safe HTML policy.

### UserAttendance

- Stores UserId and nullable IsPresent plus Added/Modified audit-like fields. It does not itself encode attendance date/period, status variants, uniqueness or correction reason.
- Define an explicit attendance business key (tenant, staff member, date/shift/session as applicable), valid statuses, correction history and server-side actor/tenant validation. Prevent duplicate records transactionally.

### Visitor

- Stores visitor name, phone, origin, person to meet, reason, remarks, visit date and audit-like fields.
- Visitor data is personal and potentially sensitive. Restrict visibility by role and tenant, minimize broad grid output, define retention/deletion policy and protect exports. Validate dates and record any required check-in/check-out or host approval as separate lifecycle fields if required by product rules.

## Model-file inventory status

The branch tree contains **61 files** under `SeekerGateway.Models/Models/`; the focused full-file batches now cover all **61/61 model class files**. The separate `SeekerGateway.Models/Properties/AssemblyInfo.cs` is assembly metadata and is not a domain model.

This closes only the model-file *reading* gate. It does not close EF mapping/SQL reconciliation, controller action review, route authorization, tenant/module enforcement, business-rule validation or runtime tests.

## Verification limits

No build, tests, HTTP requests, database connection, migration, catalog query, merge to main or deployment was performed. Weighted audit estimate remains **44% complete / 56% remaining**, because model-file reading alone does not close the action-level and executable verification workstreams.
