# ADR 0002: Intent layer between view models and gateways
Status: accepted

## Context
View models call gateways directly (`MainViewModel -> IGreetingGateway`). Actions are only reachable
through the UI, and nothing describes what the app can do.

## Decision
- Add a client intent layer modelled on Apple's App Intents: intents are immutable, typed and
  self-describing; one handler performs each intent; view models depend only on a dispatcher.
- New project `App.Client.Intents` (references `App.Contracts`) holds intents, handlers, dispatcher,
  catalog, gateway interfaces and gRPC gateways.
- `App.Client.Core` (view models) references only `App.Client.Intents`; `App.Client.Wpf` stays the
  composition root and registers handlers.
- No new packages: dispatcher and catalog are hand-written (about 100 lines).
- `tests/App.Architecture.Tests` enforces the new references, and a test enforces that every intent
  carries its metadata.

## Consequences
- One more hop per action, and one handler class per action.
- Actions become testable and invocable without view models, and listable for future invokers.
- Expected failures surface as one intent failure type instead of gateway-specific exceptions.
