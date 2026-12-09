# ADR 0001: Agent-agnostic, gate-driven factory
Status: accepted

- Instructions are plain Markdown; tool-specific files only point to `AGENTS.md`.
- One script, `build/verify.ps1`, defines "done" locally and in CI.
- Layering is enforced by tests, not only by prose.
