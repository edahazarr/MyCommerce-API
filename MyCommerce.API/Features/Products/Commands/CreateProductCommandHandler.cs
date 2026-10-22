
using MediatR;
using MyCommerce.API.DTOs;
using MyCommerce.API.Services.Interfaces;

namespace MyCommerce.API.Features.Products.Commands;

public class CreateProductCommandHandler
    : IRequestHandler<CreateProductCommand, ProductResponseDto>
{
    private readonly IProductService _productService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<CreateProductCommandHandler> _logger;

    public CreateProductCommandHandler(
        IProductService productService,
        INotificationService notificationService,
        ILogger<CreateProductCommandHandler> logger)
    {
        _productService = productService;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<ProductResponseDto> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _productService.CreateAsync(request.Dto);

        try
        {
            await _notificationService.SendProductNotificationAsync(
                "ProductCreated",
                product.Id,
                $"{product.Name} isimli ürün eklendi.",
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Ürün oluşturuldu fakat bildirim gönderilemedi. ProductId: {Id}",
                product.Id);
        }

        return product;
    }
}
