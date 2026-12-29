# 0196: Gear of copper and of bronze

Status: proposed (29 December 2026; drawn three ways each, the owner chooses). Adds to 0034, 0136, 0138 and 0177.

## Context

The plan gives the first two metals a set each: "Miner's, of copper. Guard's, of bronze." Three pieces, and something for whoever wears all three. As all that is worn since 0136, a piece has three materials and one thing to look at.

## Decision

**They are the explorer's layers**: a shape in `tools/mockups/metalgear.py`, which adds itself to the explorer's lists as `export_figure.py` runs; what an item puts on whoever wears it is a line of `Art/FigureWears.cs`. Hair lies under all of these in a form of its own (`helmet`).

| | copper, the Miner's | bronze, the Guard's |
|---|---|---|
| A | the lamp: a cap with a lamp at the brow, a leather jacket with copper on its shoulders | the crest: a helmet with a brush of red, a breastplate over blue, a short red cape |
| B | the candle: Knud's kind of hat, a quilted jacket | the owl: a helmet like an owl's head, scales like feathers |
| C | the mole: a cap like a mole's head, a smith's apron | the night watch: a broad hat with a feather, a long green coat |
| armour | 3, 5, 3 | 5, 7, 5 |
| all three | one digs a quarter faster, and ore comes in larger handfuls | whoever strikes its wearer is thrown back |

A lamp or a candle at the brow is light one does not have to hold: it reaches three tiles further than the explorer's own.

**In the bag** a piece is shown as it is worn, alone and from the front: its picture is made from the same sculpture, once the owner has chosen.

**Weapons** are drawn in the owner's own hand (`metalarms.py`), and each kind is a way to fight: a sword sweeps all before it; a dagger is quick and close, and twice as deep from behind; a spear reaches far, through two at a time; a hammer is slow, and puts a creature off its attack (the owner, 27 December: "I do agree that some weapons can cancel attack buffers … maybe give to some melee weapons"); an axe fells a tree twice as fast; a bow shoots harder than the wooden one.

## Consequences

- Once he has chosen, the pieces not taken go out of the script, the layers and the items.
- A piece that hangs where the pack does (the cape) says so: `FigureWear`'s `packs: false`.
