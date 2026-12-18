# Phase 3 — Microting production risk decision record

- Date: 2026-12-05
- Branch: `work/legacy-mysql-local-setup`
- Related decision: [ADR-007](../ADR-007-MYSQL-EFCORE-PROVIDER.md)
- Status: **OPEN — owner decision required before production persistence integration**
- Selected package: `Microting.EntityFrameworkCore.MySql` 10.0.14

## 1. What is already approved

The product owner selected Microting 10.0.14 as the preferred provider for the .NET 10 / EF Core 10 / MySQL 8.4 architecture. The isolated compatibility harness and CI are the technical qualification baseline.

This provider selection does not itself approve:
- The complete legal compatibility of the resolved dependency closure for hosted SaaS and on-premise distribution.
- A support or security-response SLA.
- Long-term maintenance risk or an operational exception to the absence of contractual support.
- Production schema changes, customer data migration, or live deployment.

## 2. Evidence currently available

- Published NuGet package metadata reports MIT licensing and .NET 10 / EF Core 10 alignment.
- The resolved dependency inventory reports declared license metadata; CI now fails when a resolved package has no explicit license element in its nuspec.
- NuGet package signature verification passes.
- Isolated MySQL 8.4 / EF Core 10 scenarios pass in CI.
- The package's published disclaimer describes a fast-moving release-alignment package and says it does not intend to implement new features. NuGet does not provide support for the client; no contractual maintainer SLA or security response time has been evidenced.
- Automated metadata presence checks do not validate SPDX expressions, legal compatibility, notices, source obligations, provenance, or the legal implications of redistribution.

CI evidence on exact commit `a3319f76343c16fad4d1e23708a88715964a56db`:
- Modern run #47526335942: all four jobs PASS, including the enforced metadata gate and package signature verification.
- Legacy run #47526339265: PASS.
- Modern run #47526339259: PASS.
- https://github.com/haseeb1984/JunctionLMS/actions/runs/47526335942

## 3. Outstanding production risks

| Risk | Current evidence | Required treatment |
|---|---|---|
| License compatibility | Published MIT metadata and automated metadata inventory | Qualified legal review of exact resolved package closure, notices and distribution obligations for SaaS and on-premise |
| Maintenance continuity | Public package disclaimer; no contractual SLA evidenced | Document maintainer activity, release policy, security reporting/remediation and response expectations |
| Security response | No written response-time commitment evidenced | Establish a response owner and vulnerability monitoring/remediation process |
| Provider exit | Isolated harness exists | Keep provider-specific code behind persistence boundary; preserve migration and regression tests; rehearse replacement against disposable data before production |
| Upgrade compatibility | .NET 11 provider line is not a drop-in for current .NET 10 target | Pin versions; upgrade only through explicit compatibility and dependency review |

## 4. Decision paths for the product owner

**Path A — Obtain written maintainer support evidence**
- Obtain documented maintenance, vulnerability reporting and response expectations (and contractual terms if available).
- Complete independent legal review of the exact dependency closure.
- Reassess production readiness when evidence is available.

**Path B — Accept a community-maintained dependency risk**
- First complete independent legal review.
- Explicitly accept that there is no evidenced contractual SLA and that feature development expectations are limited.
- Name an internal security/maintenance owner, define vulnerability monitoring and patch deadlines, and approve a funded contingency to fork or replace the provider if maintenance stops.
- Record the acceptance, review date and risk owner in this file before production integration.

**Path C — Reconsider the provider**
- Keep Microting as the isolated compatibility candidate only.
- Evaluate another provider under a separate owner-approved ADR, including license, compatibility, maintenance and support assessment.

## 5. Recommended control until decision

Keep the current deny-all tenant membership and module-entitlement stores. Do not add the provider package to the production API project, implement persistent Identity/tenant stores, run production migrations, or deploy to a live customer database until the legal and support/maintenance decision is recorded and the implementation slice has its own approval and tests.

The owner’s earlier selection of Microting remains valid as a preferred-provider decision; it is not silently converted into acceptance of the unresolved production risks.


## 7. Path B execution checklist (work required before production integration)

The owner selected Path B, which authorizes preparation of these controls only. It does **not** waive any gate below. Items remain open until evidence is attached and the owner records final operational acceptance.

### 7.1 Legal and distribution review — mandatory gate

- [ ] Freeze and archive the exact resolved dependency closure for the production-target build (direct and transitive package IDs, versions, package hashes, source URLs and target frameworks).
- [ ] Generate and retain an SPDX or CycloneDX SBOM for that exact build; regenerate it whenever the dependency graph changes.
- [ ] Review every package's actual license text and SPDX expression, not merely the presence of a nuspec license field. Record unknown, custom, dual, exception-bearing and conflicting terms for human review.
- [ ] Inspect package notices, bundled third-party components, source-code availability and attribution/source-offer obligations where applicable.
- [ ] Have qualified counsel review the exact closure and intended hosted SaaS, on-premise distribution, customer deployment, modification and redistribution models. Record written outcome, scope, reviewer and date.
- [ ] Resolve all legal blockers and publish required notices before distribution. A green CI metadata check is not legal clearance.

**Acceptance evidence:** immutable SBOM and package-lock/dependency inventory, license/notice report, counsel's written conclusion and a tracked remediation list with no unresolved blocking item.

### 7.2 Maintenance and security ownership

- [ ] Name one accountable internal dependency owner and one backup; record their team/contact in the operational ownership register (do not place personal secrets in this repository).
- [ ] Subscribe the owner to upstream release and security channels and configure automated vulnerability alerts for the pinned dependency closure.
- [ ] Review upstream repository activity, release cadence, open/closed security issues, maintainer responsiveness and package provenance at least quarterly and before every provider upgrade.
- [ ] Define an internal security intake route and a documented process to assess advisories, exploitability, affected versions and compensating controls.
- [ ] Pin the approved provider and transitive dependency versions. No floating versions or automatic major upgrades in production.
- [ ] Require a dependency/security review and compatibility test run before every provider or MySqlConnector upgrade.

**Proposed operational targets for owner approval (not yet accepted SLAs):**

| Severity | Initial assessment | Remediation target |
|---|---:|---:|
| Critical / actively exploited | within 1 business day | mitigate immediately; patched release or documented containment within 7 calendar days |
| High | within 3 business days | within 14 calendar days |
| Medium | within 10 business days | within 30 calendar days |
| Low | next scheduled monthly review | within 90 calendar days or documented exception |

If upstream has no fix, the owner must record a mitigation, decision deadline and fork/replace escalation. These are proposed internal targets, not promises made by the package maintainer.

### 7.3 Provider-exit / fork contingency

- [ ] Name the contingency owner and identify who can authorize engineering capacity and funding.
- [ ] Keep EF Core provider-specific configuration, migrations and SQL behavior behind the persistence boundary; application/domain layers must not depend on provider-specific APIs.
- [ ] Preserve reproducible migration and integration tests against disposable MySQL databases.
- [ ] Document a replacement candidate evaluation procedure and the compatibility criteria required before switching.
- [ ] Rehearse a provider replacement or minimal fork on a disposable copy of the schema; capture effort, migration behavior, rollback, data-integrity checks and test evidence.
- [ ] Define an exit trigger: maintainer abandonment, unresolved critical/high vulnerability beyond the approved deadline, incompatible release path, license concern, or repeated release breakage.
- [ ] Confirm a funded contingency and a rollback/recovery plan before final acceptance.

### 7.4 Final owner acceptance gate

The product owner must explicitly approve all of the following in this record:
- [ ] Legal review completed with no unresolved blocking obligation.
- [ ] Internal owner and backup named.
- [ ] Security monitoring and response targets approved.
- [ ] Fork/replacement contingency owner and funding approved.
- [ ] Provider-exit rehearsal evidence reviewed.
- [ ] Residual risk, review cadence and next review date accepted.

Only after all boxes above are evidenced may a separate implementation approval be requested for production Identity/tenant persistence. That later approval must still include code review, migration/rollback plan, isolated integration tests and CI evidence. This checklist alone never authorizes a production migration or live deployment.

## 6. Owner decision record

- Chosen path: **B — proceed toward conditional acceptance of community-maintained dependency risk** (owner selected on 2026-12-05; legal review and safeguards remain prerequisites)
- Legal review outcome and reviewer: **PENDING — no legal review or legal clearance is implied by selecting Path B**
- Support/maintenance risk owner: **PENDING — to be named before any production integration**
- Security response process and target: **PENDING — monitoring and patch deadlines must be documented before production integration**
- Provider exit/fork contingency owner: **PENDING — funded fork/replacement contingency required before production integration**
- Path selection date: **2026-12-05**
- Final operational risk acceptance date: **PENDING — requires completed legal review and all Path B safeguards**

Phase 3 remains IN PROGRESS. This record does not constitute legal advice or a production approval.


## 8. Updated technical evidence — 2026-12-07

The isolated Identity + Microting technical prototype has now completed its full CI recovery run:

- Commit: `140b25d6c8cc537c417b1a724ed61e9bd5cf39c8`
- Workflow run #313: https://github.com/haseeb1984/JunctionLMS/actions/runs/47694308769
- All four workflow jobs PASS: React/TypeScript build, ASP.NET Core API build, API authentication/tenancy tests, and MySQL 8.4 / EF Core 10 compatibility.
- Microting provider smoke/evaluation tests, Identity migration apply, Down rollback (seven tables removed), Up recovery (seven tables recreated), dependency license-metadata gates and NuGet signature verification all PASS.

This closes the isolated prototype's currently implemented technical checks; it does not prove all production workload behavior and does not change any Path B owner-acceptance checkbox. In particular, legal review, named accountable owners, security response process, funded provider-exit contingency and final operational risk acceptance remain PENDING. No production API provider dependency, production Identity store, persistent tenant store, production migration or customer-data operation is authorized by this evidence.

## 9. Package-level SPDX inventory generated and inspected — 2026-12-08

The CI workflow now generates and uploads two SPDX 2.3 JSON package inventories from the restored NuGet `project.assets.json` files:

- Microting provider compatibility closure: 15 resolved package records.
- Isolated Identity + Microting prototype closure: 27 resolved package records.
- Both files parsed successfully as JSON and identify SPDX version 2.3. Package SHA-512 checksums are included where NuGet assets supplied them.
- Workflow run #47954226406: https://github.com/haseeb1984/JunctionLMS/actions/runs/47954226406
- Artifact: `junctionlms-nuget-spdx-inventories`, artifact ID `16120522861`, SHA-256 `183f5a623e1330ca953d2877ed66ed07c9be516ec95add92123c12f1ae50563b`, retained through 2027-01-07.
- All four modern workflow jobs PASS, including both SBOM generation steps and artifact upload.

**Scope limitation:** these are package-level inventories generated from NuGet restore assets, not a complete source/binary SBOM or a legal review. The generator deliberately records `licenseDeclared` and `licenseConcluded` as `NOASSERTION`; raw nuspec license metadata is preserved in comments for human follow-up. It does not assert SPDX license expressions, prove license compatibility, enumerate bundled files/notices, or encode the full dependency relationship graph. Counsel must review the exact package licenses, notices, provenance, and intended SaaS/on-premise distribution obligations. The artifact is retained temporarily and must be archived immutably by the accountable owner as part of the legal-review evidence.

This closes the initial automated package-inventory generation task only. The mandatory legal review, named internal dependency/security owner and backup, approved vulnerability response targets, funded provider-exit contingency, exit rehearsal, and final residual-risk acceptance remain OPEN. Phase 3 remains IN PROGRESS; Phase 4 and production integration remain gated.


## 10. SPDX validator regression controls — 2026-12-08

The targeted SPDX inventory validator now has a committed regression suite and is executed in the modern CI workflow before inventory validation and upload.

Six regression cases are covered:
- A valid package inventory is accepted.
- Duplicate package identity is rejected.
- Missing NuGet PURL is rejected.
- Unknown relationship endpoint is rejected.
- Malformed SHA-512 checksum is rejected.
- An asserted license is rejected while the inventory policy requires license fields to remain `NOASSERTION` pending human review.

Evidence:
- Test file commit: `2533295`.
- CI workflow commit: `61c6112`.
- Workflow run #47964714044: https://github.com/haseeb1984/JunctionLMS/actions/runs/47964714044
- All four jobs PASS, including all six regression tests, SPDX generation, structural validation and artifact upload, API tests, API build, web build, dependency license-metadata gates, and Microting package signature verification.

The regression suite validates the project's targeted checks only; it is not a complete official SPDX JSON schema validator or legal analysis. No Path B owner-acceptance checkbox is closed by this CI result. Independent legal review, named dependency/security owners, approved response targets, funded provider-exit contingency, exit rehearsal, and final residual-risk acceptance remain pending. Phase 3 remains IN PROGRESS; Phase 4 and production integration remain gated.

## 11. Latest technical evidence — 2026-12-18

The latest completed modern CI run is green on the current branch head:

- Commit: `2d673815c6011f01f4a8b083c1cd69fe3515fd60` (PR merge-check SHA: `f8f438b42b209f80fce579d2ba5c37a85cc2f22e`).
- Workflow run #50215603868: https://github.com/haseeb1984/JunctionLMS/actions/runs/50215603868
- All five jobs PASS, including the expanded disposable MySQL/Identity compatibility job and non-root API container smoke test.
- Provider harness verifies migration/idempotency, CRUD/query translation, rollback, uniqueness, tenant isolation, concurrent duplicate registration and stale-writer conflict handling.
- Identity harness verifies migration apply/Down rollback/Up recovery, password hashing, username/email uniqueness, reset-token replay rejection, email confirmation, security-stamp rotation, generic sign-in failure, lockout and role persistence.
- SPDX inventories validate with 17 provider packages and 27 Identity packages; dependency license-metadata gates and Microting package signature verification pass.

A test-only cleanup failure from the preceding run was corrected by using bulk deletion only in the guarded disposable database. This does not alter production persistence or authorization behavior.

**No Path B acceptance checkbox is closed by this CI evidence.** Independent legal review, named dependency/security owner and backup, approved vulnerability monitoring/response targets, funded provider-exit contingency, provider-exit rehearsal, and final residual-risk acceptance remain pending. Production Identity/tenant persistence and Phase 4 remain gated.

## 12. Repository dependency-update automation — 2026-12-18

A repository-level Dependabot configuration now schedules weekly dependency update checks for the supported manifest locations:

- NuGet: legacy solution root, modern API/tests, both isolated Microting compatibility projects, and the baseline MySQL compatibility project.
- npm: `modern/web`.
- GitHub Actions: `.github/workflows`.

Non-major NuGet and npm updates are grouped by ecosystem to reduce low-value PR churn; major updates remain separately reviewable. This is an automated update proposal mechanism, not automatic production adoption. Every proposed update still requires code review, compatibility CI, package/license inventory refresh and the applicable provider/security review.

**Operational limitation:** committing `.github/dependabot.yml` does not itself prove that Dependabot security alerts or security-update PRs are enabled in repository settings, nor does it assign an accountable owner, subscribe responders, configure alert routing, or approve remediation deadlines. A repository administrator must verify those settings and an owner must complete the pending ownership/response-target checklist in Section 7. These human/administrative gates remain OPEN; Phase 3 remains IN PROGRESS.
