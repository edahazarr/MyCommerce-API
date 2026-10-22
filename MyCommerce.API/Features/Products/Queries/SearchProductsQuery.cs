using MediatR;
using MyCommerce.API.DTOs;

namespace MyCommerce.API.Features.Products.Queries;

public record SearchProductsQuery(
    string? Query,
    decimal? MinPrice,
    decimal? MaxPrice,
    int? MinStock,
    int PageNumber,
    int PageSize
) : IRequest<ProductSearchResultDto>;
