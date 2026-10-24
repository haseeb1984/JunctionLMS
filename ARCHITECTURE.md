# Architecture — Current-State Assessment

## Confidence and scope
This is a source-based initial assessment, not a runtime-verified architecture. File inventory, build execution, and deployment configuration still need deeper review.

## Current shape
The repository contains the Visual Studio solution `SeekerGateway.sln` and at least these projects:
- `SeekerGateway`: ASP.NET MVC web application, controllers/views/configuration.
- `SeekerGateway.Models`: domain/model classes (namespace usage confirms this assembly/project boundary).
- `SeekerGateway.DataAccess`: Entity Framework context and mapping code.
- `SeekerGateway.Repository`: repository-layer project.

The code is a traditional ASP.NET MVC 5 / .NET Framework application. `SeekerGateway/Web.config` declares target framework 4.5.1 and contains binding redirects for legacy MVC, OWIN, Newtonsoft.Json, and related assemblies.

## Data access
- EF context: `SeekerGateway.DataAccess/1 EF/SIContext.cs`
- Context class: `SeekerGateway.Models.SIContext`
- Context connection name: `SIConnectionString`
- Provider: `System.Data.SqlClient`
- Mapping classes are registered explicitly via `OnModelCreating` under `SeekerGateway.Maping` (note the existing spelling).
- A SQL Server schema script is present at repository root as `db script.sql`.

## Likely request/data flow (to validate)
Browser → MVC routes/controllers → models/repository/data-access code → EF `SIContext` → SQL Server. Views and authorization behavior must be inspected before treating this as definitive. The exact dependency direction and transaction boundaries remain unverified.

## Startup and authentication observations
- `SeekerGateway/Global.asax.cs` registers MVC areas, Web API, global filters, routes, bundles and Unity dependency injection.
- It sets `AntiForgeryConfig.UniqueClaimTypeIdentifier = ClaimTypes.Name`.
- `SeekerGateway/App_Start/Startup.Auth.cs` configures OWIN application-cookie authentication with login path `/Account/login` and an external sign-in cookie. Third-party provider setup is commented out.
- Cookie security options (Secure, HttpOnly, SameSite), sign-in implementation, password hashing, logout behavior, and per-action authorization have not yet been validated.
- The web config sets ASP.NET `authentication mode="None"`, which is compatible with an OWIN-managed flow but needs to be understood alongside actual startup registration and deployment settings.

## Cross-cutting concerns to map
- Authentication/session and account lifecycle
- Role, user-role, menu and menu-permission enforcement
- School/session-year scoping and tenant boundaries (if any)
- Validation and exception handling
- File uploads/downloads and document access
- Email and notification delivery
- Financial records, invoices, fees, expenses, and salaries
- Logging, configuration, secrets and deployment

## Modernization principles
1. Preserve business behavior and existing data before replacing frameworks.
2. Add automated characterization tests around critical workflows before refactoring.
3. Keep the legacy application deployable while migration is staged.
4. Prefer a supported .NET target after validating hosting, SQL Server, identity, reporting, file storage, and third-party integrations.
5. Avoid assuming a direct mechanical port from System.Web MVC to ASP.NET Core will work unchanged.
6. Use a strangler/vertical-slice migration only if operational constraints and product requirements justify it; otherwise compare a controlled in-place upgrade with a side-by-side replacement.

## Open architecture questions
- What .NET Framework/runtime and IIS versions are available in each environment?
- Is the application currently live, and what is the acceptable downtime?
- Is there a production database and a tested backup/restore process?
- Which integrations (SMTP, SMS, payment, storage, reporting) are actively used?
- Is the product single-school or multi-tenant? How is data isolation enforced?
- What is the current authentication flow and password hashing scheme?
- Which modules are business-critical and must be migrated first?
