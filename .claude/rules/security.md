# Regel: security

- **Alles wat van buiten komt is niet te vertrouwen**: wat het device stuurt (`/api/*`: setup,
  status, logs, headers), de data die app-datascripts ophalen, geüploade app-zips en hun
  `app.json`, en in de UI alle data uit de `/mgmt`-API. Behandel het als tekst/onvertrouwde invoer;
  valideer op de grens.
- **Device-protocol:** verifieer de HMAC (timestamp en nonce, beide header-casings) voordat je een
  verzoek vertrouwt; wijs replays en scheve klokken af. Auto-provision maakt een *pending* device,
  nooit direct een vertrouwd device.
- **App-sandbox:** datascripts draaien in de Jint-sandbox, zonder toegang tot het bestandssysteem,
  processen of willekeurige netwerkbestemmingen; alleen de databronnen die het manifest toestaat.
  Valideer `app.json` en de bestandslijst bij import; weiger paden buiten de app.
- **Secrets:** `ApiToken`, `AppSecret` en de DataProtection-sleutelring staan versleuteld in de DB.
  De UI leest, bewaart, logt of verstuurt nooit een wachtwoord of API-token. App-secrets mag de
  beheer-UI wel ophalen en achter een oogje tonen (besluit G2-19); ze worden nooit gelogd of in
  `localStorage` bewaard. Log in een productie-build geen gegevens uit verzoeken, de sessie of de RPC.
- **Frontend:** nooit `innerHTML`, `outerHTML`, `insertAdjacentHTML`, `document.write`, `eval`,
  `new Function` of `DomSanitizer.bypassSecurityTrust*`, en nooit `[innerHTML]` binden. Maak van
  data nooit een link of een image-bron. Externe links krijgen `rel="noopener noreferrer"`. De
  Content-Security-Policy in `index.html` dwingt af: geen externe scripts, stijlen, fonts of
  telemetrie — fonts en assets zijn lokaal. `localStorage` houdt alleen voorkeuren, nooit secrets.
- **De render-worker draait offline:** headless Playwright met lokale fonts, geen externe requests.
