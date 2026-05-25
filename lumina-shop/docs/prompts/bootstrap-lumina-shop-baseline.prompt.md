---
mode: agent
description: Create the Lumina-Shop application from scratch — product catalog and category browsing across backend, UI, and automation. Cart is out of scope.
---

# Lumina-Shop — Baseline Product Catalog

## Overview

Build **Lumina-Shop**, an online lighting store, from scratch. The application lets customers browse a product catalog, filter by category and attributes, and view product details.

**Tech stack**: ASP.NET Core 10 backend · Angular 19 frontend · xUnit + Playwright test suite · CSV files for data (no database).

> **Out of scope**: Shopping cart functionality. Do not create any cart-related code, routes, components, or tests. Cart will be added as a future enhancement.

---

## What to Build

### 1. Backend API (`lumina-backend`)

A REST API that serves product and category data loaded from CSV seed files.

**Endpoints**

| Feature | Endpoint |
|---|---|
| List products (with filters + pagination) | `GET /api/products` |
| Get single product | `GET /api/products/{id}` |
| Search products by keyword | `GET /api/products/search?q=` |
| List all categories | `GET /api/categories` |
| Get single category | `GET /api/categories/{id}` |

**Filters available on product listing**: keyword search, category, min/max price, min/max brightness (lumens).

**Seed data**: 5 categories and 20+ products representative of a lighting store (e.g. LED Bulbs, Floor Lamps, Ceiling Lights, Outdoor Lighting, Smart Lighting). Products should have realistic names, descriptions, prices, brightness (lumens), wattage, colour temperature, stock levels, and placeholder image URLs.

**Done when**:
- All endpoints return correct data with `200 OK`
- Missing resource returns `404` with a descriptive message
- Product list response includes pagination metadata (total count, page, page size, total pages)
- Backend starts on `http://localhost:5166` with OpenAPI available in development

---

### 2. Frontend SPA (`lumina-ui`)

A single-page Angular application with two pages.

**Catalog page** (home `/`)
- Displays a grid of product cards
- Each card shows: product image, name, category, price, brightness, and stock status
- A filter panel lets users narrow results by category, keyword, price range, and brightness range
- Supports pagination (Previous / Next)
- Shows a loading state while data is fetching
- Shows a friendly empty-state message when no products match

**Product detail page** (`/products/:id`)
- Shows full product information: image, name, category, price, wattage, brightness, colour temperature, description, stock status
- "Back to Catalog" link returns the user to the catalog
- Shows a not-found message for unknown product IDs

**App shell**
- Header with the LuminaShop logo and a "Products" navigation link
- Footer with copyright text
- No cart icon or cart-related navigation

**Done when**:
- `ng serve` starts at `http://localhost:4200` with no errors
- Both pages load correctly and data flows from the backend
- Filtering and pagination work as described
- No cart components or routes exist anywhere in the app

---

### 3. Automated Tests (`lumina-automation`)

**API integration tests** (backend must be running at `http://localhost:5166`)

- Product listing returns paged results
- Product listing filters by keyword, category, and price range
- Single product returns correct data; unknown ID returns 404
- Category listing returns all categories with product counts
- Unknown category ID returns 404

**End-to-end browser tests** (both backend and frontend must be running)

- Catalog page loads and shows product cards
- Search and category filter update the displayed results
- Clicking a product card navigates to the product detail page
- Product detail page shows product information
- "Back to Catalog" link returns to the catalog
- Pagination moves between pages

**Done when**: all tests pass with backend and frontend running locally.

---

## Constraints

- No cart code of any kind (files, classes, routes, tests)
- Use CSV files for data — no database required
- Backend CORS must allow `http://localhost:4200`
- Frontend must use Angular standalone components — no NgModule
- Keep dependencies minimal: no new packages beyond what the project scaffolding provides
