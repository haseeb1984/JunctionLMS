using Microsoft.EntityFrameworkCore;

namespace JunctionLms.MySqlMicrotingCompatibility;

public sealed class CompatibilityDbContext(DbContextOptions<CompatibilityDbContext> options)
    : DbContext(options)
{
    public DbSet<CompatibilityProbe> Probes => Set<CompatibilityProbe>();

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
