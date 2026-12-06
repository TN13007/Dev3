# Dev3

Dev3 is a small top-down 2D game project exploring how core game mechanics can be preserved while their presentation and production scope are simplified. It is mechanics-first and is not locked to a particular genre.

## Current prototype

The first playable slice establishes player movement, mouse-facing hands and camera behavior:

- A circular placeholder player with two small matching circular hands.
- The hands rotate toward the mouse cursor independently of movement direction and swing in opposite phases while the player moves.
- WASD and arrow-key movement, including diagonal movement at the same maximum speed.
- Collision against the arena boundaries.
- A subtle reference grid with stronger major lines every four cells.
- A camera that follows the player without positional lag and smoothly offsets toward the mouse.
- No weapon, shooting, enemy AI or combat systems yet.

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
| Mouse | Aim the player's hands and shift the camera view toward the cursor |

## Project structure

- Scenes/Main.tscn — composes the arena, player and enemy.
- Scenes/Arena.tscn — editor-authored floor, grid, border and collision walls.
- Scripts/Arena/ArenaGrid.cs — draws the editor-visible configurable reference grid.
- Scripts/Player/ — player input, movement and mouse aiming.
- Scripts/Visuals/ — reusable configurable circle placeholder visual.
- Scenes/Enemy.tscn — stationary enemy placeholder with a circle collision shape.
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
