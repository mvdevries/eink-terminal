# Regel: planningsdocumenten

- **`docs/` staat lokaal en buiten git**: de technische spec (`docs/technical/` 01–11),
  `bouwplan.md`, `besluitenlog.md`, `open-vragen.md`, het design (`docs/design/`), de user stories
  (`docs/stories/`) en de leiding-notities (`docs/lead/`). Bouwagents **lezen** `docs/`; alleen de
  **lead** schrijft erin.
- **Begin met `docs/technical/bouwplan.md`:** dat geeft de golven, de werkwijze, de
  eigendomssplitsing en de acceptatie. Werk golf voor golf, één branch en één PR per groot spoor.
- **Voorrang:** voor gedrag en techniek wint de documentatie (`docs/technical/`) van het design;
  voor het uiterlijk wint het design (`docs/design/`). Een afwijking wordt met reden in
  `besluitenlog.md` genoteerd, nooit stilzwijgend gekozen.
- **Wijzig een besluit (`01`–`11`, `G0-x`) niet op eigen houtje.** Kan een besluit niet worden
  uitgevoerd, stop dan, meld het en stel een alternatief voor. Werk `besluitenlog.md` bij als
  tijdens de bouw iets wordt besloten of vastgesteld, en zet een punt in `open-vragen.md` als iets
  nog niet beslist kan worden.
- **De tekst van `docs/` gaat nooit als kopie in code, commits of PR's;** beschrijf de wijziging in
  je eigen woorden.
- **Scope is bevroren.** Voeg geen stap, functie, scherm of afhankelijkheid toe die niet in het
  bouwplan staat. Schrijf een idee op in `open-vragen.md` onder "Na de bouw" in plaats van het te
  bouwen; alleen de eigenaar beslist.
- **Bouw volgens het design én de documentatie.** Controleer je werk tegen beide voordat een spoor
  klaar heet. Afgerond werk wordt door een aparte checker-subagent gecontroleerd; afgekeurd werk
  gaat terug naar de agent die het bouwde.
- **Werk golf voor golf.** Begin niet aan de volgende golf voordat de eigenaar dat zegt. Sluit een
  golf af met een rapport, open de gestapelde PR's en wacht.
