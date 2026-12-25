# 0154: The tavern's great things carved anew, and the cloak

Status: accepted. The hearth, the stalls, the tubs, the brewhouse and the court were shown to the owner before they went in ("This is amazing!"); the fire outside, the mole and the cloak are made once more after his words. Date: 25 December 2026. Amends 0140 and 0149.

## Context

The owner, at 01:28: "fireplace inside - large mole next to it, fire outside, and roof of stand can all be improved! Think 3d-like, top down, amazing pixel art! Large beer keg in the brewery room maybe some small bubbling or particle animation? Jacuzzis can look a tad better. Try better/different cobble stone tiles at entrance!" At 09:15, of what he was shown: "Then last thing is improve bonfire a last time (looks like 2 fires) and sleeping mole - looks a bit weird that cloth floating around it! Lastly the look of the cloak you win when equipped! Dash animation is amazing though!"

## Decision

**A sculptor for things** as there is one for people (`tools/mockups/carve.py`, its core `carve.c`): rounds, blocks, rings and turned shapes in groups that melt into each other, seen from the game's angle, lit by the game's sun and by any fire set among them, with their shade and what of them shines. What is made of it is in `tavern_looks.py`: the hearth of field stones with a mantel of one trunk; the mole; the fire outside and what one sits on round it; the stalls and their striped roofs; the tubs, with water, foam and a candle; the kettle and the vat, in which the wort bubbles.

**The fire outside is one fire**: one root, behind logs that lie across each other, and one body from there to its tips. Under the logs the bed only glows. The blanket on the log behind it is blue, so that nobody takes it for a flame.

**The mole's quilt lies on him** everywhere: over his back, over the back of his head and down both his sides on to the cushion, its hem close about his head. (Its hem was a ring of its own, a little larger than he is, and hung in the air.) The bubble at his nose is full, not a ring.

**The court before the door is of river stones** (`cobbles.py`, `river`), the first of the three that were shown and the one in the film; the owner did not say another. `COURT=fans` or `COURT=flags` before `export_tavern.py` lays one of the others.

**The cloak of ravens** (`explorer.py`'s `ravens`) is long, of a raven's own feathers, black that is blue where the light falls on it: long ones down to the floor that end apart, like a tail; a mantle of great ones over both shoulders; a collar that stands; open before, so that whatever else is worn is seen in it; and a brooch of gold with a cold stone. Few and large feathers, each dark at its root and light along its end: many small ones read as noise. It sways as they walk. In the bag it is the same cloak (`export_wares.py`). The dash is as it was.

## Consequences

Many of the place's tiles are others than they were: generation 161, and a world begun with 160 is refused as every other generation is. The three courts are one plan with other stones, so a change of mind costs an export and new hashes.
