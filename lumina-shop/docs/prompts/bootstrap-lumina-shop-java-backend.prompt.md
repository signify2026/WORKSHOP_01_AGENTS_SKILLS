---
mode: agent
description: Create the Lumina-Shop application from scratch — Java Spring Boot backend · Angular 19 frontend · JUnit 5 + Playwright Java automation. Cart feature is out of scope.
---

# Lumina-Shop — Baseline Product Catalog (Java Backend)

## Overview

Build **Lumina-Shop**, an online lighting store, from scratch. The application lets customers browse a product catalog, filter by category and attributes, and view product details.

**Tech stack**: Spring Boot 3 (Java 21) backend · Angular 19 frontend · JUnit 5 + REST Assured + Playwright Java test suite · CSV files for data (no database).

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
│   ├── src/
│   │   ├── main/
│   │   │   ├── java/com/luminashop/
│   │   │   │   ├── controller/
│   │   │   │   ├── model/
│   │   │   │   └── service/
│   │   │   └── resources/
│   │   │       └── data/
│   │   └── test/java/com/luminashop/
│   └── pom.xml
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
    ├── src/test/java/com/luminashop/
    │   ├── api/
    │   └── e2e/
    └── pom.xml
```

### Step 1.2 — Create `categories.csv`

File path: `lumina-shop/lumina-backend/src/main/resources/data/categories.csv`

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

File path: `lumina-shop/lumina-backend/src/main/resources/data/products.csv`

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

Scaffold a **Spring Boot 3** project using **Java 21** and **Maven**, named `lumina-backend`. Use Spring Initializr conventions. Remove any demo/sample classes that the scaffold generates.

**Project coordinates**:
- Group ID: `com.luminashop`
- Artifact ID: `lumina-backend`
- Package: `com.luminashop`
- Java version: 21
- Spring Boot version: 3.3 or later

**Maven dependencies to include**:
- `spring-boot-starter-web` — REST controllers and embedded Tomcat
- `spring-boot-starter-validation` — bean validation for query parameters
- `springdoc-openapi-starter-webmvc-ui` — OpenAPI / Swagger UI (version 2.x, compatible with Spring Boot 3)
- `opencsv` — CSV file parsing (version 5.x)

**Configuration requirements** in `src/main/resources/application.properties`:
- The backend must listen on `http://localhost:8080`.
- All JSON responses must use camelCase property names (Jackson default — no extra config needed).
- Enable CORS globally to allow requests from `http://localhost:4200`.
- The CSV data service must be a **singleton Spring bean** — CSV files are read once at startup and cached. Do not re-read files on every request.

**Models to create** in `com.luminashop.model`:

| Class | Purpose |
|---|---|
| `Category` | Represents a category (id, name, slug, description) — use a Java record or class with getters |
| `CategoryWithCount` | Extends or wraps Category, adds `productCount` integer |
| `Product` | Represents a raw product row from CSV |
| `ProductDto` | API response shape — all product fields plus computed `stockStatus` string and a nested `Category` object. Does **not** expose `categoryId` directly. |
| `ProductFilters` | Holds all query-string filter parameters (q, category, minPrice, maxPrice, minLumens, maxLumens, page, pageSize) |
| `PagedResult<T>` | Generic envelope with a `data` list and a nested `PaginationMeta` object (totalCount, page, pageSize, totalPages) |

**Service layer** in `com.luminashop.service`:
- `CsvDataService` interface — defines methods to retrieve the full list of categories and products.
- `CsvDataServiceImpl` — annotated with `@Service`. Reads `data/categories.csv` and `data/products.csv` from the classpath once at startup (use `ClassPathResource` or `getResourceAsStream`). Stores parsed lists in private final fields.

**Controllers** in `com.luminashop.controller`:

`CategoriesController` — base route `/api/categories`, annotated with `@RestController` and `@RequestMapping`:
- `GET /api/categories` → returns a list of all 5 categories, each with its `productCount`.
- `GET /api/categories/{id}` → returns the matching `CategoryWithCount`; returns `404` if not found.

`ProductsController` — base route `/api/products`:
- `GET /api/products` → accepts `ProductFilters` as `@ModelAttribute`; returns `PagedResult<ProductDto>`.
- `GET /api/products/{id}` → returns a single `ProductDto`; returns `404` if not found.
- `GET /api/products/search` → mapped with `@GetMapping("search")`; accepts the same `q` parameter and returns the same `PagedResult<ProductDto>` shape.

**Filtering behaviour** (all filters are AND conditions):
- `q` — case-insensitive substring match on product name **or** description.
- `category` — exact match on the category `slug`.
- `minPrice` / `maxPrice` — inclusive price range.
- `minLumens` / `maxLumens` — inclusive lumens range.

**Pagination behaviour**:
- Default page size is **12**; maximum is **50**.
- `page` is 1-based.
- Pagination is applied after all filters.
- `totalPages` is calculated from total filtered count and page size using ceiling division.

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
Return this as a `ResponseEntity<Map<String, String>>` with the appropriate HTTP status — do not use Spring's default `ProblemDetail` format.

**CORS configuration**: configure a global `WebMvcConfigurer` bean (or use `@CrossOrigin` on each controller) to allow origin `http://localhost:4200` with all HTTP methods and headers.

**OpenAPI / Swagger UI**: SpringDoc auto-configures Swagger UI at `http://localhost:8080/swagger-ui.html` when `springdoc-openapi-starter-webmvc-ui` is on the classpath — no additional configuration is required beyond adding the dependency.

### ✅ Phase 2A Verification

Start the backend (`mvn spring-boot:run` from `lumina-backend/`) and confirm every item:

- [ ] Project builds with zero errors (`mvn package -DskipTests` succeeds)
- [ ] Backend starts and listens on `http://localhost:8080`
- [ ] Swagger UI is reachable at `http://localhost:8080/swagger-ui.html`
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

**Proxy configuration**: configure the Angular dev server to forward all `/api/*` requests to `http://localhost:8080` (the Spring Boot backend). This avoids CORS issues during development.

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

- **Backend**: run `mvn spring-boot:run` from `lumina-backend/` and wait until the console shows "Started LuminaBackendApplication on port 8080".
- **Frontend**: run `npm start` from `lumina-ui/` and wait until the bundle is built and the dev server reports `http://localhost:4200`.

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

> **Prerequisite**: Both backend (`http://localhost:8080`) and frontend (`http://localhost:4200`) must be running.

### What to build

Create a **Maven** project named `lumina-automation` using **Java 21**. This project contains both API integration tests and browser-based E2E tests.

**Project coordinates**:
- Group ID: `com.luminashop`
- Artifact ID: `lumina-automation`
- Java version: 21

**Maven dependencies to include**:
- `junit-jupiter` (JUnit 5) — test framework
- `rest-assured` — HTTP client DSL for API tests (version 5.x)
- `jackson-databind` — JSON deserialization for API test assertions
- `com.microsoft.playwright:playwright` — Playwright Java for browser E2E tests
- `maven-surefire-plugin` version 3.x — required for JUnit 5 test discovery

Create four test files under `src/test/java/com/luminashop/`:

```
lumina-automation/src/test/java/com/luminashop/
├── api/
│   ├── ProductsApiTests.java
│   └── CategoriesApiTests.java
└── e2e/
    ├── CatalogPageTests.java
    └── ProductDetailPageTests.java
```

**API integration tests** — use REST Assured with `baseURI = "http://localhost:8080"`. The real backend must be running; do not use a mock server.

**E2E tests** — use the Playwright Java binding. Create a `Playwright` instance and launch **Chromium** only. Navigate to `http://localhost:4200`. Create and close the browser in `@BeforeEach` / `@AfterEach` methods.

**Playwright browser installation**: after the project builds, install the Chromium binary by running the Playwright CLI. This is typically done once by executing the `install` command via the Playwright driver JAR.

### Tests to write

**`ProductsApiTests.java`**:

| Test name | What it verifies |
|---|---|
| `getProducts_returnsPagedResult` | Response body has a `data` array and a `pagination` object with `totalCount`, `page`, `pageSize`, `totalPages` |
| `getProducts_defaultPageSize_is12` | Without a `pageSize` param, `pagination.pageSize == 12` |
| `getProducts_filterByCategory_returnsCorrectCount` | `?category=led-bulbs` → `pagination.totalCount == 6` |
| `getProducts_filterByKeyword_returnsMatches` | `?q=smart` → all returned products contain "smart" in name or description |
| `getProducts_filterByPriceRange_returnsCorrectProducts` | `?minPrice=10&maxPrice=50` → all returned products have price between 10 and 50 |
| `getProducts_search_aliasWorks` | `GET /api/products/search?q=led` returns the same response shape as `GET /api/products?q=led` |
| `getProduct_knownId_returnsProduct` | `GET /api/products/1` returns HTTP 200 with `id == 1` and a non-null `stockStatus` |
| `getProduct_unknownId_returns404` | `GET /api/products/9999` returns HTTP 404 with a body containing an `error` field |
| `getProduct_stockStatus_outOfStock` | A product with `stockQuantity == 0` has `stockStatus == "Out of Stock"` |

**`CategoriesApiTests.java`**:

| Test name | What it verifies |
|---|---|
| `getCategories_returns5Categories` | Response body is an array of exactly 5 items |
| `getCategories_eachHasProductCount` | Every category has a `productCount` greater than 0 |
| `getCategories_totalProductCount_is23` | Sum of all `productCount` values equals 23 |
| `getCategory_knownId_returnsCategory` | `GET /api/categories/1` returns HTTP 200 with `slug == "led-bulbs"` |
| `getCategory_unknownId_returns404` | `GET /api/categories/999` returns HTTP 404 with a body containing an `error` field |

**`CatalogPageTests.java`**:

| Test name | What it verifies |
|---|---|
| `catalogPage_loads_showsProductCards` | Page has at least one visible product card element |
| `catalogPage_categoryFilter_updatesResults` | Select "LED Bulbs" from the dropdown and apply → product count changes |
| `catalogPage_keywordSearch_filtersResults` | Enter "smart" and apply → at least one result is shown |
| `catalogPage_pagination_nextButton_works` | Click "Next" → page number increments and new products appear |
| `catalogPage_productCard_click_navigatesToDetail` | Click the first product card → URL changes to `/products/{number}` |

**`ProductDetailPageTests.java`**:

| Test name | What it verifies |
|---|---|
| `productDetail_knownId_showsProductInfo` | Navigate to `/products/1` → page contains the product name, price, and stock status |
| `productDetail_backToCatalog_link_works` | Click "Back to Catalog" → URL returns to `/` |
| `productDetail_unknownId_showsNotFound` | Navigate to `/products/9999` → page contains "not found" text |

### ✅ Phase 4 Verification

Run `mvn test` from `lumina-automation/` with both services running and confirm:

- [ ] Test run completes with **0 failures** and **0 errors**
- [ ] All 17 tests show as "Tests run: 17, Failures: 0, Errors: 0" (or more if additional tests were added)
- [ ] No test is marked as skipped (`@Disabled`) or commented out

If a test fails, read the failure message, fix the root cause in the backend or frontend, and re-run. Do not disable a failing test to make the run pass.

---

## Final Acceptance Checklist

Every item must be confirmed before the work is considered complete.

**Data files**
- [ ] `lumina-backend/src/main/resources/data/categories.csv` — 5 data rows, all required columns present
- [ ] `lumina-backend/src/main/resources/data/products.csv` — 23 data rows, `imageUrl` follows `/images/products/product-{id}.jpg` pattern

**Images**
- [ ] `lumina-ui/public/images/products/` contains `product-1.jpg` through `product-23.jpg`, each ≥ 5 KB

**Backend**
- [ ] `mvn package -DskipTests` succeeds with 0 errors
- [ ] `GET /api/categories` → 5 items, each with `productCount`
- [ ] `GET /api/products` → `totalCount = 23`, pagination envelope present
- [ ] `GET /api/products?category=led-bulbs` → `totalCount = 6`
- [ ] `GET /api/products/1` → `stockStatus` field is present
- [ ] `GET /api/products/9999` → HTTP 404 with `{ "error": "..." }`
- [ ] Swagger UI accessible at `http://localhost:8080/swagger-ui.html`

**Frontend**
- [ ] `npm run build` completes with 0 errors
- [ ] Catalog page loads at `http://localhost:4200` with product cards and real images
- [ ] Category filter, keyword search, clear filters, and pagination all work correctly
- [ ] Product detail page at `/products/1` shows all product fields
- [ ] `/products/9999` shows "Product not found."
- [ ] No cart-related text, icons, or links exist anywhere in the UI

**Tests**
- [ ] `mvn test` → 0 failures, all 17 tests pass
- [ ] No tests are skipped or commented out

**Constraints**
- [ ] No file in the repository contains any cart-related code or text
- [ ] No `NgModule` exists in the Angular source
- [ ] No component or page file uses `HttpClient` directly

---

## Reference — API Contract

The Java backend exposes the **exact same REST API** as the .NET version. The Angular frontend and automation tests connect to this same contract regardless of which backend is used.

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
├── lumina-backend/                         ← Spring Boot project
│   ├── src/
│   │   ├── main/
│   │   │   ├── java/com/luminashop/
│   │   │   │   ├── LuminaBackendApplication.java
│   │   │   │   ├── controller/
│   │   │   │   │   ├── CategoriesController.java
│   │   │   │   │   └── ProductsController.java
│   │   │   │   ├── model/
│   │   │   │   │   ├── Category.java
│   │   │   │   │   ├── CategoryWithCount.java
│   │   │   │   │   ├── PagedResult.java
│   │   │   │   │   ├── PaginationMeta.java
│   │   │   │   │   ├── Product.java
│   │   │   │   │   ├── ProductDto.java
│   │   │   │   │   └── ProductFilters.java
│   │   │   │   └── service/
│   │   │   │       ├── CsvDataService.java
│   │   │   │       └── CsvDataServiceImpl.java
│   │   │   └── resources/
│   │   │       ├── application.properties
│   │   │       └── data/
│   │   │           ├── categories.csv
│   │   │           └── products.csv
│   │   └── test/java/com/luminashop/
│   └── pom.xml
├── lumina-ui/                              ← Angular project (identical to .NET version)
│   ├── public/
│   │   └── images/products/               ← product-1.jpg through product-23.jpg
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
│   ├── proxy.conf.json                    ← proxies /api/* to http://localhost:8080
│   └── angular.json
└── lumina-automation/                      ← JUnit 5 + REST Assured + Playwright Java
    ├── src/test/java/com/luminashop/
    │   ├── api/
    │   │   ├── ProductsApiTests.java
    │   │   └── CategoriesApiTests.java
    │   └── e2e/
    │       ├── CatalogPageTests.java
    │       └── ProductDetailPageTests.java
    └── pom.xml
```

---

## Reference — Key Differences from the .NET Version

| Aspect | .NET Version | Java Version |
|---|---|---|
| Backend framework | ASP.NET Core 10 | Spring Boot 3 (Java 21) |
| Build tool | `dotnet` CLI / `.csproj` | Maven / `pom.xml` |
| Backend port | `http://localhost:5166` | `http://localhost:8080` |
| CSV parsing | `File.ReadAllLines` (built-in) | OpenCSV (`CsvReader`) |
| CORS config | `builder.Services.AddCors(...)` | `WebMvcConfigurer` bean |
| OpenAPI UI | MapOpenApi() → `/openapi/...` | SpringDoc → `/swagger-ui.html` |
| Start command | `dotnet run` | `mvn spring-boot:run` |
| Test framework | xUnit + Playwright .NET | JUnit 5 + REST Assured + Playwright Java |
| Test run command | `dotnet test` | `mvn test` |
| Angular proxy target | `http://localhost:5166` | `http://localhost:8080` |
| Frontend & images | Identical | Identical |
| API contract (JSON) | Identical | Identical |
