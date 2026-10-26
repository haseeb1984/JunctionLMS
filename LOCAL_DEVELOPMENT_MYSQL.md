# Legacy SeekerGateway: local development and MySQL migration

## Scope

This guide applies to the purchased legacy `SeekerGateway.sln` solution. It does not apply to `modern/`.

## Repository findings

- The solution contains four classic .NET Framework projects: `SeekerGateway`, `SeekerGateway.Models`, `SeekerGateway.DataAccess`, and `SeekerGateway.Repository`.
- The web application uses the classic ASP.NET MVC/Web API project format, imports Visual Studio WebApplication MSBuild targets, and is configured for IIS Express.
- The data-access project contains an EF6 Code First initial migration originally generated for SQL Server. Its migration and designer namespaces have now been aligned with `SeekerGateway.DataAccess.Migrations`, matching the migration configuration namespace. The repository also contains `db script.sql`, a SQL Server-specific schema/data dump.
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
- `database/mysql/00-create-database.sql` creates only the empty database. It does not create the application's tables or seed/login data.

## Remaining MySQL work

1. The migration namespace mismatch has been corrected, but the EF migration still contains SQL Server-era `dbo.` table names and has not been executed against MySQL. Validate the generated SQL and schema behavior with the MySQL migration SQL generator before treating schema creation as working.
2. The old `db script.sql` is SQL Server syntax (for example `GO`, bracketed identifiers, `IDENTITY_INSERT`, and SQL Server date casts). It cannot be run directly in MySQL Workbench.
3. Confirm how the app is expected to initialize/migrate its schema and supply required starter records. `Global.asax` does not run EF migrations during startup, and the migration's `Seed` method is empty, so creating the database alone will not create tables or populate role/menu/login seed data from the legacy SQL dump.
4. Audit all application code for raw SQL, stored-procedure calls, SQL Server-specific functions, and assumptions about identity values.
5. Restore NuGet packages, build the entire solution, create a fresh local MySQL database, apply a reviewed MySQL-compatible schema/seed script, and smoke-test login and key pages.

## Validation status

The repository changes are committed to branch `work/legacy-mysql-local-setup` and proposed in [PR #6](https://github.com/haseeb1984/JunctionLMS/pull/6).

**Not yet verified:** package restore, compilation, MySQL connection, schema creation/migration, seeded login, or application runtime. No existing database should be migrated or overwritten until the MySQL schema has been reviewed.
