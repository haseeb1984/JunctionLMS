#!/usr/bin/env python3
"""Validate structural invariants of Junction LMS package-level SPDX 2.3 files."""
from __future__ import annotations

import argparse
import json
import re
from pathlib import Path
from urllib.parse import urlparse

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("documents", nargs="+", type=Path)
args = parser.parse_args()

errors: list[str] = []
for path in args.documents:
    if not path.is_file():
        errors.append(f"{path}: file does not exist")
        continue
    try:
        document = json.loads(path.read_text(encoding="utf-8"))
    except (OSError, UnicodeError, json.JSONDecodeError) as exc:
        errors.append(f"{path}: invalid JSON ({type(exc).__name__})")
        continue

    required_document = {
        "spdxVersion", "dataLicense", "SPDXID", "name", "documentNamespace",
        "creationInfo", "packages", "relationships",
    }
    missing = sorted(required_document - document.keys())
    if missing:
        errors.append(f"{path}: missing document fields: {', '.join(missing)}")
        continue
    if document["spdxVersion"] != "SPDX-2.3":
        errors.append(f"{path}: spdxVersion must be SPDX-2.3")
    if document["dataLicense"] != "CC0-1.0":
        errors.append(f"{path}: dataLicense must be CC0-1.0")
    if document["SPDXID"] != "SPDXRef-DOCUMENT":
        errors.append(f"{path}: document SPDXID must be SPDXRef-DOCUMENT")
    namespace = urlparse(document["documentNamespace"])
    if namespace.scheme != "https" or not namespace.netloc or not namespace.path:
        errors.append(f"{path}: documentNamespace must be an absolute HTTPS URI")

    packages = document["packages"]
    if not isinstance(packages, list) or not packages:
        errors.append(f"{path}: packages must be a non-empty array")
        continue
    ids: list[str] = []
    package_ids: set[str] = set()
    for index, package in enumerate(packages):
        prefix = f"{path}: package[{index}]"
        for field in ("name", "SPDXID", "versionInfo", "downloadLocation", "licenseConcluded", "licenseDeclared", "copyrightText", "externalRefs"):
            if field not in package:
                errors.append(f"{prefix}: missing {field}")
        spdx_id = package.get("SPDXID", "")
        if not re.fullmatch(r"SPDXRef-[A-Za-z0-9.-]+", spdx_id):
            errors.append(f"{prefix}: invalid SPDXID {spdx_id!r}")
        ids.append(spdx_id)
        identity = f"{package.get('name', '')}/{package.get('versionInfo', '')}"
        if identity in package_ids:
            errors.append(f"{prefix}: duplicate package identity {identity}")
        package_ids.add(identity)
        if package.get("licenseConcluded") != "NOASSERTION" or package.get("licenseDeclared") != "NOASSERTION":
            errors.append(f"{prefix}: license fields must remain NOASSERTION pending review")
        refs = package.get("externalRefs", [])
        if not any(ref.get("referenceCategory") == "PACKAGE-MANAGER" and
                   ref.get("referenceType") == "purl" and
                   ref.get("referenceLocator") == f"pkg:nuget/{package.get('name')}@{package.get('versionInfo')}"
                   for ref in refs if isinstance(ref, dict)):
            errors.append(f"{prefix}: missing matching NuGet purl")
        for checksum in package.get("checksums", []):
            if checksum.get("algorithm") == "SHA512" and not re.fullmatch(r"[0-9a-fA-F]{128}", checksum.get("checksumValue", "")):
                errors.append(f"{prefix}: malformed SHA512 checksum")

    if len(ids) != len(set(ids)):
        errors.append(f"{path}: duplicate package SPDX identifiers")
    expected = {"SPDXRef-DOCUMENT", *ids}
    seen_describes: set[str] = set()
    for index, relationship in enumerate(document["relationships"]):
        source = relationship.get("spdxElementId")
        target = relationship.get("relatedSpdxElement")
        if source not in expected or target not in expected:
            errors.append(f"{path}: relationship[{index}] references an unknown SPDXID")
        if source == "SPDXRef-DOCUMENT" and relationship.get("relationshipType") == "DESCRIBES":
            seen_describes.add(target)
    if seen_describes != set(ids):
        errors.append(f"{path}: DESCRIBES relationships do not match package SPDXIDs")

    print(f"SPDX_VALIDATION_FILE={path}")
    print(f"SPDX_VALIDATION_PACKAGE_COUNT={len(packages)}")
    if not any(error.startswith(f"{path}:") for error in errors):
        print("SPDX_VALIDATION=PASS")

if errors:
    for error in errors:
        print(f"ERROR: {error}")
    raise SystemExit(1)
print("SPDX_VALIDATION_ALL=PASS")
