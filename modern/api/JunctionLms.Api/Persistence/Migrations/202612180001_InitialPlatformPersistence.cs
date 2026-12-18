using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JunctionLms.Api.Persistence.Migrations;

[DbContext(typeof(PlatformDbContext))]
[Migration("202612180001_InitialPlatformPersistence")]
public sealed class InitialPlatformPersistence : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable("Students", table => new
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
        }, constraints: table => table.PrimaryKey("PK_Students", x => x.Id));
        migrationBuilder.CreateIndex("IX_Students_TenantId_NormalizedAdmissionNumber", "Students",
            new[] { "TenantId", "NormalizedAdmissionNumber" }, unique: true);
        migrationBuilder.CreateIndex("IX_Students_TenantId_LastName_FirstName", "Students",
            new[] { "TenantId", "LastName", "FirstName" });

        migrationBuilder.CreateTable("TenantMemberships", table => new
        {
            TenantId = table.Column<Guid>(type: "char(36)", nullable: false),
            UserId = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: false),
            IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
            CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_TenantMemberships", x => new { x.TenantId, x.UserId }));

        migrationBuilder.CreateTable("TenantModuleEntitlements", table => new
        {
            TenantId = table.Column<Guid>(type: "char(36)", nullable: false),
            ModuleKey = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
            IsEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
            UpdatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_TenantModuleEntitlements", x => new { x.TenantId, x.ModuleKey }));
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("TenantModuleEntitlements");
        migrationBuilder.DropTable("TenantMemberships");
        migrationBuilder.DropTable("Students");
    }
}
