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
| all three | one digs a quarter faster, and ore comes in larger handfuls | the first blow of a fight glances off |

A lamp or a candle at the brow is light one does not have to hold: it reaches three tiles further than the explorer's own.

**In the bag** a piece is shown as it is worn, alone and from the front: its picture is made from the same sculpture, once the owner has chosen.

**Weapons** are drawn in the owner's own hand (`metalarms.py`, written out by `export_arms.py`), and each kind is a way to fight (`Blows.cs`; numbers proposed, copper and bronze):

| | harm | seconds | what it does |
|---|---|---|---|
| sword | 25, 32 | 0.55 | sweeps all before it (a stone one: 20 in 0.6) |
| dagger | 13, 17 | 0.28 | close; twice as deep in the back of a creature that looks away |
| spear | 22, 28 | 0.62 | two tiles out, through all who stand in line; a wall ends it |
| hammer | 38, 48 | 0.95 | lifted first, then down; whoever it meets forgets the attack they were making ready (the owner, 27 December: "I do agree that some weapons can cancel attack buffers … maybe give to some melee weapons") |
| axe | 29, 37 | 0.6 | fells a tree in two strokes, of bronze in one; digs nothing |
| bow | 14, 19 | 0.34 | farther and harder than the wooden one (9) |

**How each is struck is a word of its blow** (`BlowStroke`): a sweep, a chop (a pick, an axe), a slam (lifted for as long as it takes to land), a stab and a thrust, which go to where one aims, sixteen ways. The client shows each from that word alone (`Scene.Player.Strokes.cs`). A spear and a dagger in use are seen from their side; an axe is turned about, so that it strikes with its edge; a hammer and an axe go over the head as a pick does, their narrow side to us (`chop.py`). No swoosh; dust flies where a hammer comes down.

**What a whole set gives** is a line of `WornSets`: the miner's a quarter faster digging and one piece more from every block and lump of ore; the guard's the first blow of a fight, which glances off whoever nothing has struck for six seconds (`Player.Sore`, which was there).

## Consequences

- Once he has chosen, the pieces not taken go out of the script, the layers and the items.
- A piece that hangs where the pack does (the cape) says so: `FigureWear`'s `packs: false`.
