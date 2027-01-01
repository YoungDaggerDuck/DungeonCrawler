# 0268: Spiders, each from a place of its own

- **Status:** accepted
- **Date:** 1 January 2027
- **Adds to:** 0171 (how each bears itself), 0247 (what binds), 0263 (several moves), 0265 (habits), 0266 (clouds)

## Context

The owner, 31 December 2026: "add different types of spiders please"; of those drawn, "For spiders: also see terraria for inspi, but generally like: weaver, petal, skater, cave"; after two more rounds, 1 January: "Skater and weaver fine now!". What each does had stood on its card, and he had said yes to the cards: one that comes down on a thread in front of one's nose, one that spins while she fights and pulls one in, one that runs over water and carries its air on its back, one that sits in a flower and has its colour.

## Decision

Four kinds, the last in four coats. All of them run, stop dead, and run (`CreatureKind.Scuttles`).

- **Cave spider**, in every cave. It hangs up under the roof, where nobody gets at it (`Hangs`); all there is to see is its thread and a small shade on the ground. Somebody comes near, and it is down before them in less than half a second. Badly hurt it goes up again (`Climbs`, `States/Climb.cs`), and its thread is seen for the better part of a second before it comes down somewhere else.
- **White weaver**, in the halls of marble and by the ember trees, now and then far out in the moss. She throws a thread (`ShotKind.Hauls`): whoever it gets is drawn up to her (`Player.Drawn.cs`), and then she bites, with poison in it. Between that she lays a web where she stood, in which one is slow (`CloudKinds`, "web"). It stays thirteen seconds and harms nobody.
- **Skater**, on ponds and in the shallows of the sea (`Skims`, `States/Skim.cs`). It goes round one out on the water and comes across in one long slide; on land too, if one draws it there.
- **Petal spider**: a flower among the flowers, gold and white in the meadow, violet in the forest, rose in the grove. It opens when somebody is beside it, and sits down as a flower again once it has lost them (`Forgets`).

**One that lies in wait sees farther once it is up** (`CreatureKind.Hunts`, five and a half tiles if its line says nothing else). Until now whoever had woken a stoneback, a pot or a pile had only to take three steps back and it no longer saw them, though it stood before them: it came up, but never meant to strike, and lay down again. Nothing was harder for it in the numbers, but nobody gets rid of one for nothing now.

**What they leave:**

| From | What | What it does |
| --- | --- | --- |
| Cave spider, skater, petal spider | silk | two make a ball of silk, thrown, which ties somebody up for two and a half seconds; eight and a wood a bowstring, worn: bows are ready a sixth sooner |
| White weaver | fine silk | four and two of the plain make a weaver's gloves, worn: wands cost a quarter less Glow. (Robes later.) |
| Skater, one in nine | its bubble, worn | one's head is in its air: one wades through still water that is over one's head, and no bad air gets in. Not through the sea |
| Petal spider, one in two | a bloom | |

The sums under the glass have a line for each of the new things (`GearSums`).

## Consequences

- Measured against a stone sword and no armour, in hearts (somebody careful, somebody careless): cave spider 0.7 and 0.7, two 1.5 and 1.7; weaver 7.0 and 7.4; skater 0.6 and 1.2, two 0.8 and 2.4; petal spider 0.4, two 1.0. So a weaver is for whoever has bronze on.
- Somebody under water is drawn up to the chest in it with the bubble about their head (`Scene.Player.cs`, `Player.Under`).
- The pictures: `tools/mockups/foes/webfolk.py`, its poses `poses_more.py`; `Art/WebArt.cs` webs, threads, the bubble and wet ground. Tests: `SpiderTests`, `SpiderFilmTests` (scenes 49 to 54).
- A test that measures one that lies in wait says `Wakes` of its `BeastFighter`, or nobody ever goes near it.
