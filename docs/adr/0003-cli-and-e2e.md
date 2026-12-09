# ADR 0003: CLI client and end-to-end tests with Testcontainers
Status: accepted (spec 0004, approved by the human in the project thread, 2026-12-09)

## Context
Intents (ADR 0002) make actions reachable without the UI, but only the WPF app invokes them, and no test
runs the real client against the real server process.

## Decision
- New project `App.Client.Cli` (console, references `App.Contracts` and `App.Client.Intents` only). It builds
  its commands from `IntentCatalog` and is a second composition root. `tests/App.Architecture.Tests` enforces
  that it references no WPF, Prism or `App.Client.Core`.
- `src/App.Server/Dockerfile` runs the unchanged server over plain HTTP/2 (h2c) on port 8080.
- `tests/App.E2E.Tests` (NUnit, category `E2E`) builds that image with the `Testcontainers` package, starts a
  container and runs the CLI as a child process. Black-box: no `src/` code is used.
- E2E tests are not part of `build/verify.ps1` (the test step skips category `E2E`, the project is still built
  and format-checked). They run with `task e2e` from `Taskfile.yaml`; Docker is required.
- CI is GitHub Actions (`.github/workflows/ci.yml`): job `gate` on `windows-latest`, job `e2e` on `ubuntu-latest`, no dependency between them.
- The Linux job builds only what the e2e project references (not WPF) and installs `task` from npm (`@go-task/cli`).
- Argument parsing is hand-written; no package besides `Testcontainers`.

## Consequences
- The gate stays fast and Docker-free; e2e coverage depends on someone running `task e2e`.
- The `windows-latest` runner has no Linux containers, so a second job on `ubuntu-latest` runs `task e2e`.
- A new intent with a handler becomes a CLI command once its handler is listed in the CLI composition root.
