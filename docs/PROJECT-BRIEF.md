# Project brief

## Product direction
Dev3 is a small 2D game project for exploring how recognizable game mechanics can be preserved while their presentation and production scope are simplified. The project is mechanics-first, not tied to a specific genre or source game.

The first implementation is a top-down control prototype. It establishes a deliberately small foundation for movement, mouse-facing presentation and camera behavior before any combat or progression systems are introduced.

## Player experience goal
The player should be able to move around a bounded arena with immediate, predictable keyboard controls. Two small hands indicate the player's facing direction by rotating toward the mouse cursor. While moving, they swing in opposite phases along curved paths and settle back into a relaxed pose when movement stops. The camera should follow the player without positional lag and shift the view slightly toward the mouse.

## First vertical slice

- A circular placeholder player with two small circular hands in the same visual style.
- The hands sit near the forward side of the player and rotate toward the mouse cursor.
- While moving, the hands swing in opposite phases: the backward stroke follows a compact arc, while the forward stroke curves toward the center near its front endpoint.
- The front endpoint keeps a small gap from the player body, and the hands smoothly return to their relaxed resting positions when movement stops.
- Mouse aiming is independent of world-relative movement direction.
- One stationary red circular enemy placeholder, using the same radius and collision size as the player body.
- WASD and arrow-key movement in four cardinal directions, with diagonal movement.
- Equal maximum movement speed in cardinal and diagonal directions.
- Collision against the arena boundary.
- A camera that follows the player immediately and eases toward a capped offset in the mouse direction.
- An arena authored as a reusable Godot scene so floor geometry, boundaries and collision shapes can be adjusted in the editor.
- A configurable reference grid visible in the editor and at runtime; it communicates distance but does not constrain movement.

## Constraints

- Engine: Godot 4.7.2 .NET.
- Language: C#.
- Runtime target: .NET 8.0, using the installed .NET 10 SDK.
- Keep the scene and script structure understandable; split input collection and movement execution because they are distinct responsibilities.
- Use placeholder geometry. No external art assets are required for this slice.
- Keep static level layout in Godot scenes rather than drawing it procedurally in gameplay scripts. The grid is a visual helper with editor-exposed settings, not gameplay geometry.
- Disable Camera2D position smoothing so the camera stops following as soon as the player stops; retain the separate smooth interpolation for mouse-directed offset.

## Explicit non-goals

- Arms, weapon sprites, shooting, damage, health, inventory, economy, stamina or upgrades.
- Enemy AI or combat.
- Grid-snapped or turn-based movement.
- Acceleration, dash, weapon recoil or other game-feel decisions not yet requested.
- Full-body or leg animation, polished art, audio or a production level.
- Generic gameplay frameworks or abstractions for hypothetical future systems.

## Acceptance principle

The prototype is successful when the control and camera behavior can be experienced and judged in the running game. A successful compile is necessary but does not replace gameplay verification.
