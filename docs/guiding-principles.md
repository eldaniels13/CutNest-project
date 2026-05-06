# Guiding Principles

These are the principles followed across CutNest. They aren't aspirational — they're load-bearing. When a change is proposed, it's measured against these.

## Single Responsibility / Separation of Concerns

- **`Core` has no UI dependencies.** No `System.Drawing`, no `System.Windows.Forms`, no AutoCAD assemblies. Geometry uses neutral types (`RectanF`, `SizeF`, `Vector2`).
- **UI owns UI controls.** Rendering, form layout, and event handlers live in `CutNest.WinFormsUI`.
- **Hosts own composition.** `CutNest.App` and `CutNest.AutoCADHost` wire up the form, prompter, and repository — they don't add business logic.

## DRY

No duplicated logic across the `Core` ↔ host boundary. Both hosts call into the same parsing/nesting/export code. If a check needs to run, it runs once, in `Core`.

## Minimal state

- `CoreState` and `UiState` are the **only** mutable shared state.
- No singletons. No process-wide statics for job data.
- Engine settings are passed explicitly to every nest call, not stored on the side.

## Safe defaults + strong guards

- Validate at boundaries (DXF input, SQL input, settings input). Fail loudly with a descriptive `SkipReason`.
- Internal code trusts internal contracts and doesn't re-validate.
- Geometry guards (winding, containment) reject ambiguous inputs instead of guessing.

## Surgical changes only

When modifying existing code:
- Identify the exact lines that change (before → after).
- Every modified line gets an inline comment explaining the intent if it isn't obvious.
- Don't refactor surrounding code unless the task explicitly asks for it.

## No speculative work

- Don't add features that aren't asked for.
- Don't build abstractions for hypothetical future requirements.
- If context is missing, ask — don't guess.

## Avoid wasteful allocations in hot paths

- Lazy allocation: `CoreState.Parts` is created only on the first successful parse.
- Cache NFPs on the `Part` itself; never recompute for the same part within a session.
- `Bitmap.Clone()` is preferred over re-rendering for repeated previews.

---

These principles are deliberately short. They're meant to be re-read before every non-trivial change, not skimmed once and forgotten.
