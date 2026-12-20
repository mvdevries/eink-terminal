# Regel: draaien en publiceren

- **Draai de stack lokaal via de Aspire-AppHost** (`cd backend && dotnet run --project src/AppHost`):
  Postgres, de Api, de RenderWorker en de frontend-dev samen. De frontend-dev draait met
  `start:aspire` (poort `${PORT:-4306}`) en proxyt `/mgmt` + `/api` naar
  `services__api__http__0 ?? http://localhost:4304`.
- **Alleen checker-subagents draaien iets** (build, test, lint, typecheck, verify-scripts, de
  Aspire-stack of de app). De lead en bouwagents draaien niets (zie `orchestratie.md`). Start een
  langdurig proces (`dotnet run`, `ng serve`) als achtergrondtaak, niet in een terminalpaneel.
- **Elke merge naar `main` is een release.** De release-workflow bepaalt de versie uit de naam van
  de gemergde branch (`breaking/*` = major, `feature/*` = minor, de rest = patch), zet de tag,
  pusht de images naar GHCR en hangt de mini-app-zips aan de GitHub-release. Bouw en upload nooit
  met de hand een release en zet nooit zelf een versietag.
- **Wijzig nooit de zichtbaarheid of instellingen van de repo** (rulesets, secrets, environments,
  variables); die zijn voor de eigenaar.
- De eigenaar bekijkt de app per golf op `integration/golf-<n>`. Start die alleen op verzoek, in een
  eigen worktree, met de Aspire-stack, en stop hem als de eigenaar klaar is.
