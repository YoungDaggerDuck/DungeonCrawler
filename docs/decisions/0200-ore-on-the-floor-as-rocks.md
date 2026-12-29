# 0200: Ore on the floor, as rocks

Status: proposed (29 December 2026; made at the owner's word: "Ore nubbins on the ground are good but can be better! See other rocks on the ground and boulders at the beach! Catch a nice 3d look and exciting to find them!"). Amends how the lumps of 0187 look.

## Context

A lump of ore was a few rounds of metal run together among splinters of rock. The rounds were eggs and the splinters a nest: neither had a top and a front, and beside a boulder on the beach they lay flat.

## Decision

Every piece of a lump is **a boulder as the beach has them** (0164), which are the owner's own kind of rock (`look_rock.py`): a broad top in the light, a pale ridge where it turns over, a dark front, cut by planes. **So is the metal**: copper in boulders of its own, tin in blocks grown through each other, with a streak of light across their tops. All of it is carved as one thing (`tools/mockups/orerocks.py`), with a dark seam where metal comes out of rock; what is set in the front of a rock is rounded below too, so that rock is seen under it. Round its foot pieces of the floor itself have been broken loose and pushed up, and the floor has a few splits.

**In every land the rock is the land's own**: moss on its tops, a stand of columns in basalt, each in the tones of its boulders and not of its walls.

Four designs of the small ones, six of those a tile large, four of the great, in five lands (`OreDrawings.g.cs`, `export_ores.py ores`).

Tried and dropped: each side of a stone in one flat tone (the front lost its dark); tin in the pale tones it has in a wall (in a torch's light they were blocks of lime); a dotted line where a ridge meets a top (ridge and top are on one scale of tones now).

## Consequences

- Where lumps lie, what they give and how hard they are is unchanged.
- The next ores (coal, iron, gems; milestone 27) come up through the floor the same way: a piece is a line of the script.
