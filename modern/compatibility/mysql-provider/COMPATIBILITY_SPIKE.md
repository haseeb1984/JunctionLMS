# MySQL / EF Core provider compatibility spike

**Status:** IN PROGRESS — implementation added; runtime verification pending  
**Date:** 2026-11-27  
**Scope:** Isolated disposable MySQL database only. This spike does not configure the production API or authorize production database changes.

## Decision baseline

- The initial rebuild database remains MySQL only.
- The API target remains `net10.0`.
- EF Core 10 is the target ORM major version for this spike.
- Provider selection is not considered complete until the isolated CI test passes and package licensing/maintenance risks are reviewed.

## Provider candidate findings

### Oracle MySQL Connector/NET EF provider

Candidate package: `MySql.EntityFrameworkCore` **10.0.12**.

NuGet package metadata reports:
- EF Core 10 target dependency: `Microsoft.EntityFrameworkCore >= 10.0.12` and relational package `>= 10.0.12`.
- `.NET 10` is a compatible target framework.
- Package description states support for EF Core 8, 9 and 10.
- Provider configuration uses `UseMySQL(connectionString)`.

Additional current official documentation check (2026-11-29):
- Connector/NET 26.10.0 explicitly maps EF Core 10.0 to .NET 10 and requires MySQL Server 8.0 or later. The package's 10.0.12+MySQL26.10.0 version metadata is consistent with that Connector/NET line.
- NuGet lists 10.0.12 as published 2026-10-21 and records the license as `GPL-2.0-only WITH Universal-FOSS-exception-1.0`. This is package metadata, not a legal opinion or distribution clearance.

Sources:
- https://www.nuget.org/packages/MySql.EntityFrameworkCore/10.0.12
- https://dev.mysql.com/doc/connector-net/en/connector-net-entityframework-core.html
- https://dev.mysql.com/doc/connector-net/en/connector-net-versions.html

### Pomelo comparison

The Pomelo release page currently identifies stable 9.0.0 as compatible with EF Core 9.0.x; its EF Core 10 work is tracked separately. It is therefore not selected as the EF Core 10 candidate for this spike.

Sources:
- https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql/releases
- https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql/issues/2007
- https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql/pulls/2047

### Risks / review gates

- NuGet lists the package license as GPL-2.0-only WITH Universal-FOSS-exception-1.0. Legal/commercial distribution implications must be reviewed before production adoption. The provider documentation also lists Memory-Optimized Tables as unsupported.
- Official Connector/NET documentation now explicitly lists EF Core 10.0 on .NET 10 for Connector/NET 26.10.0. This resolves the earlier documentation-matrix discrepancy at the published compatibility-metadata level only; it does not replace restore, compile or runtime testing.
- Provider maintenance cadence, MySQL server-version support, migration behavior, transaction behavior, generated SQL, concurrency handling and known limitations remain subject to verification.
- This spike uses MySQL 8.4 in CI. It does not imply MariaDB support or add another database target.

## .NET 10 runtime and hosting evidence

- As of 2026-11-29, .NET 10 is an active Long-Term Support release with support scheduled through 2028-11-14. Microsoft's support policy lists .NET 10.0.15 as the latest patch, released 2026-11-10. Keep CI and deployed runtimes on the supported `10.0.x` feature band and apply current servicing patches rather than pinning an obsolete patch.
- Microsoft publishes ASP.NET Core/.NET 10 runtimes for Linux and Windows; Windows downloads include the ASP.NET Core Hosting Bundle for IIS. This supports the technical availability of common Linux/Windows hosting profiles, not proof that any particular shared-hosting, VPS or cloud account permits .NET 10 hosting.
- Actual hosting acceptance remains open: record the intended provider/plan, OS image, architecture, reverse-proxy or IIS mode, process model, environment-variable/secret support, persistent file storage, outbound MySQL connectivity/TLS and deployment/rollback method, then run a deploy-and-health-check on that target.
- The current repository has not supplied a confirmed target hosting plan/account or a live deployment test. Therefore hosting status remains NOT VERIFIED.

Sources:
- https://dotnet.microsoft.com/en-us/platform/support/policy
- https://dotnet.microsoft.com/en-us/download/dotnet/10.0
- https://learn.microsoft.com/en-us/dotnet/core/install/windows

## Isolated test harness

Project: `modern/compatibility/mysql-provider/JunctionLms.MySqlCompatibility.csproj`

The harness uses a dedicated table named `__JunctionLmsCompatibilityProbe` and a migration with a dedicated migration ID. It does not drop the database or modify school/production tables.

CI checks are intended to verify:
1. NuGet restore and compilation on .NET 10 / EF Core 10.
2. Connection to a disposable MySQL 8.4 service.
3. Migration application, migration-history assertion and repeated-migrate idempotence.
4. Insert, generated primary key and query round-trip.
5. Transaction rollback.
6. Optimistic concurrency conflict detection.
7. Unique-index enforcement.
8. Cleanup of the probe row.

## Current verification state

| Check | Status |
|---|---|
| Package metadata and version compatibility review | COMPLETE (static source review; Connector/NET 26.10 / EF Core 10 / .NET 10 matrix checked) |
| Isolated test project and migration authored | IMPLEMENTED — compile/runtime not yet verified |
| MySQL 8.4 CI service/job authored | IMPLEMENTED — workflow run not yet verified |
| API build | NOT VERIFIED |
| Web build | NOT VERIFIED |
| MySQL migration history / repeated-migrate idempotence / CRUD / transaction / concurrency / unique index | NOT RUN / NOT VERIFIED |
| Package licensing review | PENDING — legal/commercial distribution approval required |
| .NET 10 LTS lifecycle / published Linux+Windows runtime availability | COMPLETE (official documentation review only) |
| Actual target hosting provider/plan deployment and health check | NOT VERIFIED |
| Production provider adoption | NOT APPROVED |

Modern scaffold workflow runs on both `pull_request` and `push` events have completed with every job reporting failure before any step executes. The latest observed pair is PR run `45933166141` and push run `45933153709`; the push run's three job records also expose `steps: null` and no log URLs. For the PR run, the GitHub Jobs API returned empty step arrays, `runner_id: 0`, and an empty runner name for all three jobs; log retrieval previously returned `BlobNotFound`. This confirms the issue is not limited to the PR trigger, but does not establish whether the cause is repository Actions configuration, runner provisioning, billing/limits, or another platform-side condition. Do not label it a source-code failure or a successful test. API build, web build, NuGet restore, MySQL migrations, CRUD, transaction and concurrency checks remain **NOT VERIFIED / NOT RUN** until actual job steps execute.

## Acceptance gate

Do not add the provider to the production API or begin DB-backed feature work until:
- the CI runner executes all three jobs successfully;
- package restore/build and MySQL 8.4 migration/behavior tests pass;
- any provider-specific failures are fixed and retested;
- licensing and maintenance risks are reviewed;
- the outcome is recorded in the roadmap and approved architecture baseline.


### Follow-up CI evidence — 2026-11-29

- Added the `workflow_dispatch` trigger to `.github/workflows/modern-scaffold-build.yml` in commit `02b63f812b36bcf59a33842953bf45b7cc8e4d88`. The same commit triggered fresh push and PR runs.
- Fresh push run `46257220687` again completed with all three jobs failing before any steps. The raw Jobs API shows `runner_id: 0`, blank `runner_name`, and `steps: []` for each job. PR run `46257224537` has the same no-step failure pattern.
- A controlled retry of failed jobs on push run `46257220687` was accepted (attempt 2) but again completed with all three jobs failing before steps; the retry job records also show `runner_id: 0`, blank runner names and empty steps. Log retrieval returns `BlobNotFound`.
- A read of the repository Actions permissions endpoint was not available through the connected GitHub integration, so the underlying platform/account configuration remains unknown. Do not infer a billing, permission, runner quota or source-code cause.
- `workflow_dispatch` is now configured, but this integration did not expose a workflow-dispatch action; no manual dispatch was performed.
- API/Web builds, NuGet restore and MySQL runtime tests remain **NOT RUN / NOT VERIFIED**. The CI blocker remains before job steps.

- Additional isolation check: the independent legacy workflow `legacy-seekergateway-build.yml` also failed on the same push/PR event window. Legacy PR run `46257292404` has its sole job with `runner_id: 0`, blank runner name and an empty steps array; its log is unavailable. This shows the pre-step runner failure is not specific to the modern workflow definition. It is consistent with a repository-wide Actions execution/runner problem, but does not identify the underlying setting or platform cause.

- Owner-side troubleshooting checklist added: [`docs/GITHUB_ACTIONS_RUNNER_TROUBLESHOOTING.md`](../../docs/GITHUB_ACTIONS_RUNNER_TROUBLESHOOTING.md), commit `468e8fa858012a5d083fede64d4f03d0320463ed`. It documents the observed no-runner evidence, safe Settings checks and criteria for clearing the blocker.


### Follow-up official compatibility and hosting review — 2026-11-29

- Updated the official Connector/NET matrix: Connector/NET 26.10.0 lists EF Core 10.0 on .NET 10, and requires MySQL Server 8.0 or later. This is consistent with the isolated candidate package `MySql.EntityFrameworkCore` 10.0.12 (`+MySQL26.10.0`). It improves confidence in the selected candidate but is still vendor-declared compatibility, not executed proof.
- Confirmed from Microsoft's support policy, last updated 2026-11-10, that .NET 10 remains active LTS through 2028-11-14 and its latest listed patch is 10.0.15 (released 2026-11-10). CI/runtime patch levels must be kept current.
- Official Microsoft downloads document Linux and Windows ASP.NET Core runtime availability and the Windows IIS Hosting Bundle. No target hosting account/plan has been identified or deployed to, so actual hosting support remains NOT VERIFIED.
- Package license remains `GPL-2.0-only WITH Universal-FOSS-exception-1.0` in NuGet metadata. No legal interpretation or commercial redistribution clearance is claimed; production adoption remains blocked pending review.
- No source code, production API dependencies, production database, credentials or school data were changed by this review. No build or runtime test was run.


### Servicing patch correction — 2026-11-29

- The prior note naming SDK 10.0.404 / ASP.NET Core Runtime 10.0.10 as the latest patch was stale. Microsoft's current support-policy table lists .NET 10.0.15, released 2026-11-10. Use the current supported `10.0.x` servicing line; verify the exact SDK/runtime installer for the selected OS at deployment time. This correction is documentation-only and does not change the target framework.


### Latest CI runner recheck — 2026-11-29

- Commit `4df7a40252221b2f584b44817b3eaae68930f8b1` has a completed PR-associated Modern scaffold build run `46258036589` with conclusion `failure`. Its three jobs (ASP.NET Core API, React/TypeScript web, and MySQL 8.4 / EF Core 10 compatibility) all report `steps: null` and no log URL.
- The independent legacy workflow on the same commit has run `46258036574`, also concluded `failure`; its single build job likewise reports `steps: null` and no log URL.
- These latest job summaries provide no executed-step evidence. They do not identify the underlying cause. Do not infer runner quota, billing, permissions, account configuration or a source-code defect from this response alone.
- API/Web builds, package restore, and MySQL runtime compatibility tests remain **NOT RUN / NOT VERIFIED**. No retry was initiated because the jobs again failed without step execution; repeating retries without an owner-side Actions configuration check would add no useful evidence.
- The latest commit and job records were checked through the connected GitHub integration on 2026-11-29. No application source, production dependency, database, credential or school data was changed by this recheck.


### React/TypeScript dependency reproducibility check — 2026-11-29

- Reviewed `modern/web/package.json`, `tsconfig.json`, `vite.config.ts` and the modern scaffold workflow on the working branch.
- The web build script is `tsc -b && vite build`; CI selects Node.js 22 and invokes `npm install --no-audit --no-fund` followed by `npm run build`.
- A repository lookup for `modern/web/package-lock.json` returned GitHub 404 (file absent). Therefore the dependency graph is not lockfile-pinned and CI does not use `npm ci`; installs may resolve different compatible package versions over time. This is a reproducibility gap, not proof of a current build failure.
- Do not hand-author or guess a lockfile. Generate it with the intended npm version using a successful dependency resolution, commit it, then change CI to `npm ci --no-audit --no-fund` and verify a clean build. This work remains pending because the current Actions jobs do not start and no verified npm dependency-resolution environment is available in this workflow.
- Static configuration review only; TypeScript compilation and Vite production build remain **NOT RUN / NOT VERIFIED**.


### CI runner recheck after web reproducibility review — 2026-11-29

- The documentation-only commit `3f799fba3aa67efbf1e95e1360b96701193cd727` triggered Modern scaffold run `46258513824` and independent legacy workflow run `46258513820`.
- Modern run jobs (API, Web and MySQL compatibility) all concluded `failure`; GitHub's jobs response returned `steps: null` and `logs_url: null` for all three. The legacy job had the same no-step/no-log result.
- This is further evidence that the failure occurs before workflow steps and is not specific to the modern build definition. It still does not establish the platform/account root cause.
- No retry was initiated: without job steps or logs, another retry would not test the source changes or provide new diagnostic evidence. Owner-side Actions settings/runner investigation and a manual workflow dispatch remain outstanding.
- The missing npm lockfile remains an identified reproducibility gap; no lockfile was fabricated and no npm build was claimed.
- API build, Web build, package restore and MySQL runtime tests remain **NOT RUN / NOT VERIFIED**. Phase 3 remains open and blocked.



### Current CI and API foundation preflight — 2026-11-29

- Rechecked the latest working-branch commit `c50eb316d5b330b63eac2fa98be1bd5bb0973bcd`. Modern workflow push run `46258827223`, Modern PR run `46258832209`, and independent legacy PR run `46258832163` all concluded `failure`.
- The three Modern jobs (API, Web and MySQL compatibility) and the legacy build job all report `steps: null`. No source build, package restore or database test execution is evidenced. These repeated results still do not identify the runner/platform root cause.
- A bounded static preflight of `modern/api/JunctionLms.Api/Program.cs` found that the scaffold registers authorization but no authentication scheme and does not call `UseAuthentication()`. It also orders `UseAuthorization()` before the tenant-resolution and module-entitlement middleware. The current scaffold has no real protected business endpoints, so this is not evidence of an exploitable live endpoint; it is a foundation defect that must be resolved before protected APIs are introduced. Authentication must establish the principal first, and trusted tenant context must be resolved before any authorization policy that depends on it.
- The existing tenant/module middleware files remain preliminary scaffold artifacts, not accepted security controls. Do not treat their presence as verified multi-tenancy or module enforcement.
- This finding is recorded for the Phase 3 architecture-foundation checklist. No code-order change is made while the Phase 3 compatibility gate remains blocked; once CI execution is restored, correct the middleware/authentication pipeline and add focused authenticated/unauthenticated, missing/invalid tenant, cross-tenant and disabled-module negative tests before any feature endpoint is added.
- Current status remains: API/Web build, NuGet restore and MySQL 8.4 runtime tests **NOT RUN / NOT VERIFIED**; hosting deployment **NOT VERIFIED**; provider adoption **NOT APPROVED**; Phase 3 **IN PROGRESS / BLOCKED**.


### CI execution recovery and API dependency advisory — 2026-12-02

- Controlled rerun of Modern run `46321919371` started hosted runners and executed workflow steps, unlike the previous no-step failures.
- This run was associated with existing PR #6 and checked out merge ref `f4617aa78763335fee22003e43687233da7dac6f`, not the current working-branch HEAD. Its results are diagnostic only.
- Web dependency installation and production build passed on that PR merge ref.
- API restore failed with NU1903 on transitive `Microsoft.OpenApi 2.0.0` (GHSA-v5pm-xwqc-g5wc); the API build did not run.
- The API project dependency was updated from `Microsoft.AspNetCore.OpenApi 10.0.0` to `10.0.15` in commit `7b238290e7e5fb4b98c07b80847853d64ffd2498`. NuGet metadata for 10.0.15 specifies Microsoft.OpenApi >=2.13.0 and <3.0.0; the advisory fixes the affected 2.x line at 2.7.5. This should move the dependency graph onto a patched version, but it remains unverified until the current working-branch restore/build passes.
- The MySQL job had started its hosted runner but was still initializing its service container at the last check. Migration/CRUD/rollback/concurrency/unique-index smoke tests remain NOT RUN / NOT VERIFIED.
- Provider production adoption remains NOT APPROVED; licensing/maintenance review and actual MySQL runtime verification are still mandatory.


### Current CI verification update — run 46825050381 (2026-12-02)

- Run is associated with commit d2318bc440d98a1480e024b1a2a570279d3ba002; its API/Web job logs show checkout of merge commit 297ccb11859fe67ee40c79d3aec42a77ca17b9fe, which includes the working-branch changes merged into PR #6's historic base.
- API NuGet restore and Release build: **PASS**.
- React/TypeScript dependency installation and production build: **PASS**.
- MySQL 8.4 service container initialization, repository checkout and .NET 10 SDK setup: **PASS**. The isolated provider smoke-test command remains **IN PROGRESS** at the latest check; migration/CRUD/rollback/concurrency/unique-index outcomes are not yet available.
- This confirms the API package update resolves the NU1903 restore blocker in the tested merge ref. It does not complete provider compatibility acceptance.


### Isolated MySQL 8.4 / EF Core 10 test result — PASS (2026-12-02)

Workflow run [46825050381](https://github.com/haseeb1984/JunctionLMS/actions/runs/46825050381) completed the isolated compatibility smoke test successfully against the disposable MySQL 8.4 service (server version 8.4.13).

Verified by actual CI log output:
1. Provider connected, migration recorded, repeated migrate idempotent.
2. Insert, generated key and query round-trip.
3. Transaction rollback left no persisted row.
4. Optimistic concurrency conflict detected.
5. MySQL duplicate-entry error confirmed unique-index enforcement.
6. Harness ended with MYSQL EF CORE COMPATIBILITY SMOKE TEST PASSED.

The same run also passed API NuGet restore + Release build and React/TypeScript dependency install + production build. The API uses Microsoft.AspNetCore.OpenApi 10.0.15 after the transitive Microsoft.OpenApi advisory fix.

**Scope:** This is a PASS for the dedicated compatibility harness and disposable MySQL 8.4 environment only. It is not a production schema migration, production API DB integration, full query/performance proof, MariaDB support claim, or hosting deployment. Provider production adoption remains subject to licensing/commercial distribution and maintenance review. Phase 3 remains open until the remaining foundation and hosting gates are verified.

## Additional EF Core 10 provider candidate — Microting fork (2026-12-04)

A second MySQL-only provider candidate has been identified for isolated evaluation because the Oracle Connector/NET package's GPL/Universal-FOSS-Exception license remains a commercial-use legal gate.

Candidate: `Microting.EntityFrameworkCore.MySql` **10.0.14**.

Public-source findings checked 2026-12-04:
- NuGet identifies package version 10.0.14 as MIT-licensed, published 2026-10-29, and targeting EF Core 10 / .NET 10. It depends on MySqlConnector >= 2.6.2.
- The provider source repository is `microting/Pomelo.EntityFrameworkCore.MySql`, explicitly marked as forked from `PomeloFoundation/Pomelo.EntityFrameworkCore.MySql`. The fork's README documents the EF Core 10 and .NET 10 compatibility line and a rebranded assembly/namespace.
- The original Pomelo repository README now says that Pomelo supports EF Core 9 and earlier and directs EF Core 10+ users to Microting.
- The fork's README describes the package as a fast-moving version intended to follow .NET releases and directs feature requests to the originating repository. This means the MIT license is a promising legal alternative, but does not by itself establish commercial support, security response commitments, long-term governance or supply-chain assurance.
- Its published compatibility matrix reports MySQL 8.4 testing. This is vendor/repository documentation, not Junction LMS runtime evidence.

Sources:
- https://www.nuget.org/packages/Microting.EntityFrameworkCore.MySql/10.0.14
- https://github.com/microting/Pomelo.EntityFrameworkCore.MySql
- https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql

### Isolated evaluation work

A second disposable-database harness was added under `modern/compatibility/mysql-provider-microting/` using package 10.0.14. It is deliberately separate from the Oracle Connector/NET harness and is not referenced by the production API. The CI workflow now runs both providers against separate databases on the same disposable MySQL 8.4 service.

The Microting harness is designed to check:
1. .NET 10 / EF Core 10 restore and compilation.
2. Migration application, history recording and repeated-migrate idempotence.
3. Generated-key insert and query round-trip.
4. Transaction rollback.
5. Optimistic concurrency conflict detection.
6. Unique-index enforcement and probe-row cleanup.

Status at authoring: **IMPLEMENTED; CI RUNTIME VERIFICATION PENDING**. The package is not selected for production and no production provider dependency has changed. Its dependency closure, package signing/provenance, maintainer/security response, release process, known limitations and commercial support expectations still require review.

### Decision gate

Do not automatically replace the Oracle provider with Microting. Compare both candidates using:
- Successful CI execution of the same isolated MySQL 8.4 smoke-test contract.
- Exact transitive dependency and license inventory (including MySqlConnector and EF Core).
- Repository governance, maintainer continuity, security advisory/patch process and support expectations.
- Release provenance, package signing and source-to-package correspondence.
- Any behavior differences or provider-specific limitations.

The Microting candidate may remove the identified GPL licensing uncertainty if the exact package and all transitive licenses are confirmed MIT/permissive, but that determination requires a full dependency and legal review. Production adoption remains **NOT APPROVED** pending evidence and owner approval.



### Microting 10.0.14 isolated CI result — PASS (2026-12-05)

Workflow run [#145](https://github.com/haseeb1984/JunctionLMS/actions/runs/47316432998), triggered by the provider-evaluation changes on `work/legacy-mysql-local-setup`, completed with all four jobs successful:

- MySQL 8.4 / EF Core 10 compatibility job: **PASS**. Both the existing Oracle provider harness and the isolated Microting harness completed successfully against separate disposable databases on the same MySQL 8.4 service.
- API authentication and tenancy tests: **PASS**.
- ASP.NET Core API (.NET 10) restore/build: **PASS**.
- React/TypeScript production build: **PASS**.

The Microting harness verifies restore/compile, migration application and history, repeat-migrate idempotence, generated-key insert/query, transaction rollback, optimistic concurrency conflict and unique-index enforcement. This is isolated provider compatibility evidence only; it is not production API integration or proof of all EF query translations, production topology, recovery, performance or hosting.

### Microting package/source due-diligence update (2026-12-05)

Evidence checked against NuGet metadata and the exact source tag:

- NuGet lists `Microting.EntityFrameworkCore.MySql` 10.0.14 as MIT-licensed, targets `net10.0`, and declares runtime dependencies `Microsoft.EntityFrameworkCore.Relational >= 10.0.14 && <= 10.0.999` and `MySqlConnector >= 2.6.2`.
- The exact source tag `v10.0.14` resolves to commit `90cb82903918a35b3c1c4dd16b2a20a8b3dd628d`. GitHub reports that commit signature as verified/valid. The tagged source project confirms the same package ID and the two runtime PackageReferences; StyleCop is marked `PrivateAssets="All"`.
- The source README explicitly describes this as a fast-moving .NET release-following package and says it is not intended to implement new features in this package; feature requests are directed to the originating repository. This is a documented maintenance/support-model limitation, not evidence of a commercial support SLA.
- The package's NuGet page marks the `Microting.` prefix as reserved and identifies the NuGet owner as `microtingas`. Prefix reservation is an account/namespace control; it is not by itself package signing or build provenance evidence.
- The tagged source contains an MIT LICENSE. The verified Git commit signature strengthens source-tag integrity, but does not independently prove that the published .nupkg was built from that exact source commit.
- The direct dependency declarations are now identified, but the complete resolved transitive dependency closure and each resolved package's license still require a generated restore inventory. Package signature verification, source-to-package reproducibility, an explicit security response policy and commercial support expectations also remain unverified.

Sources:
- https://www.nuget.org/packages/Microting.EntityFrameworkCore.MySql/10.0.14
- https://github.com/microting/Pomelo.EntityFrameworkCore.MySql/tree/v10.0.14
- https://github.com/microting/Pomelo.EntityFrameworkCore.MySql/commit/90cb82903918a35b3c1c4dd16b2a20a8b3dd628d

### Updated decision status

Microting 10.0.14 is now **TECHNICALLY QUALIFIED FOR THE ISOLATED MYSQL 8.4 / EF CORE 10 SMOKE-TEST SCOPE**. It is **NOT APPROVED FOR PRODUCTION ADOPTION**. The Oracle provider remains a technically passing alternative with its separate GPL/Universal-FOSS-Exception legal gate. Do not select either provider for production until the exact dependency/license inventory, package provenance/signing, security/maintenance expectations and legal review are closed and the owner explicitly approves the selection.


### Microting dependency/license inventory and package signature evidence — 2026-12-05

Workflow run [#151](https://github.com/haseeb1984/JunctionLMS/actions/runs/47483524663), commit `028c8fdcf5dea9bfc3275331299d4241c9267b0a`, completed with all four jobs **PASS**:

- MySQL 8.4 / EF Core 10 compatibility (Oracle and Microting isolated harnesses): **PASS**.
- API authentication and tenancy tests: **PASS**.
- ASP.NET Core API (.NET 10) build: **PASS**.
- React/TypeScript web build: **PASS**.

The Microting harness again passed migration/repeated-migration, generated-key insert/query, rollback, optimistic concurrency and unique-index checks.

The generated restore inventory found **15 resolved NuGet packages** in the isolated Microting harness dependency closure. All 15 packages exposed an explicit MIT license expression in their package metadata; zero packages lacked explicit license metadata. This is a useful automated screening result, not legal advice and not proof that package metadata is legally conclusive. The inventory script is `modern/compatibility/mysql-provider-microting/print-dependency-inventory.py`.

The published `Microting.EntityFrameworkCore.MySql.10.0.14.nupkg` passed `dotnet nuget verify --all`; output identified a NuGet.org Repository signature and the command exited 0. This verifies the repository signature on the downloaded package. It does **not** prove reproducible source-to-package builds or eliminate the need to review package provenance and release controls.

**CI hardening follow-up:** inspection of run #151 logs showed that the initial signature-check step recorded the verifier's exit code but did not fail the job for a non-zero code. The observed verification itself returned 0, but the workflow enforcement was insufficient. Commit `c6f06aa84f0845ccc9be7d31bec80691f9e21f2a` changes the step to fail if the package is absent or signature verification fails. That enforcement change requires its own subsequent CI run before it is considered verified.

Sources/evidence:
- [Workflow #151](https://github.com/haseeb1984/JunctionLMS/actions/runs/47483524663)
- [Workflow enforcement hardening commit](https://github.com/haseeb1984/JunctionLMS/commit/c6f06aa84f0845ccc9be7d31bec80691f9e21f2a)
- [Microting NuGet package 10.0.14](https://www.nuget.org/packages/Microting.EntityFrameworkCore.MySql/10.0.14)
- [Microting v10.0.14 source tag](https://github.com/microting/Pomelo.EntityFrameworkCore.MySql/tree/v10.0.14)

### Remaining provider adoption gates

1. Obtain legal review of the resolved package/license inventory and distribution/hosting model.
2. Obtain owner acceptance of the fork's maintenance/governance model, absence of a demonstrated commercial support SLA, and security response expectations.
3. Review remaining provider behavior coverage (EF query translation, supported MySQL types/collations, retry/failure behavior, migration evolution, performance, backup/restore and deployment topologies).
4. Establish source-to-package provenance/reproducibility expectations and ongoing dependency/license monitoring.
5. Record explicit owner approval before adding the provider to production API or creating production schema migrations.

No production provider package has been selected or added to the production API. Persistent tenant membership and Identity persistence remain gated on provider selection and approval.


### Upstream ecosystem and maintenance-risk review — 2026-12-05

Additional public ecosystem evidence:

- The original `PomeloFoundation/Pomelo.EntityFrameworkCore.MySql` repository README now explicitly says its package supports EF Core 9 and earlier and directs EF Core 10+ users to `Microting.EntityFrameworkCore.MySql`. This is meaningful upstream ecosystem direction for the EF Core 10 candidate, but it is not a warranty, security SLA or commercial support commitment.
- The original repository's public issue tracker has recent questions about maintenance/defunct status and governance/NuGet ownership (including issues #2040, #2044, #2046 and #2051). These are community questions and signals to investigate, not verified findings that the Microting fork itself is abandoned or insecure.
- The original Pomelo repository remains a large, established project, but its own current README routes EF Core 10 consumers to the Microting fork. The fork therefore inherits a significant share of the original ecosystem's code lineage while also introducing a distinct maintainer/governance dependency.
- The Microting README's fast-moving release approach and direction of feature requests to the originating repository, together with the absence of a documented commercial SLA located in this review, means Junction LMS should plan for self-support: pin exact versions, run provider CI on every upgrade, monitor advisories, preserve a tested rollback path and be prepared to maintain a controlled fork if upstream support becomes unavailable.

This review does not close the maintenance/security gate. Obtain explicit owner acceptance of the support model and decide who inside the product organization owns provider patching and incident response before production adoption.

Sources:
- https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql
- https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql/issues/2040
- https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql/issues/2044
- https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql/issues/2046
- https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql/issues/2051
- https://github.com/microting/Pomelo.EntityFrameworkCore.MySql


### Signature enforcement follow-up — workflow #153 (2026-12-05)

The workflow shell step was hardened in commit `c6f06aa84f0845ccc9be7d31bec80691f9e21f2a`: missing package now exits non-zero, and `dotnet nuget verify --all` is allowed to fail the job. Workflow [#153](https://github.com/haseeb1984/JunctionLMS/actions/runs/47484662364) completed with all four jobs successful, including the Microting package signature verification step. The separate provider smoke-test, API test/build and React/TypeScript build jobs also passed.

The automated restore inventory for the isolated Microting harness reported 15 resolved packages, each with an explicit MIT license expression; no package in that resolved closure lacked license metadata. Treat this as screening evidence only, not legal advice or conclusive license interpretation.

The NuGet.org repository signature verification command completed successfully in the enforced CI step. This confirms the downloaded package's repository signature under NuGet's verifier; it does not establish reproducible source-to-package provenance.

Updated status: technical compatibility, isolated harness query-translation coverage, package metadata inventory and enforced package signature verification are now CI-verified. Production adoption remains NOT APPROVED pending legal review and explicit owner acceptance of the fork's maintenance/security support model.