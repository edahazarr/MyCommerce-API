
using MediatR;
using MyCommerce.API.Services.Interfaces;

namespace MyCommerce.API.Features.Products.Commands;

public class UpdateProductCommandHandler
    : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IProductService _productService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<UpdateProductCommandHandler> _logger;

    public UpdateProductCommandHandler(
        IProductService productService,
        INotificationService notificationService,
        ILogger<UpdateProductCommandHandler> logger)
    {
        _productService = productService;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<bool> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var updated = await _productService.UpdateAsync(
            request.Id,
            request.Dto);

        if (!updated)
        {
            return false;
        }

        try
        {
            await _notificationService.SendProductNotificationAsync(
                "ProductUpdated",
                request.Id,
                "Ürün bilgileri güncellendi.",
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Ürün güncellendi fakat bildirim gönderilemedi. ProductId: {Id}",
                request.Id);
        }

        return true;
    }
}
