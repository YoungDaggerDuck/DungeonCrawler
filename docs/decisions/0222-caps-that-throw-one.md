# 0222 · Caps that throw one

Status: in the game; the owner has not seen it yet
Date: 30 December 2026

## Context

The owner on the glowcap hollow as it was (30 December): "Big mushroom looks really bad! Can be improved drastically! Make all over… 3d much better." It was also a place where one pressed E once and left.

## Decision

- **The great glowcap is painted pixel by pixel** (`tools/mockups/caps.py`), five and a half tiles broad and as tall: a rolled rim, raised spots, gills under it, a skirt round its stalk, threads that hang from its edge, small ones at its foot; two of them, lit and with their dust shaken out. The older, taller glowcaps by it are of the same hand.
- **Bounce caps** (`bounce-cap`; coral, not blue: what does something is of another colour than what only shines) throw whoever steps on one (`Sites.Bounce.cs`, `Player.Toss.cs`):
  - the way they were going, 3.4 tiles; over a hole or water, up to 6.6, to the first ground beyond it; through no wall; standing still, up and down.
  - onto another cap, if there is one about that way within 5.4 tiles. Each in a row sounds a note higher; the sixth wakes the great one.
  - on top of a great glowcap within 5.2 tiles that way. All its dust comes down, and what is in the nest up there is theirs: the first time the speckled egg. One stands up there until one walks. The nest is filled again with the cap's new dust, a day later (`GrowthRule.Afresh`).
  - Nothing hits anybody in the air. Being thrown is a `Going`, as being pulled by the magpie's hook is: saved and hashed.
- **One can be dug up and set down at home**, or by any water one wants to be over.
- Light goes out from the great one to all that grow round it, along threads under the floor, a beat at a time, and back from any that throws somebody (`Scene.Bounce.cs`, the client's alone).

## Consequences

- Whatever moves the player through the air is a `GoingKind` with a height (`Player.High`), and the scene lifts them by it (`LiftPlayer`); their shadow stays on the ground.
- A picture of a great glowcap goes by its tile's state (whether the nest is full), so `ObjectArt.ByState` names it.
- **A small place that finds no room near home is looked for again**, grown another way each time and up to 12 tiles nearer to its neighbours (`Landmarks.Nearer`): with more kinds of them, one world in forty lacked one.
