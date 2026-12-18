using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Obscura.Web.Data;

public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // EF can build the PostgreSQL model offline. Connecting requires an explicit owner connection.
        var connection = Environment.GetEnvironmentVariable("OBSCURA_MIGRATION_CONNECTION");
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(connection).Options;
        return new ApplicationDbContext(options);
    }
}
