# .NET client-server software factory

A local-first, agent-agnostic template: agents implement features from specs, a script judges the result, a human approves.

## Start
1. Install the .NET 10 SDK and PowerShell. The WPF client needs Windows.
2. Run `dotnet dev-certs https --trust` once.
3. `git init -b main`, then `pwsh build/verify.ps1`.
4. Open any coding agent in the repo root and say:
   > Implement a feature: <description>. Follow AGENTS.md.

## Human checkpoints
- Approve the spec before implementation.
- Review the pull request before merge.

## Azure DevOps
1. Create a pipeline from `azure-pipelines.yml`.
2. For Azure Repos, add it as a **Build Validation** branch policy on `main` (the YAML `pr:` trigger is ignored there).
3. Require at least one human reviewer and block self-approval.

## Rename
`App` is a placeholder prefix for folders, projects, namespaces and the solution.

## Licensing
Prism is pinned to 8.1.97, the last MIT-only line. Prism 9 has different license terms; check them before upgrading.
