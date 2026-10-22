
using MediatR;
using MyCommerce.API.DTOs;
using MyCommerce.API.Services.Interfaces;

namespace MyCommerce.API.Features.Products.Queries;

public class SearchProductsQueryHandler
    : IRequestHandler<SearchProductsQuery, ProductSearchResultDto>
{
    private readonly IProductSearchService _searchService;

    public SearchProductsQueryHandler(
        IProductSearchService searchService)
    {
        _searchService = searchService;
    }

    public async Task<ProductSearchResultDto> Handle(
        SearchProductsQuery request,
        CancellationToken cancellationToken)
    {
        return await _searchService.SearchAsync(
            request.Query,
            request.MinPrice,
            request.MaxPrice,
            request.MinStock,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
