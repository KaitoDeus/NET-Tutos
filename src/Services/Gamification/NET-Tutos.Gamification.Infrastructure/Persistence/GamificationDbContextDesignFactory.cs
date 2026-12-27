using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using NET_Tutos.Gamification.Infrastructure.Data;

namespace NET_Tutos.Gamification.Infrastructure.Persistence;

/// <summary>
/// Enables design-time EF Core migration generation targeting PostgreSQL without requiring a live server.
/// </summary>
public sealed class GamificationDbContextDesignFactory : IDesignTimeDbContextFactory<GamificationDbContext>
{
    public GamificationDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<GamificationDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=nettutos_gamification_db;Username=postgres;Password=postgres")
            .Options;

        return new GamificationDbContext(options);
    }
}
