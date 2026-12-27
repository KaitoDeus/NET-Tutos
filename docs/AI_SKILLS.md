# AI Skills & Engineering Rules Guide — NET-Tutos

Tệp duy nhất lưu trữ toàn bộ **Agent Skills** (từ [`skills.sh`](https://www.skills.sh/) và 5 repository GitHub chỉ định), **Antigravity Plugin/MCP (`agy-fast`)**, và **Engineering Rules** phù hợp nhất cho dự án **NET-Tutos**.

> **Nguyên tắc giữ sạch repo (GitHub Contributing Language):**
> **TUYỆT ĐỐI KHÔNG** commit hoặc push các thư mục agent/skills (`.agents/`, `.claude/`, `.codex/`, `.cursor/`, `.gemini/`, `.windsurf/`, `.github/skills/`, `skills/`, `skills-lock.json`, `AGENTS.local.md`) vào repository.
> Khi các thư mục đó nằm trong git tree, hàng loạt tệp `.md`/`.js`/`.py`/`.sh` của bên thứ ba sẽ làm loãng thống kê ngôn ngữ **C#** trên GitHub Linguist.
> Thay vào đó, tệp `.gitignore` đã chặn sẵn toàn bộ các thư mục trên; trên bất kỳ máy nào sau khi `git pull`, hãy **cài global (`-g`)** theo hướng dẫn bên dưới.

---

## 1. Bối cảnh kỹ thuật thực tế của NET-Tutos

Danh mục skill và rule bên dưới được tuyển chọn dựa trên codebase thực tế đã rà soát:

- **Solution**: `NET-Tutos.slnx` (**29 project** / 6 thư mục `00..05`: `YarpGateway`, `web`, 4 microservice × 4 tầng DDD `CodeRunner` (+ `CodeRunner.Worker`) / `Gamification` / `AiTutor` / `Catalog`, `BuildingBlocks.Common`, `BuildingBlocks.EventBus`, `NET-Tutos.AppHost` Aspire 13.6.5, và 7 test project; app Flutter nằm ở submodule `mobile-flutter/` -> `KaitoDeus/NET-Tutos-Mobile`).
- **Runtime / Frameworks**: `.NET 10.0`, `C# 14`, ASP.NET Core 10 MVC/Minimal API, SignalR, Flutter/Dart (`KaitoDeus/NET-Tutos-Mobile`, replacing retired `.NET MAUI 10`), Roslyn `Microsoft.CodeAnalysis.CSharp.Scripting 5.9.0`, TypeScript VS Code extension (`extensions/vscode-atus` `v0.2.0`).
- **Data / Messaging / Cache**: PostgreSQL 17 (`pgvector/pgvector:pg17`, 39 bảng trong `AppDbContext` qua EF Core migrations + SQLite fallback), Redis 7 (L2 cache + DataProtection + SignalR backplane + Gateway quota), RabbitMQ + MassTransit (`8.3.7` Apache 2.0 — **pinned**), Apache Kafka KRaft (`Confluent.Kafka 2.16.0`), SQLite `:memory:` cho SQL Playground.
- **AI & Search**: Google **Gemini API** (`gemini-3.8-flash`, `gemini-embedding-001` — **không** dùng Anthropic/Claude API), Hybrid RAG (`pgvector` + TF-IDF 4096-dim), Google Translate TTS proxy.
- **Infra / Observability / CI**: Docker Compose (**13 container**), Helm (**16 pod** mặc định + Cert-Manager TLS), Prometheus + Grafana (`nettutos-overview`) + Tempo OTLP (`OpenTelemetry 1.21.0`), 7 GitHub Actions workflows.

---

## 2. Tổng hợp 5 Repository được yêu cầu

### 2.1. [`anthropics/skills`](https://github.com/anthropics/skills) (20 skills)
- **Nên cài (đã kiểm chứng trên repo)**:
  - `frontend-design` *(đã có sẵn global trên máy gốc)* — thiết kế giao diện có chủ đích, tránh template AI mặc định.
  - `webapp-testing` *(đã cài `-g`)* — kiểm thử UI/E2E bằng Playwright cho Razor Views, Monaco Playground, AiTutor, Arena.
  - `doc-coauthoring` *(đã cài `-g`)* — đồng bộ bộ tài liệu `docs/01..99`, `DESIGN.md`, `README.md`.
  - `skill-creator` *(đã cài `-g`)* — tạo/đánh giá skill nội bộ nếu cần sau này.
- **Đã cài thêm (`-g`)**: `pdf` (kiểm tra/trích xuất PDF chứng chỉ QuestPDF), `mcp-builder` (nếu mở rộng MCP server cho Atus AI).
- **Không nên cài cho NET-Tutos**: `claude-api` (dự án dùng **Gemini API**, không dùng Claude API), `brand-guidelines`, `academy-guide`, `algorithmic-art`, `canvas-design`, `slack-gif-creator`, `docx`/`pptx`/`xlsx`, `internal-comms`, `web-artifacts-builder` (React/Tailwind).

### 2.2. [`heydamir/unslop`](https://github.com/heydamir/unslop) (1 skill)
- `unslop` *(đã cài `-g`)* — loại bỏ phong cách "AI slop" (purple gradient, glow, pill overload, shadow dày, emoji thừa) theo thứ tự spacing → color → icons → copy → type → layout. Rất khớp để dọn `offline.html`, `AiTutor/Index.cshtml`, `Interview/Mock.cshtml`, `Admin/FreezeOverview.cshtml`, và `Mobile/Views/*.xaml` theo `docs/DESIGN.md`.

### 2.3. [`mattpocock/skills`](https://github.com/mattpocock/skills) (39 skills)
- **16 skills chọn lọc cho NET-Tutos *(đã cài `-g`)***:
  - `code-review` (1M installs) — review diff song song theo 2 trục Standards + Spec.
  - `diagnosing-bugs` — vòng lặp chẩn đoán bug khó / hiệu năng (Roslyn timeout, `GeminiAgentService`, `DbInitializer`, `OfflineFlashcardStore`).
  - `tdd` — quy trình red-green-refactor & integration test.
  - `codebase-design` & `improve-codebase-architecture` — giữ ranh giới module sâu & 4 tầng DDD (ví dụ tách EF Core khỏi `Gamification.Application`).
  - `domain-modeling` — quản lý thuật ngữ bounded context / ADR.
  - `grill-me` & `grill-with-docs` — phản biện thiết kế trước khi implement.
  - `to-spec`, `to-tickets`, `implement-spec` — bóc tách Phase 29+.
  - `perfect-docs` — audit tài liệu đảm bảo mọi con số/ví dụ khớp mã nguồn thực tế.
  - `writing-for-agents` — bảo trì `docs/AI_SKILLS.md` và `AGENTS.local.md`.
  - `handoff`, `pr`, `research` — bàn giao phiên, viết PR body, nghiên cứu nguồn chính thống.
- **8 skills mở rộng *(cũng đã cài `-g`)***: `ask-matt`, `implement`, `prototype`, `retro`, `triage` *(lưu ý cảnh báo mục 3.6)*, `wayfinder`, `wizard` *(lưu ý cảnh báo mục 3.6)*, `teach`.
- **Không cần cho lõi .NET**: `migrate-to-shoehorn`, `setup-ts-deep-modules` (chỉ hợp nếu tách module TS lớn), `git-guardrails-claude-code` (chỉ dành cho hooks Claude Code), `writing-beats/fragments/shape`, `ea`, `claude-handoff`.

### 2.4. [`pbakaus/impeccable`](https://github.com/pbakaus/impeccable) (1 skill)
- `impeccable` (510.9K installs, *đã có sẵn global trên máy gốc*) — 24+ lệnh UX/UI (`polish`, `audit`, `critique`, `harden`, `simplify`, `bolder`, `quieter`, `DESIGN.md`) cho Web MVC và màn hình Android `.NET MAUI`.

### 2.5. [`INK-Q/agy-fast`](https://github.com/INK-Q/agy-fast) (Antigravity Plugin + Local MCP Server)
- **Lưu ý quan trọng**: `agy-fast` **không phải** package `skills.sh` — đây là **plugin + MCP server cục bộ (Node.js ≥ 20, 0 dependency)** cho Google Antigravity, cài vào `~/.gemini/config/plugins/agy-fast` (không nằm trong repo).
- Cung cấp 5 MCP tools (`batch_search`, `quick_outline`, `read_slices`, `apply_edits`, `run_checks`), `SessionStart` snapshot hook (`≤1.5 KB`), và `rules/AGENTS.md`.
- **Cài đặt trên máy mới**:
  - Windows (PowerShell):
    ```powershell
    irm https://raw.githubusercontent.com/INK-Q/agy-fast/main/install.ps1 | iex
    ```
  - macOS / Linux:
    ```bash
    curl -fsSL https://raw.githubusercontent.com/INK-Q/agy-fast/main/install.sh | sh
    ```
  - Hoặc qua `npx`:
    ```bash
    npx -y agy-fast install
    ```
  - Kiểm tra sức khỏe plugin & cập nhật thủ công:
    ```bash
    node ~/.gemini/config/plugins/agy-fast/scripts/install.mjs doctor
    node ~/.gemini/config/plugins/agy-fast/scripts/install.mjs update --check
    ```
  - Gắn standalone MCP cho host chuẩn khác (Codex, Claude Code, Cursor):
    ```json
    {
      "mcpServers": {
        "agy-fast": { "command": "npx", "args": ["-y", "agy-fast", "mcp"] }
      }
    }
    ```

### 2.6. [`meta/astryx`](https://github.com/meta/astryx) (1 skill + `@astryxdesign/cli`)
- `astryx` (1.4K installs trên [`skills.sh`](https://skills.sh/meta/astryx/astryx), *đã có sẵn global trên máy gốc kèm CLI `astryx.ps1`*) — design system và thư viện UI mã nguồn mở của Meta (150+ React components, StyleX tokens, CLI tra cứu component/template/docs qua lệnh `astryx search`, `astryx component <Name>`, `astryx docs <topic>`).
- **Lưu ý tích hợp với NET-Tutos**: Vì `NET-Tutos` hiện dùng **ASP.NET Core 10 MVC / Razor Views / Bootstrap 5** (Rule `R1` không thêm React/Next.js vào repo chính), chỉ cài `astryx` ở phạm vi **global (`-g`)** để tham khảo token/pattern/docs hoặc dùng cho prototype/web app React riêng biệt. **KHÔNG** chạy `astryx init` hay thêm `@astryxdesign/core` vào `d:\NET-Tutos` trừ khi chủ động chuyển đổi frontend.

---

## 3. Danh mục Skills tuyển chọn từ [`skills.sh`](https://www.skills.sh/)

Tất cả tên skill, nguồn và lượt cài đều đã được tra cứu trực tiếp qua `npx skills find` (ngày 2026-12-25). Cột **Trạng thái máy gốc** phản ánh những skill đã cài vào `~\.agents\skills\`.

### 3.1. `.NET 10`, `C# 14`, `ASP.NET Core`, `EF Core`, `Aspire`, `VS Code` *(kèm skill `MAUI` lịch sử)*

| Package (`owner/repo@skill`) | Installs | Trạng thái máy gốc | Vai trò trong NET-Tutos |
| :--- | :---: | :---: | :--- |
| [`dotnet/skills@optimizing-ef-core-queries`](https://skills.sh/dotnet/skills/optimizing-ef-core-queries) | 10K | Đã cài `-g` | Tối ưu N+1 (`AdminUsersController`), `AsSplitQuery` (`LeaderboardService`), `AsNoTracking`, index `AppDbContext` |
| [`dotnet/skills@analyzing-dotnet-performance`](https://skills.sh/dotnet/skills/analyzing-dotnet-performance) | 8.3K | Đã cài `-g` | Audit allocation/hot paths trong `SemanticCurriculumSearchService`, `CodeExecutionService`, `KafkaStreamAnalyticsStore` |
| [`dotnet/skills@dotnet-webapi`](https://skills.sh/dotnet/skills/dotnet-webapi) | 7.8K | Đã cài `-g` | Chuẩn hóa Minimal APIs / Controllers, OpenAPI, `ProblemDetails` cho 4 microservices và Web BFF APIs |
| [`dotnet/skills@dotnet-maui-doctor`](https://skills.sh/dotnet/skills/dotnet-maui-doctor) | 6K | Đã cài `-g` | *(Lịch sử — `.NET MAUI 10` đã gỡ ở Phase 50, app mobile nay là Flutter/Dart)* |
| [`github/awesome-copilot@dotnet-best-practices`](https://skills.sh/github/awesome-copilot/dotnet-best-practices) | 17K | Đã cài `-g` | Quy chuẩn .NET/C# chung cho solution 29 project |
| [`github/awesome-copilot@dotnet-upgrade`](https://skills.sh/github/awesome-copilot/dotnet-upgrade) | 12K | Đã cài `-g` | Xử lý lệch version NuGet (vd. `StackExchangeRedis 11.0.0` trên `net10.0`, giữ `MassTransit 8.3.7`, `EF Core 10.0.x`) |
| [`github/awesome-copilot@csharp-async`](https://skills.sh/github/awesome-copilot/csharp-async) | 11.5K | Đã cài `-g` | Sửa thread leak / `CancellationToken` / `Task.WhenAny` (Roslyn runner, `KafkaTelemetryConsumerWorker`) |
| [`github/awesome-copilot@csharp-xunit`](https://skills.sh/github/awesome-copilot/csharp-xunit) | 10.7K | Đã cài `-g` | Viết unit/integration test `xUnit` chất lượng cao cho 7 test project |
| [`github/awesome-copilot@containerize-aspnetcore`](https://skills.sh/github/awesome-copilot/containerize-aspnetcore) | 8.9K | Đã cài `-g` | Đưa 6 Dockerfile khỏi tag `10.0-preview` và bỏ chạy `root` |
| [`github/awesome-copilot@vscode-ext-commands`](https://skills.sh/github/awesome-copilot/vscode-ext-commands) | 9K | Đã cài `-g` | Chuẩn hóa commands/UX cho `extensions/vscode-atus` |
| [`microsoft/aspire-skills@aspire`](https://skills.sh/microsoft/aspire-skills/aspire) | 1.9K | Đã cài `-g` | Sửa wiring `AppHost` cho `Gamification`, `Gateway`, `Catalog` |
| [`github/awesome-copilot@dotnet-design-pattern-review`](https://skills.sh/github/awesome-copilot/dotnet-design-pattern-review) | 11.9K | Đã cài `-g` | Review design pattern DDD / CQRS / Strangler Fig |
| [`github/awesome-copilot@aspnet-minimal-api-openapi`](https://skills.sh/github/awesome-copilot/aspnet-minimal-api-openapi) | 9.2K | Đã cài `-g` | OpenAPI metadata cho Minimal API microservices |
| [`github/awesome-copilot@ef-core`](https://skills.sh/github/awesome-copilot/ef-core) | 9.8K | Đã cài `-g` | Thiết kế migrations thay thế `EnsureCreatedAsync` + 11 helper DDL |
| [`dotnet/skills@create-datadriven-aspnetcore`](https://skills.sh/dotnet/skills/create-datadriven-aspnetcore) | 5.4K | Đã cài `-g` | Patterns CRUD / data-driven ASP.NET Core |
| [`dotnet/skills@maui-app-lifecycle`](https://skills.sh/dotnet/skills/maui-app-lifecycle) | 5.8K | Đã cài `-g` | *(Lịch sử — `.NET MAUI 10` đã gỡ ở Phase 50)* |
| [`dotnet/skills@maui-shell-navigation`](https://skills.sh/dotnet/skills/maui-shell-navigation) | 5.7K | Đã cài `-g` | *(Lịch sử — đã chuyển sang `go_router` trên Flutter)* |
| [`dotnet/skills@maui-collectionview`](https://skills.sh/dotnet/skills/maui-collectionview) | 5.7K | Đã cài `-g` | *(Lịch sử — đã chuyển sang Flutter)* |
| [`dotnet/skills@maui-safe-area`](https://skills.sh/dotnet/skills/maui-safe-area) | 5.7K | Đã cài `-g` | *(Lịch sử — đã chuyển sang Flutter)* |
| [`microsoft/aspire-skills@aspire-orchestration`](https://skills.sh/microsoft/aspire-skills/aspire-orchestration) | 1.8K | Đã cài `-g` | Wiring chi tiết Postgres/Redis/RabbitMQ/Kafka |
| [`microsoft/aspire-skills@aspire-monitoring`](https://skills.sh/microsoft/aspire-skills/aspire-monitoring) | 1.8K | Đã cài `-g` | Giám sát Aspire + OTel |
| [`github/awesome-copilot@vscode-ext-localization`](https://skills.sh/github/awesome-copilot/vscode-ext-localization) | 8.9K | Đã cài `-g` | Bản địa hóa `vi`/`en` cho VS Code extension |
| [`wshobson/agents@dotnet-backend-patterns`](https://skills.sh/wshobson/agents/dotnet-backend-patterns) | 20.7K | Đã cài `-g` | Patterns backend .NET mở rộng |

### 3.2. Kiến trúc, Microservices, Database, Cache, Messaging & RAG

| Package (`owner/repo@skill`) | Installs | Trạng thái máy gốc | Vai trò trong NET-Tutos |
| :--- | :---: | :---: | :--- |
| [`supabase/agent-skills@supabase-postgres-best-practices`](https://skills.sh/supabase/agent-skills/supabase-postgres-best-practices) | 530.5K | Đã cài `-g` | Tối ưu PostgreSQL 17, index, locking, HNSW `pgvector` (áp dụng phần Postgres chuẩn) |
| [`redis/agent-skills@redis-core`](https://skills.sh/redis/agent-skills/redis-core) | 5.9K | Đã cài `-g` | Key naming (`nettutos:*`), atomic quota Lua/INCR+EXPIRE, L1/L2 cache |
| [`redis/agent-skills@redis-security`](https://skills.sh/redis/agent-skills/redis-security) | 3.7K | Đã cài `-g` | Bổ sung ACL/requirepass/TLS cho Redis trên Docker & Helm |
| [`wshobson/agents@architecture-patterns`](https://skills.sh/wshobson/agents/architecture-patterns) | 27.4K | Đã cài `-g` | Clean Architecture, Hexagonal, DDD boundaries |
| [`wshobson/agents@microservices-patterns`](https://skills.sh/wshobson/agents/microservices-patterns) | 14.7K | Đã cài `-g` | Saga/Outbox/Idempotency cho consumers `Gamification` |
| [`wondelai/skills@clean-architecture`](https://skills.sh/wondelai/skills/clean-architecture) | 9.9K | Đã cài `-g` | Kiểm soát dependency rule giữa 4 tầng |
| [`wshobson/agents@rag-implementation`](https://skills.sh/wshobson/agents/rag-implementation) | 15.7K | Đã cài `-g` | Cải thiện Hybrid RAG (`GeminiNeuralEmbeddingService` + `BuildUserPrompt` đang bỏ qua `ragContext`) |
| [`redis/agent-skills@redis-connections`](https://skills.sh/redis/agent-skills/redis-connections) | 4.2K | Đã cài `-g` | Gộp 2 `ConnectionMultiplexer` ở `RedisScaleOutExtensions` |
| [`redis/agent-skills@redis-observability`](https://skills.sh/redis/agent-skills/redis-observability) | 3.5K | Đã cài `-g` | Giám sát cache hit/miss & eviction |
| [`mindrally/skills@rabbitmq-development`](https://skills.sh/mindrally/skills/rabbitmq-development) | 1.3K | Đã cài `-g` *(review trước)* | RabbitMQ exchange/queue/DLQ/idempotency (nguồn cộng đồng nhỏ, đọc kỹ trước khi dùng) |

### 3.3. Docker, Kubernetes, Helm, CI/CD & Observability

| Package (`owner/repo@skill`) | Installs | Trạng thái máy gốc | Vai trò trong NET-Tutos |
| :--- | :---: | :---: | :--- |
| [`grafana/skills@promql`](https://skills.sh/grafana/skills/promql) | 11.2K | Đã cài `-g` | Query/tối ưu dashboard `nettutos-observability.json` (12 panel) |
| [`grafana/skills@opentelemetry`](https://skills.sh/grafana/skills/opentelemetry) | 8.2K | Đã cài `-g` *(xem cảnh báo)* | Cấu hình OTel/Tempo (tránh high-cardinality labels, bật remote-write receiver) |
| [`github/awesome-copilot@multi-stage-dockerfile`](https://skills.sh/github/awesome-copilot/multi-stage-dockerfile) | 32.7K | Đã cài `-g` | Tối ưu multi-stage Dockerfile, non-root user, HEALTHCHECK |
| [`wshobson/agents@github-actions-templates`](https://skills.sh/wshobson/agents/github-actions-templates) | 19.6K | Đã cài `-g` | Sửa `ci.yml`, `helm-deploy.yml`, `security-audit.yml`, `auto-merge.yml` |
| [`callstackincubator/agent-skills@github-actions`](https://skills.sh/callstackincubator/agent-skills/github-actions) | 14.6K | Đã cài `-g` | Best practices GitHub Actions |
| [`openai/skills@gh-fix-ci`](https://skills.sh/openai/skills/gh-fix-ci) | 13K | Đã cài `-g` | Debug & sửa lỗi workflow CI |
| [`jeffallan/claude-skills@kubernetes-specialist`](https://skills.sh/jeffallan/claude-skills/kubernetes-specialist) | 15.6K | Đã cài `-g` | PVC, probes, resource limits, SecurityContext trên K8s |
| [`wshobson/agents@helm-chart-scaffolding`](https://skills.sh/wshobson/agents/helm-chart-scaffolding) | 13.4K | Đã cài `-g` | Đồng bộ chart `deploy/helm/nettutos` với Docker Compose |
| [`wshobson/agents@grafana-dashboards`](https://skills.sh/wshobson/agents/grafana-dashboards) | 14.5K | Đã cài `-g` | Provision dashboard JSON vào Helm chart |
| [`wshobson/agents@prometheus-configuration`](https://skills.sh/wshobson/agents/prometheus-configuration) | 12.5K | Đã cài `-g` | Scrape targets, retention & Tempo remote write |
| [`affaan-m/ecc@docker-patterns`](https://skills.sh/affaan-m/ecc/docker-patterns) | 18.9K | Đã cài `-g` *(xem cảnh báo)* | Hardening Docker Compose & networking |

### 3.4. Security / OWASP *(ưu tiên cao sau audit)*

| Package (`owner/repo@skill`) | Installs | Trạng thái máy gốc | Vai trò trong NET-Tutos |
| :--- | :---: | :---: | :--- |
| [`cloudflare/security-audit-skill@security-audit`](https://skills.sh/cloudflare/security-audit-skill/security-audit) | 159.6K | Đã cài `-g` | Audit toàn diện lỗ hổng (ForgotPassword ATO, Roslyn RCE bypass, unauth endpoints, secret hardcode) |
| [`getsentry/skills@security-review`](https://skills.sh/getsentry/skills/security-review) | 27.6K | Đã cài `-g` | Review XSS (Markdig/`@Html.Raw`/JSON-LD), CSRF, OAuth linking, TLS bypass |
| [`usestrix/strix@owasp-top-10-testing`](https://skills.sh/usestrix/strix/owasp-top-10-testing) | 22.9K | Đã cài `-g` | Kiểm thử OWASP Top 10 cho MVC/API/Gateway |
| [`agamm/claude-code-owasp@owasp-security`](https://skills.sh/agamm/claude-code-owasp/owasp-security) | 3.3K | Đã cài `-g` | Checklist OWASP khi review PR |

### 3.5. UI/UX, Accessibility & SEO

| Package (`owner/repo@skill`) | Installs | Trạng thái máy gốc | Vai trò trong NET-Tutos |
| :--- | :---: | :---: | :--- |
| [`addyosmani/web-quality-skills@accessibility`](https://skills.sh/addyosmani/web-quality-skills/accessibility) | 84.9K | Đã cài `-g` | WCAG 2.2 cho Razor Views, keyboard nav, contrast, focus states |
| [`addyosmani/web-quality-skills@seo`](https://skills.sh/addyosmani/web-quality-skills/seo) | 65.3K | Đã cài `-g` | Canonical, bilingual `hreflang` (`vi`/`en`/`x-default`), Schema.org JSON-LD, sitemap, `robots.txt` |
| [`meta/astryx@astryx`](https://skills.sh/meta/astryx/astryx) | 1.4K | Đã có sẵn `-g` + CLI | Design system của Meta (tra cứu token/component/template qua `astryx` CLI; giữ nguyên Bootstrap/Razor trong repo chính trừ khi chuyển UI stack) |
| [`nextlevelbuilder/ui-ux-pro-max-skill@ui-ux-pro-max`](https://skills.sh/nextlevelbuilder/ui-ux-pro-max-skill/ui-ux-pro-max) | 532.7K | Đã có sẵn `-g` | Hệ thống layout, typography, palette cho Web & Mobile |
| [`vercel-labs/agent-skills@web-design-guidelines`](https://skills.sh/vercel-labs/agent-skills/web-design-guidelines) | 1M | Đã cài `-g` | Audit giao diện HTML/CSS/responsive |
| [`coreyhaines31/marketingskills@seo-audit`](https://skills.sh/coreyhaines31/marketingskills/seo-audit) | 295.2K | Đã cài `-g` | Audit SEO kỹ thuật & nội dung |

### 3.6. Lưu ý đánh giá rủi ro bảo mật khi cài skills (`skills.sh`)

Khi chạy `npx skills add`, CLI trả kèm kết quả quét từ **Gen / Socket / Snyk** (hầu hết skill đã cài đạt `Gen: Safe`, trừ `triage` được ghi rõ bên dưới):
- `mattpocock/skills@triage`: **Gen High Risk, Snyk Critical Risk** *(Socket 0 alerts — đọc kỹ `SKILL.md` trước khi kích hoạt hoặc gỡ nếu không dùng issue triage)*.
- `grafana/skills@opentelemetry` & `affaan-m/ecc@docker-patterns`: **Snyk Critical Risk** *(Gen Safe, Socket 0 alerts — kiểm tra `SKILL.md` trước khi chạy lệnh shell/env)*.
- `cloudflare/security-audit-skill@security-audit`, `wshobson/agents@rag-implementation`, `mattpocock/skills@wizard`: **Snyk High Risk** *(Gen Safe, Socket 0 alerts)*.
- `getsentry/skills@security-review` & `usestrix/strix@owasp-top-10-testing`: **Snyk High Risk, Socket 1 alert** *(Gen Safe)*.
- `anthropics/skills@webapp-testing`, `skill-creator` & `callstackincubator/agent-skills@github-actions`: **Socket 1 alert** *(Gen Safe)*.
- **Khuyến nghị**: Luôn cài từ nguồn uy tín (`dotnet/skills`, `github/awesome-copilot`, `microsoft/aspire-skills`, `anthropics/skills`, `redis/agent-skills`, `supabase/agent-skills`, `addyosmani/web-quality-skills`, `mattpocock/skills`, `pbakaus/impeccable`), tránh skill lạ dưới 100 lượt cài hoặc copycat.

*(Lưu ý phụ: Trên `skills.sh` hiện không có skill Kafka hoặc SignalR chuyên biệt từ nguồn lớn uy tín — với `Kafka` và `SignalR`, dựa trực tiếp vào tài liệu chính thức + `dotnet/skills` + rule bên dưới.)*

---

## 4. Bộ Rules chuẩn cho NET-Tutos (Copy vào `AGENTS.local.md` / Global Rules)

> Nếu dùng `agy-fast`, có thể đặt khối bên dưới vào `~/.gemini/config/plugins/agy-fast/rules/AGENTS.local.md` (hoặc global rule của IDE/agent bạn dùng) — **không** tạo `AGENTS.md` hay `.agents/` trong git repo nếu muốn giữ repo sạch.

```markdown
---
trigger: always_on
---
# NET-Tutos Engineering & AI Agent Rules

## R1. Architecture & Tech Stack Integrity
- Pure **.NET 10 / C# 14** backend ecosystem: ASP.NET Core 10 MVC/Razor/SignalR BFF (`src/Presentation/Web`), YARP Gateway (`src/Gateways/Gateway`), 4-layer DDD microservices (`CodeRunner`, `Gamification`, `AiTutor`, `Catalog`), Shared BuildingBlocks (`Common`, `EventBus`), `.NET Aspire` (`NET-Tutos.AppHost`), and TypeScript VS Code extension (`extensions/vscode-atus`). Companion Flutter/Dart mobile client lives in `KaitoDeus/NET-Tutos-Mobile` (Git submodule at `mobile-flutter/`). Do NOT introduce Next.js or external JS SPA frameworks.
- Keep **4-layer Clean Architecture** strict: `Domain` has zero infrastructure deps; `Application` must NOT reference `Microsoft.EntityFrameworkCore` or concrete DB/HTTP drivers (fix existing leak in `Gamification.Application` when touching it).
- Preserve **Strangler Fig resilient fallback** (Web BFF delegates over HTTP with short timeouts and falls back cleanly when microservices/Docker are offline), without silently masking broken Aspire/Docker connection strings.
- Keep **Gemini API** (`gemini-3.8-flash` / `gemini-embedding-001`) via `x-goog-api-key` header (never `?key=` query string). Always pass `ragContext` into prompts when computed.
- Align **NuGet versions** to `net10.0` (`10.0.x`); never auto-merge major bumps (e.g., `Microsoft.Extensions.Caching.StackExchangeRedis 11.x` or `MassTransit 9.x`) without explicit compatibility & license review.

## R2. Mandatory Security Guardrails
- **Auth & Authorization**: Every mutating API, admin action, AI quota endpoint, code execution endpoint, and SignalR hub (`NotificationHub`, `CodingArenaHub`, `DiscussionHub`) must enforce `[Authorize]` + role/ownership checks + rate limiting. Never return raw password reset tokens or email-existence flags in `ForgotPassword` responses. Never use `lockoutOnFailure: false` or unverified-email OAuth auto-linking.
- **No Hardcoded Secrets or Demo Accounts**: Never commit `.env`, API keys, OAuth secrets, placeholder token shapes (`GOCSPX-*`, `Ov23li*`), hardcoded signing secrets (e.g., `MobileAuthService` default key), or unconditionally seeded admin/mock-student passwords in production paths. Never bypass TLS certificate validation (`ServerCertificateCustomValidationCallback => true`) outside explicit local debug; store mobile tokens in `SecureStorage`, not plaintext `Preferences`.
- **XSS & CSRF Prevention**: Disable raw HTML / sanitize all user-supplied Markdown before `@Html.Raw(...)` (use HtmlSanitizer or Markdig `.DisableHtml()` + allowlist). Never use `UnsafeRelaxedJsonEscaping` inside `<script type="application/ld+json">`. Never inject untrusted data via `innerHTML` or inline `onclick`. Enforce `[ValidateAntiForgeryToken]` on all cookie-authenticated POST/PUT/DELETE actions; do not scatter `[IgnoreAntiforgeryToken]`.
- **Trusted Proxy & Rate-Limit Integrity**: Do NOT blindly clear `KnownNetworks`/`KnownProxies` or trust raw `X-Forwarded-Host` / `X-Client-Id` / `CF-IPCountry` headers for cache keys (`seo:sitemap:*`), canonicals, or rate-limit partitions.
- **Sandbox & Container Hardening**: Never treat substring blacklists as an isolation boundary for arbitrary Roslyn C# execution; never interpolate unvalidated inputs (`InputParameters`) into generated C# scripts; handle timeouts without leaking threads or corrupting shared `Console.Out`. Run Docker containers as **non-root** on pinned GA tags (not `10.0-preview`).
- **Observability Hygiene**: Never put unbounded raw paths/user IDs/cert codes into Prometheus metric labels; keep `/metrics`, `/swagger`, and diagnostic endpoints restricted or internal in Production. Never leak raw `exception.Message` in 500 `ProblemDetails`.

## R3. Data, Localization, SEO & Comments
- **English-only code comments**: Write all `//`, `/// <summary>`, `/* */`, `#`, `<!-- -->` comments strictly in English (keep Vietnamese tutorial content & bilingual UI copy intact).
- **Geo-IP & Technical SEO**: Default `VN` -> `vi` (`vi-VN`), outside `VN` -> `en` (`en-US`). Preserve canonical URLs, `hreflang` (`vi`, `en`, `x-default`), dynamic OG SVGs (HTML-encoded), and Schema.org JSON-LD on public routes.
- **Database Evolution**: Prefer explicit EF Core migrations over `EnsureCreatedAsync()` + ad-hoc SQL DDL; keep PostgreSQL (`pgvector`), SQLite, and SQL Server DDL parity. Never trust client-submitted quiz answers, exam question IDs, or replayable XP batch IDs; enforce DB uniqueness & transactions for check-ins, XP awards, and badge unlocks.

## R4. Frontend UI & Design Constitution
- Follow `docs/DESIGN.md` with `unslop` and `impeccable` discipline: avoid banned purple/blue gradients, glow effects, oversized shadows, pill-button overload, and emoji clutter.
- Maintain mobile responsiveness down to 320px (`overflow-x: clip`, single-row mobile header), WCAG 2.2 accessibility (`accessibility` skill), and avoid caching authenticated HTML pages in `sw.js`.

## R5. Repo Hygiene, Verification & Honesty
- **Do NOT commit agent folders**: Keep `.agents/`, `.claude/`, `.codex/`, `.cursor/`, `.gemini/`, `skills/`, `skills-lock.json`, `AGENTS.local.md` untracked/gitignored so GitHub Linguist stays focused on C#. Reference `docs/AI_SKILLS.md` instead.
- **No fabricated metrics**: Always derive project counts (29 in `.slnx`), container counts (13 in Compose), table counts (37 in `AppDbContext`), DB tutorial counts (101/101 bilingual), quiz counts (161), and test counts (363 repo / 402 ecosystem) from live source/CLI output — never hardcode stale numbers in docs, PR templates, or freeze certificates.
- **Git, Auto-Commit/Push & Verification**: Use Conventional Commits, avoid destructive `git checkout -B` or blind `git add -A`, verify changes with `dotnet build` / `dotnet test` (and `npm --prefix extensions/vscode-atus test` when touching the extension), and **automatically stage, commit, and push (`git push`) after every completed & verified task that modifies repository files** (never commit gitignored agent folders, `.env`, `*.db`, `*.apk`, or `*.vsix`).

## R6. Tool Routing & Context Hygiene (with `agy-fast`)
- Read `1–2` unknown files `<=800` lines or known ranges with parallel built-in `read_file`.
- Batch `>=2` searches/git queries into `batch_search`; outline `>800`-line or `>=3` large files with `quick_outline`.
- Batch `>=2` hunks/files (or edit + verify) into `apply_edits`; batch `>=2` shell checks into `run_checks` (`outputMode: "compact"`).
- Delegate bulk screenshots / QA audits in `>150k`-token sessions to a subagent returning text-only findings.
```

---

## 5. Cài đặt nhanh trên máy mới (sau khi `git pull`)

### 5.1. Windows (PowerShell) — Gói Core *(tương đương bộ đã cài trên máy gốc)*

```powershell
# 1. Google Antigravity Plugin / MCP: agy-fast
irm https://raw.githubusercontent.com/INK-Q/agy-fast/main/install.ps1 | iex

# 2. 4 repo GitHub yêu cầu (cài GLOBAL -g, KHÔNG ghi vào repo!)
npx -y skills add heydamir/unslop --skill unslop -g -y
npx -y skills add pbakaus/impeccable --skill impeccable -g -y
npx -y skills add anthropics/skills --skill frontend-design webapp-testing doc-coauthoring skill-creator -g -y
npx -y skills add mattpocock/skills --skill code-review diagnosing-bugs tdd codebase-design improve-codebase-architecture domain-modeling grill-me grill-with-docs to-spec to-tickets implement-spec perfect-docs writing-for-agents handoff pr research -g -y

# 3. Skills .NET 10 / C# / EF Core / Aspire / MAUI / VS Code
npx -y skills add dotnet/skills --skill dotnet-webapi optimizing-ef-core-queries analyzing-dotnet-performance dotnet-maui-doctor -g -y
npx -y skills add github/awesome-copilot --skill dotnet-best-practices csharp-async csharp-xunit containerize-aspnetcore dotnet-upgrade vscode-ext-commands -g -y
npx -y skills add microsoft/aspire-skills --skill aspire -g -y

# 4. DB / Cache / Observability / Security / A11y / SEO
npx -y skills add supabase/agent-skills --skill supabase-postgres-best-practices -g -y
npx -y skills add redis/agent-skills --skill redis-core redis-security -g -y
npx -y skills add grafana/skills --skill promql opentelemetry -g -y
npx -y skills add cloudflare/security-audit-skill --skill security-audit -g -y
npx -y skills add getsentry/skills --skill security-review -g -y
npx -y skills add addyosmani/web-quality-skills --skill accessibility seo -g -y

# 4b. Meta Astryx (skill + CLI global; KHÔNG chạy `astryx init` trong repo NET-Tutos)
npx -y skills add meta/astryx --skill astryx -g -y
npm i -g @astryxdesign/cli

# 5. Kiểm tra repo vẫn sạch, không có folder agent nào lọt vào git
git status --short
```

### 5.2. macOS / Linux (Bash) — Gói Core

```bash
# 1. agy-fast
curl -fsSL https://raw.githubusercontent.com/INK-Q/agy-fast/main/install.sh | sh

# 2. 4 repo GitHub yêu cầu (global -g)
npx -y skills add heydamir/unslop --skill unslop -g -y
npx -y skills add pbakaus/impeccable --skill impeccable -g -y
npx -y skills add anthropics/skills --skill frontend-design webapp-testing doc-coauthoring skill-creator -g -y
npx -y skills add mattpocock/skills --skill code-review diagnosing-bugs tdd codebase-design improve-codebase-architecture domain-modeling grill-me grill-with-docs to-spec to-tickets implement-spec perfect-docs writing-for-agents handoff pr research -g -y

# 3. .NET / Aspire / VS Code
npx -y skills add dotnet/skills --skill dotnet-webapi optimizing-ef-core-queries analyzing-dotnet-performance dotnet-maui-doctor -g -y
npx -y skills add github/awesome-copilot --skill dotnet-best-practices csharp-async csharp-xunit containerize-aspnetcore dotnet-upgrade vscode-ext-commands -g -y
npx -y skills add microsoft/aspire-skills --skill aspire -g -y

# 4. DB / Cache / Observability / Security / A11y / SEO
npx -y skills add supabase/agent-skills --skill supabase-postgres-best-practices -g -y
npx -y skills add redis/agent-skills --skill redis-core redis-security -g -y
npx -y skills add grafana/skills --skill promql opentelemetry -g -y
npx -y skills add cloudflare/security-audit-skill --skill security-audit -g -y
npx -y skills add getsentry/skills --skill security-review -g -y
npx -y skills add addyosmani/web-quality-skills --skill accessibility seo -g -y

# 4b. Meta Astryx (global skill + CLI; do NOT run `astryx init` inside NET-Tutos)
npx -y skills add meta/astryx --skill astryx -g -y
npm i -g @astryxdesign/cli

# 5. Verify clean repo
git status --short
```

### 5.3. Gói mở rộng đầy đủ (Full Stack — *đã cài toàn bộ `-g` trên máy gốc*)

```powershell
npx -y skills add github/awesome-copilot --skill dotnet-design-pattern-review aspnet-minimal-api-openapi ef-core multi-stage-dockerfile vscode-ext-localization -g -y
npx -y skills add dotnet/skills --skill create-datadriven-aspnetcore maui-app-lifecycle maui-shell-navigation maui-collectionview maui-safe-area -g -y
npx -y skills add microsoft/aspire-skills --skill aspire-orchestration aspire-monitoring -g -y
npx -y skills add wshobson/agents --skill dotnet-backend-patterns architecture-patterns microservices-patterns rag-implementation helm-chart-scaffolding github-actions-templates grafana-dashboards prometheus-configuration -g -y
npx -y skills add wondelai/skills --skill clean-architecture -g -y
npx -y skills add redis/agent-skills --skill redis-connections redis-observability -g -y
npx -y skills add mindrally/skills --skill rabbitmq-development -g -y
npx -y skills add jeffallan/claude-skills --skill kubernetes-specialist -g -y
npx -y skills add affaan-m/ecc --skill docker-patterns -g -y
npx -y skills add callstackincubator/agent-skills --skill github-actions -g -y
npx -y skills add openai/skills --skill gh-fix-ci -g -y
npx -y skills add usestrix/strix --skill owasp-top-10-testing -g -y
npx -y skills add agamm/claude-code-owasp --skill owasp-security -g -y
npx -y skills add vercel-labs/agent-skills --skill web-design-guidelines -g -y
npx -y skills add coreyhaines31/marketingskills --skill seo-audit -g -y
npx -y skills add anthropics/skills --skill pdf mcp-builder -g -y
npx -y skills add mattpocock/skills --skill ask-matt implement prototype retro triage wayfinder wizard teach -g -y
npx -y skills add nextlevelbuilder/ui-ux-pro-max-skill --skill ui-ux-pro-max -g -y
```

### 5.4. Cập nhật & gỡ bỏ

```bash
# Cập nhật toàn bộ skills global
npx -y skills update

# Cập nhật / kiểm tra agy-fast
node ~/.gemini/config/plugins/agy-fast/scripts/install.mjs update --check
node ~/.gemini/config/plugins/agy-fast/scripts/install.mjs doctor
```

---

## 6. Kiểm tra nhanh `.gitignore` & mẹo GitHub Linguist

`.gitignore` của dự án đã được cấu hình bỏ qua:
`.agents/`, `.agent/`, `.claude/`, `.codex/`, `.cursor/`, `.gemini/`, `.windsurf/`, `.github/skills/`, `.github/agents/`, `skills/`, `skills-lock.json`, `AGENTS.local.md`, `CLAUDE.local.md`.

*(Tùy chọn)* Nếu vẫn muốn GitHub Linguist bỏ qua toàn bộ tệp Markdown tài liệu (kể cả `docs/` và `docs/AI_SKILLS.md`) khi tính % ngôn ngữ, có thể tạo `.gitattributes` với dòng:
```gitattributes
*.md linguist-documentation
```
*(Chưa tự thêm `.gitattributes` để giữ thay đổi tối thiểu; chỉ thêm nếu bạn muốn ẩn luôn cả `docs/` khỏi biểu đồ ngôn ngữ.)*

---

## 7. Danh sách Skills đã cài thực tế trên máy gốc (`2026-12-25` — **95 thư mục** trong `~\.agents\skills\`, gồm 87 skill phục vụ NET-Tutos/tiện ích chung + 8 skill cá nhân khác)

- **Từ 6 repo chỉ định**:
  - `anthropics/skills` (6): `frontend-design` *(có sẵn)*, `webapp-testing`, `doc-coauthoring`, `skill-creator`, `pdf`, `mcp-builder`
  - `heydamir/unslop` (1): `unslop`
  - `mattpocock/skills` (24): `code-review`, `diagnosing-bugs`, `tdd`, `codebase-design`, `improve-codebase-architecture`, `domain-modeling`, `grill-me`, `grill-with-docs`, `to-spec`, `to-tickets`, `implement-spec`, `perfect-docs`, `writing-for-agents`, `handoff`, `pr`, `research`, `ask-matt`, `implement`, `prototype`, `retro`, `triage`, `wayfinder`, `wizard`, `teach`
  - `pbakaus/impeccable` (1): `impeccable` *(có sẵn)*
  - `meta/astryx` (1): `astryx` *(có sẵn, kèm global CLI `@astryxdesign/cli` — `astryx.ps1`)*
  - `INK-Q/agy-fast`: plugin tại `~/.gemini/config/plugins/agy-fast` *(có sẵn)*
- **Từ `skills.sh` cho stack NET-Tutos**:
  - `dotnet/skills` (9): `dotnet-webapi`, `optimizing-ef-core-queries`, `analyzing-dotnet-performance`, `dotnet-maui-doctor`, `create-datadriven-aspnetcore`, `maui-app-lifecycle`, `maui-shell-navigation`, `maui-collectionview`, `maui-safe-area`
  - `github/awesome-copilot` (11): `dotnet-best-practices`, `csharp-async`, `csharp-xunit`, `containerize-aspnetcore`, `dotnet-upgrade`, `vscode-ext-commands`, `dotnet-design-pattern-review`, `aspnet-minimal-api-openapi`, `ef-core`, `multi-stage-dockerfile`, `vscode-ext-localization`
  - `microsoft/aspire-skills` (3): `aspire`, `aspire-orchestration`, `aspire-monitoring`
  - `wshobson/agents` (8): `dotnet-backend-patterns`, `architecture-patterns`, `microservices-patterns`, `rag-implementation`, `helm-chart-scaffolding`, `github-actions-templates`, `grafana-dashboards`, `prometheus-configuration`
  - `wondelai/skills` (1): `clean-architecture`
  - `supabase/agent-skills` (1): `supabase-postgres-best-practices`
  - `redis/agent-skills` (4): `redis-core`, `redis-security`, `redis-connections`, `redis-observability`
  - `mindrally/skills` (1): `rabbitmq-development`
  - `grafana/skills` (2): `promql`, `opentelemetry`
  - `jeffallan/claude-skills` (1): `kubernetes-specialist`
  - `affaan-m/ecc` (1): `docker-patterns`
  - `callstackincubator/agent-skills` (1): `github-actions`
  - `openai/skills` (1): `gh-fix-ci`
  - `cloudflare/security-audit-skill` (1): `security-audit`
  - `getsentry/skills` (1): `security-review`
  - `usestrix/strix` (1): `owasp-top-10-testing`
  - `agamm/claude-code-owasp` (1): `owasp-security`
  - `addyosmani/web-quality-skills` (2): `accessibility`, `seo`
  - `vercel-labs/agent-skills` (1): `web-design-guidelines`
  - `coreyhaines31/marketingskills` (1): `seo-audit`
  - *(Có sẵn từ trước trên máy)*: `find-skills`, `ui-ux-pro-max` *(và 8 skill cá nhân khác ngoài phạm vi NET-Tutos: `ai-video-generation`, `image-to-video`, `java-springboot`, `sanity-best-practices`, `sanity-migration`, `slides`, `vercel-react-best-practices`, `video-prompting-guide`)*

*(Lưu ý khi cài global trên Windows, CLI `npx skills` có thể báo bỏ qua target `PromptScript` — `PromptScript does not support global skill installation` — đây là cảnh báo vô hại; toàn bộ skill vẫn được copy thành công vào `~\.agents\skills\`.)*
