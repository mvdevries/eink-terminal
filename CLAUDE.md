# EInk Terminal

Een self-hosted BYOS-server (Bring Your Own Server) voor een TRMNL OG e-ink-device: een
**.NET 11-backend** die schermen plant en rendert tot 2-bit PNG's, en een **Angular 22**
management-UI. De volledige spec staat in `docs/technical/` (01–11), het UX-design in
`docs/design/` (Paper & Ink) en de user stories in `docs/stories/`. De werkwijze staat in
`docs/technical/bouwplan.md`, de overdracht voor de lead in `docs/lead/overdracht.md`.

## Regels

Elke regel is een kort bestand in `.claude/rules/`. Volg ze in elke taak:

- `orchestratie.md`: de lead bouwt en draait niets; bouwagents schrijven alleen; checker-subagents
  draaien de verify en controleren; iedere agent in een eigen worktree; nooit Fable.
- `taal.md`: code en de publieke bestanden (README, CONTRIBUTING, SECURITY, LICENSE, `.github`-templates)
  in het Engels; interne docs, commits en PR's in het Nederlands.
- `comments.md`: nooit comments of docstrings in code.
- `code-style.md`: kleine functies, moderne Angular + C#, respecteer de lagen, geen hardcoded
  teksten of kleuren.
- `testen.md`: elke wijziging heeft tests; scenario's voor gedrag; generieke testdata; geen TDD.
- `security.md`: alles van device/app/API is onvertrouwd; HMAC; Jint-sandbox; secrets versleuteld;
  geen `innerHTML`; CSP, offline render-worker.
- `git-en-pull-requests.md`: branch + PR, gestapeld, geen attributie, worktrees.
- `draaien-en-publiceren.md`: draai lokaal via Aspire; alleen checkers draaien; publiceer alleen op
  verzoek (GHCR).
- `geen-secrets-of-persoonsgegevens.md`: geen secrets, persoonsgegevens, servernamen of e-mailadres
  in de repo.
- `planningsdocumenten.md`: `docs/` staat in git; voorrang design/techniek; scope bevroren; golf
  voor golf.

## Projectstructuur

```
backend/                      .NET 11-solution (EinkTerminal.slnx)
  src/EinkTerminal.Domain/            Aggregates, value objects, strongly-typed ids, Result/Error (geen Angular/EF)
  src/EinkTerminal.Application/        Features per context + ports (C#-interfaces) + DI-haken
  src/EinkTerminal.Infrastructure.*/   Database (EF Core/Postgres), Identity, Rendering (render-client), Apps (Jint)
  src/EinkTerminal.Api/                /api (device), /mgmt (per context), /internal, health, OpenAPI, OTel
  src/EinkTerminal.RenderWorker/       Domme render-service: POST /render (Playwright → dither → 2-bit PNG)
  src/EinkTerminal.RenderWorker.Contracts/  Gedeeld /render-contract
  src/AppHost/                         Aspire: Postgres + Api + RenderWorker + frontend
  tests/                               TUnit (unit) + Reqnroll (Gherkin) + Testcontainers
frontend/                     Angular 22, standalone, signals, hexagonaal
  src/domain | application | infrastructure | presentation, app.config.ts, styles/
  public/                     i18n (en/ en nl/, één bestand per namespace), fonts, images
  e2e/                        playwright-bdd-scenario's
mini-apps/                    De installeerbare app-zips (app.json + view + Jint data.js)
docs/                         technical/ (01–11, bouwplan, besluitenlog, open-vragen), design/, stories/, lead/
scripts/                      verify-backend, verify-frontend (checkers draaien deze per worktree)
.github/                      Workflows (→ GHCR)
```

## Commando's (alleen checker-subagents draaien deze)

| Taak | Commando |
|---|---|
| Backend bouwen | `cd backend && dotnet build EinkTerminal.slnx -c Release` |
| Backend testen | `cd backend && dotnet test EinkTerminal.slnx -c Release` |
| Stack lokaal | `cd backend && dotnet run --project src/AppHost` (Aspire) |
| Frontend | `cd frontend && npm ci && npm run lint && npm run typecheck && npm test && npm run build` |
| Verify per worktree | `scripts/verify-backend <worktree>` · `scripts/verify-frontend <worktree>` |

## Architectuur

Backend en frontend volgen beide een hexagonale/clean indeling; afhankelijkheden wijzen naar binnen.

- **Backend:** `Domain` kent niets van de andere lagen (geen EF, geen Angular). `Application` kent
  alleen `Domain` + DI; de ports zijn C#-interfaces in `Application/Ports`. `Infrastructure.*`
  implementeert die ports. `Api` wiret alles via `Program.cs`, dat per context één
  `Add<Context>()` aanroept. Alleen B-Platform schrijft de `DbContext` en migraties.
- **Frontend:** `domain → application → infrastructure`/`presentation`, dependencies naar binnen;
  `eslint-plugin-boundaries` bewaakt dit. Elke feature is één `<Name>Feature`-class met signals.
  Interfaces zijn abstracte classes als DI-token. `ng-openapi-gen` genereert de `/mgmt`-client
  achter de domein-interfaces.

## Device en rendering

- **Device-protocol (`/api/*`):** setup/display/display/current/log, HMAC met timestamp en nonce
  (beide header-casings), auto-provision → pending, statustelemetrie. Zie `docs/technical/03`.
- **Rendering:** de Api plant current + next en stuurt een interne view-URL naar de RenderWorker;
  die rendert headless (Playwright, lokale fonts, offline), dithert (Floyd-Steinberg) en encodeert
  zelf een **2-bit PNG** (≤ 90.000 bytes, 1-bit fallback). Dedup op `content_hash`/`filename`.
  ImageSharp is geschrapt (besluit G0-1). Zie `docs/technical/05`.

## Besluiten

Ontwerpbesluiten staan per onderwerp in `docs/technical/01`–`11`; besluiten tijdens de bouw in
`docs/technical/besluitenlog.md` (`G0-1`…). Wijzig een besluit niet op eigen houtje (zie
`planningsdocumenten.md`).
