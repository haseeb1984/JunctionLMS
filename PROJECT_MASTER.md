# JunctionLMS — Project Master

## Purpose
JunctionLMS is a legacy school-management/LMS web application. This document is the entry point for technical discovery, documentation, security remediation, and modernization planning.

## Repository baseline
- Repository: [haseeb1984/JunctionLMS](https://github.com/haseeb1984/JunctionLMS)
- Observed default branch during audit: `main`
- Documentation work branch: `docs/baseline-audit`
- Solution: `SeekerGateway.sln`
- Main web project: `SeekerGateway`
- Supporting projects observed: `SeekerGateway.Models`, `SeekerGateway.DataAccess`, `SeekerGateway.Repository`
- Framework indicated by `SeekerGateway/Web.config`: ASP.NET targeting .NET Framework 4.5.1
- Data access: Entity Framework 6 (`SIContext : DbContext`), SQL Server
- Database artifacts include `db script.sql`
- License artifact: `License.txt`; branding restrictions must be reviewed before changing UI attribution.

## Documentation index
- [Architecture](ARCHITECTURE.md)
- [Database](DATABASE.md)
- [Features and workflows](FEATURES_AND_FLOWS.md)
- [Security and dependencies](SECURITY_AND_DEPENDENCIES.md)
- [Roadmap and requirements](ROADMAP_AND_REQUIREMENTS.md)
- [Agent guide](AGENT_GUIDE.md)

## Status (2026-10-24)
- [x] Repository access confirmed and baseline source files inspected.
- [x] Dedicated documentation branch created.
- [ ] Complete controller, view, model, mapping, package and SQL inventory.
- [ ] Reconcile EF mappings with SQL schema.
- [ ] Establish build/test baseline in a reproducible environment.
- [ ] Confirm licensing/white-label rights and target deployment environment.
- [ ] Agree modernization architecture and rollout strategy with product owner.
- [ ] Implement security fixes after safe configuration/rotation plan is agreed.

## Immediate high-priority risks
1. `SeekerGateway/Web.config` contains a committed SQL connection string with a privileged SQL login/password. The value is intentionally not reproduced here. Rotate the credential, inspect access/logs, and move secrets to deployment-managed configuration.
2. The same config sets `customErrors mode="Off"` and compilation debug mode to true. Production configuration must not expose detailed errors or run with debug enabled.
3. The project targets .NET Framework 4.5.1 and references legacy libraries. Treat this as a modernization and supportability risk; verify the full dependency inventory before choosing upgrade steps.
4. `License.txt` requires jApCode attribution on every UI screen in a specified position and restricts use/resale. Do not remove branding until the applicable license and written permissions are confirmed.

## Working rules
- Distinguish source inspection from runtime verification.
- Do not claim build, test, deployment, or database checks succeeded unless actually run.
- Never copy secrets into documentation, issues, commits, or chat.
- Preserve existing data and document backup, migration, validation, and rollback procedures.
- Avoid broad rewrites until workflows, authorization, and schema are understood.
- Any production security change must include an operational plan, not just a code edit.
