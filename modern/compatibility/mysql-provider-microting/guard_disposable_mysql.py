#!/usr/bin/env python3
"""Fail-closed preflight for disposable MySQL compatibility jobs.

This checks only connection-string routing metadata. It never connects to MySQL
and never prints credentials or the full connection string.
"""
from __future__ import annotations

import argparse
import os
import sys


def parse_connection_string(raw: str) -> dict[str, str]:
    values: dict[str, str] = {}
    for part in raw.split(";"):
        if not part.strip():
            continue
        if "=" not in part:
            raise ValueError("malformed connection-string segment")
        key, value = part.split("=", 1)
        normalized = key.strip().lower().replace(" ", "")
        if normalized in values:
            raise ValueError("duplicate connection-string key")
        values[normalized] = value.strip()
    return values


def validate(raw: str, expected_database: str) -> None:
    if not raw:
        raise ValueError("MYSQL_CONNECTION_STRING is missing")
    values = parse_connection_string(raw)
    host = values.get("server") or values.get("host") or values.get("datasource")
    database = values.get("database") or values.get("initialcatalog")
    username = values.get("userid") or values.get("user") or values.get("uid")
    password = values.get("password") or values.get("pwd")

    if host not in {"127.0.0.1", "localhost", "::1"}:
        raise ValueError("database host is not an approved loopback address")
    if database != expected_database:
        raise ValueError("database name does not match the exact disposable allowlist")
    if username != "junction_lms":
        raise ValueError("database username is not the dedicated CI compatibility user")
    if not password:
        raise ValueError("database password is missing")
    if values.get("sslmode", "").lower() in {"none", "disabled", "false"}:
        raise ValueError("explicitly disabled TLS is not accepted by this preflight")


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--database", required=True, choices=[
        "junction_lms_compat",
        "junction_lms_microting_compat",
        "junction_lms_identity_compat",
        "junction_lms_production_migration",
    ])
    args = parser.parse_args()
    try:
        validate(os.environ.get("MYSQL_CONNECTION_STRING", ""), args.database)
    except ValueError as exc:
        print(f"DISPOSABLE_MYSQL_PREFLIGHT=BLOCKED ({exc})", file=sys.stderr)
        return 2
    print(f"DISPOSABLE_MYSQL_PREFLIGHT=PASS database={args.database} host=loopback")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
