
using MediatR;
using MyCommerce.API.DTOs;

namespace MyCommerce.API.Features.Products.Queries;

public record GetProductByIdQuery(int Id) 
//Bir sorgu nesnesi oluşturuyoruz. Bu sorgu, hangi ürünü getirmek istediğimizi Id ile taşıyor.
    : IRequest<ProductResponseDto?>;
