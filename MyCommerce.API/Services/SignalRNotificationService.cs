using Microsoft.AspNetCore.SignalR;
using MyCommerce.API.Hubs;
using MyCommerce.API.Services.Interfaces;

namespace MyCommerce.API.Services;

public class SignalRNotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public SignalRNotificationService(
        IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendProductNotificationAsync(
        string eventName,
        int productId,
        string message,
        CancellationToken cancellationToken)
    {
        await _hubContext.Clients.All.SendAsync(
            "ReceiveNotification",
            new
            {
                EventName = eventName,
                ProductId = productId,
                Message = message,
                CreatedAt = DateTimeOffset.UtcNow
            },
            cancellationToken);
    }
}
