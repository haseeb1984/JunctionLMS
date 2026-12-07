# Repository-Wide Inventory Snapshot — Junction LMS

**Branch:** `work/phase-1-discovery`  
**Tree SHA observed:** `3ccdffd580c43ce70f4fa7bc3acc1b3bb345adc8`  
**Method:** Git tree metadata inventory; this is not a content audit of every listed file.

## Purpose

Provide future agents a concrete map of the repository without requiring a fresh tree walk. Counts can change with commits; re-check the tree SHA before relying on them.

## Repository size and file types

Latest observed Git tree: **1,864 blob/file entries**. Of these, 219 are C# files, 65 are legacy MVC controller files, 380 are Razor views, 61 are EF6 mapping files, 61 are domain model files, and 4 are migration/configuration entries. The tree includes 821 files under `SeekerGateway/Content/`, much of it vendor libraries/static assets; these are not all first-party application logic and should not be audited line-by-line as if they were business code.

A filename-extension filter finds 1,468 potential source/config/markup files before excluding vendor/minified/sample content. This is a broad candidate count, **not** a claim that 1,468 first-party files require full content review.

| Extension / category | Count |
|---|---:|
| JavaScript `.js` | 578 |
| Razor `.cshtml` | 380 |
| C# `.cs` | 219 |
| PNG | 200 |
| CSS | 172 |
| Markdown `.md` | 77 |
| HTML | 55 |
| JPG | 24 |
| JSON | 15 |
| TXT | 16 |
| GIF | 16 |
| LESS | 13 |
| SCSS | 13 |
| Config files `.config` | 12 |
| Other extensions | Remaining files |

The extension counts above are from filename suffixes and can include generated/vendor assets. They do not indicate that each file has been read or behaviorally verified.

## Top-level source areas

| Path | File count |
|---|---:|
| `SeekerGateway/` | 1,627 |
| `SeekerGateway.DataAccess/` | 70 |
| `SeekerGateway.Models/` | 63 |
| `SeekerGateway.Repository/` | 8 |
| `modern/` | 82 |
| `packages/` | 3 |
| `.vs/` | 1 |

Notable subtrees:
- `SeekerGateway/Content/`: 1,122 files, largely static/vendor assets; do not spend the same audit effort on every binary asset as on executable source.
- `SeekerGateway/Views/`: 381 entries, including 380 Razor views plus the views configuration.
- `SeekerGateway/Controllers/`: 65 controller source files.
- `SeekerGateway.DataAccess/Maping/`: 61 EF mapping source files (legacy directory spelling is `Maping`).
- `SeekerGateway.Models/Models/`: 61 domain model source files.
- `SeekerGateway/Uploads/`: 13 tracked entries; determine whether these are dummy sample files, user data, executable content, or distributable assets before deciding how they map to the rebuild.
- `SeekerGateway/App_Start/`: 6 entries, including MVC/Web API route and startup configuration.
- `SeekerGateway.DataAccess/Migrations/`: 4 entries.

## Entry points and configuration files to trace

- `SeekerGateway.sln`
- `SeekerGateway/Global.asax.cs`
- `SeekerGateway/App_Start/RouteConfig.cs`
- `SeekerGateway/App_Start/WebApiConfig.cs`
- `SeekerGateway/Web.config`
- `SeekerGateway/Views/Web.config`
- `SeekerGateway.DataAccess/1 EF/SIContext.cs`
- `SeekerGateway.DataAccess/Migrations/201805071448126_initial.cs`
- `SeekerGateway.DataAccess/Migrations/201805071448126_initial.Designer.cs`
- `SeekerGateway.DataAccess/Migrations/Configuration.cs`
- `db script.sql`
- `SeekerGateway.Repository/Repository/BaseRepository.cs`
- `modern/api/JunctionLms.Api/Program.cs`
- `modern/api/JunctionLms.Api/JunctionLms.Api.csproj`
- `modern/web/package.json`
- `modern/web/src/App.tsx`

## Count discrepancies to reconcile

Some older documentation snapshots record **209 C# files** and other different tree totals. The latest metadata scan at tree SHA above counts **219 `.cs` files** across the repository. This likely reflects the scope/snapshot of the earlier scan, but that explanation is not assumed as proven. The audit should reconcile the full 219-file list into:
1. executable application source;
2. models and EF mapping;
3. migrations/generated source;
4. assembly/configuration/support source;
5. vendor/package or otherwise excluded source.

Likewise, some docs contain stale tree SHA values or inconsistent weighted percentages. Use `AUDIT_PROGRESS_AND_ACTION_MATRIX.md` as the canonical coverage ledger and keep percentages synchronized with evidence.

## Explicit audit scope correction (owner clarification)

The owner clarified to read **project code files only** and not spend time on Visual Studio state/cache or indiscriminate asset inventory. Exclude `.vs/`, IDE metadata, package binaries and generated/cache output from functional source coverage. `SeekerGateway/Content/` contains substantial bundled third-party libraries, examples, minified files and static assets; inspect relevant application-authored JS/CSS and dependency/license/security manifests, not every vendor language pack/icon. The `MicrosoftHelper.dll` is a compiled dependency whose internal source cannot be reviewed from this repository; document this as an evidence limitation rather than pretending to have audited its implementation.

## Audit-only status

This inventory does not mean all 1,859 files have been content-reviewed. Priority is executable behavior and trust boundaries: controllers, route/filter/bootstrap code, repository/helper methods, model/mapping/schema, Razor output encoding, JavaScript DOM rendering, uploads/downloads, configuration and dependencies. Binary/vendor assets should be assessed by risk and provenance, not falsely marked as functionally audited.
