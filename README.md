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
    Dispatcher[IIntentDispatcher] --> Handler[intent handler] --> Gateway["IAmountInWordsGateway"]
  end
  subgraph ServerBox[App.Server]
    Service["AmountInWordsService"]
  end
  subgraph ServerAppBox[App.Server.Application]
    Logic["AmountInWordsConverter"]
  end
  View -- binding --> VM -- intent --> Dispatcher
  Command -- intent --> Dispatcher
  Gateway == "gRPC (App.Contracts)" ==> Service --> Logic
```

## CLI
`App.Client.Cli` runs the same intents as the WPF client from a shell.

1. Start the server in one terminal. It listens on `https://localhost:7100`, the CLI default:
   ```powershell
   dotnet run --project src/App.Server
   ```
   Or use Docker (plain HTTP/2 on port 8080, so pass `--server`):
   ```powershell
   docker build -f src/App.Server/Dockerfile -t app-server .
   docker run --rm -p 8080:8080 app-server
   ```
2. Run a command, either way:
   ```powershell
   dotnet run --project src/App.Client.Cli -- list
   dotnet build src/App.Client.Cli -c Release
   .\src\App.Client.Cli\bin\Release\net10.0\App.Client.Cli.exe list
   ```
   To get a standalone folder: `dotnet publish src/App.Client.Cli -c Release -o out`. It needs the .NET 10 runtime.

The examples below use `App.Client.Cli` for either form. Parameter names are not case-sensitive.

```text
> App.Client.Cli list
ConvertAmount	Convert amount	Asks the server to write a money amount in words in the given language.
ListLanguages	List languages	Lists the languages the server can write amounts in.

> App.Client.Cli ListLanguages
[
  {
    "Code": "en",
    "DisplayName": "English"
  },
  {
    "Code": "de",
    "DisplayName": "German"
  }
]

> App.Client.Cli ConvertAmount --Amount 1234.56 --LanguageCode en
one thousand two hundred thirty-four dollars and fifty-six cents

> App.Client.Cli ConvertAmount --Amount 1234,56 --LanguageCode de
eintausendzweihundertvierunddreißig Euro und sechsundfünfzig Cent

> App.Client.Cli ConvertAmount --Amount 1,20 --LanguageCode en --server http://localhost:8080
one dollar and twenty cents

> App.Client.Cli ConvertAmount --help
ConvertAmount: Asks the server to write a money amount in words in the given language.
  --Amount (required) A non-negative amount with at most two decimals, for example 1,20.
  --LanguageCode (required) The code of a language from List languages, for example en.
```

- Amounts accept a comma or a dot as decimal separator, with at most two decimals and no thousands separator.
- `--server <url>` beats the `APP_SERVER_URL` environment variable, which beats `https://localhost:7100`.
- `list` and `--help` do not contact the server.
- Output goes to stdout, errors to stderr. In a legacy Windows console, run `chcp 65001` first or `ß` prints garbled.

Exit codes: `0` ok, `1` the server or the intent failed, `2` usage error.

```text
> App.Client.Cli ConvertAmount --Amount 1.234,56 --LanguageCode en
Amount must be a number from 0 to 999999999.99 with at most two decimals.
(exit 1)

> App.Client.Cli ConvertAmount --Amount 5 --LanguageCode xx
Unknown language 'xx'.
(exit 1)

> App.Client.Cli ListLanguages --server http://localhost:9999
Error connecting to subchannel.
(exit 1, no server there)

> App.Client.Cli ConvertAmount --Amount 5
Missing required parameter '--LanguageCode' for ConvertAmount.
(exit 2)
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
