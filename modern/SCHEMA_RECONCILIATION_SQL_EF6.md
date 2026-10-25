# Static Schema Reconciliation: SQL Script, EF6 Migration, DbSets and Mappings

**Branch:** `work/phase-1-discovery`  
**Scope:** Static comparison of `db script.sql`, `SeekerGateway.DataAccess/Migrations/201805071448126_initial.cs`, `SeekerGateway.DataAccess/1 EF/SIContext.cs`, and selected entity/mapping files.  
**Not performed:** No SQL connection, database creation, seed execution, migration execution, build or runtime tests. The SQL file contains sample inserts; they were inspected as repository content only.

## 1. Reconciliation result

A scripted text comparison of the checked-in SQL DDL and initial EF6 migration found:

| Check | Result |
|---|---:|
| SQL `CREATE TABLE` declarations | 62 |
| Unique SQL tables | 62 |
| EF migration `CreateTable` declarations | 61 |
| Unique migration tables | 61 |
| SQL tables not declared in the migration | `__MigrationHistory` only |
| Migration tables missing from SQL script | 0 |
| Common table names with column-name differences | 0 |
| `SIContext` DbSet declarations | 61 |
| Explicit mapping registrations in `OnModelCreating` | 61 |
| DbSet entities without explicit mapping registration | 0 |
| Mapping registrations without a matching DbSet entity | 0 |
| SQL foreign-key clauses | 91 |
| Migration `.ForeignKey(...)` calls | 91 |
| Migration `.Index(...)` calls | 91 |
| SQL insert statements | 332 across 36 tables |

**Interpretation:** The initial pass shows strong table-name and column-name alignment between the SQL script and initial migration. The 62nd SQL table, `__MigrationHistory`, is expected EF migration metadata rather than a domain entity. The matching count of 91 SQL foreign-key clauses and 91 migration foreign-key calls is a useful consistency signal, but **does not prove exact relationship, cascade, index, type, nullability, default, or constraint parity**. The comparison above checks table/column names, not all DDL semantics.

## 2. Important limits and next reconciliation layer

The next pass must compare, table by table:

- SQL type, length, precision/scale, nullability and identity/default behavior against migration declarations and entity/mapping configuration;
- each FK's source table/column, target table/column and cascade behavior;
- index names, indexed columns, uniqueness and filtered-index behavior;
- check constraints and any triggers or procedures;
- model properties omitted from mapping and conventions that EF infers;
- relationships used by controller queries, not just relationships expressible by FKs.

No schema change or migration should be generated from counts alone.

## 3. Findings relevant to the rebuild

### 3.1 Tenant boundary is not represented in the inspected SQL schema

A scan for conventional tenant/school/organization/customer columns found no such ownership columns. Matches such as `SchoolName` (a school settings value) and `FromSchool` (invoice display text) are not tenant keys. This is consistent with the earlier static tenancy audit: the legacy schema must not be treated as tenant-isolated.

**Modern requirement:** choose and document the tenancy model before creating domain tables. Tenant-owned records need explicit tenant ownership and server-enforced scoping; cross-tenant relationships must be rejected even when both referenced IDs exist.

### 3.2 Identity and role structure is duplicated/ambiguous

- `UserMap` maps a required `User.RoleId` FK to `Role`.
- `RoleUserMap` separately maps required `RoleUser.UserId` and `RoleUser.RoleId` FKs, with cascade delete enabled on both links.
- `StudentMap` and `GuardianMap` also require their own `RoleId` and store a `Password` property in the domain profile models.

The source therefore contains multiple role-bearing mechanisms and credentials embedded in several profile types. This is not enough to infer intended role precedence or correct registration persistence.

**Modern requirement:** one canonical identity/role assignment model, explicit platform vs tenant roles, and separate student/staff/guardian profiles linked to authentication identities. Do not copy legacy role IDs or password fields into the new design.

### 3.3 Invoice is not a payment ledger

The invoice model stores student, date, optional payment method, subtotal, discount, status, due amount, total and a fee-head text field. The mapping requires the student relationship and makes payment method optional. The inspected entity does not establish a separate payment transaction ledger, idempotency key, immutable invoice-line snapshot, refund/reversal, reconciliation or audit trail.

**Modern requirement:** define invoice, invoice lines, payment attempts/transactions, allocations, refunds/reversals and audit as distinct concepts. Do not equate a status string with a completed or reconciled payment.

### 3.4 Business rules are not captured by referential integrity alone

Examples requiring explicit service-level rules in the modern rebuild:
- Student `ClassId` and `SectionId` both point to valid records, but the relationship must also ensure that the section belongs to the same class and tenant.
- Class teacher and section teacher IDs must reference authorized staff within the same tenant.
- Salary payment references a salary grade, payment method and ledger head, but those FKs alone do not prove correct payroll period, calculation, approval or payment status.
- Fee heads and class fee fields do not by themselves define the amount charged historically to an individual invoice.
- Guardian-to-student links must authorize the specific relationship and permitted student data, not merely rely on a GuardianId FK.

## 4. Sample SQL data is not a production migration source

The checked-in SQL script contains 332 insert statements across 36 tables, including menu/permission records, role rows and other example data. Per project owner direction, this is dummy/sample data. Do not migrate it into the new product database or use it as evidence of a customer's real configuration.

The rebuild should use reviewed, versioned seed data for platform-owned reference records only. Tenant creation, tenant-specific defaults, initial Super Admin provisioning and module entitlements should be explicit, repeatable provisioning workflows with secrets supplied out of band. No real credentials or legacy account rows should be carried forward.

## 5. Evidence and status

**Verified with static text comparison:** table counts/names, column-name alignment for all common tables, DbSet/mapping registration counts, and FK-clause counts stated above.

**Not verified:** database execution, migration success, type/nullability/default/index/cascade parity, all entity relationships, SQL runtime behavior, provider compatibility or application correctness.

**Next:** perform exact per-table semantic comparison and trace high-risk relationship rules through controller/service code. Preserve the fresh-database rebuild decision and keep the legacy SQL as reference evidence only.


## 6. Second-pass column-definition comparison

A second scripted pass compared each column in the 61 shared domain tables between SQL DDL and the initial EF migration. The comparison found **zero differences** for:
- column nullability;
- the mapped SQL base types covered by the parser (`int`, `nvarchar`, `datetime`, `bit`, `decimal` and related common types);
- explicit string max lengths where present in both declarations;
- identity-column declarations.

This strengthens the result beyond column-name parity, but remains a source-text comparison. It does not validate SQL Server's actual catalog, implicit/default conventions, index definitions, FK endpoint/cascade parity, or whether the migration runs successfully. Precision/scale and every less-common SQL type still need a dedicated normalized semantic comparison; do not infer complete schema parity from this pass.


## 7. Third-pass foreign-key, primary-key and index comparison

A normalized scripted comparison was run against the checked-in SQL script and the initial EF6 migration, using each SQL ALTER TABLE foreign-key block and each migration ForeignKey declaration.

| Check | Result |
|---|---:|
| SQL FK declarations parsed | 91 |
| EF migration FK declarations parsed | 91 |
| SQL FK shapes without a migration counterpart | 0 |
| Migration FK shapes without a SQL counterpart | 0 |
| Cascade-delete mismatches for matched FK shapes | 0 |
| SQL declared primary-key constraints (including metadata table) | 62 |
| SQL domain tables with a primary key | 61 |
| EF migration primary-key declarations | 61 |
| Migration index declarations | 91 |
| SQL FK columns without a corresponding migration index call | 0 |
| Explicit standalone SQL CREATE INDEX statements detected | 0 |
| Explicit unique-index calls in migration | 0 |
| Explicit CHECK constraints, DEFAULT constraints, triggers or stored procedures detected in the script | 0 |

**Interpretation and limits:** For the 61 domain tables, the parsed SQL FK endpoints and cascade-delete flags match the initial migration; every parsed migration FK has a SQL counterpart. The migration's 91 single-column index calls correspond to FK columns, and the SQL script contains no explicit standalone index declarations. The script's primary keys are present for all 61 domain tables, matching the migration's 61 primary-key declarations. These results are based on source-text parsing, not a SQL Server catalog comparison or migration execution. They do not establish that no indexes, defaults, checks, triggers or procedures exist outside this script, and they do not verify runtime query plans, implicit provider behavior, all numeric precision/scale cases, or operational migration success.

## 8. Updated schema audit status

**Static source-text reconciliation completed for the declared scope:** table/column names, parsed common types, nullability, comparable string lengths, identity declarations, FK endpoints and cascade flags, primary-key presence, and migration FK-index coverage have been compared. The comparisons report no differences in those checked dimensions.

**Not a claim of 100% system correctness:** The database was not created or connected to; the migration was not executed; the application was not built or run; and no integration/security/restore tests were run. Full verification still requires a controlled local checkout and disposable SQL Server instance, followed by migration execution, catalog comparison, build, and risk-based tests. Do not use production data or production credentials for that verification.


## EF6 mapping inventory closure — batch 5 (2026-10-25)

Added [Focused Full-File Review — EF6 Mappings Batch 5: Transport, Attendance & Identity](FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_5_TRANSPORT_ATTENDANCE_IDENTITY.md).

**Static mapping inventory: 61/61 files reviewed in full across five batches.** Reports:
- `FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_1_EXAMS_MESSAGING_HOSTEL.md`
- `FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_2_FINANCE_IDENTITY_LIBRARY.md`
- `FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_3_PERMISSIONS_DOCUMENTS_PROMOTION.md`
- `FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_4_PAYROLL_ACADEMICS_TRANSPORT.md`
- `FOCUSED_FULL_FILE_REVIEW_EF6_MAPPINGS_BATCH_5_TRANSPORT_ATTENDANCE_IDENTITY.md`

Batch 5 findings include: route-to-vehicle assignment is a string field rather than a mapped TransportVehicle FK in TransportRouteMap; staff User profile still maps Password; staff attendance cascades on User deletion; and visitor mapping does not establish tenant/site scope or retention rules. Verify the actual SQL catalog and application behavior before treating any missing mapping-level constraint as absent from the deployed schema.

This closes only the **static EF6 mapping-file inventory**, not the repository audit. No build, tests, HTTP calls, database connection, migration or catalog query was performed. Weighted overall audit baseline remains **44% complete / 56% remaining**.


## Full-file EF6 migration/context/SQL review (2026-10-25)

Added [Focused Full-File Review — EF6 Initial Migration, Context & SQL Script](FOCUSED_FULL_FILE_REVIEW_EF6_INITIAL_MIGRATION_CONTEXT_SQL_SCRIPT.md). Complete static reads covered `SIContext.cs`, the initial migration, its generated designer metadata, `Configuration.cs`, and `db script.sql`.

Static text counts:
- SIContext: 61 DbSets and 61 explicit mapping registrations.
- Initial migration: 61 CreateTable, 61 primary keys, 91 foreign keys, 91 index declarations, 18 cascade-delete FKs, and 61 DropTable operations in Down().
- SQL script: 62 tables (61 domain tables plus `__MigrationHistory`), 91 FK additions, 18 cascade-delete clauses, and 332 INSERT statements.
- Parsed migration/script table names align: same 61 domain tables; SQL script additionally includes `__MigrationHistory`.

Key operational cautions: migration rollback drops all domain tables; SQL script selects a fixed database and contains SQL Server-specific syntax and sample data; migration configuration disables automatic migrations and Seed() is empty. These files were not executed and no database catalog was queried. The counts describe checked-in source only, not a live database. Overall weighted audit baseline remains 44% complete / 56% remaining.
