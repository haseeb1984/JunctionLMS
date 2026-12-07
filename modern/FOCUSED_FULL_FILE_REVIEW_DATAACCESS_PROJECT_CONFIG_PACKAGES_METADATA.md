# Junction LMS — Full-File Review: DataAccess Project Configuration & Migration Metadata

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Complete reads of `SeekerGateway.DataAccess.csproj`, `packages.config`, `App.config`, and the embedded initial migration `.resx` metadata resource. The large compressed Target model payload in the resource was treated as generated metadata, not executed.

## 1. Project file (`SeekerGateway.DataAccess.csproj`)

- Legacy non-SDK-style MSBuild project; ToolsVersion 14.0 and .NET Framework target `v4.5.1`.
- References Entity Framework 6.2.0 and `EntityFramework.SqlServer`, with assembly HintPaths under the repository's `packages` directory.
- Explicitly compiles `SIContext.cs`, all 61 mapping source files, the initial migration, its designer, migration configuration and AssemblyInfo.
- References `SeekerGateway.Models.csproj` directly.
- The compile list and previously enumerated mapping folder are consistent with 61 mapping files; this project uses explicit file includes rather than SDK default globbing, so new source files must be included intentionally.
- No modern multi-targeting or provider abstraction is present in this project. Do not interpret the existence of an EF context as proof of provider-neutral behavior.

## 2. Package manifest (`packages.config`)

- Only declared NuGet package in this project manifest is EntityFramework 6.2.0 targeting `net451`.
- This is a legacy package baseline. The age of a dependency alone is not proof of a particular exploitable vulnerability; run an inventory/advisory scan against the full repository and lock down the modern rebuild's supported versions.

## 3. DataAccess App.config

- Configures EF6 and the SQL Server provider `System.Data.SqlClient`.
- Default connection factory is `LocalDbConnectionFactory` with `mssqllocaldb`.
- This configuration does not define MySQL/PostgreSQL/MongoDB providers and does not establish a provider-switching mechanism.
- The context's named connection string is expected from the consuming application's configuration; this library App.config alone does not provide that named production connection. Inspect the web application's effective config separately (already flagged for secret handling).
- Modern connection selection must be explicit and validated per deployment profile, with credentials supplied by environment/secret manager rather than source-controlled config.

## 4. Initial migration .resx

- Contains generated EF migration metadata including `Target` (a compressed model resource) and `DefaultSchema=dbo`.
- This resource is paired with the generated migration designer. It is not an independent migration, executable SQL backup or evidence that the migration has been applied.
- The resource includes a large opaque compressed payload; this review did not execute/decompress it. The migration class and SQL script were separately statically inspected in the preceding report.

## Modern rebuild requirements

1. Do not carry the legacy .NET Framework 4.5.1 / EF6 project structure into the modern application as the default foundation.
2. Build a modern provider-aware persistence layer with explicit, tested provider support. Support for SQL Server does not imply MySQL or PostgreSQL support.
3. Manage dependencies centrally and scan the full repository, including transitive dependencies, against current advisories before releases.
4. Keep connection strings and secrets out of source-controlled config; verify effective configuration at deployment.
5. Preserve explicit migration review and automated forward-migration tests against disposable databases.
6. Ensure newly added legacy source files were intentionally included in the non-SDK project; in the modern rebuild, prefer SDK-style project conventions unless a documented reason requires otherwise.

## Verification limits

This was static file inspection. No build, package restore, vulnerability scan, migration execution, connection attempt or database operation was performed. Overall weighted audit baseline remains **44% complete / 56% remaining**.
