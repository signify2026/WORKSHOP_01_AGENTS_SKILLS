using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace LuminaAutomation;

/// <summary>
/// Integration tests for the Cart API endpoints.
/// These tests require the backend to be running at http://localhost:5166
/// </summary>
public class CartApiTests : IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly string _testCartId;

    public CartApiTests()
    {
        _client = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5166")
        };
        _testCartId = Guid.NewGuid().ToString();
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        // Clean up test cart
        try
        {
            await _client.DeleteAsync($"/api/cart/{_testCartId}");
        }
        catch { /* Ignore cleanup errors */ }
        
        _client.Dispose();
    }

    [Fact]
    public async Task GetCart_ReturnsEmptyCart_WhenCartDoesNotExist()
    {
        // Arrange
        var cartId = Guid.NewGuid().ToString();

        // Act
        var response = await _client.GetAsync($"/api/cart/{cartId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var cart = await response.Content.ReadFromJsonAsync<CartDto>();
        cart.Should().NotBeNull();
        cart!.Items.Should().BeEmpty();
        cart.Subtotal.Should().Be(0);
        cart.Tax.Should().Be(0);
        cart.Total.Should().Be(0);
        cart.ItemCount.Should().Be(0);
    }

    [Fact]
    public async Task AddItem_AddsProductToCart()
    {
        // Arrange
        var request = new AddToCartRequest(ProductId: 1, Quantity: 2);

        // Act
        var response = await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var cart = await response.Content.ReadFromJsonAsync<CartDto>();
        cart.Should().NotBeNull();
        cart!.Items.Should().HaveCount(1);
        cart.Items[0].ProductId.Should().Be(1);
        cart.Items[0].Quantity.Should().Be(2);
        cart.ItemCount.Should().Be(1);
    }

    [Fact]
    public async Task AddItem_IncreasesQuantity_WhenProductAlreadyInCart()
    {
        // Arrange
        var request = new AddToCartRequest(ProductId: 1, Quantity: 1);
        await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", request);

        // Act
        var response = await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var cart = await response.Content.ReadFromJsonAsync<CartDto>();
        cart!.Items.Should().HaveCount(1);
        cart.Items[0].Quantity.Should().Be(2);
    }

    [Fact]
    public async Task AddItem_ReturnsBadRequest_WhenQuantityExceedsStock()
    {
        // Arrange - try to add more than available stock
        var request = new AddToCartRequest(ProductId: 1, Quantity: 1000);

        // Act
        var response = await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task AddItem_ReturnsNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        var request = new AddToCartRequest(ProductId: 99999, Quantity: 1);

        // Act
        var response = await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateItem_UpdatesQuantity()
    {
        // Arrange
        await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", new AddToCartRequest(1, 1));
        var updateRequest = new UpdateCartItemRequest(Quantity: 5);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/cart/{_testCartId}/items/1", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var cart = await response.Content.ReadFromJsonAsync<CartDto>();
        cart!.Items[0].Quantity.Should().Be(5);
    }

    [Fact]
    public async Task UpdateItem_RemovesItem_WhenQuantityIsZero()
    {
        // Arrange
        await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", new AddToCartRequest(1, 2));
        var updateRequest = new UpdateCartItemRequest(Quantity: 0);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/cart/{_testCartId}/items/1", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var cart = await response.Content.ReadFromJsonAsync<CartDto>();
        cart!.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task RemoveItem_RemovesProductFromCart()
    {
        // Arrange
        await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", new AddToCartRequest(1, 1));
        await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", new AddToCartRequest(2, 1));

        // Act
        var response = await _client.DeleteAsync($"/api/cart/{_testCartId}/items/1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var cart = await response.Content.ReadFromJsonAsync<CartDto>();
        cart!.Items.Should().HaveCount(1);
        cart.Items[0].ProductId.Should().Be(2);
    }

    [Fact]
    public async Task ClearCart_RemovesAllItems()
    {
        // Arrange
        await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", new AddToCartRequest(1, 1));
        await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", new AddToCartRequest(2, 2));

        // Act
        var response = await _client.DeleteAsync($"/api/cart/{_testCartId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        
        // Verify cart is empty
        var getResponse = await _client.GetAsync($"/api/cart/{_testCartId}");
        var cart = await getResponse.Content.ReadFromJsonAsync<CartDto>();
        cart!.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Cart_CalculatesTaxCorrectly()
    {
        // Arrange - Add items and verify tax calculation
        await _client.PostAsJsonAsync($"/api/cart/{_testCartId}/items", new AddToCartRequest(1, 1));

        // Act
        var response = await _client.GetAsync($"/api/cart/{_testCartId}");
        var cart = await response.Content.ReadFromJsonAsync<CartDto>();

        // Assert - Tax should be 8.25% of subtotal
        var expectedTax = Math.Round(cart!.Subtotal * 0.0825m, 2);
        cart.Tax.Should().Be(expectedTax);
        cart.Total.Should().Be(cart.Subtotal + cart.Tax);
    }

    // DTOs for deserialization
    private record CartDto(
        string Id,
        List<CartItemDto> Items,
        decimal Subtotal,
        decimal Tax,
        decimal Total,
        int ItemCount
    );

    private record CartItemDto(
        int ProductId,
        string ProductName,
        string ImageUrl,
        decimal UnitPrice,
        int Quantity,
        decimal LineTotal,
        int AvailableStock
    );

    private record AddToCartRequest(int ProductId, int Quantity = 1);
    private record UpdateCartItemRequest(int Quantity);
}
