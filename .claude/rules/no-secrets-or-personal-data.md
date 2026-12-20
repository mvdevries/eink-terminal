# Rule: no secrets or personal data

- Never put secrets, tokens, passwords, personal data, real server names or home addresses anywhere in
  the repository: code, tests, fixtures, recordings, documentation, commit messages or pull requests.
  The owner's server is never named; use `localhost` and the names from the Aspire/development
  environment.
- **Never use or mention the owner's personal e-mail address**, in any file, commit message, pull
  request or issue. Commits use the address git has configured for this repository (the GitHub noreply
  address) and that is never overridden: no `--author`, no `-c user.email`, no change of `user.email`.
  Contact goes through GitHub.
- Device ids, API keys and sample data in tests and fixtures are generic and invented.
- Secrets belong in GitHub (or the owner's password vault), never in files.
