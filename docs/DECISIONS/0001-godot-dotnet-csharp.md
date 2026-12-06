# ADR 0001: Use Godot .NET and C#

- Status: Accepted
- Date: 2026-12-07

## Context

Dev3 is a new game repository and needs a concrete engine and language before a runnable prototype can be created. The existing development environment already includes Godot .NET and the .NET SDK, and the project is intended to use C# rather than GDScript.

## Decision

- Use Godot 4.7.2 .NET.
- Use C# for gameplay scripts.
- Use the Godot .NET SDK package version 4.7.2.
- Target .NET 8.0, while using the installed .NET SDK 10.0.403 for restore and build.
- Keep gameplay code in small, responsibility-focused scripts attached to explicit scene nodes.

## Consequences

- The project must be opened with the .NET-enabled Godot editor, not the standard non-.NET editor.
- The repository pins the .NET SDK feature line used by the current development environment.
- CI can validate C# restore/build, but the current workflow does not launch the Godot editor or prove scene import and gameplay behavior.
- Engine-specific automation can be added when a reliable headless Godot runtime is available in CI.
