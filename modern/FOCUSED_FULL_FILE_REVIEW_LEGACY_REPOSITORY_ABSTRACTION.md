# Junction LMS — Full-File Review: Legacy Repository Abstraction

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Complete reads of `BaseRepository.cs`, `IBaseRepository.cs`, repository project/config/package files, AssemblyInfo and the two repository notes. Static source review only.

## Files reviewed

- `SeekerGateway.Repository/Repository/BaseRepository.cs`
- `SeekerGateway.Repository/Repository/IBaseRepository.cs`
- `SeekerGateway.Repository/Repository/Note about Repository.txt`
- `SeekerGateway.Repository/Doc.txt`
- `SeekerGateway.Repository/SeekerGateway.Repository.csproj`
- `SeekerGateway.Repository/packages.config`
- `SeekerGateway.Repository/App.config`
- `SeekerGateway.Repository/Properties/AssemblyInfo.cs`

## Findings

### 1. Repository abstraction appears optional and may not be used

The repository note says the dynamic repository is “not use right now”; another note calls it optional. That is documentation evidence, not proof of all runtime call sites. Confirm call sites on the audited branch before treating this class as a primary live data-access path. The broader legacy application may use controllers/services that instantiate `SIContext` directly.

### 2. Query methods have no built-in tenant or authorization scope

- `GetAll()` returns the set as an enumerable; enumeration may execute a broad query.
- `GetAllCustom()` returns the unfiltered `IQueryable<T>`.
- `GetAllIncluding(...)` permits caller-specified navigation includes without a central scope.
- `GetFindBy(predicate)` depends entirely on the supplied predicate.
- `GetById(id)` calls `Find(id)` and does not itself establish ownership or tenant authorization.

These methods are generic persistence helpers, not secure business APIs. A caller must not infer tenant ownership from knowing an ID or from filtering only in the UI. Modern repositories/query handlers must require a trusted tenant context and explicit resource authorization where applicable.

### 3. Full-entity edit can enable over-posting

`Edit(T entity)` sets the tracked entry state to `Modified`, which can mark the entity's properties modified without a narrow allowlist. If a caller binds client input directly to a persistence entity, this pattern can permit unintended field changes. Modern writes should use command DTOs, explicit field mapping, server-controlled ownership/role fields and concurrency checks.

### 4. Raw SQL method has a narrow and unsafe API boundary

`ExecuteSqlQuery(string sql)` accepts a caller-provided SQL string and executes `ExecuteScalar()` using `System.Data.SqlClient`. The interface provides no parameters collection or typed query contract. If untrusted values are concatenated into the string upstream, SQL injection is possible; this static method alone does not prove an exploitable call site. Trace all call sites and replace with parameterized APIs/typed queries. It is also SQL Server-specific and therefore not portable to MySQL/PostgreSQL.

Resource handling: connection is manually opened and closed without `using`/try-finally, so an exception between open and close can leave cleanup to eventual disposal/finalization. The connection and command should be disposed deterministically.

### 5. Lifecycle and transaction behavior

- Each repository instance creates its own `SIContext` in its constructor.
- `Save()` invokes `SaveChanges()`; the class does not expose a unit-of-work/transaction boundary spanning multiple repositories.
- `Dispose()` disposes the context, but the class does not guard against repeated use after disposal or show a finalizer (none is required merely because IDisposable exists).
- No built-in paging, cancellation, query timeout policy, audit, optimistic concurrency policy or soft-delete convention appears in this abstraction.

These observations describe this helper, not necessarily every persistence path in the application.

### 6. Project baseline

The project is a legacy non-SDK MSBuild class library targeting .NET Framework 4.5.1, references EF 6.2.0 and SQL Server provider assemblies, and depends on `SeekerGateway.DataAccess`. App.config mirrors the EF6 LocalDB/SQL Server provider setup. The two text notes reinforce that the generic repository was intended as optional rather than confirmed as universally used.

## Target architecture requirements

1. Use explicit application services/query handlers with tenant context required by construction; avoid a globally unrestricted generic `GetAll` in tenant-facing paths.
2. Enforce resource authorization and tenant ownership on every read/write/download, not only at UI/menu level.
3. Use narrow request DTOs and explicit updates; never let client input choose TenantId, platform role, credential fields or audit fields.
4. Eliminate string-concatenated SQL; use parameterized queries or EF/LINQ. Inventory all call sites before declaring injection exploitability.
5. Dispose commands/connections deterministically and define transaction boundaries for multi-entity operations.
6. Add pagination, cancellation, concurrency handling and audit according to endpoint requirements.
7. Verify call sites before deciding whether the legacy repository can be retired without behavior loss.

## Verification limits

No build, test, HTTP request, runtime trace, database connection or exploit attempt was performed. Static review does not prove this helper is used by all CRUD paths. Overall weighted audit baseline remains **44% complete / 56% remaining**.
