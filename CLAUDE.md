# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

```bash
# Build the full solution
dotnet build CutNest.sln

# Build release
dotnet build CutNest.sln -c Release

# Run the standalone app
dotnet run --project CutNest.App/CutNest.App.csproj

# Build AutoCAD plugin (x64 only)
dotnet build CutNest.AutoCADHost/CutNest.AutoCADHost.csproj -c Release
```

**AutoCAD plugin usage:** In AutoCAD, `NETLOAD` the built DLL, then run the `CW` command. The AutoCAD host and standalone app both launch the same `CutNestForm`.

There is no test project in this solution.

## Project Layout

| Project | Target | Role |
|---|---|---|
| `CutNest.Core` | net8.0 | All business logic — parsing, geometry, nesting, export |
| `CutNest.WinFormsUI` | net8.0-windows | Form controls, rendering, UI state |
| `CutNest.App` | net8.0-windows | Standalone EXE entry point (`AppLauncher.cs → Main`) |
| `CutNest.AutoCADHost` | net8.0-windows / x64 | AutoCAD plugin (`[CommandMethod("CutNest")]`) |
| `CutNest.Infrastructure.Sql` | net8.0 | SQL Server queue integration |

External projects referenced by folder (not NuGet): `DeepNestLib.Core`, `MinkowskiWrapper.Core`, `Clipper.Core`, `O2BToDxfConverter`.

## Architecture: 5-Step Pipeline

The core workflow flows linearly through these modules in `CutNest.Core`:

```
Load.cs → Parsing.cs → [Rendering.cs] → NestingManager + NestingLogic → Export.cs
```

1. **Load** — scan folder or query SQL for DXF/O2\* files
2. **Parse** — extract entities, detect holes, normalize to local coords → produce `Part[]`
3. **Render** — display parts to `PictureBox` for operator review (WinFormsUI)
4. **Nest** — pack parts onto sheet using DeepNestLib (`NestingManager` maps settings → `SvgNestConfig`)
5. **Export** — write DXF or PMAC with coordinate transforms

## Key Types

- **`Part`** — the central domain object: `OuterShape` (CCW), `InnerShapes[]` (CW holes), `Bounds`, `NestablePolygon`, optional SQL metadata
- **`CoreState`** — single instance per session; holds `Parts[]` and `TopNestResult`
- **`UiState`** — current display index, nesting-done flag, show-nest-result flag
- **`NestingSettings`** — `SheetWidth/Height`, `Spacing`, `Iterations`, `AllowRotation`, `AllowFlipping`
- **`ParseResult`** / **`LoadResult`** — structured outcomes with skip reasons and summaries for debugging

## Key Abstractions

- **`IUserPrompter`** — dialog abstraction (Info, OkCancel, YesNoCancel); implemented by `WinFormsPrompter`
- **`IQueueRepository`** — SQL queue operations; implemented by `SqlQueueRepository`

`Converter.cs` is the adapter between `Part` and DeepNestLib's `NoFitPolygon`.

## Geometry Conventions

- Outer contours: CCW winding
- Holes: CW winding
- Hole detection: ALL vertices of candidate must be strictly inside outer shape
- Circles: approximated as 64-segment polygons
- Centroid: arithmetic mean of vertices (not area-weighted)
- Coordinate system: parts normalized to local origin; Y-axis flipped on DXF export
- Rendering: 95% scale factor to fit within PictureBox

## SQL Integration

Optional for standalone use. The SQL path queries proprietary O2\* files by material/color/quantity, translates them to DXF via `O2BToDxfConverter`, then runs them through the same parse pipeline. Connection strings are in `CutNest.Infrastructure.Sql/Properties/SqlSettings.settings` — replace placeholders before deployment.

## Guiding Principles

These are the project's stated development principles — follow them when making changes:

- **SRP / Separation of Concerns** — Core has no UI dependencies; UI owns UI controls
- **DRY** — no duplicated logic
- **Minimal state** — `CoreState` and `UiState` are the only shared state
- **Safe defaults + strong guards** — validate at boundaries, fail loudly
- **Surgical changes only** — before→after, exact line numbers, every modified line gets an inline comment
- **No speculative work** — no features that aren't asked for; ask when context is missing
- **Avoid wasteful allocations in hot paths** — lazy allocation (`Parts` list created only on first successful parse)
