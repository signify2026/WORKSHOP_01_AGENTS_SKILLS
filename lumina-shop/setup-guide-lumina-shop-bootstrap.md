# Lumina-Shop — Setup & Bootstrap Guide

This guide walks you through every prerequisite, repo-scaffold step, and verification needed to bootstrap the **Lumina-Shop** demo from the prompt file [`bootstrap-lumina-shop-baseline.prompt.md`](./bootstrap-lumina-shop-baseline.prompt.md) and run all four phases end-to-end.

---

## Table of Contents

1. [Prerequisites](#1-prerequisites)
2. [Repository Scaffold](#2-repository-scaffold)
3. [Run the Bootstrap Prompt with GitHub Copilot Agent](#3-run-the-bootstrap-prompt-with-github-copilot-agent)
4. [Phase 1 — Seed Data Verification](#4-phase-1--seed-data-verification)
5. [Phase 2A — Start & Verify the Backend](#5-phase-2a--start--verify-the-backend)
6. [Phase 2B — Start & Verify the Frontend](#6-phase-2b--start--verify-the-frontend)
7. [Phase 2C — Verify Product Images](#7-phase-2c--verify-product-images)
8. [Phase 3 — Integration Smoke Test](#8-phase-3--integration-smoke-test)
9. [Phase 4 — Run Automated Tests](#9-phase-4--run-automated-tests)
10. [Common Pitfalls](#10-common-pitfalls)
11. [Quick-Reference Commands](#11-quick-reference-commands)

---

## 1. Prerequisites

Install the following tools **before** running the prompt. Versions listed are the minimum required.

| Tool | Minimum Version | Install |
|---|---|---|
| **Git** | 2.x | https://git-scm.com |
| **.NET SDK** | 10.0 | https://dotnet.microsoft.com/download |
| **Node.js** | 22 LTS | https://nodejs.org |
| **npm** | 10.x (bundled with Node 22) | (included with Node) |
| **Angular CLI** | 21.x | `npm install -g @angular/cli` |
| **PowerShell** | 7.x (`pwsh`) | https://github.com/PowerShell/PowerShell/releases |
| **Python** _(optional — Python devs only)_ | 3.11+ | https://www.python.org/downloads |
| **Java (JDK)** _(optional — Java devs only)_ | 21 LTS | https://adoptium.net |
| **VS Code** | Latest stable | https://code.visualstudio.com |
| **GitHub Copilot extension** | Latest | VS Code Extensions marketplace |

### Verify installations

```bash
git --version          # git version 2.x.x
dotnet --version       # 10.0.x
node --version         # v22.x.x
npm --version          # 10.x.x
ng version             # Angular CLI: 21.x.x
pwsh --version         # PowerShell 7.x.x

# Only if you are working with Python
python --version       # Python 3.11.x

# Only if you are working with Java
java --version         # openjdk 21.x.x
```

### Language-specific prerequisites

> Install **only the section that matches your primary language**. The core Lumina-Shop stack (ASP.NET Core + Angular + Playwright) does not require Python or Java.

#### If you are a Python developer

1. Install Python 3.11+ from https://www.python.org/downloads and ensure `python` (or `python3`) is on your `PATH`.
2. Install the Python VS Code extension: `ms-python.python`.
3. Optionally install [pip](https://pip.pypa.io) extras you need:
   ```bash
   pip install requests pytest   # example — adjust to your use case
   ```
4. If you intend to write Python-based automation or tooling that calls the Lumina API, point it at `http://localhost:5166`.

#### If you are a Java developer

1. Install **JDK 21 LTS** from https://adoptium.net (Temurin distribution recommended).
2. Set `JAVA_HOME` to the JDK installation directory and add `%JAVA_HOME%\bin` (Windows) or `$JAVA_HOME/bin` (macOS/Linux) to your `PATH`.
3. Install a build tool — **Maven** or **Gradle** (choose one):
   ```bash
   # Maven
   # Download from https://maven.apache.org/download.cgi and add bin/ to PATH
   mvn --version      # Apache Maven 3.x.x

   # Gradle (via SDKMAN on macOS/Linux)
   sdk install gradle
   gradle --version   # Gradle 8.x
   ```
4. Install the **Extension Pack for Java** in VS Code: `vscjava.vscode-java-pack`.
5. If you intend to write Java-based API clients or integration tests against the Lumina API, point them at `http://localhost:5166`.

### VS Code Extensions (recommended)

Install these from the Extensions panel (`Ctrl+Shift+X`):

| Extension | ID |
|---|---|
| GitHub Copilot | `GitHub.copilot` |
| GitHub Copilot Chat | `GitHub.copilot-chat` |
| C# Dev Kit | `ms-dotnettools.csdevkit` |
| Angular Language Service | `Angular.ng-template` |
| Playwright Test for VS Code | `ms-playwright.playwright` |
| Python _(Python devs only)_ | `ms-python.python` |
| Extension Pack for Java _(Java devs only)_ | `vscjava.vscode-java-pack` |

---

## 2. Repository Scaffold

### 2.1 Create the workspace folder

```bash
mkdir lumina-shop-workspace
cd lumina-shop-workspace
```

### 2.2 Set up the `.github` folder and Copilot instructions

```bash
mkdir .github
```

Copy (or create) the Copilot instructions file that tells GitHub Copilot how the project is structured:

```bash
# On Windows (PowerShell)
New-Item -Path ".github\copilot-instructions.md" -ItemType File
```

> The `.github/copilot-instructions.md` file is automatically loaded as context by GitHub Copilot Chat and the Copilot agent in VS Code. It ensures Copilot understands the tech stack, constraints, and coding conventions before generating any code.  
> A ready-to-use version is included in this repository — see [`.github/copilot-instructions.md`](./.github/copilot-instructions.md).

### 2.3 Open the folder in VS Code

```bash
code .
```

### 2.4 Place the bootstrap prompt

Copy `bootstrap-lumina-shop-baseline.prompt.md` into the workspace root (same level as `.github/`):

```
lumina-shop-workspace/
├── .github/
│   └── copilot-instructions.md   ← project-wide Copilot context
└── bootstrap-lumina-shop-baseline.prompt.md
```

---

## 3. Run the Bootstrap Prompt with GitHub Copilot Agent

### 3.1 Open the Copilot Chat panel

Press `Ctrl+Alt+I` (or click the Copilot icon in the Activity Bar) to open the Chat panel.

### 3.2 Switch to Agent mode

Click the **mode selector** drop-down at the top of the Chat panel (it defaults to "Ask") and select **Agent**.

> Agent mode allows Copilot to read and write files, run terminal commands, and work through multi-step tasks autonomously — all of which are required by the bootstrap prompt.

### 3.3 Attach the prompt file

Click the **paperclip / attachment** icon in the chat input area and attach:

```
bootstrap-lumina-shop-baseline.prompt.md
```

Alternatively, type `#file:bootstrap-lumina-shop-baseline.prompt.md` in the message box to reference it inline.

### 3.4 Send the prompt

Type (or paste) the following message and press **Enter**:

```
Please execute all phases in this prompt file sequentially, verifying each phase checklist before continuing to the next.
```

Copilot will now work through:

| Phase | What it builds |
|---|---|
| **Phase 1** | Folder structure · `categories.csv` · `products.csv` |
| **Phase 2A** | `lumina-backend` — ASP.NET Core 10 REST API |
| **Phase 2B** | `lumina-ui` — Angular 21 standalone SPA |
| **Phase 2C** | Product images downloaded from Pexels |
| **Phase 3** | Integration smoke test (manual browser walkthrough) |
| **Phase 4** | `lumina-automation` — xUnit + Playwright test suite |

> **Tip**: Phases 2A, 2B, and 2C are independent and the agent may work on them in parallel. Phase 3 requires all three to be complete.

### 3.5 Monitor progress

Watch the terminal panels and chat output. The agent will pause after each phase and list its verification checklist. If any item fails, it will attempt to self-correct before continuing.

---

## 4. Phase 1 — Seed Data Verification

After the agent completes Phase 1, confirm:

```bash
# Count lines in categories.csv — expect 6 (1 header + 5 data)
(Get-Content lumina-shop/lumina-backend/Data/categories.csv).Count

# Count lines in products.csv — expect 24 (1 header + 23 data)
(Get-Content lumina-shop/lumina-backend/Data/products.csv).Count

# Verify products.csv header columns
(Get-Content lumina-shop/lumina-backend/Data/products.csv)[0]
# Expected: id,categoryId,name,description,price,lumens,wattage,colourTemperatureKelvin,stockQuantity,imageUrl
```

**Checklist**:
- [ ] `categories.csv` has 6 lines
- [ ] `products.csv` has 24 lines
- [ ] `products.csv` header has all 10 required columns
- [ ] All `imageUrl` values follow the `/images/products/product-{id}.jpg` pattern
- [ ] Exactly 2 rows have `stockQuantity = 0`; at least 3 rows have `stockQuantity` between 1 and 10

---

## 5. Phase 2A — Start & Verify the Backend

### 5.1 Build and start

```bash
cd lumina-shop/lumina-backend
dotnet build        # must complete with 0 errors
dotnet run          # listen on http://localhost:5166
```

### 5.2 Verify endpoints

Open a second terminal and run these curl/PowerShell one-liners (or use the browser):

```powershell
# Returns 5 categories, each with productCount
Invoke-RestMethod http://localhost:5166/api/categories | ConvertTo-Json -Depth 3

# Returns totalCount = 23
Invoke-RestMethod "http://localhost:5166/api/products" | Select-Object -ExpandProperty pagination

# Filter by category — expect totalCount = 6
Invoke-RestMethod "http://localhost:5166/api/products?category=led-bulbs" | Select-Object -ExpandProperty pagination

# Keyword filter
Invoke-RestMethod "http://localhost:5166/api/products?q=smart" | Select-Object -ExpandProperty pagination

# Single product with stockStatus + nested category
Invoke-RestMethod "http://localhost:5166/api/products/1" | ConvertTo-Json -Depth 3

# 404 response
Invoke-RestMethod "http://localhost:5166/api/products/9999" -ErrorAction SilentlyContinue
# Expect: { "error": "Product with id '9999' was not found." }

# Search alias
Invoke-RestMethod "http://localhost:5166/api/products/search?q=led" | Select-Object -ExpandProperty pagination
```

**Checklist**:
- [ ] `dotnet build` — 0 errors
- [ ] Backend running on port 5166
- [ ] `/api/categories` — 5 items, each with `productCount`
- [ ] `/api/products` — `totalCount = 23`
- [ ] `/api/products?category=led-bulbs` — `totalCount = 6`
- [ ] `/api/products/1` — has `stockStatus` and nested `category`
- [ ] `/api/products/9999` — HTTP 404 with `error` field
- [ ] `/api/products/search?q=led` — same shape as `/api/products?q=led`

---

## 6. Phase 2B — Start & Verify the Frontend

### 6.1 Install dependencies and start

```bash
cd lumina-shop/lumina-ui
npm install         # first time only
ng serve            # starts on http://localhost:4200
```

### 6.2 Build check

```bash
npm run build       # must complete with 0 errors
```

### 6.3 Verify in browser

Open `http://localhost:4200` and confirm:
- Product cards are visible
- Category filter dropdown is populated
- Clicking a card navigates to `/products/{id}`
- No cart icon, link, or text exists anywhere

**Checklist**:
- [ ] `npm run build` — 0 errors
- [ ] Dev server running at `http://localhost:4200`
- [ ] No file in `src/` uses `NgModule`
- [ ] No component directly injects `HttpClient`
- [ ] No reference to "cart" in any file under `src/`

---

## 7. Phase 2C — Verify Product Images

```powershell
# Count product image files — expect 23
(Get-ChildItem lumina-shop/lumina-ui/public/images/products/product-*.jpg).Count

# Verify minimum file size (each must be > 5 KB)
Get-ChildItem lumina-shop/lumina-ui/public/images/products/product-*.jpg |
  Where-Object { $_.Length -lt 5KB } |
  Select-Object Name, Length
# Expect no output (all files above threshold)
```

**Checklist**:
- [ ] 23 files named `product-1.jpg` through `product-23.jpg`
- [ ] Every file is larger than 5 KB
- [ ] Browsing to `http://localhost:4200/images/products/product-1.jpg` shows a real photo

---

## 8. Phase 3 — Integration Smoke Test

With both services running, open `http://localhost:4200` and walk through this table:

| # | Action | Expected |
|---|---|---|
| 1 | Load catalog | Product cards visible in a grid |
| 2 | Product images | Real photos — no broken image icons |
| 3 | Stock badges | At least one **Out of Stock** (red) and one **Low Stock** (amber) badge |
| 4 | Category filter | Select "LED Bulbs" → exactly 6 products shown |
| 5 | Keyword filter | Type "smart" → Smart Lighting products shown |
| 6 | Clear filters | Click "Clear Filters" → all 23 products reload |
| 7 | Pagination | Page 1: 12 products; click "Next" → remaining products |
| 8 | Product detail | Click a card → `/products/{id}` shows all fields |
| 9 | Back to Catalog | Click link → returns to `/` |
| 10 | Unknown product | Navigate to `/products/9999` → "Product not found." |
| 11 | No cart | Header and all pages — zero cart references |

---

## 9. Phase 4 — Run Automated Tests

### 9.1 Install Playwright browsers (once after first build)

```bash
cd lumina-shop/lumina-automation
dotnet build
pwsh bin/Debug/net10.0/playwright.ps1 install
```

> The `pwsh` command requires PowerShell 7+ (`pwsh`, not `powershell`). Run this once; browsers are cached globally.

### 9.2 Run the full test suite

Both services **must** be running before executing tests:
- Backend: `http://localhost:5166`
- Frontend: `http://localhost:4200`

```bash
cd lumina-shop/lumina-automation
dotnet test --logger "console;verbosity=normal"
```

### 9.3 Expected results

```
Test summary:
  Passed: 22
  Failed: 0
  Skipped: 0
```

If any test fails:
1. Read the assertion message carefully.
2. Fix the root cause in the backend or frontend (do **not** skip or disable the test).
3. Re-run `dotnet test`.

**Test inventory**:

| File | Tests |
|---|---|
| `ApiTests/ProductsApiTests.cs` | 9 tests |
| `ApiTests/CategoriesApiTests.cs` | 5 tests |
| `E2eTests/CatalogPageTests.cs` | 5 tests |
| `E2eTests/ProductDetailPageTests.cs` | 3 tests |

---

## 10. Common Pitfalls

| Symptom | Cause | Fix |
|---|---|---|
| `pwsh` not found when installing Playwright | PowerShell 5 (`powershell`) is being used | Install PowerShell 7 and use `pwsh` |
| UI stuck on "Loading…" after API calls | `zone.js` polyfill missing | Add `"polyfills": ["zone.js"]` to `angular.json` build options |
| API tests fail with connection refused | Backend not running | Start `dotnet run` in `lumina-backend/` first |
| E2E tests fail mid-suite with navigation errors | Vite HMR WebSocket leak from shared browser | Each test class must create its own `IPlaywright + IBrowser` (no `IClassFixture`) |
| `GET /api/products/search` returns 404 | Route conflict with `{id}` | Add `[HttpGet("search")]` **before** `[HttpGet("{id}")]` in the controller |
| CORS error in browser console | Backend CORS policy missing | Ensure `Program.cs` allows `http://localhost:4200` |
| Proxy not forwarding API calls | `proxy.conf.json` missing or `angular.json` not referencing it | Check `"proxyConfig": "proxy.conf.json"` in the `serve` target |
| CSV parse errors at startup | Description field contains a comma | Remove commas from description values in `products.csv` |
| Images return 404 at runtime | Files placed outside `public/` folder | Files must be in `lumina-ui/public/images/products/`, not `src/assets/` |

---

## 11. Quick-Reference Commands

```bash
# ── Backend ───────────────────────────────────────────────────────────────
cd lumina-shop/lumina-backend
dotnet run                   # start on http://localhost:5166
dotnet watch run             # start with hot reload

# ── Frontend ──────────────────────────────────────────────────────────────
cd lumina-shop/lumina-ui
npm install                  # install dependencies (first time)
ng serve                     # dev server on http://localhost:4200
npm run build                # production build → dist/

# ── Tests ─────────────────────────────────────────────────────────────────
cd lumina-shop/lumina-automation
dotnet build
pwsh bin/Debug/net10.0/playwright.ps1 install   # one-time browser install
dotnet test                                       # run all 22 tests
dotnet test --filter "FullyQualifiedName~ApiTests"   # API tests only
dotnet test --filter "FullyQualifiedName~E2eTests"   # E2E tests only
```
