# Agent Guide — JunctionLMS

## First read
1. `PROJECT_MASTER.md`
2. `ARCHITECTURE.md`
3. `DATABASE.md`
4. `FEATURES_AND_FLOWS.md`
5. `SECURITY_AND_DEPENDENCIES.md`
6. `ROADMAP_AND_REQUIREMENTS.md`

## Repository facts currently observed
- Solution: `SeekerGateway.sln`
- Legacy ASP.NET MVC / .NET Framework web application
- Web configuration: `SeekerGateway/Web.config`
- EF context: `SeekerGateway.DataAccess/1 EF/SIContext.cs`
- SQL schema artifact: `db script.sql`
- License: `License.txt`

## Safe-work rules
- Inspect the current branch and working tree before changes.
- Keep documentation-only work separate from product code changes.
- Do not work directly on `main` unless explicitly agreed.
- Never echo or commit secrets. If a secret is found, record only file/path and remediation steps.
- Do not remove license notices, copyright notices or third-party attributions without verified rights.
- Do not assume a controller name proves a feature works.
- Do not assume SQL script equals production schema.
- Do not make schema or data changes against production.
- Do not claim build/test/runtime verification without actual results.
- Make small, reviewable commits and describe intent, risks and validation.

## Required workflow for a code change
1. State the problem and source evidence.
2. Identify affected controllers, models, mappings, views, data and integrations.
3. Define expected behavior and acceptance criteria.
4. Add or update tests where feasible.
5. Implement the smallest safe change.
6. Run available tests/build/static checks; report exact commands and results.
7. Review authorization, data privacy, error handling and backward compatibility.
8. Update relevant documentation.
9. Summarize changed files, known risks, unverified behavior and rollback approach.

## Reporting format
For each work item, report:
- Status: Completed / In progress / Blocked / Not yet verified
- Evidence: files, tests, outputs or links
- Changes made
- Risks and decisions needed
- Next action

## Never
- Invent configuration values, test results, migrations or deployment outcomes.
- Paste production student/staff data into chat or docs.
- perform broad refactors without a migration and regression plan.
- expose a credential again merely because it is present in source history.
