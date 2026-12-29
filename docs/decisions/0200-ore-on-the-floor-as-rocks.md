# 0200: Ore on the floor, as rocks

Status: accepted (the owner, 29 December 2026, of the second round: "This is really good!"; made at the owner's word: "Ore nubbins on the ground are good but can be better! See other rocks on the ground and boulders at the beach! Catch a nice 3d look and exciting to find them!"; and of the first of these: "I like it but maybe both nubbins and crystals are a bit over the top? Can we tune down a little? Still really focus on look, nudged in, semi 3d.. but we can do so much better! And a tad smaller?", "Colors are maybe fine.. mostly how they look, size, etc."). Amends how the lumps of 0187 look.

## Context

A lump of ore was a few rounds of metal run together among splinters of rock. The rounds were eggs and the splinters a nest: neither had a top and a front, and beside a boulder on the beach they lay flat.

## Decision

A lump is **a low cluster of three to five stones that lean on each other, some of them metal**, never higher than two thirds of its breadth, its foot in the floor, plates of the floor pushed up here and there round it. **Every stone is a boulder as the beach has them** (0164): a broad top in the light, a pale ridge where it turns over, dark sides. **So is the metal**: copper in stones of its own, tin in blocks. In every land the rock is the land's own: moss on its tops, a stand of columns in basalt.

**They are cut by a few planes and looked at exactly** (`tools/mockups/orerocks.py`), a pixel at a time: each side is one flat tone and each edge a line, with worn places on a top, a crack that runs in from its edge, pits in copper, a streak across tin. At this size a stone carved round (`solid.py`) and drawn small is a blur.

Four designs of the small ones, six of those a tile large, four of the great, in five lands (`OreDrawings.g.cs`, `export_ores.py ores`).

Tried and dropped: great stones carved round with copper standing up between them (too much, too tall); a ring of slabs all round the foot (bubbles); tin in the pale tones it has in a wall (in a torch's light, blocks of lime); one great column with copper on it (an egg in a cup).

## Consequences

- Where lumps lie, what they give and how hard they are is unchanged.
- The next ores (coal, iron, gems; milestone 27) come up through the floor the same way: a new ore is a row of tones and, if it grows another way, a form of `Rock`.
