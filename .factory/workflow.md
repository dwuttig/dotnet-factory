# Feature workflow

State lives in files under `specs/NNNN-short-name/`, so any agent or session can resume.

| Step | Role | Output | Exit condition |
|---|---|---|---|
| 1 Spec | `roles/planner.md` | `spec.md` | **Human approves** |
| 2 Plan | `roles/planner.md` | `plan.md` | Every acceptance criterion maps to a test |
| 3 Implement | `roles/implementer.md` | code and tests | Plan tasks ticked |
| 4 Verify | implementer | gate output | `pwsh build/verify.ps1` exits 0 |
| 5 Review | `roles/reviewer.md` | `review.md` | No blocking findings |
| 6 Fix | implementer | commits | Back to step 4 |
| 7 Learn | implementer | entries in `lessons.md` | Each blocking finding and repeated gate failure has an entry or is caught by a new check |
| 8 Hand over | implementer | summary of the branch and proposed lessons | **Human approves** the branch and each lesson not approved by the reviewer; approved rules applied, gate green, then the branch is merged into `main` |

- Branch: `feature/NNNN-short-name`. No pull requests: merge into `main` only after the human approves.
- Run the review in a fresh session or subagent, so the author does not grade its own work.
- After 3 verify/review rounds without success, stop and escalate.
- A human decision about the process goes into `.factory/` or `AGENTS.md` on the same branch, not only into a spec.
- Trivial fixes (typo, one-line bug with a test) may skip steps 1 and 2.
