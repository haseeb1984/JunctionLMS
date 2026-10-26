# Legacy SeekerGateway: local development and MySQL migration

## Scope

This guide applies to the purchased legacy `SeekerGateway.sln` solution. It does not apply to `modern/`.

## Current repository findings

- The solution contains four classic .NET Framework projects: `SeekerGateway`, `SeekerGateway.Models`, `SeekerGateway.DataAccess`, and `SeekerGateway.Repository`.
- The web application targets .NET Framework 4.5.1 and uses the classic ASP.NET MVC/Web API project format.
- The web project imports Visual Studio web application build targets and is configured for IIS Express.
- Entity Framework 6.2 is configured with `System.Data.SqlClient`; the data-access and repository projects also carry SQL Server EF provider configuration.
- The data-access project contains EF migrations. Changing only the web connection string will not convert the application to MySQL.

## VS Code on Windows

VS Code is the editor, not the build/runtime for classic ASP.NET Framework projects. The project needs Windows .NET Framework targeting/build tools and IIS Express (or a compatible IIS hosting setup). Visual Studio IDE is not required, but the required Build Tools and web build targets must be installed.

The .NET SDK alone does not provide the classic .NET Framework web application targets imported by this solution. A `dotnet run` command is therefore not a valid launch path for the existing solution.

## MySQL migration requirements

1. Select a supported MySQL Connector/NET release and its EF6 provider that is compatible with the chosen .NET Framework target.
2. Align the target framework across all four projects before adding a provider whose minimum framework is newer than 4.5.1.
3. Add the MySQL provider package/references to the projects that use EF6 and configure the provider in the web application's `Web.config`.
4. Replace the SQL Server connection/provider configuration with a local MySQL connection that uses local configuration/secrets rather than committed credentials.
5. Review the existing EF migration, entity mappings, raw SQL, stored-procedure calls, identity/auto-increment behavior, and SQL Server-specific functions for MySQL compatibility.
6. Generate and test a MySQL schema against a fresh local database. Do not run destructive migrations against any existing database.
7. Build the full solution and smoke-test login, database access, and the main pages before considering the conversion complete.

## Changes applied on this branch

- All four legacy projects now target .NET Framework 4.6.2, the minimum target supported by the selected MySQL EF6 package.
- EF6 references and package manifests were aligned to Entity Framework 6.4.4.
- MySQL Connector/NET EF6 packages (8.0.33) and assembly references were added to the web and data-access projects.
- The web connection string now points to local MySQL (localhost:3306, database dbseekergatewayschool, user root, blank password placeholder). Change this to match your local MySQL account; do not commit real credentials.
- EF6 MySQL provider registration was added to the web and supporting project configuration files.
- A starter SQL script is provided under database/mysql/00-create-database.sql.

## Known blockers / not yet verified

- This is not yet a proven end-to-end migration. The repository's initial EF migration was generated for SQL Server; its table/constraint definitions and any raw SQL must be validated and adapted for MySQL before applying it.
- NuGet restore/build and runtime smoke tests have not been executed in this environment.
- The classic ASP.NET project imports Microsoft web-application MSBuild targets and uses IIS Express. VS Code can edit the code, but the machine still needs compatible Windows .NET Framework 4.6.2 targeting/build tools and IIS Express. The .NET SDK alone does not supply those legacy web targets.
- Do not run a migration against any existing database until the generated MySQL schema has been reviewed.