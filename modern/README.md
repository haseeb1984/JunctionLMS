# Junction LMS Modern Rebuild

This directory is a **new, isolated application scaffold**. The legacy ASP.NET MVC 5 solution remains untouched and is kept as the behavior/data reference.

## Stack
- API: ASP.NET Core on .NET 10 LTS
- Frontend: React + TypeScript + Vite
- Persistence target for the first vertical slice: SQL Server through EF Core (not wired yet)
- Database providers beyond SQL Server are explicitly out of scope until provider-specific migrations and integration tests exist.

## Layout
- `api/JunctionLms.Api` — API host and health/OpenAPI endpoints
- `web` — React + TypeScript frontend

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
This is a foundation scaffold, **not a complete LMS**. It does not yet implement authentication, tenant isolation, EF Core, migrations, student CRUD, or production hosting. No production database is accessed. The scaffold has not been built or tested in this environment.

## Engineering guardrails
- Keep production secrets outside the repository.
- Enforce authorization server-side; frontend route hiding is not security.
- Define the tenant-isolation model before adding tenant-owned data.
- Add real SQL Server integration tests before claiming persistence support.
- Never run schema changes against production without explicit approval and a tested backup/rollback plan.
