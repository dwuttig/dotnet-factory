---
name: review
description: Independent review of a dotnet-factory feature branch against its spec. Use at step 5 of the feature workflow, in a fresh session or subagent, never in the author's session.
---

# review

Source of truth: `.factory/roles/reviewer.md`. Follow it, all five checks, in order. Do not restate it here.

1. Fresh session or subagent. Authored this branch in this session? Stop and say so.
2. Inputs only: `specs/NNNN-name/spec.md`, `git diff main...HEAD`, `docs/guidelines/`. Ignore the author's summary.
3. Check 5 in practice: run the test the doc names, break the rule, see it fail, restore.
4. Write `specs/NNNN-name/review.md`. Change no code.
5. Lessons: handling rules are in `.factory/lessons.md`.
