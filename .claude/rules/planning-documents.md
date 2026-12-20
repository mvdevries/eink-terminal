# Rule: planning documents

- **`docs/` lives locally, outside git**: the technical spec (`docs/technical/` 01–11), `bouwplan.md`,
  `besluitenlog.md`, `open-vragen.md`, the design (`docs/design/`), the user stories (`docs/stories/`)
  and the lead notes (`docs/lead/`). These documents are in Dutch. Build agents **read** `docs/`; only
  the **lead** writes in it.
- **Start with `docs/technical/bouwplan.md`:** it describes the waves, the way of working, the
  ownership split and the acceptance. Work wave by wave, one branch and one pull request per large
  track.
- **Precedence:** for behaviour and technology the documentation (`docs/technical/`) wins over the
  design; for the look the design (`docs/design/`) wins. A deviation is recorded with its reason in
  `besluitenlog.md`, never chosen silently.
- **Do not change a decision (`01`–`11`, `G0-x`) on your own.** If a decision cannot be carried out,
  stop, report it and propose an alternative. Update `besluitenlog.md` when something is decided or
  established during the build, and add an item to `open-vragen.md` when something cannot be decided
  yet.
- **The text of `docs/` never goes into code, commits or pull requests as a copy;** describe the change
  in your own words.
- **Scope is frozen.** Do not add a step, feature, screen or dependency that is not in the build plan.
  Write an idea down in `open-vragen.md` under "Na de bouw" instead of building it; only the owner
  decides.
- **Build according to the design and the documentation.** Check your work against both before a track
  is called done. Finished work is checked by a separate checker subagent; rejected work goes back to
  the agent that built it.
- **Work wave by wave.** Do not start the next wave before the owner says so. Close a wave with a
  report, open the stacked pull requests and wait.
