# LUMINA-001: Shopping Cart Feature

## Story Overview

| Field | Value |
|-------|-------|
| **Type** | Feature |
| **Priority** | High |
| **Epic** | E-Commerce Core |
| **Story Points** | 13 |
| **Sprint** | Sprint 1 |
| **Status** | To Do |

## User Story

**As a** customer browsing the LuminaShop catalog  
**I want to** add products to a shopping cart and manage my selections  
**So that** I can purchase multiple items in a single transaction

## Description

Implement a full shopping cart system that allows users to add, update, and remove products from their cart. The cart should persist during the browser session and display real-time totals. This feature spans Backend API, Frontend UI, and Automation testing.

---

## Acceptance Criteria

### AC-1: Add to Cart
- [ ] User can add a product to cart from the catalog page
- [ ] User can add a product to cart from the product detail page
- [ ] Adding an existing product increases quantity instead of duplicating
- [ ] Success toast notification appears after adding item
- [ ] Cart icon shows updated item count

### AC-2: View Cart
- [ ] User can view cart contents via cart icon in header
- [ ] Cart displays: product image, name, unit price, quantity, line total
- [ ] Cart displays subtotal, estimated tax, and grand total
- [ ] Empty cart shows friendly message with "Continue Shopping" link

### AC-3: Update Cart
- [ ] User can increase/decrease quantity using +/- buttons
- [ ] User can enter quantity directly in input field
- [ ] Quantity changes update line total and cart total immediately
- [ ] Minimum quantity is 1 (use remove to delete)
- [ ] Maximum quantity is limited by available stock

### AC-4: Remove from Cart
- [ ] User can remove individual items with delete button
- [ ] Confirmation prompt before removing item
- [ ] User can clear entire cart with "Clear Cart" button

### AC-5: Cart Persistence
- [ ] Cart persists across page navigation
- [ ] Cart persists on browser refresh (session storage)
- [ ] Cart data syncs with backend for logged-in users (future)

---

## Technical Requirements

### Backend (lumina-backend)

#### New Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/cart` | Get current cart contents |
| `POST` | `/api/cart/items` | Add item to cart |
| `PUT` | `/api/cart/items/{productId}` | Update item quantity |
| `DELETE` | `/api/cart/items/{productId}` | Remove item from cart |
| `DELETE` | `/api/cart` | Clear entire cart |
| `GET` | `/api/cart/summary` | Get cart totals only |

#### New Models

```csharp
// Models/Cart.cs
public class Cart
{
    public string SessionId { get; set; }
    public List<CartItem> Items { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// Models/CartItem.cs
public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string ImageUrl { get; set; }
}

// Models/DTOs/CartDto.cs
public record CartDto(
    List<CartItemDto> Items,
    decimal Subtotal,
    decimal Tax,
    decimal Total,
    int ItemCount
);

// Models/DTOs/AddToCartDto.cs
public record AddToCartDto(int ProductId, int Quantity = 1);

// Models/DTOs/UpdateCartItemDto.cs
public record UpdateCartItemDto(int Quantity);
```

#### New Files to Create

| File | Description |
|------|-------------|
| `Controllers/CartController.cs` | Cart API endpoints |
| `Services/ICartService.cs` | Cart service interface |
| `Services/CartService.cs` | Cart business logic |
| `Repositories/ICartRepository.cs` | Cart data access interface |
| `Repositories/InMemoryCartRepository.cs` | In-memory cart storage |
| `Models/Cart.cs` | Cart entity |
| `Models/CartItem.cs` | Cart item entity |
| `Models/DTOs/CartDto.cs` | Cart response DTO |
| `Models/DTOs/AddToCartDto.cs` | Add to cart request |
| `Models/DTOs/UpdateCartItemDto.cs` | Update quantity request |

#### Business Rules

1. Validate product exists before adding to cart
2. Validate stock availability
3. Calculate tax at 8.25% (configurable)
4. Session-based cart (no auth required initially)

---

### Frontend (lumina-ui)

#### New Components

| Component | Location | Description |
|-----------|----------|-------------|
| `CartIconComponent` | `components/cart-icon/` | Header cart icon with badge |
| `CartPageComponent` | `pages/cart/` | Full cart page |
| `CartItemComponent` | `components/cart-item/` | Individual cart line item |
| `CartSummaryComponent` | `components/cart-summary/` | Totals sidebar |
| `AddToCartButtonComponent` | `components/add-to-cart-button/` | Reusable add button |
| `QuantitySelectorComponent` | `components/quantity-selector/` | +/- quantity control |

#### New Services

| Service | Description |
|---------|-------------|
| `CartService` | HTTP calls to cart API + local state |
| `CartStateService` | Signal-based cart state management |

#### New Routes

| Path | Component | Description |
|------|-----------|-------------|
| `/cart` | `CartPageComponent` | Shopping cart page |

#### State Management

```typescript
// services/cart-state.service.ts
export class CartStateService {
  private cartSignal = signal<Cart | null>(null);
  
  readonly cart = this.cartSignal.asReadonly();
  readonly itemCount = computed(() => this.cart()?.items.length ?? 0);
  readonly subtotal = computed(() => this.cart()?.subtotal ?? 0);
  readonly total = computed(() => this.cart()?.total ?? 0);
}
```

#### UI/UX Requirements

1. Cart icon in header (always visible)
2. Badge shows item count (hidden when 0)
3. Responsive cart page (mobile-friendly)
4. Loading states for async operations
5. Error handling with user-friendly messages
6. Toast notifications for cart actions

---

### Automation (lumina-automation)

#### Test Scenarios

| ID | Scenario | Priority |
|----|----------|----------|
| TC-001 | Add single product to empty cart | P0 |
| TC-002 | Add multiple products to cart | P0 |
| TC-003 | Add same product twice increases quantity | P0 |
| TC-004 | Update quantity using +/- buttons | P0 |
| TC-005 | Update quantity using direct input | P1 |
| TC-006 | Remove single item from cart | P0 |
| TC-007 | Clear entire cart | P1 |
| TC-008 | Cart persists on page refresh | P0 |
| TC-009 | Cart totals calculate correctly | P0 |
| TC-010 | Cannot add more than available stock | P1 |
| TC-011 | Empty cart displays correct message | P1 |
| TC-012 | Cart icon badge updates correctly | P1 |

#### Test Files to Create

| File | Description |
|------|-------------|
| `CartApiTests.cs` | Backend API integration tests |
| `CartPageTests.cs` | Frontend E2E tests with Playwright |
| `CartCalculationTests.cs` | Unit tests for cart calculations |

#### Sample Test Structure

```csharp
// CartApiTests.cs
public class CartApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task AddToCart_ValidProduct_ReturnsUpdatedCart()
    {
        // Arrange
        var request = new AddToCartDto(ProductId: 1, Quantity: 2);
        
        // Act
        var response = await _client.PostAsJsonAsync("/api/cart/items", request);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var cart = await response.Content.ReadFromJsonAsync<CartDto>();
        cart!.Items.Should().ContainSingle(i => i.ProductId == 1 && i.Quantity == 2);
    }
    
    [Fact]
    public async Task AddToCart_InvalidProduct_Returns404()
    {
        // ...
    }
}
```

```csharp
// CartPageTests.cs (Playwright)
public class CartPageTests : PageTest
{
    [Test]
    public async Task AddToCart_FromCatalog_ShowsInCart()
    {
        // Navigate to catalog
        await Page.GotoAsync("http://localhost:4200");
        
        // Add first product to cart
        await Page.Locator("[data-testid='add-to-cart-btn']").First.ClickAsync();
        
        // Verify cart badge shows 1
        await Expect(Page.Locator("[data-testid='cart-badge']")).ToHaveTextAsync("1");
        
        // Navigate to cart
        await Page.Locator("[data-testid='cart-icon']").ClickAsync();
        
        // Verify item in cart
        await Expect(Page.Locator("[data-testid='cart-item']")).ToHaveCountAsync(1);
    }
}
```

---

## Definition of Done

- [ ] All acceptance criteria met
- [ ] Backend API endpoints implemented and documented (Swagger)
- [ ] Frontend components created with proper styling
- [ ] Unit tests written (80% coverage minimum)
- [ ] E2E tests passing
- [ ] Code reviewed and approved
- [ ] No critical/high security vulnerabilities
- [ ] Documentation updated
- [ ] Demo ready

---

## Sub-Tasks

| ID | Task | Component | Estimate |
|----|------|-----------|----------|
| LUMINA-001-1 | Create Cart models and DTOs | Backend | 2h |
| LUMINA-001-2 | Implement CartRepository | Backend | 2h |
| LUMINA-001-3 | Implement CartService | Backend | 3h |
| LUMINA-001-4 | Create CartController with endpoints | Backend | 2h |
| LUMINA-001-5 | Write backend unit tests | Backend | 2h |
| LUMINA-001-6 | Create CartStateService | Frontend | 2h |
| LUMINA-001-7 | Create CartService (HTTP) | Frontend | 1h |
| LUMINA-001-8 | Build CartIcon component | Frontend | 1h |
| LUMINA-001-9 | Build CartPage component | Frontend | 3h |
| LUMINA-001-10 | Build CartItem component | Frontend | 2h |
| LUMINA-001-11 | Build QuantitySelector component | Frontend | 1h |
| LUMINA-001-12 | Build AddToCartButton component | Frontend | 1h |
| LUMINA-001-13 | Integrate cart into ProductCard | Frontend | 1h |
| LUMINA-001-14 | Integrate cart into ProductDetail | Frontend | 1h |
| LUMINA-001-15 | Write E2E tests | Automation | 3h |
| LUMINA-001-16 | Write API integration tests | Automation | 2h |

**Total Estimate:** ~29 hours

---

## Dependencies

- None (first e-commerce feature)

## Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| Session storage limits | Medium | Limit cart to 50 items max |
| Race conditions on quantity update | Low | Optimistic UI with error rollback |
| Stock changes between add and checkout | Medium | Re-validate stock at checkout |

---

## References

- [Product Model](../lumina-backend/LuminaBackend/Models/Product.cs)
- [ProductsController](../lumina-backend/LuminaBackend/Controllers/ProductsController.cs)
- [Angular Signals Guide](https://angular.io/guide/signals)
- [Playwright .NET](https://playwright.dev/dotnet/)
