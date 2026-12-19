# MySQL provider replacement — optional engineering contingency

- Current provider: `Microting.EntityFrameworkCore.MySql` 10.0.14
- Status: **OPTIONAL — NOT A PHASE GATE**

This is an optional technical contingency plan. It is not required to finish Phase 3, start Phase 4, implement production persistence, or continue ordinary LMS development.

## When to use this plan

Use it only if a concrete engineering event makes provider replacement necessary, such as an unresolvable compatibility defect, an unusable upgrade path, or a material security issue without a workable patch.

## Safe test environment

If a replacement exercise is actually needed:

- Use a newly created disposable MySQL database with synthetic records only.
- Never use production/customer data or credentials.
- Keep connection strings in environment variables/secrets and out of logs.
- Verify the target is loopback/disposable before running migration or destructive test operations.

## Optional replacement steps

1. Capture current schema and deterministic synthetic-data baseline.
2. Inspect provider-specific code and confirm it remains behind the persistence boundary.
3. Select and pin a technically compatible replacement candidate.
4. Run build, migration, CRUD, query, uniqueness, transaction and concurrency tests against a fresh disposable database.
5. Compare schema and data invariants.
6. Verify rollback and backup restoration in the disposable environment.
7. Record the technical result and either adopt the replacement or retain Microting.

A replacement exercise is initiated by an actual technical need, not by a scheduled paperwork milestone. It does not require an independent reviewer, legal-review package, funding authorization or a formal risk-acceptance meeting before product development can proceed.
