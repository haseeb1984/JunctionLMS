using JunctionLms.MySqlCompatibility;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JunctionLms.MySqlCompatibility.Migrations;

[DbContext(typeof(CompatibilityDbContext))]
[Migration("202611270001_InitialCompatibilityProbe")]
public sealed class InitialCompatibilityProbe : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "__JunctionLmsCompatibilityProbe",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySql.EntityFrameworkCore.Metadata.MySQLValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false),
                Revision = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK___JunctionLmsCompatibilityProbe", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX___JunctionLmsCompatibilityProbe_Name",
            table: "__JunctionLmsCompatibilityProbe",
            column: "Name",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "__JunctionLmsCompatibilityProbe");
    }
}
