# Rule: running and publishing

- **Run the stack locally through the Aspire AppHost** (`cd backend && dotnet run --project src/AppHost`):
  Postgres, the Api, the RenderWorker and the frontend dev server together. The frontend dev server runs
  with `start:aspire` (port `${PORT:-4306}`) and proxies `/mgmt` and `/api` to
  `services__api__http__0 ?? http://localhost:4304`.
- **Only checker subagents run things** (build, test, lint, typecheck, verify scripts, the Aspire stack
  or the app). The lead and build agents run nothing (see `orchestration.md`). Start a long-running
  process (`dotnet run`, `ng serve`) as a background task, not in a terminal pane.
- **Every merge to `main` is a release.** The release workflow derives the version from the name of the
  merged branch (`breaking/*` = major, `feature/*` = minor, everything else = patch), creates the tag,
  pushes the images to GHCR and attaches the mini-app zips to the GitHub release. Never build or upload a
  release by hand and never create a version tag yourself.
- **Never change the visibility or settings of the repository** (rulesets, secrets, environments,
  variables); those are for the owner.
- The owner reviews the app per wave on `integration/golf-<n>`. Only start it on request, in its own
  worktree, with the Aspire stack, and stop it when the owner is done.
