# JunctionLMS / SeekerGateway — Gaps and Verification Register

> These are documentation and engineering verification items. They do not mean the owner-tested application is non-functional.

## Source-inventory verification
1. Expand each module into controller/action, view, model/entity, repository and service-level capabilities.
2. Record exact roles and authorization rules for student, teacher, administrator and any additional staff roles found in source.
3. Inventory reports, filters, exports, imports, notifications, payment/fee methods and integrations only where implemented.
4. Map database entities and relationships to the student, teacher, attendance, examination, fee, library and hostel workflows.
5. Identify any modules or screens not represented in the current high-level inventory.

## Build and runtime verification
- Confirm supported Visual Studio/MSBuild workloads and the required .NET Framework 4.5.1 targeting pack.
- Confirm SQL Server version, connection configuration and deployment prerequisites.
- Establish a reproducible clean build on a compatible Windows environment.
- No dedicated automated test suite was identified in the reviewed repository tree; confirm whether tests exist outside the inspected paths.

## Security and operations
- Review authentication and authorization coverage across every controller/action.
- Verify organization/tenant boundaries wherever records are associated with an institution or campus.
- Review input validation, anti-forgery protection, file handling and audit logging.
- Document database backup, restore, deployment and rollback procedures.
- Assess legacy .NET Framework support and plan modernization based on compatibility and risk.

## Evidence discipline
Do not mark a capability absent solely because it is missing from this document. Check source before classifying it. Do not add speculative modules or integrations to the implemented inventory.
