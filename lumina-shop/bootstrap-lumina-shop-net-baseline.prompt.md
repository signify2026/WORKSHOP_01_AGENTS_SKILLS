---
mode: agent
description: Create the Lumina-Shop application from scratch — product catalog and category browsing across backend, UI, and automation. Cart feature is out of scope.
---

# Lumina-Shop — Baseline Product Catalog

## Overview

Build **Lumina-Shop**, an online lighting store, from scratch. The application lets customers browse a product catalog, filter by category and attributes, and view product details.

**Tech stack**: ASP.NET Core 10 backend · Angular 19 frontend · xUnit + Playwright test suite · CSV files for data (no database).

> **Constraint — Out of scope**: Shopping cart. Do **not** create any cart-related files, routes, components, or tests anywhere in the project.

> **Constraint — No NgModule**: The Angular frontend must use standalone components throughout. Do not use NgModule.

> **Constraint — HTTP calls through service only**: Angular components must never call `HttpClient` directly. All API calls go through a central `ProductService`.

---

## Execution Order

Work through phases **in sequence**. Each phase ends with a verification checklist — confirm every item before moving to the next phase. Within Phase 2, the three tracks (2A, 2B, 2C) are independent and can be worked on in parallel.

```
Phase 1  →  Phase 2A ─┐
                Phase 2B ─┼──  (parallel)  →  Phase 3  →  Phase 4
                Phase 2C ─┘
```

---

## Phase 1 — Repository Structure & Seed Data

> **Why first**: every other phase depends on the folder layout and the CSV data contract. Establish both before writing any code.

### Step 1.1 — Create the folder structure

The repository must follow this layout exactly:

```
lumina-shop/
├── lumina-backend/
│   ├── Data/
│   ├── Models/
│   ├── Services/
│   ├── Controllers/
│   └── Properties/
├── lumina-ui/
│   ├── public/images/products/
│   └── src/
│       ├── app/
│       │   ├── core/
│       │   ├── pages/catalog/
│       │   ├── pages/product-detail/
│       │   └── shared/
│       └── environments/
└── lumina-automation/
    ├── ApiTests/
    └── E2eTests/
```

### Step 1.2 — Create `categories.csv`

File path: `lumina-shop/lumina-backend/Data/categories.csv`

The file must have a header row followed by exactly **5 data rows**:

| id | name | slug | description |
|---|---|---|---|
| 1 | LED Bulbs | led-bulbs | Energy-efficient LED bulbs for every fixture |
| 2 | Floor Lamps | floor-lamps | Stylish floor lamps to brighten any room |
| 3 | Ceiling Lights | ceiling-lights | Statement ceiling fixtures and chandeliers |
| 4 | Outdoor Lighting | outdoor-lighting | Weather-resistant lights for exterior spaces |
| 5 | Smart Lighting | smart-lighting | App-controlled smart bulbs and lighting systems |

The `slug` values are the canonical identifiers used by the API filter (`?category=led-bulbs`).

### Step 1.3 — Create `products.csv`

File path: `lumina-shop/lumina-backend/Data/products.csv`

The file must have a header row followed by exactly **23 data rows** with these columns:

`id, categoryId, name, description, price, lumens, wattage, colourTemperatureKelvin, stockQuantity, imageUrl`

Data rules:
- `id`: integers 1–23, sequential, no gaps.
- `categoryId`: must be 1, 2, 3, 4, or 5.
- `price`: $4.99–$249.99.
- `lumens`: 200–5000.
- `wattage`: 4–150.
- `colourTemperatureKelvin`: 2700–6500.
- `stockQuantity`: exactly **2 rows must be 0** ("Out of Stock"); at least **3 rows must be 1–10** ("Low Stock").
- `imageUrl`: must be `/images/products/product-{id}.jpg` for every row (e.g. `/images/products/product-1.jpg`).

Product distribution across categories:

| categoryId | Category | Count | Product ids |
|---|---|---|---|
| 1 | LED Bulbs | 6 | 1–6 |
| 2 | Floor Lamps | 5 | 7–11 |
| 3 | Ceiling Lights | 4 | 12–15 |
| 4 | Outdoor Lighting | 4 | 16–19 |
| 5 | Smart Lighting | 4 | 20–23 |

Use realistic lighting product names — e.g. "Philips 10W LED A19", "Brightech Sparq Arc Floor Lamp", "Kichler Nolan 5-Light Chandelier".

### ✅ Phase 1 Verification

Before moving to Phase 2, confirm every item:

- [ ] `categories.csv` exists at the correct path and has exactly 6 lines (1 header + 5 data)
- [ ] `products.csv` exists at the correct path and has exactly 24 lines (1 header + 23 data)
- [ ] `products.csv` header contains all required column names
- [ ] Every row in `products.csv` has `imageUrl` set to `/images/products/product-{id}.jpg`
- [ ] Exactly 2 products have `stockQuantity = 0`; at least 3 have `stockQuantity` between 1 and 10

---

## Phase 2A — Backend API (`lumina-backend`)

> **Parallel track** — can be worked on at the same time as Phase 2B and 2C.

### What to build

Scaffold an **ASP.NET Core 10 Web API** project named `lumina-backend`. Remove any default sample controllers or models that the scaffold generates.

**Configuration requirements**:
- The backend must listen on `http://localhost:5166`.
- Enable CORS to allow requests from `http://localhost:4200` (the Angular dev server).
- Enable OpenAPI (Swagger) in the development environment only.
- All JSON responses must use camelCase property names.
- The CSV data service must be registered as a **singleton** — CSV files are read once at startup and cached for all requests. Do not re-read files on every request.

**Models to create** in `lumina-backend/Models/`:

| File | Purpose |
|---|---|
| `Category.cs` | Represents a category (id, name, slug, description) |
| `CategoryWithCount.cs` | Extends Category with a `productCount` integer |
| `Product.cs` | Represents a raw product row from CSV |
| `ProductDto.cs` | API response shape — includes all product fields plus computed `stockStatus` and a nested `category` object. Does **not** expose `categoryId` directly. |
| `ProductFilters.cs` | Holds all query-string filter parameters (keyword, category slug, price range, lumens range, page, pageSize) |
| `PagedResult<T>.cs` | Generic envelope with a `data` array and a `pagination` object (totalCount, page, pageSize, totalPages) |

**Service to create** in `lumina-backend/Services/`:
- `ICsvDataService` — defines methods to retrieve the full list of categories and products.
- `CsvDataService` — implements the interface. Reads `Data/categories.csv` and `Data/products.csv` once at startup and exposes them as read-only lists.

**Controllers to create** in `lumina-backend/Controllers/`:

`CategoriesController` — base route `/api/categories`:
- `GET /api/categories` → returns all 5 categories, each with its `productCount`.
- `GET /api/categories/{id}` → returns the matching category with `productCount`; returns `404` if not found.

`ProductsController` — base route `/api/products`:
- `GET /api/products` → accepts filter parameters as query string; returns a paged result envelope.
- `GET /api/products/{id}` → returns a single product with its nested category; returns `404` if not found.
- `GET /api/products/search` → alias for `GET /api/products` — accepts the same `q` query parameter and returns the same response shape.

**Filtering behaviour** (all filters are AND conditions):
- `q` — case-insensitive substring match on product name **or** description.
- `category` — exact match on the category `slug`.
- `minPrice` / `maxPrice` — inclusive price range.
- `minLumens` / `maxLumens` — inclusive lumens range.

**Pagination behaviour**:
- Default page size is **12**; maximum is **50**.
- Pagination is applied after all filters.
- `totalPages` is calculated from total filtered count and page size.

**Stock status** is computed from `stockQuantity`:

| stockQuantity | stockStatus |
|---|---|
| 0 | `"Out of Stock"` |
| 1–10 | `"Low Stock"` |
| ≥ 11 | `"In Stock"` |

**Error response format** for all `404` and `400` responses:
```json
{ "error": "Product with id '99' was not found." }
```

### ✅ Phase 2A Verification

Start the backend and confirm every item:

- [ ] Project builds with zero errors
- [ ] Backend starts and listens on `http://localhost:5166`
- [ ] `GET /api/categories` returns exactly 5 categories, each with a `productCount` field
- [ ] `GET /api/products` returns a response with a `data` array and a `pagination` object where `totalCount = 23`
- [ ] `GET /api/products?category=led-bulbs` returns `totalCount = 6`
- [ ] `GET /api/products?q=smart` returns only products with "smart" in the name or description
- [ ] `GET /api/products/1` returns a product with a `stockStatus` field and a nested `category` object
- [ ] `GET /api/products/9999` returns HTTP 404 with `{ "error": "..." }`
- [ ] `GET /api/products/search?q=led` returns the same shape as `GET /api/products?q=led`

---

## Phase 2B — Frontend SPA (`lumina-ui`)

> **Parallel track** — can be worked on at the same time as Phase 2A and 2C.

### What to build

Scaffold an **Angular 19** project named `lumina-ui` using standalone components (no NgModule). The dev server must run at `http://localhost:4200`.

**Proxy configuration**: configure the Angular dev server to forward all `/api/*` requests to `http://localhost:5166`. This avoids CORS issues during development.

**Environment files**: create `environment.ts` (development) and `environment.prod.ts` (production), each exporting an `apiBaseUrl`. In development, set `apiBaseUrl` to an empty string because the dev proxy handles routing.

**Core layer** — create in `src/app/core/`:
- `models.ts` — TypeScript interfaces matching the API contract: `Category`, `Product`, `PagedResult<T>`, `ProductFilters`.
- `product.service.ts` — an injectable service with three methods: `getProducts(filters)`, `getProduct(id)`, `getCategories()`. This is the **only** place `HttpClient` is used.

**App shell**:
- Route `/` loads the catalog page.
- Route `/products/:id` loads the product detail page.
- Any other route redirects to `/`.
- The root component renders a **header**, a `<router-outlet>`, and a **footer**.
- **Header** — shows the "LuminaShop" brand name and a "Products" navigation link. No cart icon or cart link.
- **Footer** — shows copyright text: `© 2025 LuminaShop. All rights reserved.`

**Catalog page** (`src/app/pages/catalog/`):

Filter panel:
- Category dropdown, populated dynamically from the API — first option is "All Categories".
- Keyword text input.
- Min/Max price inputs.
- Min/Max lumens inputs.
- "Apply Filters" button — calls the API with current values.
- "Clear Filters" button — resets all inputs and reloads with no filters.

Product grid:
- While data is loading, show a "Loading…" indicator.
- If no products match, show: `"No products found matching your criteria."`
- Otherwise, render a grid of product cards.

Pagination (below grid):
- "Previous" button (disabled on page 1).
- "Next" button (disabled on the last page).
- "Page X of Y" label between the buttons.

**Product card** (`src/app/shared/product-card/`):
- Accepts a single product as input.
- Displays: product image, name, category name, price (formatted as USD currency), lumens (e.g. "800 lm"), and a stock status badge.
- Stock status badge colours — use CSS classes, not inline styles: `Out of Stock` → red, `Low Stock` → amber, `In Stock` → green.
- Clicking the card navigates to `/products/{id}`.

**Product detail page** (`src/app/pages/product-detail/`):
- Reads the `id` parameter from the route.
- While loading: shows "Loading…".
- If the product is not found (API returns 404): shows "Product not found." with a "Back to Catalog" link.
- On success: shows the full product — image, name, category name, price, wattage, lumens, colour temperature (Kelvin), description, and a stock status badge using the same colour logic.
- A "Back to Catalog" link (pointing to `/`) is always visible at the top of the page.

### ✅ Phase 2B Verification

- [ ] `npm run build` completes with zero errors
- [ ] `ng serve` starts at `http://localhost:4200` with no console errors
- [ ] No file in `src/` uses `NgModule`
- [ ] No component or page file imports or injects `HttpClient` directly
- [ ] No file anywhere in the project references "cart" in any form

---

## Phase 2C — Product Images

> **Parallel track** — can be run at any time after the `public/images/products/` folder exists.

### What to do

Download one representative lighting photo per category from [Pexels](https://www.pexels.com) (free, no sign-in required for CDN access) and copy it to per-product filenames.

**Pexels photo IDs to use**:

| Category | Pexels photo ID | Covers product files |
|---|---|---|
| LED Bulbs | `1108572` | product-1.jpg through product-6.jpg |
| Floor Lamps | `1350789` | product-7.jpg through product-11.jpg |
| Ceiling Lights | `1805556` | product-12.jpg through product-15.jpg |
| Outdoor Lighting | `531407` | product-16.jpg through product-19.jpg |
| Smart Lighting | `267507` | product-20.jpg through product-23.jpg |

**Download URL pattern** for each photo:
```
https://images.pexels.com/photos/{id}/pexels-photo-{id}.jpeg?auto=compress&cs=tinysrgb&w=800&h=600&fit=crop
```

**Steps**:
1. Download each category photo and save it as `cat-{category}.jpg` in `lumina-ui/public/images/products/`.
2. Copy each category photo to the corresponding per-product filename (e.g. `cat-led.jpg` → `product-1.jpg`, `product-2.jpg`, … `product-6.jpg`).

The result must be 23 files named `product-1.jpg` through `product-23.jpg` in `lumina-ui/public/images/products/`. Angular's `public/` folder is served as static assets at the root, so the path `/images/products/product-1.jpg` in `products.csv` resolves correctly in both development and production.

### ✅ Phase 2C Verification

- [ ] `lumina-ui/public/images/products/` contains exactly `product-1.jpg` through `product-23.jpg`
- [ ] Every image file is at least 5 KB (a smaller file indicates a failed download)
- [ ] Opening any image directly in a browser shows a real lighting photo, not an error

---

## Phase 3 — Integration Smoke Test

> **Prerequisite**: Phases 2A, 2B, and 2C must all be complete and verified.

### What to do

Start both services in separate terminals and walk through the application in a browser.

- **Backend**: start `lumina-backend` and wait until it confirms it is listening on `http://localhost:5166`.
- **Frontend**: start `lumina-ui` with `npm start` and wait until the bundle is built and the dev server reports `http://localhost:4200`.

Open `http://localhost:4200` and verify every item in the table below. **Stop and fix any failing item before continuing to Phase 4.**

| # | What to check | Expected result |
|---|---|---|
| 1 | Catalog page loads | Product cards are visible in a grid |
| 2 | Product images | Each card shows a real photo — no broken image icons or placeholder text |
| 3 | Stock status badges | At least one "Out of Stock" (red) and one "Low Stock" (amber) badge are visible |
| 4 | Category filter | Select "LED Bulbs" → grid updates to show exactly 6 products |
| 5 | Keyword filter | Type "smart" → results narrow to Smart Lighting products |
| 6 | Clear filters | Click "Clear Filters" → all 23 products reload |
| 7 | Pagination | Page 1 shows 12 products; clicking "Next" shows the remaining products |
| 8 | Product detail | Click any product card → navigates to `/products/{id}` showing all product fields |
| 9 | Back to Catalog | Click "Back to Catalog" → returns to `/` with the grid |
| 10 | Unknown product | Navigate to `/products/9999` → page shows "Product not found." |
| 11 | No cart elements | Check the header and all pages — no cart icon, cart link, or cart text exists anywhere |

---

## Phase 4 — Automated Tests (`lumina-automation`)

> **Prerequisite**: Both backend (`http://localhost:5166`) and frontend (`http://localhost:4200`) must be running.

### What to build

Scaffold an **xUnit** test project named `lumina-automation` targeting .NET 10. Add the **Playwright .NET** package and install the Chromium browser binary after building.

Create four test files:

```
lumina-automation/
├── ApiTests/
│   ├── ProductsApiTests.cs
│   └── CategoriesApiTests.cs
└── E2eTests/
    ├── CatalogPageTests.cs
    └── ProductDetailPageTests.cs
```

**API integration tests** — use a plain `HttpClient` pointed at `http://localhost:5166`. The real backend must be running; do not spin up a test server.

**E2E tests** — use the Playwright .NET binding targeting **Chromium only**. Navigate to `http://localhost:4200`.

### Tests to write

**`ProductsApiTests.cs`**:

| Test name | What it verifies |
|---|---|
| `GetProducts_ReturnsPagedResult` | Response has a `data` array and a `pagination` object with `totalCount`, `page`, `pageSize`, `totalPages` |
| `GetProducts_DefaultPageSize_Is12` | Without a `pageSize` param, `pagination.pageSize == 12` |
| `GetProducts_FilterByCategory_ReturnsCorrectCount` | `?category=led-bulbs` → `pagination.totalCount == 6` |
| `GetProducts_FilterByKeyword_ReturnsMatches` | `?q=smart` → all returned products contain "smart" in name or description |
| `GetProducts_FilterByPriceRange_ReturnsCorrectProducts` | `?minPrice=10&maxPrice=50` → all returned products have price between 10 and 50 |
| `GetProducts_Search_AliasWorks` | `GET /api/products/search?q=led` returns the same response shape as `GET /api/products?q=led` |
| `GetProduct_KnownId_ReturnsProduct` | `GET /api/products/1` returns HTTP 200 with `id == 1` and a non-null `stockStatus` |
| `GetProduct_UnknownId_Returns404` | `GET /api/products/9999` returns HTTP 404 with a body containing an `error` field |
| `GetProduct_StockStatus_OutOfStock` | A product with `stockQuantity == 0` has `stockStatus == "Out of Stock"` |

**`CategoriesApiTests.cs`**:

| Test name | What it verifies |
|---|---|
| `GetCategories_Returns5Categories` | Response is an array of exactly 5 items |
| `GetCategories_EachHasProductCount` | Every category has a `productCount` greater than 0 |
| `GetCategories_TotalProductCount_Is23` | Sum of all `productCount` values equals 23 |
| `GetCategory_KnownId_ReturnsCategory` | `GET /api/categories/1` returns HTTP 200 with `slug == "led-bulbs"` |
| `GetCategory_UnknownId_Returns404` | `GET /api/categories/999` returns HTTP 404 with a body containing an `error` field |

**`CatalogPageTests.cs`**:

| Test name | What it verifies |
|---|---|
| `CatalogPage_Loads_ShowsProductCards` | Page has at least one visible product card element |
| `CatalogPage_CategoryFilter_UpdatesResults` | Select "LED Bulbs" from the dropdown and apply → product count changes |
| `CatalogPage_KeywordSearch_FiltersResults` | Enter "smart" and apply → at least one result is shown |
| `CatalogPage_Pagination_NextButton_Works` | Click "Next" → page number increments and new products appear |
| `CatalogPage_ProductCard_Click_NavigatesToDetail` | Click the first product card → URL changes to `/products/{number}` |

**`ProductDetailPageTests.cs`**:

| Test name | What it verifies |
|---|---|
| `ProductDetail_KnownId_ShowsProductInfo` | Navigate to `/products/1` → page contains the product name, price, and stock status |
| `ProductDetail_BackToCatalog_Link_Works` | Click "Back to Catalog" → URL returns to `/` |
| `ProductDetail_UnknownId_ShowsNotFound` | Navigate to `/products/9999` → page contains "not found" text |

### ✅ Phase 4 Verification

Run `dotnet test` with both services running and confirm:

- [ ] Test run completes with **0 failures** and **0 errors**
- [ ] All 17 tests show as "Passed" (or more if additional tests were added)
- [ ] No test is marked as skipped or commented out

If a test fails, read the failure message, fix the root cause in the backend or frontend, and re-run. Do not skip or disable a failing test to make the run pass.

---

## Final Acceptance Checklist

Every item must be confirmed before the work is considered complete.

**Data files**
- [ ] `lumina-backend/Data/categories.csv` — 5 data rows, all required columns present
- [ ] `lumina-backend/Data/products.csv` — 23 data rows, `imageUrl` follows `/images/products/product-{id}.jpg` pattern

**Images**
- [ ] `lumina-ui/public/images/products/` contains `product-1.jpg` through `product-23.jpg`, each ≥ 5 KB

**Backend**
- [ ] Project builds with 0 errors
- [ ] `GET /api/categories` → 5 items, each with `productCount`
- [ ] `GET /api/products` → `totalCount = 23`, pagination envelope present
- [ ] `GET /api/products?category=led-bulbs` → `totalCount = 6`
- [ ] `GET /api/products/1` → `stockStatus` field is present
- [ ] `GET /api/products/9999` → HTTP 404 with `{ "error": "..." }`

**Frontend**
- [ ] `npm run build` completes with 0 errors
- [ ] Catalog page loads at `http://localhost:4200` with product cards and real images
- [ ] Category filter, keyword search, clear filters, and pagination all work correctly
- [ ] Product detail page at `/products/1` shows all product fields
- [ ] `/products/9999` shows "Product not found."
- [ ] No cart-related text, icons, or links exist anywhere in the UI

**Tests**
- [ ] `dotnet test` → 0 failures, all 17 tests pass
- [ ] No tests are skipped or commented out

**Constraints**
- [ ] No file in the repository contains any cart-related code or text
- [ ] No `NgModule` exists in the Angular source
- [ ] No component or page file uses `HttpClient` directly

---

## Reference — API Contract

### Endpoints

| Method | Path | Description |
|---|---|---|
| GET | `/api/products` | List products with optional filters and pagination |
| GET | `/api/products/{id}` | Get a single product by id |
| GET | `/api/products/search?q=` | Keyword search — alias for `/api/products?q=` |
| GET | `/api/categories` | List all 5 categories with product counts |
| GET | `/api/categories/{id}` | Get a single category by id |

### Query parameters — `GET /api/products`

| Param | Type | Default | Description |
|---|---|---|---|
| `q` | string | — | Case-insensitive substring match on name OR description |
| `category` | string (slug) | — | Exact match on category slug |
| `minPrice` | decimal | — | Inclusive lower bound on price |
| `maxPrice` | decimal | — | Inclusive upper bound on price |
| `minLumens` | integer | — | Inclusive lower bound on lumens |
| `maxLumens` | integer | — | Inclusive upper bound on lumens |
| `page` | integer | `1` | 1-based page number |
| `pageSize` | integer | `12` | Items per page, max 50 |

### Product response shape

```json
{
  "id": 1,
  "name": "Philips 10W LED A19",
  "description": "A crisp daylight bulb ideal for reading lamps",
  "price": 9.99,
  "lumens": 800,
  "wattage": 10,
  "colourTemperatureKelvin": 5000,
  "stockQuantity": 120,
  "stockStatus": "In Stock",
  "imageUrl": "/images/products/product-1.jpg",
  "category": {
    "id": 1,
    "name": "LED Bulbs",
    "slug": "led-bulbs"
  }
}
```

### Paginated product list response shape

```json
{
  "data": [ /* array of product objects */ ],
  "pagination": {
    "totalCount": 23,
    "page": 1,
    "pageSize": 12,
    "totalPages": 2
  }
}
```

### Category response shape

```json
{
  "id": 1,
  "name": "LED Bulbs",
  "slug": "led-bulbs",
  "description": "Energy-efficient LED bulbs for every fixture",
  "productCount": 6
}
```

### Error response shape (all 404 and 400)

```json
{ "error": "Product with id '99' was not found." }
```

### Stock status logic

| `stockQuantity` | `stockStatus` |
|---|---|
| `0` | `"Out of Stock"` |
| `1–10` | `"Low Stock"` |
| `≥ 11` | `"In Stock"` |

---

## Reference — Repository Layout

```
lumina-shop/
├── lumina-backend/
│   ├── Data/
│   │   ├── categories.csv
│   │   └── products.csv
│   ├── Models/
│   │   ├── Category.cs
│   │   ├── CategoryWithCount.cs
│   │   ├── PagedResult.cs
│   │   ├── Product.cs
│   │   ├── ProductDto.cs
│   │   └── ProductFilters.cs
│   ├── Services/
│   │   ├── ICsvDataService.cs
│   │   └── CsvDataService.cs
│   ├── Controllers/
│   │   ├── CategoriesController.cs
│   │   └── ProductsController.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── lumina-backend.csproj
│   └── Program.cs
├── lumina-ui/
│   ├── public/
│   │   └── images/products/      ← product-1.jpg through product-23.jpg
│   ├── src/
│   │   ├── app/
│   │   │   ├── core/
│   │   │   │   ├── models.ts
│   │   │   │   └── product.service.ts
│   │   │   ├── pages/
│   │   │   │   ├── catalog/
│   │   │   │   │   └── catalog.component.ts
│   │   │   │   └── product-detail/
│   │   │   │       └── product-detail.component.ts
│   │   │   ├── shared/
│   │   │   │   ├── header/header.component.ts
│   │   │   │   ├── footer/footer.component.ts
│   │   │   │   └── product-card/product-card.component.ts
│   │   │   ├── app.component.ts
│   │   │   └── app.routes.ts
│   │   └── environments/
│   │       ├── environment.ts
│   │       └── environment.prod.ts
│   ├── proxy.conf.json
│   └── angular.json
└── lumina-automation/
    ├── ApiTests/
    │   ├── ProductsApiTests.cs
    │   └── CategoriesApiTests.cs
    ├── E2eTests/
    │   ├── CatalogPageTests.cs
    │   └── ProductDetailPageTests.cs
    └── lumina-automation.csproj
```
