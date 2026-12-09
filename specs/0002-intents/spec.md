# 0002 Intents (layer between view models and services)
Status: approved

## Goal
Add a client-side intent layer, modelled on Apple's App Intents: every user action the app can perform
is a self-describing intent with typed parameters and a perform step. View models stop calling gateways
and dispatch intents instead. Intents can be listed and invoked without any view model or WPF, so the
same actions can later be reached from tests, a command palette, scripts or an agent.

Target flow:
```
WPF view -> view model -> intent dispatcher -> intent handler -> gateway ==gRPC==> server
 Client.Wpf   Client.Core   \______________ Client.Intents ______________/
```

## Concepts
- **Intent**: an immutable request with typed parameters, for example `Greet(Name)`. It declares a
  title, a description and, for each parameter, a title, a description and whether it is required.
  It declares its result type.
- **Intent handler**: performs exactly one intent type. It may call gateways and return a result.
- **Intent dispatcher**: the only thing a view model depends on. It finds the handler for an intent
  and performs it.
- **Intent catalog**: lists every registered intent with its metadata (name, title, description,
  parameters with type, title, description, required), discovered automatically.
- **Intent failure**: an expected failure (for example the server is unreachable) surfaces as one
  intent-level error with a user-facing message, whatever gateway caused it.

## Out of scope
- An external invoker (command palette, CLI, Shortcuts-style automation, agent tool). This slice only
  makes intents discoverable and invocable in-process.
- Server-side intents. `App.Server.Application` already is the server's use-case layer.
- Client-side parameter validation, confirmation dialogs and parameter prompting.
- New NuGet packages (no MediatR or similar).

## Acceptance criteria
- AC1: Given the greeting slice, when the user selects "Greet", then the view model dispatches a Greet
  intent and the behaviour of spec 0001 (AC1 to AC3) is unchanged.
- AC2: Given a Greet intent with a name, when it is performed through the dispatcher with no view
  model involved, then it returns the server's greeting.
- AC3: Given an intent type with no registered handler, when it is dispatched, then the dispatcher
  fails with an error that names the intent type, and nothing is called.
- AC4: Given the catalog, when it is listed, then it contains Greet with its title, description and
  a required `Name` parameter of type text with its title and description.
- AC5: Given a gateway failure while performing an intent, then the caller receives an intent failure
  carrying the gateway's message.
- AC6: Given the architecture tests, then view models (`App.Client.Core`) reference only
  `App.Client.Intents`, and `App.Client.Intents` references only `App.Contracts`.
- AC7: Given a new intent class without catalog metadata (title or parameter titles), then a test
  fails, so every intent stays self-describing.

## Contract changes
None. `.proto` files are unchanged.

## Open questions
1. **Where the layer lives.**
   a) New project `App.Client.Intents` holding intents, handlers, dispatcher, catalog, gateway
      interfaces and gRPC gateways; `App.Client.Core` keeps only view models (recommended: the
      existing assembly-reference test can then enforce that view models never reach a gateway).
   b) A namespace inside `App.Client.Core` (no new project, but the rule is only enforced by a
      weaker namespace test).
2. **How intents describe themselves.**
   a) Attributes on the intent and its parameter properties, like `@Parameter(title:)` in App Intents
      (recommended: metadata sits next to the parameter and the catalog reads it by reflection).
   b) Static members on an interface (compile-time checked, more boilerplate per intent).
3. **Server side.** Keep intents client-only (recommended), or add an equivalent on the server?
4. **First external invoker.** Do you already have a consumer in mind (command palette, CLI, agent
   tool)? If yes, it becomes spec 0003; it does not change this slice.

## Decisions
- 2026-12-09: Daniel approved the spec by merging it, with the recommended answers:
  1. New project `App.Client.Intents` (intents, handlers, dispatcher, catalog, gateways).
  2. Metadata through `[Intent]` and `[IntentParameter]` attributes; non-nullable parameters are required.
  3. Intents are client-only.
  4. No external invoker yet.
- Work happens on a branch and is merged into `main` after Daniel approves; no pull request.
