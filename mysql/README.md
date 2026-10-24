# Junction LMS — MySQL migration (work in progress)

## Current status

This folder contains a **schema-only conversion draft** generated from the legacy SQL Server `db script.sql`:

- `schema.mysql.sql` contains 62 table definitions with MySQL/InnoDB types and auto-increment primary keys.
- It does **not** include the original seed/data INSERT statements.
- It does **not** reproduce SQL Server foreign-key constraints (the source dump does not define explicit foreign-key constraints).
- It has not been executed against MySQL and has not passed a MySQL parser/server validation.
- The ASP.NET MVC application still uses Entity Framework 6 with SQL Server-oriented configuration. This file alone does not make the app work with MySQL.

## Safe next steps

1. Create a disposable MySQL 8 database, never use production data for the first test.
2. Run `schema.mysql.sql` in that disposable database and fix any SQL errors discovered by the server.
3. Migrate seed/master data separately. Do not import SQL Server binary datetime literals or SQL Server-specific statements unchanged.
4. Choose a MySQL Connector/NET + Entity Framework 6 provider version that supports the project's target .NET Framework and EF version. The current project targets .NET Framework 4.5.1 and EF 6.2.0; compatibility must be verified before package changes.
5. Configure the provider in `Web.config` and use a local-only MySQL connection string. Do not commit database credentials.
6. Audit all LINQ and raw SQL for SQL Server-specific behavior, then test login, role permissions, CRUD, reports, dates, decimals, transactions, and file upload flows.
7. Only after tests pass should MySQL be considered a supported deployment database.

## Important implementation notes

- Table and column names are kept close to the source schema to reduce mapping churn.
- SQL Server `IDENTITY(1,1)` is translated to MySQL `AUTO_INCREMENT`.
- SQL Server `nvarchar` maps to `VARCHAR` under `utf8mb4`; very long text types need individual review.
- SQL Server `bit` maps to `TINYINT(1)`; validate EF boolean mappings.
- SQL Server `datetime` maps to MySQL `DATETIME`; test date/time behavior and timezone assumptions.
- Foreign-key relationships are not explicitly declared in the source dump; constraints and indexes should be designed and added as a separate reviewed migration.

**Do not point the existing application at MySQL yet.** The application provider, mappings, seed data, and integration tests remain to be migrated.
