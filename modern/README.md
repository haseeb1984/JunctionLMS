# Junction LMS Modern Rebuild

This directory is a **new, isolated application scaffold**. The legacy ASP.NET MVC 5 solution remains untouched and is kept as the behavior/data reference.

## Stack
- API: ASP.NET Core on .NET 10 LTS
- Frontend: React + TypeScript + Vite
- Database architecture target: provider-based relational persistence supporting PostgreSQL, MySQL, and Microsoft SQL Server.
- File-storage architecture target: local filesystem, server/web-host filesystem, and Azure Blob Storage through one storage abstraction.

These are architecture targets, **not claims that provider integrations are already implemented or tested**. Each database provider needs its own EF Core provider package, provider-specific migrations, configuration validation, and integration tests. Each storage provider needs integration tests for upload, download, deletion, permissions, and failure handling.

## Layout
- `api/JunctionLms.Api` — API host and health/OpenAPI endpoints
- `web` — React + TypeScript frontend

## Database configuration plan
- PostgreSQL is the proposed first implementation for the modern rebuild.
- MySQL must be supported for customers using common Linux/shared-hosting or managed MySQL plans.
- Microsoft SQL Server must be supported for existing SQL Server deployments and legacy data migration.
- Configure the provider and connection string through environment-specific configuration/secrets; never commit credentials.
- Do not promise that a database provider is production-ready until migrations, CRUD behavior, concurrency, transaction behavior, and integration tests pass against that actual database engine.
- MongoDB is not in the initial relational-provider scope; reconsider it only if a concrete use case justifies a separate data model and adapter.

## File-storage configuration plan
Expose a storage provider setting with these modes:
1. **Local** — files on the same machine as a self-hosted/on-premises installation. Suitable for development and single-server installations.
2. **Server** — files on a configured directory/volume on the web/application host. This can suit conventional hosting, provided the host permits persistent writable storage and backups.
3. **Azure Blob** — files in an Azure Storage Blob container for cloud deployments.

Use a common storage interface so LMS features do not depend directly on a provider SDK. Store file metadata (owner/tenant, storage provider, object key, content type, size, checksum, timestamps) in the database; store file bytes in the configured storage backend. Avoid saving arbitrary physical paths or Azure credentials in user-controlled records. Validate file type/size, generate server-side object keys, enforce authorization and tenant isolation on every operation, and keep storage secrets in environment/secret configuration.

**Deployment caveat:** local/server filesystem storage is not automatically shared across multiple application instances and may be ephemeral on some hosting plans. For multi-instance or cloud deployments, use shared persistent storage or Azure Blob Storage. Configure backup/retention and malware scanning policies appropriate to the deployment.

## Prerequisites
- .NET 10 SDK
- Node.js LTS and npm

## Run locally
Terminal 1:
```sh
cd modern/api/JunctionLms.Api
dotnet restore
dotnet run
```

Terminal 2:
```sh
cd modern/web
npm install
npm run dev
```

The frontend expects the API base URL in `VITE_API_BASE_URL`; default local API URL is `http://localhost:5080`. Configure the API's actual URL via ASP.NET Core launch settings or environment variables. Do not put credentials in source control.

## Current status / limitations
This is a foundation scaffold, **not a complete LMS**. It does not yet implement authentication, tenant isolation, EF Core persistence, database-provider adapters/migrations, file-storage adapters, student CRUD, or production hosting. No production database or storage account is accessed. The scaffold has not been built or tested in this environment.

## Engineering guardrails
- Keep production secrets outside the repository.
- Enforce authorization server-side; frontend route hiding is not security.
- Define the tenant-isolation model before adding tenant-owned data.
- Add real integration tests against every database and storage provider before claiming support.
- Never run schema changes against production without explicit approval and a tested backup/rollback plan.
- Do not merge into `main` or deploy production without explicit approval.
