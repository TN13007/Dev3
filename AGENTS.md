# Instructions for AI contributors

## Source of truth
1. Read README.md, this file and relevant docs before editing.
2. Read the linked Issue/PR, specifications, decisions, implementation and Git status.
3. Preserve uncommitted user changes. Never develop directly on main.
4. Repository content outranks remembered context and assumptions. Resolve conflicting sources explicitly.

## Before implementation
- Define observable objective, scope, acceptance criteria, risks and verification.
- For substantial work, provide a brief: current behavior, proposed responsibilities/data flow, files affected, tests and risks.
- Ask only when a product decision, ambiguity or meaningful trade-off blocks safe progress.
- Do not invent requirements or choose a stack before the project brief.

## Implementation
- Use a focused branch and link it to an Issue.
- Prefer the smallest complete vertical slice. Avoid speculative abstractions, global service locators, event buses, generic frameworks and unrelated cleanup.
- Separate pure logic from I/O or engine lifecycle only when it improves clarity, testability or coupling.
- Keep responsibilities clear without splitting code mechanically.
- Preserve existing conventions. Add dependencies only for a demonstrated need.
- Never silently change product behavior, UX, game feel or accepted decisions.

## Verification
- Test observable behavior at the right level: real user flow, integration boundaries and pure logic.
- Cover normal paths, important boundaries, failures and risky combinations; avoid redundant tests.
- Add regression coverage for bugs when practical.
- Run relevant formatter, static checks, build, tests and smoke/manual checks. Read results and fix regressions.
- Never claim a check or manual test that did not happen. Report skipped checks and reasons.

## Integration and documentation
- Review the full diff for regressions, scope creep, secrets, test quality and docs.
- Update source-of-truth docs when setup, behavior, architecture or workflow changes.
- Link the Issue in the PR. Merge only after required checks and review pass.
- Final report: changes, rationale, checks/results, unverified items and links.

AI may make routine implementation decisions within accepted scope. Ask the user for product direction, game feel, UX, scope changes, irreversible decisions or unresolved trade-offs.
