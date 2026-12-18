using JunctionLms.Api.Students;
using Microsoft.EntityFrameworkCore;

namespace JunctionLms.Api.Persistence;

public sealed class PlatformDbContext(DbContextOptions<PlatformDbContext> options) : DbContext(options)
{
    public DbSet<PersistedStudent> Students => Set<PersistedStudent>();
    public DbSet<TenantMembership> TenantMemberships => Set<TenantMembership>();
    public DbSet<TenantModuleEntitlement> ModuleEntitlements => Set<TenantModuleEntitlement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PersistedStudent>(entity =>
        {
            entity.ToTable("Students");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AdmissionNumber).HasMaxLength(32).IsRequired();
            entity.Property(x => x.NormalizedAdmissionNumber).HasMaxLength(32).IsRequired();
            entity.Property(x => x.FirstName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.LastName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.DateOfBirth).HasColumnType("date");
            entity.Property(x => x.GuardianName).HasMaxLength(120);
            entity.Property(x => x.GuardianPhone).HasMaxLength(32);
            entity.Property(x => x.Status).HasConversion<int>();
            entity.Property(x => x.CreatedAtUtc).HasColumnType("datetime(6)");
            entity.Property(x => x.Revision).IsConcurrencyToken();
            entity.HasIndex(x => new { x.TenantId, x.NormalizedAdmissionNumber }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.LastName, x.FirstName });
        });

        modelBuilder.Entity<TenantMembership>(entity =>
        {
            entity.ToTable("TenantMemberships");
            entity.HasKey(x => new { x.TenantId, x.UserId });
            entity.Property(x => x.UserId).HasMaxLength(450);
            entity.Property(x => x.IsActive).IsRequired();
            entity.Property(x => x.CreatedAtUtc).HasColumnType("datetime(6)");
        });

        modelBuilder.Entity<TenantModuleEntitlement>(entity =>
        {
            entity.ToTable("TenantModuleEntitlements");
            entity.HasKey(x => new { x.TenantId, x.ModuleKey });
            entity.Property(x => x.ModuleKey).HasMaxLength(80);
            entity.Property(x => x.IsEnabled).IsRequired();
            entity.Property(x => x.UpdatedAtUtc).HasColumnType("datetime(6)");
        });
    }
}

public sealed class PersistedStudent
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public required string AdmissionNumber { get; set; }
    public required string NormalizedAdmissionNumber { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string? GuardianName { get; set; }
    public string? GuardianPhone { get; set; }
    public StudentStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public int Revision { get; set; }

    public Student ToDomain() => Student.Rehydrate(Id, TenantId, AdmissionNumber, FirstName, LastName,
        DateOfBirth, GuardianName, GuardianPhone, Status,
        new DateTimeOffset(DateTime.SpecifyKind(CreatedAtUtc, DateTimeKind.Utc)), Revision);

    public static PersistedStudent From(Student s) => new()
    {
        Id = s.Id, TenantId = s.TenantId, AdmissionNumber = s.AdmissionNumber,
        NormalizedAdmissionNumber = s.AdmissionNumber.Trim().ToUpperInvariant(),
        FirstName = s.FirstName, LastName = s.LastName, DateOfBirth = s.DateOfBirth,
        GuardianName = s.GuardianName, GuardianPhone = s.GuardianPhone, Status = s.Status,
        CreatedAtUtc = s.CreatedAtUtc.UtcDateTime, Revision = s.PersistenceRevision
    };
}

public sealed class TenantMembership
{
    public Guid TenantId { get; set; }
    public required string UserId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class TenantModuleEntitlement
{
    public Guid TenantId { get; set; }
    public required string ModuleKey { get; set; }
    public bool IsEnabled { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
