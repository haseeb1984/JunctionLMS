# Junction LMS — Tenancy and Data Isolation Audit

**Branch:** work/phase-1-discovery  
**Status:** Static source/schema review only. No database connection or runtime test.

## Evidence reviewed

- SeekerGateway.DataAccess/1 EF/SIContext.cs
- SeekerGateway.Models/Models/User.cs
- SeekerGateway.Models/Models/Student.cs
- SeekerGateway.Models/Models/RoleUser.cs
- SeekerGateway.DataAccess/Maping/UserMap.cs
- SeekerGateway.DataAccess/Maping/StudentMap.cs
- SeekerGateway.DataAccess/Maping/RoleUserMap.cs

## Source findings

1. The legacy SIContext is an Entity Framework 6 DbContext using the named SIConnectionString and exposes school-domain sets including students, guardians, classes, attendance, invoices, settings, library, transport and hostel. The inspected context does not show a tenant query filter.
2. The previous static SQL schema inventory did not find conventional tenant/customer/school identifier columns. This means tenant support is not evident in the inspected schema; it does not prove no external control exists elsewhere. Do not assume the legacy system is multi-tenant-safe.
3. User and Student models each carry a Password property. User also combines identity with staff/employment attributes, while Student combines profile and academic enrolment attributes. The rebuild should separate login identity from staff/student/guardian profiles and avoid credentials on domain profiles.
4. User has a direct RoleId relationship as well as a RoleUser join collection. The login action reads the first join row for the role claim. Intended role semantics are ambiguous; modern identity needs one canonical role model and explicit multiple-role rules if required.
5. Sampled controllers use direct DbSet reads, Find(id), unbounded ToArray() projections and direct entity writes. Tenant scoping was not evident in those sampled actions. These are limited source observations, not a full proof about every endpoint.

## Required modern architecture

- Tenant identity and tenant-scoped authorization are mandatory platform foundations; Branch/Campus Management remains an optional advanced module.
- Resolve tenant context from trusted authenticated identity or an explicitly authorized platform operation. A request-supplied tenant ID alone is not authority.
- Every tenant-owned record must have explicit tenant ownership or a defined ownership path. Separate global reference data from tenant-owned data.
- Validate that linked records belong to the same tenant, including student/guardian/class/section/session/invoice/document/transport/hostel/notification relationships.
- Platform Super Admin provisions tenants and allocates modules. Tenant admins operate only inside their own tenant.
- Check module entitlements on API actions, background jobs, exports, files and integrations, not just navigation menus.
- Define tenant lifecycle, suspension, export, retention, backup and restore requirements.
- Support database providers through explicit provider implementations, but advertise each provider only after migrations, constraints, transactions and backup/restore have been verified.

## Planned isolation tests — not executed

1. Tenant A cannot access Tenant B records by changing IDs.
2. Cross-tenant relationships are rejected on create/update.
3. Jobs, reports, exports, files and notifications preserve tenant context.
4. Tenant admins cannot invoke platform-only operations.
5. Unallocated/disabled modules reject direct API and background execution.
6. Tenant switching and role changes cannot reuse stale cached authorization/data.
7. Uniqueness constraints follow the correct tenant scope.
8. Backup/restore and tenant export/import preserve separation.

## Verification boundary

No database was connected and no migration or isolation test was run. This is a static architecture gap assessment, not a claim of a live-system breach.
