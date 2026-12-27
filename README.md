# NET-Tutos

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C# 14](https://img.shields.io/badge/C%23-14.0-239120?logo=csharp)](https://learn.microsoft.com/dotnet/csharp/)
[![Projects](https://img.shields.io/badge/Solution-29_Projects-512BD4)](NET-Tutos.slnx)
[![Tests](https://img.shields.io/badge/Tests-492%2F492_Ecosystem-10B981)](#test-suite-summary)
[![Coverage](https://img.shields.io/badge/Line_Coverage-80.2%25_(CI_%E2%89%A570%25)-10B981)](docs/TESTING_STRATEGY_AND_TEST_CASES.md)
[![Flutter Submodule](https://img.shields.io/badge/Mobile-NET--Tutos--Mobile_(Flutter)-02569B?logo=flutter&logoColor=white)](https://github.com/KaitoDeus/NET-Tutos-Mobile)
[![VS Code Extension](https://img.shields.io/badge/VS_Code-Atus_v0.2.0-007ACC?logo=visualstudiocode&logoColor=white)](extensions/vscode-atus)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

**NET-Tutos** is a bilingual (VI/EN) .NET 10 & C# 14 developer learning platform combining an interactive coding LMS, out-of-process Roslyn C# sandbox, read-only SQL playground, and **Atus** AI tutor across web, VS Code, and mobile. It pairs a **Microsoft YARP** gateway and **ASP.NET Core 10 MVC BFF** with four **4-layer DDD microservices**, Redis/RabbitMQ/Kafka messaging, `pgvector` hybrid RAG, and full OpenTelemetry observability.

> **Portfolio Showcase Note:** The distributed microservices, Kafka, Redis 7, `pgvector`, Prometheus/Grafana/Tempo, `.NET Aspire`, and Kubernetes Helm stack are **intentionally retained** to demonstrate senior .NET architecture patterns. Every microservice call uses **Strangler Fig fallback**, so the Web BFF runs standalone on SQLite with zero external containers when evaluating locally.

---

## Architecture

```mermaid
flowchart LR
    Clients["Web / VS Code / Flutter"] --> Gateway["YARP Gateway (:5000)<br/>Quotas • Correlation ID • /metrics"]
    Gateway --> Web["Web BFF (:5001)<br/>MVC • SignalR • OAuth • RAG"]
    Gateway --> Runner["CodeRunner (:5002)<br/>Roslyn Worker Pool"]
    Gateway --> Gamif["Gamification (:5004)<br/>XP • Streaks • Badges"]
    Gateway --> Ai["AiTutor (:5006)<br/>Big-O • Diagnostics • Interview"]
    Gateway --> Cat["Catalog (:5008)<br/>Curriculum • Exams • Certs"]

    Web -. "Fallback" .-> Runner
    Web -. "Fallback" .-> Gamif
    Web -. "Fallback" .-> Ai
    Web -. "Fallback" .-> Cat

    Web --> Data[("PostgreSQL 17 pgvector<br/>Redis 7 • RabbitMQ • Kafka")]
    Gamif --> Data
    Obs["Prometheus (:9090)<br/>Tempo (:4317) • Grafana (:3000)"] --> Gateway
    Obs --> Web
```

**Solution (`NET-Tutos.slnx`, 29 projects):**
- `00. Gateways` — `NET-Tutos.YarpGateway` (reverse proxy, Redis sliding-window rate limits, sticky affinity, OTLP)
- `01. Presentation` — `src/Presentation/Web` (ASP.NET Core 10 MVC BFF, Razor views, SignalR hubs, strict nonce CSP `script-src-attr 'none'`, RFC 6238 TOTP MFA)
- `02. Services` — `CodeRunner` (+ out-of-process `CodeRunner.Worker`), `Gamification`, `AiTutor`, `Catalog` (`Domain`, `Application`, `Infrastructure`, `API`)
- `03. Infrastructure` — `BuildingBlocks.Common` (OpenTelemetry, Prometheus exporter, `RoslynSemanticSandbox`, `SandboxGuardrails`) & `BuildingBlocks.EventBus` (MassTransit `8.3.7` Apache 2.0 + Kafka)
- `04. Tests` — 7 xUnit test projects covering Unit, Integration, Gateway, and all 4 microservices
- `05. Orchestration` — `NET-Tutos.AppHost` (`.NET Aspire 13.6.5`)

---

## Screenshots

| Home (Bilingual LMS & Two-Column Hero) | C# 14 Playground (Dark Mode, Live Roslyn Output) |
| :---: | :---: |
| ![NET-Tutos Home](docs/assets/home.png) | ![NET-Tutos C# Playground](docs/assets/playground.png) |

| Interview Prep & Adaptive RAG Recommendations | Grafana Observability (`nettutos-overview`) |
| :---: | :---: |
| ![NET-Tutos Interview Prep](docs/assets/interview.png) | ![Grafana Observability](docs/assets/grafana-overview.png) |

---

## Key Capabilities

- **Web LMS & Assessment (`src/Presentation/Web`)** — 8 categories, **101/101 bilingual VI/EN tutorials**, **161 bilingual quiz questions**, **14 coding challenges** (56 test cases), **12 read-only SQL challenges**, **30 Leitner flashcards**, 3 capstone projects, Study Planner, CheatSheet, Timed Exams, QuestPDF/QR certificates, SignalR **1v1 Coding Arena**, GitHub/Google OAuth 2.0 SSO, Geo-IP language detection (`VN` → `vi`, global → `en`), SEO sitemaps & dynamic OG SVGs.
- **Microservices & Observability (`src/Services`, `observability/`, `deploy/helm/nettutos/`)** — 13-container Docker Compose topology with PostgreSQL 17 `pgvector`, Redis 7 (L1/L2 cache + DataProtection + SignalR backplane), RabbitMQ, Apache Kafka KRaft, Prometheus (`:9090`), Grafana Tempo (`:3200/:4317`), and pre-provisioned Grafana dashboards (`:3000`). Includes Kubernetes Helm chart with PVCs, alert rules, and Cert-Manager TLS.
- **Atus AI Tutor, Hybrid RAG & Sandboxed Roslyn** — Gemini integration with `x-goog-api-key` auth, offline bilingual RAG fallback across 11 core .NET topics, `pgvector` HNSW + TF-IDF 4-source hybrid search, Big-O review, xUnit test generation, 3-dimension mock interview + live coding whiteboard, Neural TTS cache, and `OutOfProcessWorkerPool` (`N=2` pre-warmed disposable OS processes + `RoslynSemanticSandbox` syntax/SemanticModel allowlist).
- **Companion Clients**
  - **Mobile (Flutter/Dart):** Standalone repo **[`KaitoDeus/NET-Tutos-Mobile`](https://github.com/KaitoDeus/NET-Tutos-Mobile)** linked as a Git submodule at `mobile-flutter/` ([Release `v1.0.1` APK](https://github.com/KaitoDeus/NET-Tutos-Mobile/releases/tag/v1.0.1), all 13+ screens, offline Leitner/tutorial/SQL/challenge caches, C# Code Playground, Coding Challenges judge, Arena, Projects, Activity, TOTP MFA 2-step login, CheatSheet, Certificates, Planner, Exams, Leaderboard & 10 localized badges).
  - **VS Code Extension (`extensions/vscode-atus` v0.2.0):** Sidebar Atus chat, inline diagnostics, Big-O review, xUnit generator, SQL practice, quick quiz, and lesson progress sync.
- **GitOps & Security Automation (`.github/`)** — CI (`ci.yml`), CVE scanning (`security-audit.yml`), Helm deployment (`helm-deploy.yml`), semantic releases (`auto-release.yml`), plus `auto-pr.yml`, `auto-merge.yml`, and `scripts/New-AutoPullRequest.ps1`. Zero committed secrets; `0` NuGet CVEs.

---

## Quick Start

### Clone (including Flutter submodule)
```bash
git clone --recurse-submodules https://github.com/KaitoDeus/NET-Tutos.git
cd NET-Tutos
```

### Option 1 — Full 13-Container Ecosystem (Docker Compose)
```bash
cp .env.example .env   # optional: configure OAuth, Gemini, or SMTP keys
docker compose up -d --build
```
- **Web App (via YARP):** `http://localhost:5000` (direct BFF: `http://localhost:5001`)
- **Microservices:** CodeRunner `:5002` • Gamification `:5004` • AiTutor `:5006` • Catalog `:5008`
- **Observability:** Prometheus `:9090` • Grafana `:3000` • Tempo `:3200` • RabbitMQ UI `:15672`

### Option 2 — Standalone Web BFF (SQLite Fallback, No Docker)
```bash
dotnet run --project src/Presentation/Web/web.csproj
# or use the lifecycle CLI:
./scripts/nettutos.ps1 up local
./scripts/nettutos.ps1 status
```

### Option 3 — VS Code Extension (`extensions/vscode-atus`)
```bash
cd extensions/vscode-atus
npm ci
npm run lint && npm test
```

### Option 4 — Companion Flutter Mobile App (`mobile-flutter/`)
```bash
git submodule update --init --recursive   # if cloned without --recurse-submodules
cd mobile-flutter
flutter pub get
flutter run --dart-define=API_BASE_URL=http://10.0.2.2:5262
```
See [`KaitoDeus/NET-Tutos-Mobile`](https://github.com/KaitoDeus/NET-Tutos-Mobile) for full Android/iOS setup and standalone CI.

---

## Test Suite Summary

**Ecosystem Total: `492 / 492` Automated Tests** (`450` in `NET-Tutos` + `42` in `NET-Tutos-Mobile`) • **Deduplicated `.NET` Line Coverage: `80.2%` (`37,781 / 47,100`, branch `41.1%`, `**/Migrations/*.cs` excluded, CI gate `>= 70%`)**:

| Suite | Count | Scope |
| :--- | :---: | :--- |
| `NET-Tutos.UnitTests` | 185 | Roslyn, AI offline RAG, 101/101 EN translations, 161 quizzes, SQL, Arena, Redis, OTel/Prometheus histograms & alerts, `ArchitectureBoundaryTests`, SEO |
| `NET-Tutos.IntegrationTests` | 80 | Isolated SQLite HTTP pipeline, OWASP Top 10:2025, MFA/CSP, `MobileTwoFactorAuthTests`, `StranglerFigFallbackTests`, `AppDbContextMigrationTests`, Projects/Activity APIs |
| `NET-Tutos.AiTutor.Tests` | 57 | Big-O, compiler diagnostics, xUnit synthesis, interview rubric, `AiTutorApiHostTests` (`77.4%` API host), `AiTutorDomainBranchTests` (`92.8%` branch) |
| `NET-Tutos.CodeRunner.Tests` | 47 | `RoslynSemanticSandbox`, out-of-process worker pool, 16-way concurrency & infinite-loop kill, `CodeRunnerApiHostTests` (`58.7%` API host), `CodeRunnerDomainBranchTests` (`93.3%` branch) |
| `NET-Tutos.Gamification.Tests` | 37 | XP/Streak domain (`97.2%` branch), `IGamificationRepository`, end-to-end Transactional Outbox + `MassTransitOutboxMessagePublisher`, `GamificationApiHostTests` (`53.0%` API host) |
| `NET-Tutos.Catalog.Tests` | 17 | DDD value objects, bilingual sections, track estimator, certificate verification |
| `NET-Tutos.Gateway.Tests` | 11 | YARP routing, distributed rate limits, Aspire, Tempo, Helm template checks |
| `extensions/vscode-atus` (`node:test`) | 6 | `AtusClient`, SQL/quiz helpers, lesson sync, diagnostic mapper |
| `tests/e2e` (Playwright) | 10 | Strict nonce CSP, navbar, login/reset, quiz grading, authenticated C#/SQL/leaderboard/metrics E2E, mobile viewport |
| **`mobile-flutter` (`NET-Tutos-Mobile`)** | **42** | DTOs, VI/EN strings, Leitner/offline stores, SSE parser, TOTP MFA 2-step login, Arena/Projects/Activity, widget & screen tests |

**Measured Local Benchmarks (`http://127.0.0.1:5000`, 13-container Docker Compose, i5-12400F / 31.8 GB RAM):**
- Gateway `/healthz`: **`866.5 RPS`** (p95 `17.4 ms`) • Web SSR `/?culture=en`: **`182.1 RPS`** (p95 `72.8 ms`) • Tutorials API: **`616.7 RPS`** (p95 `16.7 ms`)
- SQL Sandbox: **`868.9 RPS`** (p95 `13.8 ms`) • Leaderboard API: **`510.1 RPS`** (p95 `20.7 ms`, **`9.9×` faster** after removing 5-way Cartesian `Include()`) • Prometheus `/metrics`: **`2,221.0 RPS`** (p95 `2.3 ms`)
- Roslyn Runner `/Playground/Execute`: **Cold unique** `p50 951.0 ms` / `p95 1,139.0 ms` (`1 RPS`, out-of-process worker) vs **Warm Redis cache** **`746.0 RPS`** (`p50 4.0 ms`, `p95 7.9 ms`)
- Full breakdown & coverage table: [docs/TESTING_STRATEGY_AND_TEST_CASES.md](docs/TESTING_STRATEGY_AND_TEST_CASES.md).

```bash
# Run all .NET tests (Release) + VS Code tests + Helm lint (if installed)
./scripts/nettutos.ps1 test
# Measure live local stack throughput & p50/p95/p99 latency
node scripts/bench-local.mjs --base-url http://127.0.0.1:5000
```

---

## Documentation Index

All architectural specifications, roadmap history, and engineering standards live in [`docs/`](docs/README.md):

| Document | Purpose |
| :--- | :--- |
| [docs/README.md](docs/README.md) | Master documentation index & requirements traceability matrix |
| [docs/SYSTEM_ARCHITECTURE_OVERVIEW.md](docs/SYSTEM_ARCHITECTURE_OVERVIEW.md) | Multi-tier topology, sequence flows & sandbox isolation |
| [docs/MICROSERVICES_ARCHITECTURE_AND_MIGRATION.md](docs/MICROSERVICES_ARCHITECTURE_AND_MIGRATION.md) | Bounded contexts, YARP, EventBus & Strangler Fig migration |
| [docs/DATA_MODELS_AND_API_SPECS.md](docs/DATA_MODELS_AND_API_SPECS.md) | ERD schemas & RESTful API contracts |
| [docs/DOCKER_AND_DATABASE_SETUP.md](docs/DOCKER_AND_DATABASE_SETUP.md) | PostgreSQL 17 `pgvector`, Redis, Kafka & Docker Compose guide |
| [docs/TESTING_STRATEGY_AND_TEST_CASES.md](docs/TESTING_STRATEGY_AND_TEST_CASES.md) | Automated testing matrix & CI/CD quality gates |
| [docs/PROJECT_ROADMAP_AND_AI_MEMORY.md](docs/PROJECT_ROADMAP_AND_AI_MEMORY.md) | Phases 1–57 roadmap, invariants & AI context memory (SSOT) |
| [docs/PROCESS_HISTORY.md](docs/PROCESS_HISTORY.md) | Chronological engineering changelog (247 commits) |
| [docs/DESIGN.md](docs/DESIGN.md) | UI design tokens & anti-AI-slop constitution |
| [docs/AI_SKILLS.md](docs/AI_SKILLS.md) | Cross-machine AI skills & repository hygiene guide |
| [SECURITY.md](SECURITY.md) | Security policy & vulnerability reporting |

---

## License

Released under the [MIT License](LICENSE) — Copyright © 2026 Khải Võ (NET-Tutos).
