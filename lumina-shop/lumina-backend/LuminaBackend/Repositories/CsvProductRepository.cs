using LuminaBackend.Models;

namespace LuminaBackend.Repositories;

public class CsvProductRepository : IProductRepository
{
    private readonly string _dataPath;
    private readonly ICategoryRepository _categoryRepository;
    private List<Product>? _cachedProducts;

    public CsvProductRepository(IConfiguration configuration, ICategoryRepository categoryRepository)
    {
        _dataPath = Path.Combine(AppContext.BaseDirectory, "Data", "products.csv");
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        await LoadProductsAsync();
        return _cachedProducts!;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        await LoadProductsAsync();
        var product = _cachedProducts!.FirstOrDefault(p => p.Id == id);
        
        if (product != null)
        {
            product.Category = await _categoryRepository.GetByIdAsync(product.CategoryId);
        }
        
        return product;
    }

    public async Task<IEnumerable<Product>> GetByCategoryIdAsync(int categoryId)
    {
        await LoadProductsAsync();
        return _cachedProducts!.Where(p => p.CategoryId == categoryId && p.IsActive);
    }

    public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
    {
        await LoadProductsAsync();
        var lowerSearchTerm = searchTerm.ToLowerInvariant();
        
        return _cachedProducts!.Where(p =>
            p.IsActive &&
            (p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
             p.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)));
    }

    private async Task LoadProductsAsync()
    {
        if (_cachedProducts != null)
            return;

        _cachedProducts = [];
        
        if (!File.Exists(_dataPath))
        {
            return;
        }

        var lines = await File.ReadAllLinesAsync(_dataPath);
        
        // Skip header row
        foreach (var line in lines.Skip(1))
        {
            var product = ParseProduct(line);
            if (product != null)
            {
                _cachedProducts.Add(product);
            }
        }
    }

    private static Product? ParseProduct(string line)
    {
        try
        {
            var parts = line.Split(',');
            if (parts.Length < 11) return null;

            return new Product
            {
                Id = int.Parse(parts[0]),
                Name = parts[1],
                Description = parts[2],
                CategoryId = int.Parse(parts[3]),
                Price = decimal.Parse(parts[4]),
                Brightness = int.Parse(parts[5]),
                Wattage = int.Parse(parts[6]),
                ColorTemperature = parts[7],
                ImageUrl = parts[8],
                Stock = int.Parse(parts[9]),
                IsActive = bool.Parse(parts[10])
            };
        }
        catch
        {
            return null;
        }
    }
}
