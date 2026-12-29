# 0196: Armour of plain metal, and weapons of copper and bronze

Status: accepted (the owner, 29 December 2026, 10:43 and 10:58; the numbers are ours). Adds to 0034, 0136, 0138 and 0177.

## Context

The plan gave each metal a set with a theme and a power of its own, and they were drawn so, three ways each: a miner's with a lamp, a candle or a mole's head; a guard's with a crest, an owl's head or a watchman's hat. The owner: "My main consideration is why the animal heads hahah.. it's fucking great for unique armors and boss drops etc.
leather armors, etc. but metal should just be the basic baseline of armor progression! And then I want it to be more visually clear! Cover the character better, incl arms and legs etc." And of three helmets for each metal: "for the armors I generally like c the most."

## Decision

**Metal is plain, and is the baseline of all armour.** Copper, bronze, iron, steel: a helmet, a breastplate and leggings each, which cover whoever wears them from head to foot, hands and feet too, and close up as one gets on. The first two are in the game; iron and steel come with their ores.

| | helmet | under it | armour | whole |
|---|---|---|---|---|
| copper | a comb over the top, flaps over the ears | green cloth | 3, 4, 3 | 2 more |
| bronze | two horns | red cloth | 5, 7, 5 | 3 more |
| iron | horns, a bar before the nose, mail round the neck | dark cloth and mail | to come | |
| steel | closed: only the eyes are seen; a wing of steel to each side | blue cloth | to come | |

**A whole set gives a little more armour and nothing else.** What does something of its own is kept for armour that is found or won. The six sets with a head of their own, and what two of them did (a quarter faster digging and larger handfuls of ore; the first blow of a fight glances off), were in the game at commit 1fe186d; `metalgear.py` has how they look.

**How they are drawn** (`tools/mockups/plate.py`). They are the explorer's layers as everything worn is (0177), sculpted from rounds. But at this size plates of one metal run together into a lump, so a plate is a stuff of its own (`copper#chest`) and is looked at harder than cloth is (`hard`): no light runs from it into the next, it is a step lighter along its upper edge and a step
darker along its foot, and where something hangs over it there is no light on it. A few large plates, never many small: shoulders, breast, a gauntlet in one piece with the hand, a leg in one piece with the shoe; between them the cloth. Neither scarf nor pack is worn over a breastplate. In a closed helmet neither face nor hair is there, only the dark and two eyes in it. From a side the nearer horn stands up
straighter than it is, or it would look like an ear.

**In the bag** a helmet is shown as it is worn, alone (from the sculpture); a breastplate and leggings are laid out, drawn a pixel at a time straight from the front (`platebag.py`).

**Weapons** are drawn in the owner's own hand (`metalarms.py`, written out by `export_arms.py`), what a hand holds bound in the cloth of the armour of the same metal. There are six kinds (`ArmKind`), and each is a way to fight (`Blows.cs`; numbers proposed, copper and bronze):

| | harm | seconds | what it does |
|---|---|---|---|
| sword | 25, 32 | 0.55 | sweeps all before it (a stone one: 20 in 0.6) |
| dagger | 13, 17 | 0.28 | close; twice as deep in the back of a creature that looks away |
| spear | 22, 28 | 0.62 | two tiles out, through all who stand in line; a wall ends it |
| hammer | 38, 48 | 0.95 | lifted first, then down; whoever it meets forgets the attack they were making ready (the owner, 27 December: "I do agree that some weapons can cancel attack buffers … maybe give to some melee weapons") |
| axe | 29, 37 | 0.6 | fells a tree in two strokes, of bronze in one; digs nothing |
| bow | 14, 19 | 0.34 | farther and harder than the wooden one (9) |

**How each is struck is a word of its blow** (`BlowStroke`): a sweep, a chop (a pick, an axe), a slam (lifted for as long as it takes to land), a stab and a thrust, which go to where one aims, sixteen ways. The client shows each from that word alone (`Scene.Player.Strokes.cs`). A spear and a dagger in use are seen from their side; an axe is turned about, so that it strikes with its edge; a hammer and an axe go over the head as a pick does, their narrow side to us (`chop.py`). No swoosh; dust flies where a hammer comes down.

## Consequences

- A new metal is a row of tones, its cloth, a helmet (`plate.py`), and a line each in `FigureWears`, `Items.Metal`, `Recipes.Metal`, `WornSets` and `ItemArt`; then `export_figure.py`, `platebag.py --export` and `export_arms.py`.
- `FigureWear`'s `packs: false` says that nothing is carried on the back over it.
- Whoever wants something armour-like that is unique begins in `metalgear.py`, looked at as cloth is or, better, with plates.
