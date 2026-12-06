# Development workflow

Use the full workflow for substantial changes and collapse steps for trivial edits. Do not create ceremony without reducing risk.

1. **Context check:** Read README, AGENTS, relevant specs/ADRs, Issue/PR, implementation and Git status. Preserve user changes.
2. **Objective:** Define observable outcome, scope, non-goals, acceptance criteria, constraints and verification. Clarify blocking ambiguity.
3. **Predict and plan:** Compare current and expected behavior. Choose the smallest viable solution. Identify responsibilities, data flow, affected files, risks and tests.
4. **Concept walk:** Explain problem → responsibility → data flow → outcome. Separate product decisions from routine engineering choices.
5. **Implement:** Use a focused branch. Build a coherent vertical slice. Avoid scope creep and speculative infrastructure.
6. **Verify:** Run repo checks, project formatter/static checks, build, tests and smoke/manual checks. Test actual gameplay/UX when player-facing behavior changes.
7. **Review:** Inspect full diff for correctness, regressions, security, scope, tests, assets and docs.
8. **Integrate:** Open a linked PR. Wait for required checks and review. Resolve feedback and merge according to repo policy.
9. **Reflect and document:** Update source-of-truth docs and add ADRs for consequential decisions. Close the Issue only when acceptance criteria are satisfied.

## Issue quality
A useful Issue includes context/problem, desired outcome, in-scope and non-goals, observable acceptance criteria, verification method, dependencies and risks. Use MUST / SHOULD / COULD / WON'T to make priority explicit. Organize tasks around user journey or vertical slices, not arbitrary file/class boundaries.

## Implementation brief
For substantial work, state current behavior and evidence, goal/non-goals, proposed responsibilities/data flow, expected files, verification plan, risks and user decisions required. A brief is unnecessary for trivial reversible edits.
