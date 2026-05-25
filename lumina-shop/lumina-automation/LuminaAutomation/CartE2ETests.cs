using Microsoft.Playwright;
using FluentAssertions;

namespace LuminaAutomation;

/// <summary>
/// End-to-end tests for the Shopping Cart feature using Playwright.
/// These tests require both backend (http://localhost:5166) and frontend (http://localhost:4200) to be running.
/// </summary>
[Collection("Playwright")]
public class CartE2ETests : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IPage _page = null!;

    private const string BaseUrl = "http://localhost:4200";

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });
        _page = await _browser.NewPageAsync();
        
        // Clear session storage before each test
        await _page.GotoAsync(BaseUrl);
        await _page.EvaluateAsync("() => sessionStorage.clear()");
    }

    public async Task DisposeAsync()
    {
        await _page.CloseAsync();
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Fact]
    public async Task CartIcon_ShowsBadge_WhenItemsInCart()
    {
        // Arrange
        await _page.GotoAsync(BaseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - Click Add to Cart on first product
        var cartButton = _page.Locator(".cart-btn").First;
        await cartButton.ClickAsync();
        await _page.WaitForTimeoutAsync(500); // Wait for API call

        // Assert
        var badge = _page.Locator(".cart-badge");
        await badge.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        var badgeText = await badge.TextContentAsync();
        badgeText.Should().Be("1");
    }

    [Fact]
    public async Task CartPage_ShowsEmptyMessage_WhenCartIsEmpty()
    {
        // Arrange & Act
        await _page.GotoAsync($"{BaseUrl}/cart");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        var emptyMessage = _page.Locator(".empty-cart h2");
        await emptyMessage.WaitForAsync();
        var text = await emptyMessage.TextContentAsync();
        text.Should().Contain("empty");
    }

    [Fact]
    public async Task CartPage_ShowsContinueShoppingLink_WhenEmpty()
    {
        // Arrange & Act
        await _page.GotoAsync($"{BaseUrl}/cart");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        var continueLink = _page.Locator(".continue-btn");
        await continueLink.WaitForAsync();
        await continueLink.ClickAsync();
        
        // Should navigate back to catalog
        await _page.WaitForURLAsync(url => url.EndsWith("/") || url == BaseUrl);
    }

    [Fact]
    public async Task AddToCart_FromCatalog_AddsItem()
    {
        // Arrange
        await _page.GotoAsync(BaseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - Add first product
        var cartButton = _page.Locator(".cart-btn").First;
        await cartButton.ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Navigate to cart
        await _page.Locator(".cart-icon-link").ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        var cartItems = _page.Locator(".cart-item");
        await cartItems.First.WaitForAsync();
        var count = await cartItems.CountAsync();
        count.Should().BeGreaterThanOrEqualTo(1);
    }

    [Fact]
    public async Task AddToCart_FromProductDetail_AddsItem()
    {
        // Arrange - Go to product detail
        await _page.GotoAsync(BaseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        
        var viewButton = _page.Locator(".view-btn").First;
        await viewButton.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act
        var addButton = _page.Locator(".add-to-cart-btn");
        await addButton.ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Assert
        var badge = _page.Locator(".cart-badge");
        await badge.WaitForAsync();
        var badgeText = await badge.TextContentAsync();
        badgeText.Should().Be("1");
    }

    [Fact]
    public async Task QuantitySelector_IncreasesQuantity()
    {
        // Arrange - Add item to cart
        await _page.GotoAsync(BaseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator(".cart-btn").First.ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        
        // Navigate to cart
        await _page.GotoAsync($"{BaseUrl}/cart");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - Click increment button
        var incrementBtn = _page.Locator(".qty-btn.increment").First;
        await incrementBtn.ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Assert
        var qtyInput = _page.Locator(".qty-input").First;
        var value = await qtyInput.InputValueAsync();
        value.Should().Be("2");
    }

    [Fact]
    public async Task QuantitySelector_DecreasesQuantity()
    {
        // Arrange - Add item to cart with quantity 2
        await _page.GotoAsync(BaseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator(".cart-btn").First.ClickAsync();
        await _page.WaitForTimeoutAsync(300);
        await _page.Locator(".cart-btn").First.ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Navigate to cart
        await _page.GotoAsync($"{BaseUrl}/cart");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - Click decrement button
        var decrementBtn = _page.Locator(".qty-btn.decrement").First;
        await decrementBtn.ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Assert
        var qtyInput = _page.Locator(".qty-input").First;
        var value = await qtyInput.InputValueAsync();
        value.Should().Be("1");
    }

    [Fact]
    public async Task RemoveItem_RemovesFromCart()
    {
        // Arrange - Add two different products
        await _page.GotoAsync(BaseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        
        var cartButtons = _page.Locator(".cart-btn");
        await cartButtons.Nth(0).ClickAsync();
        await _page.WaitForTimeoutAsync(300);
        await cartButtons.Nth(1).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Navigate to cart
        await _page.GotoAsync($"{BaseUrl}/cart");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var initialCount = await _page.Locator(".cart-item").CountAsync();

        // Act - Remove first item
        var removeBtn = _page.Locator(".remove-btn").First;
        await removeBtn.ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Assert
        var finalCount = await _page.Locator(".cart-item").CountAsync();
        finalCount.Should().Be(initialCount - 1);
    }

    [Fact]
    public async Task ClearCart_RemovesAllItems()
    {
        // Arrange - Add items
        await _page.GotoAsync(BaseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator(".cart-btn").First.ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Navigate to cart
        await _page.GotoAsync($"{BaseUrl}/cart");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - Click clear cart and confirm
        _page.Dialog += (_, dialog) => dialog.AcceptAsync();
        await _page.Locator(".clear-btn").ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Assert - Should show empty state
        var emptyCart = _page.Locator(".empty-cart");
        await emptyCart.WaitForAsync();
    }

    [Fact]
    public async Task CartSummary_DisplaysCorrectTotals()
    {
        // Arrange - Add item
        await _page.GotoAsync(BaseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator(".cart-btn").First.ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Navigate to cart
        await _page.GotoAsync($"{BaseUrl}/cart");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert - Summary should be visible with values
        var summary = _page.Locator(".cart-summary");
        await summary.WaitForAsync();
        
        var summaryText = await summary.TextContentAsync();
        summaryText.Should().Contain("Subtotal");
        summaryText.Should().Contain("Tax");
        summaryText.Should().Contain("Total");
        summaryText.Should().Contain("$"); // Currency symbol
    }

    [Fact]
    public async Task Cart_PersistsOnPageRefresh()
    {
        // Arrange - Add item
        await _page.GotoAsync(BaseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator(".cart-btn").First.ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Get badge count before refresh
        var badgeBefore = await _page.Locator(".cart-badge").TextContentAsync();

        // Act - Refresh page
        await _page.ReloadAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert - Badge should still show same count
        var badgeAfter = await _page.Locator(".cart-badge").TextContentAsync();
        badgeAfter.Should().Be(badgeBefore);
    }
}
