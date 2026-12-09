# When to stop and ask

Ask the human when:
- acceptance criteria are missing, ambiguous or contradict existing behaviour
- a change breaks a `.proto` contract
- a new package, project or architectural pattern is needed
- security, authentication or data deletion is involved
- the gate fails for a reason unrelated to your change
- 3 fix rounds have not succeeded

Ask like this: what is unclear, the options, your recommendation. One batch of questions, not a drip.
Record answers in the spec under "Decisions".
Record a human approval or decision only when the human stated it. Note where they stated it.
