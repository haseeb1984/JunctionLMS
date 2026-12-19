# Junction LMS — Fresh Rebuild Implementation Roadmap

**Status:** Phase 3 — technical foundation in progress  
**Architecture direction:** Owner-approved fresh modern rebuild  
**Working branch:** `work/legacy-mysql-local-setup`  
**Database target:** MySQL 8.4  
**Delivery policy:** Build the product in complete, testable feature slices. A phase closes when its actual engineering scope is implemented, tested, reviewed and documented.

## Phase completion rules

- Phase gates are engineering milestones, not legal-consultancy or paperwork milestones.
- No external counsel, framework-vendor permission, named risk committee, funded provider fork, or provider-exit rehearsal is required to continue ordinary product development.
- Use the already selected .NET, EF Core, React, TypeScript and Microting/MySQL stack. Keep dependencies pinned and run compatibility/security checks when they change.
- Preserve applicable third-party licence/copyright notices in distributed packages. This is a normal packaging task, not a development-phase blocker.
- Keep real product safeguards: tenant isolation, authentication/authorization, secure handling of student data, migrations, automated tests, backup/restore verification and deployment checks.
- Do not claim a feature or phase complete until implementation and relevant tests actually pass.

## Phase sequence

| Phase | Scope | Current status |
|---|---|---|
| 0 | Governance and project setup | Complete |
| 1 | Legacy discovery | Complete |
| 2 | Product requirements | Complete |
| 3 | Technical compatibility and architecture foundation | In progress |
| 4 | Identity and tenancy | Not started |
| 5 | School setup and people | Not started |
| 6 | Academics and learning | Not started |
| 7 | Finance and HR | Not started |
| 8 | Optional school modules | Not started |
| 9 | Shared experience and reporting | Not started |
| 10 | Security and performance hardening | Not started |
| 11 | Deployment readiness | Not started |
| 12 | Final product acceptance | Not started |

## Phase 3 completion scope

1. .NET 10 API and React/TypeScript application build reliably.
2. MySQL 8.4 + EF Core 10 provider compatibility is verified with the selected Microting provider.
3. Persistence provider remains isolated behind the persistence boundary.
4. Authentication, authorization, tenant-resolution and module-entitlement foundations fail closed.
5. API container starts correctly and health/readiness behavior is verified.
6. CI runs the relevant API, web, security/tenancy and MySQL compatibility tests successfully.
7. Development setup and required deployment configuration are documented.

Routine dependency notices are retained for distribution packaging; legal opinions, external sign-offs, internal role assignments, provider fork funding and optional exit rehearsals are not Phase 3 completion criteria.

## Product delivery rule

Prioritize working LMS functionality over expanding documentation or test counts without implementation. Build each feature end-to-end across database, API, authorization, UI and meaningful tests. Do not gate the next engineering phase on optional business administration tasks.
