# ADR-006 — Fresh Modern Rebuild for Junction LMS

- **Status:** Accepted by product owner
- **Decision date:** 2026-11-24
- **Scope:** Product strategy and initial technology direction
- **Repository:** `haseeb1984/JunctionLMS`
- **Working branch:** `work/legacy-mysql-local-setup`

## Context

The repository contains a legacy ASP.NET MVC 5 / .NET Framework application and a separate modern scaffold/documentation set. The legacy application has accumulated framework, identity, authorization, data-model and tenant-boundary concerns. Existing source presence does not establish that every workflow is complete or secure. The legacy database and seed rows are sample/demo data; they are not a production migration source.

The prior `docs/IMPLEMENTATION-ROADMAP.md` described incremental strangler modernization, while the modern rebuild blueprint described a fresh application and database. The owner has now explicitly selected the fresh rebuild direction and approved the recommended stack direction.

## Decision

Build Junction LMS as a **fresh modern application**. Treat the purchased legacy application and its database scripts as reference material for discovering verified functionality, business rules, entities, reports and user journeys. Do not incrementally port the legacy runtime and do not migrate legacy demo/sample records or passwords.

Initial target stack:

- **Frontend:** React + TypeScript.
- **Backend:** ASP.NET Core, targeting .NET 10.
- **Database:** MySQL as the initial target database.
- **Persistence:** EF Core 10 with a maintained MySQL provider, conditional on a compatibility spike proving design-time/runtime support, migrations, transactions and required query behavior.
- **Architecture:** Modular monolith with explicit Domain, Application, Infrastructure and API/Presentation boundaries.
- **Identity and security:** Centralized identity separated from student/staff/guardian profile data; adaptive password hashing; server-side policy/resource authorization; trusted tenant context; audit logging; safe file handling.
- **Tenant model:** Multi-tenancy and tenant data isolation are mandatory core capabilities. Branch/Campus Management remains an optional business module.
- **Module allocation:** Platform Super Admin alone controls tenant module allocation. Tenant/School Admin cannot self-enable modules or elevate platform privileges.

.NET 10 SDK/runtime availability and each intended hosting profile must be verified before implementation is treated as deployment-ready. MySQL is the selected target, but provider support is not claimed until the Phase 3 compatibility gate passes. No PostgreSQL, SQL Server or MongoDB support is promised by this decision.

## Consequences

### Positive

- New domain and persistence boundaries can be designed without carrying forward legacy coupling.
- Identity, tenant isolation, authorization and module entitlements can be foundational rather than retrofitted.
- A fresh schema avoids importing sample credentials and accidental legacy data assumptions.
- React/TypeScript and ASP.NET Core provide a clear, maintainable frontend/backend separation.

### Costs and risks

- Every required legacy workflow must be discovered and explicitly rebuilt; missing parity is a product risk.
- Fresh schema and seed design require complete domain/relationship analysis.
- EF Core/MySQL provider compatibility and .NET 10 hosting must be demonstrated before the stack is implementation-ready.
- A fresh rebuild has a larger initial delivery scope than incremental modernization; phased delivery and strict acceptance gates are mandatory.

## Constraints and non-decisions

- This ADR does not authorize production deployment, production database access, destructive operations or legacy data migration.
- It does not declare the existing modern scaffold production-ready. Previously added tenant/module middleware artifacts remain unverified until separately audited and tested.
- It does not approve unlisted features, new modules, external integrations or additional database providers.
- It does not finalize every academic, financial, retention, localization or role-permission business rule. Those remain in the requirements register for owner confirmation.
- The legacy source license and attribution terms must be respected; obtain rights clarification before removing attribution, white-labelling or redistributing derivative code.

## Verification gates

1. Phase 1 completes a traceable functional inventory and approved requirements baseline.
2. Phase 2 approves roles, workflows, tenant/resource boundaries and security acceptance criteria.
3. Phase 3 proves the selected .NET 10 + EF Core 10 + MySQL toolchain in a clean, isolated environment and verifies intended hosting profiles.
4. No module is called complete until its acceptance, regression, authorization, tenant-isolation and audit evidence passes.
