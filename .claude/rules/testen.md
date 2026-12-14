# Regel: tests

- **Elke wijziging komt met tests.** Backend: unit-tests (TUnit) voor `Domain` en `Application`,
  en Reqnroll-scenario's (Gherkin) voor gedrag/flows, met Testcontainers (Postgres) voor
  integratie. Frontend: unit-tests (Vitest) voor `domain`, `application` en de view-models/
  componenten van `presentation`, en playwright-bdd-scenario's voor user flows.
- **Scenario's testen user flows, niets kleiners.** Validatieregels, verzonden velden, tekst per
  staat, sortering/filtering, protocoldetails, busy/loading-staten, timings en vertalingen horen
  in unit-/componenttests (en `i18n:check`), niet in scenario's. Eén flow per scherm toont dat het
  in de browser werkt; de variaties horen in unit-tests.
- **Unit-tests spiegelen de lagen**, één testbestand per bronbestand. Een test heet
  `given <staat> when <actie> then <resultaat>` met arrange/act/assert gescheiden door lege regels.
  In C# is de methodenaam PascalCase zonder underscores (`GivenXWhenYThenZ`) en staat de leesbare
  naam in TUnit's `[DisplayName("given … when … then …")]` onder `[Test]`.
- Gherkin-scenario's staan in gewone zinnen die een gebruiker herkent; hergebruik bestaande steps
  voor je nieuwe toevoegt. Wacht met herhaalde checks tot een timeout, nooit met vaste pauzes.
- Testdata is generiek en komt uit de testbuilders/`support`. **Nooit echte device-ids, API-keys,
  servernamen, adressen of tokens** in tests, fixtures of opnames.
- Elke staat en elke fout in het design en de documentatie heeft een test: een scenario als het
  deel van een user flow is, anders een unit-/componenttest.
- **Geen test-driven development.** Schrijf eerst de code en daarna de tests; werk niet van rood
  naar groen.
- **Alleen checker-subagents draaien tests, lint, typechecks en builds.** Bouwagents draaien niets
  en de lead draait niets (zie `orchestratie.md`). Een checker draait ze, leest de uitvoer en
  meldt; een bouwagent beweert nooit dat iets slaagt.
- **Elke test op één laag.** Een regel wordt getest waar hij woont (domein/application); andere lagen
  bewijzen alleen dat ze hem gebruiken, met één test, niet met alle varianten opnieuw.
- **Device-, scheduler- en renderflows horen in de C#-integratielaag** (Reqnroll + Testcontainers),
  niet in de browser. Integratietests delen per testklasse één host en database en resetten per test.
- **Browser-e2e alleen voor echte UI-flows**, één per scherm, standaard op de brede viewport; de smalle
  alleen voor scenario's met `@narrow` (schil/navigatie). Real-stack blijft een korte smoke.
- **Een eindcontrole duurt hooguit ~10 minuten.** Checkers draaien tijdens iteratie gericht, de
  volledige suite één keer aan het eind; geen lange handmatige doorlopen als een test hetzelfde dekt.
