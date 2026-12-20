# Real-stack smoke

An end-to-end smoke test against the real Api through the Aspire frontend, without `/mgmt` mocks. The
scenario (`features/real-stack/setup-login.feature`, tag `@real-stack`) runs the first-run setup, signs
out, signs in and opens the overview from the real backend.

A second scenario (`features/real-stack/sleep-screen.feature`) runs after the first: it signs in to the
account that was created, installs a small sample app, chooses an app view as the sleep screen in
Settings, saves and reloads the page; the choice must still be there.

The mocked run (`npm run test:e2e`) skips `@real-stack`. The real-stack run only runs that one project
(`real-stack-chromium`, 1 worker, wide screen) and starts no dev server of its own.

## Running

The scenario creates the account, so the database must be **fresh** (no account).

1. Start the Aspire stack with an empty Postgres (remove the old volume/data first):

   ```
   cd backend && dotnet run --project src/AppHost
   ```

2. Note the URL of the frontend in the Aspire dashboard (port `${PORT:-4306}`).

3. Run the smoke test:

   ```
   cd frontend
   EINK_BASE_URL=http://localhost:4306/ npm run test:e2e:real
   ```

Running it again? Start with a fresh database again; on a server with an existing account `/` no longer
shows the setup and the scenario fails.
