# Regel: git en pull requests

- **Branchnamen bepalen de versie:** `feature/<naam>` voor nieuwe functies, `fix/<naam>` voor
  reparaties, `breaking/<naam>` voor wijzigingen die niet achterwaarts compatibel zijn.
- **Wijzigingen gaan via een branch en een pull request, nooit direct naar `main`.** Alleen de
  eigenaar merget, en alleen op zijn woord. Documentatie (`docs/`, `README.md`, `CLAUDE.md`) mag
  door de lead direct op `main`; code gaat altijd via een PR.
- **Gestapelde pull requests.** Elk groot spoor krijgt een eigen PR; de basis is de branch van het
  vorige spoor in de stapel (golf 0 = `feature/fundament`). De eigenaar merget van onder naar boven.
  **Merge zelf nooit een PR.**
- **Integratie loopt doorlopend** op `integration/golf-<n>`: de lead voegt elk spoor zodra het
  landt samen op die branch; een checker draait daar de stack.
- **Iedere agent werkt in een eigen git-worktree** (ook checkers en herstelagents), nooit in de
  hoofdcheckout. De worktrees staan onder `.claude/worktrees/` en zijn git-genegeerd.
- Commits, PR-titels en -beschrijvingen zijn in het **Nederlands** (zie `taal.md`). Schrijf een
  PR-titel als een korte, duidelijke zin.
- **Maak PR's, reacties en reviews met `gh`**.
  Commits en `git push` blijven onder de naam van de eigenaar. Repo-instellingen (variables,
  secrets, environments, rulesets) alleen via gewone `gh` en alleen op verzoek.
- **Geen `Co-Authored-By` of enige andere Claude-attributie** in commits of PR's; nooit `--author`.
- **Houd mappen schoon.** Een lege map krijgt een `.gitkeep`; voeg je een echt bestand toe, verwijder
  dan de `.gitkeep`. Nooit een `.gitkeep` naast andere bestanden.
- Commit geen build-artefacten (`bin/`, `obj/`, `TestResults/`, `node_modules/`, `dist/`, …; zie
  `.gitignore`).
