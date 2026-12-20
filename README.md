# EInk Terminal

EInk Terminal is a self-hosted server for the [TRMNL](https://usetrmnl.com) OG e-ink display. Your TRMNL
fetches its screens from your own server instead of the cloud (BYOS, "bring your own server"). You plan what
it shows in a management UI, and the server renders every screen to a sharp 2-bit image for the display.

Everything runs on your own network. The only outgoing traffic comes from the mini-apps you install yourself,
and only to the hosts they declare.

## Screens

A few of the mini-apps that come with every release:

| | |
|---|---|
| ![Today: clock, weather and appointments](mini-apps/today/preview.png) | ![Agenda: the week ahead](mini-apps/agenda/preview.png) |
| ![Weather: today and the coming week](mini-apps/weather/preview.png) | ![Travel time: route with alternatives](mini-apps/commute/preview.png) |
| ![Indoor temperature per room](mini-apps/indoor-temperature/preview.png) | ![Advent of Code leaderboard](mini-apps/adventofcode/preview.png) |

## What you get

- **Your own TRMNL server.** The device talks only to your server, with signed requests (HMAC with a timestamp
  and a nonce, so requests cannot be replayed).
- **Pair devices safely.** A new device signs up by itself and waits as *pending* until you claim it and give
  it a name. You see its battery, signal, firmware and last contact.
- **Plan your screens.** Each device gets a week planning with day plans and time blocks. A block shows one or
  more apps, full screen or side by side, and the device cycles through them.
- **Button cycle.** Press the button on the back of the TRMNL to page through a row of screens you choose.
- **Mini-apps.** Install apps from a zip: a manifest, an HTML view and a data script. Data scripts run in a
  sandbox and may only reach the hosts they declare. Settings and secrets are stored per app, secrets
  encrypted.
- **Made for e-ink.** A headless browser renders each screen, dithers it and stores a 2-bit grayscale PNG of
  at most 90 KB, exactly what the TRMNL OG needs. The device only downloads an image again when it changed.
- **English and Dutch.** The management UI follows your browser or profile; the screens on the device,
  including the mini-apps, follow the display language you choose in the settings.
- **Management UI** that works on phone, tablet and desktop, and can be installed as a web app.

## Requirements

- A **TRMNL OG** (800×480, 2-bit grayscale) with firmware that supports a custom server.
- **Docker** with Docker Compose, on `linux/amd64` or `linux/arm64`.
- An address on which the TRMNL can reach the server. HTTPS through a reverse proxy is recommended.

## Getting started

1. Create a folder with this `compose.yml`:

   ```yaml
   services:
     postgres:
       image: postgres:17-alpine
       restart: unless-stopped
       environment:
         POSTGRES_DB: eink_terminal
         POSTGRES_USER: eink_terminal
         POSTGRES_PASSWORD: ${POSTGRES_PASSWORD:?set POSTGRES_PASSWORD in .env}
       volumes:
         - postgres-data:/var/lib/postgresql/data
       healthcheck:
         test: ["CMD-SHELL", "pg_isready -U eink_terminal -d eink_terminal"]
         interval: 5s
         retries: 10

     api:
       image: ghcr.io/mvdevries/eink-terminal-api:latest
       restart: unless-stopped
       ports:
         - "8080:8080"
       environment:
         TZ: ${TZ:-Europe/Amsterdam}
         ConnectionStrings__Postgres: Host=postgres;Database=eink_terminal;Username=eink_terminal;Password=${POSTGRES_PASSWORD}
         EinkTerminal__BaseUrl: http://api:8080
         EinkTerminal__PublicBaseUrl: ${PUBLIC_URL:?set PUBLIC_URL in .env}
         RenderWorker__BaseUrl: http://render-worker:8080
       volumes:
         - eink-data:/data
       depends_on:
         postgres:
           condition: service_healthy
         render-worker:
           condition: service_started

     render-worker:
       image: ghcr.io/mvdevries/eink-terminal-render-worker:latest
       restart: unless-stopped
       environment:
         TZ: ${TZ:-Europe/Amsterdam}

   volumes:
     postgres-data:
     eink-data:
   ```

2. Add a `.env` file next to it:

   ```
   POSTGRES_PASSWORD=choose-a-long-random-password
   PUBLIC_URL=https://eink.example.com
   TZ=Europe/Amsterdam
   ```

   `PUBLIC_URL` is the address on which your TRMNL reaches the server.

3. Start it:

   ```
   docker compose up -d
   ```

   The database is created and migrated on the first start.

4. Open the management UI on port 8080 (or your `PUBLIC_URL`) and create your account. There is one account
   per server.

## Connecting your TRMNL

1. In the management UI, open **Overview** and choose **Pair new device**. The first step shows the server URL
   to use.
2. Hold the button on the back of the TRMNL, join its Wi-Fi network and choose **Custom server**. Enter the
   server URL and your own Wi-Fi details.
3. The device signs up by itself and appears in the pairing screen. Give it a name and finish pairing.
4. Give the device a planning with one or more apps. It picks up the new screen at its next refresh.

## Mini-apps

Every [release](../../releases) has the mini-apps as zip files. Download the ones you want and upload them in
the management UI under **Apps**. Then fill in their settings and secrets.

| App | Shows | Needs |
|---|---|---|
| Today | Clock, weather, appointments and travel time | Location; optional iCal URLs and a TomTom API key |
| Agenda | Your week, with work, private and birthdays | One or more iCal URLs |
| Weather | Weather now and the coming week | Location (uses Open-Meteo, no key needed) |
| Commute | Travel time with alternatives and traffic messages | Start and end address and a TomTom API key |
| Indoor temperature | Temperature and humidity per room | A Homey Pro on your network and its API key |
| Downloads | Transmission downloads | The Transmission RPC address |
| Sun path | The path of the sun today | Location (computed offline) |
| Advent of Code | Your private Advent of Code leaderboard | Leaderboard id, member id and session cookie |

Every mini-app speaks English and Dutch and follows the display language from the settings. A mini-app is a
zip with an `app.json` manifest, a view and a data script; the apps in [`mini-apps/`](mini-apps) are a good
starting point for your own.

## Configuration

The server reads its settings from environment variables.

| Variable | Meaning | Default |
|---|---|---|
| `ConnectionStrings__Postgres` | Connection string of the Postgres database | required |
| `EinkTerminal__PublicBaseUrl` | Address on which devices reach the server, used in image URLs | required |
| `EinkTerminal__BaseUrl` | Internal address of the server, used by the render worker to fetch screens | `http://localhost:4304` |
| `RenderWorker__BaseUrl` | Internal address of the render worker | `http://localhost:4305` |
| `EinkTerminal__TimeZone` | Time zone for plannings, for example `Europe/Amsterdam`; empty uses `TZ` | empty |
| `EinkTerminal__KnownProxies__0`, `__1`, … | IP addresses of reverse proxies whose forwarded headers are trusted | none |
| `EinkTerminal__KnownNetworks__0`, `__1`, … | Networks of reverse proxies, for example `172.18.0.0/16` | none |

Installed apps and rendered images live in `/data` inside the `api` container. Keep that on a volume, just like
the Postgres data.

## Reverse proxy and HTTPS

Put the `api` service behind a reverse proxy such as Traefik, Caddy or nginx and forward everything to port
8080. Add the address or network of the proxy to `EinkTerminal__KnownProxies__0` or
`EinkTerminal__KnownNetworks__0`, so the server trusts the forwarded headers. The render worker only needs to
be reachable by the `api` service; do not publish it.

## Updating

Every merge to `main` produces a new release. The images are tagged with the version, `<major>.<minor>` and
`latest`. Pin a version in `compose.yml` to update on your own schedule, then run:

```
docker compose pull
docker compose up -d
```

Database migrations run automatically on start. Back up the Postgres volume before you move to a new major
version.

## Good to know

- The TRMNL only fetches a new image at its own refresh moment. A change you save reaches the display at the
  next refresh, or right away when you press its button.
- Secrets of mini-apps are encrypted in the database, never logged and never stored in the browser.
- The render worker has no internet access of its own: it renders with local fonts and blocks all external
  requests.

## Troubleshooting

**The device does not appear when pairing**
- Check that the TRMNL can reach the server URL: open `<server URL>/health/ready` from a device on the same
  network.
- Look at the logs with `docker compose logs api`.

**Screens stay blank or show an error**
- Open **History** in the management UI: every render shows its status and error.
- Check that the render worker runs: `docker compose logs render-worker`.

**Image URLs point to the wrong address**
- Set `EinkTerminal__PublicBaseUrl` to the address the device uses, and add your reverse proxy to
  `EinkTerminal__KnownProxies__0` or `EinkTerminal__KnownNetworks__0`.

Still stuck? Open an [issue](../../issues) with the version and what you see. Please leave out personal data
such as addresses, device ids, API keys and calendar URLs.

## Development

The backend is .NET 11 with Postgres, the management UI is Angular 22 and the render worker uses Playwright.
Run the whole stack locally with [Aspire](https://aspire.dev):

```
cd backend
dotnet run --project src/AppHost
```

The management UI then runs on http://localhost:4306 and a device simulator on http://localhost:4307. Read
[CONTRIBUTING.md](CONTRIBUTING.md) for the layout, the tests and the release flow.

## Contributing

Bug reports, ideas and pull requests are welcome. Read [CONTRIBUTING.md](CONTRIBUTING.md) first. Security
problems go through [SECURITY.md](SECURITY.md).

## How this was made

EInk Terminal was built with the help of AI. Most of the code, the tests and the documentation were written by
[Claude](https://www.anthropic.com/claude), an AI assistant from Anthropic, working under the direction of the
maintainer. The maintainer decides what goes in, reviews the changes and is responsible for the result. The
tests and the pipelines in this repository are there to check the work, whoever wrote it.

## Trademarks

TRMNL is a trademark of its owner. EInk Terminal is an independent project and is not affiliated with or
endorsed by TRMNL. Advent of Code, Homey, TomTom and Transmission belong to their respective owners.

## License

EInk Terminal is released under the [MIT License](LICENSE).

## Credits

- The device protocol follows the TRMNL BYOS documentation and the reference server
  [Terminus](https://github.com/usetrmnl/terminus).
- Weather data in the mini-apps comes from [Open-Meteo](https://open-meteo.com) under
  [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
- Fonts: [IBM Plex](https://github.com/IBM/plex), [Newsreader](https://github.com/productiontype/Newsreader)
  and [Inter](https://github.com/rsms/inter), all under the SIL Open Font License 1.1.
- Rendering with [Playwright](https://playwright.dev), data scripts run in [Jint](https://github.com/sebastienros/jint).
