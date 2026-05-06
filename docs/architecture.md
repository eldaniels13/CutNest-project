# Architecture

## Solution structure

```
CutNest.sln
├── CutNest.Core               (net8.0)         — domain logic, no UI/CAD deps
├── CutNest.WinFormsUI         (net8.0-windows) — WinForms controls + rendering
├── CutNest.App                (net8.0-windows) — standalone EXE entry point
├── CutNest.AutoCADHost        (net8.0-windows, x64) — AutoCAD plugin
└── CutNest.Infrastructure.Sql (net8.0)         — SQL Server queue adapter

External sibling repos (referenced by relative path):
../DeepNestSharp-master/{DeepNestLib.Core, MinkowskiWrapper.Core, Clipper.Core}
../O2BToDxfConverter/O2BToDxfConverter
```

Every dependency arrow points **into** `Core`. Hosts and infrastructure depend on Core abstractions, never the reverse.

## The 5-step pipeline

```
┌──────┐   ┌───────┐   ┌──────────┐   ┌──────────────────────┐   ┌────────┐
│ Load │──▶│ Parse │──▶│ Render   │──▶│ NestingManager +     │──▶│ Export │
│      │   │       │   │ (UI)     │   │ NestingLogic         │   │        │
└──────┘   └───────┘   └──────────┘   └──────────────────────┘   └────────┘
   │           │                              │                       │
   ▼           ▼                              ▼                       ▼
folder/     Part[] +                    NestResult              DXF / CNC
SQL queue   ParseResult                                         controller file
```

| Step | File(s) | Responsibility |
|---|---|---|
| Load | `Load.cs` | Scan folder or query SQL for DXF / O2* files |
| Parse | `Parsing.cs`, `Geometry.cs` | Extract entities, detect holes, normalize → `Part[]` |
| Render | `Rendering.cs` (UI) | Draw `Part` to `PictureBox` for operator review |
| Nest | `NestingManager.cs`, `NestingLogic.cs`, `Converter.cs` | Map settings → `SvgNestConfig`, run DeepNest, return result |
| Export | `Export.cs` | Write DXF (Y-flipped) or CNC controller program |

## Key types

- **`Part`** — central domain object. `OuterShape` (CCW), `InnerShapes[]` (CW holes), `Bounds`, `NestablePolygon` (DeepNest NFP), optional SQL metadata.
- **`CoreState`** — single instance per session. Holds `Parts[]` and `TopNestResult`. Replaced an earlier global-statics layer.
- **`UiState`** — current display index, nesting-done flag, show-nest-result flag. Owned by hosts.
- **`NestingSettings`** — `SheetWidth/Height`, `Spacing`, `Iterations`, `AllowRotation`, `AllowFlipping`.
- **`ParseResult` / `LoadResult`** — structured outcomes with skip reasons and summaries.

## Key abstractions (in `Core/Abstractions/`)

- **`IUserPrompter`** — host-neutral dialog API (Info, OkCancel, YesNoCancel). Implemented by `WinFormsPrompter` (standalone) and `AutoCadPrompter` (plugin).
- **`IQueueRepository`** — SQL queue operations. Implemented by `SqlQueueRepository` in the Sql project; Core never touches `System.Data.SqlClient`.

`Converter.cs` is the adapter between `Part` and DeepNestLib's `NoFitPolygon`.

## Hosting model

The same `CutNestForm` is shown by two hosts:

- **`CutNest.App`** — the standalone EXE. Operator's primary entry point for the clean roll/sheet workflow.
- **`CutNest.AutoCADHost`** — registered as the `CutNest` AutoCAD command. Opens the form as a **modeless** dialog, so AutoCAD remains fully interactive while CutNest is open. Used for editing nest results around fabric defects.

Both hosts construct an `IUserPrompter`, an `IQueueRepository` (or null), pass them to the form, and let the form drive the pipeline.

## Geometry conventions

- Outer contours: CCW winding
- Holes: CW winding
- Hole detection: **all** vertices of candidate must be strictly inside the outer shape
- Circles: 64-segment polygon approximation
- Centroid: arithmetic mean of vertices (not area-weighted — chosen for speed)
- Coordinate system: parts normalized to local origin; Y-axis flipped on DXF export
- Rendering: 95% scale factor to fit comfortably within the `PictureBox`

See [decisions.md](decisions.md) for the reasoning behind each choice.

## SQL integration

Optional for standalone use. The path is:

1. `QueueForm` calls `IQueueRepository.GetQueueByMaterialAndColor(...)`
2. `SqlQueueRepository` runs the stored procedure (`proc_GetQueueParts` placeholder), returning rows of part metadata + `O2*` file paths
3. `QueuePartTranslator` invokes `O2BToDxfConverter` to translate each `O2*` into DXF, cached on disk
4. The cached DXFs flow through the normal `Load → Parse` pipeline

Connection strings live in `CutNest.Infrastructure.Sql/Properties/SqlSettings.settings`. They're placeholders in this repo (`YOUR_SQL_SERVER`, `YOUR_DATABASE`); replace before deployment, ideally via User Secrets.

## Deployment

- **Standalone**: copy the `CutNest.App` `bin/Release/` output to the operator's machine. Launch the EXE.
- **AutoCAD plugin**: copy `CutNest.AutoCADHost.dll` and dependencies (including `minkowski.dll`, `minkowski_x64.dll`, `netDxf.dll`) to a known folder. In AutoCAD: `NETLOAD` the DLL → run `CutNest`.

## Known technical debt

Tracked from project documentation, in rough priority order:

- Settings audit on the DeepNest path (some legacy callers still rely on engine defaults)
- Geometry validation: self-intersection detection in incoming DXFs
- Entity grouping for open polylines (currently each segment is treated as its own entity)
- GDI+ object lifetime cleanup in `Rendering.cs`
- Final CNC controller export format (currently DXF-only, controller stub)
- UI zoom/pan on the part preview pane
