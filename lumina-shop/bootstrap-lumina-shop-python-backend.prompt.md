---
mode: agent
description: Create the Lumina-Shop application from scratch — Python FastAPI backend · Angular 19 frontend · pytest + Playwright Python automation. Cart feature is out of scope.
---

# Lumina-Shop — Baseline Product Catalog (Python Backend)

## Overview

Build **Lumina-Shop**, an online lighting store, from scratch. The application lets customers browse a product catalog, filter by category and attributes, and view product details.

**Tech stack**: FastAPI (Python 3.12) backend · Angular 19 frontend · pytest + httpx + Playwright Python test suite · CSV files for data (no database).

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
│   ├── app/
│   │   ├── models/
│   │   ├── routers/
│   │   └── services/
│   ├── data/
│   └── requirements.txt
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
    ├── api/
    ├── e2e/
    └── requirements.txt
```

### Step 1.2 — Create `categories.csv`

File path: `lumina-shop/lumina-backend/data/categories.csv`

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

File path: `lumina-shop/lumina-backend/data/products.csv`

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

Create a **FastAPI** application inside the `lumina-backend/` folder using **Python 3.12**. Use a virtual environment to isolate dependencies.

**`requirements.txt`** must include:
- `fastapi` — web framework
- `uvicorn[standard]` — ASGI server
- `pydantic` — data validation and response models (version 2.x, bundled with FastAPI)

No third-party CSV library is needed — use Python's built-in `csv` module.

**Project files to create** under `lumina-backend/`:

```
lumina-backend/
├── app/
│   ├── __init__.py
│   ├── main.py              ← FastAPI app instance, CORS, router registration
│   ├── models/
│   │   ├── __init__.py
│   │   ├── category.py      ← Pydantic models for categories
│   │   └── product.py       ← Pydantic models for products
│   ├── routers/
│   │   ├── __init__.py
│   │   ├── categories.py    ← /api/categories routes
│   │   └── products.py      ← /api/products routes
│   └── services/
│       ├── __init__.py
│       └── csv_data_service.py
├── data/
│   ├── categories.csv
│   └── products.csv
└── requirements.txt
```

**Configuration requirements**:
- The backend must listen on `http://localhost:8000`.
- Enable CORS using FastAPI's `CORSMiddleware` to allow origin `http://localhost:4200` with all methods and headers.
- FastAPI auto-generates OpenAPI docs at `http://localhost:8000/docs` — no extra configuration is needed.
- All JSON responses must use camelCase field names. Configure Pydantic models with `model_config = ConfigDict(populate_by_name=True)` and use `alias_generator = to_camel` (from `pydantic.alias_generators`) so Python `snake_case` fields are serialised as `camelCase` in JSON.
- The CSV data service must be a **module-level singleton** — load both CSV files once at application startup using FastAPI's `lifespan` context manager and store the parsed data in module-level variables. Do not re-read files on every request.

**Pydantic models** in `app/models/`:

`category.py`:
- `Category` — fields: `id`, `name`, `slug`, `description`
- `CategoryWithCount` — extends `Category` with `product_count` (serialised as `productCount`)

`product.py`:
- `Product` — raw CSV row fields: `id`, `category_id`, `name`, `description`, `price`, `lumens`, `wattage`, `colour_temperature_kelvin`, `stock_quantity`, `image_url`
- `ProductDto` — API response model: all product fields (excluding `category_id`) plus computed `stock_status` string and a nested `Category` object
- `ProductFilters` — query parameter model using `Query()` defaults: `q`, `category`, `min_price`, `max_price`, `min_lumens`, `max_lumens`, `page` (default 1), `page_size` (default 12)
- `PaginationMeta` — `total_count`, `page`, `page_size`, `total_pages`
- `PagedResult` — generic model with `data: list[T]` and `pagination: PaginationMeta`

**Service** in `app/services/csv_data_service.py`:
- A class or module with two functions: `get_categories()` and `get_products()`, both returning cached lists.
- Load CSV files from a path relative to the project root using `pathlib.Path`. The path must resolve correctly regardless of the working directory the server is started from.
- Parse all numeric CSV fields (id, categoryId, price, lumens, wattage, colourTemperatureKelvin, stockQuantity) to their correct Python types (`int` or `float`) when loading.

**Routers** in `app/routers/`:

`categories.py` — prefix `/api/categories`:
- `GET /api/categories` → returns a list of all 5 `CategoryWithCount` objects. Product count per category is derived by counting products whose `categoryId` matches.
- `GET /api/categories/{id}` → returns a single `CategoryWithCount`; raises `HTTPException(status_code=404)` with `{"error": "Category with id '{id}' was not found."}` if not found.

`products.py` — prefix `/api/products`:
- `GET /api/products` → accepts `ProductFilters` as query parameters; returns `PagedResult[ProductDto]`.
- `GET /api/products/search` → same handler as `GET /api/products`, accepting the same `q` parameter. Register this route **before** `GET /api/products/{id}` to prevent routing conflicts.
- `GET /api/products/{id}` → returns a single `ProductDto`; raises `HTTPException(status_code=404)` with `{"error": "Product with id '{id}' was not found."}` if not found.

**`app/main.py`**:
- Create the `FastAPI` app instance with a title and description.
- Register `CORSMiddleware` allowing origin `http://localhost:4200`.
- Register both routers with their prefixes.
- Use the `lifespan` parameter to load CSV data at startup.

**Filtering behaviour** (all filters are AND conditions):
- `q` — case-insensitive substring match on product name **or** description.
- `category` — exact match on the category `slug`.
- `min_price` / `max_price` — inclusive price range.
- `min_lumens` / `max_lumens` — inclusive lumens range.

**Pagination behaviour**:
- Default page size is **12**; maximum is **50** (clamp if exceeded).
- Pagination is applied after all filters using list slicing.
- `total_pages` uses ceiling division: `math.ceil(total_count / page_size)`.

**Stock status** is computed from `stock_quantity`:

| stock_quantity | stock_status |
|---|---|
| 0 | `"Out of Stock"` |
| 1–10 | `"Low Stock"` |
| ≥ 11 | `"In Stock"` |

**Error response format** for all `404` and `400` responses:
```json
{ "error": "Product with id '99' was not found." }
```
Use `raise HTTPException(status_code=404, detail={"error": "..."})` — FastAPI serialises the `detail` dict directly to JSON.

**Start command**: `uvicorn app.main:app --reload --host 127.0.0.1 --port 8000` run from inside the `lumina-backend/` folder with the virtual environment activated.

### ✅ Phase 2A Verification

Start the backend and confirm every item:

- [ ] All packages install without errors (`pip install -r requirements.txt`)
- [ ] Backend starts with no errors and listens on `http://localhost:8000`
- [ ] Swagger UI is accessible at `http://localhost:8000/docs`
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

**Proxy configuration**: configure the Angular dev server to forward all `/api/*` requests to `http://localhost:8000` (the FastAPI backend). This avoids CORS issues during development.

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

- **Backend**: activate the virtual environment, then run `uvicorn app.main:app --reload --host 127.0.0.1 --port 8000` from the `lumina-backend/` folder. Wait until the console shows "Application startup complete."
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

> **Prerequisite**: Both backend (`http://localhost:8000`) and frontend (`http://localhost:4200`) must be running.

### What to build

Create a **pytest** project in `lumina-automation/` using **Python 3.12** with its own virtual environment and `requirements.txt`.

**`requirements.txt`** must include:
- `pytest` — test runner
- `httpx` — async-capable HTTP client for API tests
- `pytest-asyncio` — async test support (if using async httpx calls)
- `playwright` — browser automation for E2E tests
- `pytest-playwright` — pytest plugin for Playwright

After installing, run `playwright install chromium` to download the Chromium browser binary.

Create these files:

```
lumina-automation/
├── api/
│   ├── __init__.py
│   ├── test_products_api.py
│   └── test_categories_api.py
├── e2e/
│   ├── __init__.py
│   ├── test_catalog_page.py
│   └── test_product_detail_page.py
├── conftest.py
└── requirements.txt
```

**`conftest.py`**: define shared fixtures:
- `base_url` fixture returning `"http://localhost:8000"` for API tests.
- `ui_base_url` fixture returning `"http://localhost:4200"` for E2E tests.
- A shared `httpx.Client` fixture (session-scoped) for API tests.

**API tests** — use `httpx.Client` with `base_url="http://localhost:8000"`. The real backend must be running; do not mock the server.

**E2E tests** — use `pytest-playwright`'s built-in `page` fixture (Chromium). Navigate to `http://localhost:4200`.

### Tests to write

**`test_products_api.py`**:

| Test function | What it verifies |
|---|---|
| `test_get_products_returns_paged_result` | Response has a `data` array and a `pagination` object with `totalCount`, `page`, `pageSize`, `totalPages` |
| `test_get_products_default_page_size_is_12` | Without a `pageSize` param, `pagination.pageSize == 12` |
| `test_get_products_filter_by_category_returns_correct_count` | `?category=led-bulbs` → `pagination.totalCount == 6` |
| `test_get_products_filter_by_keyword_returns_matches` | `?q=smart` → all returned products contain "smart" in name or description |
| `test_get_products_filter_by_price_range_returns_correct_products` | `?minPrice=10&maxPrice=50` → all returned products have price between 10 and 50 |
| `test_get_products_search_alias_works` | `GET /api/products/search?q=led` returns the same response shape as `GET /api/products?q=led` |
| `test_get_product_known_id_returns_product` | `GET /api/products/1` returns HTTP 200 with `id == 1` and a non-null `stockStatus` |
| `test_get_product_unknown_id_returns_404` | `GET /api/products/9999` returns HTTP 404 with a body containing an `error` field |
| `test_get_product_stock_status_out_of_stock` | A product with `stockQuantity == 0` has `stockStatus == "Out of Stock"` |

**`test_categories_api.py`**:

| Test function | What it verifies |
|---|---|
| `test_get_categories_returns_5_categories` | Response body is a list of exactly 5 items |
| `test_get_categories_each_has_product_count` | Every category has a `productCount` greater than 0 |
| `test_get_categories_total_product_count_is_23` | Sum of all `productCount` values equals 23 |
| `test_get_category_known_id_returns_category` | `GET /api/categories/1` returns HTTP 200 with `slug == "led-bulbs"` |
| `test_get_category_unknown_id_returns_404` | `GET /api/categories/999` returns HTTP 404 with a body containing an `error` field |

**`test_catalog_page.py`**:

| Test function | What it verifies |
|---|---|
| `test_catalog_page_loads_shows_product_cards` | Page has at least one visible product card element |
| `test_catalog_page_category_filter_updates_results` | Select "LED Bulbs" from the dropdown and apply → product count changes |
| `test_catalog_page_keyword_search_filters_results` | Enter "smart" and apply → at least one result is shown |
| `test_catalog_page_pagination_next_button_works` | Click "Next" → page number increments and new products appear |
| `test_catalog_page_product_card_click_navigates_to_detail` | Click the first product card → URL changes to `/products/{number}` |

**`test_product_detail_page.py`**:

| Test function | What it verifies |
|---|---|
| `test_product_detail_known_id_shows_product_info` | Navigate to `/products/1` → page contains the product name, price, and stock status |
| `test_product_detail_back_to_catalog_link_works` | Click "Back to Catalog" → URL returns to `/` |
| `test_product_detail_unknown_id_shows_not_found` | Navigate to `/products/9999` → page contains "not found" text |

### ✅ Phase 4 Verification

Run `pytest` from `lumina-automation/` with both services running and confirm:

- [ ] Test run completes with **0 failures** and **0 errors**
- [ ] All 17 tests show as "17 passed" (or more if additional tests were added)
- [ ] No test is marked with `@pytest.mark.skip` or commented out

If a test fails, read the failure message, fix the root cause in the backend or frontend, and re-run. Do not skip or disable a failing test to make the run pass.

---

## Final Acceptance Checklist

Every item must be confirmed before the work is considered complete.

**Data files**
- [ ] `lumina-backend/data/categories.csv` — 5 data rows, all required columns present
- [ ] `lumina-backend/data/products.csv` — 23 data rows, `imageUrl` follows `/images/products/product-{id}.jpg` pattern

**Images**
- [ ] `lumina-ui/public/images/products/` contains `product-1.jpg` through `product-23.jpg`, each ≥ 5 KB

**Backend**
- [ ] `pip install -r requirements.txt` completes with no errors
- [ ] Backend starts and listens on `http://localhost:8000`
- [ ] Swagger UI is accessible at `http://localhost:8000/docs`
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
- [ ] `pytest` → 0 failures, all 17 tests pass
- [ ] No tests are skipped or commented out

**Constraints**
- [ ] No file in the repository contains any cart-related code or text
- [ ] No `NgModule` exists in the Angular source
- [ ] No component or page file uses `HttpClient` directly

---

## Reference — API Contract

The Python backend exposes the **exact same REST API** as the .NET and Java versions. The Angular frontend and automation tests connect to this same contract regardless of which backend is used.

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
├── lumina-backend/                           ← FastAPI project
│   ├── app/
│   │   ├── __init__.py
│   │   ├── main.py
│   │   ├── models/
│   │   │   ├── __init__.py
│   │   │   ├── category.py
│   │   │   └── product.py
│   │   ├── routers/
│   │   │   ├── __init__.py
│   │   │   ├── categories.py
│   │   │   └── products.py
│   │   └── services/
│   │       ├── __init__.py
│   │       └── csv_data_service.py
│   ├── data/
│   │   ├── categories.csv
│   │   └── products.csv
│   └── requirements.txt
├── lumina-ui/                                ← Angular project (identical to .NET version)
│   ├── public/
│   │   └── images/products/                  ← product-1.jpg through product-23.jpg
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
│   ├── proxy.conf.json                       ← proxies /api/* to http://localhost:8000
│   └── angular.json
└── lumina-automation/                        ← pytest + httpx + Playwright Python
    ├── api/
    │   ├── __init__.py
    │   ├── test_products_api.py
    │   └── test_categories_api.py
    ├── e2e/
    │   ├── __init__.py
    │   ├── test_catalog_page.py
    │   └── test_product_detail_page.py
    ├── conftest.py
    └── requirements.txt
```

---

## Reference — Key Differences from the .NET and Java Versions

| Aspect | .NET Version | Java Version | Python Version |
|---|---|---|---|
| Backend framework | ASP.NET Core 10 | Spring Boot 3 | FastAPI |
| Language | C# | Java 21 | Python 3.12 |
| Build tool | `dotnet` CLI / `.csproj` | Maven / `pom.xml` | pip / `requirements.txt` |
| Backend port | `http://localhost:5166` | `http://localhost:8080` | `http://localhost:8000` |
| Data models | C# classes / records | Java records / classes | Pydantic models |
| CSV parsing | Built-in `File.ReadAllLines` | OpenCSV library | Built-in `csv` module |
| CORS config | `AddCors` + `UseCors` | `WebMvcConfigurer` bean | `CORSMiddleware` |
| OpenAPI UI | `/openapi/...` | `/swagger-ui.html` | `/docs` (auto) |
| Startup caching | Singleton service DI | `@Service` singleton bean | `lifespan` context manager |
| Start command | `dotnet run` | `mvn spring-boot:run` | `uvicorn app.main:app --reload` |
| Test framework | xUnit + Playwright .NET | JUnit 5 + REST Assured + Playwright Java | pytest + httpx + Playwright Python |
| Test run command | `dotnet test` | `mvn test` | `pytest` |
| Angular proxy target | `http://localhost:5166` | `http://localhost:8080` | `http://localhost:8000` |
| Frontend & images | Identical | Identical | Identical |
| API contract (JSON) | Identical | Identical | Identical |
