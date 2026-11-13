# JunctionLMS / SeekerGateway — Roadmap

> Roadmap items are future improvements, not a declaration that current modules are incomplete.

## Documentation completion
- Complete source-level feature mapping for every module, including screens, controller actions, roles, reports and business rules.
- Add an entity/relationship overview from the actual Entity Framework models.
- Document installation, configuration, database setup and deployment.

## Quality and security
- Establish a reproducible Windows build using compatible Visual Studio/MSBuild tooling.
- Add automated tests around core student, attendance, examination and fee workflows.
- Audit controller authorization, anti-forgery validation, input validation and organization boundaries.
- Add operational logging and a documented backup/restore process.

## Modernization
- Inventory dependencies and framework constraints.
- Evaluate a staged move from .NET Framework 4.5.1 after compatibility assessment.
- Separate APIs/UI only where a measured product or maintenance need justifies the change.
