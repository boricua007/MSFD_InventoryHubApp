// Activity 4: Optimizing Integration Code for Performance
// Copilot Contribution: Generated entire Minimal API structure with best practices
// Efficiency Gain: Reduced setup time from hours to minutes with auto-completion

using Shared.Models; // Performance: Use shared models to reduce duplication
using Microsoft.Extensions.Caching.Memory; // Required for cache extension methods

var builder = WebApplication.CreateBuilder(args);

// Performance Optimization Step 3: Implement caching strategies
// Copilot Suggestion: Add memory cache to reduce database/computation overhead
builder.Services.AddMemoryCache();
builder.Services.AddResponseCaching();

// Copilot Optimization: Suggested CORS configuration for secure cross-origin communication
// Add CORS policy to allow requests from the Blazor client
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.WithOrigins("http://localhost:5292")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Copilot Optimization: Recommended camelCase naming convention for JSON responses
// This improves JavaScript/TypeScript compatibility and follows REST API best practices
// Configure JSON serialization options for camelCase (industry standard)
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    options.SerializerOptions.WriteIndented = true;
});

var app = builder.Build();

// Performance Optimization: Enable response caching middleware
app.UseResponseCaching();

// Use CORS
app.UseCors("AllowBlazorClient");

// Copilot Contribution: Auto-generated RESTful endpoint with proper HTTP verb and route structure
// Efficiency Improvement: Suggested nested object structure for complex data relationships
// Performance Optimization Step 3: Implemented caching to minimize server load
app.MapGet("/api/products", (IMemoryCache cache, HttpContext context) =>
{
    // Copilot Optimization: Use memory cache to store frequently accessed data
    const string cacheKey = "products_list";
    
    // Performance: Check if data is already in cache
    if (!cache.TryGetValue(cacheKey, out Product[]? products) || products == null)
    {
        // Cache miss - generate data using shared Product models
        // Performance: Strongly-typed models reduce serialization overhead
        products = new[]
        {
            new Product
            { 
                Id = 1, 
                Name = "Laptop", 
                Price = 1200.50m, 
                Stock = 25,
                Category = new Category
                { 
                    Id = 1, 
                    Name = "Electronics", 
                    Description = "Electronic devices and gadgets" 
                }
            },
            new Product
            { 
                Id = 2, 
                Name = "Headphones", 
                Price = 50.00m, 
                Stock = 100,
                Category = new Category
                { 
                    Id = 2, 
                    Name = "Audio", 
                    Description = "Audio equipment and accessories" 
                }
            }
        };
        
        // Performance: Cache data for 5 minutes to reduce redundant processing
        var cacheOptions = new Microsoft.Extensions.Caching.Memory.MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
            SlidingExpiration = TimeSpan.FromMinutes(2)
        };
            
        cache.Set(cacheKey, products, cacheOptions);
    }
    
    // Performance: Set HTTP cache headers for client-side caching
    context.Response.Headers.CacheControl = "public, max-age=300"; // 5 minutes
    context.Response.Headers.ETag = $"\"{DateTime.UtcNow:yyyyMMddHHmm}\"";
    
    return Results.Ok(products);
})
.Produces<Product[]>(StatusCodes.Status200OK)
.WithName("GetProducts")
.WithTags("Products");

app.Run();