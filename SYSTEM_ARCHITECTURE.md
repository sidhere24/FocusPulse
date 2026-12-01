# FocusPulse: System Architecture & Native Windows Engine

FocusPulse is an autonomous, privacy-first desktop focus HUD. All data stays local in `%LOCALAPPDATA%\FocusPulse\`; there is no telemetry, no cloud, and no accounts.

## Engineering Principles

1. **Zero-overhead native execution** — clean C# with direct Win32 interop (`user32.dll`, `kernel32.dll`). Under 30 MB RAM, near 0% CPU at idle.
2. **24/7 independent tracking thread** — tracking is decoupled from the UI thread, so it keeps running when the window is hidden, minimized, or behind full-screen apps.
3. **Multi-architecture native support** — `x64`, `x86`, and `ARM64`, built with `csc.exe` via `build.ps1` (see "Multi-Architecture Compilation" below). Window chrome uses DWM (`DwmSetWindowAttribute`) for dark-mode caption + native rounded corners; DWM backdrops are intentionally not used (conflict with WPF layered transparency).

## High-Level Data Flow

```
Desktop apps
  │ foreground changes / hardware input
  ▼
Win32 subsystem (user32/kernel32)
  │ GetForegroundWindow()  │ GetLastInputInfo()
  ▼                          ▼
FocusPulse Activity Engine   ←  dedicated background worker
  │ foreground app & PID resolution   │ idle detection
  │ UWP child-PID extraction          │ flow score & Pomodoro
  │ local persistence (%LOCALAPPDATA%)
  ▼
Glassmorphic HUD (Overview · Focus · Timeline · Reports · Settings · Mini Island · Tray)
```

## Low-Level Win32 Mechanics (implemented in `src/NativeMethods.cs`, `src/ActivityEngine.cs`)

**Foreground identification** — `GetForegroundWindow()` returns the focused top-level window handle.

**Title & process image resolution** — `GetWindowThreadProcessId(hwnd, &pid)`, then `OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, ...)` (`0x1000`) so non-elevated users can query elevated processes, then `QueryFullProcessImageNameW` to get the binary path. See `ActivityEngine.QueryProcessBinary`.

**UWP child windows** — modern UWP apps run inside `ApplicationFrameHost.exe`. The engine enumerates child windows via `EnumChildWindows` to extract the real child PID (e.g. `CalculatorApp.exe`, `SystemSettings.exe`). See `ActivityEngine.FindUwpChildPid`.

**Hardware inactivity / away detection** — `GetLastInputInfo()` plus the tick count; idle if `idleMs >= 180,000` (3 min). The idle calculation is wrap-safe across the ~49.7-day `TickCount` rollover. See `ActivityEngine.Tick`.

**Self-focus filtering** — when the foreground PID equals the engine's own PID (or the binary name contains FocusPulse/ActivityWatch/Widget), the engine keeps the current work session instead of hijacking it.

**Persistence** — `day_metrics.json`, `tasks.json`, `history.json`, `history_details.json`, `pulse_config.json` in `%LOCALAPPDATA%\FocusPulse\`; written on each tick cadence and on window close. `history_details.json` powers the Reports dashboard and is additive to `history.json`.

## Multi-Architecture Compilation

FocusPulse ships both toolchain paths for the same source:

1. **`build.ps1` → `csc.exe` (primary, what releases ship).** Produces tiny (~180–200 KB), zero-dependency, self-explanatory executables without requiring users to install a .NET SDK. `x64`/`x86` use `/platform:x64|x86`; the `ARM64` binary is `anycpu` (legacy csc has no ARM64 target) and runs on ARM64 via the x86/AMD64 emulation layer.
2. **`FocusPulse.csproj` (net10.0-windows, optional developer toolchain).** Same source via the .NET SDK — `UseWPF` + `UseWindowsForms`, `JavaScriptSerializerShim` backs the legacy serialization contract, IDE-debuggable, and CI-gated before binaries are produced.

Source files: `NativeMethods.cs` (P/Invoke), `ActivityEngine.cs` (tracking engine), `FocusPulseModels.cs` (data models), `FocusPulseStyles.cs` (theming), `MainWindow.cs` (UI), `App.cs` (entry + single-instance mutex), `SyncClient.cs` (optional local-only ActivityWatch probe — status indicator only, never replaces FocusPulse metrics).
