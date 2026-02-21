using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace WebApi.Services;

public class ProductService
{
    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "products_cache";

    public ProductService(AppDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        return await _cache.GetOrCreateAsync(CacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);
            return await _db.Products.AsNoTracking().ToListAsync();
        });
    }

    public async Task<Product> CreateProductAsync(string name)
    {
        var product = new Product { Name = name };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        _cache.Remove(CacheKey);
        return product;
    }

    public async Task<int> RemoveOldProductsAsync()
    {
        var cutoff = DateTime.UtcNow.AddMinutes(-2);
        var oldProducts = await _db.Products
            .Where(p => p.CreatedAt < cutoff)
            .ToListAsync();

        if (oldProducts.Count == 0) return 0;

        _db.Products.RemoveRange(oldProducts);
        await _db.SaveChangesAsync();
        _cache.Remove(CacheKey); 
        return oldProducts.Count;
    }
}