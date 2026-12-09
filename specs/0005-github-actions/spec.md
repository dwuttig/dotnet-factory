# 0005 CI on GitHub Actions only
Status: draft

## Goal
CI runs on GitHub Actions. Azure DevOps is gone from the repository.

## Out of scope
- Releases, deployments, caching, matrix builds, code scanning.
- Any third-party action.

## Acceptance criteria
- AC1: Given the repository, then `azure-pipelines.yml` does not exist and no file mentions Azure DevOps.
- AC2: Given a push to `main` or `feature/**`, or a pull request, then `.github/workflows/ci.yml` runs the job `gate` (`windows-latest`, `pwsh build/verify.ps1`) and the job `e2e` (`ubuntu-latest`, `task e2e`).
- AC3: Given the job `gate` fails, then `e2e` still runs: neither job has `needs`.
- AC4: Given the workflow file, then every action is official (`actions/*`) and pinned to a major version, and the .NET SDK comes from `global.json`.
- AC5: Given the README, then it explains branch protection on `main` with the required checks `gate` and `e2e`, at least one required human review, and no self-approval.
- AC6: Given ADR 0003, then it records GitHub Actions as the CI.
- AC7: Given `.github/`, then `copilot-instructions.md` is unchanged.

## Contract changes
None.

## Open questions
None.

## Decisions
- One workflow file, two independent jobs. The branch rule requires both checks; that is where "e2e does not block the gate" ends: they run in parallel and report separately.
- `push` triggers on `main` and `feature/**` (the human works without PRs for now). A feature branch with an open PR runs twice; `concurrency` cancels the older run of the same ref.
- Test results: `actions/upload-artifact@v4` uploads the `.trx` files (replaces `PublishTestResults`).
- `task` installs from npm as before; Node is on the Ubuntu runner image.
- Files needing human approval: none. `AGENTS.md`, `.factory/` and `docs/guidelines/` hold no CI reference and stay unchanged.
- Spec 0004 line about `azure-pipelines.yml` is reworded to name the GitHub workflow.
