# FocusPulse

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20macOS%20%7C%20Linux-lightgrey.svg)](https://github.com)
[![Architecture](https://img.shields.io/badge/Architecture-x64%20%7C%20x86%20%7C%20ARM64-green.svg)](https://github.com)

A modern, glassmorphic desktop focus & activity companion. Native Win32 tracking engine for Windows (`x64`, `x86`, `ARM64`) plus a zero-dependency Python 3 companion for macOS/Linux. 100% local, no telemetry, no accounts.

---

## Core Features

- **Native activity tracking** — dedicated background worker thread; ignores its own PID so the HUD never hijacks your session; resolves UWP child PIDs (`ApplicationFrameHost`).
- **Flow sprints & Pomodoro** — 25/50m deep-work intervals, short/long breaks, linked focus targets, completion chimes.
- **Automated classification** — apps & browser tabs classified as Focus Work / General / Distraction.
- **Focus score, streak, weekly matrix, wellness coach** — real-time flow score, 7-day streak, hourly work matrix, 50-minute break reminders.
- **Weekly / Monthly dashboard** — Timeline tab dashboard with total active/focus, average focus per day, best day, goal days, period score, daily bars, and day-by-day breakdown (Reports tab in the Python HUD).
- **Theming** — light/dark × 9 *low-chroma* accent palettes (Calm Azure, Soft Iris, Moss, Amber Clay, Dusty Rose, Graphite + audience picks Pop Coral for young/creatives, Scholar Teal for students, Navy Steel for business), compact/cards density, mini Dynamic-Island HUD, system tray, concentric activity rings HUD. Restraint rules: no emoji icons, one accent per view, semantic color lives in text not fills.
- **Privacy** — all data in `%LOCALAPPDATA%\FocusPulse\`; Privacy Shield masks window titles; Pause halts tracking.

## Quick Start

### Windows (native)
```
powershell.exe -ExecutionPolicy Bypass -File .\build.ps1   # builds x64/x86/ARM64 to bin\ (small, zero-dependency exes)
bin\FocusPulse-x64.exe
```
Or double-click `run.bat` (auto-detects architecture).

Optional modern toolchain (same source): `dotnet build FocusPulse.csproj -c Release` (net10.0-windows, WPF, dark DWM chrome). Unit tests run with `dotnet run --project tests\DaySummaryTests.csproj -c Release` and `dotnet run --project tests\JsonShimCheck.csproj -c Release`.

### macOS / Linux
```bash
chmod +x run.sh
./run.sh   # pure Python 3, no pip installs
```

## Publishing

- Windows: `store/FocusPulseInstaller.iss` (Inno Setup), `store/AppxManifest.xml` (MSIX), `store/STORE_PUBLISHING_GUIDE.md`.
- GitHub CI/CD: `.github/workflows/build-and-release.yml` (see `GITHUB_PUBLISHING_GUIDE.md`) — tag `v2.0.0` and push to build & release all binaries.

## Project Layout

```
Activitywatch/
├── build.ps1, run.bat, run.sh
├── README.md · PRODUCT_SPECIFICATION.md · SYSTEM_ARCHITECTURE.md · OPERATOR_RUNBOOK.md
├── FocusPulse.csproj    # net10.0-windows SDK project (WPF + WinForms); optional modern dev toolchain
├── src/                    # C# / WPF (NativeMethods, RingGauge, ActivityEngine, FocusPulseModels,
│   │   FocusPulseStyles, JavaScriptSerializerShim, MainWindow, App, SyncClient, app.manifest)
├── tests/                  # runnable C# unit tests + JSON shim checks (dotnet run)
├── crossplatform/focuspulse.py   # Python companion + local web HUD
├── store/                  # Inno Setup, MSIX manifest, assets, publishing guide
├── widgets/                # Windows 11 Widget Board integration
└── .github/workflows/      # build-and-release CI
```

## Controls

- `Ctrl+1..5` → Overview / Focus / Timeline / Reports / Settings · `Ctrl+M` → mini HUD · `Ctrl+F` → search · `Esc` → hide to tray
- Tray: start sprint, pause/resume, privacy shield, always-on-top, exit

Details: `SYSTEM_ARCHITECTURE.md` (engine), `PRODUCT_SPECIFICATION.md` (spec), `OPERATOR_RUNBOOK.md` (ops).
