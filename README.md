# CutNest

> **DXF nesting tool with an AutoCAD plugin and a standalone WinForms host, targeting laser-cutter prep on industrial fabric and sheet-stock workflows.**

CutNest takes a folder of DXF parts (or a SQL-backed production queue), parses them into clean `Part` objects with detected holes, runs them through the [DeepNestSharp](https://github.com/dotnet-deep-nest/deep-nest-sharp) NFP nesting engine, and exports a machine-ready DXF or CNC controller program for the cutter.

> **Status: Engineering portfolio · source published for review.** This repository is a curated extraction of a production tool I designed and built. Identifiers tied to internal infrastructure have been replaced with placeholders (`YOUR_SQL_SERVER`, `YOUR_DATABASE`, generic stored-procedure names). The build also requires sibling repositories (`DeepNestSharp`, `O2BToDxfConverter`) that are not vendored here — see [docs/architecture.md](docs/architecture.md).

---

## What it does

- **Loads** DXF (or proprietary `O2*`) part files from disk or a SQL queue
- **Parses** entities into a normalized `Part` (CCW outer contour, CW holes, bounds, nestable polygon)
- **Previews** each part on a `PictureBox` so the operator can verify before cutting
- **Nests** parts onto a configurable sheet using DeepNestSharp's NFP/Minkowski pipeline
- **Exports** machine-ready DXF (with Y-axis flipped) or a CNC controller program

## Pipeline

```
Load → Parse → [Render] → Nest → Export
```

Each step lives in `CutNest.Core` and is unit-testable without UI or AutoCAD dependencies.

## Solution layout

| Project | Target | Role |
|---|---|---|
| `CutNest.Core` | `net8.0` | All business logic — parsing, geometry, nesting, export |
| `CutNest.WinFormsUI` | `net8.0-windows` | Form controls, rendering, UI state |
| `CutNest.App` | `net8.0-windows` | Standalone EXE entry point |
| `CutNest.AutoCADHost` | `net8.0-windows` (x64) | AutoCAD 2025+ plugin (`CutNest` command) |
| `CutNest.Infrastructure.Sql` | `net8.0` | SQL Server queue integration |

External (sibling) projects, referenced by relative path: `DeepNestLib.Core`, `MinkowskiWrapper.Core`, `Clipper.Core`, `O2BToDxfConverter`.

## Build

```bash
dotnet build CutNest.sln
dotnet build CutNest.sln -c Release
```

The AutoCAD host targets x64 only:
```bash
dotnet build CutNest.AutoCADHost/CutNest.AutoCADHost.csproj -c Release
```
In AutoCAD: `NETLOAD` the built DLL, then run the `CutNest` command. The plugin opens the same `CutNestForm` as the standalone app, hosted as a modeless dialog.

> The current solution references `../DeepNestSharp-master/` and `../O2BToDxfConverter/` as sibling directories. To build, clone those alongside this repo or update the project references in `CutNest.sln`.

## Documentation

| Document | What's inside |
|---|---|
| [docs/case-study.md](docs/case-study.md) | The problem, constraints, approach, results, and what I learned |
| [docs/architecture.md](docs/architecture.md) | 5-project structure, module boundaries, hosting model |
| [docs/deepnest-integration.md](docs/deepnest-integration.md) | How CutNest wraps DeepNestSharp; the `Converter` adapter; performance pitfalls |
| [docs/decisions.md](docs/decisions.md) | Design choices and the reasoning behind each |
| [docs/guiding-principles.md](docs/guiding-principles.md) | Coding principles followed throughout the project |

## Tech stack

- **C# / .NET 8** — `net8.0` for Core/Sql, `net8.0-windows` for UI/Hosts
- **DeepNestSharp** — NFP-based nesting engine (sibling repo)
- **netDxf** — DXF read/write, AutoCAD 2000 (AC1015) target for compatibility
- **Clipper / Minkowski** — polygon ops and NFP computation (native `minkowski.dll` vendored)
- **WinForms** — desktop UI, `PictureBox`-based rendering
- **AutoCAD .NET API** — host plugin via `[CommandMethod]` and `ShowModelessDialog`
- **SQL Server** — optional production-queue path via `IQueueRepository`

## License

Code: [MIT](LICENSE) · Documentation and media: see individual files.

---

*Built solo across ~12 months of iterative work with a real production line as the test bed. See the [case study](docs/case-study.md) for the full story.*
