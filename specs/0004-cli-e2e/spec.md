# 0004 CLI and end-to-end tests
Status: approved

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
- Usage: `app-cli <Command> [--<Parameter> <value>]... [--server <url>]`.
  - Command and parameter names are the intent name and property name as they are:
    `ConvertAmount`, `--LanguageCode`. Names match case-insensitively.
  - `app-cli list` prints every command with its title and description.
  - `app-cli <Command> --help` prints the description and each parameter (title, description, required).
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
- The e2e tests are not part of `build/verify.ps1`. They run with `task e2e` (go-task, `Taskfile.yaml` in the
  repo root), which needs Docker. `task` 3.55.0 is installed on this PC.
  The gate still builds and format-checks the e2e project, so it cannot rot.
- Docker on this PC (checked 2026-12-09): Docker 29.9.3, Linux containers, daemon answers.
  The existing CI job is `windows-latest`, which has no Linux containers, so it does not run the e2e tests.
  A second job on `ubuntu-latest` (Docker is preinstalled) runs `task e2e` (see Decisions 7).

## Out of scope
- Non-string parameter types, shell completion, interactive mode, colours.
- Pushing the image to a registry. Making the WPF project build on Linux (the Linux CI job builds only what `tests/App.E2E.Tests` needs).
- Starting the WPF client in tests.
- New intents or server behaviour.

## Acceptance criteria
CLI (unit tests with a fake gateway, no Docker):
- AC1: Given `list`, then every registered intent is printed as command, title and description, exit 0.
- AC2: Given `ConvertAmount --help`, then stdout shows the description and `--Amount` and
  `--LanguageCode` as required with their descriptions, exit 0.
- AC3: Given `ConvertAmount --Amount 1,20 --LanguageCode en` and a fake gateway answering `x`,
  then stdout is `x` and exit is 0.
- AC4: Given `ListLanguages` and a gateway returning English and German, then stdout is JSON with both
  languages, exit 0.
- AC5: Given the gateway fails with `GatewayException`, then stderr has the message, stdout is empty, exit 1.
- AC6: Given an unknown command, an unknown `--parameter`, or a missing required parameter, then
  stderr names the problem, stdout is empty, exit 2.
- AC7: Given `--server` and `APP_SERVER_URL` are both set, then `--server` wins; with neither set, the default is used.

Architecture (`tests/App.Architecture.Tests`):
- AC8: Given the `App.Client.Cli` assembly, then it references only `App.Contracts` and
  `App.Client.Intents` of the `App.*` assemblies, and no WPF, Prism or `App.Client.Core` assembly.

End to end (Docker, run by `task e2e`):
- AC9: Given the server container is up, when the CLI runs `ListLanguages`, then the JSON holds exactly `en` and `de`.
- AC10: Given the container, when the CLI runs `ConvertAmount --Amount 1,20 --LanguageCode en`, then
  stdout is `one dollar and twenty cents`; with `de` it is `ein Euro und zwanzig Cent`.
- AC11: Given the container, when the CLI runs `ConvertAmount --Amount abc --LanguageCode en`, then
  exit is 1 and stderr has the server's message.
- AC12: Given the container, when the CLI runs `Greet --Name Daniel`, then stdout is the greeting and exit is 0.
- AC13: Given no server at the address, when the CLI runs `ListLanguages`, then exit is 1 and stderr has a message (no stack trace).

Gate:
- AC14: Given `pwsh build/verify.ps1` on a machine without Docker, then it passes and starts no container.

## Contract changes
None. `.proto` files stay as they are.

## Process and doc changes (need your approval, they touch `AGENTS.md` and `docs/`)
- ADR 0003: `App.Client.Cli` as second client host; e2e tests outside the gate; Testcontainers.
- `AGENTS.md`: Map gets `src/App.Client.Cli`; Commands gets `task e2e`.
- `docs/architecture.md` and `README.md`: add the CLI to both Mermaid diagrams (change together).
- `docs/guidelines/testing.md`: add one line on e2e tests (black-box, Docker, not in the gate).
- `Taskfile.yaml`: new, holds the `e2e` task (a tool, not a NuGet package).
- `tests/App.Architecture.Tests`: allow-list entry for `App.Client.Cli` and the no-WPF test (AC8).

## Open questions
None left. Answered by the human in the project thread, 2026-12-09 20:18 UTC.

## Decisions
Stated by the human in the project thread, 2026-12-09 20:18 UTC (answers "1, 2 yes, 3. use a taskfile.yaml to run e2e tests, 4. yes, 5. intent names, 6 yes"):
1. Argument parsing: hand-written, no package. (The human wrote "1" without a letter; I read it as option a, the recommendation.)
2. Package `Testcontainers` approved, only for `tests/App.E2E.Tests`.
3. E2E tests stay out of the gate and run through `Taskfile.yaml` (`task e2e`) instead of `build/e2e.ps1`. The gate's test step skips category `E2E` (my reading, from "not in the gate"; the human did not name the filter).
4. `src/App.Server/Dockerfile` plus root `.dockerignore`.
5. Exact intent names and property names (`ConvertAmount --LanguageCode en`), not kebab-case.
6. Strings plain, everything else JSON.

7. CI: add a Linux job to `.github/workflows/ci.yml` that runs the e2e tests. Stated by the human, project thread, 2026-12-09 20:32 UTC ("2. add linux"; I read it as item 2 of my Linux answer). The WPF project stays Windows-only; the Windows job and the gate are unchanged.

Spec approved by the human in the project thread, 2026-12-09 20:19 UTC ("approved").
