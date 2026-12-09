# ADR 0005: Explicit camera frame and movement input handoff

- Status: Accepted for the current control prototype
- Date: 2026-12-09

## Context

PlayerController previously converted movement input using Camera2D.GlobalRotation and separately calculated camera-forward. PlayerMovement received these values through separate setter calls and dash/boost commands. Its dash/boost state was represented by multiple booleans and timers, making valid phase combinations implicit.

The next movement iteration may introduce acceleration, deceleration, inertia and additional movement feedback. Those changes should not require PlayerMovement to read input or understand camera transforms.

## Decision

- PlayerCamera owns the view-relative coordinate frame. It exposes ToWorldDirection for camera-local direction conversion and ForwardDirection as the canonical camera-forward vector.
- PlayerComposition injects the concrete PlayerCamera type rather than a generic Camera2D.
- PlayerController reads input and creates one immutable PlayerMovementInput snapshot per rendered frame. The snapshot contains world-space movement direction, camera-forward, a dash-pressed edge and boost-held state. Movement direction is sampled once and consumed by the next physics update.
- PlayerMovement consumes that snapshot and never reads Input or queries the camera.
- PlayerMovement owns an explicit Normal, Dashing and Boosting phase. Dash presses are latched until consumed by the physics loop; a dash captures its direction once and is not cancelled by releasing the action.
- PlayerMovement remains the sole writer of CharacterBody2D.Velocity and the sole caller of MoveAndSlide.
- Do not add inertia or tune the movement feel as part of this structural refactor. Preserve the current direct normal movement and existing dash/boost values.

## Consequences

- Camera transform math has one owner and can change without duplicating rotation calculations in controllers or movement logic.
- Movement receives one coherent input snapshot rather than several independently updated values.
- Camera and input dependencies stop at PlayerController; PlayerMovement remains testable and independent of Godot input and camera nodes.
- Explicit movement phases make dash/boost transitions easier to read and extend.
- The architecture now has a clear place to add acceleration/deceleration later, but it does not yet implement inertia.
