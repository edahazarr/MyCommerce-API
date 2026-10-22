using MediatR;
using MyCommerce.API.DTOs;

namespace MyCommerce.API.Features.Products.Commands;

public record CreateProductCommand(CreateProductDto Dto)
    : IRequest<ProductResponseDto>;
