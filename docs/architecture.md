# Architecture

```
WPF view -> view model -> IIntentDispatcher -> intent handler -> IGreetingGateway ==gRPC==> GreeterService -> GreetingComposer
 Client.Wpf   Client.Core   \______________________ Client.Intents ______________/           Server           Server.Application
                                          Contracts (.proto) shared by both sides
```

- Slices: greeting (spec 0001) and amount in words (spec 0003: `AmountInWordsService` -> `AmountInWordsConverter`).
- Client and server share only `App.Contracts`.
- Business logic knows nothing about gRPC; view models know nothing about WPF.
- View models perform user actions only through intents (ADR 0002). An intent is a typed, self-describing
  action (`[Intent]`, `[IntentParameter]`) with one handler; `IntentCatalog` lists them without the UI.
- `tests/App.Architecture.Tests` enforces these rules. Change the rule only with an ADR in `docs/adr/`.
