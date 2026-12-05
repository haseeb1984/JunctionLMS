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

## 6. Owner decision record

- Chosen path: **B — proceed toward conditional acceptance of community-maintained dependency risk** (owner selected on 2026-12-05; legal review and safeguards remain prerequisites)
- Legal review outcome and reviewer: **PENDING — no legal review or legal clearance is implied by selecting Path B**
- Support/maintenance risk owner: **PENDING — to be named before any production integration**
- Security response process and target: **PENDING — monitoring and patch deadlines must be documented before production integration**
- Provider exit/fork contingency owner: **PENDING — funded fork/replacement contingency required before production integration**
- Path selection date: **2026-12-05**
- Final operational risk acceptance date: **PENDING — requires completed legal review and all Path B safeguards**

Phase 3 remains IN PROGRESS. This record does not constitute legal advice or a production approval.
