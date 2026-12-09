# 0004 CLI and end-to-end tests
Status: draft

## Goal
A command-line client drives the app through the intent layer. End-to-end tests run the real CLI
against the real server, which runs in a Docker container started by Testcontainers.

```
CLI process -> intent dispatcher -> intent handler -> gateway ==gRPC (h2c)==> server container
```

## Behaviour
- New project `App.Client.Cli`: console app, references `App.Contracts` and `App.Client.Intents` only.
  No WPF, no Prism, no `App.Client.Core`.
- The CLI is built from the `IntentCatalog`. A new intent with a handler becomes a command without CLI code.
  Like the WPF app, the CLI lists its handlers in one place (its composition root).
- Usage: `app-cli <command> [--<parameter> <value>]... [--server <url>]`.
  - Command and parameter names are the kebab-case of the intent name and property name:
    `ConvertAmount` -> `convert-amount`, `LanguageCode` -> `--language-code`.
  - `app-cli list` prints every command with its title and description.
  - `app-cli <command> --help` prints the description and each parameter (title, description, required).
  - Server address: `--server`, else env `APP_SERVER_URL`, else `https://localhost:7100` (as the WPF client).
- Result goes to stdout: a `string` result as is, any other result as indented JSON.
- Errors go to stderr, one line. Exit codes: 0 success, 1 intent failed (`IntentFailedException`, for
  example server unreachable or `InvalidArgument`), 2 usage error (unknown command or parameter,
  missing required parameter, unsupported parameter type).
- Only `string` parameters are supported now (all current intents use only `string`).
- Server in a container: new `Dockerfile` builds and runs `App.Server` and listens on `http://+:8080`
  (HTTP/2 without TLS, as `appsettings.json` already requires). No server code changes.
- End-to-end tests (`tests/App.E2E.Tests`, NUnit, Testcontainers) build the image, start the
  container, run the CLI as a child process (`dotnet App.Client.Cli.dll ...`) and check stdout,
  stderr and exit code. They use no project code from `src/`; they are black-box.
- The e2e tests are not part of `build/verify.ps1`. They run with `pwsh build/e2e.ps1`, which needs Docker.
  The gate still builds and format-checks the e2e project, so it cannot rot.
- Docker on this PC (checked 2026-12-09): Docker 29.9.3, Linux containers, daemon answers.
  The CI agent in `azure-pipelines.yml` is `windows-latest`, which has no Linux containers, so CI
  does not run the e2e tests.

## Out of scope
- Non-string parameter types, shell completion, interactive mode, colours.
- Running e2e tests in CI (needs a Linux agent), pushing the image to a registry.
- Starting the WPF client in tests.
- New intents or server behaviour.

## Acceptance criteria
CLI (unit tests with a fake gateway, no Docker):
- AC1: Given `list`, then every registered intent is printed as command, title and description, exit 0.
- AC2: Given `convert-amount --help`, then stdout shows the description and `--amount` and
  `--language-code` as required with their descriptions, exit 0.
- AC3: Given `convert-amount --amount 1,20 --language-code en` and a fake gateway answering `x`,
  then stdout is `x` and exit is 0.
- AC4: Given `list-languages` and a gateway returning English and German, then stdout is JSON with both
  languages, exit 0.
- AC5: Given the gateway fails with `GatewayException`, then stderr has the message, stdout is empty, exit 1.
- AC6: Given an unknown command, an unknown `--parameter`, or a missing required parameter, then
  stderr names the problem, stdout is empty, exit 2.
- AC7: Given `--server` and `APP_SERVER_URL` are both set, then `--server` wins; with neither set, the default is used.

Architecture (`tests/App.Architecture.Tests`):
- AC8: Given the `App.Client.Cli` assembly, then it references only `App.Contracts` and
  `App.Client.Intents` of the `App.*` assemblies, and no WPF, Prism or `App.Client.Core` assembly.

End to end (Docker, run by `build/e2e.ps1`):
- AC9: Given the server container is up, when the CLI runs `list-languages`, then the JSON holds exactly `en` and `de`.
- AC10: Given the container, when the CLI runs `convert-amount --amount 1,20 --language-code en`, then
  stdout is `one dollar and twenty cents`; with `de` it is `ein Euro und zwanzig Cent`.
- AC11: Given the container, when the CLI runs `convert-amount --amount abc --language-code en`, then
  exit is 1 and stderr has the server's message.
- AC12: Given the container, when the CLI runs `greet --name Daniel`, then stdout is the greeting and exit is 0.
- AC13: Given no server at the address, when the CLI runs `list-languages`, then exit is 1 and stderr has a message (no stack trace).

Gate:
- AC14: Given `pwsh build/verify.ps1` on a machine without Docker, then it passes and starts no container.

## Contract changes
None. `.proto` files stay as they are.

## Process and doc changes (need your approval, they touch `AGENTS.md` and `docs/`)
- ADR 0003: `App.Client.Cli` as second client host; e2e tests outside the gate; Testcontainers.
- `AGENTS.md`: Map gets `src/App.Client.Cli`; Commands gets `pwsh build/e2e.ps1`.
- `docs/architecture.md` and `README.md`: add the CLI to both Mermaid diagrams (change together).
- `docs/guidelines/testing.md`: add one line on e2e tests (black-box, Docker, not in the gate).
- `tests/App.Architecture.Tests`: allow-list entry for `App.Client.Cli` and the no-WPF test (AC8).

## Open questions (my recommendation first)
1. **Argument parsing.** a) Hand-written, about 60 lines, no package (recommended: the catalog already holds all metadata; `System.CommandLine` would only duplicate it). b) `System.CommandLine`, new package.
2. **Testcontainers.** New package `Testcontainers` (latest on nuget.org today: 4.17.0; I pin the latest stable at plan time) in `Directory.Packages.props`, used only by `tests/App.E2E.Tests`. Approve? No other new package is needed.
3. **Gate.** a) E2E tests stay out of `verify.ps1`, run by `build/e2e.ps1` (recommended: gate stays fast and Docker-free). To do that, the gate's test step gets a filter that skips category `E2E`. This changes `build/verify.ps1`, a gate file. b) Add them to the gate, so Docker becomes required for every run.
4. **Dockerfile place.** `src/App.Server/Dockerfile` plus `.dockerignore` in the repo root (build context is the repo root, because `Directory.Packages.props` and `global.json` sit there). OK?
5. **Names.** Kebab-case commands and `--language-code` style, as above. Alternative: exact intent names (`ConvertAmount --LanguageCode en`). OK with kebab-case?
6. **Output.** Strings plain, everything else JSON. OK?

## Decisions
(none yet: waiting for the human)
