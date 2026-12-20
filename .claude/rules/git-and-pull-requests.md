# Rule: git and pull requests

- **Branch names determine the version:** `feature/<name>` for new features, `fix/<name>` for fixes and
  anything else, `breaking/<name>` for changes that are not backwards compatible.
- **Every change goes through a branch and a pull request, never directly to `main`.** The ruleset on
  `main` enforces this. Only the owner merges, or someone on his explicit word.
- **Stacked pull requests.** Every large track gets its own pull request; its base is the branch of the
  previous track in the stack (wave 0 = `feature/fundament`). The owner merges from the bottom up.
- **Integration runs continuously** on `integration/golf-<n>`: the lead merges every track into that
  branch as soon as it lands; a checker runs the stack there.
- **Every agent works in its own git worktree** (checkers and repair agents too), never in the main
  checkout. The worktrees live under `.claude/worktrees/` and are ignored by git.
- Commits, pull request titles and descriptions are in **English** (see `language.md`). Write a pull
  request title as a short, clear sentence; it becomes the release note.
- **Create pull requests, comments and reviews with `gh`.** Commits and `git push` stay under the
  owner's name. Repository settings (variables, secrets, environments, rulesets) only through plain `gh`
  and only on request.
- **No `Co-Authored-By` or any other Claude attribution** in commits or pull requests; never `--author`.
- **Keep folders clean.** An empty folder gets a `.gitkeep`; when you add a real file, remove the
  `.gitkeep`. Never a `.gitkeep` next to other files.
- Do not commit build artefacts (`bin/`, `obj/`, `TestResults/`, `node_modules/`, `dist/`, …; see
  `.gitignore`).
