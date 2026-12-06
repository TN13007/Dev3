# Dev3

Dev3 is a new project repository. Product scope and implementation stack will be defined by a project brief before implementation begins.

## Working agreements

- Read [AI instructions](AGENTS.md), [contribution guide](CONTRIBUTING.md) and the relevant [development workflow](docs/DEVELOPMENT-WORKFLOW.md) before changing the repository.
- Treat accepted specifications and decisions as the source of truth.
- Work on focused branches and use pull requests; do not develop directly on main.
- Prefer the smallest useful change and a working vertical slice over speculative infrastructure.
- Run relevant local checks and update documentation when behavior, architecture, setup or workflow changes.
- Do not claim completion until required checks pass and limitations are reported.

## Start here

1. Read [AGENTS.md](AGENTS.md).
2. Read [development workflow](docs/DEVELOPMENT-WORKFLOW.md).
3. Read [quality gates](docs/QUALITY-GATES.md).
4. Define the project goal and constraints in a project brief before choosing architecture or tools.

## Local repository check

    python tools/check_repo.py

## Repository status

This repository starts intentionally minimal. Technology-specific commands and rules are added when the actual project stack is selected. Do not invent a stack merely to make CI look comprehensive.
