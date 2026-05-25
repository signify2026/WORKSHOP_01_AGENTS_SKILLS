using LuminaBackend.Models;

namespace LuminaBackend.Repositories;

public class CsvCategoryRepository : ICategoryRepository
{
    private readonly string _dataPath;
    private List<Category>? _cachedCategories;

    public CsvCategoryRepository(IConfiguration configuration)
    {
        _dataPath = Path.Combine(AppContext.BaseDirectory, "Data", "categories.csv");
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        await LoadCategoriesAsync();
        return _cachedCategories!.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder);
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        await LoadCategoriesAsync();
        return _cachedCategories!.FirstOrDefault(c => c.Id == id);
    }

    private async Task LoadCategoriesAsync()
    {
        if (_cachedCategories != null)
            return;

        _cachedCategories = [];
        
        if (!File.Exists(_dataPath))
        {
            return;
        }

        var lines = await File.ReadAllLinesAsync(_dataPath);
        
        // Skip header row
        foreach (var line in lines.Skip(1))
        {
            var category = ParseCategory(line);
            if (category != null)
            {
                _cachedCategories.Add(category);
            }
        }
    }

    private static Category? ParseCategory(string line)
    {
        try
        {
            var parts = line.Split(',');
            if (parts.Length < 5) return null;

            return new Category
            {
                Id = int.Parse(parts[0]),
                Name = parts[1],
                Description = parts[2],
                ImageUrl = parts[3],
                DisplayOrder = int.Parse(parts[4]),
                IsActive = bool.Parse(parts[5])
            };
        }
        catch
        {
            return null;
        }
    }
}
