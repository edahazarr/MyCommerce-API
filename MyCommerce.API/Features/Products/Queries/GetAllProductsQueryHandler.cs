using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using MyCommerce.API.DTOs;
using MyCommerce.API.Services.Interfaces;

namespace MyCommerce.API.Features.Products.Queries;

public class GetAllProductsQueryHandler
    : IRequestHandler<GetAllProductsQuery, List<ProductResponseDto>>
{
    private const string CacheKey = "products:all";

    private readonly IProductService _productService;
    private readonly IDistributedCache _cache;

    public GetAllProductsQueryHandler(
        IProductService productService,
        IDistributedCache cache)
    {
        _productService = productService;
        _cache = cache;
    }

    public async Task<List<ProductResponseDto>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        var cachedData = await _cache.GetStringAsync( //Redis'te products:all anahtarına sahip kayıt var mı diye bakıyoruz.
            CacheKey,
            cancellationToken);

        if (cachedData != null)
        {     // JSON verisini ProductResponseDto listesine dönüştür.Cache kaydı varsa PostgreSQL sorgusu yapmadan ürünleri döndürüyoruz.Buna Cache Hit diyoruz.

            var products = JsonSerializer.Deserialize<
                List<ProductResponseDto>>(cachedData);

            if (products != null)
            {
                return products;
            }
        }

        var databaseProducts = await _productService.GetAllAsync(); //Ürün listesini PostgreSQL'den alıyoruz.Buna Cache Miss diyoruz.

        var serializedProducts =
            JsonSerializer.Serialize(databaseProducts);

        await _cache.SetStringAsync(
            CacheKey,
            serializedProducts,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromMinutes(5) //cache süremiz 5 dakika olacak. 5 dakika sonra cache kaydı silinecek ve bir sonraki sorguda PostgreSQL'den ürünler tekrar alınacak.
            }, 
            cancellationToken);

        return databaseProducts;
    }
}
