
using System.Net.Http.Json;
using MyCommerce.API.DTOs;
using MyCommerce.API.Services.Interfaces;

namespace MyCommerce.API.Services;

public class ProductIndexService : IProductIndexService
{
    private readonly HttpClient _httpClient;
    private readonly string _indexName;

    public ProductIndexService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _indexName =
            configuration["Elasticsearch:Index"]
            ?? "products";
    }

    public async Task IndexAsync(
        ProductResponseDto product,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PutAsJsonAsync(
            $"/{_indexName}/_doc/{product.Id}",
            product,
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}