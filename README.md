# Dev3

Dev3 is a top-down 2D mech-action project. The intended game centers on directly piloting one mech, with solo and crewed operating configurations and character-driven preparation between combat encounters.

The repository currently contains a small mechanics-first combat prototype. The intended product direction is documented in [docs/GDD.md](docs/GDD.md); the implemented slice and technical boundaries are documented separately in [docs/PROJECT-BRIEF.md](docs/PROJECT-BRIEF.md).

## Current prototype

The current playable slice includes:

- A circular placeholder player and one red enemy that chases the player.
- WASD and arrow-key movement relative to the camera orientation, including normalized diagonal movement.
- A committed Space dash covering 180 px over 0.12 seconds; the captured direction is camera-relative and cannot be changed or cancelled mid-dash.
- Holding Space after the dash accelerates into a sustained boost. With no movement input, both dash and boost travel camera-forward; releasing Space ends boost but never cancels the active dash.
- Collision against the arena boundaries.
- A subtle reference grid with stronger major lines every four cells.
- A vertical screen-center guide that remains fixed to the viewport.
- Captured, hidden mouse input with no cursor warping: horizontal relative movement rotates the player, while vertical relative movement moves a virtual crosshair along the screen-center guide.
- A camera that follows the player, keeps the player at the lower-center of the viewport and inherits its rotation.
- One pistol pickup collected with E.
- A held pistol and two overlapping hand placeholders that aim toward the virtual crosshair after collection.
- Left-click hitscan firing after pickup, with a short muzzle flash.
- One enemy with 3 HP, chasing the player and taking 1 damage per shot.
- Interaction requests are checked again by the interactable before they are accepted.

There is no ammo, reload, enemy attack, player health, wave spawning or pathfinding in the current prototype.

## Requirements

- Godot 4.7.2 .NET editor.
- .NET SDK 10.0.403 or a compatible latest patch in the same SDK feature band.

The project targets .NET 8.0 through Godot.NET.Sdk/4.7.2.

## Run the game

1. Open project.godot with the Godot 4.7.2 .NET editor.
2. Wait for the C# project to restore and build.
3. Press F5 / Run Project to launch the configured main scene.

## Controls

| Input | Action |
|---|---|
| W / Up | Move forward relative to the camera |
| A / Left | Move left relative to the camera |
| S / Down | Move backward relative to the camera |
| D / Right | Move right relative to the camera |
| Space (press) | Commit one dash in the current movement direction; with no movement input, dash camera-forward |
| Space (hold) | After the dash, accelerate into sustained boost along current movement input or camera-forward |
| Release Space | End boost; an active dash still completes |
| Mouse horizontal movement | Rotate the player and camera (adjust `PlayerController > Mouse Sensitivity > RotationSpeedDegreesPerPixel` in the Inspector) |
| Mouse vertical movement | Move the virtual crosshair along the vertical screen-center line and adjust pistol aim |
| E | Interact with a nearby object |
| Left mouse button | Use the currently equipped item |
| Escape | Release mouse capture and show the cursor |
| Any mouse button after Escape | Recapture and hide the cursor; the first left-click only recaptures and does not fire |
| Return to the game window | Restore mouse capture if it was active before focus was lost |

## Project structure

- Scenes/Main.tscn — composes the arena, player, chasing enemy and pistol pickup.
- Scenes/Arena.tscn — editor-authored floor, grid, border and collision walls.
- Scenes/InteractableObject.tscn — reusable proximity area that validates interaction range at acceptance.
- Scenes/PistolPickup.tscn — pistol-specific scene composed from the reusable interaction area and pistol visual.
- Scenes/Player.tscn — player body, controller, movement, equipment, aim, crosshair, pistol, visuals and camera.
- Scripts/Arena/ArenaGrid.cs — draws the editor-visible configurable reference grid.
- Scripts/Camera/PlayerCamera.cs — owns lower-center screen composition and camera-relative direction conversion.
- Scripts/Composition/MainComposition.cs — connects top-level actors and injects the window-level mouse capture manager.
- Scripts/Window/MouseCaptureManager.cs — owns operating-system cursor capture, focus-loss release and focus-regain restoration; PlayerController only requests capture changes.
- Scripts/Composition/PlayerComposition.cs — injects player-owned component dependencies, including the camera used as the movement reference frame.
- Scripts/Player/ — player input, immutable movement input snapshot, movement phases, equipment, aiming, usable items and muzzle flash.
- Scripts/Visuals/Crosshair.cs — draws the virtual crosshair from the shared PlayerAim state.
- Scripts/Visuals/ScreenCenterGuide.cs — draws a viewport-fixed vertical line through the screen center.
- Scripts/World/HealthState.cs — deterministic health and damage boundaries independent of scene lifecycle.
- Scripts/Validation/GameplayValueValidator.cs — shared finite/non-negative speed and finite/positive radius rules.
- Scripts/World/IDamageReceiver.cs — narrow target-side damage contract.
- Scripts/World/InteractableObject.cs — owns its local collision shape, validates overlap and emits accepted interaction requests.
- Scripts/World/PistolPickup.cs — applies the pistol-specific pickup result through an actor capability contract.
- Scripts/World/Enemy.cs — follows its injected target, validates exported configuration and delegates health rules.
- Tests/Dev3.Tests/ — automated tests for deterministic health and equipment rules.
- Tests/Godot/InteractionBoundarySmoke.tscn — headless physics smoke test for accepted and rejected interactions.
- docs/GDD.md — intended game vision, gameplay pillars, pilot/crew model, progression direction and open design decisions.
- docs/PROJECT-BRIEF.md — current playable scope and implementation boundaries.
- docs/DECISIONS/ — consequential technical decisions.

## Configure the arena grid

Select the Grid node inside Scenes/Arena.tscn. Its exported properties are editable in the Inspector and update the grid in the editor:

- Grid Size — total grid dimensions, centered on the Arena origin.
- Cell Spacing — distance between adjacent lines (default: 64 px).
- Major Line Every — major line interval (default: every 4 cells).
- Minor / Major Line Color — line colors and transparency.
- Minor / Major Line Width — line thickness.

The grid is visual guidance only. It does not snap or constrain player movement.

## Configure player screen position

Select the PlayerCamera node inside Scenes/Player.tscn. Under **Screen Composition**, adjust **PlayerScreenVerticalOffset** to control how far below the viewport center the player appears. The default is 180 px. The camera's local position rotates with the player, so the player stays at the lower-center of the screen as the camera turns.

## Checks

Run repository hygiene checks:

    python tools/check_repo.py

Build the Godot C# project:

    dotnet build Dev3.csproj --configuration Release

Run deterministic gameplay rule tests:

    dotnet test Tests/Dev3.Tests/Dev3.Tests.csproj --configuration Release

CI also downloads the matching Godot 4.7.2 .NET build, imports project resources in headless editor mode, and starts the configured main scene headlessly. These checks catch many project, C# and scene startup errors, but do not prove visual quality, input feel or the complete pickup/shoot/defeat flow. Perform that final gameplay smoke test in the Godot editor.
