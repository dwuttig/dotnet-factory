# Lessons log

How the factory learns from its mistakes. Append-only.

## Rules
- Add an entry for each **blocking** review finding and each gate failure that needed more than one fix round.
  Skip it when the fix itself already adds a test or check that catches the mistake next time.
- An entry proposes one rule and the file it goes into (`AGENTS.md`, `.factory/`, `docs/guidelines/`).
  Prefer a rule a test, analyzer or the gate can check over prose (ADR 0001).
- The author writes status `proposed`. Who may approve depends on the rule:
  - Adds a check only (a test, an analyzer, a gate step): the reviewer, in a fresh session, may set `approved`.
  - Prose rule or process change: only the human sets `approved` or `rejected`, at hand-over.
  - Loosens a rule, test, analyzer or the gate: never approved by an agent.
- An approval names who gave it and where, for example `Status: approved (reviewer, specs/0004-x/review.md)`.
- Apply an approved rule on the same branch, run the gate, then set `applied` with the target file.
- A lesson never loosens the gate, a test or an analyzer.
- Do not read this log for rules. Applied rules live in their target files.

## Entry format
```
## L-NNNN Short title
- Source: specs/NNNN-name/review.md B1 (or: gate, step 4, spec NNNN)
- What went wrong: one or two sentences
- Proposed rule: the exact sentence to add
- Target: file
- Status: proposed | approved (by whom, where) | rejected | applied
```

## L-0001 Docs claimed a rule was enforced, but no test checked it
- Source: specs/0002-intents/review.md B1
- What went wrong: `architecture.md` and `wpf-mvvm.md` said a test stops view models from calling gateways. No test did.
- Proposed rule: "A doc that says a rule is enforced names the test that enforces it. The reviewer checks that test fails when the rule is broken."
- Target: `.factory/roles/reviewer.md`
- Status: applied (approved by the human in the project thread, 2026-12-09)

## L-0002 Human approval was inferred, not given
- Source: specs/0002-intents/review.md O3
- What went wrong: the implementer marked the spec approved and recorded four decisions, inferred from a merge.
- Proposed rule: "Record a human approval or decision only when the human stated it. Note where they stated it."
- Target: `.factory/escalation.md`
- Status: applied (approved by the human in the project thread, 2026-12-09)

## L-0003 A process decision lived only in a spec
- Source: specs/0002-intents/review.md O5
- What went wrong: "local branch, no PR" was recorded only in spec 0002, so `workflow.md` still said otherwise.
- Proposed rule: "A human decision about the process goes into `.factory/` or `AGENTS.md` on the same branch, not only into a spec."
- Target: `.factory/workflow.md`
- Status: applied (approved by the human in the project thread, 2026-12-09)

## L-0004 A plan risk quietly weakened an acceptance criterion
- Source: specs/0003-amount-in-words/review.md B1
- What went wrong: AC8 says the app stays usable after a failed server call. The plan listed "restart the client if the language load fails" as a risk, and the code followed it, so "Convert" stayed disabled.
- Proposed rule: "A plan risk that makes an acceptance criterion hold only partly is a question for the human before implementing, not a note."
- Target: `.factory/roles/planner.md`
- Status: applied (approved by the human, "1. approved", project thread, 2026-12-09 19:58 UTC)
