
using System.Net.Http.Json;
using System.Text.Json;
using MyCommerce.API.DTOs;
using MyCommerce.API.Services.Interfaces;

namespace MyCommerce.API.Services;

public class ProductSearchService : IProductSearchService
{
    private readonly HttpClient _client;
    private readonly string _index;

    public ProductSearchService(
        HttpClient client,
        IConfiguration configuration)
    {
        _client = client;
        _index = configuration["Elasticsearch:Index"]
            ?? "products";
    }

    public async Task<ProductSearchResultDto> SearchAsync(
        string? query,
        decimal? minPrice,
        decimal? maxPrice,
        int? minStock,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var filters = new List<object>();

        if (minPrice.HasValue || maxPrice.HasValue)
        {
            var range = new Dictionary<string, object>();

            if (minPrice.HasValue)
                range["gte"] = minPrice.Value;

            if (maxPrice.HasValue)
                range["lte"] = maxPrice.Value;

            filters.Add(new
            {
                range = new
                {
                    price = range
                }
            });
        }

        if (minStock.HasValue)
        {
            filters.Add(new
            {
                range = new
                {
                    stock = new
                    {
                        gte = minStock.Value
                    }
                }
            });
        }

        object textQuery = string.IsNullOrWhiteSpace(query)
            ? new { match_all = new { } }
            : new { match = new { name = query } };

        var body = new
        {
            from = (pageNumber - 1) * pageSize,
            size = pageSize,
            track_total_hits = true,
            query = new
            {
                @bool = new
                {
                    must = new[] { textQuery },
                    filter = filters
                }
            }
        };

        using var response = await _client.PostAsJsonAsync(
            $"/{_index}/_search",
            body,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        using var json = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);

        var hits = json.RootElement.GetProperty("hits");

        var total = hits.GetProperty("total")
            .GetProperty("value")
            .GetInt64();

        var products = hits.GetProperty("hits")
            .EnumerateArray()
            .Select(hit => JsonSerializer.Deserialize<ProductResponseDto>(
                hit.GetProperty("_source").GetRawText(),
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }))
            .OfType<ProductResponseDto>()
            .ToList();

        return new ProductSearchResultDto
        {
            TotalCount = total,
            PageNumber = pageNumber,
            PageSize = pageSize,
            Items = products
        };
    }
}
