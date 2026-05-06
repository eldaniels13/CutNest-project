# Design Decisions

A working log of non-obvious choices and the reasoning behind each. Every entry answers "why did we do it this way?" so a future maintainer (or future me) doesn't have to reverse-engineer the intent.

## Geometry

### Circles → 64-segment polygons
DeepNest's NFP/Minkowski pipeline works on polygons, not curves. The choice is between accuracy and compute time:
- 32 segments: visible polygon edges at typical part scales (~50–500 mm)
- 64 segments: sub-millimeter chord error, NFP compute cost still acceptable
- 128+: diminishing returns; NFP time grows with edge count

64 was empirically chosen and held up in production.

### Outer CCW, holes CW
Matches DeepNest's convention, so no winding flip is needed at the adapter boundary. Also matches most DXF authoring tools' default output. Code that violates this contract (e.g., a hole accidentally CCW) will be caught at hole detection.

### `EnsureWinding` reverses *after* removing the closing point
Polylines often arrive with their first point repeated as the last (closure). Reversing in place duplicates that closure on the wrong end. We strip the closure first, reverse, then nothing needs re-closing.

### Hole detection: ALL vertices inside outer shape
A weaker test (centroid-inside, or any-vertex-inside) misclassifies inner shapes that touch the outer boundary or partially overlap it. Strict all-vertices containment is loud-by-design: ambiguous geometry surfaces as a parse warning instead of producing a wrong nest.

### Centroid = arithmetic mean of vertices
Not area-weighted. Used only for sorting/positioning hints, not for physics. The arithmetic mean is O(n) and adequate; the area-weighted form is O(n) but with a higher constant and more numeric care needed at thin geometries. Cost outweighed benefit here.

### `CleanVertices` is intentionally minimal
Customer DXFs are sacred — we don't merge near-coincident points or smooth angles, even ones that look like noise. A "smart" cleaner once silently merged a real feature into a corner; never again. Cleaning is limited to removing exact-duplicate consecutive points.

## Coordinates

### Parts normalized to local origin during parse
Every `Part` is translated so its bounding-box minimum is at (0, 0) before nesting. Reasons:
- DeepNest works in part-local space anyway
- Comparisons across parts (sorting by area, by max dimension) are easier
- The original world placement is irrelevant; the operator only cares about the new layout

### Y-axis flipped on DXF export
WinForms / `PictureBox` renders Y-down (screen convention). DXF convention is Y-up. Without the flip, exported nests appear vertically mirrored in any downstream CAD tool.

### 95% rendering scale in the preview
Leaves a 2.5% margin on each side of the `PictureBox`. Otherwise parts touch the control's edge and the operator can't tell a tight-fit nest from a clipped render.

## Architecture

### Single `CoreState` + `UiState`
Earlier versions had a `Globals` class with ~10 mutable statics. Refactoring to a single `CoreState` (job data) plus `UiState` (display flags) made ownership obvious: hosts construct one of each, pass them to the pipeline, and any test can spin up its own pair.

### `IUserPrompter` abstraction
The same form runs in standalone and in AutoCAD. AutoCAD has its own command-line prompter that operators expect; WinForms has `MessageBox`. A two-method interface (`Info`, `OkCancel`, `YesNoCancel`) lets the form ask questions without knowing or caring which host is running.

### `IQueueRepository` abstraction
Keeps `System.Data.SqlClient` out of `Core`. A test or a folder-only deployment can pass a null/stub repository.

### Modeless AutoCAD dialog
A modal dialog blocks AutoCAD's drawing tools, which defeats the entire reason to integrate with AutoCAD. `Application.ShowModelessDialog` keeps both alive concurrently.

### Form lifetime bound to AutoCAD `Document`
First version of the plugin crashed when AutoCAD unloaded the assembly while the form was alive. Binding the form's close event to the active document's `BeginDocumentClose` event makes lifecycles match.

## Performance

### NFP cached on `Part.NestablePolygon`
NFP compute is expensive; the result depends only on the part's geometry, not on the nest. Compute once when the part is parsed, cache on the `Part` itself, reuse across as many nests as the operator runs.

### `bmp.Clone()` in `DisplaySinglePart`
The original `Bitmap` is owned by `Rendering.cs`. Handing it directly to a `PictureBox` causes lifetime collisions (the control disposes it; we still need it). `Clone()` is one allocation per display, much cheaper than re-rendering, and frees the rendering layer from caring about the UI's disposal habits.

### Lazy `Parts` list creation
`CoreState.Parts` is null until the first parse succeeds. Saves one heap allocation per session for users who open the form and close it without loading anything (more common than you'd think).

## Format choices

### DXF export targets AutoCAD 2000 (AC1015)
netDxf writes that version most reliably, and every downstream CAD tool reads it. Newer DXF revisions add features we don't use and trip occasional reader bugs in older shop-floor software.

### Reading proprietary `O2*` via a sibling converter
`O2BToDxfConverter` is its own project, kept separate so it can evolve (or be replaced) without touching CutNest. The output is plain DXF, so the rest of the pipeline doesn't need to know `O2*` exists.

### `SkipReason` collapsed from `List<string>` to `string`
A list looked rigorous but in practice every parser only ever wrote one reason before bailing. The list machinery was overhead for no information gain.
