# ADR 0003: Captured relative mouse input and shared aim state

- Status: Accepted
- Date: 2026-12-09

## Context

The prototype needs horizontal mouse movement to rotate the player while vertical mouse movement controls a virtual cursor constrained to the screen-center line. The previous implementation attempted to constrain one physical cursor axis with repeated mouse warping while the camera and weapon aim independently polled absolute cursor positions. Those mechanisms produced conflicting coordinate updates and visible jitter.

Godot does not provide a one-axis mouse-capture mode.

## Decision

- Capture and hide the hardware cursor with Godot's captured mouse mode. Do not warp the cursor.
- Consume InputEventMouseMotion.Relative as the only mouse-motion input.
- Route relative X to player rotation and relative Y to the vertical virtual cursor coordinate (AimDistance).
- PlayerAim owns AimDistance and its derived world-space AimPoint.
- The crosshair and weapon aim consume the same AimPoint; they do not poll absolute mouse coordinates or maintain separate cursor state.
- PlayerCamera follows the player with a fixed zero offset and ignores player rotation. It does not read mouse input.
- Escape releases capture; right-click recaptures it.
- Smooth presentation may be added later without changing the authoritative aim state.

## Consequences

- Mouse input does not depend on the physical cursor's absolute position and does not require cursor warping.
- Camera, crosshair and weapon aiming cannot drift apart by reading different mouse coordinate sources.
- The virtual cursor is constrained to one screen-space vertical line while player rotation remains independently controlled by horizontal mouse movement.
- Headless CI can validate compilation and scene startup, but manual gameplay is still required to judge input sensitivity and perceived smoothness.
