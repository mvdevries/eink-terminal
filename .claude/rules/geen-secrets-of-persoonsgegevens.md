# Regel: geen secrets of persoonsgegevens

- Zet nooit secrets, tokens, wachtwoorden, persoonsgegevens, echte servernamen of thuisadressen
  ergens in de repo: code, tests, fixtures, opnames, documentatie, commit-berichten of pull
  requests. De server van de eigenaar wordt nooit genoemd; gebruik `localhost` en de namen uit de
  Aspire-/ontwikkelomgeving.
- **Gebruik of noem nooit het persoonlijke e-mailadres van de eigenaar**, in geen enkel bestand,
  commit-bericht, pull request of issue. Commits gebruiken het adres dat git voor deze repo heeft
  ingesteld (het GitHub-noreply-adres) en dat wordt nooit overschreven: geen `--author`, geen
  `-c user.email`, geen wijziging van `user.email`. Contact loopt via GitHub.
- Device-ids, API-keys en voorbeelddata in tests en fixtures zijn generiek en verzonnen.
- Secrets horen in GitHub (of een wachtwoordkluis van de eigenaar), nooit in bestanden.
