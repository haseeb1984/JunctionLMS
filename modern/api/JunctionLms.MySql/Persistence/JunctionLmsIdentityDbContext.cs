using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JunctionLms.Api.Persistence;

/// <summary>
/// Platform-wide account and credential store, isolated from tenant business data.
/// </summary>
public sealed class JunctionLmsIdentityDbContext(
    DbContextOptions<JunctionLmsIdentityDbContext> options)
    : IdentityDbContext<IdentityUser, IdentityRole, string>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<IdentityUser>()
            .HasIndex(user => user.NormalizedEmail)
            .IsUnique();
    }
}
