# Junction LMS — Phase 1 Static Audit Report

**Audit date:** 2026-10-25  
**Repository:** haseeb1984/JunctionLMS  
**Audit branch:** work/phase-1-discovery  
**PR:** [#5 — docs: establish Phase 1 discovery and requirements baseline](https://github.com/haseeb1984/JunctionLMS/pull/5)  
**Status:** Static discovery/source review advanced; runtime and action-level security verification remain open.

## Executive conclusion

The checked-in legacy application is **not a safe foundation to treat as already multi-tenant or production-ready**. It is an older ASP.NET MVC 5 / .NET Framework / EF6 application whose inspected schema has no conventional tenant ownership key. Static source review identified serious credential-handling concerns, repeated broad CRUD patterns, unbounded grid reads, direct entity binding, raw exception responses, shared upload handling whose helper guarantees are unknown, and ambiguous role assignment.

The modern project is a rebuild, not a direct code migration. The existing source and SQL are reference material only. The SQL inserts are owner-confirmed dummy/sample data and must not be migrated as customer data. The new platform must implement tenant isolation, server-enforced module entitlements, identity/security, finance semantics, private file access, operational recovery and tests by design.

**Do not interpret this report as a 100% security, runtime, or production-readiness certification.** All 65 legacy controller source files were located and read in a static source-pattern pass, and the checked-in SQL script was statically reconciled against the initial EF6 migration. However, a complete per-action authorization proof and runtime validation require a local runnable checkout and safe test environment; those have not been executed.

## 1. Scope and evidence standard

### Completed static work

- Repository/source inventory and system-flow documentation.
- 65 legacy controller files fetched and reviewed for action structure/common patterns; see [Legacy Controller Inventory](LEGACY_CONTROLLER_INVENTORY.md).
- Focused identity, tenancy, authorization/routing, login/session, uploads/API, finance, payroll, communications/settings/facility, and schema review records.
- SQL script vs initial EF6 migration reconciliation: table/column alignment, parsed common column definitions, nullability, comparable string lengths, identity declarations, FK endpoints/cascade behavior, PK presence, and FK-index coverage; see [Schema Reconciliation](SCHEMA_RECONCILIATION_SQL_EF6.md).
- Existing rebuild and deployment decisions captured in the [Agent Handoff & System Guide](AGENT_HANDOFF_AND_SYSTEM_GUIDE.md).

### Not performed

- No SQL Server connection, database creation, schema migration execution, or database writes.
- No build, unit tests, integration tests, E2E tests, penetration tests, browser/runtime verification, backup/restore drill, production check, or live customer data access.
- No claim that every action has completed its action-level authorization/business-rule matrix.
- No proof of exploitability solely from source patterns; inherited filters, routing, hosting configuration and runtime behavior may affect reachability.

## 2. Schema reconciliation result

Static text comparison found:

| Check | Result |
|---|---:|
| SQL table declarations | 62 (including __MigrationHistory) |
| Initial EF6 migration domain tables | 61 |
| SQL domain tables missing from migration / migration tables missing from SQL | 0 / 0 |
| DbSet declarations / explicit mapping registrations | 61 / 61 |
| SQL FK declarations / migration FK declarations | 91 / 91 |
| Unmatched parsed FK endpoint shapes | 0 |
| Cascade-delete mismatches in matched FK shapes | 0 |
| SQL domain tables with PK / migration PK declarations | 61 / 61 |
| Migration index declarations / FK columns missing migration index call | 91 / 0 |
| Sample SQL insert statements | 332 across 36 tables |

The static parser found zero differences in the checked column dimensions and no mismatch in parsed FK endpoints/cascade flags. This is not a live database catalog comparison and does not prove successful migration execution or every SQL semantic detail. See the schema document for precise limits.

## 3. Highest-priority findings

### Critical security/design concerns

1. **Hard-coded privileged database credential in legacy Web.config.** Do not copy it to the modern system. If it is valid or reused, rotate/revoke it and review repository history, forks and copies; changing a file does not erase Git history.
2. **Legacy password handling.** Login compares a stored password value directly to the submitted password; registration directly assigns the submitted value to the legacy password property. Student/user/guardian-related grid projections include password fields in inspected source. Runtime exposure is not established, but this must be treated as a high-priority remediation requirement.
3. **Tenant isolation is not represented by a conventional tenant ownership key in the inspected SQL schema.** No tenant key may be inferred from school-name or display-text fields. Modern tenant context must come from a trusted server-side mechanism and be enforced on reads, writes, background jobs, exports, notifications and file access.
4. **Authorization design relies heavily on menu/CRUD checks.** Menu visibility is not API authorization. Broad empty catches and AJAX-sensitive branches in the inspected base controller create fail-closed concerns, but do not alone prove an exploitable bypass. Trace actual routes, inherited filters, OWIN and Web API pipeline before making runtime claims.
5. **Ambiguous role model.** Direct role IDs and a separate role-user join coexist; student and guardian profiles also contain role/password fields. Modern identity and role assignment must have one canonical model, distinct platform and tenant roles, and separate profile records.
6. **Upload helper is external/not found as checked-in source.** Controllers delegate to a helper DLL; its file validation, naming, size limits, content-type handling, malware scanning and retrieval authorization are unknown. Do not assume it is safe.

### Repeated application-pattern risks

- Broad ToArray grid reads without visible pagination/tenant scoping in sampled action bodies.
- Global Find(id) lookups without visible tenant/object ownership predicates in sampled action bodies.
- Direct ORM entity binding and setting entities to Modified, increasing over-posting risk.
- Physical deletes in CRUD patterns, which may be inappropriate for financial/audit records.
- Raw exception messages returned to clients.
- Sensitive data in broad projections (credentials, full email body, file URL, notification resource URL).
- Business integrity is not enforced by FK existence alone: class/section consistency, guardian/student relationship access, payroll calculations, invoice/payment state, scheduling conflicts, circulation and occupancy require service-level rules.

These are static observations and risk indicators. Endpoint reachability and runtime exploitability remain untested.

## 4. Domain-level rebuild requirements

- **Identity and account lifecycle:** adaptive password hashing; no credentials in profile DTOs; verified recovery with expiring single-use tokens; rate limiting; secure cookies; anti-forgery protection where cookie auth is used; safe logout/session revocation; no public self-assigned platform role.
- **Tenant and module boundaries:** platform Super Admin allocates modules per tenant during configuration. Tenant/customer admins cannot enable modules or elevate platform privileges. Enforce entitlement server-side on API, exports, uploads, jobs and integrations. A switch cannot enable an unimplemented feature.
- **Student/guardian/staff:** relationship-scoped authorization for student data, documents, attendance, invoices and results; canonical identity links; purpose-specific DTOs; no magic role-ID thresholds.
- **Academic workflows:** validate class/section/subject/teacher/tenant relationships; schedule conflicts; attendance duplicates/corrections; marks and grading rules; promotion eligibility and transactional bulk operations; audit sensitive changes.
- **Finance/payroll:** separate school fee billing from Junction SaaS subscription billing. Define invoice lines/snapshots, payment attempts/transactions, idempotency, allocations, refunds/reversals, reconciliation, payroll period locks, approvals and immutable audit events. Do not equate invoice status with a completed payment.
- **Files/communications:** private storage and authorized downloads; safe content/size validation; avoid broad message-body exposure; typed notification resource references with authorization when opened; actual delivery/retry/receipt behavior explicitly designed.
- **Library/transport/hostel:** title vs physical-copy inventory; circulation/concurrency; route/vehicle/passenger capacity and safety rules; room capacity and occupancy history.
- **Settings and operations:** separate platform settings from tenant settings; secrets are not generic settings values; backups include database and files with documented RPO/RTO, off-site copies as appropriate, alerts and restore drills.
- **Deployment/providers:** fresh database; no legacy sample-row/password migration. Declare each supported database provider and prove it with provider-specific migrations/integration tests. Keep local/on-prem, VPS and cloud deployment profiles distinct. Verify license and written redistribution/white-label rights before removing attribution or redistributing.

## 5. Static source-pass status vs true completion

The 65 controller file checkboxes in [Legacy Controller Inventory](LEGACY_CONTROLLER_INVENTORY.md) indicate that each source file was located and included in a static source-pattern pass. They do **not** mean all actions have passed the required action-level matrix.

Every action still needs evidence for: route/verb, inherited/global auth, actor/role, module entitlement, trusted tenant predicate, object ownership and relationship validation, DTO allowlist, data side effects, sensitive response fields, fail-closed behavior, and targeted positive/negative tests. The action-level matrix is the completion criterion.

## 6. Required next gates before calling the audit complete

1. Obtain/use a local checkout and identify supported SDK/runtime and dependencies without touching production.
2. Complete a machine-readable controller/action matrix covering all MVC and Web API routes, inherited filters, OWIN authentication, upload/download and background paths.
3. Trace all identity and role-assignment call sites, including any DES helper use; repository search returning no results is not proof of no call sites.
4. Run the legacy SQL/migration comparison against a disposable SQL Server instance and inspect the resulting catalog; test migration up/down only if safe and supported.
5. Build the modern scaffold and run meaningful automated tests in a clean environment.
6. Add tenant-isolation and module-entitlement negative tests across reads, writes, files, exports, background jobs and integrations.
7. Test authentication, recovery, role changes/session revocation, CSRF, over-posting, sensitive DTOs, upload/download authorization, finance idempotency/reversal, and backup/restore.
8. Review deployment runbook and recovery evidence; do not deploy production or merge PR #5 without owner approval.

## 7. Repository safety

- Work is on work/phase-1-discovery; PR #5 targets modern/rebuild-foundation.
- main remains untouched by this audit.
- No production deployment or live database activity was performed.
- Keep this report, the schema reconciliation, controller inventory and agent handoff synchronized as new evidence is gathered.


## 8. Progress estimate and coverage ledger

The weighted audit progress baseline is **42% complete / 58% remaining**, as defined in [Audit Progress & Action-Level Coverage Matrix](AUDIT_PROGRESS_AND_ACTION_MATRIX.md). This is a planning estimate only, not a security score. All 65 legacy controller files received a file-level source pass; 37 have focused static-review coverage, but no controller is marked action-level closed and runtime/build/database/security/recovery verification remains 0%. See the matrix for weights, scope, and 100% exit criteria.
