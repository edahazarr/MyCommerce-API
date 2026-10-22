
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MyCommerce.API.Data;

namespace MyCommerce.API.HealthChecks;

public class PostgresHealthCheck : IHealthCheck
{
    private readonly AppDbContext _context;

    public PostgresHealthCheck(AppDbContext context)
    {
        _context = context;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var canConnect =
                await _context.Database.CanConnectAsync(cancellationToken);

            return canConnect
                ? HealthCheckResult.Healthy("PostgreSQL erişilebilir.")
                : HealthCheckResult.Unhealthy("PostgreSQL erişilemiyor.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "PostgreSQL bağlantı hatası.",
                ex);
        }
    }
}
