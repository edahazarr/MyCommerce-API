using Microsoft.Extensions.Caching.Distributed;
using Microsoft.EntityFrameworkCore;
using MyCommerce.API.Data;
using MyCommerce.API.DTOs;
using MyCommerce.API.Models;
using MyCommerce.API.Services.Interfaces;

namespace MyCommerce.API.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;
    private readonly IDistributedCache _cache;


    public ProductService(AppDbContext context,IDistributedCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            })
            .ToListAsync();
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ProductResponseDto> CreateAsync(
        CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock
        };

        _context.Products.Add(product);

        await _context.SaveChangesAsync();
await _cache.RemoveAsync("products:all");
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock
        };
    }

    public async Task<bool> UpdateAsync(
        int id, UpdateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
            return false;

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Stock = dto.Stock;

        await _context.SaveChangesAsync();
        await _cache.RemoveAsync("products:all");

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
            return false;

        _context.Products.Remove(product);

        await _context.SaveChangesAsync();
        await _cache.RemoveAsync("products:all");

        return true;
    }
}
