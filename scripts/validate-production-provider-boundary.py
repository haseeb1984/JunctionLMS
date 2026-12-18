#!/usr/bin/env python3
"""Fail the build if MySQL-provider implementation leaks into the production API."""
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
API = ROOT / "modern" / "api" / "JunctionLms.Api"
FORBIDDEN = {
    "Microting EF provider package": re.compile(r"Microting\\.EntityFrameworkCore\\.MySql", re.I),
    "Oracle EF provider package": re.compile(r"(?:MySql|Oracle)\\.EntityFrameworkCore", re.I),
    "Pomelo EF provider package": re.compile(r"Pomelo\\.EntityFrameworkCore\\.MySql", re.I),
    "MySqlConnector package/API": re.compile(r"MySqlConnector|MySqlConnection|MySqlCommand|MySqlDataReader", re.I),
    "provider-specific EF configuration": re.compile(r"\\bUseMySql\\s*\\(", re.I),
}

if not API.is_dir():
    raise SystemExit(f"Production API directory not found: {API}")

files = sorted(
    path for path in API.rglob("*")
    if path.is_file() and path.suffix.lower() in {".cs", ".csproj", ".props", ".targets"}
    and not {"bin", "obj"}.intersection(path.parts)
)
violations = []
for path in files:
    content = path.read_text(encoding="utf-8")
    for line_number, line in enumerate(content.splitlines(), start=1):
        for label, pattern in FORBIDDEN.items():
            if pattern.search(line):
                violations.append(f"{path.relative_to(ROOT)}:{line_number}: {label}")

if violations:
    print("Production persistence boundary validation FAILED:", file=sys.stderr)
    for violation in violations:
        print(f" - {violation}", file=sys.stderr)
    raise SystemExit(1)

print(
    "Production persistence boundary valid: "
    f"{len(files)} API source/project files scanned; "
    "provider-specific packages and APIs remain outside the production API."
)
