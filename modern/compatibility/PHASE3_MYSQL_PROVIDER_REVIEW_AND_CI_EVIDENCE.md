# Phase 3 — MySQL EF Core provider decision and CI evidence

Date: 2026-12-05
Branch: work/legacy-mysql-local-setup
Phase: 3 — Technology compatibility spike and architecture foundation
Status: Microting 10.0.14 selected as the preferred production provider; production rollout remains gated by legal/support qualification.

## 1. Owner decision

The owner explicitly approved **Microting.EntityFrameworkCore.MySql 10.0.14** as Junction LMS's preferred MySQL EF Core provider on 2026-12-05.

This decision supersedes the earlier Oracle Connector/NET candidate recommendation. Oracle's GPL-licensed provider is not selected.

Scope of approval:
- Select Microting 10.0.14 as the preferred provider for the Junction LMS MySQL + EF Core 10 stack.
- Use the isolated compatibility harness and its CI checks as the technical qualification baseline.
- Proceed with provider-specific architecture and integration work, keeping provider use isolated behind the persistence configuration boundary.

Conditions before production release:
- Complete a written licensing review of the exact Microting package and its full transitive dependency closure for Junction LMS's SaaS and on-premise distribution models.
- Confirm upstream maintenance/security response expectations and the support model; no contractual SLA is currently evidenced.
- Pin reviewed package versions and retain the CI signature, license metadata and compatibility evidence.
- Do not represent the provider as legally certified or vendor-supported under an SLA unless documentary evidence is obtained.

The approval does not authorize destructive database changes, production data migration, or deployment to a live customer database.

## 2. Technical compatibility evidence

Selected package: `Microting.EntityFrameworkCore.MySql` version `10.0.14`.

The isolated evaluation project is located at:
`modern/compatibility/mysql-provider-microting/`

It targets .NET 10 and exercises the provider against MySQL 8.4 / EF Core 10 for:
- Migration creation and history tracking.
- Repeat migration execution.
- Generated-key insert and query.
- Transaction rollback.
- Optimistic concurrency.
- Unique-index enforcement.

Latest push workflow evidence for the module entitlement test change:
- Workflow run #170: https://github.com/haseeb1984/JunctionLMS/actions/runs/47485331869
- API authentication and tenancy tests — PASS.
- MySQL 8.4 / EF Core 10 compatibility, including isolated Microting evaluation and package-signature verification — PASS.
- ASP.NET Core API (.NET 10) build — PASS.
- React/TypeScript web build — PASS.

This verifies the tested compatibility scenarios only. It is not a full provider qualification for every EF translation, data type, collation, production workload, failover/retry behavior, performance profile or recovery procedure.

## 3. License and dependency review

The package's published NuGet license metadata and the CI dependency inventory have been screened. The CI inventory previously reported 15 resolved packages with explicit MIT license expressions and no missing license metadata. The package repository signature verification also passed.

These checks are useful evidence, but they are not a legal opinion and do not prove reproducible source-to-package provenance. Re-run the inventory whenever the package or transitive dependency graph changes. Legal review must cover the exact resolved dependency closure and both hosted SaaS and on-premise distribution.

## 4. Maintenance and support qualification

The owner has selected Microting as the preferred provider, but this does not establish a contractual support commitment. Before production release, document:
- Current upstream maintenance activity and release cadence.
- Security vulnerability reporting and remediation process.
- Compatibility policy for EF Core/.NET upgrades.
- Issue response expectations and any available paid or community support terms.
- Contingency/exit strategy if the fork becomes unmaintained or incompatible.

Do not claim an SLA or guaranteed support entitlement without a written agreement.

## 5. Implementation boundary and remaining gates

- Microting 10.0.14 is the selected preferred provider.
- The isolated compatibility project remains the technical proof and must stay separate from production application configuration until the integration slice is ready.
- Production database schema creation/migration and customer data operations remain prohibited without explicit deployment authorization, backup and rollback planning.
- Persistent tenant membership and ASP.NET Core Identity persistence may proceed only after the licensing/support qualification gate is documented as satisfied and the relevant implementation/test slice is ready.
- Phase 3 remains IN PROGRESS. Phase 4 must not start until all Phase 3 exit criteria, evidence, documentation, audit gaps and owner sign-off are complete.
