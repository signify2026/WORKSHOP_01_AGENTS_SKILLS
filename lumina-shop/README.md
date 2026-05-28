# LuminaShop — Workshop Guide

LuminaShop is an e-commerce demo for smart lighting products, used as the reference application for the **Microsoft Signify Agentic AI Workshop**. It covers two independent workshop tracks:

- **Track 1 — Bootstrap the Application**: Use GitHub Copilot Agent mode to generate the full LuminaShop codebase from a prompt file — backend, frontend, data, and tests — in one automated run.
- **Track 2 — SDLC Agentic Pipeline**: Use a 10-phase AI-assisted pipeline to develop a new feature on the already-running application, from requirements through to a reviewed and risk-assessed pull request.

> You do **not** need to complete Track 1 before Track 2 if a pre-built version of the application is already provided.

---

## Table of Contents

1. [Project Overview](#1-project-overview)
2. [Prerequisites](#2-prerequisites)
3. [Choose Your Backend Stack](#3-choose-your-backend-stack)
- **Track 1 — Bootstrap the Application**
4. [Bootstrap the Application](#4-bootstrap-the-application)
5. [Verify the Application](#5-verify-the-application)
- **Track 2 — SDLC Agentic Pipeline**
6. [Run the SDLC Pipeline for New Features](#6-run-the-sdlc-pipeline-for-new-features)
7. [Common Pitfalls](#7-common-pitfalls)
8. [Quick-Reference Commands](#8-quick-reference-commands)

---

## 1. Project Overview

LuminaShop lets customers browse a lighting product catalog, filter by category and attributes, and view product details.

### Tech Stack

| Layer | Technology |
|---|---|
| Frontend | Angular 19 — standalone components, no NgModule |
| Backend | **Your choice** — .NET 10, Java Spring Boot 3, or Python FastAPI |
| Data | CSV files (no database server) |
| Tests | xUnit + Playwright (.NET) · JUnit 5 + Playwright Java · pytest + Playwright Python |

### Repository Structure

```
lumina-shop/
├── .github/
│   ├── copilot-instructions.md   ← Copilot project context
│   └── agents/                   ← SDLC agent definitions
├── lumina-backend/               ← REST API (language varies by stack)
├── lumina-ui/                    ← Angular 19 SPA
├── lumina-automation/            ← Automated test suite
└── docs/
    └── artifacts/                ← SDLC pipeline artifacts per ticket
```

---

## 2. Prerequisites

Install the following tools before running any bootstrap prompt.

| Tool | Minimum Version | Install |
|---|---|---|
| **Git** | 2.x | https://git-scm.com |
| **.NET SDK** | 10.0 | https://dotnet.microsoft.com/download |
| **Node.js** | 22 LTS | https://nodejs.org |
| **npm** | 10.x (bundled with Node 22) | (included with Node) |
| **Angular CLI** | 21.x | `npm install -g @angular/cli` |
| **PowerShell** | 7.x (`pwsh`) | https://github.com/PowerShell/PowerShell/releases |
| **VS Code** | Latest stable | https://code.visualstudio.com |
| **GitHub Copilot extension** | Latest | VS Code Extensions marketplace |

### Language-Specific Prerequisites

> Install **only the section that matches your primary language**.

#### Python developers

1. Install Python 3.12+ from https://www.python.org/downloads — ensure `python` is on your `PATH`.
2. Install the Python VS Code extension: `ms-python.python`.

#### Java developers

1. Install **JDK 21 LTS** from https://adoptium.net (Temurin recommended).
2. Set `JAVA_HOME` and add `%JAVA_HOME%\bin` (Windows) or `$JAVA_HOME/bin` (macOS/Linux) to `PATH`.
3. Install Maven or Gradle:
   ```bash
   # Maven — download from https://maven.apache.org and add bin/ to PATH
   mvn --version      # Apache Maven 3.x.x

   # Gradle (via SDKMAN on macOS/Linux)
   sdk install gradle
   gradle --version   # Gradle 8.x
   ```
4. Install the **Extension Pack for Java** in VS Code: `vscjava.vscode-java-pack`.

### Verify Installations

```bash
git --version          # git version 2.x.x
dotnet --version       # 10.0.x
node --version         # v22.x.x
npm --version          # 10.x.x
ng version             # Angular CLI: 21.x.x
pwsh --version         # PowerShell 7.x.x

# Python only
python --version       # Python 3.12.x

# Java only
java --version         # openjdk 21.x.x
```

### Recommended VS Code Extensions

| Extension | ID |
|---|---|
| GitHub Copilot | `GitHub.copilot` |
| GitHub Copilot Chat | `GitHub.copilot-chat` |
| C# Dev Kit | `ms-dotnettools.csdevkit` |
| Angular Language Service | `Angular.ng-template` |
| Playwright Test for VS Code | `ms-playwright.playwright` |
| Python *(Python devs only)* | `ms-python.python` |
| Extension Pack for Java *(Java devs only)* | `vscjava.vscode-java-pack` |

---

## 3. Choose Your Backend Stack

Three bootstrap prompt files are provided — pick one based on your preferred language:

| Backend | Prompt File | API Port | Test Framework |
|---|---|---|---|
| **ASP.NET Core 10** | [bootstrap-lumina-shop-net-baseline.prompt.md](./bootstrap-lumina-shop-net-baseline.prompt.md) | `http://localhost:5166` | xUnit + Playwright |
| **Spring Boot 3 (Java 21)** | [bootstrap-lumina-shop-java-backend.prompt.md](./bootstrap-lumina-shop-java-backend.prompt.md) | `http://localhost:8080` | JUnit 5 + REST Assured + Playwright Java |
| **FastAPI (Python 3.12)** | [bootstrap-lumina-shop-python-backend.prompt.md](./bootstrap-lumina-shop-python-backend.prompt.md) | `http://localhost:8000` | pytest + httpx + Playwright Python |

All three stacks share the same Angular 19 frontend and the same CSV data contract.

---

---

# Track 1 — Bootstrap the Application

> **Goal:** Use GitHub Copilot Agent mode to generate the complete LuminaShop codebase — backend, frontend, seed data, images, and tests — from a single prompt file in one automated run. Start here if you are setting up LuminaShop for the first time.

---

## 4. Bootstrap the Application

> **Important:** Run the bootstrap prompt in a **new, empty directory**. Create a fresh folder (e.g. `lumina-shop-workspace`), open it in VS Code (`code .`), and run the prompt from there. Running it inside an existing project directory may cause file conflicts and unexpected results.
>
> ```bash
> mkdir lumina-shop-workspace
> cd lumina-shop-workspace
> code .
> ```

### Step 4.1 — Open the Copilot Chat panel

Press `Ctrl+Alt+I` (or click the Copilot icon in the Activity Bar).

### Step 4.2 — Switch to Agent mode

Click the **mode selector** drop-down at the top of the Chat panel (defaults to "Ask") and select **Agent**.

> Agent mode allows Copilot to read and write files, run terminal commands, and work through multi-step tasks autonomously.

### Step 4.3 — Attach your chosen prompt file

Click the **paperclip** icon in the chat input area and attach the prompt file for your stack, or type it inline:

```
#file:bootstrap-lumina-shop-net-baseline.prompt.md
```

### Step 4.4 — Send the prompt

```
Please execute all phases in this prompt file sequentially, verifying each phase checklist before continuing to the next.
```

Copilot will work through these phases:

| Phase | What it builds |
|---|---|
| **Phase 1** | Folder structure · `categories.csv` · `products.csv` |
| **Phase 2A** | `lumina-backend` — REST API for your chosen stack |
| **Phase 2B** | `lumina-ui` — Angular 19 standalone SPA |
| **Phase 2C** | Product images |
| **Phase 3** | Integration smoke test |
| **Phase 4** | `lumina-automation` — automated test suite |

> Phases 2A, 2B, and 2C are independent and the agent may work on them in parallel. Phase 3 requires all three to be complete.

---

## 5. Verify the Application

### 5.1 Seed Data

```powershell
# Expect 6 lines (1 header + 5 data rows)
(Get-Content lumina-backend/Data/categories.csv).Count

# Expect 24 lines (1 header + 23 data rows)
(Get-Content lumina-backend/Data/products.csv).Count

# Verify header columns
(Get-Content lumina-backend/Data/products.csv)[0]
# Expected: id,categoryId,name,description,price,lumens,wattage,colourTemperatureKelvin,stockQuantity,imageUrl
```

Checklist:
- [ ] `categories.csv` has 6 lines
- [ ] `products.csv` has 24 lines with all 10 required columns
- [ ] All `imageUrl` values follow `/images/products/product-{id}.jpg`
- [ ] Exactly 2 products have `stockQuantity = 0`; at least 3 have `stockQuantity` 1–10

### 5.2 Backend API

Start the backend for your stack, then verify:

**ASP.NET Core**
```bash
cd lumina-backend
dotnet build && dotnet run    # http://localhost:5166
```

**Spring Boot**
```bash
cd lumina-backend
mvn spring-boot:run           # http://localhost:8080
```

**FastAPI**
```bash
cd lumina-backend
pip install -r requirements.txt
uvicorn app.main:app --reload --port 8000   # http://localhost:8000
```

Endpoint checklist (replace `{port}` with your backend port):
- [ ] `GET /api/categories` — returns 5 categories, each with `productCount`
- [ ] `GET /api/products` — `pagination.totalCount = 23`
- [ ] `GET /api/products?category=led-bulbs` — `totalCount = 6`
- [ ] `GET /api/products?q=smart` — only Smart Lighting products
- [ ] `GET /api/products/1` — includes `stockStatus` and nested `category` object
- [ ] `GET /api/products/9999` — HTTP 404 with `{ "error": "..." }`
- [ ] `GET /api/products/search?q=led` — same response shape as `GET /api/products?q=led`

### 5.3 Frontend SPA

```bash
cd lumina-ui
npm install
ng serve           # http://localhost:4200
npm run build      # must complete with 0 errors
```

Checklist:
- [ ] `npm run build` — 0 errors
- [ ] Dev server running at `http://localhost:4200`
- [ ] No file in `src/` uses `NgModule`
- [ ] No component directly injects `HttpClient`
- [ ] No reference to "cart" anywhere in `src/`

### 5.4 Product Images

```powershell
# Expect 23 image files
(Get-ChildItem lumina-ui/public/images/products/product-*.jpg).Count

# Verify no file is under 5 KB
Get-ChildItem lumina-ui/public/images/products/product-*.jpg |
  Where-Object { $_.Length -lt 5KB } |
  Select-Object Name, Length
# Expect: no output
```

### 5.5 Integration Smoke Test

With both services running, open `http://localhost:4200` and walk through:

| # | Action | Expected |
|---|---|---|
| 1 | Load catalog | Product cards visible in a grid |
| 2 | Product images | Real photos, no broken icons |
| 3 | Stock badges | At least one red (Out of Stock) and one amber (Low Stock) |
| 4 | Category filter | Select "LED Bulbs" → exactly 6 products |
| 5 | Keyword filter | Type "smart" → Smart Lighting products shown |
| 6 | Clear filters | All 23 products reload |
| 7 | Pagination | Page 1: 12 products; "Next" → remaining products |
| 8 | Product detail | Click a card → `/products/{id}` shows all fields |
| 9 | Back to Catalog | Link returns to `/` |
| 10 | Unknown product | Navigate to `/products/9999` → "Product not found." |
| 11 | No cart | Zero cart references anywhere in the UI |

### 5.6 Automated Tests

Install Playwright browsers (once):
```bash
cd lumina-automation
dotnet build
pwsh bin/Debug/net10.0/playwright.ps1 install
```

Run all tests (both services must be running):
```bash
dotnet test --logger "console;verbosity=normal"
```

Expected:
```
Passed: 22  |  Failed: 0  |  Skipped: 0
```

---

---

# Track 2 — SDLC Agentic Pipeline

> **Goal:** Use a 10-phase AI-assisted pipeline powered by GitHub Copilot Agent mode to develop a new feature on the already-running LuminaShop application — from requirements and architecture through to a code-reviewed, security-scanned, and risk-assessed pull request. The application must already be running before starting this track.

---

## 6. Run the SDLC Pipeline for New Features

LuminaShop includes a **10-phase AI-assisted SDLC pipeline** powered by GitHub Copilot Agent mode. Use it to take any feature from ticket to pull request.

### Step 6.1 — Write a User Story

Before invoking the pipeline, create a user story file for your feature. Stories live in `docs/stories/` and follow the naming convention `LUMINA-<ID>-<short-description>.md`.

An example story is already provided at [docs/stories/LUMINA-001-shopping-cart.md](./docs/stories/LUMINA-001-shopping-cart.md). Use it as a template.

A minimal story must include:

```markdown
# LUMINA-<ID>: <Feature Title>

## User Story

**As a** <type of user>
**I want to** <goal>
**So that** <benefit>

## Acceptance Criteria

### AC-1: <Criterion Name>
- [ ] <specific, testable condition>
- [ ] <specific, testable condition>

### AC-2: <Criterion Name>
- [ ] <specific, testable condition>
```

> **Tips for a good story:**
> - Write acceptance criteria as specific, testable conditions — the pipeline uses them directly to generate tests and verify the implementation.
> - Keep each AC focused on one behaviour. The more precise the criteria, the less clarifying questions the agent will ask.
> - You do not need to specify implementation details — the architecture agent will work those out.

Save the file, for example:
```
docs/stories/LUMINA-042-wishlist.md
```

### Step 6.2 — Create a Feature Branch

```bash
git checkout -b LUMINA-042-wishlist
```

Branch naming must follow the pattern `LUMINA-<ID>-short-description`.

### Step 6.3 — Invoke the SDLC Agent

Open GitHub Copilot Chat in **Agent mode**, attach your story file, and start the pipeline:

```
@sdlc LUMINA-042
```

Reference the story file so the agent has the full context:

```
@sdlc LUMINA-042 #file:docs/stories/LUMINA-042-wishlist.md
```

The pipeline will read your story, ask any clarifying questions in Phase 1, then proceed through all remaining phases with your approval at each gate.

---

### Prerequisites

Ensure `.vscode/sdlc-config.json` is present with all four mandatory fields:

```json
{
  "ORG_NAME": "LuminaShop",
  "TICKET_PREFIX": "LUMINA",
  "TECH_STACK": "dotnet-angular",
  "CI_CD": "github-actions"
}
```

### The 10-Phase Pipeline

```
Phase 0  ── Onboarding Gate       (config check — inline)
Phase 1  ── Requirements          @sdlc-requirements  +  @sdlc-qa-generate
Phase 2  ── Architecture          @sdlc-architecture  (→ @architect if deep ADR needed)
Phase 3  ── Design Review         @sdlc-design-review
Phase 4  ── Impl Planning         @sdlc-impl-planning
Phase 5  ── Implementation        @sdlc  (inline orchestration)
Phase 6  ── Simplify              @sdlc-simplify
Phase 7  ── Review                @code-review  +  @security-scan
Phase 8  ── Verification          @sdlc-verify  +  @sdlc-qa-verify
Phase 9  ── Risk Assessment       @sdlc-risk
Phase 10 ── PR Creation           /create-pr
```

Every phase transition is **gated** — you must reply `approve` (or `continue` / `yes` / `ok` / `lgtm`) to advance. The pipeline never self-advances.

### Quickstart

Open GitHub Copilot Chat in **Agent mode** and type:

```
@sdlc LUMINA-123
```

Other entry points:

| Command | Purpose |
|---|---|
| `@sdlc LUMINA-123` | Start the full pipeline from Phase 0 |
| `@sdlc resume LUMINA-123` | Resume from the last saved checkpoint |
| `@sdlc LUMINA-123 from=architecture` | Jump to a specific phase |
| `@sdlc LUMINA-123 waves` | Force wave-based parallel implementation (9+ files) |

### Phase Details

#### Phase 0 — Onboarding Gate *(automatic)*
Reads `.vscode/sdlc-config.json`. If any field is missing the pipeline halts with instructions.

#### Phase 1 — Requirements + QA Generation
- `@sdlc-requirements` asks up to 10 clarifying questions across up to 3 rounds, then writes `problem_spec.md`.
- In parallel, `@sdlc-qa-generate` produces `manual-test-cases.md` and Cucumber feature files.

Artifacts:
```
docs/artifacts/LUMINA-123/problem_spec.md
docs/artifacts/LUMINA-123/manual-test-cases.md
```

#### Phase 2 — Architecture
`@sdlc-architecture` reads the codebase and produces `design_spec.md` covering API contracts, data models, ADRs, and testing strategy. No code is written.

Artifact: `docs/artifacts/LUMINA-123/design_spec.md`

#### Phase 3 — Design Review
`@sdlc-design-review` critically reviews `design_spec.md` and produces a verdict: `approve` / `approve_with_concerns` / `reject`. A `reject` routes back to `@sdlc-architecture` (max 3 cycles).

Artifact: `docs/artifacts/LUMINA-123/design_review.md`

#### Phase 4 — Implementation Planning
`@sdlc-impl-planning` produces a self-contained `implementation_plan.md`. After this phase you can choose `fresh-session` (recommended for large features) to open a new Copilot Chat session and resume.

Artifact: `docs/artifacts/LUMINA-123/implementation_plan.md`

#### Phase 5 — Implementation *(Incremental Testing Protocol)*
1. Full test suite runs — baseline counts recorded.
2. Files edited **one at a time**; relevant tests run after each change.
3. Failures fixed before moving to the next file.
4. Full suite runs again — final counts recorded.

> Never batch changes and test at the end. The incremental protocol is mandatory.

#### Phase 6 — Simplify
`@sdlc-simplify` reviews changed files for duplication, readability, and efficiency. **Fixes issues inline** — does not just report them.

#### Phase 7 — Review
`@code-review` and `@security-scan` run in parallel.

| Finding Severity | Effect |
|---|---|
| **Critical** | Hard blocker — Phase 10 cannot proceed until resolved |
| **High** | Requires explicit user acknowledgement to continue |
| **Medium / Low** | Noted; addressed in current or next sprint |

#### Phase 8 — Verification
`@sdlc-verify` checks every acceptance criterion in `problem_spec.md`. `@sdlc-qa-verify` runs Playwright tests against the live application.

> If any file changes after Phase 8, re-run verification before Phase 10.

#### Phase 9 — Risk Assessment
Adversarial analysis producing `risk_assessment.md` with recommendation: `ship` / `ship_with_monitoring` / `fix_first` / `redesign`. Any `MANDATORY_PRE_SHIP` item ≤ 2 hours blocks Phase 10.

#### Phase 10 — PR Creation
Invoked via `/create-pr`. PR title format: `LUMINA-123: Short description`. PR body must link the ticket — no exceptions.

### Using Individual Agents Outside the Pipeline

| Agent | Invocation | Use case |
|---|---|---|
| `@sdlc-requirements` | `@sdlc-requirements LUMINA-123 "description..."` | Refine a spec independently |
| `@sdlc-architecture` | `@sdlc-architecture LUMINA-123` | Redesign after a reject |
| `@architect` | `@architect` | Ad-hoc design review or ADR writing |
| `@sdlc-design-review` | `@sdlc-design-review LUMINA-123` | Re-review an updated spec |
| `@sdlc-impl-planning` | `@sdlc-impl-planning LUMINA-123` | Regenerate plan after spec changes |
| `@sdlc-simplify` | `@sdlc-simplify LUMINA-123` | Clean up code on demand |
| `@code-review` | `@code-review <path>` | Review a specific file or PR |
| `@security-scan` | `@security-scan` | Security audit of the workspace |
| `@sdlc-verify` | `@sdlc-verify LUMINA-123` | Re-verify after a fix |
| `@sdlc-qa-verify` | `@sdlc-qa-verify LUMINA-123` | Re-run QA tests after a fix |
| `@sdlc-risk` | `@sdlc-risk LUMINA-123` | Re-assess risk after changes |
| `@systematic-debugging` | `@systematic-debugging` | Root-cause investigation for any bug |
| `@devops-engineer` | `@devops-engineer` | CI/CD, infrastructure, deployment tasks |

### Gate Response Cheat Sheet

| You type | Effect |
|---|---|
| `approve` / `continue` / `yes` / `ok` / `lgtm` | Advance to the next phase |
| `discuss` / `?` + your question | Answer provided, gate re-presented |
| `revise` / `rework` / `redo` + feedback | Current phase re-runs with your feedback |
| `stop` / `pause` / `later` | Pipeline checkpointed and paused |

### Pausing and Resuming

```
# Resume later in the same or a new session
@sdlc resume LUMINA-123
```

Checkpoints are saved in `.vscode/sdlc-checkpoints/LUMINA-123/`.

### Pipeline Artifacts Reference

All artifacts are stored under `docs/artifacts/LUMINA-123/`:

| File | Produced in |
|---|---|
| `problem_spec.md` | Phase 1 |
| `manual-test-cases.md` | Phase 1 |
| `design_spec.md` | Phase 2 |
| `design_review.md` | Phase 3 |
| `implementation_plan.md` | Phase 4 |
| `verification_report.md` | Phase 8 |
| `qa_verification_report.md` | Phase 8 |
| `risk_assessment.md` | Phase 9 |

Checkpoint files are stored under `.vscode/sdlc-checkpoints/LUMINA-123/impl_manifest.md`.

### Branch & PR Naming

```
Branch:    LUMINA-<ID>-short-description
PR title:  LUMINA-<ID>: Short description
```

---

## 7. Common Pitfalls

| Symptom | Cause | Fix |
|---|---|---|
| `pwsh` not found when installing Playwright | PowerShell 5 being used | Install PowerShell 7 and use `pwsh` |
| UI stuck on "Loading…" after API calls | `zone.js` polyfill missing | Add `"polyfills": ["zone.js"]` to `angular.json` build options |
| API tests fail with connection refused | Backend not running | Start the backend first |
| E2E tests fail mid-suite with navigation errors | Vite HMR WebSocket leak from shared browser | Each test class must create its own `IPlaywright + IBrowser` |
| `GET /api/products/search` returns 404 | Route conflict with `{id}` | Register `search` route **before** `{id}` route |
| CORS error in browser console | Backend CORS policy missing | Ensure the backend allows `http://localhost:4200` |
| Proxy not forwarding API calls | `proxy.conf.json` missing or not referenced | Check `"proxyConfig": "proxy.conf.json"` in `angular.json` |
| CSV parse errors at startup | Description contains a comma | Remove commas from description values in `products.csv` |
| Images return 404 at runtime | Files placed outside `public/` | Files must be in `lumina-ui/public/images/products/` |

---

## 8. Quick-Reference Commands

```bash
# ── .NET Backend ──────────────────────────────────────────────────────────
cd lumina-backend
dotnet run                   # start on http://localhost:5166
dotnet watch run             # start with hot reload

# ── Java Backend ──────────────────────────────────────────────────────────
cd lumina-backend
mvn spring-boot:run          # start on http://localhost:8080

# ── Python Backend ────────────────────────────────────────────────────────
cd lumina-backend
pip install -r requirements.txt
uvicorn app.main:app --reload --port 8000   # start on http://localhost:8000

# ── Frontend ──────────────────────────────────────────────────────────────
cd lumina-ui
npm install                  # install dependencies (first time)
ng serve                     # dev server on http://localhost:4200
npm run build                # production build → dist/

# ── Tests (.NET) ──────────────────────────────────────────────────────────
cd lumina-automation
dotnet build
pwsh bin/Debug/net10.0/playwright.ps1 install   # one-time browser install
dotnet test                                       # run all tests
dotnet test --filter "FullyQualifiedName~ApiTests"   # API tests only
dotnet test --filter "FullyQualifiedName~E2eTests"   # E2E tests only
```
