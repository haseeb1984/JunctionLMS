# Junction LMS — Full-File Review: EF6 Mapping Batch 2 (Finance, Identity Profiles, Library, Hostel & Lookups)

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** 12 complete EF6 mapping files read and cross-checked against reviewed domain model definitions. Static review only.

## Files reviewed

- `ExpenseMap.cs`
- `GenderMap.cs`
- `GuardianMap.cs`
- `GuardianRelationMap.cs`
- `HostelRoomMap.cs`
- `HostelTypeMap.cs`
- `IncomeMap.cs`
- `InvoiceMap.cs`
- `LanguageMap.cs`
- `LedgerHeadMap.cs`
- `LibraryBookMap.cs`
- `LibraryIssueAndReturnMap.cs`

## Confirmed mapping observations

### Finance records and relationships

- Expense requires LedgerHead (ExpenseHeadId) and PaymentMethod; both relationships disable cascade delete.
- Income requires LedgerHead, PaymentMethod and SessionYear (RunningYearId); all three relationships disable cascade delete.
- Invoice requires Student and disables cascade delete for that relationship. PaymentMethod is optional. FromSchool is capped at 500 characters; PaymentStatus and FeesHead at 100 each.
- These relationships protect selected referenced rows from some parent-delete cascades, but do not enforce tenant alignment, accounting-period validity, transaction idempotency, immutable invoice lines, payment settlement or reversals.
- The reviewed mapping constructors do not explicitly set decimal precision/scale, currency, non-negative amount rules, or unique transaction keys. Confirm SQL defaults and actual catalog before claiming those constraints do not exist.
- LedgerHead has optional self-referencing ParentId. The mapping does not prevent cycles, duplicate sibling account names or deleting a head referenced by posted transactions; enforce hierarchy and lifecycle rules in the target domain.

### Guardian and identity profile

- Guardian requires GuardianRelation and Role, both with cascade delete disabled. It caps FullName at 100, PhoneNumber at 15, Profession at 100, Address1/2 at 200, Religion at 100, Email at 50, Password at 100, ProfilePicture at 100 and About at 500.
- The Password mapping confirms the legacy profile table can hold a password-shaped field. Modern credentials belong in the identity subsystem, not the guardian profile; never return credentials/hashes in DTOs.
- Role is required at the mapping level, but this alone does not establish least privilege or prevent a public request from choosing a privileged role. Role assignment must be server-controlled.
- Phone length 15 is not full phone validation; define normalization, international format, uniqueness if required, and verified contact channels separately.

### Library catalogue and circulation

- LibraryBook stores BookTitle, BookId, ISBNNo, Edition, Author, Language, Price, AlmiraNo and CoverPicture as bounded strings; Price is mapped as a string (max 50), not a typed decimal in this mapping.
- LibraryIssueAndReturn requires LibraryBook and LibraryMember; both relationships disable cascade delete.
- These foreign keys avoid some accidental parent-delete cascades but do not prevent two concurrent active issues for the same physical copy, enforce due/return date order, validate member eligibility, or define renewal/fine history.
- If copy-level tracking is required, separate catalogue/title from individual copy/barcode; use typed decimal prices and transactional issue/return.

### Hostel and reference tables

- HostelRoom requires Hostel and disables cascade delete; RoomNo max length is 100. HostelType name max length is 100.
- Room uniqueness within a hostel, positive capacity, occupant limit and tenant consistency are not expressed in these mapping constructors.
- Gender, GuardianRelation and Language map a primary key and bounded Name only (50 for Gender and GuardianRelation; 100 for Language). Decide whether these are platform-global or tenant-configurable and protect global lookup records from tenant edits.

## Target design requirements

1. Centralize credentials and prohibit client-selected privileged roles.
2. Apply tenant-aware ownership checks to invoice, income, expense, ledger head, guardian, library and hostel records.
3. Use typed monetary values, explicit currency/precision, server-side totals, idempotent posting, immutable issued invoice snapshots and audited reversals.
4. Enforce ledger hierarchy integrity and protect posted transactions from destructive reference changes.
5. Model physical library copies separately where needed; prevent duplicate active issue under concurrency.
6. Enforce hostel room/capacity/occupancy rules transactionally.
7. Validate contact fields and define lookup ownership scope.
8. Cross-check these static observations against SQL schema and actual database catalog before asserting absence of constraints.

## Verification limits

This is 24 of 61 mapping files reviewed across the first two batches. It does not close the remaining mapping files, controllers or runtime/database behavior. No build, tests, HTTP request, database connection, migration or catalog query was performed. Overall weighted audit baseline remains 44% complete / 56% remaining.
