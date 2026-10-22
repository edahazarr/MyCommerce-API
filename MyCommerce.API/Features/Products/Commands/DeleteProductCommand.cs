using MediatR;

namespace MyCommerce.API.Features.Products.Commands;

public record DeleteProductCommand(int Id) : IRequest<bool>;
