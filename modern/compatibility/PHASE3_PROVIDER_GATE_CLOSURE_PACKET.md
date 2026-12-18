# Phase 3 — Provider gate closure packet

- Prepared: 2026-12-18
- Branch: `work/legacy-mysql-local-setup`
- Provider candidate: `Microting.EntityFrameworkCore.MySql` 10.0.14
- Governing record: [PHASE3_MICROTING_PRODUCTION_RISK_DECISION.md](./PHASE3_MICROTING_PRODUCTION_RISK_DECISION.md)
- Exit rehearsal: [PHASE3_PROVIDER_EXIT_REHEARSAL.md](./PHASE3_PROVIDER_EXIT_REHEARSAL.md)
- Status: **EVIDENCE PACK PREPARED — EXTERNAL SIGN-OFFS AND EXECUTION GATES OPEN**

This packet consolidates what can be established from repository evidence and defines the exact evidence required to close each remaining gate. It does not represent legal advice, a counsel opinion, an owner approval, funding authorization, or a production change approval.

## 1. Gate register (authoritative status)

| Gate | Evidence already present | Remaining closure evidence | Status |
|---|---|---|---|
| Exact dependency closure | CI-generated SPDX 2.3 package inventories; NuGet restore metadata; package signature verification; current dependency pins | Archive immutable inventories for the exact release candidate, package hashes, full notices/source obligations, complete dependency graph, build provenance | PARTIAL |
| Legal / distribution review | Package metadata and inventory only; provider metadata says MIT | Qualified counsel's written review of every resolved package and bundled notice for hosted SaaS, on-premise delivery, modification and redistribution; blocking findings resolved | OPEN — COUNSEL REQUIRED |
| Internal maintenance/security owner | Dependabot weekly update configuration | Named accountable owner and backup; accepted duties and alert-routing evidence | OPEN — OWNER REQUIRED |
| Vulnerability response policy | Proposed severity targets exist in risk decision | Owner approval, intake channel, alert subscription, escalation rota and evidence of repository security-alert configuration | OPEN — ADMIN + OWNER REQUIRED |
| Fork/replacement contingency | Provider-neutral production API boundary and documented exit plan | Named contingency owner, funded engineering capacity, decision authority and recovery budget | OPEN — FUNDING/OWNER REQUIRED |
| Provider exit rehearsal | Disposable-database guard and isolated compatibility harness; static provider-boundary CI guard | Execute stages A–E with approved alternate candidate, disposable environment, migration/rollback/restore evidence, independent reviewer report | NOT RUN |
| Residual-risk acceptance | Path B selected as preferred direction on 2026-12-05 | All above evidence, explicit acceptance, review cadence and next review date | OPEN — OWNER SIGN-OFF REQUIRED |
| Hosting profile verification | Non-root API container smoke test; liveness and fail-closed readiness | Actual supported target profile(s), TLS/proxy, persistent storage, DB connectivity/migrations, backup/restore, monitoring and recovery verification | OPEN |

No row may be marked closed merely because a document or CI job exists. Evidence must identify the exact commit, artifact/run, reviewer/operator, date and outcome.

## 2. Legal review handoff — counsel worksheet

### Required scope

Counsel must review the exact release-candidate dependency closure, not just the direct Microting package. The review must cover:

1. Every direct and transitive NuGet package, exact version, package hash, source/provenance and applicable target framework.
2. Actual license text and SPDX expression, including custom, dual, exception-bearing, unknown or conflicting terms.
3. Notices, attribution, bundled third-party components, source-code availability, offer/redistribution obligations and modification obligations.
4. Hosted SaaS operation and any distribution of server/client binaries, containers, installers, customer-managed deployments or on-premise packages.
5. Whether the intended business and deployment models trigger obligations different from merely operating a hosted service.
6. Any contractual, trademark, patent, export or other material terms surfaced by counsel's review.

### Evidence to attach

- Immutable SPDX/CycloneDX inventory for the exact release candidate, with SHA-256 and package checksums.
- Complete restore lock/assets and package source/provenance evidence.
- Copies of license texts and notices for every package, including transitive dependencies.
- A package-by-package disposition: approved, approved with conditions, remediation required, or prohibited.
- Counsel identity/firm, qualification, review date, scope, written conclusion and tracked remediation list.
- Explicit confirmation that the reviewed inventory matches the release-candidate commit and has not changed since review.

### Sign-off fields — intentionally blank

- Counsel / firm: **NOT ASSIGNED**
- Review date: **NOT PERFORMED**
- Exact commit and inventory SHA-256: **TO BE RECORDED**
- SaaS conclusion: **PENDING**
- On-premise / customer distribution conclusion: **PENDING**
- Required notices/source actions: **PENDING**
- Blocking issues: **PENDING**
- Written opinion/reference: **NOT PROVIDED**

**Closure rule:** this gate remains OPEN until qualified counsel supplies a written conclusion for the exact closure and all blocking obligations are resolved. Repository automation cannot provide this conclusion.

## 3. Operational dependency-security policy — approval-ready proposal

The following controls are proposed as the minimum internal policy for this provider. They are not a maintainer SLA and are not effective until an accountable owner approves them and alert routing is configured.

### Ownership and monitoring

- Primary dependency/security owner: **NOT ASSIGNED**
- Backup owner: **NOT ASSIGNED**
- Contingency/fork owner: **NOT ASSIGNED**
- Security intake channel and monitored mailbox/queue: **NOT CONFIGURED**
- Escalation authority: **NOT ASSIGNED**
- Review cadence: weekly alert triage; monthly dependency posture review; quarterly upstream maintainer/health review; mandatory review before each provider or MySqlConnector upgrade.
- Pin all production dependency versions. No floating versions or automatic major-version adoption.
- Review each advisory for affected versions, exploitability, reachable code paths, exposure, compensating controls and patch availability.
- Require compatibility CI, updated SBOM/license inventory and reviewer approval before dependency upgrades.

### Proposed internal response targets (owner approval required)

| Severity | Acknowledge / initial assessment | Mitigation / remediation target |
|---|---:|---:|
| Critical or actively exploited | 1 business day | Immediate containment; patched release or documented containment within 7 calendar days |
| High | 3 business days | 14 calendar days |
| Medium | 10 business days | 30 calendar days |
| Low | Next monthly review | 90 calendar days or documented exception |

When upstream has no fix, the owner must document exposure, compensating controls, a decision deadline and whether to fork or replace. Any missed target requires a dated exception signed by the accountable owner. These are internal proposed targets, not promises by Microting or NuGet.

### Required repository administration checks

- Enable GitHub Dependabot alerts for the repository.
- Enable Dependabot security updates / security PRs where supported.
- Verify alert notifications reach the primary and backup owners.
- Verify weekly version-update PRs are reviewed rather than auto-merged.
- Record a dated screenshot/export or administrator confirmation showing the settings and recipients.

The committed `.github/dependabot.yml` configures scheduled version-update checks only; it does not prove that security alerts, security PRs or routing are enabled.

### Approval fields

- Policy approver: **NOT ASSIGNED**
- Primary and backup owner: **NOT ASSIGNED**
- Intake and escalation route: **NOT CONFIGURED**
- Targets accepted: **PENDING**
- GitHub alert settings verified: **PENDING**
- Effective date: **PENDING**

## 4. Provider-exit contingency — funding and rehearsal

The production API is guarded against provider-specific dependencies, and an exit plan exists. This is useful preparation, not evidence that an exit has been rehearsed.

Before rehearsal:

- Approve a named engineering lead and independent reviewer.
- Approve disposable infrastructure and a time-bounded rehearsal window.
- Identify a candidate provider or a bounded fork strategy. Candidate selection requires its own license, support, security and compatibility review.
- Record who can authorize engineering capacity and the contingency budget.
- Use only fresh disposable databases and synthetic records; no production/staging/customer database or credential may be used.

The rehearsal report must complete all five stages in `PHASE3_PROVIDER_EXIT_REHEARSAL.md`: baseline capture, boundary inspection, candidate adapter evaluation, migration/recovery simulation, and exit/rollback decision. It must include migration apply/rollback/re-apply, backup restore, schema/data invariant comparison, logs with secrets redacted, effort estimate, deviations and reviewer sign-off.

### Approval fields

- Rehearsal operator: **NOT ASSIGNED**
- Independent reviewer: **NOT ASSIGNED**
- Candidate/fork strategy: **NOT APPROVED**
- Disposable environment and date: **NOT SCHEDULED**
- Engineering capacity/funding approver: **NOT ASSIGNED**
- Approved contingency amount/source: **NOT APPROVED**
- Rehearsal outcome: **NOT RUN**

## 5. Final residual-risk acceptance

The product owner may consider final acceptance only after all preceding gates have documentary evidence. The decision must state:

- Exact provider version and exact reviewed dependency inventory hash.
- Legal review scope and conclusion, including SaaS and on-premise models.
- Named primary/backup dependency-security owners and accepted response targets.
- Verified security alert routing and monitoring process.
- Named funded fork/replacement contingency and rehearsal outcome.
- Remaining risks, compensating controls, exception expiry dates and review cadence.
- Explicit approval date and next review date.

- Product owner acceptance: **NOT RECORDED**
- Acceptance date: **NOT RECORDED**
- Next review date: **NOT RECORDED**

Even a completed risk acceptance does not automatically authorize production Identity/tenant persistence. That implementation requires its own approval, code review, migration and rollback plan, integration tests and CI evidence.

## 6. Immediate execution order

1. Obtain the immutable exact-release SBOM, dependency lock/assets, hashes, notices and source/provenance bundle; archive it outside the short-lived CI artifact retention window.
2. Send that exact bundle and the worksheet in Section 2 to qualified counsel; do not ask counsel to review a moving dependency graph.
3. Assign primary/backup owners and approve the Section 3 policy; configure and verify GitHub security alert routing.
4. Approve the contingency owner, funding and a disposable rehearsal window; select and review a candidate before Stage C.
5. Complete and independently review rehearsal Stages A–E.
6. Hold a residual-risk decision only after the evidence above exists.

## 7. Phase decision

**Phase 3 remains IN PROGRESS.** This packet makes the outstanding work explicit and ready for execution; it does not close legal, human-ownership, funding, rehearsal, hosting-profile or risk-acceptance gates. Production provider integration, production Identity/tenant stores, production migrations, merge and live deployment remain unauthorized by this packet.
