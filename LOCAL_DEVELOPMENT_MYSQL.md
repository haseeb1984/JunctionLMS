# Legacy SeekerGateway: local development and MySQL migration

## Scope

This guide applies to the purchased legacy `SeekerGateway.sln` solution. It does not apply to `modern/`.

## Repository findings

- The solution contains four classic .NET Framework projects: `SeekerGateway`, `SeekerGateway.Models`, `SeekerGateway.DataAccess`, and `SeekerGateway.Repository`.
- The web application uses the classic ASP.NET MVC/Web API project format, imports Visual Studio WebApplication MSBuild targets, and is configured for IIS Express.
- The data-access project contains an EF6 Code First initial migration originally generated for SQL Server. Its migration and designer namespaces have now been aligned with `SeekerGateway.DataAccess.Migrations`, matching the migration configuration namespace. The SQL Server dump and migration each describe 61 application tables and 91 foreign-key declarations; the dump additionally defines `__MigrationHistory`. A table-by-table INSERT count and conversion-risk report is in [`database/mysql/LEGACY_SQLSERVER_DUMP_AUDIT.md`](database/mysql/LEGACY_SQLSERVER_DUMP_AUDIT.md).
- The local-development branch targets .NET Framework 4.6.2 and references EF 6.4.4 with MySQL Connector/NET EF6 8.0.33.

## VS Code on Windows

VS Code is the editor, not the build/runtime for classic ASP.NET Framework projects. The machine needs compatible Windows .NET Framework targeting/build tools and IIS Express (or compatible IIS hosting). Visual Studio IDE is not required, but the required Build Tools and web build targets must be installed.

The .NET SDK alone does not provide the classic .NET Framework WebApplication targets imported by this solution. A plain `dotnet run` is not a valid launch path for the existing solution.

## Current configuration on this branch

- All four legacy projects target .NET Framework 4.6.2.
- EF references/package manifests target Entity Framework 6.4.4.
- MySQL Connector/NET EF6 packages and references are included in the web and data-access projects.
- `Web.config` uses a local connection string targeting `localhost:3306`, database `dbseekergatewayschool`, user `root`, with a blank password placeholder. Set a password matching your local MySQL installation; do not commit real credentials.
- The EF6 MySQL provider and its `MySqlEFConfiguration` dependency resolvers are registered in the web and supporting project configuration files; their default connection factory is also MySQL rather than SQL Server.
- `SIContext` explicitly uses `name=SIConnectionString`, so the configured connection string—not the default factory—is used for the application's main database context.
- `database/mysql/00-create-database.sql` creates the empty database. A first-pass schema-only conversion now exists at [`database/mysql/01-create-schema.sql`](database/mysql/01-create-schema.sql): it translates 61 application tables, 544 columns, primary keys, and 91 foreign keys from the legacy dump. It intentionally excludes `__MigrationHistory` and all data rows. This generated DDL has not yet been executed against MySQL, so treat it as a review candidate—not a validated migration. The legacy SQL Server dump contains 332 INSERT statements across 36 tables, but the records have not yet been safely converted to MySQL.

## Remaining MySQL work

1. The migration namespace mismatch has been corrected. The EF migration still contains SQL Server-era `dbo.` table names, and embedded migration metadata (`201805071448126_initial.resx`) declares `DefaultSchema` as `dbo`. The new schema-only SQL file was generated separately from the legacy dump to avoid relying on that SQL Server EF migration. It still needs execution on a disposable MySQL instance and comparison against the EF model before it can be treated as valid.
2. The old `db script.sql` is SQL Server syntax (for example `GO`, bracketed identifiers, `IDENTITY_INSERT`, and SQL Server date casts). It cannot be run directly in MySQL Workbench.
3. Confirm how the app is expected to initialize/migrate its schema and supply required starter records. `Global.asax` does not run EF migrations during startup, and the migration's `Seed` method is empty. The SQL Server dump contains starter/reference data (including role/menu/user-related tables), but it has not been converted; review credential-bearing records and preserve relational dependencies before importing any of it into a local MySQL database.
4. Audit all application code for raw SQL, stored-procedure calls, SQL Server-specific functions, and assumptions about identity values. A first pass of the legacy dump shows 61 application table definitions in both the migration and dump; the dump additionally defines `__MigrationHistory`. This is a structural inventory only, not proof that column types, constraints, or indexes are MySQL-compatible.
5. Validate `database/mysql/01-create-schema.sql` against a fresh disposable MySQL database, compare actual table/column/index/foreign-key metadata, then determine and review a separate starter-data import. After that, restore NuGet packages, build the entire solution, and smoke-test login and key pages.

## Automated build check

A Windows GitHub Actions workflow (`.github/workflows/legacy-seekergateway-build.yml`) is configured to restore NuGet packages and build `SeekerGateway.sln` on relevant pushes and pull requests. The observed runs failed before any steps were recorded and produced no retrievable job logs, so this is currently an execution/startup failure—not evidence of a compilation failure. Build validation remains unconfirmed. If this persists, check the repository/account Actions runner availability and billing/settings. Even a successful build would not connect to MySQL, apply migrations, create seed data, or prove the web app runs correctly.


## One-command local build helper

From PowerShell in the repository checkout, run:

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\scripts\Build-Local.ps1
```

The helper locates MSBuild, downloads NuGet CLI into the ignored/local `.tools` folder if needed, restores packages, and builds the solution. It stops with a clear prerequisite message if MSBuild is missing. It does not install Windows build tools, install/start MySQL, import schema/data, or launch the website. After the build succeeds, IIS Express/web build targets and a reviewed MySQL schema plus safe starter data are still required for a working login.

## Validation status

The repository changes are committed to branch `work/legacy-mysql-local-setup` and proposed in [PR #6](https://github.com/haseeb1984/JunctionLMS/pull/6).

**Not yet verified:** package restore, compilation, MySQL connection, schema creation/migration, seeded login, or application runtime. No existing database should be migrated or overwritten until the MySQL schema has been reviewed.
