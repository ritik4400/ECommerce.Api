// HealthChecks/DatabaseHealthCheck.cs
using ECommerce.Api.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ECommerce.Api.HealthChecks;

public class DatabaseHealthCheck(ApplicationDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken ct = default)
    {
        if (!await db.Database.CanConnectAsync(ct))
            return HealthCheckResult.Unhealthy("Cannot connect to the database.");

        var pending = (await db.Database.GetPendingMigrationsAsync(ct)).Count();

        return pending == 0
            ? HealthCheckResult.Healthy("Database is reachable and up to date.")
            : HealthCheckResult.Unhealthy($"{pending} migration(s) not applied.");
    }
}