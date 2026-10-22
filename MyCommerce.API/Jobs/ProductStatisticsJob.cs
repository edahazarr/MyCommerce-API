using Microsoft.EntityFrameworkCore;
using MyCommerce.API.Data;

namespace MyCommerce.API.Jobs;

public class ProductStatisticsJob
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProductStatisticsJob> _logger;

    public ProductStatisticsJob(
        AppDbContext context,
        ILogger<ProductStatisticsJob> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        var totalProducts =
            await _context.Products.CountAsync();

        var totalStock =
            await _context.Products
                .SumAsync(p => (long)p.Stock);

        _logger.LogInformation(
            "Günlük ürün istatistikleri: {ProductCount} ürün, {TotalStock} toplam stok.",
            totalProducts,
            totalStock);
    }
}
