# Junction LMS — Full-File Review: Domain Models Batch 3

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** 22 complete model source files read from the audit branch. Income and Invoice were re-read for cross-check but are not counted as new files in this batch.

## Files reviewed

- `LedgerHead.cs`
- `LibraryBook.cs`
- `LibraryIssueAndReturn.cs`
- `LibraryMember.cs`
- `MDay.cs`
- `MyDocument.cs`
- `News.cs`
- `Notice.cs`
- `Notification.cs`
- `PaymentMethod.cs`
- `Promotion.cs`
- `SalaryGrade.cs`
- `SalaryType.cs`
- `Section.cs`
- `SessionYear.cs`
- `Setting.cs`
- `Subject.cs`
- `SubjectType.cs`
- `Syllabus.cs`
- `TransportMember.cs`
- `TransportRoute.cs`
- `TransportVehicle.cs`

## Findings

### Library inventory and circulation

- `LibraryBook` stores title, a string BookId, ISBN, edition, author, language, price as a string, quantity, shelf/almira number and cover image. A title/catalogue record and each physical copy are different concepts. The rebuild should use a catalogue/title entity plus individual copy/barcode records when circulation tracking is required; numeric price should use a typed decimal with explicit currency/precision.
- `LibraryMember` has LibraryId and optional UserId/StudentId. As with other membership models, the target needs an exactly-one-principal rule and tenant relationship checks.
- `LibraryIssueAndReturn` stores book, member, issue date, due date and optional return date. It does not itself enforce due date >= issue date, one active issue per physical copy, member eligibility, overdue/fine policy, renewal history or concurrent issue prevention. Use transactional issue/return operations and audit history.

### Documents and notifications

- `MyDocument` has optional UserId and StudentId plus title, filename, extension and size. The model does not define storage ownership, malware/type validation, opaque object ID, retention or authorized-download policy. Use private storage and server-authorized download handlers.
- `Notification` stores TableName/TableId, details, ProcessToUrl, read state and optional ToUserId/ToRoleId. A polymorphic table/id pair and arbitrary URL are fragile resource references; use typed resource identifiers, authorized resource resolution, tenant-aware recipient scoping, safe payloads and delivery/read lifecycle.

### News and notices

- `News` has title, publish date, image and free-form NewsText; `Notice` has title, publish date, role audience and details. The models do not define tenant ownership, draft/scheduled/published states, start/end visibility, per-recipient delivery or a controlled rich-text policy. Encode output by default; sanitize explicitly allowed rich HTML; scope audiences to tenant and relationship.
- Publication date alone should not be treated as proof that content is published, approved or visible to every user in the selected role.

### Academic structure, session and promotion

- `SessionYear` has a name, details and IsRunning flag. The model does not enforce one running session per tenant, session date boundaries or immutable historical records. If sessions are tenant-owned, the uniqueness scope must include tenant.
- `Subject` links subject type, class and teacher and stores PassMark and FullMark as strings. Numeric academic rules should use typed values with explicit units/ranges; validate subject/class/teacher consistency and grading-policy effective dates.
- `Section` links class and teacher and relates to students, routines, marks and promotions. Validate section belongs to class, teacher is eligible in the same tenant, and roll number uniqueness within the defined session/class/section scope.
- `Syllabus` links class, subject and running year and stores a file path/note. Validate that subject belongs to the class, session is in scope and file access is private/authorized.
- `Promotion` links student, source/destination sessions and classes, destination section, exam mark and next roll number. The model alone does not guarantee valid source/destination progression, that the selected mark belongs to that student/session, uniqueness of the destination roll number or atomic bulk promotion. Implement eligibility checks, transactional updates, duplicate protection and immutable promotion audit.

### Finance master data and payroll

- `LedgerHead` supports a parent hierarchy and income/expense/salary-payment links. Prevent cycles, define account classification and tenant ownership, and protect posted transaction references from unsafe deletion.
- `PaymentMethod` is referenced by invoice, income, expense and salary payment. Decide which methods are platform-level configuration and which are tenant-configurable; never treat a displayed method as proof of payment settlement.
- `SalaryGrade` stores basic pay and several allowance/deduction/gross/net-looking totals; `SalaryType` is a lookup. Do not accept computed payroll totals from clients. Define whether salary grade values are defaults or effective-dated policy, and snapshot the applied values in each payroll period.

### Transport

- `TransportRoute` stores title, start/end text, fare and AssignVehicle as a string; `TransportMember` has a required route and optional UserId/StudentId; `TransportVehicle` stores vehicle number/model, driver, license and contact.
- Route-to-vehicle as a string prevents reliable referential integrity and capacity/scheduling checks. The target should use a vehicle FK or explicit route-vehicle assignment with effective dates.
- Validate exactly one transport member principal, tenant ownership, vehicle capacity, active route membership, fare effective date and duplicate allocation. Vehicle license expiry, driver qualification and assignment history need structured fields and operational rules if in scope.

### Generic settings and lookup

- `Setting` is a key/value/group table with no tenant field and a 500-character value limit. Do not use it as a secret vault or mix platform-wide settings with tenant configuration. Define typed configuration schemas, access policy, validation and tenant scope.
- `MDay` is a day lookup used by class routines. As with other lookup models, explicitly classify it as platform-global or tenant-configurable.

## Target architecture requirements

1. Separate catalogue records from individually tracked library copies; model circulation as transactional state changes.
2. Replace arbitrary file paths/URLs with opaque private-storage identifiers and authorized resource access.
3. Replace polymorphic notification URL/table references with typed resource refs and recipient authorization.
4. Use explicit content publication lifecycle, tenant-scoped audience, safe HTML handling and audited content changes.
5. Define tenant-scoped session uniqueness, class/section/subject consistency and transactional student promotion.
6. Use typed numeric grade/payroll/finance values, explicit effective dates and immutable historical snapshots.
7. Replace route vehicle strings with relational assignments; define occupancy/capacity/eligibility rules.
8. Separate platform settings, tenant settings and secrets; never store secrets in generic key/value settings.
9. Apply tenant/resource scoping and concurrency protection to every operation.

## Limits and remaining work

- These are model-class findings only. Related controllers, mappings, SQL schema, actual constraints, route reachability and runtime behavior must be cross-checked.
- No build, tests, HTTP request, DB connection, migration or catalog query was performed.
- Weighted overall audit estimate remains **44% complete / 56% remaining**; model coverage is not equivalent to security or runtime verification.
- Continue reading the remaining model files (including Visitor) and reconcile all model definitions against EF6 mappings and SQL schema.
