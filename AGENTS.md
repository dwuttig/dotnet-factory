# Agent instructions

.NET 10 client-server application: WPF client (Prism, Unity, MVVM) and ASP.NET Core gRPC server.
This file is the entry point for every coding agent. Keep it short; details live in the linked files.

## For every feature request
Follow `.factory/workflow.md`: spec -> plan -> implement -> verify -> review -> fix.

## Always-on skills
At the start of every session, read and apply these skills for the whole session:
- `.agents/skills/caveman/SKILL.md`: terse chat replies, every technical fact kept.
- `.agents/skills/ponytail/SKILL.md`: smallest complete change, no unrequested code.

They stay on until the human says to stop one ("stop caveman", "stop ponytail", "normal mode").
The hard rules below and `.factory/` win where they differ. Sources and licenses: `.agents/skills/README.md`.

## Repo skills
Load when the step comes up (`.agents/skills/README.md`): `add-intent`, `write-spec`, `review`.

## Commands
| Purpose | Command |
|---|---|
| Full gate (must pass before "done") | `pwsh build/verify.ps1` |
| Fast inner loop | `dotnet test tests/<Project>` |
| Run server | `dotnet run --project src/App.Server` |
| Run client (Windows) | `dotnet run --project src/App.Client.Wpf` |
| Run CLI | `dotnet run --project src/App.Client.Cli -- list` |
| End-to-end tests (needs Docker, not in the gate) | `task e2e` |

## Map
| Path | Content | May reference |
|---|---|---|
| `src/App.Contracts` | `.proto` files, the only client-server coupling | nothing |
| `src/App.Server.Application` | business logic | nothing |
| `src/App.Server` | host and gRPC adapters | Contracts, Server.Application |
| `src/App.Client.Intents` | intents, handlers, dispatcher, catalog, gateways (no WPF) | Contracts |
| `src/App.Client.Core` | view models (no WPF) | Client.Intents |
| `src/App.Client.Cli` | command line over the intents (no WPF), composition root | Contracts, Client.Intents |
| `src/App.Client.Wpf` | views and composition root | Contracts, Client.Intents, Client.Core |

## Read when relevant
- `docs/architecture.md`
- `docs/guidelines/` (csharp, grpc, wpf-mvvm, testing)
- `.factory/playbooks/add-grpc-feature.md`

## Hard rules
- Ask instead of guessing: see `.factory/escalation.md`.
- Never weaken, skip or delete a test, analyzer or the gate to make it pass.
- Package versions only in `Directory.Packages.props`. A new package needs human approval.
- Learn from mistakes through `.factory/lessons.md`. Changes to `AGENTS.md`, `.factory/` and `docs/guidelines/` need human approval, except lessons the reviewer may approve there.
- Never commit secrets. Merge or push to `main` only after the human approves.
