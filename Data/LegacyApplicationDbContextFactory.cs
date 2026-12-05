using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace IMSystem.Web.Data;

public sealed class LegacyApplicationDbContextFactory : IDesignTimeDbContextFactory<LegacyApplicationDbContext>
{
    public LegacyApplicationDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<LegacyApplicationDbContextFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set ConnectionStrings:DefaultConnection in user secrets or the environment before running EF Core tools.");
        }

        var options = new DbContextOptionsBuilder<LegacyApplicationDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new LegacyApplicationDbContext(options);
    }
}
