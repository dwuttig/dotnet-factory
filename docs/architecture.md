# Architecture

Project references (arrow: "references"; tests excluded):

```mermaid
flowchart TD
  Wpf["App.Client.Wpf<br/>views, composition root"]
  Cli["App.Client.Cli<br/>command line, composition root"]
  Core["App.Client.Core<br/>view models, no WPF"]
  Intents["App.Client.Intents<br/>intents, handlers, dispatcher, catalog, gateways"]
  Contracts["App.Contracts<br/>.proto files"]
  Server["App.Server<br/>host, gRPC services"]
  ServerApp["App.Server.Application<br/>business logic"]
  Wpf --> Core
  Wpf --> Intents
  Wpf --> Contracts
  Cli --> Intents
  Cli --> Contracts
  Core --> Intents
  Intents --> Contracts
  Server --> Contracts
  Server --> ServerApp
```

Runtime flow of one user action:

```mermaid
flowchart TD
  subgraph WpfBox[App.Client.Wpf]
    View[WPF view]
  end
  subgraph CliBox[App.Client.Cli]
    Command[CLI command]
  end
  subgraph CoreBox[App.Client.Core]
    VM[view model]
  end
  subgraph IntentsBox[App.Client.Intents]
    Dispatcher[IIntentDispatcher] --> Handler[intent handler] --> Gateway["IGreetingGateway<br/>IAmountInWordsGateway"]
  end
  subgraph ServerBox[App.Server]
    Service["GreeterService<br/>AmountInWordsService"]
  end
  subgraph ServerAppBox[App.Server.Application]
    Logic["GreetingComposer<br/>AmountInWordsConverter"]
  end
  View -- binding --> VM -- intent --> Dispatcher
  Command -- intent --> Dispatcher
  Gateway == "gRPC (App.Contracts)" ==> Service --> Logic
```

The same diagrams appear in `README.md`. Change both together.

- Slices: greeting (spec 0001) and amount in words (spec 0003: `AmountInWordsService` -> `AmountInWordsConverter`).
- Client and server share only `App.Contracts`.
- `App.Client.Cli` is a second client host (ADR 0003). It builds its commands from `IntentCatalog`, knows no WPF, Prism or view models (`CliLayerTests`, `LayeringTests`), and is what the end-to-end tests drive.
- Business logic knows nothing about gRPC; view models know nothing about WPF.
- View models perform user actions only through intents (ADR 0002). An intent is a typed, self-describing
  action (`[Intent]`, `[IntentParameter]`) with one handler; `IntentCatalog` lists them without the UI.
- `tests/App.Architecture.Tests` enforces these rules. Change the rule only with an ADR in `docs/adr/`.
