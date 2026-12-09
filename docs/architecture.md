# Architecture

```
WPF view -> view model -> IGreetingGateway ==gRPC==> GreeterService -> Greeter
 Client.Wpf   \________ Client.Core ________/        Server           Server.Application
                              Contracts (.proto) shared by both sides
```

- Client and server share only `App.Contracts`.
- Business logic knows nothing about gRPC; view models know nothing about WPF.
- `tests/App.Architecture.Tests` enforces these rules. Change the rule only with an ADR in `docs/adr/`.
