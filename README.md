# .NET client-server software factory

A local-first, agent-agnostic template: agents implement features from specs, a script judges the result, a human approves.

## Start
1. Install the .NET 10 SDK and PowerShell. The WPF client needs Windows.
2. Run `dotnet dev-certs https --trust` once.
3. `git init -b main`, then `pwsh build/verify.ps1`.
4. Open any coding agent in the repo root and say:
   > Implement a feature: <description>. Follow AGENTS.md.

## Architecture
Details and rules: `docs/architecture.md`. Keep both diagrams in sync with it.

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

## Human checkpoints
- Approve the spec before implementation.
- Review the pull request before merge.

## CI (GitHub Actions)
`.github/workflows/ci.yml` runs on pushes to `main` and `feature/**` and on pull requests. Two independent jobs: `gate` (Windows, `build/verify.ps1`) and `e2e` (Linux, `task e2e`, needs Docker).

Branch protection on `main` (Settings > Branches):
1. Require a pull request before merging, with at least 1 approval. Do not allow self-approval: the author's own review does not count (tick "Require approval of the most recent reviewable push").
2. Require status checks `gate` and `e2e` to pass, and the branch to be up to date.

## Rename
`App` is a placeholder prefix for folders, projects, namespaces and the solution.

## Licensing
Prism is pinned to 8.1.97, the last MIT-only line. Prism 9 has different license terms; check them before upgrading.
