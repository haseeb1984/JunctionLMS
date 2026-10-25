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
