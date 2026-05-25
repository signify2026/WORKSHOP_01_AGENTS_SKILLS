using LuminaBackend.Models;
using LuminaBackend.Models.DTOs;
using LuminaBackend.Repositories;

namespace LuminaBackend.Services;

public class ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository) : IProductService
{
    public async Task<PaginatedResult<ProductListDto>> GetProductsAsync(ProductFilterDto filter)
    {
        var products = await productRepository.GetAllAsync();
        var categories = (await categoryRepository.GetAllAsync()).ToDictionary(c => c.Id);

        // Apply filters
        var query = products.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            query = query.Where(p =>
                p.Name.Contains(filter.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(filter.SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);
        }

        if (filter.MinBrightness.HasValue)
        {
            query = query.Where(p => p.Brightness >= filter.MinBrightness.Value);
        }

        if (filter.MaxBrightness.HasValue)
        {
            query = query.Where(p => p.Brightness <= filter.MaxBrightness.Value);
        }

        var totalCount = query.Count();
        var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);

        var items = query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(p => MapToListDto(p, categories))
            .ToList();

        return new PaginatedResult<ProductListDto>(
            items,
            totalCount,
            filter.Page,
            filter.PageSize,
            totalPages
        );
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product == null) return null;

        var category = await categoryRepository.GetByIdAsync(product.CategoryId);

        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.CategoryId,
            category?.Name ?? "Unknown",
            product.Price,
            product.Brightness,
            product.Wattage,
            product.ColorTemperature,
            product.ImageUrl,
            product.Stock,
            product.IsActive
        );
    }

    public async Task<IEnumerable<ProductListDto>> SearchProductsAsync(string searchTerm)
    {
        var products = await productRepository.SearchAsync(searchTerm);
        var categories = (await categoryRepository.GetAllAsync()).ToDictionary(c => c.Id);

        return products.Select(p => MapToListDto(p, categories));
    }

    private static ProductListDto MapToListDto(Product product, Dictionary<int, Category> categories)
    {
        var categoryName = categories.TryGetValue(product.CategoryId, out var cat) ? cat.Name : "Unknown";
        
        return new ProductListDto(
            product.Id,
            product.Name,
            categoryName,
            product.Price,
            product.Brightness,
            product.ImageUrl,
            product.Stock > 0
        );
    }
}
