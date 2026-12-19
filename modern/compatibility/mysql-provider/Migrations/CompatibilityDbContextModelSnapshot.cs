using JunctionLms.MySqlCompatibility;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JunctionLms.MySqlCompatibility.Migrations;

[DbContext(typeof(CompatibilityDbContext))]
public sealed class CompatibilityDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.12")
            .HasAnnotation("Relational:MaxIdentifierLength", 64);

        modelBuilder.Entity("JunctionLms.MySqlCompatibility.CompatibilityProbe", entity =>
        {
            entity.Property<long>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("bigint");

            entity.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(128)
                .HasColumnType("varchar(128)");

            entity.Property<int>("Revision")
                .IsConcurrencyToken()
                .HasColumnType("int");

            entity.HasKey("Id");

            entity.HasIndex("Name")
                .IsUnique();

            entity.ToTable("__JunctionLmsCompatibilityProbe");
        });
    }
}
