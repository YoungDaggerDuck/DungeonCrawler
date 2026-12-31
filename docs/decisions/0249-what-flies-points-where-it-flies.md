# 0249: What flies points where it flies, and both hands on the bow

- **Status:** accepted
- **Date:** 2026-12-31
- **Changes:** 0198 (the bow) and 0116 (sixteen ways) for what flies.

## Context

The owner: "Shooting bow top right (diagonal) shows two arms in the animation? Looks like two right hands one drawing one holding?", and "sometimes when shooting at an angle, arrows have wrong tilt - not sure if this is because they are "pixel perfect" and have to snap to a pixel grid? For stuff like
arrows etc. we can "turn" it and in theory have diagonal or any other angle pixels."

## Decision

- **An arrow is one picture, turned by its true angle as it is drawn** (`Mover.Turn`, `Scene.Tilt`), its pixels with it. There were sixteen pictures, so it could be eleven degrees off. What goes to the left is turned from the picture that points left, so that it is lit from above whichever way it goes.
- **Whoever points something a way is turned to a side**, but for what is nearly straight up or down (`Player`): half way between, seen from behind or before, both arms are on one side of the body, and that is what looked like two right hands.

## Consequences

- Only what flies is turned freely. What somebody holds keeps to its sixteen ways, since it is part of a figure whose pixels are the art's.
