using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Obscura.Web.Data;

namespace Obscura.Web.Services;

public sealed class PostgreSqlHealthCheck(ApplicationDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(db.Database.GetConnectionString()))
        {
            return HealthCheckResult.Unhealthy("The local PostgreSQL connection is not configured.");
        }

        return await db.Database.CanConnectAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("The local PostgreSQL connection could not be opened.");
    }
}
