using LruCacheDemo.Models;
using LruCacheDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(
    new LruCacheService<string, ProductDto>(capacity: 3));

builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

app.MapGet(
    "/api/products/{productId}",
    async (
        string productId, 
        LruCacheService<string, ProductDto> cache, 
        ProductService productService, 
        CancellationToken cancellationToken) =>
    {
        if (cache.TryGet(productId, out var cachedProduct))
        {
            return Results.Ok(new
            {
                Source = "lru-cache",
                Data = cachedProduct
            });
        }

        var product = await productService.GetByIdAsync(productId, cancellationToken);

        if (product is null)
        {
            return Results.NotFound();
        }

        cache.Put(productId, product);

        return Results.Ok(new
        {
            Source = "data-source",
            Data = product
        });
    });

app.MapGet(
    "/api/cache",
    (LruCacheService<string, ProductDto> cache) =>
    {
        var items = cache.GetItems();
        var currentSize = items.Count;
        var utilization = currentSize / (double)cache.Capacity * 100;

        return Results.Ok(new
        {
            CurrentSize = currentSize,
            cache.Capacity,
            UtilizationPercentage = Math.Round(utilization, 2),
            Items = items
        });
    });

app.MapDelete("/api/cache", (LruCacheService<string, ProductDto> cache) =>
    {
        cache.Clear();

        return Results.Ok(new
        {
            Message = "Cache cleared."
        });
    });

app.Run();
