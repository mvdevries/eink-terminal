# Rule: orchestration (lead, build agents, checkers)

This project is built by a team of agents. The roles are strictly separated.

- **The lead (main agent) builds nothing and runs nothing.** The lead writes no code, no config and no
  markup — no formatter, no tsconfig flag, no one-line fix either. The lead runs no build, test, lint,
  typecheck, migration, Docker or app. What the lead does do: write the briefings, start build agents
  and checker subagents, handle the git integration (merging into the integration branch, branches,
  pull requests), keep the documentation (`docs/`, the decision log, `open-vragen.md`) and the progress
  page up to date. The lead **does not merge pull requests** (only the owner merges).
- **Build agents only write.** They write code and tests and commit, but **run nothing** — no
  `dotnet build/test/format`, no `ng`/`npm`/`tsc`/`eslint`/`prettier`, no migrations, no Docker, not the
  app or Aspire. A build agent therefore never reports "it passes/works".
- **Checker subagents verify.** They run the builds, tests, lint, typecheck and the verify scripts, and
  check the work against the documentation, the design and the user stories. They write no production
  code; rejected work goes back to the build agent that made it.
- **Every code or config change goes through a build agent; every build/test/verify and every review
  of the content through a checker subagent.** When a verify fails, the lead sends a build agent back
  with the error — nobody else fixes it, and never the lead.
- **Every subagent works in its own git worktree** (build, checker and repair agents), never in the
  main checkout, and only in the paths it owns (see `bouwplan.md`, "Eigendom van bestanden").
- **No TDD.** Code first, then the tests and scenarios; a checker runs them.
- **Reporting:** a build agent reports briefly to the lead at the start, after each part or ~10 files
  (with a percentage), as soon as it is stuck (with the reason) and at the end (files, deviations,
  decisions, what did not work). Keep reports short (~30 lines); no long file lists.
- **Never the Fable model**, for any agent. Use Opus, Sonnet or Haiku as assigned in `bouwplan.md`.
