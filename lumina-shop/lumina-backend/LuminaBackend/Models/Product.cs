namespace LuminaBackend.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public decimal Price { get; set; }
    public int Brightness { get; set; }
    public int Wattage { get; set; }
    public string ColorTemperature { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int Stock { get; set; }
    public bool IsActive { get; set; }

    // Navigation property
    public Category? Category { get; set; }
}
