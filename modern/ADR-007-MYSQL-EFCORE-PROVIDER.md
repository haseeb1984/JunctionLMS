# ADR-007: Select Microting as the preferred MySQL EF Core provider

- **Status:** Accepted — preferred provider selected; production rollout gated
- **Date:** 2026-12-05
- **Decision owner:** Junction LMS product owner
- **Phase:** 3 — Technology compatibility spike and architecture foundation

## Context

Junction LMS is being rebuilt as an ASP.NET Core / .NET 10 modular monolith using MySQL as its sole approved initial database. The application needs an EF Core provider to translate EF Core operations and migrations to MySQL.

The Phase 3 isolated compatibility harness evaluated `Microting.EntityFrameworkCore.MySql` 10.0.14 against MySQL 8.4 and EF Core 10. Its tested scenarios include migrations/history, repeat migration, generated keys, insert/query, rollback, optimistic concurrency and unique indexes. The corresponding CI run passed.

The alternative Oracle `MySql.EntityFrameworkCore` package has GPL-based license metadata and was not selected because Junction LMS prioritizes permissive dependencies for its commercial SaaS and on-premise product model.

## Decision

The product owner explicitly approved **Microting.EntityFrameworkCore.MySql 10.0.14** on 2026-12-05. It is the preferred production provider for the Junction LMS MySQL + EF Core 10 architecture.

## Consequences

- Provider-specific persistence design and integration work should target Microting 10.0.14.
- Keep the provider behind the persistence/configuration boundary; avoid leaking provider-specific APIs into application/domain layers.
- Pin the reviewed package version and validate upgrades through CI.
- Retain the isolated MySQL 8.4 compatibility harness as a regression gate.
- Do not add another database engine/provider without a separate owner-approved architecture decision.

## Production release gates

Selection is approved; production release qualification is not waived. Before live production adoption:
1. Obtain and record legal review of the exact package and transitive dependency licenses for hosted SaaS and on-premise distribution.
2. Document upstream maintenance, security response and support expectations; do not assume an SLA.
3. Re-run compatibility, security and dependency-license checks against the exact release artifact.
4. Complete deployment-specific backup, migration and rollback plans before any production schema/data operation.

This ADR does not authorize production data migration, destructive database changes, or live customer database operations.

## Risk decision record

The owner decision paths and outstanding evidence for legal review, maintenance/support risk, security response and provider exit are tracked in [Phase 3 Microting production risk decision](compatibility/PHASE3_MICROTING_PRODUCTION_RISK_DECISION.md). Preferred-provider selection is not treated as acceptance of those outstanding risks.

## Evidence

- Isolated project: `modern/compatibility/mysql-provider-microting/JunctionLms.MySqlMicrotingCompatibility.csproj`
- Provider review and CI evidence: `modern/compatibility/PHASE3_MYSQL_PROVIDER_REVIEW_AND_CI_EVIDENCE.md`
- Enforced metadata gate and package signature CI run: https://github.com/haseeb1984/JunctionLMS/actions/runs/47526335942
- Earlier compatibility CI run #170: https://github.com/haseeb1984/JunctionLMS/actions/runs/47485331869
