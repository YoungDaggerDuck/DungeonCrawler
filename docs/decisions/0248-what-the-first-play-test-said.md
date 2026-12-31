# 0248: What the first play test said

- **Status:** accepted
- **Date:** 2026-12-31
- **Changes:** 0037 (the start room), 0193 and 0201 (digging), 0061 and guide §5.9 (the carried light), 0191 and guide §7 (the camera), 0075 (the wind over a meadow). Generation is version 313.

## Context

The owner played the game himself on the night of 31 December and wrote nine points. Seven of them are here; the bag and what drops a frame have records of their own (0250, 0252).

> "1. Don't have character light up. 2. Starting room should not have a fence? A little more random layout perhaps? But always some branches/roots and rocks. ... 4. Pushed back when mining? Both stuff you can and cant mine. 5. Can mine block behind other blocks? Dont! ...
> 7. Meadow wind way too loud. and not very natural. Sounds more like waves? 8. When mining eg straight down, and walking downward, sometimes character animations shows mining to the side for 1-2 frames."

Of the last he asked how it would be solved, and said of the camera: "No see I knew the camera was the issue! Just fix that so camera is snappy!", "Would that not fix it much more robust? And then back to old digging structure?"

## Decision

- **The camera is on the player**, every frame, to the pixel (`Camera.Follow`). It eased after them and lagged by some pixels, so a pointer held still slid toward the feet of whoever walked, and what they pointed at changed under them. That was the cause of the turning; the rest below is what was left of it.
- **What is got at** (`Sim/Reaching.cs`): what one points at, if any side of it can be seen from the middle of the feet; if none can, the first block on the line to it. So nothing behind another block is dug, and nobody can point past a wall. Setting things down goes wherever one can reach, as before.
- **Whoever works on a block turns to the block**, not to the pointer, which for a moment lies on open floor beside their feet once the block is gone.
- **Nobody is pushed back by what they dig**, nor by what is too hard. In a passage a tile broad the figure is drawn at least seven and a half pixels off the rock beside it (`Scene.Player.Room.cs`), and has strokes of its own for the little room there is (`FigurePose.Peck`).
- **The player gives no light** (`LightKind.Carried` is gone from them). The dark is dark; they themselves are never drawn darker than `WorldRenderer.LeastOfPlayer`, so that one always sees where one is. A torch in the hand that gives light is ready and stays off until the owner says so.
- **The first cave is grown** (`Gen/StartRoom.cs`): some lobes round the world's middle, three ways out, five to seven roots along its walls, six to eight loose stones round a pillar of stone, a lump of earth, torches at the walls. No fence, no pen, nobody in it. Each way out is carved as far as anything of the cave's own lies that way, so none ends in rock.
- **The wind over a meadow** is wander without swell: each gust was one long swell that rose and fell, as a wave does, and it was four times as loud as the sea. It is a tape of seven seconds now, three laid over each other, at about the sea's own loudness.

## Consequences

- `TunnelTests` digs 576 tunnels, every way, walking all the while: nobody turns aside, no hole in a wall. `CraftingTests`, `SavingTests` and `FirstPlayableTests` ask the plan where the roots and stones of the first cave are (`Beginning`), and never count on a place.
- `GenTests.EveryWorldBeginsInACaveOfItsOwn`: 600 worlds, every root, stone and way out walked to.
- A test that wants to be pushed or lit no longer is.
