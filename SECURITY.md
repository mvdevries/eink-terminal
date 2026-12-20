# Security policy

## Supported versions

Only the latest release of EInk Terminal receives security fixes.

## Reporting a vulnerability

Please do not open a public issue for a security problem.

Report it privately through GitHub: open the **Security** tab of this repository and choose
**Report a vulnerability**. Include what you found, the version you run, and the steps to reproduce it.

This is a hobby project maintained in spare time. You can expect an acknowledgement within a week and an
update on the fix as soon as there is one. Once a fix is released, the report can be made public together
with credit to you, if you want that.

## What is in scope

- The server, the render worker and the management UI in this repository, including the Docker images
  published from it.
- The device protocol: request signing, replay protection and the pairing of new devices.
- The mini-app sandbox: imported app packages, data scripts and the hosts they may reach.
- The way the server stores and handles passwords, API tokens and app secrets.
- The mini-apps in `mini-apps/`.

## What is out of scope

- Vulnerabilities in the TRMNL device or its firmware, .NET, Angular, Playwright, Postgres or other
  dependencies themselves; report those to their maintainers. Dependency updates are handled by Dependabot.
- Mini-apps from other sources than this repository.
- Problems that need physical access to the device or the server, or a compromised local network.
