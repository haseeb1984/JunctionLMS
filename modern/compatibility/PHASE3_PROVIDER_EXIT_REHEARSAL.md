# Phase 3 — MySQL provider exit rehearsal plan

- Status: **PLAN ONLY — NOT EXECUTED**
- Selected current provider: `Microting.EntityFrameworkCore.MySql` 10.0.14
- Database target for any future rehearsal: newly created disposable local/CI MySQL database only
- Production database, customer data, credentials, and live environments: explicitly out of scope

## 1. Purpose

Demonstrate that Junction LMS can isolate provider-specific persistence behavior and recover from a provider replacement or minimal fork without relying on production data. This plan does not select or approve an alternate provider. A candidate must undergo a separate license, maintenance, security, compatibility and owner review before it can be used.

## 2. Safety gates before execution

Do not execute until all are true:

- [ ] An engineer and independent reviewer are assigned.
- [ ] A disposable MySQL instance is created for this run; database name is unique and contains no customer data.
- [ ] The connection string is supplied only as a CI secret/environment variable and is never logged.
- [ ] The harness has an explicit loopback/container-host allowlist and a unique disposable database-name allowlist.
- [ ] A hard stop prevents execution against any production, staging, shared, or unknown database.
- [ ] The exact source commit, SDK, provider package versions, database image digest and migration artifact are recorded.
- [ ] A time limit and cleanup owner are recorded.
- [ ] A reviewer confirms that no production API project dependency, application configuration, migration, or customer database will be modified.

If any check is missing, mark the rehearsal BLOCKED and do not connect.

## 3. Rehearsal stages

### Stage A — Baseline capture

1. Restore and build the isolated provider compatibility harness at a pinned commit.
2. Create a new empty disposable MySQL database.
3. Apply the current provider's initial test schema.
4. Insert deterministic synthetic records covering generated IDs, nullable values, unique constraints, foreign keys, transactions and concurrency tokens.
5. Export schema metadata and deterministic logical row counts/checksums; do not export secrets.
6. Run the current provider integration suite and retain logs with connection strings and credentials redacted.

Acceptance: baseline suite passes; schema and synthetic-data checksums are captured; no production endpoint or data source is reachable.

### Stage B — Persistence boundary inspection

1. Identify all provider-specific package references and APIs.
2. Confirm provider selection occurs only in the persistence composition/configuration boundary.
3. Search application/domain projects for provider-specific namespaces, SQL dialect APIs, provider-only annotations and raw SQL.
4. Classify each finding as allowed persistence implementation detail or an abstraction leak.
5. Record required refactoring without silently changing application behavior.

Acceptance: no unreviewed provider-specific dependency exists outside the persistence boundary. Any exception is documented and approved before replacement work.

### Stage C — Candidate adapter evaluation

1. Select a candidate only after a separate ADR and legal/security review.
2. Pin candidate package and transitive dependency versions.
3. Generate a package inventory/SBOM and verify package signatures where supported.
4. Re-run schema creation, migration, CRUD, generated key, unique constraint, foreign key, transaction rollback and optimistic concurrency tests against a fresh disposable database.
5. Compare logical data and schema behavior against the baseline.
6. Record unsupported SQL features, type/collation differences and behavioral changes.

Acceptance: candidate-specific test suite passes and all differences have an approved disposition. A successful build alone is insufficient.

### Stage D — Migration and recovery simulation

1. Generate a candidate migration from the synthetic baseline schema.
2. Apply it to a second disposable database.
3. Verify table/index/constraint definitions and deterministic synthetic row counts/checksums.
4. Inject a controlled failure in a disposable transaction/migration rehearsal and verify rollback leaves the database in the expected state.
5. Test restoration from a backup created from the disposable database.
6. Re-apply migrations and verify idempotent migration-history behavior.

Acceptance: schema and data invariants match the approved expected state; rollback and restore are evidenced; no destructive action is performed outside disposable databases.

### Stage E — Exit and rollback decision

1. Record engineering effort, unresolved differences, performance observations and operational complexity.
2. Confirm rollback to the baseline provider remains reproducible from a clean checkout and a fresh disposable database.
3. Document triggers for provider exit: abandonment, unresolved critical/high vulnerability, incompatible upgrade path, legal blocker, or repeated release breakage.
4. Obtain explicit owner approval for any production integration as a separate decision.

Acceptance: reviewer signs the rehearsal report; owner decides proceed, remediate, or reject. This plan itself grants no production approval.

## 4. Required evidence report

For each rehearsal, attach:

- Run ID, date, commit SHA, operator and reviewer.
- Disposable database engine/version/image digest and proof of isolation.
- Current and candidate package IDs, versions, hashes and dependency inventories.
- Build/test commands and complete results.
- Migration apply, rollback, re-apply and restore evidence.
- Schema diff and synthetic data invariant comparison.
- Provider-specific API leakage findings.
- Security, license, support and maintenance review references.
- Deviations, blockers, remediation owner and due date.
- Explicit outcome: PASS, FAIL, or BLOCKED.

Never mark the rehearsal PASS if a required stage was skipped. A test not run is NOT RUN.

## 5. Current execution status

All stages are **NOT RUN**. No alternate provider has been selected. No provider replacement, fork, migration rehearsal, backup/restore rehearsal or production change is claimed.

Phase 3 remains IN PROGRESS. The legal review, named dependency/security owner and backup, approved vulnerability response targets, funded exit contingency, actual rehearsal, and final residual-risk acceptance remain outstanding. Phase 4 remains gated.


## 6. Automated disposable-database preflight implementation — 2026-12-08

A fail-closed connection-target preflight has been added:

- `modern/compatibility/mysql-provider-microting/guard_disposable_mysql.py`
- `modern/compatibility/mysql-provider-microting/test_guard_disposable_mysql.py`

The preflight checks the supplied connection string without opening a database connection and without printing credentials. It requires a loopback host, an exact database name from a short allowlist, the dedicated `junction_lms` CI user, and a non-empty password. It rejects duplicate connection-string keys and explicitly disabled TLS modes.

Six unit tests cover an approved loopback target, remote-host rejection, wrong-database rejection, wrong-user rejection, missing-password rejection, and duplicate-key rejection.

The Microting harness itself now independently checks loopback host, exact `junction_lms_microting_compat` database, and the dedicated CI user before constructing its EF Core context. The workflow runs the preflight regression suite and invokes preflight checks for the Microting and Identity compatibility targets before their database operations.

Implementation commits:
- Guard: `d84c7294e12fc20d543798e90ca5dd0cee11a4c1`
- Unit tests: `4651a0ca93dcba309badca12ade41e2a30a968ec`
- Harness-level Microting guard: `d54e1ccce52818fd8bd0160f9cf93eeab93d3956`
- CI workflow wiring: `b01b2a7659512f1ea6ebe640c33728dcf2e50d3d`

Verification status: the six-test preflight suite and workflow wiring have been committed, but CI for these new commits has not yet produced a verified result. Do not claim these new checks passed until the workflow run completes. The preflight is a routing guard, not a complete security boundary: database network isolation, secret management, least-privilege grants, and disposable-instance lifecycle controls remain required. It does not itself create, backup, restore, or delete databases.

The provider-exit rehearsal stages A–E remain NOT RUN. This preflight implementation does not select an alternate provider or authorize a migration, production change, or Phase 4.

## 7. Identity harness guard hardening and CI evidence

The Identity design-time DbContext factory now independently enforces all of the following before creating its EF Core context:

- MySQL server is loopback-only (`127.0.0.1`, `localhost`, or `::1`).
- Database name is exactly `junction_lms_identity_compat`.
- Database username is exactly the dedicated CI user `junction_lms`.
- Password is non-empty.

This is a harness-level guard in addition to the Python preflight; it is not a substitute for network isolation or production safeguards.

Commit: `bc07610d210a80b53481d5a9e5d85941f70834a5`.

Pull-request CI run: [47970927629](https://github.com/haseeb1984/JunctionLMS/actions/runs/47970927629) — all four jobs PASS (API build, web build, API authentication/tenancy tests, and MySQL/EF Core compatibility). The MySQL job includes the Identity guard, migration scaffold/snapshot checks, prototype lifecycle tests, SPDX inventory validation, dependency metadata checks, and Microting package signature verification.

The exit rehearsal stages A–E remain PLAN ONLY — NOT EXECUTED. This CI run does not constitute production provider approval, legal clearance, final risk acceptance, or Phase 3 sign-off.
