using LuminaBackend.Models.DTOs;

namespace LuminaBackend.Services;

public interface IProductService
{
    Task<PaginatedResult<ProductListDto>> GetProductsAsync(ProductFilterDto filter);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<IEnumerable<ProductListDto>> SearchProductsAsync(string searchTerm);
}

public interface ICategoryService
{
    Task<IEnumerable<CategoryListDto>> GetCategoriesAsync();
    Task<CategoryDto?> GetCategoryByIdAsync(int id);
}

public interface ICartService
{
    Task<CartDto> GetCartAsync(string cartId);
    Task<CartDto> AddItemAsync(string cartId, AddToCartRequest request);
    Task<CartDto> UpdateItemAsync(string cartId, int productId, UpdateCartItemRequest request);
    Task<CartDto> RemoveItemAsync(string cartId, int productId);
    Task ClearCartAsync(string cartId);
}
