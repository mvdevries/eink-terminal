# Regel: taal

- **Code is in het Engels**: namen van variabelen, functies, classes, bestanden, CSS-classes,
  vertaalsleutels en logregels, en de namen van tests en scenario's.
- **De publieke bestanden zijn in het Engels**: `README.md`, `CONTRIBUTING.md`, `SECURITY.md`,
  `LICENSE` en de templates in `.github/` (pull request en issues). Zij zijn voor bezoekers van
  de publieke repository.
- **De interne documentatie, commits en pull requests zijn in het Nederlands**: `docs/` (de
  technische spec 01–11, `bouwplan.md`, `besluitenlog.md`, `open-vragen.md`, de stories en het
  design), `CLAUDE.md` en `.claude/rules/`, commit-berichten, pull request-titels en
  -beschrijvingen. Branchnamen mogen Engels (zie de git-regel).
- De enige teksten die de gebruiker ziet staan in `frontend/public/i18n/en/` en
  `frontend/public/i18n/nl/` (en latere talen), nooit hardgecodeerd in componenten.
  Backend-foutteksten zijn in het Engels; de UI vertaalt op foutcode (besluit G0-10).
- Overleg met de eigenaar mag in elke taal; wat in de repo belandt volgt deze regel.
