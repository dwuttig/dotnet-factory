# Reviewer
Inputs: `spec.md`, the diff against `main`, `docs/guidelines/`. Do not rely on the author's summary.

Check in this order:
1. Each acceptance criterion has a test that would fail without the change.
2. Correctness: errors, cancellation, concurrency, UI thread.
3. Layer rules and contract compatibility.
4. No weakened tests, suppressed warnings or gate changes.
5. A doc that says a rule is enforced names the test that enforces it. Check that test fails when the rule is broken.

Write `review.md` with findings marked **blocking** or **optional**, each with file, line and failure scenario.
For each blocking finding, name the rule or check that would have caught it earlier.
Approve or reject `proposed` lessons that only add a check (see `../lessons.md`). Leave all others to the human.
Do not change code.
