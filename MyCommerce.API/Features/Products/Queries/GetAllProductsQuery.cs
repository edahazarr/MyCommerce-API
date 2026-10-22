
using MediatR;
using MyCommerce.API.DTOs;

namespace MyCommerce.API.Features.Products.Queries;

public record GetAllProductsQuery
    : IRequest<List<ProductResponseDto>>;
