using System.Collections.Concurrent;
using LuminaBackend.Models;

namespace LuminaBackend.Repositories;

public class InMemoryCartRepository : ICartRepository
{
    private readonly ConcurrentDictionary<string, Cart> _carts = new();

    public Task<Cart?> GetByIdAsync(string cartId)
    {
        _carts.TryGetValue(cartId, out var cart);
        return Task.FromResult(cart);
    }

    public Task<Cart> CreateAsync(string cartId)
    {
        var cart = new Cart
        {
            Id = cartId,
            Items = [],
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        
        _carts[cartId] = cart;
        return Task.FromResult(cart);
    }

    public Task<Cart> UpdateAsync(Cart cart)
    {
        cart.UpdatedAt = DateTime.UtcNow;
        _carts[cart.Id] = cart;
        return Task.FromResult(cart);
    }

    public Task DeleteAsync(string cartId)
    {
        _carts.TryRemove(cartId, out _);
        return Task.CompletedTask;
    }

    public Task CleanupExpiredCartsAsync(TimeSpan maxAge)
    {
        var cutoff = DateTime.UtcNow - maxAge;
        var expiredKeys = _carts
            .Where(kv => kv.Value.UpdatedAt < cutoff)
            .Select(kv => kv.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _carts.TryRemove(key, out _);
        }

        return Task.CompletedTask;
    }
}
