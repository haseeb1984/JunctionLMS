# Phase 3 — Preliminary provider licence and dependency due diligence

- Review date: 2026-12-18
- Reviewed branch evidence commit: `45ea4fcd95eff7f0b1722e0bcd288e746ad5aa6b`
- Current branch HEAD when this report was prepared: `b0c869e1a0cd9a06bbae47b8ae72ba4cfaae6f9c`
- Provider: `Microting.EntityFrameworkCore.MySql` 10.0.14
- Scope: package-level NuGet dependency inventory and public package licence metadata
- Status: **PRELIMINARY TECHNICAL LICENCE REVIEW — NOT A FORMAL LEGAL OPINION**

## 1. Executive result

The exact SPDX artifact attached to CI run `50287450322` was downloaded and parsed. Its archive SHA-256 is:

`c4b4bdcb548ce7a4dc420c28931daf7c2f5945288ac3aaa722435c2b683d5d7d`

The provider inventory contains **17 package records**, not 15 as previously stated in the December 8 risk-decision note. The extracted SPDX JSON SHA-256 is:

`59e6629008d1fcf5c3e34d952d2c736167c744d62b22472e4d555fd33d119ae2`

The separate Identity + Microting compatibility inventory contains 27 package records; its extracted SPDX JSON SHA-256 is:

`c60d1da32ce4ff10878c9a3ed66d8a438531d59e253099fbcd5695cd9380f798`

**Finding:** all 17 provider-closure records and all 27 Identity-compatibility records preserve NuGet nuspec metadata declaring the license expression `MIT`. No GPL/AGPL or other obvious reciprocal licence is indicated by the inspected nuspec metadata. The published NuGet listings independently identify Microting 10.0.14 and MySqlConnector 2.6.2 as MIT. This is a positive preliminary result; it is not proof that every file shipped in every package is covered by that single expression, nor a legal compatibility opinion for all distribution models.

The SPDX generator deliberately leaves `licenseDeclared`, `licenseConcluded` and copyright as `NOASSERTION`. Therefore these files must not be represented as SPDX-concluded legal determinations.

## 2. Exact provider dependency closure

All versions below are from the downloaded provider SPDX inventory, not inferred from current package versions.

| Package | Version | NuGet nuspec licence metadata |
|---|---:|---|
| Microsoft.AspNetCore.OpenApi | 10.0.15 | MIT |
| Microsoft.EntityFrameworkCore.Abstractions | 10.0.14 | MIT |
| Microsoft.EntityFrameworkCore.Analyzers | 10.0.14 | MIT |
| Microsoft.EntityFrameworkCore.Relational | 10.0.14 | MIT |
| Microsoft.EntityFrameworkCore | 10.0.14 | MIT |
| Microsoft.Extensions.Caching.Abstractions | 10.0.14 | MIT |
| Microsoft.Extensions.Caching.Memory | 10.0.14 | MIT |
| Microsoft.Extensions.Configuration.Abstractions | 10.0.14 | MIT |
| Microsoft.Extensions.DependencyInjection.Abstractions | 10.0.14 | MIT |
| Microsoft.Extensions.DependencyInjection | 10.0.14 | MIT |
| Microsoft.Extensions.Logging.Abstractions | 10.0.14 | MIT |
| Microsoft.Extensions.Logging | 10.0.14 | MIT |
| Microsoft.Extensions.Options | 10.0.14 | MIT |
| Microsoft.Extensions.Primitives | 10.0.14 | MIT |
| Microsoft.OpenApi | 2.13.0 | MIT |
| Microting.EntityFrameworkCore.MySql | 10.0.14 | MIT |
| MySqlConnector | 2.6.2 | MIT |

The package-level SHA-512 values are present in the original SPDX JSON for each package. The immutable workflow artifact and extracted-file hashes above identify the reviewed evidence. Retain the original ZIP and both JSON files with the release candidate.

## 3. Separate Identity compatibility inventory

The second inventory contains 27 packages and is a separate compatibility/design-time closure, not an additional 27 packages to add to the provider runtime count. It includes EF Core Design, Roslyn, MSBuild, T4 templating and MEF composition packages used by the isolated Identity migration tooling.

Every record in that second inventory also carries raw nuspec metadata `expression:MIT`. The exact package list is:

- Humanizer.Core 2.14.1
- Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.16
- Microsoft.Build.Framework 18.0.2
- Microsoft.CodeAnalysis.Analyzers 3.11.0
- Microsoft.CodeAnalysis.CSharp.Workspaces 5.0.0
- Microsoft.CodeAnalysis.CSharp 5.0.0
- Microsoft.CodeAnalysis.Common 5.0.0
- Microsoft.CodeAnalysis.Workspaces.Common 5.0.0
- Microsoft.CodeAnalysis.Workspaces.MSBuild 5.0.0
- Microsoft.EntityFrameworkCore.Abstractions 10.0.16
- Microsoft.EntityFrameworkCore.Analyzers 10.0.16
- Microsoft.EntityFrameworkCore.Design 10.0.16
- Microsoft.EntityFrameworkCore.Relational 10.0.16
- Microsoft.EntityFrameworkCore 10.0.16
- Microsoft.Extensions.DependencyModel 10.0.16
- Microsoft.VisualStudio.SolutionPersistence 1.0.52
- Microting.EntityFrameworkCore.MySql 10.0.14
- Mono.TextTemplating 3.0.0
- MySqlConnector 2.6.2
- Newtonsoft.Json 13.0.4
- System.CodeDom 6.0.0
- System.Composition.AttributedModel 9.0.0
- System.Composition.Convention 9.0.0
- System.Composition.Hosting 9.0.0
- System.Composition.Runtime 9.0.0
- System.Composition.TypedParts 9.0.0
- System.Composition 9.0.0

Do not treat this tooling inventory as proof that every listed package is shipped in the production application. Confirm publish output and runtime dependency closure separately before any distribution.

## 4. Public package evidence inspected

- NuGet Gallery for Microting 10.0.14 describes it as an EF Core provider built on MySqlConnector, declares MIT, and contains an explicit disclaimer that the fast-moving version follows the .NET release cycle and is not intended to implement new features. This is a material maintenance/support risk, not a licence incompatibility by itself.
- NuGet Gallery for MySqlConnector 2.6.2 declares MIT.
- NuGet Gallery for Humanizer.Core 2.14.1 declares MIT.
- NuGet Gallery for Microsoft.CodeAnalysis.CSharp 5.0.0 declares MIT.
- NuGet Gallery for Newtonsoft.Json 13.0.4 declares MIT.
- NuGet Gallery for Mono.TextTemplating 3.0.0 declares MIT.
- NuGet Gallery for System.Composition.Runtime 9.0.0 declares MIT.

These public listings corroborate selected packages. The complete package-level declaration list comes from the nuspec metadata preserved in the downloaded CI SPDX artifact. Public metadata is not a substitute for reading the exact nupkg contents and included license/notice files.

## 5. Preliminary licence risk assessment

| Question | Current finding | Disposition |
|---|---|---|
| Any obvious GPL/AGPL/copyleft package in resolved provider closure? | None indicated by 17 nuspec license expressions; all declare MIT | No obvious blocker found; still verify package contents |
| Provider package licence | MIT in nuspec and public NuGet listing | Preliminary low licence risk |
| MySqlConnector licence | MIT in nuspec and public NuGet listing | Preliminary low licence risk |
| Microsoft/EF Core dependencies | All resolved provider records declare MIT | Preliminary low licence risk |
| Identity design-time/tooling closure | All 27 records declare MIT | Separate closure; verify whether shipped |
| Third-party notices and bundled files | Not inspected inside every nupkg | OPEN |
| Exact MIT text and copyright attribution | Not archived/compared for all 44 package records | OPEN |
| SaaS use | MIT generally permits use without source publication solely because the software is operated as a service; confirm exact facts and other contractual terms | No apparent MIT copyleft trigger; counsel confirmation still required |
| On-premise / binary redistribution | MIT requires preservation of copyright and permission notices in copies/substantial portions | Prepare and ship required notices; exact package notice review remains OPEN |
| Modified provider/fork | MIT permits modification subject to retaining notices and licence terms | No obvious licence prohibition; trademark, provenance and other package terms remain to be checked |
| Patent / trademark / warranties | Not fully assessed package-by-package | Counsel review required |

This is a preliminary risk classification, not a conclusion that distribution is legally cleared.

## 6. Required packaging and notice controls

Before distributing a binary, container, installer or on-premise package:

1. Download and retain the exact `.nupkg` files matching the package SHA-512 checksums in the reviewed inventory.
2. Extract each package and inspect its `.nuspec`, `LICENSE`, `NOTICE`, readme and bundled third-party directories/files.
3. Record package copyright holders and exact licence texts; do not replace notices with a generic “all MIT” statement.
4. Generate a third-party notices file that preserves each applicable copyright and permission notice.
5. Verify the notices file is included in every distribution form (container, archive, installer and customer-delivered package).
6. Rebuild the inventory from the exact release/publish output and distinguish runtime packages from build/design-time-only packages.
7. Re-run the review whenever package versions or the resolved dependency graph change.

## 7. Technical metadata defect found

The December 8 risk record says the provider SPDX inventory had 15 package records. The current downloadable artifact has 17 provider package records. Update the historical statement to explain that the earlier count was superseded by the current 17-record artifact. Do not silently overwrite the earlier evidence record.

The current generator emits `NOASSERTION` for SPDX license fields and preserves raw nuspec license metadata in `licenseComments`. This is conservative and avoids fabricating a concluded licence. It is not a substitute for a validator that checks actual package contents and notices.

## 8. Provider maintenance / operational risk — separate from licensing

The package's published disclaimer explicitly limits feature-development expectations. NuGet itself states it does not provide support for the package; support is through maintainers/upstream channels. No contractual response-time commitment has been evidenced in the repository or package metadata.

Recommended control:
- Keep the provider isolated behind the persistence boundary (already enforced by CI).
- Pin the exact provider and MySqlConnector versions.
- Subscribe to package/upstream security advisories and review them at least weekly.
- Require internal compatibility CI, package signature verification and dependency inventory refresh for every update.
- Define internal critical/high response targets and an owner/backup rota.
- Maintain a funded fork/replacement plan and rehearse it on disposable MySQL only.

No maintainer SLA should be assumed. The above internal controls require named owners and operational approval before they can be considered active.

## 9. Remaining gates after this review

This review narrows the legal work but does not close Phase 3. Remaining evidence:

- Exact nupkg extraction and inspection of included license/notice files for all resolved packages.
- Final release-specific runtime-vs-tooling dependency closure and notices bundle.
- Written legal confirmation for Junction LMS's actual SaaS and on-premise distribution models.
- Named dependency/security owner and backup.
- Approved vulnerability monitoring and response targets, with verified alert routing.
- Named, funded provider-exit contingency owner.
- Provider-exit rehearsal stages A–E with independent review.
- Explicit residual-risk acceptance and review date.
- Hosting-profile verification, including database connectivity, TLS/proxy, storage and backup/restore.

**Phase decision: Phase 3 remains IN PROGRESS.** The package metadata review found no obvious licence incompatibility in the resolved package closures, but it does not provide formal legal clearance, operational ownership, support guarantees, or production approval. Do not integrate production persistence or deploy on the strength of this report alone.
