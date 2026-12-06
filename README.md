# Dev3

Dev3 is a small top-down 2D game project exploring how core game mechanics can be preserved while their presentation and production scope are simplified. It is mechanics-first and is not locked to a particular genre.

## Current prototype

The current playable slice includes:

- A circular placeholder player and one red enemy that chases the player.
- WASD and arrow-key movement, including diagonal movement at the same maximum speed.
- Collision against the arena boundaries.
- A subtle reference grid with stronger major lines every four cells.
- A camera that follows the player without positional lag and smoothly offsets toward the mouse.
- One pistol pickup collected with E.
- A held pistol and two overlapping hand placeholders that appear after collection and aim toward the mouse.
- Left-click hitscan firing after pickup, with a short muzzle flash.
- One enemy with 3 HP that chases the player and takes 1 damage per hit.

There is no ammo, reload, enemy attack, player health, wave spawning or pathfinding.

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
| W / Up | Move up |
| A / Left | Move left |
| S / Down | Move down |
| D / Right | Move right |
| Mouse | Aim the held pistol and shift the camera view toward the cursor |
| E | Interact with a nearby object / pick up the pistol |
| Left mouse button | Use the currently equipped item |

## Project structure

- Scenes/Main.tscn — composes the arena, player, chasing enemy and pistol pickup.
- Scenes/Arena.tscn — editor-authored floor, grid, border and collision walls.
- Scenes/InteractableObject.tscn — reusable interaction area detected by the player's interaction sensor.
- Scenes/PistolPickup.tscn — pistol-specific scene composed from the reusable interaction area and pistol visual.
- Scripts/Arena/ArenaGrid.cs — draws the editor-visible configurable reference grid.
- Scripts/Player/ — player input, movement, mouse aim, equipment, usable-item contract, pistol behavior and muzzle flash.
- Scripts/Visuals/ — reusable configurable placeholder visuals.
- Scripts/World/InteractableObject.cs — exposes an interaction signal when requested by PlayerController.
- Scripts/World/PistolPickup.cs — applies the pistol-specific pickup result.
- Scripts/World/Enemy.cs — follows the player, tracks 3 HP and is removed after taking enough hits.
- Scripts/Player/PlayerController.cs — reads player input and delegates movement, interaction and item use.
- Scripts/Player/PlayerEquipment.cs — tracks the currently equipped item and delegates its use.
- Scripts/Player/IUsable.cs — contract implemented by items that can be used.
- Scripts/Player/Pistol.cs — owns hitscan firing, muzzle flash and enemy damage.
- Scripts/Visuals/PistolPlaceholderVisual.cs — draws the pistol placeholder.
- Scripts/Camera/ — mouse-offset camera behavior.
- docs/PROJECT-BRIEF.md — current product scope and non-goals.
- docs/DECISIONS/ — consequential technical decisions.

## Configure the arena grid

Select the Grid node inside Scenes/Arena.tscn. Its exported properties are editable in the Inspector and update the grid in the editor:

- Grid Size — total grid dimensions, centered on the Arena origin.
- Cell Spacing — distance between adjacent lines (default: 64 px).
- Major Line Every — major line interval (default: every 4 cells).
- Minor / Major Line Color — line colors and transparency.
- Minor / Major Line Width — line thickness.

The grid is visual guidance only. It does not snap or constrain player movement.

## Checks

Run repository hygiene checks:

    python tools/check_repo.py

Build the Godot C# project:

    dotnet build Dev3.csproj --configuration Release

CI also runs the configured .NET build/test step. A successful build does not replace opening the project in Godot and testing the actual gameplay behavior.
