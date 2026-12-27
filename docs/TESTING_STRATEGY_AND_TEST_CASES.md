# Automated Testing Strategy, Test Case Matrix & Exception Handling Specifications

Document Type: Enterprise Quality Assurance & Automated Testing Specification  
System: .NET Tutos - Comprehensive .NET Learning & Assessment Platform  
Scope: Unit Testing, Integration Testing, Sandboxed Execution, CI/CD Automated Quality Gates  
Target Framework: .NET 10 (`net10.0`), C# 14 & Node.js 22 / TypeScript 5.7 (VS Code Extension)  
Tooling: xUnit 2.9, FluentAssertions 7.2, Moq 4.20, Coverlet 6.0, Microsoft.AspNetCore.Mvc.Testing 10.0, `node:test`  
Status: Verified & Integrated in Automated CI Pipeline (**492/492 Ecosystem Tests Passing • 80.2% Line Coverage**)  

---

## 1. Quality Strategy & Testing Pyramid

The .NET Tutos testing architecture follows the classic **Automated Testing Pyramid**, balancing execution speed, diagnostic precision, and end-to-end integration fidelity.

```mermaid
flowchart TD
    E2E["Integration & HTTP Pipeline Tests (Microsoft.AspNetCore.Mvc.Testing)\nRoute verification, Security filters, Anti-forgery, Database isolation"] --> ServiceUnit["Service & Engine Unit Tests (xUnit + Moq + FluentAssertions)\nGamification, Streak calculation, Exam judging, Roslyn sandbox, AI Tutor"]
    ServiceUnit --> PureLogic["Domain & Entity Logic\nXP curve, Badge triggers, Time window calculations"]

    classDef py fill:#18181b,stroke:#27272a,stroke-width:1px,color:#f4f4f5;
    class E2E,ServiceUnit,PureLogic py;
```

### Architectural Principles:
1. **Zero External Dependency in Tests:** Unit tests run entirely in-memory with mocked dependencies (`Mock<UserManager<ApplicationUser>>`, `Mock<ICertificateService>`) and EF Core In-Memory providers.
2. **Self-Contained Integration Tests:** ASP.NET Core MVC integration tests utilize `CustomWebApplicationFactory` with an isolated SQLite test database, requiring no live Docker containers or external PostgreSQL instances to execute.
3. **Deterministic Sandbox Testing:** Code execution tests verify Roslyn compiler boundaries, timeout safety, keyword blacklisting, and exception containment without thread leaks or process hangs.
4. **Continuous Quality Gate:** Automated GitHub Actions pipeline (`.github/workflows/ci.yml`) compiles in Release configuration, runs all unit and integration suites, and enforces code coverage artifact retention.

---

## 2. Comprehensive Test Cases Matrix

The automated test suite covers all core business services, execution runtimes, and HTTP endpoints.

### 2.1. Streak & Retention Service (`StreakServiceTests`)

| Test ID | Test Method | Objective / Scenario | Input Data | Expected Result |
| :--- | :--- | :--- | :--- | :--- |
| `TC-STR-01` | `CheckInTodayAsync_FirstTimeUser_InitializesStreakAndAwardsBaseXP` | Verify first-ever user check-in initializes streak counter to 1 and awards 10 XP base. | New user with no check-in history | `IsSuccess = true`, `CurrentStreak = 1`, `XpEarned = 10`, `LongestStreak = 1` |
| `TC-STR-02` | `CheckInTodayAsync_ConsecutiveDay_IncrementsStreakAndAwardsBonus` | Verify consecutive day check-in increments streak and applies formula: $10 + \min(streak \times 2, 40)$. | User checked in yesterday (Streak = 1) | `CurrentStreak = 2`, `XpEarned = 14`, `StreakBonusXp = 4` |
| `TC-STR-03` | `CheckInTodayAsync_SameDayCheckIn_RejectsDuplicate` | Prevent duplicate daily check-ins on the same calendar day. | User already checked in today | `IsSuccess = false`, `Message` warns already checked in, XP not incremented |
| `TC-STR-04` | `CheckInTodayAsync_MissedOneDay_ResetsStreakToOne` | Reset streak to 1 when a user misses one or more full calendar days. | User last checked in 2 days ago (Streak = 5) | `CurrentStreak = 1`, `LongestStreak` preserved at 5 |
| `TC-STR-05` | `CheckInTodayAsync_ReachingMilestone_UnlocksBadge` | Award milestone badge when streak reaches 3 days (`streak-3`). | User at streak 2 checking in consecutively | `NewlyUnlockedBadges` contains `streak-3` badge |
| `TC-STR-06` | `CheckInTodayAsync_ReachingWeekMilestone_UnlocksBadge` | Award milestone badge when streak reaches 7 days (`streak-7`). | User at streak 6 checking in consecutively | `NewlyUnlockedBadges` contains `streak-7` badge |
| `TC-STR-07` | `CheckInTodayAsync_UserNotFound_ReturnsFailure` | Guard against non-existent user IDs gracefully without throwing unhandled exceptions. | Non-existent `userId = "non-existent"` | `IsSuccess = false`, `Message` indicates user not found |
| `TC-STR-08` | `GetUserStreakAsync_CalculatesDaysRemainingToNextMilestone` | Calculate remaining days until the next milestone tier (3 -> 7 -> 14 -> 30). | User with active streak of 4 days | Next milestone target is 7, `DaysToNextMilestone = 3` |

---

### 2.2. Gamification & Progression Service (`GamificationServiceTests`)

| Test ID | Test Method | Objective / Scenario | Input Data | Expected Result |
| :--- | :--- | :--- | :--- | :--- |
| `TC-GAM-01` | `CalculateLevel_VariousXpAmounts_ReturnsCorrectLevelAndProgress` | Verify quadratic XP level progression formula $XP_{req} = Level \times 100 \times 1.5$. | XP values: 0, 100, 300, 1000 | Levels: 1 (0 XP), 1 (100 XP), 2 (300 XP), 4 (1000 XP) with calculated percentage |
| `TC-GAM-02` | `GetAllBadgesAsync_ReturnsPredefinedBadgesWithUniqueCodes` | Validate predefined system badges contain non-empty unique identifier codes. | Seed badge catalog | Badges count $\ge 4$, all badge codes are distinct and valid |
| `TC-GAM-03` | `GetLeaderboardAsync_OrdersByTotalXpDescending` | Verify leaderboard correctly sorts learners by Total XP in descending order. | 3 users with 50 XP, 500 XP, 150 XP | Top 1 is User B (500 XP), Top 2 is User C (150 XP), Top 3 is User A (50 XP) |

---

### 2.3. Exam & Certification Service (`ExamServiceTests`)

| Test ID | Test Method | Objective / Scenario | Input Data | Expected Result |
| :--- | :--- | :--- | :--- | :--- |
| `TC-EXM-01` | `GetExamListAsync_ReturnsCategoryExamsWithConfiguredPassingThreshold` | Verify category exams have standardized passing score threshold and duration. | 2 Categories in database | Returns 3 exam topics (2 category exams + 1 full-course graduation assessment), 80% passing score, 15 min duration |
| `TC-EXM-02` | `GetExamListAsync_WithUserPassedAttempt_MarksHasPassedAsTrue` | Verify user attempt history reflects passed status and records best score. | User with completed attempt (Score = 90%, `IsPassed = true`) | Topic item `HasPassed = true`, `BestScore = 90` |

---

### 2.4. Sandboxed Code Execution Service (`CodeExecutionServiceTests`)

| Test ID | Test Method | Objective / Scenario | Input Data | Expected Result |
| :--- | :--- | :--- | :--- | :--- |
| `TC-EXE-01` | `ExecuteAsync_ValidConsoleCode_ReturnsSuccessWithCapturedOutput` | Execute standard C# code and capture stdout string output. | `Console.WriteLine("Hello .NET 10!");` | `IsSuccess = true`, `Output = "Hello .NET 10!"`, `ExecutionTimeMs >= 0` |
| `TC-EXE-02` | `ExecuteAsync_EmptyOrWhitespaceCode_ReturnsFailureWithoutExecuting` | Reject empty or null script submissions before initializing the compiler. | `""`, `"   "`, `null` | `IsSuccess = false`, `Error` explains code cannot be empty |
| `TC-EXE-03` | `ExecuteAsync_ForbiddenKeywords_BlocksExecutionWithSecurityError` | Enforce keyword blacklist preventing unauthorized process, file, or socket execution. | `Process.Start`, `File.WriteAllText`, `Directory.CreateDirectory`, `Environment.Exit` | `IsSuccess = false`, `Error` contains security restriction notice, output is empty |
| `TC-EXE-04` | `ExecuteAsync_CompilationError_ReturnsCompilerDiagnostics` | Capture Roslyn CSharpScript compilation errors with exact diagnostic codes. | `int a = "invalid string"` (missing semicolon and type mismatch) | `IsSuccess = false`, `Error` contains CS compiler error code and position |
| `TC-EXE-05` | `ExecuteAsync_RuntimeDivisionByZeroException_CapturesAndReturnsDetails` | Intercept runtime unhandled exceptions within user code without crashing the host process. | Division by zero: `100 / divisor` | `IsSuccess = false`, `Error` identifies `DivideByZeroException` |
| `TC-EXE-06` | `ExecuteAsync_InfiniteLoop_TimesOutGracefully` | Terminate scripts exceeding the allocated timeout threshold ($300\text{ms}$ in test, $4000\text{ms}$ in production). | Long-running asynchronous delay exceeding timeout | `IsSuccess = false`, `IsTimeout = true`, `Error` indicates execution timeout |
| `TC-EXE-07` | `EvaluateChallengeAsync_AllMatchingCases_ReturnsAllPassed` | Compile solution class, inject parameterized inputs, and assert matching outputs. | `Solution.Add(a, b)` tested against cases `(1, 2) -> 3`, `(10, -5) -> 5` | `AllPassed = true`, `PassedTestsCount = 2`, `TotalTestsCount = 2` |
| `TC-EXE-08` | `EvaluateChallengeAsync_FailingTestCase_IdentifiesMismatchedOutput` | Compare actual vs expected outputs and flag failing test cases accurately. | Subtraction solution `a - b` tested against addition challenge | `AllPassed = false`, `PassedTestsCount = 0`, actual `"2"` vs expected `"8"` |

---

### 2.5. AI Tutor & Intelligent Interview Engine (`AiTutorServiceTests`)

| Test ID | Test Method | Objective / Scenario | Input Data | Expected Result |
| :--- | :--- | :--- | :--- | :--- |
| `TC-AIT-01` | `ChatAsync_LinqQuery_ReturnsStructuredLinqKnowledge` | Synthesize structured technical response explaining LINQ deferred execution in English and Vietnamese. | `"How does LINQ deferred execution work?"` | `ResponseMarkdown` contains LINQ concepts, code snippet provided, suggested follow-ups returned |
| `TC-AIT-02` | `ExplainErrorAsync_MissingSemicolon_ReturnsDiagnosticAndFix` | Parse C# compiler error code `CS1002` and generate actionable code remedy. | Error message `CS1002: ; expected` | `Success = true`, `ErrorCode = "CS1002"`, `HowToFix` provides correction |
| `TC-AIT-03` | `AnalyzeComplexityAsync_SingleLoop_ReturnsOOfN` | Perform static code analysis to infer algorithmic time and space complexity. | Method with single loop summing array elements | `Success = true`, `TimeComplexity = "O(n)"`, `SpaceComplexity = "O(1)"` |
| `TC-AIT-04` | `GenerateUnitTestAsync_ValidMethod_ProducesArrangeActAssertSuite` | Automatically synthesize an xUnit test suite following the AAA pattern for target method. | Class `Calculator` with method `Multiply(a, b)` | `Success = true`, `TestCode` contains `[Fact]`, `// Arrange`, `// Act`, `// Assert`, framework is `xUnit (.NET 10)` |
| `TC-AIT-05` | `EvaluateInterviewAnswerAsync_StrongAnswer_ReturnsHighTechnicalScore` | Evaluate candidate technical interview response across 3 dimensions (Technical, Clarity, Depth). | Async/await answer discussing non-blocking model, compiler state machine, and CancellationToken | `Success = true`, `OverallScore >= 70`, `Strengths` highlights state machine and non-blocking insights |

---

### 2.6. Integration & HTTP Endpoint Pipeline (`BasicEndpointTests`)

| Test ID | Test Method | Route Tested | Protocol / Method | Expected Status / Behavior |
| :--- | :--- | :--- | :--- | :--- |
| `TC-INT-01` | `Get_PublicEndpoints_ReturnSuccessAndCorrectContentType` | `/` | `GET` | `200 OK`, `Content-Type: text/html` |
| `TC-INT-02` | `Get_PublicEndpoints_ReturnSuccessAndCorrectContentType` | `/Streak` | `GET` | `200 OK`, `Content-Type: text/html` |
| `TC-INT-03` | `Get_PublicEndpoints_ReturnSuccessAndCorrectContentType` | `/chuoi-ngay-hoc` | `GET` | `200 OK` (Vietnamese SEO friendly alias route) |
| `TC-INT-04` | `Get_PublicEndpoints_ReturnSuccessAndCorrectContentType` | `/Playground` | `GET` | `200 OK`, Monaco editor container loaded |
| `TC-INT-05` | `Get_PublicEndpoints_ReturnSuccessAndCorrectContentType` | `/Tutorials` | `GET` | `200 OK`, Curriculum syllabus rendered |
| `TC-INT-06` | `Get_PublicEndpoints_ReturnSuccessAndCorrectContentType` | `/AiTutor` | `GET` | `200 OK`, AI Assistant workspace ready |
| `TC-INT-07` | `Get_PublicEndpoints_ReturnSuccessAndCorrectContentType` | `/Exam` | `GET` | `200 OK`, Certification exam list ready |
| `TC-INT-08` | `Get_PublicEndpoints_ReturnSuccessAndCorrectContentType` | `/Leaderboard` | `GET` | `200 OK`, Hall of Fame table rendered |
| `TC-INT-09` | `Post_StreakCheckIn_WhenUnauthenticated_IsProtectedBySecurity` | `/Streak/CheckIn` | `POST` | Redirect to `/Account/Login` (302) or `401 Unauthorized` |
| `TC-INT-10` | `Post_PlaygroundExecute_WithValidConsoleCode_ReturnsSuccessOutput` | `/Playground/Execute` | `POST` | `200 OK`, JSON `{ isSuccess: true, output: "Integration Test OK" }` |
| `TC-INT-11` | `Post_PlaygroundExecute_WithMaliciousCode_ReturnsBlockedError` | `/Playground/Execute` | `POST` | `200 OK`, JSON `{ isSuccess: false, error: "...prohibited for security reasons..." }` |
| `TC-INT-12` | `Post_AiTutorChat_ReturnsValidMarkdownExplanation` | `/AiTutor/Chat` | `POST` | `200 OK`, JSON response containing non-empty Markdown advice |

---

### 2.7. Microservice Execution Sandbox (`RoslynCodeRunnerEngineTests`)

| Test ID | Test Method | Objective / Scenario | Input Data | Expected Result |
| :--- | :--- | :--- | :--- | :--- |
| `TC-MIC-01` | `ExecuteAsync_SimpleConsolePrint_CapturesStandardOutput` | Execute C# script in decoupled microservice sandbox and capture standard output. | `Console.WriteLine("Microservice CodeRunner Active!");` | `IsSuccess = true`, `Output = "Microservice CodeRunner Active!"`, `IsTimeout = false` |
| `TC-MIC-02` | `ExecuteAsync_BlacklistedKeywords_RejectsWithSecurityError` | Enforce keyword blacklist blocking process creation, file I/O, and process exit. | `Process.Start`, `File.Delete`, `Environment.Exit` | `IsSuccess = false`, `Error` contains security restriction message |
| `TC-MIC-03` | `EvaluateChallengeAsync_ValidSolution_PassesAllTestCases` | Verify challenge judging across multiple public and hidden test cases. | `Solution.Multiply(a, b)` with inputs `(3, 4) -> 12`, `(-2, 5) -> -10` | `AllPassed = true`, `PassedTestsCount = 2`, `TotalTestsCount = 2` |
| `TC-MIC-04` | `ExecuteAsync_InfiniteExecution_TimesOutGracefully` | Ensure microservice timeout monitor cancels runaway loops deterministically. | Asynchronous delay exceeding timeout threshold ($300\text{ms}$) | `IsSuccess = false`, `IsTimeout = true`, `Error` contains timeout notice |

---

### 2.8. Gamification Microservice & Event Consumers (`GamificationServiceTests` & `ConsumerTests`)

| Test ID | Test Method | Objective / Scenario | Input Data | Expected Result |
| :--- | :--- | :--- | :--- | :--- |
| `TC-GMIC-01` | `GetUserStreakAsync_ReturnsEmptyStreakForNewUser` | Verify new user receives initialized 0-day streak with 3 days to first milestone. | Unregistered `userId` | `CurrentStreak = 0`, `DaysToNextMilestone = 3`, `IsCheckedInToday = false` |
| `TC-GMIC-02` | `CheckInTodayAsync_FirstTime_RecordsStreakAndAwardsXp` | Verify first daily check-in creates streak of 1 day and awards 10 XP in ledger. | Fresh learner `userId` | `IsSuccess = true`, `CurrentStreak = 1`, `XpEarned = 10` |
| `TC-GMIC-03` | `CheckInTodayAsync_ConsecutiveDay_IncrementsStreak` | Check-in on consecutive day increments streak count and calculates dynamic reward. | User checked in yesterday | `CurrentStreak = 2`, `XpEarned = 14` |
| `TC-GMIC-04` | `CheckInTodayAsync_SameDayDuplicate_ReturnsAlreadyCheckedIn` | Guard against multiple check-in requests on the same day. | User checked in earlier today | `IsSuccess = false`, `Message` indicates already checked in |
| `TC-GMIC-05` | `CheckInTodayAsync_MilestoneReached_AwardsMilestoneBadge` | Verify streak reaches milestone 3 and unlocks `streak-3` badge. | Consecutive 3rd day check-in | `NewlyUnlockedBadges` contains `streak-3` |
| `TC-GMIC-06` | `LessonCompletedConsumer_AwardsXpAndUnlocksBadge` | MassTransit consumer receives `LessonCompletedIntegrationEvent` and records XP ledger transaction. | `LessonCompletedIntegrationEvent` | User XP ledger incremented by event's `XpAwarded` |
| `TC-GMIC-07` | `ChallengeSolvedConsumer_AwardsXpAndUnlocksBadge` | MassTransit consumer receives `ChallengeSolvedIntegrationEvent` and unlocks `code-master` badge. | `ChallengeSolvedIntegrationEvent` | User XP ledger incremented, `code-master` badge awarded |

---

## 3. Exceptions & Error Handling Matrix

This matrix catalogs all system exceptions, their triggering scenarios, internal mitigations, and user-facing resolutions.

| Exception Type | Trigger Scenario | Subsystem / Layer | System Handling & Defense | HTTP Status / Return Model | Remediation / Recovery Action |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **`ArgumentException` / `ArgumentNullException`** | Null or whitespace C# code submitted to Playground; empty chat prompt submitted to AI Tutor. | `CodeExecutionService`, `AiTutorService` | Early parameter validation before compiler or LLM pipeline is invoked. | `200 OK` with `{ isSuccess: false, error: "Source code cannot be empty." }` | Prompt user in Monaco editor / chat UI to provide non-empty input. |
| **`SecurityException`** | Script contains prohibited system calls (`System.Diagnostics.Process`, `System.IO.File`, `Environment.Exit`). | `CodeExecutionService` (Sandbox Security Filter) | Regex and keyword blacklist validation prior to Roslyn AST parsing. Lock is never acquired for malicious code. | `200 OK` with `{ isSuccess: false, error: "Execution denied: Source code contains prohibited keywords..." }` | Inform user of sandbox constraints; recommend pure algorithmic constructs. |
| **`CompilationErrorException`** | Syntax errors, unresolved symbols, missing namespaces in user code. | Roslyn CSharpScript Compiler | Catches `CompilationErrorException`, maps compiler diagnostic line and column coordinates. | `200 OK` with `{ isSuccess: false, error: "Compilation error: [Line X, Col Y] CS1002..." }` | Highlight error line in Monaco Editor gutter; offer AI Tutor diagnostic fix button. |
| **`TimeoutException` / `OperationCanceledException`** | Infinite loops (`while(true)`), heavy recursive algorithms exceeding timeout limit ($4\text{s}$). | `CodeExecutionService` (`Task.WhenAny` Timeout Monitor) | Timeout task cancels the execution token, stops stopwatch, and deterministically releases semaphore lock in `finally`. | `200 OK` with `{ isSuccess: false, isTimeout: true, error: "Execution time exceeded the safe limit..." }` | Instruct learner to inspect loop termination conditions and recursion base cases. |
| **`DivideByZeroException`** | Mathematical runtime calculation error inside user script. | Roslyn Runtime Sandbox | Caught by generic runtime exception boundary; stdout buffer preserved. | `200 OK` with `{ isSuccess: false, error: "Runtime error: DivideByZeroException..." }` | Display call stack in console output panel. |
| **`NullReferenceException`** | Uninitialized object reference dereferenced in user code. | Roslyn Runtime Sandbox | Intercepted by exception handler; prevents crash of ASP.NET Core worker thread. | `200 OK` with `{ isSuccess: false, error: "Runtime error: NullReferenceException..." }` | Suggest null checking or C# nullable reference types (`?`). |
| **`UnauthorizedAccessException`** | Anonymous HTTP caller invokes `[Authorize]` endpoints (e.g. `/Streak/CheckIn`). | ASP.NET Core Identity & Authorization Middleware | Intercepted by cookie authentication scheme; prevents unauthenticated state modification. | `302 Redirect` to `/Account/Login?ReturnUrl=...` or `401 Unauthorized` | Redirect learner to login modal or sign-in page. |
| **`AntiforgeryValidationException`** | CSRF token missing or mismatch on POST actions. | ASP.NET Core AntiForgery Middleware | Rejects request before reaching controller action. | `400 Bad Request` | Refresh page to acquire valid anti-forgery token cookies. |
| **`DbUpdateConcurrencyException`** | Concurrent streak check-in or profile updates on the same account. | Entity Framework Core 10 | Optimistic concurrency token check; transaction rollback. | Handled gracefully with retry notice. | Inform user that state has already been synchronized. |
| **`SocketException` / `NpgsqlException`** | PostgreSQL container unavailable or network partition during startup. | Database Provider / Resilient Bootstrap (`Program.cs`) | Connection timeout test ($3\text{s}$); dynamic fallback to SQLite database (`dotnet_tutorials.db`). | System continues running; logs warning via `ILogger`. | Administrator launches `docker compose up -d postgres`. |

---

## 4. Continuous Integration (CI/CD) Workflow Specification

The automated testing pipeline is declared in `.github/workflows/ci.yml` and enforces strict quality gates on every Pull Request and branch push.

### Workflow Pipeline Stages:
```mermaid
flowchart LR
    A["1. Checkout Code\n(actions/checkout@v4)"] --> B["2. Setup .NET 10 SDK\n(actions/setup-dotnet@v4)"]
    B --> C["3. Restore Dependencies\n(web, UnitTests, IntegrationTests)"]
    C --> D["4. Release Compilation\n(dotnet build -c Release)"]
    D --> E["5. Unit Test Execution\n(dotnet test UnitTests)"]
    D --> F["6. Integration Test Execution\n(dotnet test IntegrationTests)"]
    E & F --> G["7. Collect XPlat Code Coverage\n(Coverlet)"]
    G --> H["8. Upload Test Artifacts\n(actions/upload-artifact@v4)"]

    classDef pipe fill:#18181b,stroke:#27272a,stroke-width:1px,color:#f4f4f5;
    class A,B,C,D,E,F,G,H pipe;
```

### CI Quality Thresholds:
- **Build Quality:** Zero compilation warnings/errors in Release mode.
- **Test Pass Rate:** **100% Pass Rate required** (`492/492` ecosystem: `434` `.NET` + `6` VS Code + `10` Playwright E2E + `42` Flutter).
- **Code Coverage Gate (CI Enforced):** Deduplicated line coverage **`>= 70%`** via `scripts/summarize-coverage.py --min-line-pct 70` across all `7/7` `.NET` test projects (`coverlet.collector 10.1.1` + `coverlet.runsettings` excluding `**/Migrations/*.cs`).
- **Architecture Boundary Gate:** `ArchitectureBoundaryTests` enforces zero EF Core / Web / persistence leaks in `*.Domain` and `*.Application` projects and byte-level parity between Docker & Helm Grafana dashboards.
- **Artifact Retention:** 14-day retention for test run logs, Cobertura XMLs, and coverage summaries.

---

## 5. Measured Code Coverage & Local MVP Benchmarks (`2026-12-28`, Phase 56A)

### Deduplicated `.NET 10` Coverage (`7/7` test projects, `19` assemblies, `**/Migrations/*.cs` excluded)

| Assembly | Lines Covered / Total | Line % | Branches Covered / Total | Branch % |
| :--- | :---: | :---: | :---: | :---: |
| `NET-Tutos.AiTutor.API` | 171 / 221 | **77.4%** | 0 / 8 | 0.0% |
| `NET-Tutos.AiTutor.Application` | 137 / 182 | **75.3%** | 0 / 0 | 0.0% |
| `NET-Tutos.AiTutor.Domain` | 120 / 124 | **96.8%** | 77 / 83 | **92.8%** |
| `NET-Tutos.AiTutor.Infrastructure` | 320 / 493 | **64.9%** | 113 / 283 | 39.9% |
| `NET-Tutos.BuildingBlocks.Common` | 702 / 850 | **82.6%** | 215 / 328 | 65.5% |
| `NET-Tutos.BuildingBlocks.EventBus` | 200 / 256 | **78.1%** | 32 / 60 | 53.3% |
| `NET-Tutos.Catalog.Application` | 68 / 86 | **79.1%** | 0 / 0 | 0.0% |
| `NET-Tutos.Catalog.Domain` | 64 / 73 | **87.7%** | 23 / 28 | 82.1% |
| `NET-Tutos.Catalog.Infrastructure` | 126 / 126 | **100.0%** | 27 / 38 | 71.1% |
| `NET-Tutos.CodeRunner.API` | 71 / 121 | **58.7%** | 0 / 8 | 0.0% |
| `NET-Tutos.CodeRunner.Application` | 28 / 47 | **59.6%** | 0 / 0 | 0.0% |
| `NET-Tutos.CodeRunner.Domain` | 118 / 121 | **97.5%** | 28 / 30 | **93.3%** |
| `NET-Tutos.CodeRunner.Infrastructure` | 352 / 502 | **70.1%** | 146 / 214 | 68.2% |
| `NET-Tutos.Gamification.API` | 140 / 264 | **53.0%** | 11 / 42 | 26.2% |
| `NET-Tutos.Gamification.Application` | 256 / 322 | **79.5%** | 42 / 60 | **70.0%** |
| `NET-Tutos.Gamification.Domain` | 110 / 120 | **91.7%** | 35 / 36 | **97.2%** |
| `NET-Tutos.Gamification.Infrastructure` | 203 / 259 | **78.4%** | 16 / 22 | 72.7% |
| `NET-Tutos.YarpGateway` | 212 / 271 | **78.2%** | 22 / 68 | 32.4% |
| `web` | 34,383 / 42,662 | **80.6%** | 5,292 / 13,489 | 39.2% |
| **TOTAL (deduped)** | **37,781 / 47,100** | **80.2%** | **6,079 / 14,797** | **41.1%** |

*(Generated via `python scripts/summarize-coverage.py --results-dir ./TestResults` with `coverlet.runsettings`. Excluding generated `**/Migrations/*.cs` lifted `Gamification.Infrastructure` from `17.4%` back to its true handwritten **`78.4%`** and brought overall deduped line coverage to **`80.0%`**. Domain branch tests lifted `AiTutor.Domain` to **`92.8%`**, `Gamification.Domain` to **`83.3%`**, and `CodeRunner.Domain` to **`76.7%`**, and caught a real missing `IEquatable<ValueObject>`/`operator ==` bug in `AiTutor.Domain.Common.ValueObject`.)*

### Live 13-Container Docker MVP Benchmark (`http://127.0.0.1:5000` via YARP)

Measured at **`2026-12-27T17:05:54.081Z`** on **12 vCPU (12th Gen Intel Core i5-12400F), 31.8 GB RAM, Node v22.14.0** using `node scripts/bench-local.mjs`:

| Scenario | Req (Conc) | Warmup (ms) | RPS | Error % | p50 (ms) | p95 (ms) | p99 (ms) |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| Gateway `/healthz` | 40 (8) | 37.22 | **866.50** | 0% | 6.12 | **17.42** | 18.20 |
| Web SSR `/?culture=en` | 40 (8) | 490.45 | **182.13** | 0% | 32.07 | **72.78** | 74.64 |
| API `/api/mobile/tutorials?culture=en` | 40 (8) | 40.64 | **616.65** | 0% | 11.78 | **16.68** | 19.94 |
| SQL Sandbox `/api/sql/execute` | 40 (8) | 44.51 | **868.90** | 0% | 8.38 | **13.75** | 15.56 |
| Roslyn Runner `/Playground/Execute` *(cold unique)* | 4 (1) | 0 | **1.00** | 0% | 951.02 | **1,138.96** | 1,138.96 |
| Roslyn Runner `/Playground/Execute` *(warm Redis cache)* | 12 (4) | 954.63 | **745.98** | 0% | 4.03 | **7.89** | 7.89 |
| API `/api/leaderboard?limit=10` *(post-fix)* | 40 (8) | 106.18 | **510.09** | 0% | 13.38 | **20.66** | 23.55 |
| Prometheus `/metrics` | 20 (4) | 1.94 | **2,220.96** | 0% | 1.65 | **2.26** | 2.28 |

- **Benchmark-driven fix (`LeaderboardService.cs`):** Replacing the 5-way Cartesian `.Include()` query with SQL projection + single badge lookup boosted `/api/leaderboard?limit=10` from **`48.42 RPS` (`p50 152.96 ms`, `p95 198.22 ms`, `p99 203.88 ms`) → `481.50–510.09 RPS` (`p50 13.38–14.26 ms`, `p95 20.66–21.22 ms`) — `~10×` throughput, `-89%` p95 latency**.
- **Strangler Fig fallback verified:** Automated via `StranglerFigFallbackTests` (`IntegrationTests`, dead `Services:Catalog:Url` → `HTTP 200` on `/api/mobile/tutorials?culture=en` and `/api/mobile/roadmap?culture=en`) and live Docker stop test.
- **Observability verified live:** Prometheus `7/7` targets `UP`, `5/5` alert rules `health=ok`, Redis L1/L2 & TTS cache hit ratio panels green with proper `red/yellow/green` thresholds (`100%` during idle post-warm checks), Grafana `nettutos-overview` (`12` panels), Tempo OTLP trace tags populated (`correlation.id`, `68,681` bytes inspected).

---

## 6. Local Developer Execution Guide

Developers can run and measure the full **492-test** ecosystem (`434` `.NET` + `6` VS Code + `10` Playwright E2E + `42` Flutter in `NET-Tutos-Mobile`) locally:

### Run All `.NET 10` Tests with Deduplicated Coverage:
```powershell
./scripts/nettutos.ps1 test
# Or collect full Cobertura XML + summary:
dotnet test NET-Tutos.slnx --configuration Release --collect:"XPlat Code Coverage" --results-directory ./TestResults
python scripts/summarize-coverage.py --results-dir ./TestResults --min-line-pct 70
```

### Run Local Benchmark & Playwright E2E Against Docker Compose (`:5000`):
```powershell
docker compose up -d --build
node scripts/bench-local.mjs --base-url http://127.0.0.1:5000 --concurrency 8 --requests 40 --runner-requests 12
Push-Location tests/e2e; $env:BASE_URL = "http://127.0.0.1:5000"; npx playwright test; Pop-Location
```

### Run VS Code Extension TypeScript Tests:
```powershell
npm --prefix extensions/vscode-atus run lint
npm --prefix extensions/vscode-atus test   # 6 tests (AtusClient & reviewMapper)
```
