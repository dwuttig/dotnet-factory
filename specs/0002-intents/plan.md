# Plan 0002
## Tasks
- [x] 1. Create `App.Client.Intents`; move gateways into `Gateways/` (src/App.Client.Intents, App.slnx)
- [x] 2. Intent model: `IIntent<T>`, `[Intent]`, `[IntentParameter]`, `IntentHandler<TIntent,TResult>`, `IIntentHandler`
- [x] 3. `IntentDispatcher` (handler lookup, `GatewayException` -> `IntentFailedException`) and `IntentCatalog` / `IntentDescriptor`
- [x] 4. `GreetIntent` + `GreetIntentHandler` (Greeting/)
- [x] 5. `MainViewModel` depends on `IIntentDispatcher` only (src/App.Client.Core)
- [x] 6. Composition root registers handlers, dispatcher and catalog (src/App.Client.Wpf/App.xaml.cs)
- [x] 7. Layering rules and docs (LayeringTests, AGENTS.md, docs/architecture.md, playbook, wpf-mvvm guideline)

## Test mapping
| Criterion | Test |
|---|---|
| AC1 | `MainViewModelTests.GreetAsync_Always_DispatchesGreetIntentWithName`, `GreetAsync_Success_ShowsReply`, `GreetAsync_Failure_ShowsErrorAndStaysUsable` |
| AC2 | `GreetIntentTests.PerformAsync_GreetIntent_ReturnsServerGreeting` (real server), `IntentDispatcherTests.PerformAsync_GreetIntent_ReturnsHandlerResult` |
| AC3 | `IntentDispatcherTests.PerformAsync_NoHandler_ThrowsNamingIntentTypeAndCallsNothing` |
| AC4 | `IntentCatalogTests.Intents_GreetRegistered_DescribesGreetAndItsNameParameter` |
| AC5 | `IntentDispatcherTests.PerformAsync_GatewayFails_ThrowsIntentFailedWithGatewayMessage`, `GreetIntentTests.PerformAsync_BlankName_ThrowsIntentFailedWithServerMessage` |
| AC6 | `LayeringTests.Assembly_ReferencesOnlyAllowedLayers` (App.Client.Intents, App.Client.Core cases), `IntentLayerTests.ClientCore_UsesNoGatewayType` |
| AC7 | `IntentMetadataTests.For_EveryIntentInApp_HasCompleteMetadata`, `For_IntentWithoutMetadata_ThrowsNamingTheGaps`; also `IntentHandlerCoverageTests.EveryIntent_HasExactlyOneHandler` |

## Risks
- Handlers are listed by hand in `App.xaml.cs`. A test ensures every intent has a handler class, but not that it is listed; a missing entry shows up as the AC3 error at runtime.
- The WPF composition root has no automated test (Windows-only project).
