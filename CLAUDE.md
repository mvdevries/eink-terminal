# EInk Terminal

A self-hosted BYOS (bring your own server) server for a TRMNL OG e-ink device: a **.NET 11 backend**
that plans screens and renders them to 2-bit PNGs, and an **Angular 22** management UI. The full spec
lives in `docs/technical/` (01–11), the UX design in `docs/design/` (Paper & Ink) and the user stories in
`docs/stories/`. The way of working is in `docs/technical/bouwplan.md`, the handover for the lead in
`docs/lead/overdracht.md`. `docs/` is local, outside git, and written in Dutch.

## Rules

Every rule is a short file in `.claude/rules/`. Follow them in every task:

- `language.md`: talk to the owner in Dutch; everything in the repository is in English, except `docs/`
  and the Dutch translations; everything a user sees exists in English and Dutch.
- `orchestration.md`: the lead builds and runs nothing; build agents only write; checker subagents run
  the verify and review; every agent in its own worktree; never Fable.
- `comments.md`: never comments or docstrings in code.
- `code-style.md`: small functions, modern Angular and C#, respect the layers, no hardcoded texts or
  colours.
- `testing.md`: every change has tests; scenarios for behaviour; generic test data; no TDD.
- `security.md`: everything from the device, apps and API is untrusted; HMAC; Jint sandbox; secrets
  encrypted; no `innerHTML`; CSP, offline render worker.
- `git-and-pull-requests.md`: branch and pull request, branch name sets the version, stacked, no
  attribution, worktrees.
- `running-and-publishing.md`: run locally through Aspire; only checkers run things; every merge to
  `main` is a release (GHCR).
- `no-secrets-or-personal-data.md`: no secrets, personal data, server names or e-mail address in the
  repository.
- `planning-documents.md`: `docs/` is local; precedence of design and technology; scope is frozen; wave
  by wave.

## Project structure

```
backend/                      .NET 11 solution (EinkTerminal.slnx)
  src/EinkTerminal.Domain/            Aggregates, value objects, strongly-typed ids, Result/Error (no Angular/EF)
  src/EinkTerminal.Application/        Features per context + ports (C# interfaces) + DI hooks
  src/EinkTerminal.Infrastructure.*/   Database (EF Core/Postgres), Identity, Rendering (render client), Apps (Jint)
  src/EinkTerminal.Api/                /api (device), /mgmt (per context), /internal, health, OpenAPI, OTel
  src/EinkTerminal.RenderWorker/       Plain render service: POST /render (Playwright → dither → 2-bit PNG)
  src/EinkTerminal.RenderWorker.Contracts/  Shared /render contract
  src/AppHost/                         Aspire: Postgres + Api + RenderWorker + frontend + device simulator
  tests/                               TUnit (unit) + Reqnroll (Gherkin) + Testcontainers
frontend/                     Angular 22, standalone, signals, hexagonal
  src/domain | application | infrastructure | presentation, app.config.ts, styles/
  public/                     i18n (en/ and nl/, one file per namespace), fonts, images
  e2e/                        playwright-bdd scenarios
device-simulator/             A simulated TRMNL OG for local testing
mini-apps/                    The installable app zips (app.json + view + Jint data.js)
docs/                         Local, outside git: technical/ (01–11, bouwplan, besluitenlog, open-vragen), design/, stories/, lead/
scripts/                      verify-backend, verify-frontend, build-images, build-mini-app-zips.sh, next-version
.github/                      CI, release (→ GHCR), Dependabot, templates
```

## Commands (only checker subagents run these)

| Task | Command |
|---|---|
| Build the backend | `cd backend && dotnet build EinkTerminal.slnx -c Release` |
| Test the backend | `cd backend && dotnet test EinkTerminal.slnx -c Release` |
| Local stack | `cd backend && dotnet run --project src/AppHost` (Aspire) |
| Frontend | `cd frontend && npm ci && npm run lint && npm run typecheck && npm test && npm run build` |
| Verify per worktree | `scripts/verify-backend <worktree>` · `scripts/verify-frontend <worktree>` |

## Architecture

Backend and frontend both follow a hexagonal/clean layout; dependencies point inwards.

- **Backend:** `Domain` knows nothing of the other layers (no EF, no Angular). `Application` only knows
  `Domain` and DI; the ports are C# interfaces in `Application/Ports`. `Infrastructure.*` implements
  those ports. `Api` wires everything up in `Program.cs`, which calls one `Add<Context>()` per context.
  Only B-Platform writes the `DbContext` and migrations.
- **Frontend:** `domain → application → infrastructure`/`presentation`, dependencies point inwards;
  `eslint-plugin-boundaries` guards this. Every feature is one `<Name>Feature` class with signals.
  Interfaces are abstract classes used as DI token. `ng-openapi-gen` generates the `/mgmt` client behind
  the domain interfaces.

## Device and rendering

- **Device protocol (`/api/*`):** setup/display/display/current/log, HMAC with timestamp and nonce (both
  header casings), auto-provisioning → pending, status telemetry. See `docs/technical/03`.
- **Rendering:** the Api plans current and next and sends an internal view URL to the RenderWorker,
  which renders headless (Playwright, local fonts, offline), dithers (Floyd-Steinberg) and encodes a
  **2-bit PNG** itself (≤ 90,000 bytes, 1-bit fallback). Deduplication on `content_hash`/`filename`.
  ImageSharp was dropped (decision G0-1). See `docs/technical/05`.

## Decisions

Design decisions are recorded per topic in `docs/technical/01`–`11`; decisions made during the build in
`docs/technical/besluitenlog.md` (`G0-1`…). Do not change a decision on your own (see
`planning-documents.md`).
