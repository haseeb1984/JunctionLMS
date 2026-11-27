using Microsoft.EntityFrameworkCore;

namespace JunctionLms.MySqlCompatibility;

public sealed class CompatibilityDbContext(DbContextOptions<CompatibilityDbContext> options)
    : DbContext(options)
{
    public DbSet<CompatibilityProbe> Probes => Set<CompatibilityProbe>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompatibilityProbe>(entity =>
        {
            entity.ToTable("__JunctionLmsCompatibilityProbe");
            entity.HasKey(probe => probe.Id);
            entity.Property(probe => probe.Name).HasMaxLength(128).IsRequired();
            entity.Property(probe => probe.Revision).IsConcurrencyToken();
            entity.HasIndex(probe => probe.Name).IsUnique();
        });
    }
}

public sealed class CompatibilityProbe
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public int Revision { get; set; }
}
