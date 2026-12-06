# Project brief

## Product direction

Dev3 is a small 2D game project for exploring how recognizable game mechanics can be preserved while their presentation and production scope are simplified. The project is mechanics-first, not tied to a specific genre or source game.

The current prototype is a top-down control slice with movement, mouse aim, a minimal equipment interaction and basic projectile firing. It introduces one pistol without expanding into a combat or inventory system.

## Player experience goal

The player should be able to move around a bounded arena with immediate, predictable keyboard controls. The camera should follow the player without positional lag and shift the view slightly toward the mouse. The player can collect one pistol, aim it toward the cursor and fire a simple projectile.

## First vertical slice

- A circular placeholder player.
- A mouse-tracking aim pivot that rotates the held pistol and hand placeholders toward the mouse after pickup.
- One stationary red circular enemy placeholder used as a projectile collision target; it has no health or behavior.
- WASD and arrow-key movement in four cardinal directions, with diagonal movement.
- Equal maximum movement speed in cardinal and diagonal directions.
- Collision against the arena boundary.
- A camera that follows the player immediately and eases toward a capped offset in the mouse direction.
- An arena authored as a reusable Godot scene so floor geometry, boundaries and collision shapes can be adjusted in the editor.
- A configurable reference grid visible in the editor and at runtime; it communicates distance but does not constrain movement.
- One world pistol pickup that the player collects by pressing E within its interaction radius.
- A simple held pistol and two overlapping hand placeholders that appear only after collection.
- A reusable InteractableObject scene that detects nearby bodies, exposes its interaction radius as scene data and emits an interaction request; each pickup scene owns its own response.
- Left-click shooting after collection; each click creates one projectile from the pistol muzzle in the current aim direction.
- Projectiles travel at a fixed speed and disappear when they hit a physics body or exceed their lifetime.

## Interaction and shooting responsibilities

InteractableObject.tscn owns only the shared interaction boundary: proximity detection, an Inspector-configurable interaction radius and the E input request. PistolPickup.tscn composes that scene and handles the pistol-specific result.

PlayerShooting owns the player-side firing input and creates a projectile only when PlayerEquipment reports that the pistol is equipped. PistolProjectile owns its movement, collision response and lifetime. It does not apply damage or alter the enemy.

## Constraints

- Engine: Godot 4.7.2 .NET.
- Language: C#.
- Runtime target: .NET 8.0, using the installed .NET 10 SDK.
- Keep the scene and script structure understandable; split input collection and movement execution because they are distinct responsibilities.
- Use placeholder geometry. No external art assets are required for this slice.
- Keep static level layout in Godot scenes rather than drawing it procedurally in gameplay scripts. The grid is a visual helper with editor-exposed settings, not gameplay geometry.
- Disable Camera2D position smoothing so the camera stops following as soon as the player stops; retain the separate smooth interpolation for mouse-directed offset.

## Explicit non-goals

- Ammo, reload, automatic fire, fire-rate systems, weapon switching or inventory UI.
- Damage, health, enemy reactions, enemy AI, enemy combat or combat balancing.
- Multiple weapon types, weapon recoil, muzzle flash or weapon audio.
- Arms, hand animation, weapon sprites or polished weapon art.
- Economy, stamina, upgrades or progression systems.
- Grid-snapped or turn-based movement.
- Acceleration, dash or other game-feel decisions not yet requested.
- Full-body or leg animation, polished art, audio or a production level.
- Generic gameplay frameworks or abstractions for hypothetical future systems.

## Acceptance principle

The prototype is successful when the control, pickup, aiming and shooting behavior can be experienced and judged in the running game. A successful compile is necessary but does not replace gameplay verification.
