# Junction LMS — Fresh Rebuild Implementation Roadmap

**Status:** Phase 3 IN PROGRESS / BLOCKED at GitHub Actions job startup  
**Architecture direction:** Owner-approved fresh modern rebuild  
**Working branch:** `work/legacy-mysql-local-setup`  
**Database target:** MySQL (provider/runtime support must pass the Phase 3 compatibility gate)  
**Phase policy:** Strictly sequential; one phase at a time. No phase closes without implementation (where applicable), consolidated testing, audit, gap fixing, documentation, evidence and sign-off.

## Owner continuity clarification — 2026-11-27

The owner has clarified that the comprehensive legacy-project review/audit and the writing of the new requirements were completed before requesting the rebuild. Do not restart the legacy audit or repeat already completed requirements work merely because older status text below says discovery is incomplete. Treat the previously completed review and requirements as the project baseline.

The current repository still contains historical/static evidence registers with incomplete or stale status labels. Reconcile those records against the existing approved requirements only where a specific contradiction or missing implementation-critical decision blocks progress. Do not represent static source checks as runtime verification. The next active engineering task is the Phase 3 technology compatibility spike (SDK/runtime, React toolchain, EF Core 10 + MySQL provider, isolated DB/migration and hosting profile). Any unresolved technical gate must be tested narrowly; it is not a reason to repeat the full legacy audit.

This clarification records the owner's stated project history and direction; it does not claim that builds, migrations, runtime tests or modern application features have already passed.

## Mission

Build Junction LMS as a new, secure, maintainable, multi-tenant school platform. The purchased legacy application is a **reference system** for discovering and preserving verified workflows and business rules; it is not the application runtime to incrementally modernize. Build a fresh schema. Do not migrate the legacy sample/demo database or its credentials.

## Owner-approved architecture direction

- **Strategy:** Fresh rebuild, not incremental modernization/strangler migration.
- **Frontend:** React + TypeScript.
- **Backend:** ASP.NET Core, targeting .NET 10 subject to SDK, hosting and dependency compatibility verification.
- **Database:** MySQL is the selected initial target. EF Core 10 provider selection and migration compatibility must be proven in a bounded spike before foundation implementation is accepted. Do not claim support for PostgreSQL, SQL Server or MongoDB unless separately approved and verified.
- **Application architecture:** Modular monolith with clear Domain, Application, Infrastructure and API/Presentation boundaries. Do not introduce microservices without a measured requirement and owner approval.
- **Tenant model:** Multi-tenancy, trusted tenant resolution, tenant-scoped authorization and data isolation are mandatory platform foundations. Branch/Campus Management remains an optional module and is not the tenant boundary.
- **Module allocation:** Only platform Super Admin assigns/enables modules for a tenant. School Admin cannot self-enable modules or grant platform privileges. Keep platform module catalogue, tenant entitlement, runtime module state and user permission distinct.
- **Identity:** Centralized identity separate from Student/Staff/Guardian profile records; adaptive password hashing; no plaintext password migration or exposure.
- **Data:** Fresh schema and controlled development seed data. Legacy sample rows/passwords are not migrated.
- **Storage:** Storage abstraction with private, authorized, tenant-scoped file access. Concrete storage providers are subject to deployment-profile verification.
- **Operations:** Environment-based secrets, structured logs, health checks, repeatable migrations, CI, tested backup/restore and documented rollback.
- **Quality targets:** Risk-appropriate OWASP ASVS verification and WCAG 2.2 AA. These are targets, not current compliance claims.

See [ADR-006 — Fresh Modern Rebuild](../modern/ADR-006-FRESH-MODERN-REBUILD.md) for the decision record and constraints.

## Verified legacy baseline (reference only)

- Legacy solution: `SeekerGateway.sln`, with Web, Models, DataAccess and Repository projects.
- The current legacy project files target .NET Framework 4.6.2; this is a reference-system fact, not the target runtime.
- Legacy application uses ASP.NET MVC 5/System.Web and EF6-era dependencies.
- Existing MySQL setup and scripts are useful local/reference evidence only. They do not establish that the new EF Core provider or schema is production-ready.
- The source/schema/runtime/security inventory is incomplete. Controller/view/model presence is not proof of a complete or secure workflow.
- Legacy database/seed data are sample/demo data. No legacy password or sample-record migration is required or approved.

## Sequential phases

### Phase 0 — Governance, architecture decision and repository baseline (RECORDED)

Deliverables:
- Owner-approved fresh rebuild direction recorded in ADR-006.
- One-working-branch policy and phase-gate rules recorded.
- Conflicting roadmap statements reconciled.
- Baseline branch, repository state, risks and evidence limitations documented.
- Definition of Done and status vocabulary: PASS, FAIL, NOT RUN, BLOCKED.

Exit gate:
- Architecture direction and governance are documented consistently.
- Current working branch and relevant repository baseline are confirmed.
- No unresolved governance conflict remains.

### Phase 1 — Legacy system discovery (OWNER-ATTESTED COMPLETE; existing audit artifacts are baseline)

Completion basis: the owner confirms that the legacy review/audit was completed before the rebuild request. Use the committed inventory, controller/action reviews, schema reconciliation, identity/authorization and workflow evidence as the accepted discovery baseline. Do not restart this work. Historical source/runtime limitations remain recorded in those artifacts and do not need to be re-audited unless a concrete implementation blocker or contradiction is found.

For every discovered surface record: source evidence, purpose, actor, input/output, side effects, data sensitivity, tenant/resource ownership, dependencies, current behavior, unknowns and modern disposition.

Tests/evidence:
- Inventory consistency and route/action coverage reconciliation.
- Schema/data dictionary and relationship review.
- Representative workflow walkthroughs where a safe local demo is available.
- Explicit NOT RUN/BLOCKED labels where runtime access is unavailable.

Exit gate:
- Traceability from each in-scope legacy surface to a documented requirement, retained behavior, approved exclusion or open question.
- No unexplained critical workflow or data-domain gap.

### Phase 2 — Product requirements, roles, workflows and security baseline (OWNER-ATTESTED COMPLETE; approved requirements are baseline)

Completion basis: the owner confirms that the new requirements were written before the rebuild request. Treat the existing approved requirements, architecture decision and security/tenancy audit documents as baseline. Do not repeat requirements discovery. A specific unresolved business rule may still block its dependent feature; resolve it narrowly when that implementation is reached, without reopening Phase 2 wholesale.

Preserve the approved acceptance journeys and distinctions already recorded in the requirements register and system flow map, including separate school fee collection and Junction SaaS subscription billing.

Tests/evidence:
- Role/action/resource/module matrix.
- Tenant-isolation and authorization threat model.
- Acceptance criteria and negative-test catalogue.
- Unresolved business rules presented for owner decision, not invented.

Exit gate:
- Functional baseline, role matrix, security requirements and module priorities approved.
- Critical product/security questions resolved or explicitly block the dependent scope.

### Phase 3 — Technology compatibility spike and architecture foundation

Before committing to implementation dependencies, verify:
- Available .NET SDK/runtime and target deployment-host support for .NET 10.
- React/TypeScript toolchain and supported build process.
- EF Core 10 + maintained MySQL provider compatibility, migrations, transactions, indexes, concurrency and critical query behavior.
- Local/XAMPP development connectivity and at least one intended deployment profile.
- CI build/test capability and secret/configuration handling.

After the spike passes, establish the modular-monolith solution boundaries, API conventions, dependency rules, validation, error handling, logging, health checks, configuration, database migrations, test harness and CI.

Exit gate:
- Reproducible clean build and automated checks.
- MySQL migrations and integration smoke tests pass in an isolated development database.
- Hosting/runtime assumptions are evidence-backed.
- Architecture decisions and dependency versions are recorded.

### Phase 4 — Platform identity, tenant lifecycle and authorization

Implement platform Super Admin bootstrap/protection, tenant provisioning and lifecycle, centralized identity, secure sign-in/sign-out/recovery, session revocation, tenant membership, role/permission policies, module entitlement enforcement and audit events.

Exit gate:
- Positive and negative identity/authorization tests pass.
- Cross-tenant read/write/search/export/file/background-job tests deny access.
- School Admin cannot self-assign platform roles or module entitlements.
- Passwords and secrets never appear in responses, logs or profile records.

### Phase 5 — Core school setup and people

Implement approved tenant-scoped school profile/settings, academic years/terms, classes, sections, subjects, staff/teachers, students and guardians, including validated relationships and account/profile separation.

Exit gate:
- Full role-wise school setup and people workflows pass.
- Tenant and relationship authorization tests pass.
- Data constraints, audit and pagination are verified.

### Phase 6 — Academic and learning workflows

Implement only the approved scope: timetable, attendance, syllabus/content, assignments, student submissions/feedback where required, exams, schedules, marks, grades, report cards, promotion and certificates.

Exit gate:
- Complete teacher/student/guardian/admin journeys pass.
- Academic rules, duplicate prevention, correction/approval and publication behavior are verified.
- No partial CRUD screen is represented as a complete workflow.

### Phase 7 — Finance and HR

Implement approved fee heads, invoices, receipts, payment transactions, partial payments/refunds/reversals, discounts/dues, income/expenses, accounting reports, staff HR and payroll as approved.

Keep student/school fee accounting separate from Junction SaaS subscription billing.

Exit gate:
- Server-side calculations, transaction invariants, idempotency where applicable, audit and reconciliation tests pass.
- Financial permissions and cross-tenant isolation pass.

### Phase 8 — Optional school operations modules

Implement only modules approved in Phase 2 and only after their dependencies are complete. Candidates from legacy discovery include library, transport, hostel, visitors, events, holidays, notices/news, documents, email and notifications.

Every module must have explicit entitlement checks across APIs, background work, files, exports and navigation. Disabled modules must not remain reachable through alternate routes.

Exit gate:
- Each enabled module passes its own end-to-end acceptance and entitlement-negative tests.
- Unapproved or incomplete modules remain unavailable and are documented as such.

### Phase 9 — Shared experience, reporting and integrations

Complete responsive role-specific navigation, dashboards, reports, exports, notifications, localization, accessibility, search and approved integrations. Apply tenant, role, module and resource authorization to every result and export.

Exit gate:
- Approved journeys work across supported screen sizes and roles.
- Accessibility, export privacy and report reconciliation checks pass.
- Integrations are tested against their documented contracts.

### Phase 10 — Security, performance and operational hardening

Perform risk-based OWASP ASVS verification, dependency and secret scans, threat-model retest, performance/load tests, query/index tuning, observability review, backup/restore drills, retention checks and resilience tests.

Exit gate:
- No unresolved critical/high in-scope defects.
- Agreed performance and recovery objectives are met with evidence.
- All medium/low findings have documented disposition.

### Phase 11 — Deployment readiness and environment verification

Verify each explicitly supported profile independently: local/on-premises, VPS/conventional hosting and Azure/cloud as selected. Complete environment configuration, secrets, TLS, domain/DNS where applicable, CI/CD, database migration rehearsal, persistent file storage, monitoring, alerts, backups, restore, rollback and operational runbooks.

Exit gate:
- Every claimed deployment profile has a successful clean deployment and smoke-test evidence.
- Backup/restore and rollback rehearsals pass.
- No environment is advertised as supported based on assumptions.

### Phase 12 — Final acceptance, training and handover

Run consolidated end-to-end regression across all approved roles/modules, security and tenant-isolation suite, accessibility/performance checks, data/report reconciliation, documentation review, user training and support handover.

Exit gate:
- Owner acceptance recorded.
- All in-scope requirements verified.
- No unresolved critical/high defects.
- Evidence, runbooks, known limitations and training material handed over.

## Strict phase gate / Definition of Done

A phase is not complete because code was written or a screen appears to work. Every phase must satisfy all applicable items:

1. Requirements and acceptance criteria are mapped to source changes and tests.
2. Implementation and architecture review are complete.
3. Relevant unit, integration, end-to-end, regression, security and negative tests pass.
4. Clean build succeeds using documented tooling.
5. Database changes are repeatable and non-destructive; backup/restore is verified when data is affected.
6. Role-wise workflows and relevant failure/correction paths pass.
7. Tenant, module, resource and privacy boundaries pass negative tests.
8. No unresolved critical/high in-scope defects; other findings have an explicit disposition.
9. Documentation, training material, audit report, commands, environment, commit SHA and evidence are updated.
10. Every in-scope requirement is verified; any untestable item is NOT RUN/BLOCKED and prevents phase closure unless explicitly excluded by the owner.
11. Phase exit checklist is marked PASS and owner sign-off is recorded.

Only after the current phase is 100% complete, audited, verified and signed off may the next phase begin.

## Branch and change-control policy

- Use the existing `work/legacy-mysql-local-setup` as the single working branch unless repository evidence requires owner review.
- Do not create additional phase, feature or documentation branches.
- All phases use the same working branch.
- Inspect `main` and the working branch before any merge.
- Merge a phase to `main` only after its complete phase gate and owner sign-off; then continue the next phase on the same working branch.
- Do not force-push, rewrite history, delete historical branches or merge incomplete work.
- Preserve reviewable commits and phase evidence.
- Do not deploy production or modify production data without separate explicit approval.

## Safety rules

- Never import legacy demo/sample records or passwords into the new production system.
- Never run seed scripts against production or an unknown database.
- Never drop, truncate, overwrite or bulk-update data without reviewed migration, backup, rollback plan and explicit approval.
- Never commit passwords, tokens, connection secrets, production data or personal data.
- Preserve verified business behavior; any deliberate behavior change requires an explicit requirement and owner approval.
- Do not silently expand scope. Record out-of-scope findings separately.

## Initial risk register

| Risk | Initial level | Mitigation |
|---|---|---|
| Incomplete legacy workflow inventory | High | Complete Phase 1 traceability and owner walkthroughs |
| Unverified legacy authorization/tenant safety | Critical | Treat as untrusted reference; define and test modern fail-closed boundaries |
| MySQL EF Core provider compatibility | High | Phase 3 compatibility spike before foundation lock |
| .NET 10 hosting/runtime support | High | Verify SDK and each deployment profile |
| Undocumented academic/financial rules | High | Phase 2 owner decisions and acceptance journeys |
| Premature tenant/module scaffold artifacts | Medium/High | Audit existing artifacts before reuse; no assumption of completeness |
| Purchased-source license restrictions | High | Verify license/rights before attribution removal or redistribution |

## Architecture decision log

- ADR-001: Modular monolith for the initial product; no microservices without a measured need.
- ADR-002: Fresh modern rebuild; legacy application is reference-only.
- ADR-003: MySQL is the initial target database; provider support is conditional on Phase 3 verification.
- ADR-004: ASP.NET Core / .NET 10 target, subject to SDK/runtime/hosting compatibility gate.
- ADR-005: Server-side authorization and trusted tenant/resource scoping are mandatory.
- ADR-006: React + TypeScript frontend and fresh database; see `modern/ADR-006-FRESH-MODERN-REBUILD.md`.

## Current status

- Phase 0: GOVERNANCE BASELINE RECORDED; reconcile only remaining documentation conflicts, do not restart discovery.
- Phase 1 and Phase 2: OWNER-ATTESTED AS COMPLETED BEFORE THE REBUILD REQUEST; use existing audit and requirements as baseline. Targeted evidence reconciliation only where a concrete blocker exists.
- Active next task: Phase 3 technology compatibility spike; no repeated full legacy review.
- Modern application implementation: not yet started under this roadmap.
- Modern build, isolated database migrations, runtime and end-to-end verification: NOT RUN.


## Phase 3 progress — MySQL / EF Core compatibility spike (2026-11-27)

- Added a modern scaffold CI workflow for .NET 10 API build, React/TypeScript build, and an isolated MySQL 8.4 provider smoke test.
- Added a separate compatibility-only project using the Oracle MySQL Connector/NET EF provider candidate `MySql.EntityFrameworkCore` 10.0.12. It is deliberately not referenced by the production API yet.
- Added an isolated migration and smoke checks for connection/migration, generated key + CRUD round-trip, transaction rollback, optimistic concurrency and unique-index enforcement.
- Static package metadata indicates EF Core 10 / .NET 10 compatibility for the candidate. Pomelo's current stable release evidence remains EF Core 9, so it is not the EF Core 10 candidate in this spike.
- Provider package licensing/maintenance review remains open. Do not adopt the provider in production until review and runtime tests pass.
- GitHub Actions runs created by the new workflow currently fail before any job step starts (0 steps). This is recorded as an Actions execution blocker; it is not evidence of a source compilation failure.
- API build, web build, NuGet restore, MySQL migrations, CRUD, transaction and concurrency checks remain **NOT VERIFIED / NOT RUN** until a runner executes the jobs.
- No production database, credentials, schema, or school data were changed.

**Phase 3 remains IN PROGRESS.** Do not advance to feature implementation or mark provider compatibility complete until the CI execution and provider acceptance gate in `modern/compatibility/mysql-provider/COMPATIBILITY_SPIKE.md` are satisfied.


### Follow-up engineering note — 2026-11-27

- Corrected the modern CI path filters so changes under `modern/compatibility/**` also trigger the provider smoke job.
- Added an EF Core model snapshot for the isolated probe migration.
- Corrected probe cleanup to reload the row in a fresh DbContext so the concurrency token uses the persisted original value.
- Re-ran the failed GitHub Actions jobs once. The retry queued but the subsequent PR run still ended with all jobs reporting failure and no step records. The run exposes no actionable compiler/test output; CI execution remains BLOCKED before steps, not a code-level failing test.
- Provider project restore/compile/runtime and all API/web builds remain NOT VERIFIED.

### Follow-up CI evidence — 2026-11-27 (08:05 PKT)

- Repeated runs `45918511829` and `45919410351` were inspected. The modern workflow's API, web and MySQL jobs all completed as failures with no step records; the available job-log fetch returned `BlobNotFound`.
- Follow-up inspection found the same pre-step failure on both event types: PR run `45933166141` and push run `45933153709`. The PR Jobs API reports `runner_id: 0`, blank runner names and empty step arrays for all three jobs; the push jobs expose null steps and no log URLs. This proves the failure is not exclusive to the PR trigger, but the underlying Actions/runner cause remains unknown.
- This means no compiler, npm, provider restore or MySQL test output exists to diagnose. The root cause remains unknown; do not attribute it to source code or assume it is a GitHub billing/permission issue.
- The workflow push path filter now includes `modern/compatibility/**`; the CI workflow file was re-fetched to verify the committed configuration.
- The isolated MySQL harness now explicitly checks that a rolled-back insert is absent from a fresh context and treats only MySQL duplicate-entry error 1062 as the unique-index success case.
- The isolated MySQL harness now verifies that the expected migration ID is recorded and that a second `MigrateAsync` call is idempotent; this assertion is authored but not executed because CI still has no job steps.
- These are source/configuration corrections only. They have not been compiled or executed locally or in CI. API/web builds and provider runtime behavior remain **NOT VERIFIED / NOT RUN**.
- The existing draft PR #6 still targets `work/phase-1-discovery`, not `main`. It has not been retargeted, merged or otherwise changed; no branch cleanup or merge was performed.


### Follow-up CI evidence — 2026-11-29

- Added `workflow_dispatch` to the modern scaffold workflow (commit `02b63f812b36bcf59a33842953bf45b7cc8e4d88`) so a manual run can be initiated from GitHub Actions UI. The connected integration did not expose a workflow-dispatch action, so no manual dispatch was made.
- The resulting push run `46257220687` and PR run `46257224537` both failed before executing any job steps. Raw push job records show `runner_id: 0`, blank runner names and empty step arrays across API, web and MySQL jobs.
- Retried the failed jobs on push run `46257220687` once. Attempt 2 also failed before steps, with the same zero-runner / empty-step evidence. Job-log retrieval returned `BlobNotFound`.
- Repository Actions permissions could not be inspected through the connected GitHub integration. Root cause therefore remains **UNKNOWN**; do not assume billing, permission, runner quota or source-code failure.
- API build, web build, NuGet restore and MySQL runtime compatibility remain **NOT RUN / NOT VERIFIED**. Phase 3 remains **IN PROGRESS / BLOCKED at CI execution**.

- Cross-workflow isolation check: the independent legacy SeekerGateway workflow also failed before steps on the same commit. Legacy PR run `46257292404` has `runner_id: 0`, blank runner name and `steps: []`. Therefore the failure is not isolated to the modern scaffold YAML; evidence is consistent with a repository-wide Actions runner/execution blocker. Exact cause remains unknown because repository Actions settings are not accessible through this integration.

- Runner blocker owner checklist: `docs/GITHUB_ACTIONS_RUNNER_TROUBLESHOOTING.md` (commit `468e8fa858012a5d083fede64d4f03d0320463ed`).


### Follow-up engineering note — 2026-11-29

- Official MySQL Connector/NET documentation's current EF Core support matrix lists Connector/NET 26.10.0 with EF Core 10.0 on .NET 10 and requires MySQL Server 8.0 or later. The candidate package metadata remains consistent with this declared compatibility line. This is a vendor-documented compatibility check, not an executed build or runtime pass.
- .NET's official support policy (updated 2026-11-10) lists .NET 10 as active LTS through 2028-11-14 and current patch 10.0.15. Keep CI and deployed runtime patches current.
- Windows IIS hosting is documented by Microsoft via the ASP.NET Core Hosting Bundle. This establishes a supported deployment mechanism, not compatibility with an unspecified third-party shared-hosting plan. Actual target-host deployment remains NOT VERIFIED.
- Package licensing remains pending legal/commercial distribution review. Provider adoption remains NOT APPROVED.
- No GitHub Actions workflow-dispatch operation is exposed by the connected repository integration. The workflow has `workflow_dispatch`, but no manual run was triggered. Owner-side dispatch and runner execution are still required.
- The pre-step runner failure remains unresolved; API/Web builds, restore and MySQL runtime checks remain NOT RUN / NOT VERIFIED. No feature phase is authorized to start.
- Evidence: [MySQL provider compatibility spike](../modern/compatibility/mysql-provider/COMPATIBILITY_SPIKE.md); [runner troubleshooting checklist](GITHUB_ACTIONS_RUNNER_TROUBLESHOOTING.md).



## Phase 3 latest evidence — 2026-11-29

- Latest recorded working-branch commit before this evidence update: `c50eb316d5b330b63eac2fa98be1bd5bb0973bcd`.
- Modern CI push run `46258827223`, Modern PR run `46258832209`, and independent legacy PR run `46258832163` all failed before any job step was reported. Modern API, Web and MySQL jobs and the legacy build job returned `steps: null`; this is not evidence of a source build failure and does not identify the platform-side root cause.
- A bounded static API preflight found the scaffold registers authorization without configuring an authentication scheme or invoking authentication middleware, and currently places authorization before tenant resolution/module entitlement middleware. These are architecture-foundation corrections required before protected business endpoints are introduced. No production endpoint or working tenant security is claimed.
- The finding and required verification sequence are recorded in `modern/compatibility/mysql-provider/COMPATIBILITY_SPIKE.md`. No application code was changed because the Phase 3 execution gate remains blocked.
- Phase 3 remains IN PROGRESS / BLOCKED. API/Web builds, NuGet restore, MySQL runtime/migration tests are NOT RUN / NOT VERIFIED; actual hosting remains NOT VERIFIED; provider production adoption remains NOT APPROVED.
- Required unblock: owner-side GitHub Actions settings/runner investigation and one successful manual workflow run on `work/legacy-mysql-local-setup`. After the runner starts, resolve any actual compile/runtime failures, correct the API authentication/tenant middleware pipeline, and run focused security-negative tests before Phase 3 sign-off. Do not start Phase 4 until all Phase 3 exit criteria pass and owner sign-off is recorded.


- API security foundation checklist added: [Phase 3 API security foundation checklist](PHASE3_API_SECURITY_FOUNDATION_CHECKLIST.md). It records the observed missing authentication registration/middleware, the tenant-aware authorization ordering dependency, fail-closed module-entitlement baseline, and concrete negative/integration test IDs. This is a design/test artifact only; implementation and execution remain pending CI recovery.


- CI evidence refresh (2026-11-30): Modern workflow run [46259518576](https://github.com/haseeb1984/JunctionLMS/actions/runs/46259518576) and independent legacy run [46259518593](https://github.com/haseeb1984/JunctionLMS/actions/runs/46259518593), both on head `a0a99f38ae9eff98edbf0dbba3e1707e46e0b155`, again failed with all jobs reporting `steps: null`. No compiler, restore, database or test step ran; root cause remains unknown. The API security foundation test/design checklist and this evidence are recorded in [PHASE3_API_SECURITY_FOUNDATION_CHECKLIST.md](PHASE3_API_SECURITY_FOUNDATION_CHECKLIST.md). Phase 3 remains BLOCKED; no Phase 4 work or merge.


## Phase 3 CI execution recovery and dependency security fix — 2026-12-02

- A controlled rerun of Modern workflow run [46321919371](https://github.com/haseeb1984/JunctionLMS/actions/runs/46321919371) was accepted. Unlike prior attempts, hosted runners started and emitted real step logs. This resolves the previously observed pre-step runner-startup symptom for this attempt; it does not establish why earlier attempts failed.
- Important scope limitation: the rerun was associated with the existing PR #6 and checked out merge ref `f4617aa78763335fee22003e43687233da7dac6f` (PR #6 merge), not the current working-branch HEAD. Treat these results as diagnostic evidence only, not as verification of the current working branch.
- Web job completed successfully: dependency installation and `npm run build` passed on that PR merge ref.
- API job reached `.NET 10 SDK 10.0.404` and NuGet restore, then failed with NU1903 because transitive `Microsoft.OpenApi 2.0.0` is affected by GHSA-v5pm-xwqc-g5wc. API build was skipped. The advisory's patched 2.x line begins at 2.7.5; Microsoft.AspNetCore.OpenApi 10.0.15 targets .NET 10 and depends on Microsoft.OpenApi 2.13.0 or later in the 2.x line.
- Updated `modern/api/JunctionLms.Api/JunctionLms.Api.csproj` from `Microsoft.AspNetCore.OpenApi 10.0.0` to `10.0.15` in commit `7b238290e7e5fb4b98c07b80847853d64ffd2498`. This is a narrowly scoped security/servicing fix. The new dependency graph still requires CI restore/build verification.
- At the latest observation, the MySQL job had completed runner setup but was still initializing its MySQL service container; the compatibility smoke-test step had not started. MySQL provider runtime compatibility remains NOT RUN / NOT VERIFIED.
- No merge to `main`, branch creation, production database operation, or production dependency adoption occurred. Phase 3 remains IN PROGRESS and cannot close until the current working-branch CI run, MySQL runtime checks, hosting verification, security foundation checklist and remaining Phase 3 gates are completed.


### Phase 3 CI update — run 46825050381 (2026-12-02)

- This run was created for commit d2318bc440d98a1480e024b1a2a570279d3ba002; checkout log confirms merge commit 297ccb11859fe67ee40c79d3aec42a77ca17b9fe containing that commit merged into PR #6's historic base. Results therefore validate the current working-branch changes as included in that PR merge, but do not change PR #6's base or authorize merging it.
- API NuGet restore: PASS. API Release build: PASS.
- Web dependency install and production build: PASS.
- MySQL service container initialized, checkout and .NET SDK setup passed; isolated provider smoke-test step is still IN PROGRESS at the latest check. No MySQL runtime result is claimed.
- Phase 3 remains IN PROGRESS. Do not start Phase 4 until MySQL runtime checks, hosting-profile evidence, authentication/tenant middleware foundation work and all remaining exit-gate evidence are complete.


### Phase 3 compatibility smoke test — PASS (2026-12-02)

Modern workflow run [46825050381](https://github.com/haseeb1984/JunctionLMS/actions/runs/46825050381) completed successfully for all three jobs. Its logs show checkout of merge commit 297ccb11859fe67ee40c79d3aec42a77ca17b9fe, containing working-branch commit d2318bc440d98a1480e024b1a2a570279d3ba002 merged into PR #6's historic base.

- ASP.NET Core API: NuGet restore PASS; Release build PASS.
- React/TypeScript: npm dependency install PASS; production build PASS.
- MySQL 8.4 / EF Core 10 isolated smoke test PASS:
  - Provider connected; migration was recorded; repeated migrate was idempotent.
  - Insert, generated key and query round-trip passed.
  - Transaction rollback left no persisted row.
  - Optimistic concurrency conflict was detected.
  - Duplicate entry was rejected by the MySQL unique index.
  - Log ended with MYSQL EF CORE COMPATIBILITY SMOKE TEST PASSED.
- The provider compatibility smoke gate is now technically PASS for this isolated MySQL 8.4 test environment. It does not prove every production workload or hosting profile, and does not resolve the package licensing/commercial distribution review.
- Remaining Phase 3 gates: provider licensing/maintenance disposition, selected hosting profile(s) and actual deploy/health check, API authentication-provider decision/implementation and tenant-before-authorization pipeline, and the remaining architecture-foundation checklist/tests. Phase 3 remains IN PROGRESS; no Phase 4 work or main merge is authorized.
