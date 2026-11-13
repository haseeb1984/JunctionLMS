# JunctionLMS / SeekerGateway

Enterprise education management application built with ASP.NET MVC and C#, backed by SQL Server and Entity Framework.

## Technology and dependencies
- Solution: `SeekerGateway.sln`.
- ASP.NET MVC / C# with separated Models, DataAccess and Repository layers.
- SQL Server and Entity Framework.
- The inspected solution targets .NET Framework 4.5.1 and uses legacy Visual Studio/MSBuild project formats.
- No Python `requirements.txt` applies to this .NET solution. Review project references and NuGet configuration for exact package dependencies.

## Core modules
- Student and teacher administration.
- Attendance and examinations.
- Fees/finance workflows.
- Library and hostel management.
- Administrative operations and repository/data-access separation.

## Architecture and flow
See [`docs/PROJECT_CONTEXT.md`](docs/PROJECT_CONTEXT.md) for the Mermaid architecture, request lifecycle, feature inventory, modernization roadmap and review register.


## Project documentation
- [Implemented feature register](docs/FEATURES.md)
- [Roadmap](docs/ROADMAP.md)
- [Gaps and verification register](docs/GAPS.md)
- [Architecture and project context](docs/PROJECT_CONTEXT.md)
- [Dependencies](docs/DEPENDENCIES.md)

## Development
Open `SeekerGateway.sln` using a Visual Studio/MSBuild environment compatible with the target framework. Confirm SQL Server version, connection configuration and required workloads before building or deploying.

## Roadmap
The project context records build reproducibility, automated tests, controller authorization review, database/deployment documentation and a staged modernization assessment. These are forward-looking improvements, not a claim that existing modules are broken.
