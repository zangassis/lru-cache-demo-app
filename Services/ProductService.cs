using LruCacheDemo.Models;

namespace LruCacheDemo.Services;

public class ProductService
{
    private static readonly Dictionary<string, ProductDto> Products = 
        Enumerable
        .Range(1, 100)
        .Select(i => new ProductDto(
                Id: $"PROD-{i:D4}",
                Name: $"Product {i}",
                Price: Math.Round(10 + (i * 2.5m), 2),
                Category: i % 2 == 0 ? "Electronics" : "Home",
                StockQuantity: 10 + i))
        .ToDictionary(product => product.Id);

    public async Task<ProductDto?> GetByIdAsync(string productId, CancellationToken cancellationToken = default)
    {
        // Simulate the latency of a database or external API call
        await Task.Delay(50, cancellationToken);

        return Products.GetValueOrDefault(productId);
    }
}