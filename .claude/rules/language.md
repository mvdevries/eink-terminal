# Rule: language

- **Always talk to the owner in Dutch**, in the chat and in questions, whatever the language of the
  repository.
- **Everything in the repository is in English**: code, names, log lines, tests and scenarios,
  `README.md`, `CONTRIBUTING.md`, `SECURITY.md`, `CLAUDE.md`, `.claude/rules/`, the `.github/` files,
  scripts, commit messages, branch names, pull request titles and descriptions, and issues.
- **Two exceptions:** `docs/` (local and outside git) stays in Dutch, and the Dutch translations in
  `frontend/public/i18n/nl/` and in the mini-apps.
- **Everything a user sees has an English and a Dutch translation**: the management UI through
  `frontend/public/i18n/en/` and `frontend/public/i18n/nl/` (never hardcoded in components), and the
  screens on the device (system screens and mini-apps) in the display language that is set on the
  server. Backend error texts are in English; the UI translates them by error code (decision G0-10).
