
using MediatR;
using MyCommerce.API.Services.Interfaces;

namespace MyCommerce.API.Features.Products.Commands;

public class DeleteProductCommandHandler
    : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductService _productService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<DeleteProductCommandHandler> _logger;

    public DeleteProductCommandHandler(
        IProductService productService,
        INotificationService notificationService,
        ILogger<DeleteProductCommandHandler> logger)
    {
        _productService = productService;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<bool> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        var deleted = await _productService.DeleteAsync(
            request.Id);

        if (!deleted)
        {
            return false;
        }

        try
        {
            await _notificationService.SendProductNotificationAsync(
                "ProductDeleted",
                request.Id,
                "Ürün silindi.",
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Ürün silindi fakat bildirim gönderilemedi. ProductId: {Id}",
                request.Id);
        }

        return true;
    }
}
