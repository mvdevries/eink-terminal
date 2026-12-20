# Device-simulator

Een losse ASP.NET-app die zich voordoet als een TRMNL OG. De C#-backend is het "device": hij
registreert zich bij de server, pollt `/api/display` met dezelfde headers als de firmware, downloadt
het beeld en slaapt `refresh_rate` seconden. Een webview toont het scherm (800×480), de status, een
fysieke knop en de requests. De simulator staat los van `backend/` en `frontend/`.

## Starten

Met de hele stack via Aspire (vanuit `backend/`):

```
dotnet run --project src/AppHost
```

De AppHost start de simulator als resource `device-simulator` op **http://localhost:4307**, wacht
op de api en zet `Simulator__ServerUrl` op het api-endpoint.

Los, zonder Aspire (vanuit `device-simulator/`):

```
dotnet run --project src/EinkTerminal.DeviceSimulator
```

Open daarna http://localhost:4307. Standaard praat hij met `http://localhost:4304`; dat pas je aan
in het instellingenpaneel of met `Simulator__ServerUrl`.

Tests (vanuit `device-simulator/`):

```
dotnet test EinkTerminal.DeviceSimulator.slnx
```

## Configuratie

| Sleutel | Standaard | Betekenis |
|---|---|---|
| `Simulator__ServerUrl` | `http://localhost:4304` | Server waar het device mee praat; overschrijft de opgeslagen waarde bij het starten |
| `Simulator__MacAddress` | `AA:BB:CC:00:11:22` | Verzonnen MAC-adres; overschrijft de opgeslagen waarde bij het starten |
| `Simulator__DataDirectory` | `device-simulator/.data` | Map voor `device-state.json` en het laatste beeld |

De state (registratie, instellingen, laatste beeld en `filename`) blijft bewaard over herstarts
heen. De `api_key` staat daarin onversleuteld; de map `.data` staat in `.gitignore`. Wijzig je de
server-URL of het MAC-adres, dan vergeet de simulator de registratie en doet hij opnieuw de setup.

## Wat hij nadoet

- `GET /api/setup` met `ID`, `FW-Version` en `Model: og` zolang er geen `api_key` is. Bij 200
  bewaart hij `api_key` en `friendly_id`; bij 404 blijft hij ongeregistreerd en slaapt hij.
- `GET /api/display` bij elke wake met `ID`, `Access-Token`, `Refresh-Rate`, `Battery-Voltage`,
  `FW-Version`, `RSSI`, `Width`, `Height`, `Model` en `Update-Source`:
  `timer` (geplande wake of "Wake" in de webview), `EXT1` (knop) of `powercycle` (eerste call na
  een (gesimuleerde) herstart).
- Het beeld uit `image_url` wordt gedownload, behalve als de `filename` gelijk is aan de vorige
  (dedup zoals op het device). Een beeld groter dan 90.000 bytes wordt geweigerd.
- `reset_firmware: true` wist de registratie.
- Bij een fout (niet-200, time-out, mislukte download, te groot beeld) stuurt hij
  `POST /api/log` met de foutmelding, behalve bij 401/403.
- Slaapduur = `refresh_rate` / snelheidsfactor (1–1000, minimaal 1 seconde).
- Mislukt `/api/setup` (404, fout of geen antwoord), dan probeert hij het na `SetupRetrySeconds`
  opnieuw (standaard 30 s, instelbaar in het instellingenpaneel, ook geschaald met de
  snelheidsfactor). De echte firmware kan hier anders wachten; dit is een keuze van de simulator.

De registratiestatus in de webview is een afleiding: *pending* zolang de server het
setup-beeld (of status 202) teruggeeft, *gekoppeld* zodra er een ander beeld komt.

## Bediening (`/sim`)

| Methode | Pad | Doel |
|---|---|---|
| `GET` | `/sim/status` | Status, instellingen en de laatste 50 requests |
| `PUT` | `/sim/settings` | Server-URL, MAC, firmware, batterij, RSSI, snelheidsfactor, setup-retry, batterij-ontlading |
| `POST` | `/sim/button` | Knop indrukken: direct wakker met `EXT1` |
| `POST` | `/sim/restart` | Herstart: direct wakker met `powercycle` |
| `POST` | `/sim/wake` | Wekken zonder knop (debug), met `timer` |
| `DELETE` | `/sim/registration` | Registratie wissen (vergeet de `api_key`) |
| `GET` | `/sim/image` | Het huidige beeld |

In de request-log staat een `Access-Token` (en de `api_key` uit de setup-response) als `••••`
plus de laatste vier tekens.
