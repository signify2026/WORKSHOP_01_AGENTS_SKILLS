# How to Develop a Feature Using the SDLC Agent Pipeline

This guide walks you through using the LuminaShop AI agent pipeline — defined in `.github/agents/` — to take a feature from raw idea to merged pull request.

---

## Prerequisites

| Requirement | Details |
|---|---|
| VS Code with GitHub Copilot (Agent mode) | Agents are invoked via `@agent-name` in Copilot Chat |
| `.vscode/sdlc-config.json` present | Must have non-empty `ORG_NAME`, `TICKET_PREFIX`, `TECH_STACK`, `CI_CD` |
| A ticket ID | Format: `LUMINA-<number>` (e.g. `LUMINA-42`) |
| Feature branch | `LUMINA-<ID>-short-description` (e.g. `LUMINA-42-add-wishlist`) |

> **Verify the config before you start.** Open `.vscode/sdlc-config.json` and confirm all four mandatory fields are present. The pipeline will not start without them.

---

## The 10-Phase Pipeline at a Glance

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

Every phase transition is **gated**. You must reply `approve` (or `continue` / `yes` / `ok` / `lgtm`) to advance. The pipeline never self-advances.

---

## Quickstart — Run the Full Pipeline

Open GitHub Copilot Chat in **Agent mode** and type:

```
@sdlc LUMINA-123
```

The orchestrator runs all 10 phases in sequence, pausing for your approval at each gate.

### Other Entry Points

| Command | Purpose |
|---|---|
| `@sdlc LUMINA-123` | Start the full pipeline from Phase 0 |
| `@sdlc resume LUMINA-123` | Resume from the last saved checkpoint |
| `@sdlc LUMINA-123 from=architecture` | Jump to a specific phase |
| `@sdlc LUMINA-123 waves` | Force wave-based parallel implementation (for large changesets, 9+ files) |

---

## Phase-by-Phase Walkthrough

### Phase 0 — Onboarding Gate *(automatic, inline)*

The orchestrator reads `.vscode/sdlc-config.json` and verifies:
- `ORG_NAME = LuminaShop`
- `TICKET_PREFIX = LUMINA`
- `TECH_STACK = dotnet-angular`
- `CI_CD = github-actions`

If any field is missing the pipeline halts with instructions to fix the file. No action needed from you unless it fails.

---

### Phase 1 — Requirements + QA Generation

**Agents:** `@sdlc-requirements` (sequential) and `@sdlc-qa-generate` (parallel)

**What happens:**
- `@sdlc-requirements` asks up to 10 clarifying questions across up to 3 rounds. Answer each question honestly — fewer answers = more wrong assumptions.
- Once you approve the draft plan, `@sdlc-requirements` writes `docs/artifacts/LUMINA-123/problem_spec.md`.
- In parallel, `@sdlc-qa-generate` produces `docs/artifacts/LUMINA-123/manual-test-cases.md` and Cucumber feature files in `step-automation/` on a feature branch.

**Artifacts produced:**
```
docs/artifacts/LUMINA-123/problem_spec.md
docs/artifacts/LUMINA-123/manual-test-cases.md
```

**Gate response:** Review both artifacts, then reply `approve`.

> **Tip:** If requirements are genuinely ambiguous, lean on the agent's questions. A good spec now saves hours of rework in Phase 5.

---

### Phase 2 — Architecture

**Agent:** `@sdlc-architecture` (may hand off to `@architect` for deep ADR decisions)

**What happens:**
- The agent reads the entire codebase and `problem_spec.md`.
- It produces `design_spec.md` covering: current architecture analysis, proposed changes, exact file paths, API contracts, data models, ADRs for new dependencies, and a testing strategy.
- No code is written — only interfaces, contracts, and design decisions.

**Artifact produced:**
```
docs/artifacts/LUMINA-123/design_spec.md
```

**Gate response:** Read the spec carefully, then reply `approve` or `revise` with specific feedback.

> **Tip:** Use `@architect` directly (outside the pipeline) for standalone architectural questions or ADR writing that are not tied to a ticket.

---

### Phase 3 — Design Review

**Agent:** `@sdlc-design-review`

**What happens:**
- The agent critically reviews `design_spec.md` — it looks for architectural flaws, missing edge cases, coupling issues, and security gaps.
- It produces `design_review.md` with a verdict: `approve`, `approve_with_concerns`, or `reject`.
- A `reject` verdict feeds findings back to `@sdlc-architecture` for a redesign (max 3 cycles).

**Artifact produced:**
```
docs/artifacts/LUMINA-123/design_review.md
```

**Gate response:** If verdict is `approve` or `approve_with_concerns`, reply `approve`. If `reject`, review the findings and the orchestrator will loop back automatically.

---

### Phase 4 — Implementation Planning

**Agent:** `@sdlc-impl-planning`

**What happens:**
- Reads `problem_spec.md`, `design_spec.md`, and `design_review.md`.
- Produces a self-contained `implementation_plan.md` with ordered implementation steps, pre-implementation baseline instructions, and pipeline continuation info.
- The plan is written so a fresh Copilot session can execute Phase 5 without any prior context.

**Artifact produced:**
```
docs/artifacts/LUMINA-123/implementation_plan.md
```

**Gate response (extended):** After this phase you will be offered a `fresh-session` option:

```
Options: continue | fresh-session (recommended) | discuss | revise
```

- **`fresh-session`** (recommended for large features): The pipeline is paused and checkpointed. Open a **new** Copilot Chat session, optionally switch to a faster/cheaper model, then run `@sdlc resume LUMINA-123`.
- **`continue`**: Proceed in the same session (fine for small changes).

---

### Phase 5 — Implementation *(inline by @sdlc)*

**Agent:** Orchestrator (`@sdlc`) performs this inline.

**What happens (Incremental Testing Protocol):**
1. Full test suite is run — pass/fail counts recorded in `impl_manifest.md` → `## Baseline Test Counts`.
2. Files are edited **one at a time**. After each file edit, the relevant test subset is run.
3. Failures are fixed before moving to the next file — no batching.
4. After all files are changed, the full suite runs again — counts recorded in `## Final Test Counts`.

**Artifacts produced:**
```
.vscode/sdlc-checkpoints/LUMINA-123/impl_manifest.md
```

**Gate response:** Review the manifest and test counts, then reply `approve`.

> **Warning:** Never skip the incremental testing step. Batching changes and testing at the end is explicitly forbidden and breaks the pipeline's integrity guarantees.

---

### Phase 6 — Simplify

**Agent:** `@sdlc-simplify`

**What happens:**
- Reads `impl_manifest.md` to get the list of changed files.
- Reviews each file for code duplication, missing reuse of existing utilities, readability issues, and efficiency improvements.
- **Fixes issues inline** — does not just report them.

**Gate response:** Review the simplification summary in `impl_manifest.md` → `## Simplification`, then reply `approve`.

---

### Phase 7 — Review

**Agents:** `@code-review` + `@security-scan` *(run in parallel)*

**What happens:**
- `@code-review` performs a structured review of all changed files — findings are grouped as Critical / Major / Minor, each anchored to `file:line`.
- `@security-scan` performs an OWASP-style security audit: secrets detection, injection vectors, auth issues, PII leakage, IaC misconfigs.

**Security gate (hard blocker):**

| Finding Severity | Effect |
|---|---|
| **Critical** | Hard blocker — Phase 10 (PR) cannot proceed until resolved |
| **High** | Requires explicit user acknowledgement in chat to continue |
| **Medium / Low** | Noted; addressed in current or next sprint |

**Gate response:** Address any critical/high findings (routes back to Phase 5 for fixes, max 2 cycles), then reply `approve`.

---

### Phase 8 — Verification

**Agents:** `@sdlc-verify` then `@sdlc-qa-verify` *(sequential, after build)*

**What happens:**
- `@sdlc-verify` checks that every acceptance criterion in `problem_spec.md` is covered by the implementation. Produces a `verification_report.md` with status: `passed` / `passed_with_warnings` / `failed` / `blocked`.
- `@sdlc-qa-verify` executes the Cucumber/Playwright tests generated in Phase 1 against the running application. Triages failures: test issues are fixed by the agent; implementation issues are routed back to Phase 5 (max 2 cycles).

**Artifacts produced:**
```
docs/artifacts/LUMINA-123/verification_report.md
docs/artifacts/LUMINA-123/qa_verification_report.md
```

**Gate response:** Review both reports, then reply `approve`.

> **Important:** If any implementation file is changed after Phase 8 completes (e.g. after a Phase 7 fix), verification must be re-run before Phase 10. A passing score against stale code is worthless.

---

### Phase 9 — Risk Assessment

**Agent:** `@sdlc-risk`

**What happens:**
- Adversarial analysis: the agent assumes every component will fail and every input is malicious.
- Evaluates failure modes from user, infrastructure, security, and operational angles.
- Produces `risk_assessment.md` with recommendation: `ship` / `ship_with_monitoring` / `fix_first` / `redesign`.

**Mandatory pre-ship check:** Every `MANDATORY_PRE_SHIP` item with estimated effort ≤ 2 hours blocks Phase 10 and routes back to implementation.

**Artifact produced:**
```
docs/artifacts/LUMINA-123/risk_assessment.md
```

**Gate response:** Review the risk report. If recommendation is `fix_first` or `redesign`, work through the loop (max 3 / 2 cycles respectively). Otherwise reply `approve`.

---

### Phase 10 — PR Creation

**Action:** Invoke the `/create-pr` prompt.

**What happens:**
- A pull request is created targeting `main` (or the configured base branch).
- PR title format: `LUMINA-123: Short description`
- PR body must link the ticket — no exceptions.
- An optional separate test PR may be created for the `step-automation/` changes.

**Branch naming reminder:**
```
LUMINA-123-short-description
```

**The pipeline is NOT complete until a PR URL is produced.**

---

## Using Individual Agents Outside the Pipeline

You can invoke any phase agent standalone without running the full pipeline:

| Agent | Standalone invocation | Use case |
|---|---|---|
| `@sdlc-requirements` | `@sdlc-requirements LUMINA-123 "description..."` | Refine a spec independently |
| `@sdlc-architecture` | `@sdlc-architecture LUMINA-123` | Redesign after a reject |
| `@architect` | `@architect` | Ad-hoc design review or ADR writing |
| `@sdlc-design-review` | `@sdlc-design-review LUMINA-123` | Re-review an updated spec |
| `@sdlc-impl-planning` | `@sdlc-impl-planning LUMINA-123` | Regenerate the plan after spec changes |
| `@sdlc-simplify` | `@sdlc-simplify LUMINA-123` | Clean up code on demand |
| `@code-review` | `@code-review <path>` | Review a specific file or PR |
| `@security-scan` | `@security-scan` | Security audit of the workspace |
| `@sdlc-verify` | `@sdlc-verify LUMINA-123` | Re-verify after a fix |
| `@sdlc-qa-verify` | `@sdlc-qa-verify LUMINA-123` | Re-run QA tests after a fix |
| `@sdlc-risk` | `@sdlc-risk LUMINA-123` | Re-assess risk after changes |
| `@systematic-debugging` | `@systematic-debugging` | Root-cause investigation for any bug |
| `@devops-engineer` | `@devops-engineer` | CI/CD, infrastructure, deployment tasks |

---

## Pausing and Resuming

```
# Pause at any gate
> stop

# Resume later (same or new session)
@sdlc resume LUMINA-123
```

Checkpoints are saved in `.vscode/sdlc-checkpoints/LUMINA-123/`. The resume command loads the last saved state and prints a phase status table before continuing.

---

## Gate Response Cheat Sheet

| You type | Effect |
|---|---|
| `approve` / `continue` / `yes` / `ok` / `lgtm` | Advance to the next phase |
| `discuss` / `?` + your question | Answer provided, gate re-presented |
| `revise` / `rework` / `redo` + feedback | Current phase re-runs with your feedback |
| `stop` / `pause` / `later` | Pipeline checkpointed and paused |

---

## Iteration Limits

| Loop | Max cycles | Triggered by |
|---|---|---|
| Design review rejects architecture | 3 | `verdict = "reject"` in Phase 3 |
| Spec non-compliance requires impl fixes | 2 | `spec_compliant = false` in Phase 7 |
| Security findings require fixes | 2 | Critical/high findings in Phase 7 |
| Risk requires implementation fixes | 3 | `recommendation = "fix_first"` in Phase 9 |
| Risk requires architecture redesign | 2 | `recommendation = "redesign"` in Phase 9 |
| QA verify finds implementation issues | 2 | `qa_status = "failed"` with impl issues in Phase 8 |

When any limit is exceeded, the pipeline halts with instructions. Use `@sdlc resume LUMINA-123` or `@sdlc LUMINA-123 from=<phase>` to recover manually.

---

## Artifacts Reference

All artifacts are stored under `docs/artifacts/LUMINA-123/`:

| File | Produced in | Required sections |
|---|---|---|
| `ticket-context.md` | Phase 1 | Raw ticket description |
| `problem_spec.md` | Phase 1 | Meta, Problem Statement, Requirements, Acceptance Criteria, Constraints, Non-Goals, Assumptions, Edge Cases, Backward Compatibility, Glossary |
| `manual-test-cases.md` | Phase 1 | QA test cases per acceptance criterion |
| `design_spec.md` | Phase 2 | Meta, Problem Spec Reference, Current Architecture, Architecture, API Contracts, Data Models, Decisions (ADRs), Implementation Guidelines, Testing Strategy, Security Considerations |
| `design_review.md` | Phase 3 | Meta, Summary, Findings, Sign-Off |
| `implementation_plan.md` | Phase 4 | Implementation Steps, Pipeline Continuation, Pre-Implementation Baseline |
| `verification_report.md` | Phase 8 | Meta, Summary, Requirement Coverage, Test Results, Recommendations |
| `qa_verification_report.md` | Phase 8 | QA execution results |
| `risk_assessment.md` | Phase 9 | Meta, Summary, Failure Modes, Sign-Off |

Checkpoint files are stored under `.vscode/sdlc-checkpoints/LUMINA-123/`:

| File | Contents |
|---|---|
| `impl_manifest.md` | Summary, Baseline Test Counts, Final Test Counts, Files Created, Files Modified, Test Files, Simplification |

---

## Forbidden Actions (Pipeline Enforced)

- `git push --force` to `main`, `master`, or any release branch
- Creating a PR without a `LUMINA-xxx` ticket ID in the title and body
- Committing `.env` files, API keys, credentials, or passwords
- Logging PII (email, phone, name, address, payment data)
- Disabling CI checks (`--no-verify`, `ci skip`) without explicit user confirmation
- Proceeding past a Phase 7 critical security finding without resolution
- Advancing to Phase 10 with a stale Phase 8 verification (if files changed after verification ran)
