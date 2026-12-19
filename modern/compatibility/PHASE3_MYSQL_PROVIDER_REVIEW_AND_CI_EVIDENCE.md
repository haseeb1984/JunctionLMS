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

## 5. Public package and upstream-maintenance evidence — 2026-12-05

Reviewed the published NuGet package pages and linked upstream project description:

- [Microting.EntityFrameworkCore.MySql 10.0.14 on NuGet](https://www.nuget.org/packages/Microting.EntityFrameworkCore.MySql/10.0.14) lists MIT licensing, targets `net10.0`, and declares `Microsoft.EntityFrameworkCore.Relational >= 10.0.14` and `MySqlConnector >= 2.6.2`.
- The same package page records the package as built on MySqlConnector and directs bug reports/contributions to its originating GitHub repository. NuGet explicitly says the NuGet Team does not support this client and directs users to the maintainers.
- The package's published disclaimer describes this as a fast-moving package intended to follow the .NET release cycle, says it does not intend to implement new features, and directs feature requests to the originating GitHub repository. This is a material support/roadmap limitation and must be included in the production risk assessment.
- [Microting.EntityFrameworkCore.MySql 11.0.0 on NuGet](https://www.nuget.org/packages/Microting.EntityFrameworkCore.MySql/11.0.0) was published on 2026-11-17, but targets `net11.0`, EF Core Relational 11.x and MySqlConnector 3.x. It is not a drop-in update for Junction's current .NET 10 / EF Core 10 target. The selected 10.0.14 remains the relevant tested package line for this target at this review date.
- NuGet's package metadata is useful for license and declared dependency screening, but it does not establish the exact legal status of every transitive dependency, a security-response SLA, or contractual support.

Qualification conclusion:
- Technical target alignment is evidenced for .NET 10 / EF Core 10 in the isolated CI harness.
- Published package licensing is MIT, subject to full resolved dependency-closure review.
- Upstream support is not contractually established. The package disclaimer narrows feature-development expectations; support and security-response terms remain unverified.
- Keep production Identity/tenant persistence integration gated until the legal review and an explicit support/maintenance risk decision are documented. Do not infer vendor SLA from NuGet publication, downloads, or a successful CI run.

## 6. Implementation boundary and remaining gates

- Microting 10.0.14 is the selected preferred provider.
- The isolated compatibility project remains the technical proof and must stay separate from production application configuration until the integration slice is ready.
- Production database schema creation/migration and customer data operations remain prohibited without explicit deployment authorization, backup and rollback planning.
- Persistent tenant membership and ASP.NET Core Identity persistence may proceed only after the licensing/support qualification gate is documented as satisfied and the relevant implementation/test slice is ready.
- Phase 3 remains IN PROGRESS. Phase 4 must not start until all Phase 3 exit criteria, evidence, documentation, audit gaps and owner sign-off are complete.


## 7. Enforced dependency license-metadata gate — 2026-12-05

The dependency inventory script now supports `--fail-on-missing`. In this mode, any resolved NuGet package without an explicit `license` element in its installed nuspec (including a missing nuspec or empty license element) causes a non-zero exit. The CI provider job invokes the script with this flag, so an incomplete metadata inventory can no longer silently pass.

Evidence on exact commit `a3319f76343c16fad4d1e23708a88715964a56db`:
- Modern workflow run #47526335942: all four jobs PASS. Its MySQL job confirms the isolated legacy provider check, Microting build and runtime evaluation, enforced dependency license-metadata gate, and NuGet package signature verification all PASS.
- Run: https://github.com/haseeb1984/JunctionLMS/actions/runs/47526335942
- A second duplicate modern run #47526339259 was still running at the time of this documentation update; the completed run above is already on the exact same commit SHA.
- Legacy workflow run #47526339265: PASS on the same exact commit.
- The metadata gate checks presence of declared metadata only. It does not parse/validate SPDX expressions, adjudicate license compatibility, inspect bundled notices/source obligations, or replace legal review of SaaS and on-premise distribution.

This is an automated-control improvement, not closure of the legal gate. Provider legal review, support/maintenance risk acceptance, and written contingency/exit strategy remain outstanding. Phase 3 remains IN PROGRESS; production Identity/tenant persistence remains gated and Phase 4 is not authorized.

## 8. ASP.NET Core Identity migration apply / rollback / recovery evidence — 2026-12-06

The isolated Identity harness now scaffolds the IdentityInitialCreate migration in CI and applies it to a fresh disposable MySQL 8.4 database using EF Core migrations. The harness then exercises the generated migration's Down and Up paths:

- Initial migration application recorded in EF migration history — PASS.
- Migration rollback to target 0 removed all seven ASP.NET Core Identity tables — PASS.
- Re-application recreated all seven Identity tables and recorded the migration again — PASS.
- Identity user/password hashing, normalized username/email uniqueness, database duplicate-key enforcement, security-stamp rotation, lockout and role persistence checks — PASS.
- Migration tooling is pinned to dotnet-ef 10.0.15; the design-time factory rejects non-loopback hosts and any database name other than junction_lms_identity_compat.

Exact evidence:
- Commit: 140b25d6c8cc537c417b1a724ed61e9bd5cf39c8
- Modern workflow run #313: https://github.com/haseeb1984/JunctionLMS/actions/runs/47694308769
- API build, React/TypeScript build, API authentication/tenancy tests, and MySQL 8.4 / EF Core 10 compatibility job — all PASS.
- The MySQL job confirms the migration apply, Down rollback, and Up recovery assertions above.
- Identity prototype dependency inventory: 27 resolved packages, zero without explicit license metadata — PASS.
- Microting provider dependency inventory: 15 resolved packages, zero without explicit license metadata — PASS.
- NuGet repository signature verification for Microting 10.0.14 — PASS.

The rollback test is limited to the isolated disposable compatibility database. It does not authorize or evidence production migration/recovery. The generated migration remains a CI artifact for review; this run does not by itself approve production Identity integration. Legal review, security/maintenance ownership, vulnerability response controls, funded provider-exit contingency, and final operational risk acceptance remain open. Phase 3 remains IN PROGRESS.

## 9. Full Identity + Microting recovery run confirmation — 2026-12-07

The subsequent completed CI run confirms the complete four-job workflow and the previously pending disposable Identity recovery test:

- Commit: `140b25d6c8cc537c417b1a724ed61e9bd5cf39c8`
- Workflow run #313: https://github.com/haseeb1984/JunctionLMS/actions/runs/47694308769
- React/TypeScript build — PASS.
- ASP.NET Core API build — PASS.
- API authentication and tenancy tests — PASS.
- MySQL 8.4 / EF Core 10 compatibility job — PASS, including both baseline and Microting provider evaluation, Identity migration apply, Down rollback, Up recovery, dependency metadata gates, and Microting package signature verification.
- Explicit log assertions: `PASS: generated Identity migration Down path removed all seven Identity tables.`, `PASS: generated Identity migration Up path recreated all seven Identity tables.`, and `IDENTITY + MICROTING DISPOSABLE MYSQL PROTOTYPE PASSED.`

This closes the previously pending technical verification for the isolated prototype only. It does not close legal review, maintenance/security ownership, funded exit contingency, final operational risk acceptance, or production integration approval. Phase 3 remains IN PROGRESS and Phase 4 remains gated.


## 10. Latest complete provider + Identity CI verification — 2026-12-07

The complete modern workflow passed on commit `5764d407aca5442bfa4dd1e5e3cee5ebad9784d8`:
- Workflow run #47915746770: https://github.com/haseeb1984/JunctionLMS/actions/runs/47915746770
- ASP.NET Core API (.NET 10) build — PASS.
- React/TypeScript web build — PASS.
- API authentication and tenancy tests — PASS.
- MySQL 8.4 / EF Core 10 compatibility — PASS, including Microting provider evaluation, Identity migration design-time verification and scaffolding, model snapshot check, disposable migration apply/rollback/re-apply, SignInManager generic-failure/lockout behavior, dependency license metadata checks, and Microting package signature verification.

The SignInManager test confirms generic `SignInResult.Failed` for unknown-user and incorrect-password attempts and persisted lockout at the configured threshold. It is an isolated Identity harness result, not HTTP endpoint verification. This successful CI run closes the latest technical harness check only. It does not satisfy the Path B legal review, named dependency/security ownership, approved vulnerability response targets, funded provider-exit contingency, final residual-risk acceptance, or production integration approval. No production API provider registration, Identity persistence, production migration, customer-data operation, merge, or deployment is authorized by this evidence. Phase 3 remains IN PROGRESS; Phase 4 remains gated.


## 11. Password-reset token lifecycle CI evidence — 2026-12-08

The latest complete modern workflow passed on commit a07851f6a7a4d83af28a277a3854a0191f5edad3:
- Workflow run #47916270367: https://github.com/haseeb1984/JunctionLMS/actions/runs/47916270367
- React/TypeScript web build — PASS.
- ASP.NET Core API (.NET 10) build — PASS.
- API authentication and tenancy tests — PASS.
- MySQL 8.4 / EF Core 10 compatibility — PASS, including Microting provider evaluation, Identity migration design-time/scaffolding and model snapshot checks, disposable migration apply/rollback/re-apply, SignInManager generic-failure/lockout, and password-reset token lifecycle checks.

The password-reset harness generated a token, reset the password successfully, verified rejection of the previous password and acceptance of the new password, and rejected replay of the consumed token. This is isolated Identity API evidence only; no HTTP reset endpoint or production reset flow exists. Dependency metadata screening and package signature verification also passed but do not constitute legal review or final provenance/SBOM approval. Path B legal review, named owners, approved vulnerability response targets, funded provider-exit contingency, final residual-risk acceptance and production integration approval remain outstanding. Phase 3 remains IN PROGRESS; Phase 4 remains gated.

## 12. Email-confirmation lifecycle CI evidence — 2026-12-08

The modern workflow completed successfully on the email-confirmation harness change:
- Verification commit: `23ee6e3600f1d6b80df6ab3c70e38a92c96dc442`
- Workflow run #47922529384: https://github.com/haseeb1984/JunctionLMS/actions/runs/47922529384
- React/TypeScript web build — PASS.
- ASP.NET Core API (.NET 10) build — PASS.
- API authentication and tenancy tests — PASS.
- MySQL 8.4 / EF Core 10 compatibility — PASS, including provider evaluation, Identity design-time/scaffolding and model checks, disposable migration apply/rollback/re-apply, SignInManager generic-failure/lockout, password-reset and email-confirmation token lifecycle checks, dependency license-metadata checks, and Microting package signature verification.

The email-confirmation test rejects an invalid token without changing the unconfirmed state, accepts a generated valid token, and confirms the state persists after reloading from MySQL. This is an isolated harness result, not an HTTP endpoint or production account lifecycle. Automated license-metadata screening and package signature verification do not replace independent legal review or a complete SBOM/provenance assessment. Path B legal review, named dependency/security owners, approved vulnerability response targets, funded provider-exit contingency, final residual-risk acceptance and production integration approval remain outstanding. Phase 3 remains IN PROGRESS; Phase 4 remains gated.

## 13. SPDX package inventory CI result — 2026-12-08

Workflow #47954226406 completed with all four jobs PASS: React/TypeScript build, ASP.NET Core API build, API authentication/tenancy tests, and MySQL 8.4 / EF Core 10 compatibility. The compatibility job generated and uploaded two SPDX 2.3 JSON package inventories from restored NuGet assets:

- `microting-provider.spdx.json`: 15 package records.
- `identity-microting.spdx.json`: 27 package records.

Both files were downloaded from artifact `junctionlms-nuget-spdx-inventories` (ID `16120522861`) and parsed successfully. SHA-256 of the ZIP artifact: `183f5a623e1330ca953d2877ed66ed07c9be516ec95add92123c12f1ae50563b`. Artifact expiration: 2027-01-07. The SPDX generator intentionally leaves license declarations/conclusions at `NOASSERTION`; it is a package-level inventory and not a full dependency graph, legal opinion, provenance attestation, or complete source/binary SBOM. Legal review remains outstanding.

Workflow: https://github.com/haseeb1984/JunctionLMS/actions/runs/47954226406

## 14. SPDX inventory structural validator CI evidence — 2026-12-08

A standard-library Python validator was added at `modern/compatibility/mysql-provider-microting/validate-spdx-inventories.py` and wired into the modern workflow after both inventory-generation steps and before artifact upload.

The validator checks JSON parsing and selected SPDX 2.3 document/package invariants: required document fields, SPDX identifier syntax and uniqueness, duplicate package identities, package license fields remaining explicitly `NOASSERTION`, NuGet PURL shape, SHA-512 checksum shape, relationship endpoint references, and exact DESCRIBES coverage of the package records. Local fixture checks accepted a valid fixture and rejected a duplicate package identity.

Exact CI evidence:
- Validator implementation commit: `005ef53bc347ab0745a1752f284aa5a5a2f8deaf`.
- Workflow wiring commit: `d5c06e94db3ba29258f2003e7be5e62adfef4b74`.
- Workflow run #47963981047: https://github.com/haseeb1984/JunctionLMS/actions/runs/47963981047
- React/TypeScript web build — PASS.
- ASP.NET Core API (.NET 10) build — PASS.
- API authentication and tenancy tests — PASS.
- MySQL 8.4 / EF Core 10 compatibility — PASS, including both SPDX generation steps, structural validator, artifact upload, dependency license-metadata checks, and Microting package signature verification.

Scope limitation: this is a targeted structural/invariant validator, not validation against the complete official SPDX JSON schema or an independent SPDX conformance suite. It does not establish license compatibility, legal clearance, complete dependency relationships, source/binary provenance, or a full SBOM. The package inventories remain evidence for independent legal review only. Path B legal review, named dependency/security owners, approved vulnerability response targets, funded provider-exit contingency, final residual-risk acceptance, and production integration approval remain outstanding. No production migration, customer-data operation, merge, or deployment is authorized. Phase 3 remains IN PROGRESS; Phase 4 remains gated.


## 15. SPDX validator regression suite CI evidence — 2026-12-08

A regression suite was added at `modern/compatibility/mysql-provider-microting/test_validate_spdx_inventories.py` and wired into the MySQL compatibility job before the inventory validation/upload steps.

The six regression cases cover:
- Accepting a structurally valid fixture.
- Rejecting duplicate package identity.
- Rejecting a missing NuGet PURL.
- Rejecting a relationship that references an unknown SPDX identifier.
- Rejecting a malformed SHA-512 checksum.
- Rejecting an asserted package license where the generator's review-pending policy requires `NOASSERTION`.

CI evidence:
- Regression test file commit: `2533295` (short SHA).
- Workflow commit: `61c6112` (short SHA).
- Workflow run #47964714044: https://github.com/haseeb1984/JunctionLMS/actions/runs/47964714044
- React/TypeScript web build — PASS.
- ASP.NET Core API (.NET 10) build — PASS.
- API authentication and tenancy tests — PASS.
- MySQL 8.4 / EF Core 10 compatibility — PASS, including all six regression tests, SPDX generation, structural validation, inventory artifact upload, dependency license-metadata gates, and Microting package signature verification.

These tests exercise the project's targeted validator; they do not make it a complete official SPDX schema/conformance validator. The package-level inventories still require independent legal and provenance review. Path B legal review, named dependency/security owners, approved vulnerability response targets, funded provider-exit contingency, final residual-risk acceptance, and production integration approval remain outstanding. No production migration, customer-data operation, merge, or deployment is authorized. Phase 3 remains IN PROGRESS; Phase 4 remains gated.

## 15. Latest provider and Identity verification — 2026-12-18

The latest completed modern CI run validates the expanded isolated compatibility harness on the current Phase 3 branch:

- Commit: `2d673815c6011f01f4a8b083c1cd69fe3515fd60` (PR merge-check SHA: `f8f438b42b209f80fce579d2ba5c37a85cc2f22e`).
- Workflow run #50215603868: https://github.com/haseeb1984/JunctionLMS/actions/runs/50215603868
- All five jobs PASS: API authentication/tenancy tests, MySQL 8.4 / EF Core 10 compatibility, React/TypeScript build, ASP.NET Core API build, and non-root API container runtime smoke test.
- Microting provider harness: fresh migrations and repeat-migrate idempotency; CRUD and common query translation; transaction rollback; unique-index enforcement; tenant-scoped student insert/list/read/update; case-insensitive admission uniqueness; concurrent duplicate registration with exactly one winner; and stale-writer conflict preventing lost updates — PASS.
- Identity harness: generated migration apply, rollback removing all seven Identity tables, re-apply recreating all seven tables; password hashing/verification; normalized username uniqueness; database duplicate normalized-email rejection; password-reset token replay rejection; email-confirmation token persistence; security-stamp rotation; SignInManager generic failure and lockout; and role-store persistence — PASS.
- SPDX 2.3 inventories validated: 17 provider package records and 27 Identity package records. Both dependency license-metadata gates and Microting NuGet repository signature verification — PASS.

The run exposed a test-harness-only cleanup defect: deleting rows through EF's revision concurrency token caused a false concurrency exception after the independent writer test. Cleanup now uses `ExecuteDeleteAsync` solely against the guarded disposable compatibility database, keeping cleanup separate from business update semantics. The corrected exact-head run above passes.

**Boundary:** these results qualify only the tested disposable MySQL/provider and Identity scenarios. They do not close independent legal review, operational ownership, vulnerability response approval, funded provider-exit contingency, provider-exit rehearsal, production hosting validation, or final residual-risk acceptance. No production API provider registration, production Identity/tenant persistence, production migration, merge, or deployment is authorized by this evidence. Phase 3 remains IN PROGRESS; Phase 4 remains gated.
