<#
.SYNOPSIS
    NET-Tutos Master Control Kit & Lifecycle CLI.
.DESCRIPTION
    Central lifecycle CLI for NET-Tutos (.NET 10 / C# 14, 29 projects).
    Supports: status, up, down, mobile, test, backup, restore, pack, help.
.EXAMPLE
    ./scripts/nettutos.ps1 status
    ./scripts/nettutos.ps1 up local
    ./scripts/nettutos.ps1 mobile
    ./scripts/nettutos.ps1 test
    ./scripts/nettutos.ps1 backup
    ./scripts/nettutos.ps1 pack
#>

param (
    [Parameter(Position = 0)]
    [ValidateSet("status", "up", "down", "mobile", "test", "backup", "restore", "pack", "help")]
    [string]$Command = "status",

    [Parameter(Position = 1)]
    [string]$Target = "local",

    [int]$Port = 5262
)

$ErrorActionPreference = "Continue"

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path

function Print-Banner {
    Write-Host "=================================================================" -ForegroundColor Cyan
    Write-Host "   NET-TUTOS MASTER CONTROL KIT & LIFECYCLE CLI                  " -ForegroundColor Cyan
    Write-Host "   .NET 10.0 / C# 14 | 29 Projects | 363 + 39 Flutter Tests      " -ForegroundColor DarkCyan
    Write-Host "=================================================================" -ForegroundColor Cyan
}

function Show-Help {
    Print-Banner
    Write-Host @"
Supported commands:
  ./scripts/nettutos.ps1 status          - Check ports, containers, pods, and live release artifacts
  ./scripts/nettutos.ps1 up [mode]       - Start stack (mode: local [default], docker, k8s, aspire)
  ./scripts/nettutos.ps1 down [target]   - Stop stack (target: all [default], local, docker)
  ./scripts/nettutos.ps1 mobile          - Show launch instructions for the NET-Tutos-Mobile Flutter submodule
  ./scripts/nettutos.ps1 test            - Run .NET solution tests (348), VS Code extension tests (6), and Helm lint
  ./scripts/nettutos.ps1 backup          - Copy the local SQLite database to data/backups/
  ./scripts/nettutos.ps1 restore         - Restore the local SQLite database from the latest backup
  ./scripts/nettutos.ps1 pack            - Package VS Code extension (.vsix) and Helm chart (.tgz) into dist/
"@
}

function Run-Status {
    Print-Banner
    Write-Host "`n[1] Ports & Web BFF:" -ForegroundColor Green
    foreach ($p in @(5000, 5002, 5004, 5006, 5008, 5262, 5432, 6379, 9090, 3000)) {
        $binding = netstat -ano | Select-String ":$p\s" | Select-Object -First 1
        if ($binding) {
            Write-Host "  - Port $p : ACTIVE" -ForegroundColor Green -NoNewline
            Write-Host " ($($binding.ToString().Trim()))" -ForegroundColor DarkGray
        } else {
            Write-Host "  - Port $p : Inactive" -ForegroundColor DarkGray
        }
    }

    Write-Host "`n[2] Docker Containers:" -ForegroundColor Green
    $dockerCheck = where.exe docker 2>$null
    if ($dockerCheck) {
        $containers = docker ps --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}" 2>$null
        if ($containers) {
            $containers | ForEach-Object { Write-Host "  $_" -ForegroundColor DarkGreen }
        } else {
            Write-Host "  No containers running or Docker Desktop is stopped." -ForegroundColor Yellow
        }
    }

    Write-Host "`n[3] Kubernetes Pods:" -ForegroundColor Green
    $kubectlCheck = where.exe kubectl 2>$null
    if ($kubectlCheck) {
        $pods = kubectl get pods --no-headers 2>$null
        if ($pods) {
            $pods | ForEach-Object { Write-Host "  $_" -ForegroundColor DarkCyan }
        } else {
            Write-Host "  Unable to reach a Kubernetes cluster." -ForegroundColor DarkGray
        }
    }

    Write-Host "`n[4] Companion Flutter Submodule (mobile-flutter/):" -ForegroundColor Green
    $flutterPubspec = Join-Path $repoRoot "mobile-flutter/pubspec.yaml"
    if (Test-Path $flutterPubspec) {
        Write-Host "  - mobile-flutter/ : INITIALIZED (KaitoDeus/NET-Tutos-Mobile)" -ForegroundColor Green
    } else {
        Write-Host "  - mobile-flutter/ : NOT INITIALIZED (run: git submodule update --init --recursive)" -ForegroundColor Yellow
    }

    Write-Host "`n[5] Chart & Package Artifacts:" -ForegroundColor Green
    $artifacts = @(
        "deploy/helm/nettutos/Chart.yaml",
        "extensions/vscode-atus/package.json",
        "dist/vscode/vscode-atus-0.2.0.vsix",
        "dist/helm/nettutos-1.0.0.tgz"
    )
    foreach ($a in $artifacts) {
        $full = Join-Path $repoRoot $a
        if (Test-Path $full) {
            $len = (Get-Item $full).Length
            $lenStr = if ($len -gt 1MB) { "$([math]::Round($len/1MB, 1)) MB" } else { "$([math]::Round($len/1KB, 1)) KB" }
            Write-Host "  - $a : [PRESENT] ($lenStr)" -ForegroundColor Green
        } else {
            Write-Host "  - $a : [NOT BUILT]" -ForegroundColor Yellow
        }
    }
}

function Run-Up {
    Print-Banner
    switch ($Target.ToLower()) {
        "docker" {
            Write-Host "`n-> Starting Docker Compose stack..." -ForegroundColor Green
            docker compose -f (Join-Path $repoRoot "docker-compose.yml") up -d
        }
        "k8s" {
            Write-Host "`n-> Deploying Helm chart to Kubernetes..." -ForegroundColor Green
            helm upgrade --install nettutos (Join-Path $repoRoot "deploy/helm/nettutos") --namespace default
        }
        "aspire" {
            Write-Host "`n-> Starting .NET Aspire AppHost orchestration..." -ForegroundColor Green
            dotnet run --project (Join-Path $repoRoot "src/Orchestration/NET-Tutos.AppHost/NET-Tutos.AppHost.csproj")
        }
        default {
            Write-Host "`n-> Starting Web BFF on port $Port..." -ForegroundColor Green
            $webProj = Join-Path $repoRoot "src/Presentation/Web/web.csproj"
            $pidFile = Join-Path $repoRoot ".nettutos-web.pid"
            $proc = Start-Process powershell -PassThru -ArgumentList "-NoExit", "-Command", "dotnet run --project `"$webProj`" --no-launch-profile --urls `"http://127.0.0.1:$Port`""
            $proc.Id | Set-Content -Path $pidFile -Encoding ascii
            Write-Host "-> Launched Web BFF window (PID $($proc.Id)). Opening browser..."
            Start-Sleep -Seconds 3
            Start-Process "http://127.0.0.1:$Port"
        }
    }
}

function Run-Down {
    Print-Banner
    Write-Host "`n-> Stopping processes and containers..." -ForegroundColor Yellow
    if ($Target -eq "docker" -or $Target -eq "all") {
        docker compose -f (Join-Path $repoRoot "docker-compose.yml") down 2>$null
    }
    if ($Target -eq "local" -or $Target -eq "all") {
        $pidFile = Join-Path $repoRoot ".nettutos-web.pid"
        if (Test-Path $pidFile) {
            $savedPid = (Get-Content $pidFile -ErrorAction SilentlyContinue | Select-Object -First 1).Trim()
            if ($savedPid -match '^\d+$') {
                Stop-Process -Id ([int]$savedPid) -Force -ErrorAction SilentlyContinue
            }
            Remove-Item $pidFile -Force -ErrorAction SilentlyContinue
        }

        $portOwners = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess -Unique
        foreach ($ownerPid in $portOwners) {
            $owner = Get-CimInstance Win32_Process -Filter "ProcessId=$ownerPid" -ErrorAction SilentlyContinue
            if ($owner -and ($owner.Name -eq "web.exe" -or $owner.CommandLine -match "src[\\/]Presentation[\\/]Web[\\/]web\.csproj")) {
                Stop-Process -Id $ownerPid -Force -ErrorAction SilentlyContinue
            }
        }
    }
    Write-Host "-> Done." -ForegroundColor Green
}

function Run-Mobile {
    Print-Banner
    Write-Host "`nThe mobile client moved to the standalone Flutter repo: https://github.com/KaitoDeus/NET-Tutos-Mobile" -ForegroundColor Cyan
    $flutterDir = Join-Path $repoRoot "mobile-flutter"
    $flutterPubspec = Join-Path $flutterDir "pubspec.yaml"
    if (-not (Test-Path $flutterPubspec)) {
        Write-Host "Initialize the submodule first:" -ForegroundColor Yellow
        Write-Host "  git submodule update --init --recursive" -ForegroundColor White
    } else {
        Write-Host "Run from mobile-flutter/:" -ForegroundColor Green
        Write-Host "  cd mobile-flutter" -ForegroundColor White
        Write-Host "  flutter pub get" -ForegroundColor White
        Write-Host "  flutter run --dart-define=API_BASE_URL=http://10.0.2.2:$Port" -ForegroundColor White
    }
}

function Run-Test {
    Print-Banner
    Write-Host "`n[Running NET-Tutos quality gates (348 .NET + 6 VS Code + Helm lint)]..." -ForegroundColor Green

    $allPassed = $true
    Write-Host "-> dotnet test NET-Tutos.slnx (Release)... " -NoNewline
    dotnet test (Join-Path $repoRoot "NET-Tutos.slnx") --configuration Release --nologo -v minimal
    if ($LASTEXITCODE -eq 0) {
        Write-Host "PASSED" -ForegroundColor Green
    } else {
        Write-Host "FAILED" -ForegroundColor Red
        $allPassed = $false
    }

    Write-Host "-> VS Code Extension Atus (lint + test)... " -NoNewline
    npm --prefix (Join-Path $repoRoot "extensions/vscode-atus") run lint 2>&1 | Out-Null
    $lintOk = $LASTEXITCODE -eq 0
    npm --prefix (Join-Path $repoRoot "extensions/vscode-atus") test 2>&1 | Out-Null
    if ($lintOk -and $LASTEXITCODE -eq 0) {
        Write-Host "PASSED" -ForegroundColor Green
    } else {
        Write-Host "FAILED" -ForegroundColor Red
        $allPassed = $false
    }

    Write-Host "-> Helm Chart Lint... " -NoNewline
    if (Get-Command helm -ErrorAction SilentlyContinue) {
        helm lint (Join-Path $repoRoot "deploy/helm/nettutos") --strict 2>&1 | Out-Null
        if ($LASTEXITCODE -eq 0) {
            Write-Host "PASSED" -ForegroundColor Green
        } else {
            Write-Host "FAILED" -ForegroundColor Red
            $allPassed = $false
        }
    } else {
        Write-Host "SKIPPED (helm not installed locally; validated in GitHub Actions)" -ForegroundColor Yellow
    }

    if ($allPassed) {
        Write-Host "`n>>> QUALITY GATES PASSED (run Playwright E2E in tests/e2e and flutter test in mobile-flutter/ for full 402/402) <<<" -ForegroundColor Green
    } else {
        Write-Host "`n>>> QUALITY GATE FAILURE <<<" -ForegroundColor Red
        exit 1
    }
}

function Run-Backup {
    Print-Banner
    $sourceDb = Join-Path $repoRoot "src/Presentation/Web/dotnet_tutorials.db"
    if (-not (Test-Path $sourceDb)) {
        Write-Host "Database not found at $sourceDb." -ForegroundColor Red
        return
    }
    $backupDir = Join-Path $repoRoot "data/backups"
    New-Item -ItemType Directory -Force -Path $backupDir | Out-Null
    $stamp = Get-Date -Format "yyyyMMdd-HHmmss"
    $destDb = Join-Path $backupDir "dotnet_tutorials_$stamp.db"
    Copy-Item $sourceDb $destDb -Force
    Write-Host "-> Backed up database to $destDb" -ForegroundColor Green
}

function Run-Restore {
    Print-Banner
    $backupDir = Join-Path $repoRoot "data/backups"
    $latest = Get-ChildItem -Path $backupDir -Filter "dotnet_tutorials_*.db" -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (-not $latest) {
        Write-Host "No backups found in $backupDir. Run ./scripts/nettutos.ps1 backup first." -ForegroundColor Red
        return
    }
    $targetDb = Join-Path $repoRoot "src/Presentation/Web/dotnet_tutorials.db"
    Copy-Item $latest.FullName $targetDb -Force
    Write-Host "-> Restored $targetDb from $($latest.FullName)" -ForegroundColor Green
}

function Run-Pack {
    Print-Banner
    Write-Host "`n[Packaging release artifacts into dist/ (gitignored)]..." -ForegroundColor Green
    New-Item -ItemType Directory -Force -Path (Join-Path $repoRoot "dist/vscode"), (Join-Path $repoRoot "dist/helm") | Out-Null

    Write-Host "-> Packaging VS Code Extension (.vsix)..." -ForegroundColor Cyan
    Push-Location (Join-Path $repoRoot "extensions/vscode-atus")
    npx --yes @vscode/vsce package --no-dependencies --allow-missing-repository -o ../../dist/vscode/vscode-atus-0.2.0.vsix 2>&1 | Out-Null
    Pop-Location
    Write-Host "   OK: dist/vscode/vscode-atus-0.2.0.vsix" -ForegroundColor Green

    if (Get-Command helm -ErrorAction SilentlyContinue) {
        Write-Host "-> Packaging Kubernetes Helm Chart (.tgz)..." -ForegroundColor Cyan
        helm package (Join-Path $repoRoot "deploy/helm/nettutos") -d (Join-Path $repoRoot "dist/helm") 2>&1 | Out-Null
        Write-Host "   OK: dist/helm/" -ForegroundColor Green
    } else {
        Write-Host "   SKIPPED Helm package (helm CLI not installed)" -ForegroundColor Yellow
    }
}

switch ($Command.ToLower()) {
    "status"  { Run-Status }
    "up"      { Run-Up }
    "down"    { Run-Down }
    "mobile"  { Run-Mobile }
    "test"    { Run-Test }
    "backup"  { Run-Backup }
    "restore" { Run-Restore }
    "pack"    { Run-Pack }
    default   { Show-Help }
}
