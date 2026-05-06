# Case Study — CutNest

## The problem

A factory floor was running an aging laser-cutter setup that consumed proprietary `O2*` part files and an in-house production queue stored in SQL Server. The legacy workflow had three pain points:

1. **No nesting**: parts were laid out manually or one-per-sheet, leaving expensive sheet stock and fabric on the floor as scrap.
2. **No CAD integration**: editing nest results around real-world defects (fabric flaws, holes in the roll) required round-tripping through other software.
3. **Format brittleness**: the cutter's machine code, the operator's CAD tool, and the production database all spoke different formats. Translation was manual and error-prone.

The ask was a single tool that an operator could open, point at today's queue, preview the parts, run a real nesting algorithm, and export a machine file — with the option to drop into AutoCAD and edit the layout interactively.

## Constraints

- **One developer, no test factory.** Iteration had to happen against the real production line.
- **AutoCAD 2025+ migration.** The legacy plugin targeted an older runtime; the new host had to load cleanly on the upgraded CAD environment.
- **No replacing the nesting algorithm.** A proven open-source engine ([DeepNestSharp](https://github.com/dotnet-deep-nest/deep-nest-sharp)) would do the math; CutNest's job was to feed it correctly.
- **Operator UX over engineer UX.** Errors had to be loud and recoverable. Parsing skips were never silent.
- **Stay testable headlessly.** The Core layer could not depend on `System.Drawing`, AutoCAD, or any UI primitive.

## Approach

The system was built as a **5-project .NET 8 solution** with a strict dependency direction:

```
CutNest.Core ← CutNest.WinFormsUI ← CutNest.App
              ← CutNest.AutoCADHost
              ← CutNest.Infrastructure.Sql
```

`Core` knows nothing about WinForms, AutoCAD, or SQL. It exposes abstractions (`IUserPrompter`, `IQueueRepository`) that hosts implement, and neutral geometry types (`RectanF`, `SizeF`) so the pipeline runs in any test harness.

The pipeline itself is linear and easy to reason about: **Load → Parse → Render → Nest → Export.** Each stage produces a structured result with skip reasons and summaries, so debugging a misbehaving DXF doesn't require a debugger — you read the `ParseResult`.

## Key decisions and their tradeoffs

| Decision | Why |
|---|---|
| Circles approximated as 64-segment polygons | DeepNest works on polygons; 64 is a balance between accuracy (sub-mm at typical part scale) and NFP compute time |
| Outer CCW, holes CW, holes detected by **all-vertices-inside** containment | Strong guard against misclassified inner geometry; rejects ambiguous topologies loudly |
| `CleanVertices` is intentionally minimal | The customer's geometry is sacred — we don't silently smooth or merge points |
| Single `CoreState` + `UiState` | Replaced an earlier Globals layer; minimal shared state, clear ownership |
| Modeless AutoCAD dialog | The form must not block AutoCAD's drawing tools while open |
| `IUserPrompter` abstraction | Same UI flows in standalone and AutoCAD; prompter implementation differs per host |
| DXF export targets AutoCAD 2000 (AC1015) | netDxf writes that version reliably; downstream tools read it everywhere |

## Results

- **Single tool replaced 3 manual steps** (queue lookup → format conversion → manual layout) with one button.
- **Nesting now actually runs** on the production queue. DeepNest's NFP packing produced a measurable reduction in scrap on the test fabrics.
- **Architecture cleared the way for a Standards Center** — a planned configuration editor for material/process profiles, designed against the same `Core` abstractions.
- **Operator-visible parse failures.** A `SkipReason` field on `ParseResult` surfaced bad DXFs immediately instead of producing silently-wrong nests.

## What didn't go to plan

- **DeepNest settings weren't being passed through.** A subtle bug in the adapter — `NestingManager`'s settings were ignored and engine defaults were used. Caught by reading the engine's source, not by symptom. Fixed by routing settings into `SvgNestConfig` correctly.
- **Native dependency footgun.** `MinkowskiWrapper.Core` needs `minkowski.dll` and `minkowski_x64.dll` shipped alongside the binary. The `bin/` exclusion in `.gitignore` had to be carved around it, and `App.config` for the AutoCAD host had to be configured for x64.
- **Modeless dialog + AutoCAD lifetime.** The first version of the plugin crashed when AutoCAD unloaded the assembly while the form was alive. Fixed by binding form lifetime to the AutoCAD `Document`.

## What I'd do differently

- **Start with a test harness.** Headless tests against canned DXFs would have caught the settings bug and the winding bug weeks earlier.
- **Pull the SQL layer out earlier.** The Infrastructure.Sql project came late, forcing a refactor that touched several Core files. The seam should have existed from day one.
- **Treat the nesting engine as a black box.** I spent time understanding DeepNest internals; a thinner adapter and trust-the-engine attitude would have shipped faster.

## Tech stack used

C# / .NET 8 · WinForms · AutoCAD .NET API · DeepNestSharp · netDxf · Clipper · SQL Server · Visual Studio 2022.

---

See also: [Architecture](architecture.md) · [DeepNest integration](deepnest-integration.md) · [Decisions](decisions.md)
