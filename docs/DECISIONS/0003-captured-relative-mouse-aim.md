# ADR 0003: Captured relative mouse input, shared aim state and camera-relative movement

- Status: Accepted
- Date: 2026-12-09

## Context

The prototype needs horizontal mouse movement to rotate the player while vertical mouse movement controls a virtual cursor constrained to the screen-center line. The previous implementation attempted to constrain one physical cursor axis with repeated mouse warping while the camera and weapon aim independently polled absolute cursor positions. Those mechanisms produced conflicting coordinate updates and visible jitter.

Godot does not provide a one-axis mouse-capture mode. Since the camera inherits the player's rotation, movement input must also use the camera's orientation so that forward, backward and strafing remain consistent with the current view. The player should remain horizontally centered but sit in the lower portion of the viewport, leaving more visible space in the direction the player is facing.

## Decision

- Capture and hide the hardware cursor with Godot's captured mouse mode. Do not warp the cursor.
- Consume InputEventMouseMotion.Relative as the only mouse-motion input.
- Route relative X to player rotation using the exported `RotationSpeedDegreesPerPixel` setting (default 0.05 degrees per mouse pixel, adjustable from 0.001 to 1.0 on the PlayerController node in the Inspector), and relative Y to the vertical virtual cursor coordinate (AimDistance).
- PlayerAim owns AimDistance and its derived world-space AimPoint.
- The crosshair and weapon aim consume the same AimPoint; they do not poll absolute mouse coordinates or maintain separate cursor state.
- PlayerCamera is a child of the player, follows its transform and inherits its rotation. Its local position is `(0, -PlayerScreenVerticalOffset)`, with an exported default of 180 px. This moves the camera target upward in the player's local screen frame, so the player appears 180 px below the viewport center. The offset rotates with the player, preserving the lower-center composition after turns.
- PlayerCamera does not read mouse input. Do not use Camera2D.Offset for this screen-relative composition because that offset is applied in world coordinates and would not remain aligned with screen-up as the camera rotates.
- PlayerController receives the camera through PlayerComposition and rotates the WASD/arrow-key input vector by Camera2D.GlobalRotation before passing the resulting world-space direction to PlayerMovement.
- PlayerMovement remains responsible only for applying the supplied world-space direction to the CharacterBody2D.
- MouseCaptureManager, composed at the Main scene level, owns operating-system cursor capture and application-focus recovery. PlayerController only requests capture or release; it does not manage window lifecycle.
- Escape requests release. Any mouse-button press while released requests recapture; the first left-click is consumed for recapture and does not also trigger the equipped item. On application focus loss, MouseCaptureManager releases the operating-system capture while preserving the requested state. On focus regain, it reapplies capture only if capture was requested before focus loss. An intentional Escape release remains respected.
- Smooth presentation may be added later without changing the authoritative aim state.

## Consequences

- Mouse input does not depend on the physical cursor's absolute position and does not require cursor warping.
- Camera, crosshair and weapon aiming cannot drift apart by reading different mouse coordinate sources.
- The virtual cursor is constrained to one screen-space vertical line while player rotation remains independently controlled by horizontal mouse movement.
- WASD and arrow keys rotate with the camera: when the camera turns 90 degrees clockwise, forward moves right, left moves up, backward moves left and right moves down in world space.
- The player remains at the lower-center of the viewport, leaving more visible play space ahead of the player. The vertical offset can be tuned on the PlayerCamera node in the Inspector.
- Movement speed remains normalized, including diagonal input.
- Headless CI can validate compilation and scene startup, but manual gameplay is still required to judge input feel and verify movement behavior.


## Manual Focus Acceptance Checklist

- [ ] Start the game; the cursor is captured and hidden.
- [ ] Alt+Tab to another application; the manager releases operating-system capture but remembers that capture was requested.
- [ ] Return to the game; capture is reapplied after focus returns.
- [ ] Press Escape, Alt+Tab away and return; the cursor remains visible because capture was intentionally released.
- [ ] Right-click to recapture, Alt+Tab away and return; capture is restored again.
