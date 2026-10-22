using MyCommerce.API.DTOs;

namespace MyCommerce.API.Services.Interfaces;

public interface IProductIndexService
{
    Task IndexAsync(
        ProductResponseDto product,
        CancellationToken cancellationToken);
}
