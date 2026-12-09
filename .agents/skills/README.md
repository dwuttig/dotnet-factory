# Always-on agent skills

Third-party skills vendored unchanged. `AGENTS.md` makes them active in every agent session.
Switch one off for a session with "stop caveman", "stop ponytail" or "normal mode".

| Skill | What it does | Source | License |
|---|---|---|---|
| `caveman` | Terse chat voice: answer first, no filler, every technical fact kept. Code, docs, commits and other persisted text stay in normal prose. | [JuliusBrussee/caveman](https://github.com/JuliusBrussee/caveman/blob/c5fea1e0b4f1a619f1c92f0ca5faa78d746bff97/skills/caveman/SKILL.md) @ `c5fea1e` | Apache-2.0 (`caveman/LICENSE`, `caveman/NOTICE`), earlier MIT parts (`caveman/LICENSE-MIT`) |
| `ponytail` | "Lazy senior dev": the smallest complete change, reuse before new code, no unrequested abstractions or dependencies, a test for non-trivial logic. | [DietrichGebert/ponytail](https://github.com/DietrichGebert/ponytail/blob/ebd8654c2c627f721eb8f9c0d1bd4090a29f9e10/skills/ponytail/SKILL.md) @ `ebd8654` | MIT (`ponytail/LICENSE`) |

"Caveman" is a trademark of Julius Brussee; it is used here only to name the upstream skill.

## Notes

- Only the main `SKILL.md` of each project is vendored. Commands it mentions for sibling skills
  (`/caveman ultra`, `/caveman wenyan`, `/ultracave`, `/megacave`, the `ponytail-*` skills) and
  upstream hooks are not installed here.
- The repository's hard rules in `AGENTS.md` and `.factory/` win over a skill where they differ.
- To update: copy the new `SKILL.md` from upstream, update the commit in this table, and check the
  upstream license and NOTICE again.

## Repo skills

Written for this repository. Each one points at the `.factory/` file that is the source of truth and does not copy it.
They are not always-on: load one when its step comes up.

| Skill | Source of truth |
|---|---|
| `add-intent` | `.factory/playbooks/add-grpc-feature.md` (steps 5 to 8) |
| `write-spec` | `.factory/roles/planner.md`, `.factory/templates/spec.md` |
| `review` | `.factory/roles/reviewer.md` |
