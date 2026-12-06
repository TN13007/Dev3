# Contributing

## Setup
Read README.md, AGENTS.md, docs/DEVELOPMENT-WORKFLOW.md and docs/QUALITY-GATES.md. Install only tools required by the confirmed project stack. Run:

    python tools/check_repo.py

Then run project-specific commands documented in README.

## Branches
Use one focused branch per task:
- feature/<issue>-short-name
- fix/<issue>-short-name
- docs/<issue>-short-name
- chore/<issue>-short-name

Keep commits small and purposeful. Do not commit secrets, caches, temporary exports or unnecessary generated output.

## Issues and pull requests
Every meaningful change links to an Issue with context, scope, acceptance criteria and verification. PRs explain what changed, why, how it was tested, CI status and known limitations. Include screenshots/video for meaningful visual changes. Review the full diff before requesting review.

## Completion
A task is complete only when acceptance criteria are met, required CI checks pass, relevant docs are updated and the PR is integrated. If a check cannot run, state the limitation.
