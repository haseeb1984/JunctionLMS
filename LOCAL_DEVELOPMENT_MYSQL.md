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

## Status

This file records the verified starting point and migration requirements. It is not a claim that the MySQL conversion or a successful local build has already been completed.
