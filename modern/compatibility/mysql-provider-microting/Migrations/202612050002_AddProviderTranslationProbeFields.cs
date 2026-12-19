using JunctionLms.MySqlMicrotingCompatibility;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JunctionLms.MySqlMicrotingCompatibility.Migrations;

[DbContext(typeof(CompatibilityDbContext))]
[Migration("202612050002_AddProviderTranslationProbeFields")]
public sealed class AddProviderTranslationProbeFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "Amount",
            table: "__JunctionLmsMicrotingCompatibilityProbe",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.AddColumn<DateTime>(
            name: "OccurredAt",
            table: "__JunctionLmsMicrotingCompatibilityProbe",
            type: "datetime(6)",
            nullable: false,
            defaultValue: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<string>(
            name: "Status",
            table: "__JunctionLmsMicrotingCompatibilityProbe",
            type: "varchar(24)",
            maxLength: 24,
            nullable: false,
            defaultValue: "Pending");

        migrationBuilder.AddColumn<string>(
            name: "Notes",
            table: "__JunctionLmsMicrotingCompatibilityProbe",
            type: "varchar(256)",
            maxLength: 256,
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Amount", table: "__JunctionLmsMicrotingCompatibilityProbe");
        migrationBuilder.DropColumn(name: "OccurredAt", table: "__JunctionLmsMicrotingCompatibilityProbe");
        migrationBuilder.DropColumn(name: "Status", table: "__JunctionLmsMicrotingCompatibilityProbe");
        migrationBuilder.DropColumn(name: "Notes", table: "__JunctionLmsMicrotingCompatibilityProbe");
    }
}
