# System Requirements Specifications & Architectural Overview (.NET Tutos Platform)

Document Type: Master Index & Architecture Specification Suite  
Author: Senior Business Analyst / Enterprise Solution Specialist  
System: .NET Tutos - Comprehensive .NET Learning & Assessment Platform  
Scope: Web Application (ASP.NET Core 10), Microservices & YARP Gateway, Kafka & Prometheus/Grafana/Tempo Observability, VS Code Extension (`v0.2.0`), AI Tutor Engine, Roslyn Out-of-Process Sandbox, Companion Flutter Mobile Submodule ([`KaitoDeus/NET-Tutos-Mobile`](https://github.com/KaitoDeus/NET-Tutos-Mobile))  
Version: Release 3.3 (`v1.0.0` Milestone — Mobile TOTP MFA, Parity, `>=92%` Domain Branches & Partial Split)  
Status: Local MVP Verified & Portfolio Showcase Ready (29 `.NET 10` Projects | 13 Docker Containers | `492/492` Ecosystem Tests | `80.2%` Deduped Line Coverage, CI Gate `>= 70%`)  

---

## 1. Document Suite Overview

This documentation suite serves as the **Single Source of Truth (SSOT)** for the .NET Tutos platform across engineering and product teams (Product Owners, Solution Architects, Lead Developers, QA Engineers, DevOps, and Stakeholders).

The suite standardizes requirements across the entire software delivery lifecycle, encompassing market problem statements, target user personas, multi-tier system topology, functional requirements (BRD), non-functional requirements (NFR), relational schema models (ERD), and cross-platform RESTful API contracts.

---

## 2. Document Suite Structure

```
d:\NET-Tutos\docs\
├── README.md                                    # Master Index & Requirements Traceability Matrix (Current Document)
├── BUSINESS_OVERVIEW.md                         # Business Vision, Strategic Value Proposition & Personas
├── SYSTEM_ARCHITECTURE_OVERVIEW.md              # Multi-Tier Ecosystem Topology, Tech Stack & Sequence Flows
├── FUNCTIONAL_REQUIREMENTS_BRD.md               # Functional Requirements Specification (BRD) for 7 Core Modules
├── NON_FUNCTIONAL_REQUIREMENTS.md               # Quality Attributes, Performance SLAs, Security & PWA Specs
├── DATA_MODELS_AND_API_SPECS.md                 # Relational ERD Schemas & RESTful Integration API Contracts
├── ARCHITECTURE_AND_DESIGN_BLUEPRINT.md         # Architecture Blueprint, Folder Breakdown, ERD & UI/UX Wireframes
├── DOCKER_AND_DATABASE_SETUP.md                 # PostgreSQL 17, Npgsql EF Core 10 & Docker Compose Architecture
├── TESTING_STRATEGY_AND_TEST_CASES.md           # Automated Testing Strategy, Test Matrix & Exception Specs
├── MICROSERVICES_ARCHITECTURE_AND_MIGRATION.md  # Microservices Architecture, Service Decomposition & Strangler Fig Migration
├── PROJECT_ROADMAP_AND_AI_MEMORY.md             # Master Roadmap, Phase 1–56 & AI Context Memory (SSOT)
├── PROCESS_HISTORY.md                           # Chronological Process History (247 commits, Sep–Dec 2026)
├── assets/                                      # README showcase PNG screenshots (Home, Playground, Interview, Grafana)
├── PROJECT_FREEZE_AND_RESUMPTION_PLAYBOOK.md    # Historical Phase 28 Freeze & Turnkey Control Kit Playbook
├── AI_SKILLS.md                                 # Cross-Machine AI Skills & Engineering Rules Guide
└── DESIGN.md                                    # Frontend Design System & Anti-AI-Slop Quality Constitution
```

### Detailed Document Summaries:

1. [**01. Business Overview & Value Proposition**](file:///d:/NET-Tutos/docs/BUSINESS_OVERVIEW.md)
   - Executive project summary and target outcomes.
   - Market problem analysis across 4 foundational challenges.
   - Strategic value propositions and Key Performance Indicators (KPIs).
   - Target personas: University Student / Fresher, Junior Developer, and LMS Instructor.
   - End-to-end Learner Journey Map.

2. [**02. System Architecture Overview**](file:///d:/NET-Tutos/docs/SYSTEM_ARCHITECTURE_OVERVIEW.md)
   - Multi-tier system topology diagram (Presentation, Gateway/API, Application Services, Data Access, Persistence).
   - Core technology specifications (.NET 10, C# 14, Flutter/Dart mobile submodule, EF Core 10, Roslyn Scripting API, SignalR, Monaco Editor).
   - Detailed sequence data flow diagrams:
     - Playground execution, compilation error diagnosis, and automated challenge evaluation.
     - Interactive AI Mock Technical Interview with speech transcription and scoring.
     - Bidirectional cross-platform synchronization between Mobile App and Web App.
   - Security isolation model and Roslyn sandbox boundary controls.

3. [**03. Functional Requirements Document (BRD)**](file:///d:/NET-Tutos/docs/FUNCTIONAL_REQUIREMENTS_BRD.md)
   - Formal User Stories and Given/When/Then Acceptance Criteria across 7 functional modules:
     - **MOD-LMS:** 101-lesson Microsoft .NET curriculum, rich Markdown rendering, assessment quizzes.
     - **MOD-PLAY:** Monaco Editor, execution shortcuts (`Ctrl+Enter`, `Ctrl+S`, `Ctrl+I`), automated judge engine.
     - **MOD-AI:** Algorithmic Big-O analysis ($O(1) \dots O(2^N)$), test failure diagnostics, automated xUnit generation.
     - **MOD-INT:** AI Tech Lead interview simulation, 3-dimensional scoring, speech recognition, competency radar report.
     - **MOD-GAM:** Daily streak tracking, XP points and leveling formula, Hall of Fame leaderboard, SignalR discussions.
     - **MOD-MOB:** Companion Flutter/Dart client ([`KaitoDeus/NET-Tutos-Mobile`](https://github.com/KaitoDeus/NET-Tutos-Mobile), linked at `mobile-flutter/`): Atus AI SSE streaming chat & history sync, offline 5-box Leitner spaced repetition with batch sync outbox, bilingual `vi-VN`/`en-US` STT + Neural TTS voice training, SQL Sandbox, C# Code Playground, Coding Challenges Online Judge, CheatSheet, Certificates, Study Planner, Timed Exams, Leaderboard & Badges. *(Legacy `.NET MAUI 10` project retired in Phase 50.)*
     - **MOD-ADM:** Administrative management and cohort oversight.

4. [**04. Non-Functional Requirements Document (NFR)**](file:///d:/NET-Tutos/docs/NON_FUNCTIONAL_REQUIREMENTS.md)
   - Performance metrics and SLAs/SLOs: Page load $< 1.2\text{s}$, API latency $< 150\text{ms}$, sandbox timeout $\le 3\text{s}$.
   - Scalability standards: $\ge 1,000$ concurrent active users, memory optimization via `AsNoTracking()` and database pagination.
   - Information security: Roslyn sandbox isolation, PBKDF2 password hashing, JWT Bearer authentication, OWASP Top 10 defenses.
   - Offline resilience via Progressive Web App (PWA) Service Workers and cross-platform responsive design (WCAG 2.1 AA).

5. [**05. Data Models & API Specifications**](file:///d:/NET-Tutos/docs/DATA_MODELS_AND_API_SPECS.md)
   - Relational Entity Relationship Diagram (ERD).
   - Domain entity specifications: `ApplicationUser`, `Tutorial`, `Category`, `CodingChallenge`, `CodeTestCase`, `InterviewFlashcard`.
   - Comprehensive RESTful API contracts with sample request and response payloads:
     - Mobile authentication and profile retrieval (`/api/mobile/auth/*`).
     - Curriculum retrieval and completion synchronization (`/api/mobile/tutorials/*`).
     - Algorithmic Big-O analysis and failure diagnostics (`/AiTutor/*`).
     - AI interview evaluation, follow-up challenges, and session reporting (`/Interview/*`).

6. [**06. System Architecture, Clean Code Blueprint & UI/UX Design**](file:///d:/NET-Tutos/docs/ARCHITECTURE_AND_DESIGN_BLUEPRINT.md)
   - Clean Code folder directory breakdown across WebApp, Mobile, and documentation.
   - 5-Tier system topology and real-time data flows (Playground judge & Voice AI mock interview).
   - Complete 23-table Entity Relationship Diagram (ERD).
   - Wireframe layout architecture (Playground Monaco IDE, Markdown reader, Flutter 4-tab mobile navigation).

7. [**07. PostgreSQL 17 & Docker Compose Infrastructure**](file:///d:/NET-Tutos/docs/DOCKER_AND_DATABASE_SETUP.md)
   - 13-container orchestration topology (`gateway`, `web`, `coderunner`, `gamification`, `aitutor`, `catalog`, `postgres`, `redis`, `rabbitmq`, `kafka`, `prometheus`, `grafana`, `tempo`).
   - `Npgsql.EntityFrameworkCore.PostgreSQL` 10 configuration, connection strings, and resilient SQLite fallback.
   - Relational schema catalog, seed data initialization, and Live OAuth 2.0 setup.
   - Operations guide (`docker compose up -d --build`) and VS Code Database Client / SQLTools configuration.

8. [**08. Automated Testing Strategy, Test Case Matrix & Exception Handling**](file:///d:/NET-Tutos/docs/TESTING_STRATEGY_AND_TEST_CASES.md)
   - Quality strategy and automated testing pyramid (Unit, Integration, Microservice, VS Code Extension Node Tests, Playwright E2E, Flutter).
   - Automated test matrix across Streak, Gamification, Exam, Roslyn Sandbox, AI Tutor, Observability/Prometheus, Multi-Source RAG, Live Coding Whiteboard, IDE Bridge, and HTTP endpoints.
   - Comprehensive Exceptions and Error Handling matrix with system mitigation and user recovery strategies.
   - GitHub Actions CI workflow pipeline configuration (`.github/workflows/ci.yml`) and code coverage quality gates (`>= 70%`, `coverlet.runsettings`).
   - Local developer CLI execution guide (**492/492** ecosystem tests: `434` `.NET` + `6` `node:test` + `10` Playwright E2E + `42` Flutter).

9. [**09. Microservices Architecture & Strangler Fig Migration**](file:///d:/NET-Tutos/docs/MICROSERVICES_ARCHITECTURE_AND_MIGRATION.md)
   - Distributed system transformation, bounded contexts, and architectural drivers.
   - Reusable `BuildingBlocks` (`Common`, `OpenTelemetryCollectorExtensions`, `PrometheusMetricsBuilder`, `SandboxGuardrails`, and `EventBus` RabbitMQ + Kafka events).
   - Dedicated `CodeRunner.API`, `Gamification.API`, `AiTutor.API`, and `Catalog.API` microservices with `/metrics`, OTLP export, and `/healthz`.
   - Resilient delegation and graceful in-process fallback pattern (`ResilientMicroserviceHandler`).
   - 13-container Docker Compose orchestration including Apache Kafka KRaft, Prometheus (`:9090`), Grafana Tempo (`:3200/:4317`), and Grafana (`:3000`).
   - **492/492** ecosystem automated tests across 7 `.NET` test projects, the VS Code Extension `node:test` suite, Playwright E2E (`tests/e2e/`), and companion Flutter app.

10. [**10. Master Project Roadmap & AI Context Memory**](file:///d:/NET-Tutos/docs/PROJECT_ROADMAP_AND_AI_MEMORY.md)
   - Persistent AI Context Memory and Single Source of Truth (SSOT) for all 57 phases (Phase 1–57, including AI rules, `unslop` UI/UX overhaul, NuGet CVE remediation, OWASP Top 10:2025 `RoslynSemanticSandbox`, Transactional Outbox, `AppDbContext` PostgreSQL migrations, `v1.0.0` release, and `v1.0.1` Mobile APK release).
   - Standing engineering rules (Pure .NET 10 / C# 14, Auto-Commit & Auto-Push workflow, English-Only Code Comments, Zero Secret/Demo Leakage, Geo-IP Region Detection `VN` -> `vi` / Outside `VN` -> `en`, Continuous SEO, and Clean Freeze Discipline).

11. [**11. Process History & Engineering Changelog**](file:///d:/NET-Tutos/docs/PROCESS_HISTORY.md)
   - Chronological wave-by-wave engineering log covering all 247 commits (`2026-09-29` → `2026-12-28`), architectural inflection points, verified live snapshot (`29` `.NET` projects, `13` containers, `101` DB tutorials, `492/492` ecosystem tests), and key lessons learned.

12. [**99. Project Freeze & Resumption Playbook**](file:///d:/NET-Tutos/docs/PROJECT_FREEZE_AND_RESUMPTION_PLAYBOOK.md)
   - Comprehensive turnkey guide to resume the project in 3 minutes after any period of cold storage.
   - Component port matrix, database snapshot restoration, standalone release artifacts catalog (`dist/`), and universal control CLI (`./scripts/nettutos.ps1`).

13. [**DESIGN. Design System & Anti-AI-Slop Constitution**](file:///d:/NET-Tutos/docs/DESIGN.md)
   - Developer Tool standard inspired by Linear, Raycast, Stripe, and GitHub Primer.
   - Anti-Slop banned patterns (no neon gradients, no cartoonish hover transforms, no card nesting).
   - Grounded Zinc/Slate neutral palettes, disciplined 6px–8px radii, and 1px hairline borders.
   - Code-First terminal anatomy, status chips, and the 6-point review gate checklist.

14. [**AI Skills & Engineering Rules Guide**](file:///d:/NET-Tutos/docs/AI_SKILLS.md)
   - Cross-machine guide for global AI coding skills, plugins, and repository hygiene rules (relocated from root `AI_skills.md` in Phase 50).

---

## 3. Requirements Traceability Matrix (RTM)

| Business Goal | Functional Module | Implementation Components | Verification Strategy |
| :--- | :--- | :--- | :--- |
| **Zero-Friction In-Browser Coding & SQL** | `MOD-PLAY` | `PlaygroundController.cs`, `CodeExecutionService.cs`, `SqlPlaygroundService.cs`, `CodeRunner.API`, `Index.cshtml`, `Sql.cshtml` | Microservice sandbox tests, Roslyn Scripting isolation, bounded output, SQLite read-only SQL challenges |
| **Contextual AI Engineering Feedback** | `MOD-AI` | `AiTutorController.cs`, `AiTutorService.cs`, `AiTutorViewModels.cs` | Big-O analysis, failure diagnostics, dynamic xUnit test generation |
| **Senior Technical Hiring Readiness** | `MOD-INT` | `InterviewController.cs`, `AiTutorService.cs`, `Mock.cshtml` | 3-dimension rubric evaluation, Speech-to-Text, radar reports |
| **Continuous Cross-Platform Study** | `MOD-MOB` | `MobileAuthController.cs`, `MobileAiTutorController.cs`, `MobileFlashcardsController.cs`, `CheatSheetApiController.cs`, `CertificatesApiController.cs`, `PlannerApiController.cs`, `ExamApiController.cs`, `ProjectsApiController.cs`, `ActivityApiController.cs`, `mobile-flutter/` ([`KaitoDeus/NET-Tutos-Mobile`](https://github.com/KaitoDeus/NET-Tutos-Mobile)) | JWT Bearer + 2-step TOTP MFA (`/verify-2fa`), SSE Atus streaming + history sync + offline RAG fallback, server-graded Quiz + idempotent +10 XP, VI/EN STT + Neural TTS, SQL Sandbox (12 challenges), C# Code Playground, Coding Challenges Judge (14 challenges), Arena, Projects, Activity, CheatSheet, Certificates, Planner, Exams, Leaderboard & 10 localized Badges (`42/42 flutter test` + Integration tests) |
| **Learner Engagement & Retention** | `MOD-GAM` | `StreakService.cs`, `LeaderboardService.cs`, `NET-Tutos.Gamification.API` | Daily check-in tests, Level formula calculation, Transactional Outbox + Gamification microservice tests |
| **Microservice High-Compute Isolation** | `MOD-ARCH` | `NET-Tutos.CodeRunner.API`, `NET-Tutos.Gamification.API`, `NET-Tutos.AiTutor.API`, `NET-Tutos.Catalog.API`, `NET-Tutos.YarpGateway`, `NET-Tutos.AppHost` | `434` `.NET` + `6` VS Code + `10` Playwright E2E + `42` Flutter (**`492/492`** ecosystem), 13-container Docker topology, `.NET Aspire`, Kubernetes Cert-Manager TLS Helm chart + PVCs & Grafana dashboards |
| **Geo-IP Localization & Technical SEO** | `MOD-SEO` | `GeoIpService.cs`, `SeoMetadataService.cs`, `SeoController.cs` | VN -> `vi` / INTL -> `en`, Dynamic OG SVG, `BreadcrumbList`, `FAQPage`, IndexNow |
| **Hybrid L1/L2 Redis 7 Caching & TTS** | `MOD-CACHE` | `HybridRedisCacheService.cs`, `TtsService.cs` (`/api/tts/speak`), `CodeExecutionService.cs`, `CurriculumService.cs` | L1 Memory + L2 Redis 7, Stampede Semaphore Lock, 30s Circuit Breaker, Neural TTS cache hit metrics |
| **Live OAuth 2.0 SSO Authentication** | `MOD-AUTH` | `Program.cs`, `AccountController.cs`, `Login.cshtml`, `Register.cshtml`, `Profile.cshtml` | Live GitHub (`/signin-github`) & Google (`/signin-google`) OAuth 2.0 SSO |
| **Prometheus, Grafana & Resilience** | `MOD-OBS` | `PrometheusMetricsBuilder`, `PrometheusTelemetryExporter.cs`, `ObservabilityService.cs`, `observability/` | `/metrics` across 6 `.NET` services, Prometheus `:9090`, Grafana `:3000` (`nettutos-overview`) |
| **Apache Kafka Streams & Adaptive AI** | `MOD-KAFKA` | `KafkaProducer`, `KafkaTelemetryConsumerWorker`, `KafkaStreamAnalyticsStore`, `AdaptiveLearningService`, `Admin/Telemetry.cshtml` | Real-time AI/CodeRunner/Learning event streams, partition lag metrics, `/api/adaptive/challenge` |
| **Real-Time 1v1 Coding Arena** | `MOD-ARENA` | `CodingArenaHub.cs`, `CodingArenaService.cs`, `ArenaController.cs`, `Arena/Index.cshtml` | SignalR real-time broadcast, Roslyn submission validation, ELO ladder updates |
| **Multi-Source Hybrid RAG & Whiteboard** | `MOD-RAG` | `SemanticCurriculumSearchService.cs`, `/api/search/knowledge`, `/Interview/Mock` (`EvaluateLiveCoding`) | 175+ indexed docs (Curriculum, Tutorials, Challenges, Flashcards) & Live Coding Whiteboard |
| **VS Code Extension & IDE Bridge** | `MOD-IDE` | `IdeAssistantController.cs` (`/api/v1/ide/*`), `extensions/vscode-atus/` | Sidebar Atus Chat, inline C# diagnostics, Big-O Review, xUnit gen, Roslyn runner (`5/5 node:test`) |

---

## 4. Role-Based Navigation Guide

- **Product Owners & Business Stakeholders:** Review [01. Business Overview](file:///d:/NET-Tutos/docs/BUSINESS_OVERVIEW.md) and [03. Functional Requirements (BRD)](file:///d:/NET-Tutos/docs/FUNCTIONAL_REQUIREMENTS_BRD.md) to understand the product roadmap, functional scope, and strategic business goals.
- **Solution Architects & Engineering Leads:** Review [02. System Architecture Overview](file:///d:/NET-Tutos/docs/SYSTEM_ARCHITECTURE_OVERVIEW.md), [05. Data Models & API Specifications](file:///d:/NET-Tutos/docs/DATA_MODELS_AND_API_SPECS.md), and [09. Microservices Architecture & Migration](file:///d:/NET-Tutos/docs/MICROSERVICES_ARCHITECTURE_AND_MIGRATION.md) to evaluate system topology, data flows, microservices boundaries, and event contracts.
- **Software Developers (Web & Mobile):** Refer to [03. Functional Requirements (BRD)](file:///d:/NET-Tutos/docs/FUNCTIONAL_REQUIREMENTS_BRD.md) for acceptance criteria, [05. Data Models & API Specifications](file:///d:/NET-Tutos/docs/DATA_MODELS_AND_API_SPECS.md) for endpoint request/response contracts, and [09. Microservices Architecture](file:///d:/NET-Tutos/docs/MICROSERVICES_ARCHITECTURE_AND_MIGRATION.md) for inter-service communication.
- **QA & Test Automation Engineers:** Leverage the automated test cases matrix and exception catalog in [08. Automated Testing Strategy & Test Cases](file:///d:/NET-Tutos/docs/TESTING_STRATEGY_AND_TEST_CASES.md), acceptance criteria in [03. Functional Requirements (BRD)](file:///d:/NET-Tutos/docs/FUNCTIONAL_REQUIREMENTS_BRD.md), and performance benchmarks in [04. Non-Functional Requirements (NFR)](file:///d:/NET-Tutos/docs/NON_FUNCTIONAL_REQUIREMENTS.md) to maintain the CI/CD test suites and regression pipelines.
