# 0158: The green book: eight flowers that are each won in a way of their own

Status: accepted; the looks, the words and the numbers are proposed, the owner's to judge. Date: 25 December 2026. Adds to 0156.

## Context

The owner, 25 December 2026, 11:03: "Quest lines with some of the NPCs (e.g., fishing, finding flowers for herbologist, etc. that also rewards exploring)"; 11:32: "Some simple, some hard, some requiring combat, some requiring exploration"; 13:18: "Longer quest lines with rewards along the way!" And from before (23 December): "I also want the player to have to interact instead of things happening by themselves."

## Decision

**Twelve errands for Agnete** (`ErrandLines.Agnete.cs`): eight flowers, one at a time, and between them what a book like that takes: a cure for Frode, ink, a letter that is sixty years late, a horn to listen with. Each gives something; every flower gives itself, in a pot, to set down at home.

**A flower is there only while an errand asks for it** (`Sim/Herbal`). It is no tile, so nothing digs it up by mistake and no world has to be made anew for it: it is given a place where the errand leads to once the world there is made, from what is really there, and the same world gives the same place. What decides anything of it is saved (`HerbalJson`) and hashed.

**Each is won by a trick of its own, and by nothing else:**

| Flower | Where | How |
|---|---|---|
| Shybell | the meadow | it shuts when anybody walks near; stand still |
| Nightlamp | the dark pond | it opens where nothing burns: take the torches away, and have none in hand |
| Emberwort | a warren | hold a torch to it; it takes nine seconds to open, and three ember slimes come to warm themselves |
| Skypad | a skywell | out on the water: a line reaches it, and even the old rod does |
| Queen's petal | a glade | the queen of the petal slimes wears it: she sheds small ones as she is struck |
| Crab-thrift | the hidden beach | a crab carries it, and runs from whoever comes from its left or right; come from the front |
| Echo lily | the old forest | four of them sing three, four and five notes; touch them in the same order |
| Rockheart | in the rock | it beats, the louder the nearer; dig where it is loudest |

Nothing of it needs the sound on: the lilies' song is shown as dots in their colours, and the horn that Agnete lends for the last one shows from which side the beat comes.

**The book lies with the map**, a page of eight leaves behind the fish (`BookView.Flowers.cs`): found, a flower lies there pressed and large; not found, it is a shape in faint ink with a line of what is known of it.

**What she brews she writes down**: a recipe may be one that somebody has to teach (`RecipeKind.Learnt`: whose line, and after which errand). It is in the crafting window from the first, dim, and says who knows how; so the window itself says that there is somebody to go to. Once the book is full Agnete sells her brews and flowers in pots (`Tavern.Deals`), and all eight stand in a vase on her table.

**What an errand has put somewhere** (`Lead.Thing`, `Errands.Lies.cs`): a thing may lie at a place an errand leads to: in the open, far in; at the edge of water; or buried under a mark, to be dug for in four strokes. The tile is chosen once and kept. Whoever loses what they found finds it there again, and what was only lent is lent once more by whoever lent it: no line can be stuck for a thing thrown away.

**The queen** is one of her own kind nearly twice as broad (`SlimeArt.Queen.cs`), and the only creature wider than a tile that is no boss: no spawn table may name her, she comes only when the errand asks.

## Consequences

`Items` and `Tiles` have the eight in pots at the end of their tables. Who is in a tub at the tavern can be talked to: somebody with something to ask may be sitting in one. A flower added needs its line in `Flowers.cs`, its trick in `Sim/Herbal`, where it grows in `Herbal.Settles.cs`, and its drawings in `tools/mockups/greenbook.py` and `herbals.py` (written out by `export_herbals.py`).
