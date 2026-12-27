# 0169: Chests that open, finds that are struck, and grottos

Status: accepted (the owner's asking); how thickly grottos lie, what a chest costs and every number is his to judge by feel. Date: 27 December 2026. Amends 0168 (how finds are taken, where chests stand, the crabs) and 0129 (the camp's chest). Adds to 0045 (a pass), 0051 (what generation may cost) and 0029 (the bag).

## Context

The owner, of the finds as 0168 built them (27 December 2026): "Love it but: chests should open like chests - like in terraria etc. ensure good ui. Other misc things should drop their items once mined - not e clicked. Clams still e. But ultra rare! Chests ideally not under water? Maybe in those grottos, places where it makes sense etc." Then: "Bottle also e! And crabs shouldn't dig themselves in"; "Can clams also look like they are a bit more under water? And for the c on the ground - play should always walk "on top" of the x - although can still be behind flag!"

## Decision

**A chest is a thing one looks into** (`Sim/Chests/`). E at it or a click on it: its lid goes up and its window opens over the bag's, three rows of ten. Its slots are the bag's own, numbered on from them (`Bag.Chest.cs`: 49 to 78), so every click, half stack, split, drag and gamepad press works there as it does in the bag, and all of it is orders. Shift and a click sends a stack across; four buttons take
everything, put everything, put only what is of a kind with what lies there, and sort; R takes everything. E, Escape or walking off shuts it. What lies in one is kept beside the world by its tile, saved (`chests` in `world.json`) and hashed; whatever takes a chest away, what is in it falls out.

**The camera does not move for it** (the owner, on seeing it slide the world to the right: "opening a chest shouldn't shift camera to the right like this"). The chest's window is at the head of the screen, the bag's at the foot, with the player and the chest itself between them in plain sight (`Layout.Chest.cs`); a click between the two is the world's, as ever. On a low window the two come nearer, a scale smaller if need be, and never over the player.

**One nobody has opened is told from one that is empty.** It has a state of its own (`Tiles.Sealed`), a glint, and, as its lid goes up for the first and slowest time, gold light over it for as long as what it was found with is in it. Each thing drops into its slot in turn. Emptied, it is a chest: taken up with a pick, set down at home. A workbench makes one of twelve wood.

**What lies on the shore is struck to pieces**: a cask, a net, driftwood, an old boat, an anchor, a great shell. When it gives, what is in it is thrown out toward whoever struck it. A cross is dug at, four strokes, each a spade's depth, until the captain's chest stands free. By hand, with E or a click, go only a letter in a bottle, a clam that stands open, and a chest.

**No chest lies in the sea.** A chest stands on the sand, under a cross, or in a **grotto** (`Gen/Grottos.cs`): a small round room of sand in the rock behind a beach, closed about by the coast's own rock, a way two tiles broad winding down to the sand; part of its roof fallen in, so that the day falls on a pool or on dry sand with casks about; the chest at its back wall. One in six has its way blocked by fallen rock: a
pocket in the rock at the back of a beach, and a pick opens it. An island has eleven or twelve; `/go grotto`. Generation 205.

**A grotto is looked for ahead of time** (`GrottoLook`). To find where one fits means asking hundreds of tiles what they would be, up to 40 ms at once. So a square of the shore is looked at a little a tick, while the player is still far from it, and only if a chunk asks first is it done at once; both ways find the same one.

**Clams are as rare as treasure**, and lie under the water as a sunk thing does (`TileKind.Sunk`): waves pass over them. **The cross lies flat**: one walks over it, and only its flag stands. **Crabs run**, sideways and round what is in their way, and never dig themselves in.

## Consequences

- Any chest there will be (a mine's, a temple's) is a tile that `Stores`, with a `Hoard` if it is to hold something when it is found.
- The hidden beach's and the oasis's chests are such chests now.
- Not there: a chest that is locked; names for chests; shelves and barrels that store.
