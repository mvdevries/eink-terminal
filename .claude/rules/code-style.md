# Rule: code style

General (backend and frontend):

- Keep functions small and let them do one thing. A name describes what the function does; too
  verbose is better than not clear enough.
- Respect the layers; dependencies only point inwards (see `CLAUDE.md`). Lint guards this — fix a
  boundary violation, do not suppress the rule.
- Only add a dependency (NuGet/npm) with a reason in the pull request, and only when the briefing
  allows it; tracks do not change lock files (only wave 0 adds packages).

Backend (.NET 11 / C#):

- Domain objects are aggregates/value objects with strongly-typed ids (`DeviceId(Guid)` and the like,
  new ids via `Guid.CreateVersion7()`); ports are C# interfaces in `Application/Ports`
  (decision G0-6/G0-9). Error handling through `Result`/`Error`, no exceptions for expected errors.
- Backend error texts are in English, keyed by error code; the UI translates (decision G0-10). No
  hardcoded connection strings or secrets; configuration through `IOptions`. EF Core configuration
  per context in its own `IEntityTypeConfiguration`; only B-Platform writes migrations and the
  `DbContext`.

Frontend (Angular 22 / TypeScript):

- Modern Angular: standalone components, signals, `OnPush`, `inject()`, signal inputs/outputs and the
  built-in control flow (`@if`, `@for` with `track`). No NgModules, no `any`.
- Strict TypeScript (`strict: true`; `exactOptionalPropertyTypes` is off because of the generated
  client, decision G0-13). Domain objects are `readonly` interfaces and branded primitives with pure
  functions; no classes with behaviour in `domain`. Interfaces are abstract classes that serve as a
  DI token. The selector prefix is `eink`; routing through paths on `/`.
- User-facing texts live in `public/i18n/en|nl/` (one file per namespace), never hardcoded.
- Colours, spacing and sizes come from the semantic tokens in `frontend/src/styles/`. No hex codes or
  pixel values that belong to a token in a component. Use logical CSS properties
  (`margin-inline-start`, not `margin-left`). Icons use `currentColor`. Interactive elements are real
  `button`, `a`, `input` and `label` elements.
