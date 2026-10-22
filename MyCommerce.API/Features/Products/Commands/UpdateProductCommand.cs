using MediatR;
using MyCommerce.API.DTOs;

namespace MyCommerce.API.Features.Products.Commands;

public record UpdateProductCommand(
    int Id,
    UpdateProductDto Dto
) : IRequest<bool>;
