# DeepNestSharp Integration

CutNest does not implement nesting itself. It wraps [DeepNestSharp](https://github.com/dotnet-deep-nest/deep-nest-sharp) — a .NET port of the [Deepnest](https://github.com/Jack000/Deepnest) algorithm — and feeds it the right inputs, settings, and post-processing.

This document covers **how** that wrapping is done, **why** the seam looks the way it does, and **what** went wrong along the way.

## What DeepNest gives us

- **`INfp` / `NoFitPolygon`** — DeepNest's polygon type with NFP (No-Fit Polygon) and Minkowski machinery attached.
- **`SvgNestConfig`** — the engine's configuration: population size, mutation rate, iteration count, rotation steps, spacing, sheet dimensions, etc.
- **The genetic packing loop** — DeepNest runs a GA over candidate placements, scoring sheet utilization, and returns the best layout it found within the iteration budget.

## What we need to provide

1. A way to convert each `Part` into an `INfp` the engine understands
2. A `SvgNestConfig` populated from the operator's `NestingSettings`
3. A sheet polygon (rectangle) defining the cut area
4. A way to consume the `NestResult` and turn it back into something we can render and export

## The adapter — `Converter.cs`

`Converter.cs` is the only place in CutNest that imports DeepNest types. Everything else in `Core` works in our neutral geometry types (`Vector2`, `RectanF`, `SizeF`).

```
Part.OuterShape (CCW)  ──┐
Part.InnerShapes[i] (CW) ──┼──▶  NoFitPolygon (with children for holes)
                          ──┘

NoFitPolygon (placed)     ──▶  Vector2 transform → applied to original Part
```

Two key responsibilities:

- **Build NFPs from `Part`s** — outer ring becomes the polygon; inner holes become children. Winding is preserved (CCW outer / CW inner) because that's also DeepNest's convention.
- **Apply placements** — once the engine returns a layout, the converter reads each placed NFP's translation+rotation and applies the same transform to the source `Part`'s geometry, ready for export.

`InlineDeepNestAdapters.cs` holds small adapter helpers that bridge minor type differences without exposing them upward.

## The driver — `NestingManager` and `NestingLogic`

- **`NestingManager`** is the boundary. It accepts `Parts[]`, a `NestingSettings`, and an `IUserPrompter`. It builds `SvgNestConfig`, hands off to `NestingLogic`, and returns a `NestResult`.
- **`NestingLogic`** is the loop. It calls into DeepNest, polls progress, and surfaces the best placement found per iteration so the UI can display it.

The split exists so `NestingManager` stays a thin "translate settings" layer and the loop logic is independently testable.

## Settings → `SvgNestConfig` mapping

| `NestingSettings` field | `SvgNestConfig` field | Notes |
|---|---|---|
| `SheetWidth`, `SheetHeight` | sheet polygon corners | Rectangle built in `NestingManager` |
| `Spacing` | `Spacing` | Millimeters; applied as polygon offset |
| `Iterations` | `Iterations` | GA generations to run |
| `AllowRotation` | `Rotations` | Either 1 (no rotation) or 4 (90° steps) |
| `AllowFlipping` | `Flip` flag | Mirrors parts when true |
| (internal default) | `PopulationSize` | Set explicitly to avoid engine defaults |

## Native dependency

`MinkowskiWrapper.Core` is a managed wrapper over a native DLL that computes Minkowski sums for the NFP step. Two binaries are required at runtime:

- `minkowski.dll` — 32-bit
- `minkowski_x64.dll` — 64-bit

Because `CutNest.AutoCADHost` is x64-only, the host config explicitly forces x64 binding so the right native DLL loads. Both DLLs are vendored in source control alongside the DeepNestSharp sibling repo (the `bin/` rule in `.gitignore` is carved around them).

## The performance pitfall I hit

For weeks the nesting felt unusably slow on small sheets. I assumed the engine was the bottleneck and started profiling DeepNest internals.

The actual cause: in an early version of `NestingManager`, the `SvgNestConfig` instance I built was being **discarded** before reaching the engine — `ProcessSecondaryPartOnSheet → GetBestPosition` was reading the engine's defaults (Population=10, Iterations=4, no spacing) instead of my (Population=5, Iterations=1, Timeout=10s) configuration.

Symptoms: the same nest took ~the same time regardless of which settings I changed in the UI. Once the config was actually plumbed through, dialing `Iterations` and `PopulationSize` had immediate, visible effects on speed.

**Lesson recorded:** always log the effective config the engine sees, not the config you intended to pass.

## Pre-processing

Before parts reach DeepNest:

- Circles are approximated as 64-segment polygons (DeepNest works on polygons, not curves).
- Polylines are cleaned only minimally (no smoothing, no point-merge thresholds) — see [decisions.md](decisions.md).
- Hole detection is run with strict containment (all vertices of candidate inside outer ring). Misclassified holes are the easiest way to break NFP computation.
- Each `Part`'s NFP is computed once and cached on the `Part` itself (`NestablePolygon`). Re-runs of the same job don't repeat NFP work.

## Post-processing

DeepNest returns placements in its own coordinate space. `Export.cs`:

1. Reads each placed `NoFitPolygon`'s position and rotation from the `NestResult`
2. Applies the inverse of the local-origin normalization to put the part back in original units
3. Flips the Y axis (DXF convention vs. screen convention)
4. Writes via `netDxf` targeting AutoCAD 2000 (AC1015) for downstream compatibility

## What I'd do next

- Replace the polling progress check with an event-driven callback from the engine.
- Cache NFPs across runs in a sidecar file keyed by part hash — every job currently recomputes from scratch.
- Add a "settings audit" log that prints every value `SvgNestConfig` actually sees at engine entry.
