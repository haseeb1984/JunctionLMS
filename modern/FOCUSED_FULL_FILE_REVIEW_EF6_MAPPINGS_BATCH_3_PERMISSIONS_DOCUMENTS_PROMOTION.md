# Junction LMS — Full-File Review: EF6 Mapping Batch 3 (Permissions, Documents, Communications, Promotion & Library Membership)

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Twelve complete EF6 mapping files, compared with the already reviewed domain model classes. Static review only.

## Files reviewed

- `LibraryMemberMap.cs`
- `MDayMap.cs`
- `MenuMap.cs`
- `MenuPermissionMap.cs`
- `MyDocumentMap.cs`
- `NewsMap.cs`
- `NoticeMap.cs`
- `NotificationMap.cs`
- `PaymentMethodMap.cs`
- `PromotionMap.cs`
- `RoleMap.cs`
- `RoleUserMap.cs`

## Findings by area

### 1. Library membership

`LibraryMember` has optional relationships to both User and Student; `LibraryId` is capped at 100 characters. The mapping does not express an exactly-one-of UserId/StudentId constraint, tenant ownership, uniqueness of LibraryId, or member eligibility. If both nullable foreign keys can be populated (or both omitted), the model needs an explicit invariant in the target system.

### 2. Menu tree and authorization metadata

- Menu has bounded MenuText (100), MenuURL (400), MenuIcon (100), and optional self-referencing ParentId.
- MenuPermission has optional Menu and User relationships, required Role, and **cascade delete enabled from Role**.
- RoleUser requires Role and User, with cascade delete enabled on both relationships.
- Role maps RoleName with max length 50.

These are persistence relationships, not a complete authorization system. Menu visibility or URL/CRUD flags must not be the sole control for API/action/resource access. Define explicit precedence between role permissions and user-specific overrides, default-deny behavior, permission-cache invalidation, and audit events. Deleting a Role can cascade to its permission rows and role-user associations, so role lifecycle must be controlled and reviewed. User deletion can also cascade through RoleUser associations. No unique composite key is declared in these mapping constructors for (RoleId, UserId) or a role/menu/user permission tuple; confirm SQL indexes and enforce uniqueness in the modern model.

The legacy design has both direct role references on user/profile entities and a RoleUser join. Their canonical semantics remain ambiguous; the modern design should use one authoritative role assignment model (with a deliberate multi-role policy if required).

### 3. Documents and file ownership

MyDocument has optional User and Student references; Title and FileName max length 100; FileExtension max length 10. The mapping does not enforce exactly one owner, tenant consistency, allowed file types, maximum byte size, safe storage key, content inspection, retention or authorized download. Do not treat a stored filename/path or extension as proof of safety. Use opaque storage keys, private storage, server-side content/type/size checks, tenant/resource authorization on every read/download, and audit access.

### 4. News, notices and notifications

- News caps Title at 100, NewsImage at 100 and NewsText at 2,000.
- Notice requires a Role audience reference (NoticeForRoleId), disables cascade delete on that relationship, and caps Title at 100 and Details at 1,000.
- Notification caps TableName at 100, Details at 200 and ProcessToUrl at 200; it has no mapped typed resource relationship in this class.

The mappings do not define tenant audience boundaries, draft/scheduled/published state, publication windows, recipient-level visibility, or content sanitization. A stored table name or URL is not authorization. Modern notifications should use typed resource references, resolve them through authorization-aware handlers, and avoid embedding sensitive content in broad notification payloads.

### 5. Payment methods

PaymentMethod only maps an identity key and Name (max 100). This is a lookup/master record, not a payment processor integration or evidence of payment completion. The modern system must keep payment method configuration separate from transaction status, gateway references, settlement, idempotency, reconciliation and reversal.

### 6. Promotion records

Promotion requires Student, source RunningSession, destination PromoteToSession, CurrentClass, destination class, destination section and ExamMark. Each shown relationship disables cascade delete. NextRollNumber is max 100.

The required foreign keys do not guarantee that the source class/session belongs to the student, the exam mark belongs to the same student/session/class, destination section belongs to destination class, or source and destination sessions differ appropriately. Nor do they guarantee unique roll number or prevent duplicate/conflicting promotions. Validate all cross-record invariants server-side and perform bulk promotions transactionally with audit/history.

### 7. Day lookup

MDay maps Name up to 20 characters only. If used for timetable weekdays, define canonical values/order and avoid relying on localized display names as stable identifiers.

## Required target design controls

1. Use a centralized authorization policy engine for actions and resources; UI/menu state is not security enforcement.
2. Select one canonical role assignment model; explicitly define user-level permission override semantics and role deletion behavior.
3. Enforce tenant scoping and resource ownership on all membership, document, notice and notification queries/downloads.
4. Add database uniqueness and domain invariants for membership owner, role assignments and permission tuples after verifying legacy SQL constraints.
5. Replace arbitrary notification table/URL navigation with typed resource references and authorization-aware routing.
6. Make student promotion an audited transaction that validates source/destination relationships and roll-number uniqueness.
7. Treat payment method as metadata only; record payment transactions and reconciliation separately.

## Verification limits and progress

Mapping review is now **36/61** files across batches 1–3. Findings are based on mapping/model source, not a running application or live database. No build, tests, HTTP requests, database connection, migration or catalog query was performed. Weighted audit baseline remains **44% complete / 56% remaining**.
