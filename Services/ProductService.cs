using DOCKER_HW2.Models;
using Microsoft.EntityFrameworkCore;
using MyCrudApp.Data;
using StackExchange.Redis;
using System.Text.Json;

namespace DOCKER_HW2.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _dbContext;

    private readonly StackExchange.Redis.IDatabase _redisDb;
    private const string CACHE_KEY = "products:all";

    public ProductService(AppDbContext dbContext, IConnectionMultiplexer redis)
    {
        _dbContext = dbContext;
        _redisDb = redis.GetDatabase();
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        var cachedData = await _redisDb.StringGetAsync(CACHE_KEY);
        if (!cachedData.IsNullOrEmpty)
        {
            return JsonSerializer.Deserialize<List<Product>>(cachedData!)!;
        }

        var products = await _dbContext.Products.ToListAsync();

        await _redisDb.StringSetAsync(CACHE_KEY, JsonSerializer.Serialize(products), TimeSpan.FromMinutes(5));
        return products;
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _dbContext.Products.FindAsync(id);
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();

        await _redisDb.KeyDeleteAsync(CACHE_KEY);
        return product;
    }

    public async Task<Product> UpdateProductAsync(int id, Product product)
    {
        _dbContext.Products.Update(product);
        await _dbContext.SaveChangesAsync();

        await _redisDb.KeyDeleteAsync(CACHE_KEY);
        return product;
    }
    
    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _dbContext.Products.FindAsync(id);
        if (product == null) return false;

        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync();

        await _redisDb.KeyDeleteAsync(CACHE_KEY);
        return true;
    }
}
