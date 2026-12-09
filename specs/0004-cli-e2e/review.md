# Review 0004 CLI and end-to-end tests
Reviewer: fresh session. Inputs: spec.md, plan.md, `git diff main...HEAD`, docs/guidelines/.
Verdict: **approve, no blocking findings.**

## Checks run by the reviewer
- `task e2e`: 6 passed (Docker 29.9.3, about 36 s with warm image cache).
- `pwsh build/verify.ps1`: GATE PASSED. Cli.Tests 14, Architecture 8. The E2E project is built and
  format-checked, and the filter `TestCategory!=E2E` selects no E2E test, so the `SetUpFixture` never starts a container.
  No new container in `docker ps -a` (AC14).
- Mutation check for L-0001 (docs name `CliLayerTests` and `LayeringTests` as the enforcers): added a project
  reference from `App.Client.Cli` to `App.Client.Core` plus one real use of `MainViewModel`, then ran the architecture tests.
  - `CliLayerTests.Cli_DoesNotReferenceWpfPrismOrViewModels` failed (`But was: "App.Client.Core"`).
  - `LayeringTests.Assembly_ReferencesOnlyAllowedLayers("App.Client.Cli")` failed (subset check).
  - Reverted with `git checkout -- src/`. Tree is clean apart from `.idea/` and this file.

## Acceptance criteria
| AC | Test | Result |
|---|---|---|
| AC1 | `RunAsync_List_PrintsEveryIntentWithTitleAndDescription` | ok |
| AC2 | `RunAsync_Help_...` | ok, see O2 |
| AC3 | `RunAsync_ConvertAmount_PrintsStringResult` | ok |
| AC4 | `RunAsync_ListLanguages_PrintsJson` | ok |
| AC5 | `RunAsync_GatewayFails_...` | ok |
| AC6 | `RunAsync_UsageProblem_...` (4 cases) | ok |
| AC7 | `ServerAddressTests` + `RunAsync_ServerOptionAndEnvironment_OptionWins` | ok |
| AC8 | `LayeringTests`, `CliLayerTests` | ok, mutation-checked |
| AC9 | `ListLanguages_Server_ReturnsEnAndDe` | ok |
| AC10 | `ConvertAmount_EnglishAndGerman_ReturnsWords` | ok |
| AC11 | `ConvertAmount_InvalidAmount_Returns1WithServerMessage` | weak, see O1 |
| AC12 | `Greet_Name_PrintsGreeting` | weak, see O1 |
| AC13 | `ListLanguages_NoServer_Returns1WithoutStackTrace` | ok |
| AC14 | gate run above | ok |

Layer rules, contract (no `.proto` change), no weakened tests or analyzers: ok. The only gate change is the
spec-approved `--filter "TestCategory!=E2E"` in `build/verify.ps1`.

## Blocking
None.

## Optional
- **O1** `tests/App.E2E.Tests/CliE2ETests.cs` lines 51-53 (AC11) and 63-67 (AC12). AC11 says stderr "has the server's message", but the
  test asserts only `Is.Not.Empty`. Scenario: the CLI prints a generic "failed" instead of the server's
  text and the test still passes. AC12 says stdout "is the greeting" but asserts only `Does.Contain("Daniel")`.
  Fix: assert the exact server message (for example `Does.Contain` the `InvalidArgument` detail text) and the exact greeting.
- **O2** `tests/App.Client.Cli.Tests/CliRunnerTests.cs` line 66-77 (AC2). Help test checks `--Amount (required)` but never
  the parameter descriptions that AC2 requires. Scenario: description column dropped from `PrintHelp`
  (`CliRunner.cs` line 107) and the test stays green.
- **O3** `src/App.Client.Cli/CliRunner.cs` line 66. `--help` is matched anywhere in the arguments, also as a parameter
  value (`Greet --Name --help` prints help instead of greeting `--help`). Same for `--server` at line 23 (cannot be
  used as a value). Accepted limit of hand-written parsing; add a `shortcut:` comment or leave.
- **O4** `src/App.Client.Cli/Program.cs` line 10. No `CancellationToken` wired to Ctrl+C, so a hung call is only
  stopped by killing the process. The `GrpcChannel` is never disposed (process exits right after, harmless).
- **O5** `tests/App.E2E.Tests/CliProcess.cs` line 22. `WaitForExitAsync()` has no timeout. Scenario: CLI hangs on a
  blackholed address, `task e2e` hangs for ever. Add a timeout that kills the process.
- **O6** Connection failure text is `Error connecting to subchannel.` (AC13 allows it, but it is poor for a user). It comes
  from the gateway layer, outside this spec; note for a later spec.
- **O7** `tests/App.Architecture.Tests/CliLayerTests.cs` relies on the compiler emitting assembly references only for used
  types. An unused `ProjectReference` to `App.Client.Core` is not caught (harmless at runtime, visible in the
  csproj and Mermaid diagram review). Note, no change needed.
- **O8** `specs/0004-cli-e2e/plan.md`: all task boxes still `[ ]`, and the test mapping names differ from the code
  (`Cli_DoesNotReferenceWpfPrismOrCore` is `Cli_DoesNotReferenceWpfPrismOrViewModels`; AC6 and AC7 test names).
  Update at hand-over.

## Lessons
No blocking finding, so no new lesson. L-0001 verified (see mutation check). No `proposed` lessons to approve or reject.

## Author response
Fixed after review: O1 (exact server message and greeting asserted), O2 (parameter descriptions asserted), O5 (60 s timeout, kills the process tree), O8 (plan ticked).
Left as is: O3 (limit of hand-written parsing), O4 (no Ctrl+C; process exits right after), O6 (gateway message, later spec), O7 (note only).
Re-run: `task e2e` 6 passed, `pwsh build/verify.ps1` GATE PASSED.
