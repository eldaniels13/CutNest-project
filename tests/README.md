# Tests

> **No test project exists yet.** This folder is reserved for future xUnit / NUnit projects.

## Why no tests yet

CutNest was built solo against a real production line. Iteration cycles were tight, and the feedback loop was a real cutter on the floor. A test harness was always on the roadmap — see [docs/case-study.md](../docs/case-study.md#what-id-do-differently) — but never landed before the hand-off point captured in this snapshot.

## Where to start

The `Core` layer is built to be testable. It has no UI, AutoCAD, or `System.Drawing` dependencies, so a test project can:

```
tests/
└── CutNest.Core.Tests/
    ├── ParsingTests.cs        — feed canned DXFs, assert Part shape
    ├── GeometryTests.cs       — winding, hole detection, centroid
    ├── NestingManagerTests.cs — settings → SvgNestConfig mapping
    └── ExportTests.cs         — round-trip a known nest, diff DXF output
```

The lowest-hanging fruit is **`ParsingTests`** — checked-in DXF fixtures plus assertions on `ParseResult` would have caught the winding bug before it shipped.

Mock `IUserPrompter` and `IQueueRepository` for any test that touches host-facing behavior. Both interfaces are in `CutNest.Core/Abstractions/` for exactly this reason.

## Suggested fixtures

- `simple-rect.dxf` — single rectangle, no holes (sanity)
- `circle-with-hole.dxf` — outer circle, inner circle, classic hole detection
- `multi-polyline.dxf` — multiple disjoint outer shapes in one file
- `degenerate.dxf` — zero-area polyline (should produce a `SkipReason`)
- `non-closing.dxf` — open polyline (should produce a `SkipReason`)
- `nested-holes.dxf` — outer with multiple separate holes
