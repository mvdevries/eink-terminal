# Contributing

Thanks for your interest in EInk Terminal. Bug reports, ideas and pull requests are welcome. This is a small
hobby project, so replies can take a few days.

## Before you start

- Open an issue first for anything bigger than a small fix, so we can agree on the approach.
- New mini-apps are welcome too; describe what the app shows and which data source it needs.
- Never put real device ids, addresses, API keys, calendar URLs or other personal data in issues, tests,
  previews or code. Test data and preview images are invented.

## Setting up

You need the [.NET 11 SDK](https://dotnet.microsoft.com), [Node.js](https://nodejs.org) 26, Docker and
[Aspire](https://aspire.dev).

```
cd frontend && npm ci
cd ../backend && dotnet run --project src/AppHost
```

Aspire starts Postgres, the API, the render worker, the management UI (http://localhost:4306) and a device
simulator (http://localhost:4307) together.

## Layout

```
backend/            .NET solution: Domain, Application, Infrastructure, Api, RenderWorker, AppHost, tests
frontend/           Angular management UI: domain, application, infrastructure, presentation, e2e
device-simulator/   A simulated TRMNL OG for local testing
mini-apps/          The mini-apps that ship as zips with every release
infrastructure/     Dockerfiles of the two images
scripts/            Image, zip and version scripts
```

Backend and frontend both follow a layered (hexagonal) structure, and dependencies point inwards: `Domain`
knows nothing of the other layers, ports are interfaces in `Application`, and `Infrastructure` implements them.
In the frontend `eslint-plugin-boundaries` guards this.

## Making a change

1. Branch from `main`. The branch name starts with the kind of change, because the release pipeline derives
   the version from it:
   - `breaking/…` for a change that breaks existing users (major version)
   - `feature/…` for a new feature (minor version)
   - `fix/…` for a fix or anything else (patch version)
2. Keep the code style of the project:
   - small functions that do one thing, with descriptive names (too verbose is better than not clear enough)
   - **no comments or docstrings in code**: explain in the pull request or the README instead
   - modern Angular (standalone components, signals, `OnPush`, the built-in control flow) and modern C#
     (strongly-typed ids, `Result`/`Error` instead of exceptions for expected errors)
   - texts users see live in `frontend/public/i18n/en/` and `frontend/public/i18n/nl/`, never in components
   - colours, spacing and sizes come from the tokens in `frontend/src/styles/`
3. Add tests. Unit tests for domain and application logic, Gherkin scenarios for user flows. Test names read
   `given <state> when <action> then <result>`.
4. Run everything locally (see below).
5. Open a pull request against `main` with a clear title (it becomes the release note) and a description of
   what changed and why. The pull request checks must pass.

Pull requests are squash merged, so the title of the pull request becomes the commit message on `main`.

## Tests and quality

Backend, from `backend/`:

```
dotnet build EinkTerminal.slnx -c Release
dotnet format EinkTerminal.slnx --verify-no-changes
dotnet test EinkTerminal.slnx -c Release
```

Frontend, from `frontend/`:

```
npm run lint
npm run typecheck
npm run i18n:check
npm test
npm run test:e2e
```

Device simulator, from `device-simulator/`:

```
dotnet test EinkTerminal.DeviceSimulator.slnx
```

- **Unit tests** use TUnit in the backend and Vitest in the frontend, and mirror the layers: one test file per
  source file.
- **Integration tests** are Reqnroll (Gherkin) scenarios that run against a real Postgres in Testcontainers.
  Device, scheduler and render flows are tested here, not in the browser.
- **End-to-end tests** are playwright-bdd scenarios that drive the management UI in Chromium, one flow per
  screen.

## Mini-apps

A mini-app is a folder in `mini-apps/` with an `app.json` manifest, one or more views and a data script that
runs in the Jint sandbox. The folder name is the slug of the app. Raise the `version` in `app.json` when you
change an app. `scripts/build-mini-app-zips.sh` builds the zips; the release does the same.

Every mini-app speaks English and Dutch:

- `app.json` holds the English texts and a `translations` block with the Dutch name, view names and labels:

  ```json
  "translations": {
    "nl": {
      "name": "Weer",
      "views": { "full": "Volledig" },
      "settings": { "latitude": "Breedtegraad" },
      "secrets": { "apiKey": "API-sleutel" }
    }
  }
  ```

- The display language reaches the app as the reserved setting `locale` (`en` or `nl`): as `ctx.settings.locale`
  in the data script and as `window.settings.locale` in the view. Keep the texts of both languages next to each
  other in the app. `locale` cannot be used as the key of an own setting.
- Preview images use invented data and the English texts.

## Pipelines and releases

- **CI** (`.github/workflows/ci.yml`): on every pull request it builds and tests the backend and the device
  simulator, lints, type-checks, tests and builds the frontend, runs the end-to-end tests and builds the
  mini-app zips. All jobs must pass before a pull request can be merged.
- **Release** (`.github/workflows/release.yml`): on every merge to `main` it determines the version, pushes
  the images `eink-terminal-api` and `eink-terminal-render-worker` to GitHub Container Registry (for
  `linux/amd64` and `linux/arm64`) and creates a tag and a GitHub release with the mini-app zips.
- **CodeQL** scans the C#, TypeScript and workflow code for security problems.
- **Dependabot** updates NuGet, npm, Docker and GitHub Actions monthly. Minor and patch updates arrive in one
  pull request per ecosystem, and major updates in a separate one so they can be reviewed on their own.

The version comes from the branch name of the merged pull request:

| Branch name   | Version bump |
|---------------|--------------|
| `breaking/…`  | major        |
| `feature/…`   | minor        |
| `fix/…`       | patch        |

The pipeline raises the latest `v<version>` tag by that kind of version (`scripts/next-version`). The version
is passed to the image build and is not committed.

## AI assistance

This project is itself built with AI assistance (see the README). You may use AI tools for your contribution
too, as long as you understand and have tested what you submit and it follows the rules above. You are
responsible for your pull request, not the tool.

## Reporting security problems

Please follow [SECURITY.md](SECURITY.md) and do not open a public issue.
