
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MyCommerce.API.HealthChecks;

public class ElasticsearchHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public ElasticsearchHealthCheck(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var url = _configuration["Elasticsearch:Url"];

            if (string.IsNullOrWhiteSpace(url))
            {
                return HealthCheckResult.Unhealthy(
                    "Elasticsearch URL tanımlanmamış.");
            }

            var client = _httpClientFactory.CreateClient();

            client.Timeout = TimeSpan.FromSeconds(3);

            using var response = await client.GetAsync(
                $"{url.TrimEnd('/')}/_cluster/health",
                cancellationToken);

            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy(
                    "Elasticsearch erişilebilir.")
                : HealthCheckResult.Unhealthy(
                    "Elasticsearch sağlık isteği başarısız.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "Elasticsearch bağlantı hatası.",
                ex);
        }
    }
}
