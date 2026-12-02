# Phase 3 — MySQL EF Core provider review and CI evidence

Date: 2026-12-02
Branch: work/legacy-mysql-local-setup
Phase: 3 — Technology compatibility spike and architecture foundation
Status: compatibility verified; production provider adoption BLOCKED pending legal review

## 1. CI evidence after authentication pipeline change

Workflow run: https://github.com/haseeb1984/JunctionLMS/actions/runs/46828690969

All three jobs completed successfully:
- ASP.NET Core API (.NET 10), job 143280068851 — PASS (restore and Release build).
- MySQL 8.4 and EF Core 10 compatibility, job 143280069153 — PASS (isolated provider compatibility smoke test).
- React and TypeScript web build, job 143280069168 — PASS.

This run verifies compilation and the existing provider compatibility smoke test after the authentication pipeline source change. It does NOT verify authentication behavior, cookie flags, CSRF enforcement, Identity persistence, tenant isolation, or complete Phase 3 exit criteria. Dedicated auth/security tests remain outstanding.

## 2. Candidate provider and technical compatibility

Candidate evaluated: Oracle/MySQL Connector/NET package `MySql.EntityFrameworkCore` 10.0.12 (NuGet package version metadata identifies Connector/NET 26.10.0).

Evidence:
- NuGet lists package 10.0.12, states support for EF Core 8, 9 and 10, and reports license expression `GPL-2.0-only WITH Universal-FOSS-exception-1.0`.
- Oracle's current Connector/NET EF Core support matrix identifies Connector/NET 26.10.0 as supporting EF Core 10 on .NET 10; the package dependency groups correspond to the EF Core major versions.
- The official Connector/NET release notes list 26.10.0 dated 2026-10-21 and describe fixes in that release.
- The isolated CI smoke test against MySQL 8.4 and EF Core 10 passed migration/history, repeat migration, generated-key insert/query, rollback, optimistic concurrency and unique-index checks (see existing compatibility workflow).

Sources:
- https://www.nuget.org/packages/MySql.EntityFrameworkCore/10.0.12
- https://dev.mysql.com/doc/connector-net/en/connector-net-entityframework-core.html
- https://dev.mysql.com/doc/relnotes/connector-net/en/news-26-10-0.html
- https://github.com/mysql/mysql-connector-net

Conclusion: technical compatibility for the tested scenarios is VERIFIED. This is not a complete provider qualification; untested EF translation, data types, collation, retry/failure behavior, performance, production topology and operational recovery still require later feature-specific tests.

## 3. License and commercial-use gate

NuGet identifies the package license as `GPL-2.0-only WITH Universal-FOSS-exception-1.0`. Oracle's Connector/NET license material describes the base GPLv2 terms and the Universal FOSS Exception. The exception text is specifically framed around interoperability with separately licensed Other FOSS; it must not be assumed to grant a blanket exception for a proprietary/commercial SaaS application.

Junction LMS is intended to be a commercial SaaS product. Therefore:
- Do not treat this package as legally approved for production or distribution.
- Do not infer that the FOSS exception automatically covers this product's licensing/distribution model.
- Obtain a written assessment from qualified counsel, based on the exact package version, deployment model (hosted service vs customer/on-prem distribution), dependency closure and product licensing model; alternatively obtain written licensing clarification from Oracle.
- Record the decision and required notices/source obligations before adopting the provider in production.

This is a legal-review blocker, not a technical incompatibility finding. No legal conclusion is made here.

## 4. Maintenance/support observations

Positive evidence:
- Oracle maintains the Connector/NET source repository and publishes official release notes and an EF Core support matrix.
- NuGet lists the 10.0.12 package as a current stable 10.x release; 26.10.0 release notes are dated 2026-10-21.
- Official documentation explicitly maps Connector/NET 26.10.0 to EF Core 10 and .NET 10.

Remaining qualification:
- A recent release and active vendor documentation are useful maintenance signals, not a contractual support/SLA commitment.
- Confirm the exact support lifecycle, security advisory process, issue-response expectations and production support entitlement for the chosen edition/version before production adoption.
- Re-run compatibility/security checks on provider updates and pin reviewed versions; do not float to preview packages.

## 5. Decision and next gates

Provider status: **TECHNICALLY VERIFIED FOR THE TESTED SMOKE-TEST SCOPE; NOT APPROVED FOR PRODUCTION**.

Blocking gate:
1. Written legal/commercial licensing review for the exact Connector/NET package and Junction LMS delivery model.

Remaining Phase 3 work:
1. Complete provider legal and support qualification.
2. Implement dedicated authentication and authorization integration/security tests for the approved ASP.NET Core Identity + first-party cookie architecture.
3. Verify antiforgery token issuance and unsafe-method validation; current scaffold only registers antiforgery services.
4. Verify tenant membership claims are issued only from active server-validated membership and test cross-tenant spoofing/isolation.
5. Complete architecture foundation documentation and Phase 3 gap audit.

No Identity database store, migrations or credential workflows are authorized by this provider smoke-test result. Phase 3 remains IN PROGRESS; Phase 4 must not start until every Phase 3 exit criterion is met and signed off.
