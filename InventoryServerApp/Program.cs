var builder = WebApplication.CreateBuilder(args);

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

// Configure JSON serialization options for camelCase (industry standard)
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    options.SerializerOptions.WriteIndented = true;
});

var app = builder.Build();

// Use CORS
app.UseCors("AllowBlazorClient");

app.MapGet("/api/products", () =>
{
    var products = new[]
    {
        new 
        { 
            Id = 1, 
            Name = "Laptop", 
            Price = 1200.50m, 
            Stock = 25,
            Category = new 
            { 
                Id = 1, 
                Name = "Electronics", 
                Description = "Electronic devices and gadgets" 
            }
        },
        new 
        { 
            Id = 2, 
            Name = "Headphones", 
            Price = 50.00m, 
            Stock = 100,
            Category = new 
            { 
                Id = 2, 
                Name = "Audio", 
                Description = "Audio equipment and accessories" 
            }
        }
    };
    
    return Results.Ok(products);
})
.Produces<object[]>(StatusCodes.Status200OK)
.WithName("GetProducts")
.WithTags("Products");

app.Run();