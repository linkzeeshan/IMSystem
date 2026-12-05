using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IMSystem.Web.Data;

public sealed class LegacyApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public LegacyApplicationDbContext(DbContextOptions<LegacyApplicationDbContext> options) : base(options)
    {
    }
}
