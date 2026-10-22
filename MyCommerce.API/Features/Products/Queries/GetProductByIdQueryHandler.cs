
using MediatR;
using MyCommerce.API.DTOs;
using MyCommerce.API.Services.Interfaces;

namespace MyCommerce.API.Features.Products.Queries;

public class GetProductByIdQueryHandler
    : IRequestHandler<GetProductByIdQuery, ProductResponseDto?>
{
    private readonly IProductService _productService;

    public GetProductByIdQueryHandler(
        IProductService productService)
    {
        _productService = productService;
    }

    public async Task<ProductResponseDto?> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _productService.GetByIdAsync(request.Id);
    }
}
