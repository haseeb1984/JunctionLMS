# Phase 3 — Microting provider engineering decision

- Decision date: 2026-12-05
- Updated: 2026-12-18
- Selected package: `Microting.EntityFrameworkCore.MySql` 10.0.14
- Status: **SELECTED — proceed with engineering implementation**

## Decision

The Junction LMS product owner selected Microting 10.0.14 for the .NET 10 / EF Core 10 / MySQL 8.4 stack. Proceed with implementation using this provider.

The previous draft treated external legal review, named dependency owners, security-response sign-offs, funded provider-fork contingency, provider-exit rehearsal and residual-risk acceptance as mandatory Phase 3 / production-integration gates. **Those administrative and external-review gates are removed. They must not block product development or routine production implementation.**

## Engineering controls that remain

1. Keep the provider isolated behind the persistence/configuration boundary.
2. Pin package versions; review and test dependency upgrades through CI.
3. Run MySQL 8.4 / EF Core 10 compatibility tests for migrations, CRUD, query translation, uniqueness, tenant scoping, transactions and concurrency.
4. Preserve applicable third-party licence/copyright notices in customer distributions as a normal packaging task.
5. Before a live customer deployment or destructive schema change, verify backup, restore, migration and rollback procedures for that deployment.
6. Keep application/domain code independent of provider-specific APIs.

These are ordinary engineering and release-quality controls. They do not require hiring counsel, obtaining a vendor support SLA, appointing a risk committee, funding a fork, or rehearsing a provider replacement.

## Provider maintenance

The provider remains a pinned dependency. If a concrete compatibility defect, abandoned release path or exploitable vulnerability is encountered, address it as a normal engineering issue: patch, upgrade, isolate, or replace the dependency based on technical evidence. Do not create hypothetical maintenance paperwork as a prerequisite for building LMS features.

## Production safety boundary

This decision authorizes implementation work against the selected provider. It does not authorize careless operations against customer data. Live deployments must still use verified migrations, backups, restore capability, secure configuration and tenant-isolation tests. No production customer data is to be used in disposable compatibility tests.

## Superseded records

Earlier versions of this decision and the related gate-closure packet listed counsel opinions, human ownership assignments, funding approvals and exit rehearsals as mandatory gates. Those requirements are superseded by this decision. Historical commits remain in Git history but are not current project requirements.
