using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JunctionLms.IdentityMicrotingCompatibility;

public sealed class IdentityHarnessDbContext(DbContextOptions<IdentityHarnessDbContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
}
