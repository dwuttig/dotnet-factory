# Add a gRPC feature (inside out)
1. Contract: `.proto` in `src/App.Contracts/Protos`.
2. Logic: class in `App.Server.Application` with unit tests.
3. Adapter: service in `App.Server` (validate, call logic, map errors to status codes); register in `Program.cs`.
4. Integration test through the real pipeline in `App.Server.IntegrationTests`.
5. Client gateway: interface and gRPC implementation in `App.Client.Intents/Gateways`.
6. Intent: record with `[Intent]` and `[IntentParameter]` metadata plus its `IntentHandler`; unit tests with a fake gateway.
7. View model: perform the intent through `IIntentDispatcher`, catch `IntentFailedException`; tests.
8. View: XAML in `App.Client.Wpf`; register the gateway and the handler in `App.xaml.cs`, and add the handler to `IntentHandlers`.

Reference slice: amount in words (`specs/0003-amount-in-words`).
