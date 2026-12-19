#!/usr/bin/env python3
"""Create a conservative SPDX 2.3 package-level SBOM from NuGet project.assets.json.

Unknown license conclusions are deliberately NOASSERTION. This is an inventory
artifact for legal review, not a legal determination or a source-code SBOM.
"""
from __future__ import annotations

import argparse
import base64
import datetime as dt
import hashlib
import json
import re
import uuid
import xml.etree.ElementTree as ET
from pathlib import Path

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("assets", type=Path, help="NuGet obj/project.assets.json")
parser.add_argument("output", type=Path, help="Output SPDX JSON path")
parser.add_argument("--project-name", required=True)
args = parser.parse_args()

if not args.assets.is_file():
    raise SystemExit(f"Assets file not found: {args.assets}")

assets = json.loads(args.assets.read_text(encoding="utf-8"))
package_folders = [Path(p) for p in assets.get("packageFolders", {})]
libraries = assets.get("libraries", {})
resolved = sorted(
    (key, value) for key, value in libraries.items()
    if value.get("type") == "package"
)
if not resolved:
    raise SystemExit("No resolved NuGet packages found in assets file")

def spdx_id(package_key: str) -> str:
    safe = re.sub(r"[^A-Za-z0-9.-]", "-", package_key)
    return "SPDXRef-Package-" + safe

packages = []
relationships = []
for package_key, info in resolved:
    package_id, version = package_key.rsplit("/", 1)
    package = {
        "name": package_id,
        "SPDXID": spdx_id(package_key),
        "versionInfo": version,
        "downloadLocation": "NOASSERTION",
        "filesAnalyzed": False,
        "licenseConcluded": "NOASSERTION",
        "licenseDeclared": "NOASSERTION",
        "copyrightText": "NOASSERTION",
        "licenseComments": (
            "Declared license metadata is intentionally not converted into an "
            "SPDX expression by this generator. Review the exact nuspec and "
            "license text independently."
        ),
        "externalRefs": [{
            "referenceCategory": "PACKAGE-MANAGER",
            "referenceType": "purl",
            "referenceLocator": f"pkg:nuget/{package_id}@{version}",
        }],
    }

    package_hash = info.get("sha512")
    if package_hash:
        try:
            digest = base64.b64decode(package_hash, validate=True).hex()
            if len(digest) == 128:
                package["checksums"] = [{"algorithm": "SHA512", "checksumValue": digest}]
        except (ValueError, TypeError):
            pass

    nuspec = None
    for folder in package_folders:
        candidate = folder / package_id.lower() / version.lower() / f"{package_id.lower()}.nuspec"
        if candidate.is_file():
            nuspec = candidate
            break
    declared_metadata = "NUSPEC_NOT_FOUND"
    if nuspec:
        root = ET.parse(nuspec).getroot()
        metadata = next((node for node in root if node.tag.endswith("metadata")), None)
        if metadata is not None:
            for node in metadata:
                if node.tag.split("}")[-1] == "license":
                    raw = (node.text or "").strip()
                    kind = node.attrib.get("type", "")
                    declared_metadata = f"{kind}:{raw}" if kind else raw
                    break
    package["licenseComments"] += f" Raw nuspec license metadata: {declared_metadata!r}."
    packages.append(package)
    relationships.append({
        "spdxElementId": "SPDXRef-DOCUMENT",
        "relationshipType": "DESCRIBES",
        "relatedSpdxElement": package["SPDXID"],
    })

document = {
    "spdxVersion": "SPDX-2.3",
    "dataLicense": "CC0-1.0",
    "SPDXID": "SPDXRef-DOCUMENT",
    "name": args.project_name,
    "documentNamespace": f"https://junctionlms.invalid/spdx/{uuid.uuid4()}",
    "creationInfo": {
        "creators": ["Tool: junctionlms-nuget-assets-spdx/1.0"],
        "created": dt.datetime.now(dt.timezone.utc).replace(microsecond=0).isoformat().replace("+00:00", "Z"),
        "comment": (
            "Generated from NuGet project.assets.json. Package-level dependency "
            "inventory only. License conclusions, source provenance, notices, "
            "bundled files and legal compatibility require independent review."
        ),
    },
    "packages": packages,
    "relationships": relationships,
}
args.output.parent.mkdir(parents=True, exist_ok=True)
args.output.write_text(json.dumps(document, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
print(f"SPDX_SBOM={args.output}")
print(f"SPDX_PACKAGE_COUNT={len(packages)}")
print("SPDX_LICENSE_CONCLUSIONS=NOASSERTION")
