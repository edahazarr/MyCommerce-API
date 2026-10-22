namespace MyCommerce.API.Services.Interfaces;

public interface INotificationService
{
    Task SendProductNotificationAsync(
        string eventName,
        int productId,
        string message,
        CancellationToken cancellationToken);
}
