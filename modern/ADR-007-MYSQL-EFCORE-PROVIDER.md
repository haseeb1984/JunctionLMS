# ADR-007: Select Microting as the MySQL EF Core provider

- **Status:** Accepted — selected for Junction LMS development and production implementation
- **Date:** 2026-12-05
- **Decision owner:** Junction LMS product owner
- **Phase:** 3 — Technology compatibility and architecture foundation

## Context

Junction LMS is a fresh ASP.NET Core / .NET 10 modular monolith using MySQL 8.4 as its initial database. EF Core requires a provider to translate database operations and migrations to MySQL.

The isolated compatibility harness evaluated `Microting.EntityFrameworkCore.MySql` 10.0.14 against MySQL 8.4 and EF Core 10. Tested scenarios include migrations/history, repeat migration, generated keys, insert/query, rollback, optimistic concurrency and unique indexes.

## Decision

Use **Microting.EntityFrameworkCore.MySql 10.0.14** as the selected MySQL provider. Continue product implementation against this provider; do not hold ordinary development for external legal opinions, maintainer agreements, funded fork plans or provider-exit rehearsals.

## Engineering consequences

- Provider-specific persistence design and integration work target Microting 10.0.14.
- Keep provider-specific configuration and APIs behind the persistence boundary.
- Pin package versions and run compatibility tests when dependencies are upgraded.
- Keep the isolated MySQL 8.4 compatibility harness as a regression suite.
- Include applicable third-party licence/copyright notices in distributed packages as routine release packaging.
- Do not add another database engine/provider without a technical architecture decision.

## Production engineering safeguards

Before a live customer deployment or destructive schema/data operation, implement and verify the relevant migration, backup, restore and rollback procedures; verify tenant isolation, authorization and deployment configuration. These are engineering safeguards, not legal-review prerequisites.

## Evidence

- Isolated project: `modern/compatibility/mysql-provider-microting/JunctionLms.MySqlMicrotingCompatibility.csproj`
- Provider review and CI evidence: `modern/compatibility/PHASE3_MYSQL_PROVIDER_REVIEW_AND_CI_EVIDENCE.md`
- Dependency inventories and routine notice preparation: `modern/compatibility/PHASE3_PRELIMINARY_PROVIDER_LICENCE_REVIEW.md`
