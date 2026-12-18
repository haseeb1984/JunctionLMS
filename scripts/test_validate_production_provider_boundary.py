"""Regression tests for the production persistence provider boundary."""
import importlib.util
from pathlib import Path
import tempfile
import unittest

SCRIPT = Path(__file__).with_name("validate-production-provider-boundary.py")
SPEC = importlib.util.spec_from_file_location("provider_boundary", SCRIPT)
MODULE = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(MODULE)


class ProviderBoundaryTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.root = Path(self.temp.name)
        self.api = self.root / "modern" / "api" / "JunctionLms.Api"
        self.api.mkdir(parents=True)

    def tearDown(self):
        self.temp.cleanup()

    def write(self, relative_path, content):
        path = self.api / relative_path
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(content, encoding="utf-8")
        return path

    def test_clean_provider_neutral_api_passes(self):
        self.write("Program.cs", "builder.Services.AddAuthorization();\n")
        count, violations = MODULE.inspect_api(self.root)
        self.assertEqual(count, 1)
        self.assertEqual(violations, [])

    def test_microting_package_reference_is_rejected(self):
        self.write("JunctionLms.Api.csproj",
                   '<PackageReference Include="Microting.EntityFrameworkCore.MySql" Version="10.0.14" />')
        _, violations = MODULE.inspect_api(self.root)
        self.assertEqual(len(violations), 1)
        self.assertIn("Microting EF provider package", violations[0])

    def test_provider_specific_connection_api_is_rejected(self):
        self.write("Persistence/Connection.cs", "var connection = new MySqlConnection(value);")
        _, violations = MODULE.inspect_api(self.root)
        self.assertEqual(len(violations), 1)
        self.assertIn("MySqlConnector package/API", violations[0])

    def test_provider_specific_ef_configuration_is_rejected(self):
        self.write("Persistence/Registration.cs", "options.UseMySql(connectionString);")
        _, violations = MODULE.inspect_api(self.root)
        self.assertEqual(len(violations), 1)
        self.assertIn("provider-specific EF configuration", violations[0])

    def test_build_outputs_are_excluded(self):
        self.write("bin/Release/generated.cs", "new MySqlConnection(value);")
        self.write("obj/generated.cs", "options.UseMySql(value);")
        count, violations = MODULE.inspect_api(self.root)
        self.assertEqual(count, 0)
        self.assertEqual(violations, [])

    def test_missing_api_directory_is_a_hard_error(self):
        with self.assertRaises(FileNotFoundError):
            MODULE.inspect_api(self.root / "missing")


if __name__ == "__main__":
    unittest.main()
