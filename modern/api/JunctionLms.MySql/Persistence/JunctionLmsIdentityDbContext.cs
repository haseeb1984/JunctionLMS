using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JunctionLms.Api.Persistence;

/// <summary>
/// Platform-wide account and credential store. Separate from tenant business
/// data so Identity migrations cannot alter school records or tenant tables.
/// </summary>
public sealed class JunctionLmsIdentityDbContext(
    DbContextOptions<JunctionLmsIdentityDbContext> options)
    : IdentityDbContext<IdentityUser, IdentityRole, string>(options)
{
}
