using Microsoft.EntityFrameworkCore;

namespace JunctionLms.MySqlMicrotingCompatibility;

public sealed class CompatibilityDbContext(DbContextOptions<CompatibilityDbContext> options)
    : DbContext(options)
{
    public DbSet<CompatibilityProbe> Probes => Set<CompatibilityProbe>();
    public DbSet<StudentRecord> Students => Set<StudentRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompatibilityProbe>(entity =>
        {
            entity.ToTable("__JunctionLmsMicrotingCompatibilityProbe");
            entity.HasKey(probe => probe.Id);
            entity.Property(probe => probe.Name).HasMaxLength(128).IsRequired();
            entity.Property(probe => probe.Revision).IsConcurrencyToken();
            entity.Property(probe => probe.Amount).HasPrecision(12, 2);
            entity.Property(probe => probe.Status).HasConversion<string>().HasMaxLength(24);
            entity.Property(probe => probe.Notes).HasMaxLength(256);
            entity.HasIndex(probe => probe.Name).IsUnique();
        });

        modelBuilder.Entity<StudentRecord>(entity =>
        {
            entity.ToTable("Students");
            entity.HasKey(student => student.Id);
            entity.Property(student => student.AdmissionNumber).HasMaxLength(32).IsRequired();
            entity.Property(student => student.NormalizedAdmissionNumber).HasMaxLength(32).IsRequired();
            entity.Property(student => student.FirstName).HasMaxLength(80).IsRequired();
            entity.Property(student => student.LastName).HasMaxLength(80).IsRequired();
            entity.Property(student => student.DateOfBirth).HasColumnType("date");
            entity.Property(student => student.GuardianName).HasMaxLength(120);
            entity.Property(student => student.GuardianPhone).HasMaxLength(32);
            entity.Property(student => student.Status).HasConversion<int>();
            entity.Property(student => student.CreatedAtUtc).HasColumnType("datetime(6)");
            entity.Property(student => student.Revision).IsConcurrencyToken();
            entity.HasIndex(student => new { student.TenantId, student.NormalizedAdmissionNumber }).IsUnique();
            entity.HasIndex(student => new { student.TenantId, student.LastName, student.FirstName });
        });
    }
}

public sealed class CompatibilityProbe
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public int Revision { get; set; }
    public decimal Amount { get; set; }
    public DateTime OccurredAt { get; set; }
    public CompatibilityProbeStatus Status { get; set; }
    public string? Notes { get; set; }
}

public enum CompatibilityProbeStatus
{
    Pending,
    Ready
}
