# Real-stack smoke

Een end-to-end smoke tegen de echte Api via de Aspire-frontend, zonder `/mgmt`-mocks.
Het scenario (`features/real-stack/setup-login.feature`, tag `@real-stack`) doet:
first-run-setup, uitloggen, inloggen en de overview uit de echte backend.

Een tweede scenario (`features/real-stack/sleep-screen.feature`) draait na het eerste, logt in op het
aangemaakte account, installeert een kleine voorbeeld-app, kiest in Instellingen een app-view als
Slaapstand, slaat op en laadt de pagina opnieuw; de keuze moet er nog staan.

De gemockte run (`npm run test:e2e`) slaat `@real-stack` over. De real-stack-run draait
alleen dat ene project (`real-stack-chromium`, 1 worker, breed scherm) en start zelf geen dev-server.

## Draaien

Het scenario maakt het account aan, dus de database moet **vers** zijn (geen account).

1. Start de Aspire-stack met een lege Postgres (verwijder het oude volume/de oude data eerst):

   ```
   cd backend && dotnet run --project src/AppHost
   ```

2. Noteer de URL van de frontend in het Aspire-dashboard (poort `${PORT:-4306}`).

3. Draai de smoke:

   ```
   cd frontend
   EINK_BASE_URL=http://localhost:4306/ npm run test:e2e:real
   ```

Draai opnieuw? Begin dan weer met een verse database; op een server met een bestaand account
toont `/` geen setup meer en faalt het scenario.
