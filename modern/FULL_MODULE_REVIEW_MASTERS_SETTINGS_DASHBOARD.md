# Full-File Module Review — Masters, Settings and Dashboard

**Branch:** `work/phase-1-discovery`  
**Method:** Static full-file review of 14 controllers; no tests/build/runtime/database activity.

## Files reviewed

- `Masters/DesignationController.cs`
- `Masters/ExamGradeController.cs`
- `Masters/GenderController.cs`
- `Masters/GuardianRelationController.cs`
- `Masters/LanguageController.cs`
- `Masters/MDayController.cs`
- `Masters/PaymentMethodController.cs`
- `Masters/SalaryGradeController.cs`
- `Masters/SalaryTypeController.cs`
- `Masters/SessionYearController.cs`
- `Masters/SubjectTypeController.cs`
- `Setting/AppSettingController.cs`
- `Setting/SettingController.cs`
- `Dashboard/HomeController.cs`

## Shared CRUD pattern

Most master-data controllers use the same scaffolded CRUD structure: full-table `ToArray()` grids, primary-key `Find(id)`, posted persistence entities, `EntityState.Modified`, and `ValidateInput(false)`. Child grids frequently accept a caller-supplied parent ID. These patterns should be replaced with tenant-scoped queries, paginated DTOs, server-side validation, authorized parent lookup and field allowlists.

## Master data findings

- Designation, gender, guardian relation, language, day-of-week, subject type and salary type/grade are lookup/configuration entities. The controllers do not visibly enforce uniqueness, immutability when referenced, tenant scope, or safe archival policy.
- `ExamGradeController` exposes grade name, grade point and mark-from/mark-to. No visible invariant in the controller guarantees non-overlapping mark ranges, valid bounds, or consistent grade-point policy.
- `PaymentMethodController` exposes child grids for salary payments, income, expenses and invoices based on a supplied payment-method ID. Each linked record must be tenant-scoped and authorized before returning or changing it. Removing a method already referenced by financial records needs a defined archive policy.
- `SalaryGradeController` grid includes basic salary, allowances, hourly rates, total allowance/deduction, gross/net-related fields. These are financially consequential values. The controller does not establish a canonical formula, approval process, effective date, payroll period, or protection against client-supplied totals. The salary calculation must be server-owned and auditable.
- `SessionYearController` includes `IsRunning` and child grids for app settings, syllabus, assignments, exam terms, promotion, income, and promotions again via another action. A unique active session and controlled rollover are not established by this CRUD surface; promotion/finance/academic references need consistent session boundaries.
- `GenderController` child grids take supplied user/student IDs. Those IDs must not bypass tenant or resource-level authorization.

## Settings and branding

- `AppSettingController.GetGrid()` exposes school name, address, phone, fax, email, currency/symbol, language, logo, running session and location; the model also contains other school configuration. This is tenant-specific configuration in a multi-tenant product, not a global singleton.
- App-setting logo upload uses the shared uploader and a hidden filename fallback; the uploader implementation is only present as a compiled helper DLL, so validation guarantees are unknown.
- `SettingController.GetGrid()` returns `SettingKey`, `SettingValue`, and `SettingGroup` without visible restriction. Generic key/value settings must not become a secret store. Separate platform Super Admin configuration from tenant settings, and explicitly classify keys by sensitivity, scope, validation and mutability.
- Settings editing needs change auditing, cache invalidation, safe rich-text policy, and server-side tenant/superadmin boundaries. Never permit tenant administrators to enable modules or change platform entitlement by editing generic settings.
- Legacy cached app settings are global in `Env.GetSiteSettings()`; cache keying/invalidation must become tenant-aware.

## Dashboard

- `HomeController.Index()` calculates counts/sums across roles, users, assignments, email messages, expenses, documents, guardians, hostel members, income, library members and news using unfiltered context queries.
- The employee count uses magic rule `RoleId > 4`. It is brittle and should be replaced with explicit staff/personnel classification and authorization-aware reporting.
- The controller does not visibly scope aggregate counts/sums to a tenant. In a multi-tenant product this could expose cross-customer totals or mix financial information. Dashboard queries and cache keys must be tenant-scoped and permission-aware.
- Constructor injection is used for `SIContext` here, while many controllers instantiate contexts directly; data-access lifetime patterns are inconsistent.

## Required rebuild decisions

1. Platform Super Admin alone provisions each tenant's enabled modules; module access is enforced server-side and never via generic tenant-editable settings.
2. Tenant-specific settings, branding, academic sessions, lookup data, dashboard counts and financial aggregates are tenant-scoped.
3. Define canonical salary formulas, grade ranges, active-session constraints, uniqueness and referenced-record archival behavior.
4. Protect sensitive settings, never use generic key/value rows for credentials/secrets, and audit configuration changes.
5. Use explicit DTOs, pagination, field allowlists, safe output encoding and resource checks for every endpoint.
6. Dashboard metrics must be computed from authorized tenant-filtered queries, with role-specific visibility and no magic role-ID thresholds.

## Verification boundary

Controller-level static review only. No runtime behavior, database constraints, build, or tests were verified. No application code was changed.
