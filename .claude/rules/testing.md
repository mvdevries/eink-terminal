# Rule: tests

- **Every change comes with tests.** Backend: unit tests (TUnit) for `Domain` and `Application`, and
  Reqnroll scenarios (Gherkin) for behaviour/flows, with Testcontainers (Postgres) for integration.
  Frontend: unit tests (Vitest) for `domain`, `application` and the view models/components of
  `presentation`, and playwright-bdd scenarios for user flows.
- **Scenarios test user flows, nothing smaller.** Validation rules, sent fields, text per state,
  sorting/filtering, protocol details, busy/loading states, timings and translations belong in
  unit/component tests (and `i18n:check`), not in scenarios. One flow per screen shows that it works in
  the browser; the variations belong in unit tests.
- **Unit tests mirror the layers**, one test file per source file. A test is named
  `given <state> when <action> then <result>` with arrange/act/assert separated by blank lines. In C#
  the method name is PascalCase without underscores (`GivenXWhenYThenZ`) and the readable name goes in
  TUnit's `[DisplayName("given … when … then …")]` under `[Test]`.
- Gherkin scenarios are written in plain English sentences a user recognises; reuse existing steps
  before you add new ones. Wait for repeated checks up to a timeout, never with fixed pauses.
- Test data is generic and comes from the test builders/`support`. **Never real device ids, API keys,
  server names, addresses or tokens** in tests, fixtures or recordings.
- Every state and every error in the design and the documentation has a test: a scenario when it is part
  of a user flow, otherwise a unit/component test.
- **No test-driven development.** Write the code first and the tests after; do not work from red to
  green.
- **Only checker subagents run tests, lint, typechecks and builds.** Build agents run nothing and the
  lead runs nothing (see `orchestration.md`). A checker runs them, reads the output and reports; a build
  agent never claims that something passes.
- **Every test on one layer.** A rule is tested where it lives (domain/application); other layers only
  prove that they use it, with one test, not with all variants again.
- **Device, scheduler and render flows belong in the C# integration layer** (Reqnroll +
  Testcontainers), not in the browser. Integration tests share one host and database per test class and
  reset per test.
- **Browser e2e only for real UI flows**, one per screen, on the wide viewport by default; the narrow
  one only for scenarios tagged `@narrow` (shell/navigation). Real-stack stays a short smoke test.
- **A final check takes at most ~10 minutes.** Checkers run targeted tests during iteration and the full
  suite once at the end; no long manual walkthroughs when a test covers the same.
