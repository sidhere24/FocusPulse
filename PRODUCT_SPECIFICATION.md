# FocusPulse: Product Specification

## Vision

Real-time focus awareness for developers and power users — inspired by Linear, Raycast, and Apple Dynamic Island. Tracks what you're doing, scores your flow, coaches pacing, and stays entirely local and private.

## Core Pillars

### 1. Real-Time Deep Flow Score (0–100)

Quality over quantity.

```
Focus Score = (Focus Work Seconds / Total Active Seconds × 100)
              − Context-Switch Penalty − Distraction Penalty
```

- Context switches/hour: `<40` calm · `40–80` moderate · `>80` fragmented (penalized).
- Distraction share penalizes the score directly.
- Short-circuit: under 45 active seconds → score 100 (avoids noise on tiny samples).
- Display: `🏆 Deep Focus Flow` (80–100) · `⚡ Solid Productivity` (60–79) · `🛑 High Fragmentation` (<40).

### 2. Flow Sprints (Pomodoro)

Presets: `25m Focus`, `50m Deep`, `5m Break`, `15m Long`. 4-cycle Pomodoro (focus → short break ×3 → long break). Linked focus targets tie sprints to tasks; completion chime plays on finish; distraction detected during a sprint increments the alert counter.

### 3. Automated Classification

| Class | Examples |
|---|---|
| Focus Work | VS Code, Cursor, Windsurf, Visual Studio, Terminal, PowerShell, Git, PyCharm, Obsidian, Notion, Figma, Excel, GitHub/Stack Overflow/ChatGPT/Claude/Gemini browser tabs |
| General | File Explorer, Windows Settings, Task Manager, Slack, Teams, Calculator |
| Distraction | Steam, Netflix, Spotify, VLC, games; YouTube/Reddit/Twitter/Twitch entertainment tabs |

Browser tabs are sub-tracked by domain (e.g. `chrome.exe:GitHub`) and classified by tab content.

### 4. Daily Focus Target

Progress bar toward a configurable daily focus goal (default 4h). Workspace tagging aggregates metrics per `[Development|Engineering|Design|Research|Personal]`.

### 5. Wellness Coach

Tracks continuous screen time. Resets on real breaks (≥2 min idle). Alerts at 50 minutes of uninterrupted work with Dismiss / Snooze 10m.

### 6. Chronological Work Matrix

Hour-by-hour active duration and focus density, 8 AM–8 PM, plus 7-day streak and weekly consistency bars.

### 6b. Weekly / Monthly Dashboard

Timeline tab dashboard (Reports tab in the Python HUD) with Weekly (7d) / Monthly (30d) toggle: period totals (total active, total focus), average focus per day, best day, goal days met (vs daily goal), period flow score, focus-hours bar chart, and day-by-day breakdown (active, focus, focus %). Per-day records persist in `history_details.json` (additive to `history.json`).

### 7. Privacy & Pause

One-click Pause halts tracking. Privacy Shield masks window titles as `"Private Workspace"`. Everything stays on the local PC.

### 8. Theming & Layout

Light/Dark × 9 **low-chroma** accent palettes: Calm Azure, Soft Iris, Moss, Amber Clay, Dusty Rose, Graphite, plus **Pop Coral** (young/creative consumers), **Scholar Teal** (students), **Navy Steel** (business users) — desaturated to ~30–40% chroma so the UI reads calm rather than neon. Restraint rules: monochrome geometric glyphs instead of emoji, one accent per view, semantic colour carried by text not by saturated fills, neutral badge surfaces. Compact vs Cards density. Full Dashboard or Mini Island HUD. System tray.

## Source Mapping

`PRODUCT_SPECIFICATION.md` describes intent; `SYSTEM_ARCHITECTURE.md` describes the engine; `src/` is the implementation.
