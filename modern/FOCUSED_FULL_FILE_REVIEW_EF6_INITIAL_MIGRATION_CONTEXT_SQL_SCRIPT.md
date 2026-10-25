# Junction LMS — Full-File Review: EF6 Initial Migration, Migration Configuration, Context & SQL Script

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Complete static reads of `SIContext.cs`, `Migrations/201805071448126_initial.cs`, `Migrations/201805071448126_initial.Designer.cs`, `Migrations/Configuration.cs` and `db script.sql`. This is source/script inspection only; the migration was not executed and no database was connected.

## File-by-file results

### 1. `SeekerGateway.DataAccess/1 EF/SIContext.cs`

- Context derives from EF6 `DbContext` and uses named connection `SIConnectionString`.
- Static counts: **61 DbSet declarations** and **61 explicit mapping registrations**.
- The file registers the legacy domain maps; this does not introduce tenant identity, tenant query filters or module entitlements. The reviewed legacy domain schema has no tenant key strategy; tenant separation must be designed into the modern rebuild, not assumed to exist here.
- Several DbSet property names are irregular/pluralization artifacts (for example `Classess`, `Syllabuss`). These are not necessarily runtime defects but should not be copied into a new domain/API contract.
- The context is tied to EF6 and a named SQL Server-era connection configuration. It is not provider-neutral merely because the model uses EF.

### 2. `Migrations/201805071448126_initial.cs`

Full-file static counts:
- 61 `CreateTable` operations
- 61 primary-key declarations
- 91 foreign-key declarations
- 91 index declarations
- 18 FKs marked `cascadeDelete: true`
- 61 `DropTable` operations in `Down()`

The migration is a one-time initial schema definition with a destructive rollback path: `Down()` drops the full domain schema. Never run a rollback against valuable data without an approved, verified backup and a reviewed recovery plan. For the clean modern rebuild, establish a new migration baseline rather than applying legacy migration history blindly.

The migration encodes relationship/index structure but does not by itself guarantee cross-row business invariants such as Class–Section consistency, tenant ownership, single active attendance rows, one active room occupant per seat, or financial idempotency. These require explicit constraints and/or transactional domain logic.

### 3. `Migrations/201805071448126_initial.Designer.cs`

- Auto-generated EF6 migration metadata identifies the migration as `201805071448126_initial` and retrieves its target model from embedded resources.
- This file is metadata glue, not an independent schema migration or a record that the migration has successfully run against a live database.

### 4. `Migrations/Configuration.cs`

- `AutomaticMigrationsEnabled = false`.
- `Seed()` contains only the default comments; it does not seed role/module configuration or other baseline records.
- Explicit migrations are therefore expected; the seed method should not be treated as a reproducible sample-data provisioning system.

### 5. `db script.sql`

Static text parsing:
- 62 CREATE TABLE declarations: 61 domain tables plus `__MigrationHistory`.
- 91 foreign-key additions; 18 include `ON DELETE CASCADE`.
- 332 INSERT statements across the script.
- Script begins by selecting a fixed SQL Server database name and contains SQL Server-specific syntax, identity insert statements, batch separators and SQL Server data types/constraints.

The script contains sample/demo rows and should be treated as a **sample/reference artifact**, not an authoritative production backup or portable cross-database migration. The fixed database selection makes careless execution against the wrong target a risk. Before anyone executes it, confirm target database, use an isolated disposable environment, and verify that the sample data is expected. Do not execute it as part of this audit.

### 6. Static cross-file comparison

- Migration defines 61 domain tables; SQL script defines those same 61 plus `__MigrationHistory`.
- No table-name difference was found in this comparison.
- Both sources contain 91 FK declarations and 18 cascade-delete declarations by text parsing.
- These counts are evidence about checked-in source files only. They do **not** establish actual database catalog state, successful migration execution, or that all type/default/index semantics have been reconciled. A prior schema reconciliation report contains additional parsed column/FK comparison details.

## Modern rebuild requirements derived from this batch

1. Start with a new migration baseline and explicit environment-specific connection configuration; do not reuse legacy migration history as the target architecture.
2. Implement tenant context, tenant-scoped data access and server-side module entitlements explicitly.
3. Review all destructive cascades, especially attendance, payroll, hostel/library membership and exam history; prefer audited archival where historical evidence must survive.
4. Keep sample data separate from schema deployment and use deterministic, clearly labelled development-only seed routines.
5. Make database provider support explicit. SQL Server script compatibility does not prove MySQL/PostgreSQL support.
6. Test migrations against disposable databases in CI, verify forward migration and backup/restore behavior, and require reviewed backups before any destructive rollback.
7. Keep deployment/production operations separate from this discovery audit.

## Verification limits

No build, test, HTTP request, database connection, migration execution, schema catalog query, restore drill or script execution was performed. Overall weighted audit baseline remains **44% complete / 56% remaining**; this batch advances static migration/configuration evidence but does not close runtime/security verification.
