
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using MyCommerce.API.DTOs;
using MyCommerce.API.Services.Interfaces;
using MediatR;
using MyCommerce.API.Features.Products.Queries;
using MyCommerce.API.Features.Products.Commands;
using Microsoft.AspNetCore.Authorization;
namespace MyCommerce.API.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
private readonly ISender _sender;
    public ProductsController(
        IValidator<CreateProductDto> createValidator,
        IValidator<UpdateProductDto> updateValidator,
        ISender sender)
    {
        _sender = sender;
}
    

   
[HttpGet]
public async Task<ActionResult<List<ProductResponseDto>>> GetProducts(
    CancellationToken cancellationToken)
{
    var products = await _sender.Send(
        new GetAllProductsQuery(),
        cancellationToken);

    return Ok(products);
}

    
[HttpGet("{id}")]
public async Task<ActionResult<ProductResponseDto>> GetProductById(
    int id,
    CancellationToken cancellationToken)
{
    var product = await _sender.Send(
        new GetProductByIdQuery(id),
        cancellationToken);

    if (product == null)
    {
        return NotFound("Ürün bulunamadı.");
    }

    return Ok(product);
}

[Authorize(Roles = "Admin")]

[HttpPost]
public async Task<ActionResult<ProductResponseDto>> CreateProduct(
    [FromBody] CreateProductDto dto,
    CancellationToken cancellationToken)
{
    var product = await _sender.Send(
        new CreateProductCommand(dto),
        cancellationToken);

    return CreatedAtAction(
        nameof(GetProductById),
        new { id = product.Id },
        product);
}
[Authorize(Roles = "Admin")]

[HttpPut("{id}")]
public async Task<IActionResult> UpdateProduct(
    int id,
    [FromBody] UpdateProductDto dto,
    CancellationToken cancellationToken)
{
    var updated = await _sender.Send(
        new UpdateProductCommand(id, dto),
        cancellationToken);

    if (!updated)
    {
        return NotFound("Ürün bulunamadı.");
    }

    return NoContent();
}


    [Authorize(Roles = "Admin")]

[HttpDelete("{id}")]
public async Task<IActionResult> DeleteProduct(
    int id,
    CancellationToken cancellationToken)
{
    var deleted = await _sender.Send(
        new DeleteProductCommand(id),
        cancellationToken);

    if (!deleted)
    {
        return NotFound("Ürün bulunamadı.");
    }

    return NoContent();
}

[HttpGet("search")]
public async Task<ActionResult<ProductSearchResultDto>> SearchProducts(
    [FromQuery] string? query,
    [FromQuery] decimal? minPrice,
    [FromQuery] decimal? maxPrice,
    [FromQuery] int? minStock,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    CancellationToken cancellationToken = default)
{
    if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
    {
        return BadRequest(
            "Sayfa numarası pozitif, sayfa boyutu 1–100 olmalıdır.");
    }

    if ((minPrice.HasValue && minPrice < 0) ||
        (maxPrice.HasValue && maxPrice < 0) ||
        (minStock.HasValue && minStock < 0) ||
        (minPrice.HasValue && maxPrice.HasValue &&
         minPrice > maxPrice))
    {
        return BadRequest("Geçersiz filtre değerleri.");
    }

    if ((long)(pageNumber - 1) * pageSize + pageSize > 10000)
    {
        return BadRequest(
            "İlk 10000 sonuç için sayfalama destekleniyor.");
    }

    var result = await _sender.Send(
        new SearchProductsQuery(
            query,
            minPrice,
            maxPrice,
            minStock,
            pageNumber,
            pageSize),
        cancellationToken);

    return Ok(result);
}

}
