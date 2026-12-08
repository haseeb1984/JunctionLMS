#!/usr/bin/env python3
"""Regression tests for the targeted SPDX inventory validator."""
from __future__ import annotations

import copy
import json
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

VALIDATOR = Path(__file__).with_name("validate-spdx-inventories.py")


def valid_document() -> dict:
    return {
        "spdxVersion": "SPDX-2.3",
        "dataLicense": "CC0-1.0",
        "SPDXID": "SPDXRef-DOCUMENT",
        "name": "fixture",
        "documentNamespace": "https://example.invalid/spdx/fixture",
        "creationInfo": {"creators": ["Tool: fixture"], "created": "2026-12-08T00:00:00Z"},
        "packages": [{
            "name": "Example.Package",
            "SPDXID": "SPDXRef-Package-1",
            "versionInfo": "1.2.3",
            "downloadLocation": "NOASSERTION",
            "licenseConcluded": "NOASSERTION",
            "licenseDeclared": "NOASSERTION",
            "copyrightText": "NOASSERTION",
            "externalRefs": [{
                "referenceCategory": "PACKAGE-MANAGER",
                "referenceType": "purl",
                "referenceLocator": "pkg:nuget/Example.Package@1.2.3",
            }],
            "checksums": [{"algorithm": "SHA512", "checksumValue": "a" * 128}],
        }],
        "relationships": [{
            "spdxElementId": "SPDXRef-DOCUMENT",
            "relationshipType": "DESCRIBES",
            "relatedSpdxElement": "SPDXRef-Package-1",
        }],
    }


class ValidatorRegressionTests(unittest.TestCase):
    def run_validator(self, document: dict) -> subprocess.CompletedProcess[str]:
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "fixture.spdx.json"
            path.write_text(json.dumps(document), encoding="utf-8")
            return subprocess.run(
                [sys.executable, str(VALIDATOR), str(path)],
                capture_output=True, text=True, check=False,
            )

    def test_accepts_valid_inventory(self) -> None:
        result = self.run_validator(valid_document())
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertIn("SPDX_VALIDATION_ALL=PASS", result.stdout)

    def test_rejects_duplicate_package_identity(self) -> None:
        document = valid_document()
        duplicate = copy.deepcopy(document["packages"][0])
        duplicate["SPDXID"] = "SPDXRef-Package-2"
        document["packages"].append(duplicate)
        document["relationships"].append({
            "spdxElementId": "SPDXRef-DOCUMENT",
            "relationshipType": "DESCRIBES",
            "relatedSpdxElement": "SPDXRef-Package-2",
        })
        result = self.run_validator(document)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("duplicate package identity", result.stdout)

    def test_rejects_missing_nuget_purl(self) -> None:
        document = valid_document()
        document["packages"][0]["externalRefs"] = []
        result = self.run_validator(document)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("missing matching NuGet purl", result.stdout)

    def test_rejects_unknown_relationship_endpoint(self) -> None:
        document = valid_document()
        document["relationships"][0]["relatedSpdxElement"] = "SPDXRef-Missing"
        result = self.run_validator(document)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("unknown SPDXID", result.stdout)

    def test_rejects_malformed_sha512(self) -> None:
        document = valid_document()
        document["packages"][0]["checksums"][0]["checksumValue"] = "not-a-hash"
        result = self.run_validator(document)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("malformed SHA512", result.stdout)

    def test_rejects_asserted_license_before_review(self) -> None:
        document = valid_document()
        document["packages"][0]["licenseDeclared"] = "MIT"
        result = self.run_validator(document)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("license fields must remain NOASSERTION", result.stdout)


if __name__ == "__main__":
    unittest.main(verbosity=2)
