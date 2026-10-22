
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace MyCommerce.ApiSmokeTests;

public class ProductApiSmokeTests
{
    private const string BaseUrl =
        "http://localhost:5150";

    [Fact]
    public async Task GetProducts_ReturnsSuccess()
    {
        using var client = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };

        var response = await client.GetAsync(
            "/api/products"
        );

        Assert.True(
            response.IsSuccessStatusCode,
            $"Beklenen 2xx, gelen: {(int)response.StatusCode}"
        );
    }

    [Fact]
    public async Task CreateProduct_WithoutToken_Returns401()
    {
        using var client = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };

        var product = new
        {
            name = "Unauthorized Test Product",
            price = 100,
            stock = 5
        };

        var response = await client.PostAsJsonAsync(
            "/api/products",
            product
        );

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }
}
