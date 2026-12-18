# Junction LMS — Third-party dependency inventory note

- Updated: 2026-12-18
- Selected MySQL provider: `Microting.EntityFrameworkCore.MySql` 10.0.14
- Purpose: engineering and release-packaging reference
- Status: **INFORMATIONAL — NOT A DEVELOPMENT GATE**

Junction LMS is the product being developed and sold. .NET, ASP.NET Core, EF Core, React, TypeScript and the MySQL provider are development/runtime components; Junction LMS is not being sold as a Microsoft or framework product.

## Inventory evidence

The CI-generated NuGet SPDX artifact inspected on 2026-12-18 contained:

- 17 package records in the isolated Microting provider compatibility closure.
- 27 package records in the separate Identity + Microting compatibility/tooling closure.

All 17 provider records and all 27 Identity compatibility records preserve NuGet nuspec metadata declaring `MIT`. The SPDX `licenseDeclared` and `licenseConcluded` fields remain `NOASSERTION` because the generator does not convert nuspec metadata into SPDX legal conclusions.

Artifact evidence:
- ZIP SHA-256: `c4b4bdcb548ce7a4dc420c28931daf7c2f5945288ac3aaa722435c2b683d5d7d`
- Provider SPDX JSON SHA-256: `59e6629008d1fcf5c3e34d952d2c736167c744d62b22472e4d555fd33d119ae2`
- Identity compatibility SPDX JSON SHA-256: `c60d1da32ce4ff10878c9a3ed66d8a438531d59e253099fbcd5695cd9380f798`

## Practical handling

- Keep using the selected stack; no separate permission or paid framework licence has been identified as a development prerequisite in this project.
- Preserve applicable copyright and licence notices when redistributing third-party package components.
- Keep package versions pinned and rerun compatibility checks when upgrading.
- Treat the 27-package Identity tooling inventory separately from the provider runtime closure; do not assume every tooling package ships to customers.
- Rebuild the inventory from the actual publish output when preparing a distributable release, so the package list reflects what is actually shipped.

No external legal review, legal opinion, counsel sign-off or dependency approval is required for Phase 3 or continued software development. This note is an engineering inventory, not a claim that every future release has been packaged or tested.
