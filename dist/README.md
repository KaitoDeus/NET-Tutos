# NET-Tutos Release Artifacts & Distribution Paths

> **Note:** Legacy Phase 28 prebuilt binaries (`dist/mobile/NET-Tutos-v1.0.0-Signed.apk`, `dist/vscode/vscode-atus-0.1.0.vsix`, and `dist/helm/nettutos-1.0.0.tgz`) were retired in **Phase 50** to keep the repository lightweight and avoid stale frozen artifacts.

## 1. Android Mobile App (Flutter / Dart)

- **Repository:** [`KaitoDeus/NET-Tutos-Mobile`](https://github.com/KaitoDeus/NET-Tutos-Mobile) (linked at `mobile-flutter/`)
- **Permanent Release APK:** Download `net-tutos-mobile-v1.0.1.apk` from [GitHub Releases (`v1.0.1`)](https://github.com/KaitoDeus/NET-Tutos-Mobile/releases/tag/v1.0.1) (auto-published on `v*.*.*` tags via `.github/workflows/release.yml`).
- **Install via ADB:**
  ```powershell
  adb install net-tutos-mobile-v1.0.1.apk
  ```

## 2. VS Code Extension (`v0.2.0`)

- **Source:** [`extensions/vscode-atus/`](../extensions/vscode-atus)
- **Build & Test Locally:**
  ```powershell
  cd extensions/vscode-atus
  npm ci
  npm run lint && npm test
  ```

## 3. Kubernetes Helm Chart

- **Source Chart:** [`deploy/helm/nettutos/`](../deploy/helm/nettutos) (includes PVCs, `$labels`, `CodeRunner.Worker`, Grafana dashboards, and Cert-Manager TLS templates).
- **Validate Locally:**
  ```powershell
  helm lint --strict deploy/helm/nettutos
  ```
