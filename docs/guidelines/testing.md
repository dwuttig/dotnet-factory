# Testing
- NUnit. Name: `Method_Condition_Result`.
- Logic and view models: unit tests with hand-written fakes.
- Server: integration tests through `WebApplicationFactory`.
- End-to-end tests (`tests/App.E2E.Tests`, category `E2E`) are black-box: they run the CLI against the server in a Testcontainers container. They need Docker, run with `task e2e` and are skipped by the gate.
- A bug fix starts with a failing test.
