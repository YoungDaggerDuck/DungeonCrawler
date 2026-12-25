# 0154: The tavern's great things carved anew, and the cloak

Status: accepted. The hearth, the stalls, the tubs, the brewhouse and the court were shown to the owner before they went in ("This is amazing!"); the mole is made once more after his words; the fire outside and the cloak were too, and are back as they were, but for what is seen under the cloak. Date: 25 December 2026. Amends 0140 and 0149.

## Context

The owner, at 01:28: "fireplace inside - large mole next to it, fire outside, and roof of stand can all be improved! Think 3d-like, top down, amazing pixel art! Large beer keg in the brewery room maybe some small bubbling or particle animation? Jacuzzis can look a tad better. Try better/different cobble stone tiles at entrance!" At 09:15, of what he was shown: "Then last thing is improve bonfire a last time (looks like 2 fires) and sleeping mole - looks a bit weird that cloth floating around it! Lastly the look of the cloak you win when equipped! Dash animation is amazing though!"

## Decision

**A sculptor for things** as there is one for people (`tools/mockups/carve.py`, its core `carve.c`): rounds, blocks, rings and turned shapes in groups that melt into each other, seen from the game's angle, lit by the game's sun and by any fire set among them, with their shade and what of them shines. What is made of it is in `tavern_looks.py`: the hearth of field stones with a mantel of one trunk; the mole; the fire outside and what one sits on round it; the stalls and their striped roofs; the tubs, with water, foam and a candle; the kettle and the vat, in which the wort bubbles.

**The fire outside** is the one the owner was shown at 03:05: logs that lean together, a great flame behind them and small ones that lick about them before. One with a single root behind crossed logs was made after his words at 09:15 and shown; at 10:25 he said "the old one was better too!", so the old one it is. Beside it he was shown the same fire with its two flames grown together, over the place where the logs meet; that one is not in the game unless he says so (`FIRE=one` before `export_tavern.py` writes it).

**The mole's quilt lies on him** everywhere: over his back, over the back of his head and down both his sides on to the cushion, its hem close about his head. (Its hem was a ring of its own, a little larger than he is, and hung in the air.) The bubble at his nose is full, not a ring.

**The court before the door is of river stones** (`cobbles.py`, `river`), the first of the three that were shown and the one in the film; the owner did not say another. `COURT=fans` or `COURT=flags` before `export_tavern.py` lays one of the others.

**The donkey and its stall** (`stable.py`; the owner at 11:03: "make that a little nicer looking and a tad smaller", "better shading/3d effect", and at 11:10 "No roof on donkey shed please. just to keep it a bit simple!"): it is two thirds as long as it was, turned a little towards us so that both its ears are seen, and carved like the rest. It eats, looks up, lays an ear back, shuts its eyes and swings its tail; between eating and looking up it bows its head in three pictures. Its stall is open to the sky: a low wall of boards behind, a rail at each side, trodden earth with straw on it, a rack of hay, bales, a pail of carrots, a jar that is lit of an evening, and a bed of straw for Nils, who sleeps there and had none.

**The cloak of ravens** is the one of decision 0149: heavy and violet, three rows of feathers over the shoulders like tiles on a roof, open before the chest, a raven's skull on one shoulder. A long one of black feathers with a collar that stands was made and shown; "goes a little too high up on the ears! think maybe the before was better". What was wrong with the first was what stuck out of it. **Under a cloak nothing they carry is seen, and no scarf** (his words at 10:29: "we dont show bedroom or backpack when cloak is worn! Same with scarf"): each body is written out once more without pack, bedroll and scarf (`under` in `export_figure.py`), and `FigureParts` lays that one whenever something hangs over the back. The dash is as it was.

## Consequences

Many of the place's tiles are others than they were: generation 161, and 162 with the stall; a world begun with an earlier one is refused as every other generation is. The three courts are one plan with other stones, so a change of mind costs an export and new hashes.
