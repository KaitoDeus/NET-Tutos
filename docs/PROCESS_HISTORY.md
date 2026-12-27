# 11. Process History & Engineering Changelog

Document Type: Chronological Development History, Wave Log & Verified Snapshot  
System: **NET-Tutos** — Enterprise Distributed .NET 10 & C# 14 Learning Ecosystem  
Repository Span: **`2026-09-29` → `2026-12-27` (`241` commits on `main`)**  
Companion SSOT: [**10. Project Roadmap, Completed Phases & AI Context Memory**](file:///d:/NET-Tutos/docs/PROJECT_ROADMAP_AND_AI_MEMORY.md)

---

## 1. Purpose

This document captures **how** NET-Tutos evolved from its initial monolith into a distributed `.NET 10` platform, then through freeze packaging, dependency drift, UI polish, and security hardening. All dates, commit counts, hashes, and inventory numbers are verified directly against Git history, `NET-Tutos.slnx`, `docker-compose.yml`, the local SQLite database, and automated test runs.

---

## 2. Evolution Timeline (Visual Overview)

```mermaid
flowchart LR
    W1["Wave 1 (Sep 29–Oct 3)\n32 commits\nCore LMS Monolith"] --> W2["Wave 2 (Oct 4–16)\n38 commits\nAI, Interview & MAUI"]
    W2 --> W3["Wave 3 (Oct 30–Nov 1)\n34 commits\nPure .NET 10, Postgres,\nDESIGN.md & CI"]
    W3 --> W4["Wave 4 (Nov 2–3)\n39 commits\nMicroservices, YARP,\nRedis, SEO & DevSecOps"]
    W4 --> W5["Wave 5 (Nov 4–8)\n27 commits\nOAuth, Kafka, Arena,\nRAG & Helm"]
    W5 --> W6["Wave 6 (Nov 9–10)\n22 commits\nTTS, Whiteboard,\nPrometheus & VS Code"]
    W6 --> W7["Wave 7 (Nov 12–14)\n15 commits\nPhases 20–28:\npgvector, Aspire, Freeze"]
    W7 --> W8["Wave 8 (Nov 16–17)\n8 commits\nDependabot Drift Wave"]
    W8 --> W9["Wave 9 (Dec 25)\n8 commits\nPhases 29–36:\nAI Rules, unslop, Security,\nOWASP & MVP Core"]
```

*(Wave counts include all non-merge and merge commits between dates; exact per-date breakdown from `git log` sums to **225** commits including Dependabot `#50` and the Phase 36 MVP Core commit.)*

---

## 3. Detailed Wave-by-Wave Process History

### Wave 1 — Core LMS Monolith Foundation (`2026-09-29` → `2026-10-03`, `32` commits)
- **Initial Launch**: Created the `.NET 10` ASP.NET Core MVC educational platform (`1372a83`), Identity authentication, student dashboard, and lesson progress tracking (`d82ddda`).
- **Assessment & CMS**: Added timed exam engine with `QuestPDF` + `QRCoder` verifiable certificates (`0f56bed`), Admin CMS Markdown editor and question bank (`7c182e4`).
- **Interactive Learning & Community**: Shipped Monaco C# Playground + LeetCode-style judge (`4b06302`), SignalR Q&A discussions & leaderboard (`41de16f`), daily streaks (`d62fa26`), notifications & activity feed (`554b800`), Capstone Projects (`6a9242a`), and 1,000 mock users (`65308de`).
- **Repo & UI Foundations**: Added `.gitattributes` C# Linguist tracking (`7a84f35`, `7b69e11`), compact categorized header dropdowns (`97c3941`), responsive navbar/badge contrast fixes (`a5ef9b5`, `e7aa04a`).

### Wave 2 — AI Tutor v1, Mock Interviews, Mobile & Specs (`2026-10-04` → `2026-10-16`, `38` commits)
- **Learning Expansion**: Added spaced-repetition interview flashcards (`8066f5c`), 101-topic syllabus metadata (`d1f1544`, later replaced with Microsoft .NET syllabus branding in `452f88b`), Study Planner (`ca5a8b7`), Developer Portfolio `/u/{username}` (`4052d97`), PWA offline mode & Command Palette `Ctrl+K` (`4c4422d`).
- **AI & Voice**: Shipped AI `.NET` Tutor v1 (`6ff820b`), Big-O complexity & failure diagnostics (`efa26ee`), AI Mock Technical Interview with speech dictation (`1ffc8bd`), and 1-on-1 voice call mode (`b44dc2f`).
- **Cross-Platform Mobile**: Introduced `.NET MAUI` client + mobile REST APIs (`3e87116`), dark theme & vector tab icons (`03f7ee1`, `9daaceb`), system settings (`ebc2bec`), and Leitner flashcards (`1f6ebcf`).
- **Initial Documentation Suite**: Created BRD/NFR/ERD/architecture specs (`f920d98`), standardized English documentation (`e39b046`), and added initial minimalist offline page (`3f7c6e8`).

### Wave 3 — Pure `.NET 10` Decision, PostgreSQL 17 & `DESIGN.md` (`2026-10-30` → `2026-11-01`, `34` commits)
- **Architectural Inflection Point (`2026-10-30`)**: Experimented with extracting a standalone Next.js 15 frontend (`24555f5`, `39f5d0b`), then reverted it the same day (`ea90803`) to keep a unified pure **`.NET 10`** presentation tier (`fc7f544` renamed to `web/`). This decision became Standing Rule #1.
- **Database & Tooling**: Adopted PostgreSQL 17 + Docker Compose orchestration (`e3b7fbe`, `2f456ec`), Swagger/CORS APIs (`bb41802`), and standardized English docs (`17276d3`).
- **Design System**: Introduced `docs/DESIGN.md` anti-AI-slop constitution (`6baf41c`), Montserrat typographic scale (`2c2ff69`, `5560fbd`, `819fdc0`), anti-slop view audit (`f1eeab5`), and expanded seeded tutorials from 11 → 25 (`4c75f1e`).
- **Automated QA Baseline**: Created `UnitTests`, `IntegrationTests`, GitHub Actions CI, and testing docs (`791f7ab`).

### Wave 4 — Microservices Decomposition, YARP, Redis & DevSecOps (`2026-11-02` → `2026-11-03`, `39` commits)
- **Clean Architecture Microservices**: Extracted `BuildingBlocks` (`Common`, `EventBus`), `CodeRunner.API` (`c2c5c75`), `Gamification.API` (`de01356`), `AiTutor.API` (`0ba1c59`), and `Catalog.API` (`875d662`), splitting each into 4 DDD layers (`Domain`, `Application`, `Infrastructure`, `API` — `7507fc1`, `749a107`).
- **Gateway & AI Agent**: Added Microsoft YARP API Gateway (`06bdc36`), Gemini 2.0 Flash agent with tool use & fallback (`5d8672b`), "Atus" branding + persistent chat history (`634473a`), and log/secret hardening (`ba3f1b9`).
- **Scale, SEO & Compliance**: Built Geo-IP (`VN`→`vi`, else `en`) + SEO metadata/sitemap/dynamic OG SVGs (`e753544`, `417a813`), Hybrid L1/L2 Redis 7 cache (`2195cf0`), in-lesson executable Code Lab (`058570e`), persistent DataProtection keys (`0016a54`), `PROJECT_ROADMAP_AND_AI_MEMORY.md` (`e89008f`), MIT License (`fc5c2f3`, `c840e76`), GitHub Auto-PR/Auto-Merge/Release/CVE/GHCR workflows (`d151301`, `b614a14`), and English-only code comments (`90bbaa3`).

### Wave 5 — OAuth SSO, Kafka, Arena, RAG & Helm (`2026-11-04` → `2026-11-08`, `27` commits)
- **Auth Hardening**: Enabled live GitHub & Google OAuth 2.0 SSO and removed demo accounts/UI (`fdb1145`).
- **Phases 12–15**: Wired live `Catalog.API` delegation (`0074755`), `ObservabilityService` + HTTP circuit-breaker resilience (`f290ad6`), SignalR 1v1 Coding Arena (`0b151bc`), TF-IDF semantic RAG + initial Kubernetes Helm chart (`089e289`).
- **Licensing & Curriculum**: Temporarily downgraded `MassTransit` to Apache 2.0 `8.3.7` (`ac4cd3f`); reorganized curriculum into 8 specialized catalogs (`f14b552`); added Monaco AI ghost-text completion (`019b3cd`).
- **AiTutor & Kafka**: Shipped streaming AI chat + inline Roslyn runner (`ff8c5ec`), mock interview code review/xUnit generation (`ed5303c`), mojibake auto-healing (`49fc188`), and Apache Kafka KRaft event streaming (`dae1384`).

### Wave 6 — Neural TTS, Whiteboard, Observability & VS Code (`2026-11-09` → `2026-11-10`, `22` commits)
- **Dependabot Wave 1** (`921274d` → `752e3f0`): Updated `Markdig`, `MassTransit`, `EF Core`, `CodeAnalysis.CSharp.Scripting 5.9.0`, `QRCoder`, `xunit.runner.visualstudio`, and `actions/setup-dotnet`.
- **Phases 16–19**: Added Kafka stream analytics & adaptive learning (`456bb43`), cached Neural TTS `/api/tts/speak` (`16e6a63`), `/Admin/Telemetry` (`725acdc`), Live Coding Whiteboard + 4-source Hybrid RAG (`8d0761a`), Prometheus + Grafana stack + `extensions/vscode-atus` (`f586944`), sequential stage lock/unlock (`401b211`), full responsive Web overhaul (`66c9401`, `654d72c`), and English docs pass (`e85077f`).

### Wave 7 — Productionization & Master Freeze (`2026-11-12` → `2026-11-14`, `15` commits)
- **Phases 20–26**: Persistent PostgreSQL Coding Arena (`85058e9`), `pgvector` HNSW + Gemini neural embeddings (`9953ce2`, `4066805`), `.NET Aspire` AppHost & Helm CI (`4dec352`), Redis DataProtection/SignalR scale-out (`6747c9b`), OpenTelemetry OTLP & Grafana Tempo (`646481e`, `c777fa2` Tempo v3.0.0 fix), Gateway sliding-window quotas & `SandboxGuardrails` (`c17ecf1`), read-only SQL Playground & Cert-Manager TLS (`02764fc`).
- **Phase 27–28**: `.NET MAUI 10` streaming Atus chat, `NET-Tutos.Mobile.Core` Leitner offline store, and bilingual voice training (`c782808`); Master Project Freeze, `scripts/nettutos.ps1`, `dist/` packaging, DB snapshot, `/Admin/FreezeOverview`, and `PROJECT_FREEZE_AND_RESUMPTION_PLAYBOOK.md` (`d9c595c`, `3221313`).

### Wave 8 — Automated Dependency Wave & Drift (`2026-11-16` → `2026-11-17`, `8` commits)
- Dependabot merged `coverlet.collector 10.1.1`, `MassTransit` / `MassTransit.RabbitMQ 9.2.6` (`808329d`, `4158d9c`), `JwtBearer 10.0.15`, `Mvc.Testing 10.0.15`, `EF Core Sqlite 10.0.15`, `azure/setup-helm 5` (`3249b9a`), and **`Microsoft.Extensions.Caching.StackExchangeRedis 11.0.0`** (`162397a`) — introducing major-version skew on `net10.0` (corrected in Wave 9).

### Wave 9 — Audit, AI Governance, `unslop` UI, Security Hardening & MVP Core (`2026-12-25`, `8` commits)
- **Phase 29 (`cd420c3`) — AI Rules & UI/UX/A11y Pass**:
  - Audited entire repository (`549` files) and live-inspected 9 routes at `http://127.0.0.1:5262`.
  - Created `AI_skills.md` and gitignored local agent folders to preserve GitHub C# Linguist stats; switched Standing Rule #2 to **Auto-Commit & Auto-Push**.
  - Fixed `ReferenceError: jQuery is not defined` on `/Account/Login`, `1200–1399px` navbar overflow, dark-mode contrast, `<select>` double arrows, `.skip-link`, `aria-label`s, `prefers-reduced-motion`, nested `<main>` on `/AiTutor`, `offline.html` rewrite, `Mock.cshtml` and `site.css` cleanup (`impeccable detect --json --changed` → `[]`).
- **Phase 30 (`6766828`) — NuGet CVEs, Duplicate Titles, Seeding & Security**:
  - Aligned `web.csproj` & `YarpGateway.csproj` to `10.0.16` + `Microsoft.Bcl.Cryptography 10.0.16` + `CodeAnalysis` Workspaces/MSBuild `5.9.0` (**0 warnings, 0 errors, 0 vulnerable packages**).
  - Removed bogus prefix fallback in `LocalizationHelper.cs` — verified live `6/6` distinct featured cards on `/?culture=en` and `49/49` distinct tutorials on `/Tutorials?culture=en` (`0` duplicates).
  - Fixed `DbInitializer.cs` fresh-DB seeding order, duplicate `AdditionalTutorialSeeder` call, and stale category slugs.
  - Closed Account Takeover (`ForgotPassword`), enabled `lockoutOnFailure: true` (Web/API/Mobile), fixed XSS (`MarkdownService`, `AiTutor/Index.cshtml`, `SeoMetadataService`), removed hardcoded `MobileAuthService` secret, added `[Authorize]` to `NotificationHub`, locked `/api/search/embeddings/sync`, `/api/admin/seed-tutorials` (`POST`), and `/api/admin/system/health-matrix` to `Admin`, fixed `AdminController` `repoRoot`, and wrapped Mobile TLS bypass in `#if DEBUG`.
  - Updated `Phase21`/`Phase28` integration tests; **250/250** `.NET` tests passing across all 8 test projects.
- **Phases 31–35 Local Sweep (`2026-12-25`)**:
  - Implemented `AsyncLocalConsoleRedirector` + thread-safe `BoundedStringWriter.StopCapturing()`, expanded `SandboxGuardrails`, harness injection/tampering guards, hidden-test error redaction, server-side `QuizController` grading, `ExamService` DB pool/XP caps + `Verify` route, `CodingArenaService` solve-once round guard, persistent `FlashcardReviewReceipt` replay protection, `MobileTutorialsController` roadmap completion fix, global same-origin CSRF meta/fetch helper + `[ValidateAntiForgeryToken]`, config-driven `ForwardedHeadersOptions`, `SeoMetadataService` host/scheme allowlist, and `DistributedQuotaLimiterExtensions` `TrustClientIdHeader=false`.
  - Added all 39 missing `TutorialTranslations` + 25 `ViToEnTutorialSlugs` entries (**50/50** distinct English titles), `FormatInlineCode` (eliminating raw backticks on `/Interview/Mock` & `/sql-playground`), `System Administrator` EN display name, `Mock.cshtml` stepper layout, EN `PlaygroundController` templates, localized `AiTutor` starter prompts, and root `PRODUCT.md`.
  - Fixed `NET-Tutos.AppHost` wiring for `Gamification` & `Gateway`, added `--web.enable-remote-write-receiver` in `docker-compose.yml`, upgraded all 6 Dockerfiles off `10.0-preview` to `10.0`, switched Helm `web` probes to `/healthz` + secret env wiring, scoped `scripts/nettutos.ps1` cleanup to PID/port, fixed `OfflineFlashcardStore` outbox wipe, `vscode-atus` selection refactor range + `node --test` glob, Mobile `GoBackCommand`/`QuizItem`/`ClearCacheAsync`, `GeminiAgentService` `ragContext` + `content[0]` crash + header API key, pinned `MassTransit` back to Apache 2.0 `8.3.7` + Dependabot ignores, and pinned `YamlDotNet 18.1.2`.
  - Added regression test suites (`UnitTests` `136/136`, `Mobile.Tests` `13/13`, `IntegrationTests` `49/49` with Admin cookie+CSRF login), CI jobs (`vscode-extension`, `helm-lint`), failing `security-audit.yml` gate + `npm audit`, `IEmailSender` / `SmtpEmailSender`, and complete `.env.example` / Compose / Helm secret keys. Verified **276/276** total tests passing (`271` `.NET` + `5` `node:test`).
- **Dependabot PR `#48` (`0f43062`)**:
  - Bumped `actions/setup-node` from `4` to `7`; local commits rebased cleanly onto `origin/main`.
- **OWASP Top 10:2025 TDD Pass (`4525391`)**:
  - Discovered and fixed live **Critical Roslyn sandbox escapes** (`using System.IO;`, `using E = System.Environment;`, `using System.Diagnostics;`) via shared `src/Infrastructure/Common/Sandbox/RoslynSemanticSandbox.cs` (syntax + `SemanticModel` allowlist linked in both `CodeRunner.Infrastructure` and `web.csproj`, excluded from `Common.csproj`).
  - Added baseline HTTP security headers (`X-Content-Type-Options: nosniff`, `Referrer-Policy`, `Permissions-Policy`, suppressed `Server: Kestrel`) and resolved `CS8601` in `QuizController.cs`. Verified `30/30` non-MAUI `.csproj`s = `0` CVEs, `8/8` Roslyn bypass probes blocked, `5/5` SQLi probes blocked, `4/4` XSS escaped, and **293/293** tests passing at commit `4525391`.
- **Dependabot PR `#50` (`b62a62b`)**:
  - Patch-bumped `Microsoft.EntityFrameworkCore` and `Microsoft.EntityFrameworkCore.InMemory` from `10.0.12` to `10.0.16` across `Gamification.Infrastructure`, `Gamification.Tests`, `UnitTests`, and `IntegrationTests` (matching `web.csproj`).
- **Phase 36 — MVP Production-Ready Core (`2026-12-25`)**:
  - Hardened Web BFF: password policy (`RequiredLength=8`, digit/uppercase/lowercase), bilingual `/Account/AccessDenied` (`403`, `Views/Account/AccessDenied.cshtml`), `Content-Security-Policy-Report-Only` header, Production Swagger & diagnostics (`telemetry`, `scaleout`, `kafka`, `cache/seo`) restricted to `Admin` while keeping `/healthz` and `/metrics` reachable, and `CodingArenaService` custom-room cap/eviction (`MaxCustomRooms=50`, `RoomTtl=2h`, HTTP `429`).
  - Added Prometheus alert rules (`observability/prometheus/alerts.yml`, 4 rules aligned to `nettutos_web_http_avg_latency_ms`), mounted in `docker-compose.yml` & Helm; added Helm PVCs (`web` DataProtection keys, `redis`, `rabbitmq`, `kafka`, `prometheus`, `grafana`, `tempo`) and self-contained Grafana dashboard ConfigMap (`deploy/helm/nettutos/dashboards/nettutos-observability.json`).
  - Wired `.NET MAUI 10` `TutorialDetailPage` Previous/Next lesson buttons via `HasPreviousTutorial`/`HasNextTutorial` (`[NotifyPropertyChangedFor]`).
  - Added `.gitattributes` (`linguist-generated=true` for `tests/e2e/**` & `extensions/vscode-atus/**`), `tests/e2e/` Node `@playwright/test` suite (`9/9` passing), and `.github/workflows/ci.yml` `playwright-e2e` job.
  - Verified **306/306** total automated tests (`292` `.NET` + `5` `node:test` + `9` Playwright E2E), `impeccable detect --json --changed` → `[]`, and Python YAML validation `OK`. Local environment caveats: `net10.0-android` APK build fails with `XA5300` (Java JDK not installed), and `helm` CLI is not installed locally (`helm lint --strict` runs in CI).

### Wave 12 — Phase 37 Post-MVP Hardening, Full EN Parity, TOTP MFA, Nonce CSP & Worker Isolation (`2026-12-25`)
- Diagnosed failed GitHub Actions CI runs on `d12a328` (`helm-lint` & `helm-deploy.yml`) caused by unescaped Prometheus `{{ $labels.* }}` expressions inside `deploy/helm/nettutos/templates/observability.yaml`; escaped cleanly as `{{ "{{ $labels.* }}" }}` and added a regression test in `GatewayRoutingTests.cs`.
- Stabilized Roslyn unit tests under parallel execution with `[Collection("RoslynExecution")]` (`RoslynExecutionCollection.cs`) across all 6 `CodeExecutionService` unit test classes, and cleaned stale `MassTransit 9.2.6` note in `docs/PROJECT_ROADMAP_AND_AI_MEMORY.md`.
- Completed full English Markdown translations for all **39** remaining tutorials (`TutorialContentTranslations.{Additional1,Additional2,Senior}.cs`, **50/50** slugs verified), reconciled 101-topic syllabus UI labels with **49** active tutorials (`CurriculumViewModels`, `CurriculumService`, `Curriculum/Index.cshtml`, `_Layout.cshtml`), and expanded the practice bank via `PracticeBankExpansionSeeder.cs` (+5 Coding Challenges / +20 Test Cases verified in Roslyn, +15 Quiz Questions + `ByQuestionText` EN lookup in `QuizTranslations.cs`, +10 Flashcards) plus +3 SQL Playground challenges (`8` total, all verified against ephemeral SQLite).
- Implemented RFC 6238 **TOTP MFA** (`AccountController`, `AccountViewModels` with aligned 8-char min length, 5 bilingual MFA views, zero external QR API leak, `Security:RequireAdminMfa` middleware + Helm toggle).
- Enforced per-request **nonce-based `Content-Security-Policy`** (`CspNonceTagHelper`, `wwwroot/js/csp-delegates.js`, `wwwroot/js/offline.js`, 9 Razor views cleaned of inline handlers, `frame-src https://www.youtube-nocookie.com`, `font-src https://cdnjs.cloudflare.com`), and fixed `wwwroot/sw.js` (`nettutos-v3`) so cross-origin CDN GETs bypass Service Worker `connect-src` checks *(4 large dynamic template views remain under `script-src-attr 'unsafe-inline'`)*.
- Built isolated out-of-process **`NET-Tutos.CodeRunner.Worker`** + `OutOfProcessSandboxRunner` (stripped host secrets, isolated temp working dir, UTF-8 no-BOM stdio, hard process-tree kill on timeout, non-root `USER $APP_UID` Dockerfile), wired into `NET-Tutos.slnx`, `RoslynCodeRunnerEngine`, `CodeExecutionService`, `ci.yml`, and Helm values.
- Added `.github/workflows/mobile-android.yml` (`net10.0-android` APK build on Temurin JDK 17) and verified **322/322** automated tests (`308` `.NET` + `5` `node:test` + `9` Playwright E2E) + YAML checks.

### Wave 13 — Phase 38 Strict CSP, 101/101 Bilingual Curriculum, Senior Labs, Worker Load Test & Mobile v1.1.0 (`2026-12-26`)
- Triaged open Dependabot PRs (`#52`, `#46`, `#44`, `#42`, `#23`): bumped `Npgsql.EntityFrameworkCore.PostgreSQL` to `10.0.4` (`web.csproj`, `Gamification.Infrastructure`) and aligned `Gamification.Application` (`Microsoft.EntityFrameworkCore` & `Logging.Abstractions` -> `10.0.16`, `0` CVEs).
- Eliminated all remaining **119** inline HTML event handlers (`116` across `AiTutor/Index`, `Interview/{Index,Mock,Study}`, `Playground/Index`, `Shared/_DiscussionSection` + `3` command-palette handlers in `wwwroot/js/site.js`) and `2` `javascript:` links, switching `Program.cs` to strict **`script-src-attr 'none'`** with `0` console/CSP violations.
- Added 16-way mixed concurrent burst and 3 non-cancellable loop hard-kill load tests to `OutOfProcessSandboxRunnerTests.cs` (`0` orphan workers, `0` leaked temp dirs) plus bounded `WaitForExit(1000)` and stdin-cancel kill protection in `OutOfProcessSandboxRunner.cs`.
- Authored **52** new bilingual VI+EN tutorials (`CurriculumExpansionSeeder.cs` + `Part1..Part5.cs`), integrated with `LocalizationHelper` & `TutorialContentTranslations`, and mapped **101/101** `CurriculumService` syllabus lessons to live DB tutorials.
- Expanded Senior practice banks: **+4 Coding Challenges** (`ReadOnlySpan<char>`, `System.Threading.Channels`, `LRU Cache`, `Sliding Window Rate Limiter` -> `14` / `56` test cases, all Roslyn-verified with `System.Threading.Channels` reference added to Web/CodeRunner/Worker) and **+4 SQL Challenges** (`EF Core N+1`, `Running XP`, `Track Gap`, `ROW_NUMBER` -> `12` total).
- Upgraded `.NET MAUI 10` Mobile to **v1.1.0** (`ApplicationVersion=2`): added `OfflineTutorialStore` (`+6` tests, `19/19`), wired `Xem tất cả →`, raised category card `MaxLines="2"`, added offline banner + retry and Streak check-in line, added `Kiểm tra kết nối` (`8 chuyên đề • 231 ms` verified live on `emulator-5554`), added VI/EN language switch, and localized `MobileTutorialsController`.

### Wave 14 — `docs/` Standardization (`2b7d35e`) & Phase 39 Full i18n, 102 Quizzes, SQL Sandbox, Streak Reminders & Pre-Warmed Worker Pool (`2026-12-26`)
- Renamed all 12 numbered markdown docs in `docs/` to prefix-free `UPPER_CASE.md` (`2b7d35e`, `LEFTOVER_COUNT=0` across all 10 referencing files; CI green). Verified Dependabot PR `#52` auto-closed after `9c4a31c`; recorded `Co-authored-by:` commit trailer convention (Claude + Gemini Bot) in `PROJECT_ROADMAP_AND_AI_MEMORY.md`.
- Implemented `MobileTextFormatter` (`NET-Tutos.Mobile.Core`) and `MobileLocalizationService` (instant VI/EN switching across `AppShell` tabs, `MobileModels.cs`, and all 10 Mobile pages/VMs with zero new NuGet packages).
- Localized `MobileTutorialsController.GetTutorialDetail` quizzes via `QuizTranslations` and authored **52** bilingual VI/EN quiz questions (`CurriculumQuizExpansionSeeder.cs` + `Part1..Part2.cs`), bringing total live DB quizzes from `50` → **`102`**.
- Shipped Mobile **`SqlSandboxPage`** (`/api/sql/schema`, `/api/sql/challenges`, `/api/sql/execute`, 12 challenges, collapsible schema, monospace query editor, horizontal result grid) and Android **Daily Streak Local Notification** (`AndroidStreakReminderService` + `StreakReminderReceiver`, `POST_NOTIFICATIONS` + `RECEIVE_BOOT_COMPLETED`, `AlarmManager.SetInexactRepeating`, live notification verified in Android 16 shade).
- Added **`OutOfProcessWorkerPool`** (`N=2` pre-warmed disposable standby processes, strictly 1 job per OS process, `Sandbox:WorkerPoolSize` toggle) wired into `RoslynCodeRunnerEngine` & `CodeExecutionService`. Measured 16-way mixed concurrent burst wall-clock dropping from **`5090 ms` → `3111 ms` (-39%)** with `16/16` distinct PIDs, `0` orphans, and `0` leaked temp dirs.

### Wave 15 — Phase 40 Side-by-Side Flutter/Dart Mobile Client (`mobile-flutter/` v1.1.0, `2026-12-26`)
- Kept `.NET MAUI 10` (`src/Presentation/Mobile` + `NET-Tutos.Mobile.Core`) untouched side-by-side while adding `mobile-flutter/` (`applicationId = com.nettutos.mobile.flutter`, `version: 1.1.0+2`), marking `mobile-flutter/** linguist-generated=true` in `.gitattributes` to preserve GitHub C# Linguist stats.
- Implemented strict `docs/DESIGN.md` design tokens in `lib/core/theme/app_theme.dart` (`#F8FAFC`/`#09090B`, `#FFFFFF`/`#121215`, 1px hairline `DevCard` backed by `Material`, `4–8px` radii, solid `#512BD4`, `DotBadge`), `flutter_riverpod` providers, `go_router` 4-tab `StatefulShellRoute.indexedStack`, typed DTOs (`models.dart`), `MobileEndpointResolver`, `AppStrings` VI/EN formatter, `LeitnerEngine`, atomic `OfflineTutorialStore` / `OfflineFlashcardStore`, `AtusSseParser`, `TtsCacheService`, `StreakReminderService` (`flutter_local_notifications` v18), and all 10 feature screens (`Home`, `Tutorials`, `TutorialDetail`, `Roadmap`, `Flashcards`, `AtusChat`, `VoiceTraining`, `SqlSandbox`, `Login`, `Settings`).
- Added parallel `flutter-android` CI job in `.github/workflows/mobile-android.yml` (`flutter pub get`, `flutter analyze --no-fatal-infos`, `flutter test`, `flutter build apk --release`).
- Fixed Android build environment & widget defects: repaired local `cmdline-tools/latest` and `platforms/android-34` (`android.jar`), disabled `kotlin.incremental` for Windows cross-drive Kotlin 2.4 stability, wrapped `DevCard` in `Material` for `SwitchListTile` ink compliance, fixed `analysis_options.yaml` (`package:flutter_lints/flutter.yaml`), awaited `loadDeck` in `api_client.dart`, removed non-uniform `borderRadius` on Markdown `blockquoteDecoration`, moved `TutorialDetail` metadata into the header `DevCard` (eliminating AppBar badge clipping) with `SafeArea(top: false)`, and localized hero stat labels (`ĐIỂM XP`, `CẤP ĐỘ`, `HOÀN THÀNH`).
- Verified **`flutter analyze --no-fatal-infos` exit 0** (only Flutter 3.50 `material.dart` info notices), **`16/16` Flutter unit + widget smoke tests**, **`app-debug.apk` built**, and live Android 16 `emulator-5554` QA (`0` crashes in `logcat`, notification `id=4102` shown, SQL Challenge #1 pass, `HTTP 200 • 4 ms • 8 categories`, 101/101 bilingual tutorials).

### Wave 16 — Phase 41 Flutter `AtusChat` History Sync, `Roadmap` Offline Cache, 25 Tests & Dark Mode QA (`2026-12-27`)
- Wired `GET /api/mobile/atus/conversations/{id}` into `mobile-flutter/` (`AtusConversationSummary` metadata, `AtusConversationDetail`, `AtusChatMessage.fromJson` with `codeSnippet` fencing without duplication, `NetTutosApiClient.getAtusConversationDetail()`, loading indicator & failure fallback in `AtusChatScreen`).
- Added atomic per-language `Roadmap` offline cache (`OfflineTutorialStore.saveRoadmap/loadRoadmap`, `roadmap.json`, offline banner & Retry button in `RoadmapScreen`).
- Added optional `storageDirectory` parameter on `NetTutosApiClient`, skipped idle `_audioPlayer.stop()` calls in `AtusChatScreen`, assigned deterministic `playerId`s (`flashcards_tts`, `atus_chat_tts`), and added `+9` unit/widget tests (`atus_conversation_detail_test.dart`, `phase41_widgets_test.dart`, roadmap cache test → **`25/25`** Flutter tests passing).
- Executed live Android 16 Dark mode emulator QA across `Home`, `Roadmap`, `Login`, `AtusChat` (empty + SSE stream), `VoiceTraining`, and `SQL Sandbox` (`0` overflows, `0` Vietnamese leaks in EN mode, `0` `logcat` errors); fixed `LoginScreen` brand mark (`.N` → `.NET`) and `VoiceTrainingScreen` Dark-mode mic icon contrast (`#B4A1F7`). Note: without a live Gemini key locally, Atus SSE returned its canned greeting fallback instead of a `Span<T>` vs `Memory<T>` explanation.

### Wave 17 — Phase 42 Atus Offline RAG Fallback, Mobile Quiz Server Grading (+10 XP) & SQL Sandbox Offline Cache (`2026-12-27`)
- Upgraded `AiTutorService` offline fallback with bilingual `Span<T> vs Memory<T>`, `EF Core N+1`, `async/await` deadlock (`SynchronizationContext` + `ConfigureAwait(false)`), and `Value Type vs Reference Type` / boxing answers plus optional `ISemanticCurriculumSearchService` related-lesson citations (`AppendRagCitationsAsync` over `response.Hits`).
- Added `POST /api/mobile/tutorials/{tutorialId}/quiz/submit` (`MobileTutorialsController.cs` + `MobileDtos.cs`) with JWT Bearer auth, strict server-side grading, `>= 60%` pass threshold, `QuizAttempts` persistence (`ExamTitle = MobileQuiz:{id}`), idempotent `+10 XP` reward once per lesson, and `RecordLearningActivityStreakAsync`; wired **Submit Quiz & Sync XP** in Flutter `TutorialDetailScreen`.
- Added atomic SQL offline caching (`sql_schema.json`, `sql_challenges.json` in `OfflineTutorialStore` under shared `offline_sql/` dir) with offline banner & Retry in `SqlSandboxScreen`; updated `widget_smoke_test.dart` with `storageDirectory` + `runAsync`.
- Verified **`163/163` UnitTests** (`+7` `AiTutorOfflineFallbackTests`), **`68/68` IntegrationTests** (`+1` `SubmitTutorialQuiz`, `0` `MSB3277`), **`28/28` Flutter tests** (`+3` SQL cache & quiz submit tests), **`flutter analyze --no-fatal-infos` exit 0**, and **`app-debug.apk` built**.

### Wave 18 — Phase 43 `.NET CI` SQLite Isolation Fix, Flutter `C# Code Playground` & Core Quiz Depth (`2026-12-27`)
- Reproduced and resolved the `.NET CI` `Release` IntegrationTest failure (`MobileQuizLocalizationTests` `404` on runs `51918558283`, `51993003342`, `52110009938`): parallel xUnit `IClassFixture<CustomWebApplicationFactory>` classes raced on the shared `test_integration.db` during `DbInitializer.InitializeAsync`. Switched `CustomWebApplicationFactory` to an isolated per-fixture temp SQLite file (`nettutos_int_{Guid}.db`) with `Dispose()` cleanup (`.db`, `-wal`, `-shm`).
- Shipped Flutter **`C# Code Playground`** (`/code-playground`, `CodeExecutionResult` DTO, `NetTutosApiClient.executeCSharpCode` calling `POST /Playground/Execute`, 4 templates `Hello .NET`, `LINQ Pipeline`, `Records`, `Span<T>`, monospace editor, terminal output/error/ms/timeout card, full-width `HomeScreen` entry `DevCard`, and `phase43_code_playground_test.dart`).
- Added idempotent **`CoreQuizDepthSeeder.cs`** (`+20` deeper bilingual VI/EN quiz questions across 20 verified core/advanced tutorial slugs, reusing `ExpandedQuizSpec` so `CurriculumQuizExpansionTests` stays exact; `102 -> 122` total quizzes), wired into `DbInitializer.cs` and `QuizTranslations.cs`, plus `CoreQuizDepthTests.cs` (`+2` unit tests).
- Verified **`165/165` Release UnitTests**, **`68/68` Release IntegrationTests + `XPlat Code Coverage`** (0 races), **`29/29` Flutter tests**, **`flutter analyze --no-fatal-infos` exit 0**, **`app-debug.apk` built**, **`f46ff1e` 3/3 GitHub Actions workflows (`7/7` jobs) `success`**, and **`OPEN_PRS=0`** (stale Dependabot PRs `#46`, `#44`, `#42`, `#23` closed).

### Wave 19 — Phase 44 Leaderboard Privacy, Atus Offline RAG (+7 Topics), Flutter Playground Polish & Leaderboard/Badges UI (`2026-12-27`)
- Hardened `GET /api/leaderboard` (`LeaderboardApiController.cs`) to omit `email` completely from public JSON responses and clamp `limit` to `1..100` while keeping MVC Web Razor views untouched (`LeaderboardApiPrivacyTests.cs`, `+2` integration tests).
- Fixed the `\bdi\b` substring collision bug in `AiTutorService.cs`, added **7 bilingual offline RAG topics** (`Middleware`, `Channels`, `Outbox/Idempotency`, `PostgreSQL indexes`, `Minimal APIs/TypedResults`, `CancellationToken`, `Redis/Cache Stampede`), and wired `AppendRagCitationsAsync` consistently onto `linq`, `di`, and `record` (`AiTutorOfflineFallbackTests.cs`, `+15` unit tests).
- Upgraded Flutter `C# Code Playground` (`code_playground_screen.dart`): live VI/EN via `AppStrings`, 300ms debounced `SharedPreferences` draft save/restore/reset + `Draft saved` indicator, offline hint, and inline guest-friendly **Ask Atus** panel (`POST /api/aitutor/explain-error` on error, `POST /api/aitutor/chat` Big-O/review on success).
- Kept the 4-tab shell intact; added `/leaderboard` (`LeaderboardScreen`), balanced the Quick Practice grid on `HomeScreen` (3×2), and added `#rank` + 10 VI/EN earned/locked badges to signed-in `Account` (`LoginScreen`, localized via `AppStrings.badgeTitle/badgeCondition`). Retained `package:flutter/material.dart` + `--no-fatal-infos`.
- Verified **`180/180` Release UnitTests**, **`70/70` Release IntegrationTests + `XPlat Code Coverage`**, **`33/33` Flutter tests**, **`flutter analyze --no-fatal-infos` exit 0** (0 errors, 0 warnings, 22 info-level Flutter 3.50 `material.dart` notices), **`app-debug.apk` built**, and **`cd231a9` 3/3 GitHub Actions workflows (`7/7` jobs) `success`**.

### Wave 20 — Phase 45 `PlaygroundApiController` Security Hardening & Flutter Coding Challenges Online Judge (`2026-12-27`)
- Closed 4 defects/leaks in `PlaygroundApiController.cs`: removed `SolutionCode` from `GET /api/playground/challenges` (added `hiddenTestCases`), redacted `Input`/`ExpectedOutput`/`Explanation` on `IsHidden` test cases in `GET /api/playground/challenges/{id}` and defense-in-depth redaction in `POST /api/playground/submit`, persisted both pass and fail submissions when authenticated, populated `TotalUserXp`, and triggered `IStreakService.RecordLearningActivityStreakAsync` + `ILeaderboardService.CheckAndAwardBadgesAsync` on pass (`PlaygroundApiSecurityTests.cs`, `+3` integration tests confirming 1 fail + 2 pass persistence and `+30` challenge + `+10` streak check-in idempotency).
- Added typed `CodingChallenge*` / `ChallengeSubmissionResult` DTOs (`models.dart`), atomic `coding_challenges.json` offline caching (`OfflineTutorialStore`), `api_client.dart` methods, `/challenges` (`CodingChallengesScreen`), `/challenges/:id` (`CodingChallengeDetailScreen` with Markdown instructions, public test cases, hidden test lock notice, Run/Submit/Reset, Judge breakdown, live XP sync & inline Ask Atus error explain), and a full-width `Coding Challenges` card on `HomeScreen`.
- Verified **`180/180` Release UnitTests**, **`73/73` Release IntegrationTests + `XPlat Code Coverage`**, **`36/36` Flutter tests** (`+3` `phase45_coding_challenges_test.dart`), **`flutter analyze --no-fatal-infos` exit 0** (25 expected `material.dart` infos), and **`app-debug.apk` built (`24.6s`)**.

### Wave 21 — Phases 46–48 CheatSheet, Certificates, Study Planner, Timed Exams, 161 Quizzes & VS Code `v0.2.0` (`2026-12-27`)
- Added **`CheatSheetApiController`** (`GET /api/cheatsheet` using `CodeSnippet.CategoryName`), **`CertificatesApiController`** (`GET /api/certificates/verify/{code}` & JWT `mine`), **`PlannerApiController`** (`GET/POST /api/mobile/planner/*`), and **`ExamApiController`** (`GET /api/mobile/exams`, `take`, `POST submit`).
- Added **`DeepDomainQuizSeeder`** (`Part1` + `Part2`, **40** distinct bilingual VI/EN quizzes across ASP.NET Core, EF Core, Microservices, Concurrency, Security, DSA, Patterns & DevOps; replaced 3 Capstone slugs caught by EF Core tests with real tutorial slugs → **`161`** live DB quizzes verified) + `DeepDomainQuizTests.cs` (`+2`).
- Shipped 5 new Flutter screens (`CheatSheetScreen`, `CertificatesScreen`, `StudyPlannerScreen`, `ExamsScreen`, `ExamSessionScreen` with countdown timer), routes in `app_router.dart`, 2×2 companion tiles on `HomeScreen`, DTOs/client methods, and `phase46_47_screens_test.dart` (`+3`).
- Upgraded `extensions/vscode-atus` to **`v0.2.0`** adding `atus.practiceSql`, `atus.practiceQuiz`, and `atus.syncLessonProgress` plus `atusClient.ts` helpers & unit test (`+1` → **`6/6`**).
- Verified **`182/182` Release UnitTests**, **`76/76` Release IntegrationTests + `XPlat Code Coverage`**, **`39/39` Flutter tests**, **`flutter analyze --no-fatal-infos` exit 0** (31 expected `material.dart` infos), **`app-debug.apk` built (`25.9s`)**, and **`6/6` VS Code tests** (`tsc --noEmit` exit `0`).

### Wave 22 — Phase 49 Portfolio Showcase Alignment & `NET-Tutos-Mobile` Submodule Split (`2026-12-27`)
- Confirmed **Portfolio Showcase** direction (keeping the distributed `.NET 10` architecture intact with documented trade-offs & zero-downtime in-process fallbacks).
- Split `mobile-flutter/` with its full 7-commit history via `git subtree split` into **`D:\NET-Tutos-Mobile`**, added standalone `README.md` + `.github/workflows/flutter-ci.yml`, verified **`39/39`** Flutter tests (`flutter test -j 1`), and pushed **`54a4505`** to **[`https://github.com/KaitoDeus/NET-Tutos-Mobile.git`](https://github.com/KaitoDeus/NET-Tutos-Mobile)**.
- Converted `mobile-flutter/` in `NET-Tutos` to a Git submodule tracking `main` (`.gitmodules`, `54a4505`), removed the duplicate `flutter-android` job from `.github/workflows/mobile-android.yml` and the redundant `mobile-flutter/**` line in `.gitattributes`.

### Wave 23 — Phase 50 Repository Cleanup & Recruiter-Ready Polish (`2026-12-27`)
- Removed **51** unused vendor files in `src/Presentation/Web/wwwroot/lib/` (`60 -> 9`: exact 5 runtime files + 4 license files used by `_Layout.cshtml`, `_ValidationScriptsPartial.cshtml`, and `sw.js`).
- Retired stale Phase 28 freeze artifacts (`dist/helm/nettutos-1.0.0.tgz`, `data/snapshots/*`, `scripts/make_snapshot.py`) and updated `AdminController.cs`, `AdminViewModels.cs`, `FreezeOverview.cshtml`, `scripts/nettutos.ps1`, and `.github/workflows/auto-release.yml`.
- Retired the duplicate `.NET MAUI 10` client (`src/Presentation/Mobile`, `src/Presentation/NET-Tutos.Mobile.Core`, `tests/NET-Tutos.Mobile.Tests`, `scripts/start-mobile.ps1`, `.github/workflows/mobile-android.yml`) so [`KaitoDeus/NET-Tutos-Mobile`](https://github.com/KaitoDeus/NET-Tutos-Mobile) is the sole mobile client (`NET-Tutos.slnx`: **32 -> 29 projects**), updating `ci.yml` and `security-audit.yml`.
- Relocated `AI_skills.md` -> `docs/AI_SKILLS.md`, preserved `auto-pr.yml` / `auto-merge.yml` / `scripts/New-AutoPullRequest.ps1` for GitOps showcase, and tightened root `README.md` into a concise recruiter-ready overview.

### Wave 24 — Phase 51 Local MVP Full-Stack, Testing Standards & Realistic Metrics (`2026-12-27`)
- **Telemetry & Alert Fixes**: Replaced `status="total"|"failed"` with exact `status="2xx|3xx|4xx|5xx"` across Web BFF, `YarpGateway`, and all 4 microservices (`ServiceTelemetry.cs`, `ObservabilityService.cs`, `PrometheusTelemetryExporter.cs`), fixing the dead `NetTutosHighHttpErrorRate` alert (`status=~"5.."`). Added lock-free `LatencyHistogram` (`_bucket/_sum/_count`) and updated `alerts.yml`, Helm `observability.yaml`, and both Grafana dashboards to real `p50`/`p95`/`p99` quantiles and `rate(...[1m])`.
- **Clean Architecture & Coverage Standards**: Refactored `Gamification.Application` off `Microsoft.EntityFrameworkCore` via `IGamificationRepository` + `EfGamificationRepository`, added `ArchitectureBoundaryTests` (`+3` tests), added `coverlet.collector 10.1.1` to `AiTutor.Tests`, `CodeRunner.Tests`, and `Gamification.Tests` (and aligned `Catalog.Tests`), and added `scripts/summarize-coverage.py` + CI **`>= 70%`** gate (measured deduped coverage: **`78.3%` line / `39.6%` branch** across 19 assemblies).
- **Live 13-Container MVP & Real Benchmarks**: Booted full Docker Compose stack (`13/13` containers, `8/8` health endpoints `200`, `7/7` Prometheus targets `UP`, `5/5` rules `health=ok`, Tempo OTLP traces with `correlation.id`, Redis hit ratio **`84.62%`**, Strangler Fig `Catalog`-down fallback `HTTP 200`). Caught & fixed: missing `nettutos_gamification_db` (`scripts/postgres/init-databases.sql`), `YarpGateway` `Server: Kestrel` leak, `Register.cshtml` `6 → 8` char label, empty `GEMINI_API_KEY` Compose warning, and `LeaderboardService` 5-way Cartesian `Include()` (**`48.42 → 481.50 RPS`**, p95 **`198.22 → 21.22 ms`**).
- **E2E Expansion**: Added `tests/e2e/tests/mvp-authenticated.spec.ts` (full Register → Tutorial → Roslyn C# → SQL → Leaderboard privacy → Prometheus histogram check; **`10/10`** Playwright tests).

### Wave 25 — Phase 52 Full-Site `/browser` + `/impeccable` Audit & P0/P1 Remediation (`2026-12-27`)
- Audited **26 live routes** on `http://localhost:5000` (Light & Dark, `1440`/`1200`/`390px`) using the `browser` subagent and `docs/DESIGN.md` / `impeccable` rules.
- Fixed P0/P1 defects: restored missing `HomeController.Privacy()` (`/Home/Privacy` & `/Privacy` `404 → 200`), fixed invalid Bootstrap `bg-opacity-15`/`bg-opacity-20` opaque blobs site-wide, fixed `#themeToggleBtn` hover/focus/active icon contrast, normalized single `<h1>` across `Privacy`, `Register`, `ForgotPassword`, `ResetPassword`, `Interview/Study`, and `Tutorials/Details`, fixed `form-select` `62px` double-chevron wrapping, prevented `1200px` VI navbar clipping (`#themeToggleBtn` right edge `1186.5px`), fixed `.reply-card` `390px` mobile overflow, added EN translations for Challenges `#6–#14` + Activity feed, eliminated raw backticks in `Interview/Index`, lesson quizzes, and `Challenges` `#10–#13`, humanized `FlashcardTopic` chips + search `aria-label`, fixed `Quiz` Dark mode contrast, updated stale `25 Lessons`/`4-Phase` copy, removed `Admin/FreezeOverview` inline gradient, flushed `Home` iframe embed, and committed `GamificationServiceTests.cs` to fix `ce921b2` `.NET CI`.
- Verified `0` build warnings/errors, **`16/16`** `Gamification.Tests`, **`185/185`** `UnitTests`, **`10/10`** live Playwright E2E, and `11/11` browser/computed-style checks (including `/Roadmap` Dark mode `rgb(9,9,11)` body / `rgb(18,18,21)` navbar / `rgb(255,255,255)` headings before & after reload).

---

## 4. Verified Project Snapshot (as of `2026-12-27`, Phase 52)

| Metric | Verified Value | Source |
| :--- | :--- | :--- |
| Total Git Commits | **241** (`2026-09-29` → `2026-12-27`) | `git rev-list --count HEAD` |
| Solution Projects | **29** across 6 folders (`00..05`) + **`mobile-flutter/`** submodule (`KaitoDeus/NET-Tutos-Mobile`) | `NET-Tutos.slnx`, `.gitmodules` |
| Docker Compose Services | **13** (`postgres`, `redis`, `rabbitmq`, `kafka`, `coderunner`, `gamification`, `aitutor`, `catalog`, `web`, `gateway`, `prometheus`, `grafana`, `tempo`) | `docker-compose.yml` |
| Helm Templates | **5** (`_helpers.tpl`, `infrastructure.yaml`, `microservices.yaml`, `observability.yaml`, `cert-manager.yaml`) + `dashboards/nettutos-observability.json` | `deploy/helm/nettutos/` |
| Seeded Learning Catalog | **8** Categories, **101** Active Tutorials (**101/101** EN Markdown bodies & syllabus links), **161** Quiz Questions (VI/EN), **14** Coding Challenges (**56** Test Cases), **30** Flashcards, **12** SQL Challenges, **3** Capstone Projects, **1,000** Users | `DbInitializer`, `CurriculumExpansionSeeder`, `CurriculumQuizExpansionSeeder`, `CoreQuizDepthSeeder`, `DeepDomainQuizSeeder`, `PracticeBankExpansionSeeder`, `SqlPlaygroundService` |
| Automated Test Suite | **406/406** ecosystem — `NET-Tutos` **367/367** (`.NET` **351/351**: `AiTutor 16`, `Catalog 17`, `CodeRunner 30`, `Gamification 16`, `Gateway 11`, `Integration 76`, `Unit 185`; VS Code `node:test` **6/6**; Playwright E2E **10/10**) + **Flutter `39/39`** in `NET-Tutos-Mobile` | `dotnet test` (Release + Coverage) + `npm test` + Playwright E2E (`:5000`) + `flutter test` (2026-12-27) |
| Deduplicated Code Coverage | **`78.3%` line** (`36,186 / 46,192`) • **`39.6%` branch** (`5,773 / 14,564`) across 19 assemblies (CI gate: `>= 70%`) | `scripts/summarize-coverage.py` |
| Local Benchmark (`:5000`) | Web SSR **`209 RPS`** (p95 `51ms`), Tutorials **`683 RPS`** (p95 `15ms`), SQL **`1,008 RPS`** (p95 `15ms`), Leaderboard **`482 RPS`** (p95 `21ms`, post-fix `9.9×`), `/metrics` **`1,653 RPS`** (p95 `3ms`) | `scripts/bench-local.mjs` |
| NuGet CVEs (`30/30` non-MAUI `.csproj`s) | **0** vulnerable packages (`MassTransit 8.3.7` Apache 2.0, `Npgsql 10.0.4`, `EF Core 10.0.16`, `YamlDotNet 18.1.2`) | `dotnet list ... --vulnerable --include-transitive` |
| CSP Policy | Strict enforced nonce CSP with **`script-src-attr 'none'`** | `Program.cs` & Playwright E2E |

---

## 5. Key Engineering Lessons Recorded

1. **Always verify claims against live code & DB**: Documentation drifted behind reality (`28` vs `31` projects, `101` syllabus vs `49` seeded tutorials, `MassTransit 8.3.7` vs `9.2.6`). Periodic audits prevent stale assumptions.
2. **Guard Dependabot auto-merges**: Blind major-version bumps caused `Caching.StackExchangeRedis 11.0.0` drift on `net10.0` and silently re-upgraded `MassTransit` from Apache 2.0 `8.3.7` to `9.2.6` (commercial license check needed in Phase 33).
3. **Never fall back to non-unique prefixes**: Matching `"Bài N"` across categories where numbering restarts at `Bài 1:` overwrote 38/49 tutorials on `/Tutorials?culture=en`. Exact slug/title lookup + live browser checks caught the real root cause immediately.
4. **Keep the repo clean of AI harness artifacts**: Local agent folders and skill caches live in `.gitignore` and are documented via `docs/AI_SKILLS.md` so GitHub's C# language breakdown stays accurate.
5. **Pair security fixes with auth-boundary tests**: Updating `Phase21`/`Phase28` ensured unauthenticated access stays blocked while preserving service-level verification.
