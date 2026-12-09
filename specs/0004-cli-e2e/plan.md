# Plan 0004
## Tasks
- [ ] 1. Project `App.Client.Cli` (exe, refs Contracts + Intents, assembly name `App.Client.Cli`) and `CliRunner`: parse args, build commands from `IntentCatalog`, `list`, `--help`, run via dispatcher, output and exit codes. Takes a factory `serverUrl -> (dispatcher, catalog)` so tests inject a fake gateway (src/App.Client.Cli)
- [ ] 2. `Program.cs` composition root: gRPC channel, both gateways, all three handlers, `--server` / `APP_SERVER_URL` / default (src/App.Client.Cli)
- [ ] 3. Unit tests `tests/App.Client.Cli.Tests` (fake gateways) for AC1 to AC7; add both projects to `App.slnx`
- [ ] 4. Architecture: `App.Client.Cli` allow-list case plus no-WPF/Prism/Core test; arch test project references Cli (tests/App.Architecture.Tests)
- [ ] 5. `src/App.Server/Dockerfile` (sdk 10.0 build, aspnet 10.0 run, `ASPNETCORE_URLS=http://+:8080`) and root `.dockerignore`
- [ ] 6. `Testcontainers` in `Directory.Packages.props` (latest stable); `tests/App.E2E.Tests` (NUnit, category `E2E`, refs Cli project only to get its build output): fixture builds the image and starts the container once; helper runs `dotnet App.Client.Cli.dll` and captures stdout, stderr, exit code
- [ ] 7. E2E tests AC9 to AC13
- [ ] 8. `Taskfile.yaml` with task `e2e` (`dotnet test tests/App.E2E.Tests --filter Category=E2E`); `build/verify.ps1` test step skips `Category=E2E`
- [ ] 9. Docs: ADR 0003, `AGENTS.md` (Map, Commands), `docs/architecture.md` + `README.md` diagrams, `docs/guidelines/testing.md`
- [ ] 10. Run `pwsh build/verify.ps1` and `task e2e`; report both results

## Test mapping
| Criterion | Test |
|---|---|
| AC1 | `CliRunnerTests.RunAsync_List_PrintsEveryIntentWithTitleAndDescription` |
| AC2 | `CliRunnerTests.RunAsync_Help_PrintsDescriptionAndRequiredParameters` |
| AC3 | `CliRunnerTests.RunAsync_ConvertAmount_PrintsStringResult` |
| AC4 | `CliRunnerTests.RunAsync_ListLanguages_PrintsJson` |
| AC5 | `CliRunnerTests.RunAsync_GatewayFails_PrintsMessageToStderrAndReturns1` |
| AC6 | `CliRunnerTests.RunAsync_UnknownCommand_Returns2`, `..._UnknownParameter_Returns2`, `..._MissingRequiredParameter_Returns2` |
| AC7 | `ServerAddressTests.Resolve_OptionAndEnvironment_OptionWins`, `Resolve_Nothing_ReturnsDefault` |
| AC8 | `LayeringTests.Assembly_ReferencesOnlyAllowedLayers("App.Client.Cli")`, `CliLayerTests.Cli_DoesNotReferenceWpfPrismOrCore` (must fail if a reference is added) |
| AC9 | `CliE2ETests.ListLanguages_Server_ReturnsEnAndDe` |
| AC10 | `CliE2ETests.ConvertAmount_EnglishAndGerman_ReturnsWords` |
| AC11 | `CliE2ETests.ConvertAmount_InvalidAmount_Returns1WithServerMessage` |
| AC12 | `CliE2ETests.Greet_Name_PrintsGreeting` |
| AC13 | `CliE2ETests.ListLanguages_NoServer_Returns1WithoutStackTrace` |
| AC14 | Gate run on this PC with the Docker-free filter: `pwsh build/verify.ps1` passes and `docker ps` shows no new container (checked by hand once, noted in the hand-over) |

## Risks
- The first e2e run pulls the .NET SDK and ASP.NET images and needs internet; later runs use the cache.
- The e2e project builds the CLI through a project reference, then runs `dotnet App.Client.Cli.dll` from its own output folder. If the output is not copied there, the helper fails loudly, not silently.
- CI (`windows-latest`) cannot run the e2e tests; the gate there only builds the project. No acceptance criterion depends on CI.
