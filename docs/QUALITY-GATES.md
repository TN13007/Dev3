# Quality gates

Gates catch meaningful defects, not maximize tool count or test count.

## 1. Repository integrity
Run:

    python tools/check_repo.py

This uses Python standard library only. It checks required files, UTF-8, trailing whitespace, final newlines, conflict markers and supported local Markdown links. It does not enforce an unselected language or engine.

## 2. Project static checks
After stack selection, document and automate the ecosystem formatter, linter, analyzer and type checks. Prefer existing tools; avoid overlapping tools without a demonstrated gap.

## 3. Build
Build the actual project in the CI configuration. A successful compile does not prove correct runtime behavior.

## 4. Automated tests
Use unit tests for deterministic domain rules, integration tests for system boundaries and end-to-end/smoke tests for critical user flows. Cover normal paths, important boundaries, failures and risky combinations. Avoid redundant tests and assertions tied to incidental implementation.

## 5. Manual acceptance
For player-facing/visual changes, verify the actual flow in the target runtime. Record scenario and result in the PR. A test scene or unit test alone is not gameplay acceptance.

## CI policy
- Pull requests to main and branch pushes run repository checks.
- If a .NET solution/project exists, CI restores, builds and tests it.
- Without a project manifest, the .NET job is skipped; neutral repositories still pass repo checks.
- Failing required checks fail CI. Never hide failures with continue-on-error.
- Use least-privilege permissions, bounded execution time and concurrency cancellation.
- Fork PRs receive no secrets or write permissions.
- CI must not claim Godot editor import, headless runtime, rendering or gameplay validation until matching engine/runtime checks actually run.

## Godot .NET follow-up
When the project brief confirms Godot and its exact version: pin/document the engine and matching SDK; install the matching .NET-enabled editor/runtime in CI; run headless import/project validation; run supported automated tests; keep gameplay acceptance as a separate manual/end-to-end check; verify on a real PR before making the check required.

## Security and reporting
Never commit credentials. Use GitHub secrets only when needed and grant minimum permissions. Review dependencies for maintenance, license, security and necessity. Add ecosystem-native audits once the stack is known. PR reports must distinguish automated evidence from manual evidence and list skipped checks with reasons. Green CI means only configured checks passed.
