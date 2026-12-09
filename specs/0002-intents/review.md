# Review 0002 Intents
Reviewed: `git diff a11201b HEAD` (commit 254476d on `claude/project-thread-3tzof8`) against `spec.md`,
`docs/adr/0002-intent-layer.md` and `docs/guidelines/`. The author's summary and `plan.md` claims were not relied on.

Verdict: **1 blocking finding**, 6 optional findings.

## What I checked
- `dotnet build App.slnx -c Release -p:EnableWindowsTargeting=true`: 0 warnings, 0 errors (TreatWarningsAsErrors on).
- `dotnet test App.slnx -c Release`: all pass (Architecture 5, Client.Intents 9, Client.Core 3, Server.Application 2, Server.IntegrationTests 4).
- `dotnet format App.slnx --verify-no-changes --no-restore`: exit 0. (On Linux the workspace cannot fully load `App.Client.Wpf`, so `App.xaml.cs` was not format-checked here. `pwsh` is not installed, so `build/verify.ps1` itself was not run.)
- Experiments, all reverted (`git status` clean afterwards):
  1. Removed `[Intent]` from `GreetIntent`: `For_EveryIntentInApp_HasCompleteMetadata` and the catalog test fail. AC7 holds.
  2. Gave `MainViewModel` an `IGreetingGateway` dependency and called the gateway directly: **all architecture tests still pass** (see B1).
  3. Removed the `CA1812` suppression in `IntentMetadataTests`: the build still has 0 warnings (see O4).

## Acceptance criteria to tests
| AC | Test(s) | Would fail without the change? |
|---|---|---|
| AC1 | `MainViewModelTests.GreetAsync_Always_DispatchesGreetIntentWithName`, `GreetAsync_Success_ShowsReply`, `GreetAsync_Failure_ShowsErrorAndStaysUsable` (via the real `IntentDispatcher`) | Yes |
| AC2 | `GreetIntentTests.PerformAsync_GreetIntent_ReturnsServerGreeting` (real server, no view model), `IntentDispatcherTests.PerformAsync_GreetIntent_ReturnsHandlerResult` | Yes |
| AC3 | `IntentDispatcherTests.PerformAsync_NoHandler_ThrowsNamingIntentType` | Yes for "names the intent type"; "nothing is called" is not tested (O1) |
| AC4 | `IntentCatalogTests.Intents_GreetRegistered_DescribesGreetAndItsNameParameter` | Yes |
| AC5 | `IntentDispatcherTests.PerformAsync_GatewayFails_ThrowsIntentFailedWithGatewayMessage`, `GreetIntentTests.PerformAsync_BlankName_ThrowsIntentFailedWithServerMessage` | Yes |
| AC6 | `LayeringTests.Assembly_ReferencesOnlyAllowedLayers` (new `App.Client.Intents` and changed `App.Client.Core` cases) | Yes, as written in the AC. But see B1 |
| AC7 | `IntentMetadataTests.For_EveryIntentInApp_HasCompleteMetadata`, `For_IntentWithoutMetadata_ThrowsNamingTheGaps` | Yes (experiment 1) |

## Findings

### B1 **blocking**: "view models never call gateways" is documented as enforced, but nothing enforces it
- Files: `tests/App.Architecture.Tests/LayeringTests.cs:11`, `docs/guidelines/wpf-mvvm.md:6`, `docs/architecture.md:11-13`; rationale in `specs/0002-intents/spec.md:58` and `docs/adr/0002-intent-layer.md:16`.
- Problem: Decision 1a was chosen because "the existing assembly-reference test can then enforce that view models never reach a gateway". But the decision also puts the gateways (`IGreetingGateway`, `GrpcGreetingGateway`, `GatewayException`) into `App.Client.Intents`, the one assembly `App.Client.Core` is allowed to reference. So the assembly-level test cannot tell an intent from a gateway. `architecture.md:13` now says `tests/App.Architecture.Tests` enforces the rule on line 11, and the new guideline line says the same, but neither is true.
- Failure scenario (reproduced): a future feature adds `IOrderGateway` to `MainViewModel`'s constructor and calls it directly. Build, all tests and the gate pass, and the main goal of the slice (every action goes through an intent, so the catalog lists it) is quietly broken. That is exactly the drift the layer is meant to prevent, and agents follow the docs that claim the rule is enforced.
- Fix (pick one, without weakening anything that exists):
  a) Add an architecture test that no type in `App.Client.Core` depends on a type in the `App.Client.Intents.Gateways` namespace (constructor parameters, fields, properties, method parameters and return types, via reflection; no new package needed). Or
  b) Make the gateway types `internal` with `InternalsVisibleTo` for the composition root and tests. This changes the Wpf registration and would need a human decision.
  Recommendation: (a). It is small, keeps the decisions as they are, and makes the docs true.

### O1 **optional**: AC3 "and nothing is called" has no test that could fail
- File: `tests/App.Client.Intents.Tests/IntentDispatcherTests.cs:19-27`.
- The test builds `new IntentDispatcher([])`, so there is no handler that could be called by mistake. A regression such as falling back to the only or first registered handler, or matching by assignable type, would still pass.
- Failure scenario: a later "convenience" change resolves a handler by `IsAssignableFrom`. A sub-intent is then performed by the wrong handler, and AC3 stays green.
- Suggestion: register a recording handler for a test-local intent type, dispatch `GreetIntent`, then assert both the message and that the recording handler was not called.

### O2 **optional**: a missing handler registration crashes the WPF client and has no build-time or test-time guard
- Files: `src/App.Client.Wpf/App.xaml.cs:28-36`, `src/App.Client.Core/MainViewModel.cs:52-57`, `src/App.Client.Intents/IntentDispatcher.cs:29-33`.
- `MainViewModel` catches only `IntentFailedException`. A missing registration throws `InvalidOperationException`, which escapes `GreetAsync` into the `async () => await GreetAsync()` `DelegateCommand` lambda and becomes an unhandled exception on the UI thread. `IsBusy` is reset by `finally`, but the app goes down. `plan.md` lists this as a risk, and the Wpf project has no tests.
- Failure scenario: the next feature adds `FooIntent` and `FooIntentHandler`, registers the handler in the container (playbook step 8, first half) but forgets to add it to `IntentHandlers`. Everything is green, and the app crashes the first time the user clicks.
- Suggestion: add a test in `App.Client.Intents.Tests` that every concrete intent type in the assembly has exactly one concrete `IntentHandler<,>` in the assembly. Optionally, derive the `IntentHandlers` list in the composition root by reflection over the assembly, so the two can never drift apart.

### O3 **optional**: spec approval and the decision answers were recorded by the implementer, not by the human
- File: `specs/0002-intents/spec.md:2,70-75` (and `docs/adr/0002-intent-layer.md:2`, proposed changed to accepted).
- The merged spec (PR #1) said `Status: draft` and `(pending human approval)`. This commit sets `approved` and records "Daniel approved the spec by merging it, with the recommended answers". That may be correct, but it infers four specific answers from a merge. `workflow.md` step 1 needs explicit human approval, and `escalation.md` says to ask instead of guessing.
- Suggestion: have the human confirm decisions 1 to 4 explicitly when approving the merge, and adjust the wording if needed.

### O4 **optional**: unnecessary warning suppression in a test
- File: `tests/App.Client.Intents.Tests/IntentMetadataTests.cs:1,35`.
- `[SuppressMessage("Performance", "CA1812", ...)]` on `UndescribedIntent` is not needed: with it removed, the build has 0 warnings and 0 errors (CA1812 is not enabled at the current analysis level, and `OptionalIntent` has no suppression either). It does not weaken anything today, but checklist item 4 says no suppressions. A no-op one also hides a real CA1812 if the analysis level is raised later.
- Suggestion: remove the attribute and the `using System.Diagnostics.CodeAnalysis;`.

### O5 **optional**: `workflow.md` now contradicts the recorded process decision
- Files: `.factory/workflow.md:13,15` compared with `specs/0002-intents/spec.md:75`.
- The workflow still says branch `feature/NNNN-short-name` and step 7 "pull request text / Human merges". The human's instruction (local branches, merged to `main` after approval, no PRs) is recorded only in this spec. The current branch is `claude/project-thread-3tzof8`, not `feature/0002-intents`.
- Failure scenario: the next agent follows `workflow.md`, opens a PR and uses a different branch scheme.
- Suggestion: update `workflow.md` (a separate, trivial change) so the process lives in one place.

### O6 **optional**: the catalog does not guard against duplicate intent names
- File: `src/App.Client.Intents/IntentCatalog.cs:6-9`, `src/App.Client.Intents/IntentDescriptor.cs:57-60`.
- `Name` is the type name without the `Intent` suffix, so `Orders.CancelIntent` and `Bookings.CancelIntent` both become `Cancel`. The dispatcher keys by `Type`, so dispatch still works, but a future invoker that looks intents up by catalog `Name` would be ambiguous. Not needed for this slice; consider failing fast in `IntentCatalog` on duplicate names, with a test, when the first external invoker arrives (spec 0003).

## Correctness notes (no finding)
- Errors: `GatewayException` is mapped to `IntentFailedException` with the same message and the original as the inner exception. `IntentFailedException` thrown by a handler passes through. Other exceptions propagate, as before the change.
- Cancellation: the token flows dispatcher -> handler -> gateway -> gRPC call. A cancelled call still surfaces as `IntentFailedException` ("Call canceled..."), because the gateway maps every `RpcException`; that behaviour predates this change. The view model passes no token, as before.
- UI thread: `MainViewModel` awaits without `ConfigureAwait(false)` and resumes on the UI context. The library code adds no `.Result` or `.Wait()`.
- Contracts: no `.proto` changes. Packages: none added, and `Directory.Packages.props` is untouched. Gate: `build/verify.ps1` and `Directory.Build.props` are untouched. No tests were deleted or weakened: the two existing `MainViewModelTests` keep their assertions and now go through the real dispatcher.
- Layering: `App.Client.Intents` -> `App.Contracts` only; `App.Client.Core` -> `App.Client.Intents` only (AC6 holds as worded). `App.Client.Wpf` gains a direct reference to `App.Client.Intents`, which matches the `AGENTS.md` map.

## Resolution (implementer)
- B1: fixed. `tests/App.Architecture.Tests/IntentLayerTests.cs` fails when any `App.Client.Core` type uses a type from
  `App.Client.Intents.Gateways` (verified by adding a gateway parameter to `MainViewModel`: the test fails, then reverted).
- O1: fixed. The AC3 test registers a recording handler for another intent and asserts it is not called.
- O2: partly fixed. `IntentHandlerCoverageTests` requires exactly one handler class per intent. The hand-written
  `IntentHandlers` list in the composition root stays (risk noted in `plan.md`).
- O3: open. The human confirms decisions 1 to 4 when approving the merge.
- O4: fixed. Suppression removed.
- O5: fixed. `workflow.md` and `AGENTS.md` now say: branch, no pull request, merge into `main` after human approval.
- O6: deferred to the first external invoker (spec 0003).
