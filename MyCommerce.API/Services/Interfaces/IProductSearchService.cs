using MyCommerce.API.DTOs;

namespace MyCommerce.API.Services.Interfaces;

public interface IProductSearchService
{
    Task<ProductSearchResultDto> SearchAsync(
        string? query,
        decimal? minPrice,
        decimal? maxPrice,
        int? minStock,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);
}
