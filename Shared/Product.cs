// Activity 4: Performance Optimization - Shared Models
// Copilot Contribution: Suggested extracting shared models to reduce code duplication
// Efficiency Improvement: Single source of truth for data models across projects

namespace Shared.Models;

/// <summary>
/// Product entity - shared across client and server projects
/// Performance: Consistent data structure prevents serialization issues
/// </summary>
public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public Category? Category { get; set; }
}

/// <summary>
/// Category entity for product classification
/// </summary>
public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
}
