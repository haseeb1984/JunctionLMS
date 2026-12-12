using JunctionLms.MySqlMicrotingCompatibility;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JunctionLms.MySqlMicrotingCompatibility.Migrations;

[DbContext(typeof(CompatibilityDbContext))]
[Migration("202612130003_AddTenantScopedStudents")]
public sealed class AddTenantScopedStudents : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "char(36)", nullable: false),
                TenantId = table.Column<Guid>(type: "char(36)", nullable: false),
                AdmissionNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false),
                NormalizedAdmissionNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false),
                FirstName = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                LastName = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                GuardianName = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: true),
                GuardianPhone = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true),
                Status = table.Column<int>(type: "int", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                Revision = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", student => student.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Students_TenantId_NormalizedAdmissionNumber",
            table: "Students",
            columns: new[] { "TenantId", "NormalizedAdmissionNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Students_TenantId_LastName_FirstName",
            table: "Students",
            columns: new[] { "TenantId", "LastName", "FirstName" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
        => migrationBuilder.DropTable(name: "Students");
}
