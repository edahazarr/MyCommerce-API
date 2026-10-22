
using Microsoft.EntityFrameworkCore;
using MyCommerce.API.Data;
using MyCommerce.API.DTOs;
using MyCommerce.API.Services.Interfaces;

namespace MyCommerce.API.BackgroundServices;

public class ProductElasticIndexerBackgroundService
    : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ProductElasticIndexerBackgroundService> _logger;

    public ProductElasticIndexerBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<ProductElasticIndexerBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        await RunIndexingSafelyAsync(stoppingToken);

        using var timer = new PeriodicTimer(
            TimeSpan.FromMinutes(3)); //İndeksleme işleminin yaklaşık üç dakikalık periyotlarla tekrarlanmasına yardımcı olur.

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunIndexingSafelyAsync(stoppingToken);
        }
    }

    private async Task RunIndexingSafelyAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var indexService = scope.ServiceProvider
                .GetRequiredService<IProductIndexService>();

            var products = await db.Products
                .AsNoTracking()
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Stock = p.Stock
                })
                .ToListAsync(cancellationToken);

            foreach (var product in products)
            {
                await indexService.IndexAsync(
                    product,
                    cancellationToken);
            }

            _logger.LogInformation(
                "{Count} ürün Elasticsearch'e indekslendi.",
                products.Count);
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Uygulama kapanırken normal iptal.
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Elasticsearch indeksleme işlemi başarısız.");
        }
    }
}
