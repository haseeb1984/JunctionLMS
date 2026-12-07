# Action-Level Review — Authorization Administration, Academic Operations & Communications

**Branch:** `work/phase-1-discovery`  
**Review date:** 2026-10-25  
**Evidence level:** Static source review; no runtime tests or database access.  
**Files reviewed in this pass:** 12 controllers.

## Findings by controller

### `SeekerGateway/Controllers/BaseIdentity/RoleController.cs`

- Blob SHA: `06ded957a7c0dea3ad3b2418d75fd23202366a4c`
- Public action-like signatures detected: 18.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: No.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(Role ObjRole )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(Role ObjRole )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(Role ObjRole )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult RoleUserGetGrid(int id=0)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MenuPermissionGetGrid(int id=0)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult UserGetGrid(int id=0)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GuardianGetGrid(int id=0)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult StudentGetGrid(int id=0)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult NoticeGetGrid(int id=0)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult EventGetGrid(int id=0)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

### `SeekerGateway/Controllers/BaseIdentity/RoleUserController.cs`

- Blob SHA: `2feeed96772ef090c26412c2694e9a9de73cd2f0`
- Public action-like signatures detected: 11.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: No.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(RoleUser ObjRoleUser )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(RoleUser ObjRoleUser )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(RoleUser ObjRoleUser )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

### `SeekerGateway/Controllers/BaseIdentity/MenuController.cs`

- Blob SHA: `d55c2883b32b06fab67a29da5930d423cec801e2`
- Public action-like signatures detected: 12.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: No.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(Menu ObjMenu )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(Menu ObjMenu )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(Menu ObjMenu )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MenuPermissionGetGrid(int id=0)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

### `SeekerGateway/Controllers/Exam/PromotionController.cs`

- Blob SHA: `35d416b9cef33ae1a40fad09e98bf9a8fddbc483`
- Public action-like signatures detected: 11.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: No.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(Promotion ObjPromotion )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(Promotion ObjPromotion )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(Promotion ObjPromotion )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

### `SeekerGateway/Controllers/Library/LibraryIssueAndReturnController.cs`

- Blob SHA: `462ce5df043282c4fb2b04ff47c7e62f97a5128d`
- Public action-like signatures detected: 11.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: No.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(LibraryIssueAndReturn ObjLibraryIssueAndReturn )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(LibraryIssueAndReturn ObjLibraryIssueAndReturn )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(LibraryIssueAndReturn ObjLibraryIssueAndReturn )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

### `SeekerGateway/Controllers/Email/EmailMessageController.cs`

- Blob SHA: `091ee6cd84f04208ade73cf64eaa7e8318674436`
- Public action-like signatures detected: 13.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: No.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(EmailMessage ObjEmailMessage )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(EmailMessage ObjEmailMessage )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(EmailMessage ObjEmailMessage )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult EmailMemberGetGrid(int id=0)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult EmailAttachmentGetGrid(int id=0)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

### `SeekerGateway/Controllers/Email/EmailAttachmentController.cs`

- Blob SHA: `706d170bc12f71390c5a980248d1931731f92674`
- Public action-like signatures detected: 11.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: Yes.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(EmailAttachment ObjEmailAttachment ,HttpPostedFileBase FileUrl,string HideImage1)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(EmailAttachment ObjEmailAttachment ,HttpPostedFileBase FileUrl,string HideImage1)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(EmailAttachment ObjEmailAttachment ,HttpPostedFileBase FileUrl,string HideImage1)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

### `SeekerGateway/Controllers/Notification/NotificationController.cs`

- Blob SHA: `0223903ffc702ad9a1be4827d0dea424802607e7`
- Public action-like signatures detected: 11.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: No.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(Notification ObjNotification )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(Notification ObjNotification )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(Notification ObjNotification )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

### `SeekerGateway/Controllers/Transport/TransportMemberController.cs`

- Blob SHA: `8ba1f1dbfaae0cd18c04daef2081234ff36db0f7`
- Public action-like signatures detected: 11.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: No.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(TransportMember ObjTransportMember )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(TransportMember ObjTransportMember )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(TransportMember ObjTransportMember )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

### `SeekerGateway/Controllers/Hostel/HostelMemberController.cs`

- Blob SHA: `195c9fde5d8bf68a918ecb05e3f2e5d27880dd16`
- Public action-like signatures detected: 11.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: No.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(HostelMember ObjHostelMember )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(HostelMember ObjHostelMember )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(HostelMember ObjHostelMember )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

### `SeekerGateway/Controllers/Exam/ExamScheduleController.cs`

- Blob SHA: `7c3ca677788d2baf7fced1bad3ba529b596610bd`
- Public action-like signatures detected: 11.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: No.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(ExamSchedule ObjExamSchedule )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(ExamSchedule ObjExamSchedule )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(ExamSchedule ObjExamSchedule )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

### `SeekerGateway/Controllers/Attendance/UserAttendanceController.cs`

- Blob SHA: `7486e69658697c23989deeac04be1f0b06aff48c`
- Public action-like signatures detected: 11.
- POST anti-forgery attribute present somewhere in file: Yes. This is file-level presence only, not proof every state-changing action is protected.
- `ToArray()` use detected: Yes. Check whether result sets are intentionally bounded and whether filters/pagination exist before materialization.
- Conventional tenant-key terms in controller source: No. This pattern scan cannot rule out tenant scoping in repositories/base code.
- `HttpPostedFileBase`/upload terms: No.

| Public action signature | Status |
|---|---|
| `public ActionResult Index()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult GetGrid()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Details(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create()` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Create(UserAttendance ObjUserAttendance )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Edit(UserAttendance ObjUserAttendance )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult Delete(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult DeleteConfirmed(int id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(int? id)` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |
| `public ActionResult MultiViewIndex(UserAttendance ObjUserAttendance )` | Open: route, actor policy, tenant/resource ownership, input/output fields and side effects need closure |

## Cross-cutting issues and requirements

### 1. Role, role-user and menu administration — highest privilege

`RoleController`, `RoleUserController` and `MenuController` are conventional CRUD controllers inherited from `BaseController`. Source shows role/user/menu-related grids, global ID lookups (`Find(id)`), entity-bound create/edit patterns and exception catches. These operations can affect access control, so rebuild authorization must be explicit and separate platform Super Admin actions from tenant-scoped school administration. Prevent assigning platform roles from tenant context; validate role scope, protect last-admin/privileged-role changes, audit every grant/revoke, and invalidate authorization caches reliably. Do not let a UI menu permission be the sole enforcement mechanism.

### 2. Promotions

`PromotionController` supports create/edit/delete of promotion records. The source signatures alone do not prove a safe promotion workflow. Rebuild should validate source and destination academic sessions/classes/sections, eligible student membership, unique destination roll numbers, idempotent bulk execution, transaction boundaries and an auditable correction path. Reject cross-tenant source/destination combinations.

### 3. Library circulation

`LibraryIssueAndReturnController` is generic CRUD over circulation records. Required domain rules include active copy/member eligibility, one-copy-one-active-loan, issue/return chronology, due-date and fine policy if adopted, copy availability, concurrent checkouts, lost/damaged/renewed states and audit trail. Do not treat a book title record as a physical copy unless the data model intentionally supports only one copy.

### 4. Email and attachments

`EmailMessageController` has message CRUD plus member and attachment grid actions; `EmailAttachmentController` uses the shared upload helper. Restrict message bodies and recipient metadata to authorized sender/recipient/tenant, avoid exposing full message bodies in broad grids, and verify approval/publish/send semantics. Upload validation behavior remains unknown because the helper implementation was not found as checked-in source. Rebuild needs private storage, file-size/content validation, malware scanning where available, opaque names, authorized downloads, retry/delivery state and safe errors. A stored file URL is not proof of authorization.

### 5. Notifications

`NotificationController` provides generic notification CRUD. Treat table/resource identifiers and process URLs as untrusted references; resolve a typed resource and re-authorize access at open time. Avoid placing sensitive student/finance details in broad notification payloads. Define tenant scope, audience, delivery state, expiry and audit.

### 6. Transport and hostel memberships

`TransportMemberController` and `HostelMemberController` represent assignment relationships. Enforce tenant consistency among member, student/user and route/hostel/room. Define effective dates, duplicate assignments, capacity/availability, transfer/termination, billing linkage (if applicable) and history. Never infer tenant ownership only from a submitted foreign key.

### 7. Exam schedule and staff attendance

`ExamScheduleController` needs start/end validation, class/subject eligibility, room/teacher conflicts, academic-session scope and published-schedule locking. `UserAttendanceController` needs an explicit status model, unique employee/date or shift key, authorized corrections, timezone/calendar policy and immutable audit. Avoid relying solely on a Boolean if leave/late/half-day/holiday distinctions are required.

## Risk-based negative tests to add after modern endpoints exist

- Tenant A cannot read, edit, delete or attach resources belonging to tenant B by changing IDs.
- A tenant administrator cannot create or assign platform Super Admin roles.
- Revoked role/menu/module entitlements stop direct API actions and cached sessions within the documented revocation window.
- Promotion fails for an ineligible student, cross-tenant destination, duplicate roll number and partial-failure scenario without corrupting the batch.
- Concurrent checkout cannot issue the same physical copy twice; invalid return and duplicate return are rejected safely.
- Message body/attachment cannot be fetched by a non-recipient; spoofed file URL and oversized/disallowed content are rejected.
- Notification URL/resource ID cannot bypass the target resource's policy.
- Transport/hostel assignment cannot reference another tenant's student, route, room or vehicle.
- Overlapping exam room/time allocations and duplicate attendance records are rejected.

## Scope caveats

This document is a prioritized static review, not a finding that every listed vulnerability is exploitable. Controller bodies, repositories, inherited base logic, global filters and actual database constraints must be traced to close each action. No build, test, migration, production connection or deployment was performed.
