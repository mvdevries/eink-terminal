# Device simulator

A standalone ASP.NET app that pretends to be a TRMNL OG. The C# backend is the "device": it registers
with the server, polls `/api/display` with the same headers as the firmware, downloads the image and
sleeps for `refresh_rate` seconds. A web view shows the screen (800×480), the status, a physical button
and the requests. The simulator is separate from `backend/` and `frontend/`.

## Starting

With the whole stack through Aspire (from `backend/`):

```
dotnet run --project src/AppHost
```

The AppHost starts the simulator as the resource `device-simulator` on **http://localhost:4307**, waits
for the api and sets `Simulator__ServerUrl` to the api endpoint.

On its own, without Aspire (from `device-simulator/`):

```
dotnet run --project src/EinkTerminal.DeviceSimulator
```

Then open http://localhost:4307. By default it talks to `http://localhost:4304`; change that in the
settings panel or with `Simulator__ServerUrl`.

Tests (from `device-simulator/`):

```
dotnet test EinkTerminal.DeviceSimulator.slnx
```

## Configuration

| Key | Default | Meaning |
|---|---|---|
| `Simulator__ServerUrl` | `http://localhost:4304` | Server the device talks to; overrides the stored value on start |
| `Simulator__MacAddress` | `AA:BB:CC:00:11:22` | Invented MAC address; overrides the stored value on start |
| `Simulator__DataDirectory` | `device-simulator/.data` | Folder for `device-state.json` and the last image |

The state (registration, settings, last image and `filename`) is kept across restarts. The `api_key` is
stored in it unencrypted; the `.data` folder is in `.gitignore`. When you change the server URL or the
MAC address, the simulator forgets the registration and runs the setup again.

## What it mimics

- `GET /api/setup` with `ID`, `FW-Version` and `Model: og` as long as there is no `api_key`. On 200 it
  stores `api_key` and `friendly_id`; on 404 it stays unregistered and sleeps.
- `GET /api/display` on every wake with `ID`, `Access-Token`, `Refresh-Rate`, `Battery-Voltage`,
  `FW-Version`, `RSSI`, `Width`, `Height`, `Model` and `Update-Source`: `timer` (planned wake or "Wake"
  in the web view), `EXT1` (button) or `powercycle` (first call after a (simulated) restart).
- The image from `image_url` is downloaded, unless the `filename` equals the previous one (deduplication
  as on the device). An image larger than 90,000 bytes is refused.
- `reset_firmware: true` clears the registration.
- On an error (not 200, time-out, failed download, image too large) it sends `POST /api/log` with the
  error, except for 401/403.
- Sleep time = `refresh_rate` / speed factor (1–1000, at least 1 second).
- When `/api/setup` fails (404, error or no answer), it tries again after `SetupRetrySeconds` (30 s by
  default, adjustable in the settings panel, also scaled by the speed factor). The real firmware may wait
  differently here; this is a choice of the simulator.

The registration status in the web view is derived: *pending* as long as the server returns the setup
image (or status 202), *paired* as soon as another image arrives.

## Control (`/sim`)

| Method | Path | Purpose |
|---|---|---|
| `GET` | `/sim/status` | Status, settings and the last 50 requests |
| `PUT` | `/sim/settings` | Server URL, MAC, firmware, battery, RSSI, speed factor, setup retry, battery drain |
| `POST` | `/sim/button` | Press the button: wake right away with `EXT1` |
| `POST` | `/sim/restart` | Restart: wake right away with `powercycle` |
| `POST` | `/sim/wake` | Wake without the button (debug), with `timer` |
| `DELETE` | `/sim/registration` | Clear the registration (forgets the `api_key`) |
| `GET` | `/sim/image` | The current image |

In the request log an `Access-Token` (and the `api_key` from the setup response) is shown as `••••` plus
the last four characters.
