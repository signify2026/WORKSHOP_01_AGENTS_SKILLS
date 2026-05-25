# LuminaShop SDLC Agent System — Workshop Overview

> **15 specialised AI agents** orchestrated into a **10-phase gated pipeline** that takes a feature ticket all the way from raw requirements to a merged pull request — with human approval at every gate.

---

## 🗺️ Agent Inventory at a Glance

| # | Agent | Type | Role | Key Output |
|---|-------|------|------|-----------|
| 1 | **@sdlc** | Orchestrator | Chains all 10 phases, manages checkpoints, enforces gates | Pipeline state, PR URL |
| 2 | **@sdlc-requirements** | Phase 1 | Turns vague tickets into rigorous specs (asks 10 questions first) | `problem_spec.md` |
| 3 | **@sdlc-qa-generate** | Phase 1 | Generates Cucumber test stubs + manual test cases (parallel with requirements) | `manual-test-cases.md` + feature files |
| 4 | **@sdlc-architecture** | Phase 2 | Designs interfaces, data models, ADRs — zero implementation code | `design_spec.md` |
| 5 | **@architect** | Satellite | Ad-hoc ADR writing and pattern evaluation; called by sdlc-architecture for deep decisions | Architecture Decision Records |
| 6 | **@sdlc-design-review** | Phase 3 | Adversarial critique of the design before a line of code is written | `design_review.md` (approve / reject) |
| 7 | **@sdlc-impl-planning** | Phase 4 | Produces a self-contained plan a fresh Copilot session can execute with no prior history | `implementation_plan.md` |
| 8 | **@sdlc** (inline) | Phase 5 | Edits code directly — one file at a time, tests after every change | `impl_manifest.md` |
| 9 | **@sdlc-simplify** | Phase 6 | Reads the changed file list, fixes dead code / duplication / naming inline | Updated source files |
| 10 | **@code-review** | Phase 7 | Structured line-anchored code review for .NET 10 + Angular 19 | Critical / Major / Minor findings |
| 11 | **@security-scan** | Phase 7 | OWASP Top 10 audit — secrets, injection, auth, IaC misconfig (parallel with code-review) | Severity-ranked findings |
| 12 | **@sdlc-verify** | Phase 8 | Verifies implementation against every requirement and acceptance criterion | `verification_report.md` |
| 13 | **@sdlc-qa-verify** | Phase 8 | Runs generated tests on the live application, triages failures (test bug vs impl bug) | `qa_verification_report.md` |
| 14 | **@sdlc-risk** | Phase 9 | Adversarial pre-ship risk analysis — thinks like an attacker, an SRE at 3am, a power user | `risk_assessment.md` |
| 15 | **@devops-engineer** | Standalone | GitHub Actions pipelines + Azure IaC (no pipeline equivalent) | Workflows, Bicep/Terraform |
| 16 | **@systematic-debugging** | Standalone | Root-cause investigation before any fix — 1 change at a time with verification | Root-cause diagnosis |

---

## 🔄 Full Pipeline Flow Diagram

```mermaid
flowchart TB
    classDef orch fill:#1a3a6b,color:#fff,stroke:#0d1f3c
    classDef agent fill:#0078d4,color:#fff,stroke:#005a9e
    classDef gate fill:#107c10,color:#fff,stroke:#0a5a0a
    classDef standalone fill:#8764b8,color:#fff,stroke:#5e3d8f
    classDef terminal fill:#323130,color:#fff,stroke:#201f1e
    classDef loopedge stroke:#d83b01,stroke-dasharray:5 5

    START([User invokes @sdlc LUMINA-123]):::terminal

    START --> ORCH["ORCHESTRATOR · @sdlc
    Chains all phases · manages checkpoints · enforces human gates"]:::orch

    ORCH --> P0["Phase 0 · Onboarding Gate
    Reads sdlc-config.json — verifies ORG, TICKET PREFIX, TECH STACK, CI/CD"]:::orch

    P0 --> G0(["Gate 0 ✅"]):::gate

    G0 --> P1

    subgraph P1["Phase 1 — Requirements  ← run in PARALLEL →"]
        R1A["sdlc-requirements
        Asks 10 questions before writing anything
        Output: problem_spec.md"]:::agent
        R1B["sdlc-qa-generate
        Derives test cases from acceptance criteria
        Output: manual-test-cases.md + Cucumber stubs"]:::agent
    end

    P1 --> G1(["Gate 1 ✅"]):::gate --> P2

    subgraph P2["Phase 2 — Architecture"]
        R2A["sdlc-architecture
        Designs interfaces, data models, ADRs
        Output: design_spec.md  — zero code written"]:::agent
        R2B["architect  satellite
        Deep pattern decisions, ADR writing
        Called on-demand by sdlc-architecture"]:::standalone
        R2A <-.->|optional handoff| R2B
    end

    P2 --> G2(["Gate 2 ✅"]):::gate --> P3

    subgraph P3["Phase 3 — Design Review"]
        R3["sdlc-design-review
        Adversarial critique before implementation
        Verdict: approve · approve_with_concerns · reject
        Output: design_review.md"]:::agent
    end

    P3 -. "reject  max 3 times" .-> P2
    P3 --> G3(["Gate 3 ✅"]):::gate --> P4

    subgraph P4["Phase 4 — Implementation Planning"]
        R4["sdlc-impl-planning
        Self-contained plan from all prior artifacts
        Output: implementation_plan.md
        ⭐ Fresh Copilot session recommended after this phase"]:::agent
    end

    P4 --> G4(["Gate 4 ✅
    fresh-session
    recommended"]):::gate --> P5

    subgraph P5["Phase 5 — Implementation  ← inline by orchestrator →"]
        R5["@sdlc edits source code directly
        One file → test → one file → test
        Records baseline and final test counts
        Output: impl_manifest.md"]:::orch
    end

    P5 --> G5(["Gate 5 ✅"]):::gate --> P6

    subgraph P6["Phase 6 — Simplify"]
        R6["sdlc-simplify
        Reads changed files from impl_manifest.md
        Fixes inline: dead code · duplication · unclear naming"]:::agent
    end

    P6 --> G6(["Gate 6 ✅"]):::gate --> P7

    subgraph P7["Phase 7 — Review  ← run in PARALLEL →"]
        R7A["code-review
        Line-anchored findings for .NET 10 + Angular 19
        Severity: Critical / Major / Minor"]:::agent
        R7B["security-scan
        OWASP Top 10 · secrets · injection · auth gaps
        Critical finding = HARD BLOCKER for PR"]:::agent
    end

    P7 -. "critical security finding  max 2 times" .-> P5
    P7 --> G7(["Gate 7 ✅"]):::gate --> P8

    subgraph P8["Phase 8 — Verification  ← run sequentially →"]
        R8A["sdlc-verify
        Checks every requirement and AC against the code
        Output: verification_report.md"]:::agent
        R8A --> R8B["sdlc-qa-verify
        Executes generated tests on the live application
        Triages: test bug vs implementation bug
        Output: qa_verification_report.md"]:::agent
    end

    P8 -. "verification failed  max 2 times" .-> P5
    P8 --> G8(["Gate 8 ✅"]):::gate --> P9

    subgraph P9["Phase 9 — Risk Assessment"]
        R9["sdlc-risk
        Thinks like: attacker · SRE at 3am · power user · disgruntled insider
        Recommendation: ship · ship_with_monitoring · fix_first · redesign
        Output: risk_assessment.md"]:::agent
    end

    P9 -. "fix_first  max 3 times" .-> P5
    P9 -. "redesign  max 2 times" .-> P2
    P9 --> G9(["Gate 9 ✅"]):::gate --> P10

    subgraph P10["Phase 10 — PR Creation"]
        R10["/create-pr prompt
        Implementation PR + optional separate test PR
        Pipeline is NOT complete until a real PR URL is produced"]:::orch
    end

    P10 --> DONE(["Pipeline Complete · PR URL on GitHub 🎉"]):::terminal

    subgraph STANDALONE["Standalone Agents  — invoked ad-hoc, outside the pipeline"]
        direction LR
        S1["devops-engineer
        GitHub Actions CI/CD pipelines
        Azure IaC: Bicep and Terraform"]:::standalone
        S2["systematic-debugging
        Root-cause FIRST, then fix
        One change at a time, verify after each"]:::standalone
    end
```

---

## 📋 Phase-by-Phase Details

### Phase 0 — Onboarding Gate *(inline check)*
Reads `.vscode/sdlc-config.json` and validates four required fields: `ORG_NAME`, `TICKET_PREFIX`, `TECH_STACK`, `CI_CD`. If any are missing the pipeline halts immediately and asks the user to supply them. Nothing proceeds without a valid config.

---

### Phase 1 — Requirements *(parallel)*

| | @sdlc-requirements | @sdlc-qa-generate |
|---|---|---|
| **Prime Directive** | "Ask 10 questions before writing 1 requirement" | "Generate tests from acceptance criteria, not from code" |
| **Input** | Feature description / GitHub issue | `jira-context.md` + BRD knowledge |
| **Output** | `problem_spec.md` | `manual-test-cases.md` + Cucumber feature stubs |
| **Guardrails** | Never writes spec without explicit user approval on draft | Tests coverage criteria, not implementation details |
| **Max rounds** | 3 interrogation rounds; remaining gaps → Assumptions | — |

**Gate 1**: User reviews both artifacts before architecture begins.

---

### Phase 2 — Architecture

**@sdlc-architecture** — Design Architect  
Reads the codebase first (no greenfield shortcuts), designs exact file paths, component interfaces, data models, and documents every external dependency with an ADR comparing ≥2 alternatives. Writes `design_spec.md`. **Produces zero implementation code.**

**@architect** *(satellite, optional)*  
Called by `sdlc-architecture` when a deep pattern decision is needed (e.g. "repository pattern vs CQRS"). Writes standalone ADRs, evaluates options, advises — never touches source code. Also available standalone for ad-hoc design questions.

**Gate 2**: Human reviews the architecture before critique.

---

### Phase 3 — Design Review

**@sdlc-design-review** — Design Critic  
"Challenge everything. Accept nothing at face value." Reads both `problem_spec.md` and `design_spec.md`. Produces `design_review.md` with structured findings and a final verdict:

| Verdict | Meaning | What happens |
|---------|---------|--------------|
| `approve` | Ready to plan implementation | Proceed to Phase 4 |
| `approve_with_concerns` | Proceed with named caveats | Proceed with concerns logged |
| `reject` | Fundamental issues found | Return to Phase 2 (max 3 times) |

**Gate 3**: Human confirms before moving to planning.

---

### Phase 4 — Implementation Planning

**@sdlc-impl-planning** — Self-Contained Planner  
Reads all three prior artifacts (problem spec, design spec, design review) and distils them into `implementation_plan.md` — a document complete enough that **a brand-new Copilot session with no history** can execute it correctly.

> ⭐ **Fresh Session Recommended**: After Phase 4, Gate 4 offers a "fresh-session" option. The reasoning-heavy context window from Phases 1–4 is replaced with a focused implementation context window for Phases 5–10.

---

### Phase 5 — Implementation *(inline by orchestrator)*

The **only phase the orchestrator executes directly** — it edits source code without handing off.

**Incremental Testing Protocol:**
1. Run full test suite → record baseline counts in `impl_manifest.md`
2. Edit **one file** → run relevant tests → fix failures before next file
3. When all changes done → run full suite → record final counts
4. Record all created/modified files in `impl_manifest.md`

If 9+ files need touching, the orchestrator switches to **wave-based** execution (parallel-friendly batches with testing between waves).

---

### Phase 6 — Simplify

**@sdlc-simplify** — Code Quality Cleanup  
Reads the file list from `impl_manifest.md` and reviews each changed file for:
- **Dead code**: unused imports, unreachable branches, commented-out blocks
- **Duplication**: copy-pasted logic that belongs in a shared function
- **Naming**: variables and functions that don't convey intent

**Fixes inline** — does not just report. This is not a full code review (that's Phase 7).

---

### Phase 7 — Review *(parallel)*

| | @code-review | @security-scan |
|---|---|---|
| **Focus** | Correctness, types, patterns, tests | Vulnerabilities, OWASP Top 10 |
| **Tech** | .NET 10 C# + Angular 19 TypeScript | All files, IaC, configs, secrets |
| **Output** | Line-anchored findings (Critical/Major/Minor) | Severity-ranked findings |
| **Hard gate** | — | **Critical = pipeline blocked until resolved** |
| **High severity** | — | Requires explicit user acknowledgement to proceed |

**Loop-back**: Critical security findings route back to Phase 5 (max 2 iterations).

---

### Phase 8 — Verification *(sequential)*

**@sdlc-verify** runs first:  
"Verify, don't validate." Checks that everything **required actually exists and functions as specified** — not just that what exists is correct. Scores the implementation against every requirement and AC. Produces `verification_report.md` with status `passed / passed_with_warnings / failed / blocked`.

**@sdlc-qa-verify** runs second (after verify passes):  
Executes the Cucumber tests generated in Phase 1 against the live application. Triages every failure:
- **Test bug** → fixes the test itself
- **Implementation bug** → routes back to dev (Phase 5)

One rerun allowed after test fixes. Produces `qa_verification_report.md`.

**Loop-back**: Verification failed routes back to Phase 5 (max 2 iterations).

---

### Phase 9 — Risk Assessment

**@sdlc-risk** — The Adversary  
"Your job is to BREAK things." Reads the full implementation and thinks like:
- A malicious user trying to steal data
- A competitor disrupting service on a high-traffic day
- A script kiddie scanning for OWASP Top 10
- An SRE paged at 3am during a cascading failure
- A power user doing what nobody anticipated

Issues one of four recommendations:

| Recommendation | Meaning | Next step |
|----------------|---------|-----------|
| `ship` | No blocking risks | Proceed to Phase 10 |
| `ship_with_monitoring` | Risks exist but manageable | Add monitoring, proceed |
| `fix_first` | Implementation risks must be resolved | Back to Phase 5 (max 3×) |
| `redesign` | Architectural risks found | Back to Phase 2 (max 2×) |

> ⚠️ `ship_with_monitoring` does not mean "do nothing" — every unresolved mandatory pre-ship item with effort ≤2h blocks Phase 10.

---

### Phase 10 — PR Creation *(mandatory)*

Invokes `/create-pr` prompt. Produces:
- **Implementation PR** — all source changes
- **Test PR** *(optional)* — if tests live in a separate repository

**The pipeline is NOT complete until a real PR URL appears on GitHub.** Phase 9 completing does not end the pipeline.

---

## 🔧 Standalone Agents *(outside the pipeline)*

### @devops-engineer
Handles everything CI/CD and cloud infrastructure. No equivalent phase agent in the SDLC pipeline.
- GitHub Actions workflows (build, test, deploy, security scans)
- Azure IaC: Bicep templates, Terraform modules
- Supports: Azure App Service, Static Web Apps, Container Apps
- Philosophy: "Pipelines are code. Build once, deploy everywhere. Ship security left."

### @systematic-debugging
For bugs where previous fix attempts failed or the root cause is genuinely unclear.
- **Root cause first, always** — never proposes a fix without identifying the cause
- **One change at a time** — verify after each, never batch
- **Never disable a failing test** — investigate why it fails
- Stops and questions the architecture if 3+ fixes have failed

---

## ⚙️ Key Pipeline Rules

### Human Approval Gates
Every phase ends with a gate. The orchestrator **stops and waits** — it never auto-advances.

| User says | What happens |
|-----------|-------------|
| approve / yes / ok / lgtm | Next phase starts immediately |
| discuss / ? | Orchestrator answers, re-presents same gate |
| revise / rework | Re-runs the current phase with feedback |
| stop / pause | Saves checkpoint, prints resume command |

### Iteration Limits

| Loop | Max | Trigger |
|------|-----|---------|
| Design review rejects architecture | 3× | `reject` verdict in Phase 3 |
| Security findings require implementation fixes | 2× | Critical/high in Phase 7 |
| Verification failure requires implementation fixes | 2× | `failed` in Phase 8 |
| Risk requires implementation fixes | 3× | `fix_first` in Phase 9 |
| Risk requires architecture redesign | 2× | `redesign` in Phase 9 |

When any limit is exceeded: pipeline halts, saves checkpoint, prints manual recovery instructions.

### Checkpoint & Resume
State is saved after every phase via the `sdlc` MCP server.  
Resume at any point with: `@sdlc resume LUMINA-123`  
Jump to a specific phase with: `@sdlc LUMINA-123 from=architecture`

---

## 🎯 Usage Examples

```
@sdlc LUMINA-123                          # Full pipeline from the beginning
@sdlc resume LUMINA-123                   # Continue from last saved checkpoint
@sdlc LUMINA-123 from=design-review       # Start at a specific phase
@sdlc LUMINA-123 waves                    # Force wave-based parallel implementation

@sdlc-requirements LUMINA-123 "..."      # Run requirements phase standalone
@sdlc-architecture LUMINA-123            # Run architecture phase standalone
@architect                               # Ad-hoc design consultation / ADR
@code-review src/Controllers/CartController.cs
@security-scan                           # Scan entire workspace
@devops-engineer                         # CI/CD or Azure infrastructure help
@systematic-debugging                    # Root-cause a bug
```

---

## 📁 Artifact Map

```
docs/artifacts/<TICKET>/
├── ticket-context.md          ← Phase 1 input (from GitHub Issue or user)
├── problem_spec.md            ← Phase 1 output (@sdlc-requirements)
├── manual-test-cases.md       ← Phase 1 output (@sdlc-qa-generate)
├── design_spec.md             ← Phase 2 output (@sdlc-architecture)
├── design_review.md           ← Phase 3 output (@sdlc-design-review)
├── implementation_plan.md     ← Phase 4 output (@sdlc-impl-planning)
├── verification_report.md     ← Phase 8 output (@sdlc-verify)
├── qa_verification_report.md  ← Phase 8 output (@sdlc-qa-verify)
└── risk_assessment.md         ← Phase 9 output (@sdlc-risk)

.vscode/sdlc-checkpoints/<TICKET>/
└── impl_manifest.md           ← Phase 5/6 output (orchestrator + @sdlc-simplify)
```
