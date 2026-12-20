# EInk Terminal

Een self-hosted BYOS-server (Bring Your Own Server) voor een TRMNL OG e-ink-device. De
server plant en rendert schermen tot 2-bit PNG's (800×480) en serveert die aan het device;
een beheer-UI laat je apparaten koppelen, schermen plannen en mini-apps beheren. Alles
draait op je eigen netwerk — er gaat niets naar buiten.

> **Status:** in ontwikkeling. Elke merge naar `main` levert een release op met Docker-images
> en de mini-app-zips; zie [Releases](../../releases).

Zie [`CLAUDE.md`](CLAUDE.md) voor de architectuur en de werkafspraken, en [`docs/`](docs/)
voor het technisch ontwerp (`docs/technical/`), het design (`docs/design/`) en de user
stories (`docs/stories/`).

## Wat het doet

- Een **BYOS-server** voor je eigen TRMNL OG: het device haalt zijn scherm bij jóuw server
  op, niet bij een clouddienst.
- **Apparaten koppelen en beheren**: een nieuw device meldt zich automatisch als *pending*;
  jij keurt het goed (claim) en geeft het een naam. Status, batterij, signaal en laatste
  contact zie je in de UI.
- **Schermen plannen**: per device een rooster met dagplannen en tijdblokken; elk blok toont
  een slide, los of als split.
- **Mini-apps**: installeerbare app-zips (manifest + view + databron) die in een sandbox
  draaien, met instellingen en secrets per app.
- **Render naar e-ink**: de server rendert HTML/CSS/JS headless naar een 2-bit
  grijswaarden-PNG (≤ 90 KB) met dithering, precies voor het TRMNL-scherm.
- **Beheer-UI** (Paper & Ink-design): overzicht, apparaatdetail, rooster, apps,
  render-historie en instellingen. Beschikbaar in het Nederlands en Engels.
- **Zelf te hosten**: draait in Docker achter een reverse proxy; geen externe
  afhankelijkheden, fonts en assets zijn lokaal.

## Vereisten

- Een **TRMNL OG** e-ink-device (800×480, 2-bit grijs).
- **Docker** om de server en de render-worker te draaien, achter een reverse proxy met HTTPS.
- Een recente browser voor de beheer-UI.
- Om lokaal te ontwikkelen: de **.NET 11 SDK**, **Node.js** en **Aspire**.

## Installatie

De images staan op GitHub Container Registry: `ghcr.io/mvdevries/eink-terminal-api` en
`ghcr.io/mvdevries/eink-terminal-render-worker` (tags: versie, `<major>.<minor>` en `latest`, voor
`linux/amd64` en `linux/arm64`). Zelf bouwen kan met `scripts/build-images` (de versie komt uit de
laatste git-tag, of uit `EINK_VERSION`); met `--push` gaan ze naar de registry uit
`EINK_IMAGE_REGISTRY`, met `--save <bestand.tar>` naar een tar voor `docker load`. Draai de server (met de beheer-UI), de render-worker en een Postgres-database met
Docker Compose, met de server achter een reverse proxy. Je wijst je TRMNL OG naar de URL van je
server (de BYOS-instelling van het device); het device meldt zich dan vanzelf aan als *pending*, waarna je het in de UI claimt.

## Lokaal draaien

Start alles met Aspire; de beheer-UI draait op poort 4306.

```bash
cd backend
dotnet run --project src/AppHost
```

Aspire start Postgres, de API, de render-worker en de frontend samen. Zie
[`CLAUDE.md`](CLAUDE.md) voor de commando's (bouwen, testen, verify) en de projectstructuur.

## Goed om te weten

- Het device praat met de server over een eigen protocol op `/api` (setup, display, logs),
  met een token per device.
- De beheer-UI praat met de API op `/mgmt`; de OpenAPI-client wordt gegenereerd, staat
  ingecheckt en wordt nooit met de hand aangepast.
- Secrets (device-tokens, app-secrets, sleutels) staan versleuteld in de database; de UI
  toont of logt ze nooit.
- De render-worker draait offline: een headless browser met lokale fonts, geen externe
  requests.
- Achter een reverse proxy zet je de publieke basis-URL via configuratie, zodat het device
  een bereikbaar beeld-adres krijgt.

## Niet gelieerd aan TRMNL

Dit is een onafhankelijke, zelfgebouwde BYOS-server voor het TRMNL OG-device. Het is geen
officieel product van en niet verbonden aan TRMNL / usetrmnl.com.

## Licentie

Nog te bepalen.
