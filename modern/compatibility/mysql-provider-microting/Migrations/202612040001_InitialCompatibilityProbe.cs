using JunctionLms.MySqlMicrotingCompatibility;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JunctionLms.MySqlMicrotingCompatibility.Migrations;

[DbContext(typeof(CompatibilityDbContext))]
[Migration("202612040001_InitialCompatibilityProbe")]
public sealed class InitialCompatibilityProbe : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "__JunctionLmsMicrotingCompatibilityProbe",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false),
                Revision = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK___JunctionLmsMicrotingCompatibilityProbe", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX___JunctionLmsMicrotingCompatibilityProbe_Name",
            table: "__JunctionLmsMicrotingCompatibilityProbe",
            column: "Name",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "__JunctionLmsMicrotingCompatibilityProbe");
    }
}
