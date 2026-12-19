# Phase 3 — Technical completion checklist

- Updated: 2026-12-18
- Selected MySQL provider: `Microting.EntityFrameworkCore.MySql` 10.0.14
- Status: **TECHNICAL IMPLEMENTATION IN PROGRESS**

This document replaces the former provider gate-closure packet. Phase 3 is an engineering milestone for Junction LMS, not a legal or administrative approval process.

## Required engineering work

| Area | Completion evidence |
|---|---|
| API and web builds | .NET API and React/TypeScript builds pass |
| MySQL provider | MySQL 8.4 / EF Core 10 compatibility tests pass against the selected provider |
| Persistence boundary | Provider-specific implementation stays out of domain/application layers |
| Authentication and tenancy | Authentication, authorization, tenant membership and entitlement boundaries fail closed |
| API runtime | Container starts non-root; health and readiness behavior verified |
| CI | Relevant API, web, security/tenancy and MySQL tests pass on the current branch head |
| Developer setup | Reproducible local MySQL development instructions |

## Explicitly not Phase 3 gates

The following former requirements are removed and must not block implementation or phase progression:

- Hiring or consulting legal counsel for a dependency licence opinion.
- Written legal clearance for SaaS or on-premise distribution before development.
- Named dependency/security owner and backup as a prerequisite to coding.
- Formal internal vulnerability response SLA approval.
- Funded provider fork/replacement contingency.
- Provider-exit rehearsal stages A–E.
- Formal residual-risk acceptance meeting or sign-off.
- Vendor support SLA or maintainer commitment.

## Normal release hygiene

Keep dependency versions pinned, run compatibility tests on upgrades, and include applicable third-party licence/copyright notices in distributed packages. Handle actual deployment backup/restore, migrations, secure configuration and tenant-isolation verification as engineering work when preparing a customer deployment.

## Current status

Phase 3 remains in progress only for the technical work listed above. No legal opinion, external consultant, funding approval or administrative sign-off is needed to continue development. Do not mark Phase 3 complete until its technical acceptance checks are implemented and pass.
