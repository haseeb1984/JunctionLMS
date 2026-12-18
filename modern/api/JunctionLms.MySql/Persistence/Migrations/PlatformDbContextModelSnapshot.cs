using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace JunctionLms.Api.Persistence.Migrations;

[DbContext(typeof(PlatformDbContext))]
public sealed class PlatformDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity("JunctionLms.Api.Persistence.PersistedStudent", b =>
        {
            b.Property<Guid>("Id").HasColumnType("char(36)");
            b.Property<DateOnly>("DateOfBirth").HasColumnType("date");
            b.Property<string>("AdmissionNumber").IsRequired().HasMaxLength(32).HasColumnType("varchar(32)");
            b.Property<DateTime>("CreatedAtUtc").HasColumnType("datetime(6)");
            b.Property<string>("FirstName").IsRequired().HasMaxLength(80).HasColumnType("varchar(80)");
            b.Property<string>("GuardianName").HasMaxLength(120).HasColumnType("varchar(120)");
            b.Property<string>("GuardianPhone").HasMaxLength(32).HasColumnType("varchar(32)");
            b.Property<string>("LastName").IsRequired().HasMaxLength(80).HasColumnType("varchar(80)");
            b.Property<string>("NormalizedAdmissionNumber").IsRequired().HasMaxLength(32).HasColumnType("varchar(32)");
            b.Property<int>("Revision").IsConcurrencyToken().HasColumnType("int");
            b.Property<int>("Status").HasColumnType("int");
            b.Property<Guid>("TenantId").HasColumnType("char(36)");
            b.HasKey("Id");
            b.HasIndex("TenantId", "LastName", "FirstName");
            b.HasIndex("TenantId", "NormalizedAdmissionNumber").IsUnique();
            b.ToTable("Students");
        });
        modelBuilder.Entity("JunctionLms.Api.Persistence.TenantMembership", b =>
        {
            b.Property<Guid>("TenantId").HasColumnType("char(36)");
            b.Property<string>("UserId").IsRequired().HasMaxLength(450).HasColumnType("varchar(450)");
            b.Property<DateTime>("CreatedAtUtc").HasColumnType("datetime(6)");
            b.Property<bool>("IsActive").HasColumnType("tinyint(1)");
            b.HasKey("TenantId", "UserId");
            b.ToTable("TenantMemberships");
        });
        modelBuilder.Entity("JunctionLms.Api.Persistence.TenantModuleEntitlement", b =>
        {
            b.Property<Guid>("TenantId").HasColumnType("char(36)");
            b.Property<string>("ModuleKey").IsRequired().HasMaxLength(80).HasColumnType("varchar(80)");
            b.Property<bool>("IsEnabled").HasColumnType("tinyint(1)");
            b.Property<DateTime>("UpdatedAtUtc").HasColumnType("datetime(6)");
            b.HasKey("TenantId", "ModuleKey");
            b.ToTable("TenantModuleEntitlements");
        });
    }
}
