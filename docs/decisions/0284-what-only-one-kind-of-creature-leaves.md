# 0284: What only one kind of creature leaves

- **Status:** accepted; how seldom and how strong are first numbers, the owner's to judge by feel
- **Date:** 2 January 2027
- **Adds to:** 0236, 0254, 0265, 0282 and 0283
- **Amends:** 0162 (one wades a little slower), 0199 (who is seen through a tree, north of the middle of the world)

## Context

The owner, 2 January 2027, 01:09: "Of course most should be drops from enemies, chests, foliage, etc."; "this shouldn't take away that most are earned like in terraria for example"; 00:55: "Enemies maybe also drop some biome gear etc that is rare or strong!"; 00:59: "Remember existing enemies". Until now what
most creatures left was coins, a stuff to make things of, and for a few great ones a treasure (0254). Of the sheets 380 and 382 to 388 thirty-three things are some creature's that the game already has, and want nothing new: no station, no spell, no friend that fights, no slot.

## Decision

- **Who leaves what is a table of its own** (`Content/Rares.cs`): a thing, one in how many, and whose it is, one creature or a family of them. A creature's own line stays as it is. One of a family counts for all of it: a pot is a pot.
- **Seldom, and certain in the end**: one in eight to one in sixty, by how many of them one meets; once it has been in vain twice as often as its line says, the next has it. How often it was in vain is the world's (`Spoils.Seldomly`, saved and hashed). Each can be had again and again: a second one is for a chest at home, or for a trader.
- **What is as strong as the far lands comes only far from home** (`Rare.Beyond`, 400 tiles): a wraith by the front door has nothing of the kind, and is not counted.
- **Thirty-three things** (`Items.Rares.cs`, `Blows.Rares.cs`, `Shots.Rares.cs`), each with something nobody makes:
  - round home: slime soles, a moss back, an oreback's tooth, a rattle club, old wraps, a grey veil, a nightcap, a crooked bow, a brute's maul, a witch's brew, a runt's sack, a powder pick, a goblin oar, raven darts, a captain's foil, a fang dagger, a glued vase, a big jar, a gravedigger's spade;
  - far from home: icicles, an ice hatchet and a shroud of rime (Whitefell); an eel spear and a mist cloak (Reedmere); a weaver's needle (the Underglow); a mantle of embers (the isle of fire); a bone crossbow, a burial mask and a stone skin (the isle of ruins); a boarding axe and petal knives (the palm isle); an anchor on a chain and a hare's
    scarf (the quiet isles).
- **What one does is a line wherever it can be.** New words: of a blow `Venom`, `Floors`, `Cleaves`; of a shot `OneOf`, `Most`, `Arcs`, `PushHome`, `Chained`; of a thing `Strays`, `BurstsEvery`, `Spade`, `Medicine`. The rest are tricks, asked where it matters: who is stone, mist or not seen in `Player.Rares.cs`, what goes on by itself and has to wait in
  `Trinkets.Rares.cs` (`TrinketWaits`: one record, saved and hashed).
- **Who is seen from how far is one question** (`Player.SeenFrom`, asked in `Company.Fights.cs`): a veil, a jar, a cap of leaves; and the dead take whoever wears a burial mask for one of theirs (`TheDead`).
- **One wades a little slower** (`Player.WadePace`, 0.84): the owner's word of 31 December ("a little slow is fine"). Slime soles take that away.
- **Whoever is knocked over lies on their back** (`Fighting.Floored`): the goblins, who have pictures of it; everybody else has stars over their head.
- **In the hand, whatever comes down over the head up or down the screen is seen shortened** (`ToolArt.Foreshortened`): until now a bog club, a stumper's branch and a frying pan had nothing in the hand there.

## Consequences

- It is worth fighting a creature one has fought forty times.
- Filming them showed that **in the northern half of the world nobody was seen through a tree they stood behind**: a base line of 0 was taken for "none said", and north of the middle every place lies under 0. Mended here, with a test; what rides on a head and what lies on shoulders had the same slip.
- Left out until the owner has said yes to what they need: everything that is a spell, a friend that fights, a pet, an instrument or a thing to ride; what makes somebody fall asleep, blind or frozen.
- What is worn of these is not seen on the explorer yet, but for what it does. A mask, a cap, a scarf and three cloaks want looks of their own: for the owner first.
