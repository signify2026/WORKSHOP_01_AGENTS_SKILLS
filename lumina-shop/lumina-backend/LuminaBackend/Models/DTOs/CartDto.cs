namespace LuminaBackend.Models.DTOs;

public record CartDto(
    string Id,
    List<CartItemDto> Items,
    decimal Subtotal,
    decimal Tax,
    decimal Total,
    int ItemCount
);

public record CartItemDto(
    int ProductId,
    string ProductName,
    string ImageUrl,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal,
    int AvailableStock
);

public record AddToCartRequest(int ProductId, int Quantity = 1);

public record UpdateCartItemRequest(int Quantity);
