using LuminaBackend.Models.DTOs;
using LuminaBackend.Repositories;

namespace LuminaBackend.Services;

public class CategoryService(ICategoryRepository categoryRepository, IProductRepository productRepository) : ICategoryService
{
    public async Task<IEnumerable<CategoryListDto>> GetCategoriesAsync()
    {
        var categories = await categoryRepository.GetAllAsync();
        var products = await productRepository.GetAllAsync();
        
        var productCounts = products
            .Where(p => p.IsActive)
            .GroupBy(p => p.CategoryId)
            .ToDictionary(g => g.Key, g => g.Count());

        return categories.Select(c => new CategoryListDto(
            c.Id,
            c.Name,
            c.ImageUrl,
            productCounts.TryGetValue(c.Id, out var count) ? count : 0
        ));
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category == null) return null;

        var products = await productRepository.GetByCategoryIdAsync(id);
        var productCount = products.Count();

        return new CategoryDto(
            category.Id,
            category.Name,
            category.Description,
            category.ImageUrl,
            category.DisplayOrder,
            productCount
        );
    }
}
