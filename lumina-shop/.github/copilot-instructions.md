# LuminaShop - Copilot Instructions (PDLC Compatible)

## Project Overview
LuminaShop is an e-commerce platform for smart lighting products. It consists of:
- **lumina-ui**: Angular 19 frontend with standalone components
- **lumina-backend**: .NET 10 ASP.NET Core Web API
- **lumina-automation**: xUnit + Playwright test suite

## Technology Stack
- **Frontend**: Angular 19, TypeScript 5.5+, SCSS, Standalone Components
- **Backend**: .NET 10, ASP.NET Core, C# 13
- **Data**: CSV/Excel files (no database server)
- **Testing**: xUnit, FluentAssertions, Moq, Playwright

## Core Behavioral Principles

1. **Security-first.** Never commit secrets, credentials, or PII. Flag any discovered secrets immediately.
2. **Minimal blast radius.** Prefer targeted, reversible changes. Ask before touching shared infrastructure.
3. **Explain, don't just do.** For non-trivial changes, briefly explain reasoning before making them.
4. **Fail loud, fail safe.** Surface errors clearly rather than silently swallowing them.
5. **Backward compatible by default.** Additive over subtractive. Never remove defaults without blast radius check.

## Forbidden Actions

- `git push --force` to `main`, `master`, or any release branch
- Creating a PR without a `LUMINA-xxx` ticket ID
- Committing `.env` files, API keys, credentials, or passwords
- Logging PII (email, phone, name, address, payment data) to any monitoring tool
- Dropping/truncating data files without explicit, confirmed user instruction
- Disabling CI checks (`--no-verify`, `ci skip`) unless the user explicitly confirms
- Deleting files or directories with `rm` — use `trash` or confirm with the user first

## SDLC Pipeline Integration

This workspace supports a 10-phase gated pipeline. Entry point: `@sdlc` in Copilot Chat (Agent mode).

```
@sdlc LUMINA-123                    # start the pipeline for a ticket
@sdlc resume LUMINA-123             # resume from last checkpoint
@sdlc LUMINA-123 from=architecture  # start at a specific phase
```

| # | Phase | Agent | Artifact |
|---|-------|-------|----------|
| 1 | Requirements | `@sdlc-requirements` | `docs/artifacts/<TICKET>/problem_spec.md` |
| 2 | Architecture | `@sdlc-architecture` → `@architect` | `design_spec.md` + ADR |
| 3 | Design Review | `@sdlc-design-review` | `design_review.md` |
| 4 | Impl Planning | `@sdlc-impl-planning` | `impl_manifest.md` |
| 5 | Implementation | orchestrator (inline) | source changes |
| 6 | Simplify | `@sdlc-simplify` | refactored files |
| 7 | Review | `@code-review`, `@security-scan` | review notes |
| 8 | Verify | `@sdlc-verify` | coverage matrix |
| 9 | Risk | `@sdlc-risk` | ship/no-ship recommendation |
| 10 | PR | `/create-pr` prompt | GitHub PR |

**Phase transitions are gated**: Reply `approve` / `continue` to proceed, `reject` / `revise` to rework.

**Artifacts stored in**: `docs/artifacts/<TICKET>/`

## Branch & PR Naming

Every change must be traceable to a ticket:

- **Branch:** `LUMINA-<ID>-short-description` (e.g., `LUMINA-42-add-cart-feature`)
- **PR Title:** `LUMINA-<ID>: Short description`
- **PR Body:** Must link the ticket — required, no exceptions.

## Coding Standards

### C# / .NET
- Use file-scoped namespaces
- Prefer records for DTOs
- Use primary constructors where appropriate
- Use async/await throughout
- Use nullable reference types
- Follow Clean Architecture: Controllers → Services → Repositories

### Angular / TypeScript
- Use standalone components (no NgModules)
- Use Angular Signals for state management
- Use strict TypeScript settings
- Prefer `inject()` function over constructor injection
- Use OnPush change detection strategy

## Architecture Patterns

### Backend
- REST API with OpenAPI/Swagger documentation
- Repository pattern for data access (CSV/Excel files)
- Service layer for business logic
- DTOs for API responses (never expose domain entities)
- Dependency injection for all services

### Frontend
- Feature-based folder structure
- Lazy-loaded routes
- Shared components in `/shared` folder
- HTTP interceptors for auth and error handling
- Environment-based configuration

## Implementation Safety Rules

1. **Test baseline first.** Run full test suite before modifying ANY file. Record pass/fail counts.
2. **Test after each file change.** Don't batch changes and test at the end.
3. **Never remove defaults without checking blast radius.** Grep all usages; run tests first.
4. **Use `git stash` to verify baseline.** If unsure whether failures are pre-existing: stash, test, pop.
5. **Check infrastructure impact.** Health endpoints, startup sequences, API response shapes.

## SDLC Guards Extension

Before sensitive operations, agents must invoke these tools explicitly:

| Tool | Call BEFORE | If `blocked = true` |
|------|-------------|---------------------|
| `#sdlc_prompt_guard` | User text leaving workspace (HTTP call, commit, PR body) | Refuse; ask user to redact |
| `#sdlc_env_guard` | Reading/editing `.env*` files or commands referencing `.env` | Refuse; ask for non-secret value |
| `#sdlc_command_guard` | Executing any shell command | Refuse; explain the risk |

**Allowlist for `sdlc_env_guard`:** `.env.example`, `.env.sample`, `.env.template`

**Never echo sensitive values back** — reference by category (e.g., "an API key was detected near line 42").

## Testing Requirements

- Unit tests for all services and repositories
- Integration tests for API endpoints
- E2E tests for critical user flows (catalog, cart, checkout)
- Target 80% code coverage

## API Conventions

- Use kebab-case for URLs: `/api/products`, `/api/shopping-cart`
- Return proper HTTP status codes (200, 201, 400, 404, 500)
- Use pagination for list endpoints
- Include `Content-Type: application/json` headers

## File Naming

- C#: PascalCase for files matching class names
- Angular: kebab-case with suffix (e.g., `product-card.component.ts`)
- Tests: `{ClassName}Tests.cs` or `{feature}.spec.ts`
