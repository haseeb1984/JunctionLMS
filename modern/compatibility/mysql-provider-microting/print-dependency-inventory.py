#!/usr/bin/env python3
"""Report the resolved NuGet dependency closure and declared license metadata.

Run after dotnet restore/run has generated obj/project.assets.json.
This reports package-declared metadata only; it is not a legal determination.
"""
from __future__ import annotations

import argparse
import json
import xml.etree.ElementTree as ET
from pathlib import Path

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument(
    "assets",
    nargs="?",
    type=Path,
    default=Path("modern/compatibility/mysql-provider-microting/obj/project.assets.json"),
    help="NuGet project.assets.json path",
)
parser.add_argument(
    "--fail-on-missing",
    action="store_true",
    help="exit non-zero if any resolved package has no explicit license metadata",
)
args = parser.parse_args()

assets_path = args.assets
if not assets_path.is_file():
    raise SystemExit(f"Assets file not found: {assets_path}")

assets = json.loads(assets_path.read_text(encoding="utf-8"))
package_folders = [Path(p) for p in assets.get("packageFolders", {})]
libraries = assets.get("libraries", {})
packages = sorted(
    (name, info)
    for name, info in libraries.items()
    if info.get("type") == "package"
)

print("PACKAGE_ID\tVERSION\tLICENSE_EXPRESSION_OR_VALUE\tLICENSE_URL\tREPOSITORY_URL")
missing = []
for package_key, _info in packages:
    package_id, version = package_key.rsplit("/", 1)
    nuspec = None
    for folder in package_folders:
        candidate = folder / package_id.lower() / version.lower() / f"{package_id.lower()}.nuspec"
        if candidate.is_file():
            nuspec = candidate
            break

    license_value = "NUSPEC_NOT_FOUND"
    license_url = ""
    repository_url = ""
    if nuspec:
        root = ET.parse(nuspec).getroot()
        metadata = next((node for node in root if node.tag.endswith("metadata")), None)
        if metadata is not None:
            for node in metadata:
                tag = node.tag.split("}")[-1]
                if tag == "license":
                    license_value = (node.text or "").strip() or "EMPTY_LICENSE_ELEMENT"
                    license_type = node.attrib.get("type", "")
                    if license_type:
                        license_value = f"{license_type}:{license_value}"
                elif tag == "licenseUrl":
                    license_url = (node.text or "").strip()
                elif tag == "repository":
                    repository_url = node.attrib.get("url", "")
    if license_value in ("NUSPEC_NOT_FOUND", "EMPTY_LICENSE_ELEMENT"):
        missing.append(package_key)
    print("\t".join((package_id, version, license_value, license_url, repository_url)))

print(f"TOTAL_RESOLVED_PACKAGES={len(packages)}")
print(f"PACKAGES_WITHOUT_EXPLICIT_LICENSE_METADATA={len(missing)}")
for item in missing:
    print(f"LICENSE_REVIEW_REQUIRED={item}")

if args.fail_on_missing and missing:
    raise SystemExit(
        f"License metadata gate failed: {len(missing)} of {len(packages)} "
        "resolved packages require manual review."
    )
if args.fail_on_missing:
    print("LICENSE_METADATA_GATE=PASS")
