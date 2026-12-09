---
name: add-intent
description: Add a client intent (record with [Intent]/[IntentParameter] plus handler) to dotnet-factory. Use when a feature needs a new user action over the intents layer.
---

# add-intent

Source of truth: `.factory/playbooks/add-grpc-feature.md`, steps 5 to 8. Follow it. Do not restate it here.

1. Needs a new server call? Run the whole playbook, not just these steps.
2. Copy the shape of the reference slice: `src/App.Client.Intents/Greeting/` (`GreetIntent`, `GreetIntentHandler`).
3. Intent: record, `[Intent]` on the type, `[IntentParameter]` on each property. Handler derives from `IntentHandler<TIntent, TResult>`.
4. Register the handler and add it to `IntentHandlers` in `src/App.Client.Wpf/App.xaml.cs`. Add it to `src/App.Client.Cli/Program.cs` too.
5. Tests: handler with a fake gateway in `tests/App.Client.Intents.Tests`. Rules: `docs/guidelines/testing.md`.
6. Run `dotnet test tests/App.Client.Intents.Tests`, then the full gate `pwsh build/verify.ps1`.
