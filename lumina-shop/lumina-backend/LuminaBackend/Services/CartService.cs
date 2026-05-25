using LuminaBackend.Models;
using LuminaBackend.Models.DTOs;
using LuminaBackend.Repositories;

namespace LuminaBackend.Services;

public class CartService(
    ICartRepository cartRepository, 
    IProductRepository productRepository,
    IConfiguration configuration) : ICartService
{
    private readonly decimal _taxRate = configuration.GetValue<decimal>("Cart:TaxRate", 0.0825m);
    private readonly int _maxItems = configuration.GetValue<int>("Cart:MaxItems", 50);

    public async Task<CartDto> GetCartAsync(string cartId)
    {
        var cart = await cartRepository.GetByIdAsync(cartId);
        cart ??= await cartRepository.CreateAsync(cartId);
        
        return await MapToDto(cart);
    }

    public async Task<CartDto> AddItemAsync(string cartId, AddToCartRequest request)
    {
        if (request.Quantity <= 0)
        {
            throw new ArgumentException("Quantity must be positive");
        }

        var product = await productRepository.GetByIdAsync(request.ProductId)
            ?? throw new KeyNotFoundException($"Product with ID {request.ProductId} not found");

        var cart = await cartRepository.GetByIdAsync(cartId);
        cart ??= await cartRepository.CreateAsync(cartId);

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
        var newQuantity = (existingItem?.Quantity ?? 0) + request.Quantity;

        if (newQuantity > product.Stock)
        {
            throw new InvalidOperationException($"Quantity exceeds available stock ({product.Stock})");
        }

        if (existingItem == null)
        {
            if (cart.Items.Count >= _maxItems)
            {
                throw new InvalidOperationException($"Cart is full (max {_maxItems} items)");
            }

            cart.Items.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ImageUrl = product.ImageUrl,
                UnitPrice = product.Price,
                Quantity = request.Quantity
            });
        }
        else
        {
            existingItem.Quantity = newQuantity;
        }

        await cartRepository.UpdateAsync(cart);
        return await MapToDto(cart);
    }

    public async Task<CartDto> UpdateItemAsync(string cartId, int productId, UpdateCartItemRequest request)
    {
        if (request.Quantity < 0)
        {
            throw new ArgumentException("Quantity cannot be negative");
        }

        var cart = await cartRepository.GetByIdAsync(cartId)
            ?? throw new KeyNotFoundException("Cart not found");

        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new KeyNotFoundException($"Product {productId} not in cart");

        if (request.Quantity == 0)
        {
            cart.Items.Remove(item);
        }
        else
        {
            var product = await productRepository.GetByIdAsync(productId)
                ?? throw new KeyNotFoundException($"Product with ID {productId} not found");

            if (request.Quantity > product.Stock)
            {
                throw new InvalidOperationException($"Quantity exceeds available stock ({product.Stock})");
            }

            item.Quantity = request.Quantity;
            // Update price in case it changed
            item.UnitPrice = product.Price;
        }

        await cartRepository.UpdateAsync(cart);
        return await MapToDto(cart);
    }

    public async Task<CartDto> RemoveItemAsync(string cartId, int productId)
    {
        var cart = await cartRepository.GetByIdAsync(cartId)
            ?? throw new KeyNotFoundException("Cart not found");

        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new KeyNotFoundException($"Product {productId} not in cart");

        cart.Items.Remove(item);
        await cartRepository.UpdateAsync(cart);
        return await MapToDto(cart);
    }

    public async Task ClearCartAsync(string cartId)
    {
        await cartRepository.DeleteAsync(cartId);
    }

    private async Task<CartDto> MapToDto(Cart cart)
    {
        var itemDtos = new List<CartItemDto>();

        foreach (var item in cart.Items)
        {
            var product = await productRepository.GetByIdAsync(item.ProductId);
            var availableStock = product?.Stock ?? 0;

            itemDtos.Add(new CartItemDto(
                item.ProductId,
                item.ProductName,
                item.ImageUrl,
                item.UnitPrice,
                item.Quantity,
                item.LineTotal,
                availableStock
            ));
        }

        var subtotal = itemDtos.Sum(i => i.LineTotal);
        var tax = Math.Round(subtotal * _taxRate, 2);
        var total = subtotal + tax;

        return new CartDto(
            cart.Id,
            itemDtos,
            subtotal,
            tax,
            total,
            cart.Items.Count
        );
    }
}
