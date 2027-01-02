# 0237 The small places made plain, the leaf wand, and who is struck shows it

- Status: accepted (the owner's second look at milestone 29, 30 December 2026, point by point; the list with his words is in `docs/work/m29-small-places/second-look.md`)
- Date: 30 December 2026
- Amends: 0214 and 0232 (the mine), 0220 (the spring), 0222 (the caps), 0224 (the geode), 0230 (islands), 0231 (the mother lode), 0233 (bees and poppies), 0234 (the bell), 0236 (useful things)

## Context

Each small place had a trick of its own. Seen in the game, some were a delight and some asked for something where there was nothing to ask. The owner: "No need for interactions here - just a nice place to find", "you just walk in and it heals", "none of those bouncy shrooms please!".

## Decision

- **The geode** is found and looked at. Its great crystal, its tune and its ringing are gone. **A hot spring** heals whoever stands in it, and that is all: clear, shallow, bubbles; nothing is thrown in. **The caps that throw one** and their hollow are gone (a land of mushrooms is kept in `docs/ideas.md`). **Bees** are won by force; no smoke, no flowers.
  **The mother lode's roof** stays up. **No stones that sink** and no caps lead to a chest on an island: one comes over with what one brings (the bridge that rolls out, a draught, the hook). **The great bell** is out; its record is kept. **Fire poppies** hurt more. **The old mine's beams** each run from rock to rock, the way its tunnel runs.
- **The blowpipe** and its darts are out.
- **The leaf wand** takes the spark stick's place as the first wand there is: one leaf at a time, slow, for a new player. A leaf clings; one that is hit again while a leaf clings to it is burst about by both. Its cast is one clean movement of the arm and the wand (`Scene.Player.Strokes.cs`), and few leaves at the wand's end.
- **Whoever is struck shows it**: a hint of white, then of red, for everybody, the player too (`Fighting.FlashFor`, `Scene.Struck`). A little, not a strobe.
- **Ordinary swords** have the look the owner picked of five (E) in the bag; daggers and spears are of the same make.

## Consequences

- Generation is version 312. What a removed trick needed in the simulation is gone with it, saves included.
- A place without a trick must be worth finding for how it looks: light and what lies there, before anything else.
