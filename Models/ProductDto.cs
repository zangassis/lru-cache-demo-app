namespace LruCacheDemo.Models;

public record ProductDto(
    string Id,
    string Name,
    decimal Price,
    string Category,
    int StockQuantity);