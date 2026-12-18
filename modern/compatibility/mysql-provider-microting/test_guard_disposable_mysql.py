#!/usr/bin/env python3
from __future__ import annotations

import unittest

from guard_disposable_mysql import validate


class DisposableMySqlGuardTests(unittest.TestCase):
    def test_accepts_exact_loopback_disposable_target(self) -> None:
        validate(
            "Server=127.0.0.1;Port=3306;Database=junction_lms_microting_compat;"
            "User ID=junction_lms;Password=ci-only-secret;",
            "junction_lms_microting_compat",
        )

    def test_accepts_production_migration_database_only_when_exactly_selected(self) -> None:
        validate(
            "Server=127.0.0.1;Port=3306;Database=junction_lms_production_migration;"
            "User ID=junction_lms;Password=ci-only-secret;",
            "junction_lms_production_migration",
        )

    def test_rejects_remote_host(self) -> None:
        with self.assertRaisesRegex(ValueError, "loopback"):
            validate(
                "Server=db.example.com;Database=junction_lms_microting_compat;"
                "User ID=junction_lms;Password=secret;",
                "junction_lms_microting_compat",
            )

    def test_rejects_wrong_database(self) -> None:
        with self.assertRaisesRegex(ValueError, "exact disposable allowlist"):
            validate(
                "Server=127.0.0.1;Database=production;User ID=junction_lms;Password=secret;",
                "junction_lms_microting_compat",
            )

    def test_rejects_wrong_user(self) -> None:
        with self.assertRaisesRegex(ValueError, "dedicated CI"):
            validate(
                "Server=127.0.0.1;Database=junction_lms_microting_compat;"
                "User ID=root;Password=secret;",
                "junction_lms_microting_compat",
            )

    def test_rejects_missing_password(self) -> None:
        with self.assertRaisesRegex(ValueError, "password is missing"):
            validate(
                "Server=127.0.0.1;Database=junction_lms_microting_compat;"
                "User ID=junction_lms;",
                "junction_lms_microting_compat",
            )

    def test_rejects_duplicate_keys(self) -> None:
        with self.assertRaisesRegex(ValueError, "duplicate"):
            validate(
                "Server=127.0.0.1;Database=junction_lms_microting_compat;"
                "Database=production;User ID=junction_lms;Password=secret;",
                "junction_lms_microting_compat",
            )


if __name__ == "__main__":
    unittest.main(verbosity=2)
