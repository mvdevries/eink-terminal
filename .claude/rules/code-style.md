# Regel: code-stijl

Algemeen (backend en frontend):

- Houd functies klein en laat ze één ding doen. Een naam beschrijft wat de functie doet; te
  uitgebreid is beter dan niet duidelijk genoeg.
- Respecteer de lagen; afhankelijkheden wijzen alleen naar binnen (zie `CLAUDE.md`). Lint
  bewaakt dit — repareer een grensoverschrijding, onderdruk de regel niet.
- Voeg een afhankelijkheid (NuGet/npm) alleen toe met een reden in de pull request, en alleen
  als de briefing dat toelaat; sporen wijzigen geen lock-files (alleen golf 0 voegt pakketten toe).

Backend (.NET 11 / C#):

- Domein-objecten zijn aggregates/value objects met strongly-typed ids (`DeviceId(Guid)` e.d.,
  nieuwe ids via `Guid.CreateVersion7()`); ports zijn C#-interfaces in `Application/Ports`
  (besluit G0-6/G0-9). Foutafhandeling via `Result`/`Error`, geen excepties voor
  verwachte fouten.
- Backend-foutteksten in het Engels op foutcode; de UI vertaalt (besluit G0-10). Geen hardcoded
  connectiestrings of secrets; configuratie via `IOptions`. EF Core-configuratie per context in
  de eigen `IEntityTypeConfiguration`; alleen B-Platform schrijft migraties en de `DbContext`.

Frontend (Angular 22 / TypeScript):

- Moderne Angular: standalone components, signals, `OnPush`, `inject()`, signal inputs/outputs en
  de ingebouwde control flow (`@if`, `@for` met `track`). Geen NgModules, geen `any`.
- Strikte TypeScript (`strict: true`; `exactOptionalPropertyTypes` staat uit vanwege de
  gegenereerde client, besluit G0-13). Domein-objecten zijn `readonly` interfaces en branded
  primitives met pure functies; geen classes met gedrag in `domain`. Interfaces zijn abstracte
  classes die als DI-token dienen. Selector-prefix is `eink`; routing via paden op `/`.
- Gebruikersteksten staan in `public/i18n/en|nl/` (één bestand per namespace), nooit hardgecodeerd.
- Kleuren, ruimte en maten komen uit de semantische tokens in `frontend/src/styles/`. Geen
  hexcodes of pixelwaarden die bij een token horen in een component. Gebruik logische
  CSS-eigenschappen (`margin-inline-start`, niet `margin-left`). Iconen gebruiken `currentColor`.
  Interactieve elementen zijn echte `button`, `a`, `input` en `label`.
