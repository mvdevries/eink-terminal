# Regel: orchestratie (lead, bouwagents, checkers)

Dit project wordt gebouwd door een team van agents. De rollen zijn strikt gescheiden.

- **De lead (hoofdagent) bouwt niets en draait niets.** De lead schrijft geen code, geen config
  en geen opmaak — ook geen formatter, geen tsconfig-vlag, geen eenregelige fix. De lead draait
  zelf geen build, test, lint, typecheck, migratie, Docker of app. Wat de lead wél doet: de
  briefings schrijven, bouwagents en checker-subagents starten, de git-integratie (merge naar de
  integratiebranch, branches, pull requests), de documentatie (`docs/`, het
  besluitenlog, `open-vragen.md`) en de voortgangspagina bijhouden. De lead **merget geen PR's**
  (alleen de eigenaar merget).
- **Bouwagents schrijven alleen.** Ze schrijven code en tests en committen, maar **draaien niets**
  — geen `dotnet build/test/format`, geen `ng`/`npm`/`tsc`/`eslint`/`prettier`, geen migraties,
  geen Docker, niet de app of Aspire. Een bouwagent meldt dus nooit "het slaagt/werkt".
- **Checker-subagents controleren.** Zij draaien de builds, tests, lint, typecheck en de
  verify-scripts, én controleren het werk inhoudelijk tegen de documentatie, het design en de
  user stories. Zij schrijven geen productiecode; afgekeurd werk gaat terug naar de bouwagent die
  het maakte.
- **Elke code- of configwijziging gaat via een bouwagent; elke build/test/verify en elke
  inhoudelijke controle via een checker-subagent.** Loopt een verify stuk, dan stuurt de lead een
  bouwagent terug met de foutmelding — niemand anders fixt het, en de lead nooit zelf.
- **Iedere subagent werkt in een eigen git-worktree** (bouw-, checker- en herstelagents), nooit in
  de hoofdcheckout, en alleen in de paden die hij bezit (zie `bouwplan.md`, "Eigendom van
  bestanden").
- **Geen TDD.** Code eerst, daarna de tests en scenario's; een checker draait ze.
- **Rapporteren:** een bouwagent meldt de lead kort bij de start, na elk onderdeel of ~10
  bestanden (met %), zodra hij vastzit (met reden) en aan het eind (bestanden, afwijkingen,
  besluiten, wat niet lukte). Houd rapporten beknopt (~30 regels); geen lange bestandslijsten.
- **Nooit het Fable-model**, voor geen enkele agent. Gebruik Opus, Sonnet of Haiku zoals in
  `bouwplan.md` toegewezen.
