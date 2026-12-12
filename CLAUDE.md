# EInk Terminal

Een self-hosted BYOS-server (Bring Your Own Server) voor een TRMNL OG e-ink-device: een
.NET 11-backend die schermen plant en rendert, en een Angular 22 management-UI. De volledige
spec staat in `docs/technical/` (01–11), het UX-design in `docs/design/` (Paper & Ink) en de
user stories in `docs/stories/`.

## Hoe dit project gebouwd wordt

De bouw loopt via **één lead/orchestrator** en **bouwagents** die elk in een eigen git-worktree
werken. Het werkplan staat in `docs/technical/bouwplan.md`; de overdracht voor de lead in
`docs/lead/overdracht.md`. Lees die twee voordat je iets doet.

- **De lead bouwt zelf niets.** Al het bouwwerk gaat naar bouwagents in een eigen worktree.
  De lead schrijft briefings, start agents, draait de controles, integreert, maakt PR's en
  houdt de voortgangspagina bij. **Alleen de eigenaar merget.**
- **Bouwagents draaien niets.** Zie `.claude/rules/`.

## Mappen

| Map | Inhoud |
|---|---|
| `backend/` | .NET 11-solution (`EinkTerminal.slnx`): `src/` (Api, RenderWorker, Domain, Application, Infrastructure.*, AppHost) en `tests/` |
| `frontend/` | Angular 22 management-UI (standalone, signals, hexagonaal) |
| `mini-apps/` | De installeerbare app-zips (Vandaag, Agenda, Weer, Kamers, AdventOfCode, WoonWerk) |
| `docs/technical/` | De technische spec 01–11 + `bouwplan.md`, `besluitenlog.md`, `open-vragen.md` |
| `docs/design/` | UX-design (Paper & Ink): tokens, componenten, de 15 schermen |
| `docs/stories/` | User stories per thema |
| `docs/lead/` | Overdracht en leiding-notities |
| `scripts/` | Verify-scripts die de lead per worktree draait |

## Commando's (alleen de lead draait deze)

```
cd backend && dotnet build EinkTerminal.slnx -c Release
cd backend && dotnet test EinkTerminal.slnx -c Release
cd backend && dotnet run --project src/AppHost        # Aspire-stack lokaal
cd frontend && npm ci && npm run lint && npm run typecheck && npm test && npm run build
scripts/verify-backend <worktree>
scripts/verify-frontend <worktree>
```

## Afspraken

- **Taal:** docs, commits en PR-teksten in het **Nederlands**; code en identifiers in het **Engels**.
- **Geen commentaar of docstrings in code.** Zie `.claude/rules/no-comments.md`.
- **Geen secrets** in de repo; geen persoonsgegevens (ook geen e-mailadressen) in iets dat naar
  GitHub gaat. **Geen Claude-attributie** in commits of PR's; nooit `--author`.
- **Scope is bevroren** (zie `bouwplan.md`). Een idee buiten scope gaat naar "Na de bouw" in
  `docs/technical/open-vragen.md`; alleen de eigenaar beslist. Besluiten tijdens de bouw →
  `docs/technical/besluitenlog.md` (alleen de lead schrijft daarin).
- **Voorrang bij tegenstrijdigheid:** gedrag/techniek → `docs/technical/` wint; uiterlijk →
  `docs/design/` wint. Een afwijking wordt met reden gemeld en in `besluitenlog.md` genoteerd.
- Code gaat via een branch + PR (nooit direct naar `main`); documentatie mag direct op `main`.
