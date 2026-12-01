# FocusPulse: Redesign Plan ("Instrument")

> Status: **in progress, v2.0.0.** Implemented so far (2026-11-10): concentric activity-rings
> hero (RingGauge.cs), 400×560 default window, 9 low-chroma palettes (6 original + Pop Coral /
> Scholar Teal / Navy Steel), DWM dark-mode caption + rounded corners (no Mica — it fights WPF
> layered transparency), gradient shell, improved type scale on hero/labels, keyboard nav 1–5,
> reduced-motion support, UIA names on interactive controls, mini island restyled, Reports tab.
> **Phase 0/1 hybrid toolchain:** csproj (net10.0-windows, UseWPF/WinForms) builds clean;
> `JavaScriptSerializerShim` passes round-trip checks (`tests/JsonShimCheck.cs`); CI runs the SDK
> gate before the csc release binaries; self-contained single-file publish verified end-to-end
> and rejected for distribution (≈80 MB vs tiny zero-dependency exes).
> **Restraint pass (v2.0.0):** emoji icons replaced with monochrome geometric glyphs; 9 palettes
> desaturated to low chroma with new names (Calm Azure / Soft Iris / Moss / Amber Clay / Dusty Rose /
> Graphite / Pop Coral / Scholar Teal / Navy Steel); badge fills neutralised so semantic colour lives in
> text; per-row rainbow swatches replaced by meaning-based colour (focus = accent, general = slate,
> distraction = muted red); flow bar reduced to one accent + two neutrals. **Liquid-glass DWM blur-behind
> was trialled and reverted** — it flattened the light theme into a grey film over bright wallpapers.
> Remaining: XAML/resource migration of MainWindow, live palette preview tile, token dictionary
> file, 200%-DPI accessibility audit.

---

## 1. Vision statement

**FocusPulse is a calm, ambient focus instrument that lives at the edge of your screen — a wristwatch, not a dashboard.**

Three adjectives: **quiet** (never demands attention), **warm** (coaching tone, not metrics-speak), **precise** (numbers are trustworthy and legible).

Success looks like: a user glances at the mini island, understands their day in under 1 second, and never feels bullied by red pixels.

---

## 2. Design principles

1. **One idea per screen.** Every view has a single hero. Everything else is support or disclosure.
2. **Less chrome.** Borders only when meaning exists (hover, focus, selection). Surfaces differentiate by elevation tint, not strokes.
3. **Type > decoration.** Hierarchy from size and weight, never from uppercase + letterspacing.
4. **Color is signal.** Accent for score/CTA/active state only. Semantic colors desaturated and reserved for meaning.
5. **Motion whispers.** 150–300 ms expo-out; no infinite motion except the live-dot pulse and break countdown (both reducible).
6. **Keyboard first.** Everything reachable by keyboard; visible focus ring everywhere.
7. **The window is the brand.** Mica/Acrylic + real DWM dark-mode chrome; artifact-free rounded corners; no fake resize-grip text glyphs.

---

## 3. Information architecture

```
Overview (ring hero + "Right now")   ← the wristwatch face
Focus (sprint + linked task)         ← the session
Reports (week/month)                 ← the analytics
Settings (native-level chrome)       ← the preferences
```

Removed as peer views, demoted into inline surfaces:

- **Timeline / 8 AM–8 PM matrix** → moves into Reports as a "Today by hour" strip.
- **Wellness coach banner** → appears contextually in Overview and Focus (not a tab).
- **Tasks** → live in Focus, next to the timer (they are sprint context, not a ledger).
- **Reports** stays a peer nav item (it was the correct call).

### 3.1 Overview ("Today")

- Hero: **concentric Activity-rings gauge** (Active time · Focus ratio · Goal progress), center: score 0–100 with label ("Deep Flow").
  - Ring 1 (outer): active minutes vs 8h reference — tinted neutral accent.
  - Ring 2 (mid): focus % — product accent.
  - Ring 3 (inner): daily goal progress — amber/gold.
- Below hero: **"Right now"** line: app glyph + friendly name + elapsed, privacy-shielded variant.
- Below: **score context** (one sentence, human language, e.g. "Calm mornings pay off — 2m switching rate.").
- Tap hero → Reports. Tap "Right now" → Focus. That's it.
- Overflow: collapsed "Today's apps" disclosure row (peek 3 rows, expandable).

### 3.2 Focus

- One card: countdown (largest type on screen), mode badge, cycle dots, pause/skip/reset/presets.
- Linked focus target banner directly under countdown (that's its job).
- **Task queue below the timer**, not a separate page. Quick-add with keyboard-first input (`/` to add).
- Wellness banner slides in *above* the timer only when a break is recommended.

### 3.3 Reports

- Period toggle Weekly / Monthly (7/30d).
- Hero stat row: total active · total focus · period score.
- Focus-hours bar chart (30 bars max; scroll on x for month), tap a bar → day detail.
- "Best day", "Goal days", streak, and a GitHub-style **hour heatmap** (7 rows x 24 cols) replacing the 8-tab list.

### 3.4 Settings

- No accent-palette color dots. **Live preview tile**: pick dark/light, pick palette → hero preview updates instantly.
- Sections: Appearance · Layout (mini island mode) · Behavior (idle timeout, privacy shield, chimes) · Data (export JSON, reset day).
- Startup item unchanged (registry toggle), but with explicit "Start on boot" label and explanation.

---

## 4. Type scale

| Token | px / weight | Usage |
|---|---|---|
| `Display` | 44 / 600 | Pomodoro countdown only |
| `Title` | 22 / 600 | Overview score number |
| `Heading` | 15 / 600 | Card titles |
| `Body` | 13 / 400–500 | Primary text |
| `Label` | 11 / 500 | Secondary text, never uppercase |
| `Caption` | 9 / 500 | Micro labels (max 2–3 per view) |

Mono (`Consolas`/`JetBrains Mono`-class) only for timers and elapsed. System stack stays (`Segoe UI Variable Display` on Windows), but we ship a variable font or rely on native variable weights.

---

## 5. Spacing & layout

- **Grid:** 4pt base. Spacing tokens: `4, 8, 12, 16, 20, 24`.
- **Window:** 400×560 default (not 740 tall); content scrolls.
- **Card padding:** 12/16. **Card gap:** 10. **Corner radii:** 12 (inner), 16 (cards), 20 (window shell). One radius per level.
- **Icon glyph size:** 18/22/24. Row height: 40 (cards), 32 (compact).

---

## 6. Elevation model (no strokes)

| Level | Dark | Light |
|---|---|---|
| Canvas | `#070B14` gradient → `#0D1730` | `#F5F8FC` → `#FFFFFF` |
| Surface | `#10182A` | `#FFFFFF` |
| Raised | `#1B2740` | `#E8EDF5` |
| Hover | `#172238` | `#F0F4FA` |

Borders: `1px` only on *raised* and only against canvas. Shadows: one soft black 24px @ 45% (dark) / 12% (light) on the window shell only.

**Dark mode text:** primary `#F8FAFC` · secondary `#A3B2C8` · muted `#8296B0` (contrast-checked ≥ 4.5 on `#10182A`).

---

## 7. Color & data-viz tokens

Accent palettes (Sapphire, Violet, Emerald, Tangerine, Rose, Slate) unchanged — kept for continuity — but reduced saturation ~10%. Semantic:

- Focus: `#30D158-ish per palette`, Distraction: `#FF453A`, Remainder/General: accent at 40% opacity.
- **Rings:** active = accent, focus = `#30D158`, goal = amber — always in that fixed order so the metaphor reads instantly.
- Chart bars: focus-hours in accent→focus gradient, today brighter.
- Heatmap cell alpha encodes hours (0.08 → 1.0); zero = canvas.

---

## 8. Component inventory (rebuild these)

1. **RingGauge** (Direct2D/Shapes) — Overview hero; also sprint dial in Focus (progress arc + remaining).
2. **ScoreBlock** — number + human sentence; color-agnostic.
3. **AppRow** — glyph, name, single-line category chip, duration, 1px progress underline. No stacked 3-line cards by default.
4. **SegmentedNav** — 5 items, 32px height, icon+label, animated pill highlight.
5. **Toggle** — 40×22, spring knob (fast expo), accent fill when on.
6. **BreakBanner** — violet-tinted, informational, Dismiss/Snooze, auto-hides after 10 s.
7. **EmptyState** — icon + one sentence + inline action ("No apps tracked yet — open your editor to begin.").
8. **WeekBar** — Reports chart cell with hover tooltip; never overflows a 30-bar row.

---

## 9. Motion specification

- Tab switch: 180 ms opacity + 8px translateY, expo-out.
- Toggle/Switch state: 160 ms.
- Countdown pulse: only under 10 s remaining, 0.5 s sine, 60% amplitude max.
- Respect `reduced-motion`: disable all decorative animation; keep state changes instant.
- No infinite pulses on dot indicators other than the 2 semantics above.

---

## 10. Accessibility

- All text ≥ 4.5:1; muted secondary ≥ 4.5:1 on card.
- Focus ring: 2px accent @ 0.6 opacity, 2px offset; every interactive element has one.
- Full keyboard map (see §3 nav) + `Ctrl+1..5`, `Esc` hide to tray, `/` quick add.
- `AutomationProperties` / `UIA` names on all custom controls (screen reader: "Focus score, 84 of 100").
- 200% DPI snapshot test; no clipping at 125/150/200%; min window 360×520.
- Reduced-transparency option disables blur/Mica/DWM effects.

---

## 11. Window chrome & DWM

- Remove `WindowStyle=None` hack path; use standard chrome + `DwmSetWindowAttribute`:
  - `DWMWA_USE_IMMERSIVE_DARK_MODE` = true (dark builds),
  - `DWMWA_CAPTION_COLOR`/`DWMWA_BORDER_COLOR` = canvas,
  - `DWMWA_SYSTEMBACKDROP_TYPE` = Mica (Win11), fallback Acrylic/none (Win10).
- Rounded corners come from DWM (`DWMWA_WINDOW_CORNER_PREFERENCE`). No transparent layered window, no drop-shadow effect job.

---

## 12. Build & engineering (the "why from scratch")

Current build is hand-rolled `csc.exe`: no ARM64 target, no resources, no signing, fragile refs. Redesign is the forcing function to modernize:

- **.NET 8 WPF, single csproj** — proper `app.manifest`, `PackageReference`, `dotnet build -c Release`, deterministic paths.
- **XAML + minimal code-behind**, or thin MVVM (`CommunityToolkit.Mvvm`) if we go XAML — eliminates ~4,600 hand-built visual tree lines.
- **Theming**: `Resources.xaml` token system (the §6/§4 tables become named brushes/sizes). One place to change the palette.
- **Native targets**: x64 + x86 + ARM64 via `-r win-x64/x86/arm64`; sign with `signtool` in CI; Inno Setup + MSIX pipelines unchanged.
- **Tests**: keep `DaySummaryTests.cs`; add UI smoke test (view loads, tab switches) if feasible cheaply.

---

## 13. Migration plan

| Phase | Deliverable | Risk |
|---|---|---|
| 0 | Approve this plan; branch `redesign/instrument` | — |
| 1 | Build-system move to .NET 8 csproj, still old UI | Low |
| 2 | Token system (colors/spacing/type as resources) + icon set | Low |
| 3 | Overview "Today" rings hero + score block | Medium — highest payoff |
| 4 | Focus page (countdown + tasks inline) | Medium |
| 5 | Reports page (bars + heatmap) | Medium |
| 6 | Settings + mini island restyle + break banner | Low |
| 7 | DWM chrome + accessibility pass + 200% DPI | Low |
| 8 | Python HUD ports the same tokens to CSS; retire dead code (SyncClient decision) | Low |
| 9 | Ship `v2.0.0`; docs update; keep v1 EXE in `bin/legacy/` for one release | Low |

Explicitly **not** in scope: syncing/cloud, accounts, widget board (flagged `experimental` until DWM + capture path is validated).

---

## 14. Decisions needed from you

1. **Window size**: 400×560 (default) OK, or keep taller 400×740?
2. **Ring gauge vs. current bar**: build the Direct2D/Shapes ring hero? (~1–2 days)
3. **Typeface**: Segoe UI Variable (default) or ship a variable font?
4. **Accent**: keep 6 palettes, or reduce to 3 (Sapphire/Violet/Slate)?
5. **Timing**: full redesign now (~2–3 weeks equiv.) or Phase 1–3 (System + Overview) next release?

---
*Prepared 2026-11-10. Feedback on §14 drives Phase 0 → implementation.*
