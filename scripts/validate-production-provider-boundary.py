#!/usr/bin/env python3
"""Fail the build if MySQL-provider implementation leaks into the production API."""
from pathlib import Path
import re
import sys

FORBIDDEN = {
    "Microting EF provider package": re.compile(r"Microting[.]EntityFrameworkCore[.]MySql", re.I),
    "Oracle EF provider package": re.compile(r"(?:MySql|Oracle)[.]EntityFrameworkCore", re.I),
    "Pomelo EF provider package": re.compile(r"Pomelo[.]EntityFrameworkCore[.]MySql", re.I),
    "MySqlConnector package/API": re.compile(r"MySqlConnector|MySqlConnection|MySqlCommand|MySqlDataReader", re.I),
    "provider-specific EF configuration": re.compile(r"UseMySql[ \t]*[(]", re.I),
}
SOURCE_SUFFIXES = {".cs", ".csproj", ".props", ".targets"}


def inspect_api(root: Path) -> tuple[int, list[str]]:
    """Return the scanned file count and any production-boundary violations."""
    api = root / "modern" / "api" / "JunctionLms.Api"
    if not api.is_dir():
        raise FileNotFoundError(f"Production API directory not found: {api}")

    files = sorted(
        path for path in api.rglob("*")
        if path.is_file()
        and path.suffix.lower() in SOURCE_SUFFIXES
        and not {"bin", "obj"}.intersection(path.parts)
    )
    violations = []
    for path in files:
        content = path.read_text(encoding="utf-8")
        for line_number, line in enumerate(content.splitlines(), start=1):
            for label, pattern in FORBIDDEN.items():
                if pattern.search(line):
                    violations.append(f"{path.relative_to(root)}:{line_number}: {label}")
    return len(files), violations


def main() -> int:
    root = Path(__file__).resolve().parents[1]
    try:
        scanned, violations = inspect_api(root)
    except FileNotFoundError as error:
        print(str(error), file=sys.stderr)
        return 2

    if violations:
        print("Production persistence boundary validation FAILED:", file=sys.stderr)
        for violation in violations:
            print(f" - {violation}", file=sys.stderr)
        return 1

    print(
        "Production persistence boundary valid: "
        f"{scanned} API source/project files scanned; "
        "provider-specific packages and APIs remain outside the production API."
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
