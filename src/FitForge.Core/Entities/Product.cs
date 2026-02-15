namespace FitForge.Core.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public string Category { get; set; } = "General";
    public bool IsActive { get; set; } = true;
    public int StockQuantity { get; set; }
    public DateTime CreatedAt { get; set; }
}
