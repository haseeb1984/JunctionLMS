# Focused Action Inventory — High-Risk Legacy MVC Controllers

**Branch:** `work/phase-1-discovery`  
**Review date:** 2026-10-25  
**Method:** Static source inspection of listed controller files; no runtime testing.  
**Scope:** 12 controllers and 155 public action-like methods detected by the source-signature pass.

## Important interpretation

- All 12 reviewed classes inherit `BaseController`; this means the base menu/CRUD logic is relevant, but it is not a substitute for explicit action authorization.
- No controller in this batch declares `[Authorize]` directly. This does **not** prove there are no other authorization layers, but inherited authorization was not demonstrated by these class declarations.
- No conventional `TenantId`, `SchoolId`, `OrganizationId` or `CustomerId` token was found in these 12 controller source files. This is a source-pattern observation, not proof of absent tenancy enforcement in every called service/query.
- The standard CRUD POST actions in most of this batch do show `[ValidateAntiForgeryToken]`; do not generalize the account-controller CSRF finding to these actions. CSRF protection does not replace authorization, tenant scoping or over-posting prevention.
- Several POST actions accept ORM/domain entities directly and use `[ValidateInput(false)]`; this creates an allowlist/model-binding and rich-text/file-validation review requirement, not automatic proof of exploitability.
- Static review only. Route inheritance, effective authorization, database behavior and exploitability require controlled verification.

## Controller/action inventory

### `SeekerGateway/Controllers/Accounting/InvoiceController.cs`

- Source class: `public class InvoiceController : BaseController`
- File blob SHA: `0badc96ce49e8e65afb70a61ce7648cc4f9695f1`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **11**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(Invoice ObjInvoice )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(Invoice ObjInvoice )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(Invoice ObjInvoice )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |

### `SeekerGateway/Controllers/Accounting/IncomeController.cs`

- Source class: `public class IncomeController : BaseController`
- File blob SHA: `1816fe45794a8f183ac4009179266d075b04c86f`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **11**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(Income ObjIncome )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(Income ObjIncome )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(Income ObjIncome )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |

### `SeekerGateway/Controllers/Accounting/ExpenseController.cs`

- Source class: `public class ExpenseController : BaseController`
- File blob SHA: `262705ef7881646a34007c20b69fdcf504e77153`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **11**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(Expense ObjExpense)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(Expense ObjExpense)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(Expense ObjExpense)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |

### `SeekerGateway/Controllers/Accounting/SalaryPaymentController.cs`

- Source class: `public class SalaryPaymentController : BaseController`
- File blob SHA: `ed9cf4f027f55a2d6b9519340a00282b0af4e187`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **11**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(SalaryPayment ObjSalaryPayment )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(SalaryPayment ObjSalaryPayment )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(SalaryPayment ObjSalaryPayment )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |

### `SeekerGateway/Controllers/Users/StudentController.cs`

- Source class: `public class StudentController : BaseController`
- File blob SHA: `53303ee0b5e022e58b41e6d50f79f03f20830e97`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **20**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(Student ObjStudent, HttpPostedFileBase ProfilePicture, string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(Student ObjStudent, HttpPostedFileBase ProfilePicture, string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(Student ObjStudent, HttpPostedFileBase ProfilePicture, string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult StudentAttendanceGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult ExamAttendanceGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult ExamMarkGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult PromotionGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult LibraryMemberGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult TransportMemberGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult HostelMemberGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MyDocumentGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult InvoiceGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |

### `SeekerGateway/Controllers/Users/GuardianController.cs`

- Source class: `public class GuardianController : BaseController`
- File blob SHA: `decac138edf3b4985e0eb52bb31129e662c27d7c`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **12**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(Guardian ObjGuardian, HttpPostedFileBase ProfilePicture, string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(Guardian ObjGuardian, HttpPostedFileBase ProfilePicture, string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(Guardian ObjGuardian, HttpPostedFileBase ProfilePicture, string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult StudentGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |

### `SeekerGateway/Controllers/Users/UserController.cs`

- Source class: `public class UserController : BaseController`
- File blob SHA: `ebffc29b9a9a48079f9144ac4dbd674e4d937a65`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **23**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Employee()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid(string Id="")` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(User ObjUser, HttpPostedFileBase ProfilePicture, string HideImage1, HttpPostedFileBase Resume, string HideImage2)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(User ObjUser, HttpPostedFileBase ProfilePicture, string HideImage1, HttpPostedFileBase Resume, string HideImage2)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(User ObjUser, HttpPostedFileBase ProfilePicture, string HideImage1, HttpPostedFileBase Resume, string HideImage2)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult RoleUserGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MenuPermissionGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult ClassesGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult SectionGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult SubjectGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult ClassRoutineGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult UserAttendanceGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult LibraryMemberGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult TransportMemberGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult HostelMemberGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MyDocumentGetGrid(int id = 0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |

### `SeekerGateway/Controllers/Attendance/StudentAttendanceController.cs`

- Source class: `public class StudentAttendanceController : BaseController`
- File blob SHA: `0f56a515fa800a5bd6c7ecf05bfb3d5660d87d33`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **11**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(StudentAttendance ObjStudentAttendance )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(StudentAttendance ObjStudentAttendance )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(StudentAttendance ObjStudentAttendance )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |

### `SeekerGateway/Controllers/Exam/ExamMarkController.cs`

- Source class: `public class ExamMarkController : BaseController`
- File blob SHA: `daeb69cfef3fd234ccd9331da92ec378edbfd3b8`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **12**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(ExamMark ObjExamMark )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(ExamMark ObjExamMark )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(ExamMark ObjExamMark )` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult PromotionGetGrid(int id=0)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |

### `SeekerGateway/Controllers/Class/AssignmentController.cs`

- Source class: `public class AssignmentController : BaseController`
- File blob SHA: `2e24f42eb4cf79079db18ea7b339f7055fccc1ba`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **11**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(Assignment ObjAssignment ,HttpPostedFileBase AssignmentFile,string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(Assignment ObjAssignment ,HttpPostedFileBase AssignmentFile,string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(Assignment ObjAssignment ,HttpPostedFileBase AssignmentFile,string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |

### `SeekerGateway/Controllers/FileManager/MyDocumentController.cs`

- Source class: `public class MyDocumentController : BaseController`
- File blob SHA: `1371a51f0119067f531fe5f107ea4fadeff9da1e`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **11**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(MyDocument ObjMyDocument, HttpPostedFileBase FileName, string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(MyDocument ObjMyDocument, HttpPostedFileBase FileName, string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(MyDocument ObjMyDocument, HttpPostedFileBase FileName, string HideImage1)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |

### `SeekerGateway/Controllers/BaseIdentity/MenuPermissionController.cs`

- Source class: `public class MenuPermissionController : BaseController`
- File blob SHA: `028aad0a9a0912fd0643702bfcef6567516729e1`
- Direct `[Authorize]` attribute found in file: **No**
- Conventional tenant-key terms found in file: **No**
- Public action-like signatures detected: **11**

| Action signature | Nearby HTTP/validation attributes | Review status |
|---|---|---|
| `public ActionResult Index()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult GetGrid()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Details(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create()` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Create(MenuPermission ObjMenuPermission)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Edit(MenuPermission ObjMenuPermission)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult Delete(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult DeleteConfirmed(int id)` | `[HttpPost, ActionName("Delete")]`, `[ValidateAntiForgeryToken]` | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(int? id)` | None detected immediately above | Open — effective route/authz, tenant/resource scope and side effects not closed |
| `public ActionResult MultiViewIndex(MenuPermission ObjMenuPermission)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Open — effective route/authz, tenant/resource scope and side effects not closed |

## Cross-cutting findings to resolve

1. **Sensitive grids and related-record endpoints:** student/user controllers expose multiple related grid actions (attendance, exam, invoices, documents, hostel, transport, library, class/section/subject, role/menu permissions). Every related `id` must be checked against the current actor and tenant; a parent record's UI context is not authority.
2. **Finance and payroll:** invoice, income, expense and salary-payment create/edit/delete flows need accounting-period rules, server-calculated totals where applicable, immutable/reversal policy, idempotency, audit history and concurrency handling.
3. **People and identity:** student, guardian and staff profile binding must not update credentials, roles or privileged fields accidentally. Keep authentication identity separate from profile records in the rebuild.
4. **Marks/attendance:** define status/mark bounds, uniqueness keys, correction history, publication locks and transaction rules.
5. **Uploads/documents/assignments:** validate content and size server-side, store privately with opaque identifiers, authorize every download, avoid trusting hidden file references, and do not expose filesystem paths or exception details.
6. **Menu permissions:** administrative role/menu mutation needs platform-vs-tenant privilege separation, auditable changes and immediate, reliable permission revocation. Menu visibility is not enforcement.
7. **Standard CRUD CSRF:** this batch's normal CRUD POST actions generally have `[ValidateAntiForgeryToken]`; verify actual form/token integration and do not infer coverage for unrelated endpoints.

## Next closure steps

- Build a route/action table with HTTP verb, route template, controller/base class, filters, actor, module entitlement, tenant predicate, object ownership, input fields, output fields, side effects and negative-test case.
- Trace the complete body of each action and repository/query call, not just signatures/attributes.
- Include `AccountController` separately because it does not inherit `BaseController`, and separately enumerate Web API endpoint types because Web API routing is configured.
- Run safe integration tests only after a supported local environment and disposable database are established. No production access, live data migration, merge to `main` or production deploy.
