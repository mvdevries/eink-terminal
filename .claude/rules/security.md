# Rule: security

- **Everything that comes from outside is untrusted**: what the device sends (`/api/*`: setup, status,
  logs, headers), the data that app data scripts fetch, uploaded app zips and their `app.json`, and in
  the UI all data from the `/mgmt` API. Treat it as text/untrusted input; validate at the boundary.
- **Device protocol:** verify the HMAC (timestamp and nonce, both header casings) before you trust a
  request; reject replays and skewed clocks. Auto-provisioning creates a *pending* device, never a
  trusted device right away.
- **App sandbox:** data scripts run in the Jint sandbox, without access to the file system, processes or
  arbitrary network destinations; only the data sources the manifest allows. Validate `app.json` and
  the file list on import; reject paths outside the app.
- **Secrets:** `ApiToken`, `AppSecret` and the DataProtection key ring are stored encrypted in the
  database. The UI never reads, stores, logs or sends a password or API token. The management UI may
  fetch app secrets and show them behind an eye toggle (decision G2-19); they are never logged or stored
  in `localStorage`. A production build logs no data from requests, the session or the RPC.
- **Frontend:** never `innerHTML`, `outerHTML`, `insertAdjacentHTML`, `document.write`, `eval`,
  `new Function` or `DomSanitizer.bypassSecurityTrust*`, and never bind `[innerHTML]`. Never turn data
  into a link or an image source. External links get `rel="noopener noreferrer"`. The
  Content-Security-Policy in `index.html` enforces: no external scripts, styles, fonts or telemetry —
  fonts and assets are local. `localStorage` only holds preferences, never secrets.
- **The render worker runs offline:** headless Playwright with local fonts, no external requests.
