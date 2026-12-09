---
name: write-spec
description: Write specs/NNNN-name/spec.md for a dotnet-factory feature and stop for human approval. Use at step 1 of the feature workflow.
---

# write-spec

Source of truth: `.factory/roles/planner.md` and `.factory/templates/spec.md`. Follow them. Do not restate them here.

1. Pick the next free number: list `specs/`. Create `specs/NNNN-short-name/spec.md` from the template.
2. Acceptance criteria: testable, Given/When/Then, no code.
3. Anything unclear: ask as `.factory/escalation.md` says. Record answers under "Decisions".
4. Set `Status: draft`. Stop. Only the human sets `approved`, and only after stating it. Note where they stated it (`.factory/escalation.md`).
5. Next step: `plan.md` (`.factory/workflow.md`, step 2).
