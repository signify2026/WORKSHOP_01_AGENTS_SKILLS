using LuminaBackend.Models;

namespace LuminaBackend.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetByCategoryIdAsync(int categoryId);
    Task<IEnumerable<Product>> SearchAsync(string searchTerm);
}

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
}

public interface ICartRepository
{
    Task<Cart?> GetByIdAsync(string cartId);
    Task<Cart> CreateAsync(string cartId);
    Task<Cart> UpdateAsync(Cart cart);
    Task DeleteAsync(string cartId);
    Task CleanupExpiredCartsAsync(TimeSpan maxAge);
}
