# 0266: Living plants, clouds, and what comes of standing still

- **Status:** accepted
- **Date:** 1 January 2027
- **Adds to:** 0256 (what a blow may leave in one), 0265 (habits), 0236 (useful things), 0211 (accessories)

## Context

The owner, 31 December 2026: "some different "living" plants - think cactus from terraria"; of what was drawn, "I love cactus, snapper, stooling, rootling, stumper, pitcher! Iterate just a tad more to fine tune!"; and then, one by one, what each is to do: "cactus stand still - shoots thorns! / snapper has a "long" vine and can reach up to 2-3 tiles (root stays) head tries to reach and attack / rootling fine - panick and flee if you get close! Drop some nice rare rootling item / stumper turns alive when getting close! Attacks you with root attack / pitcher stands still shooting poison orbs at you! Applying poison! … Stoolies are fine as they walk in that line! Getting too close and they release shroom spores slowing you and damaging you!"

## Decision

Six of them, in fourteen coats, each just that.

- **Cactus** (tall, a barrel, pads): in the sand under the sky. It is a cactus until somebody is within five tiles or so, trembles, and lets go of three thorns at once. It never moves (`CreatureKind.Rooted`).
- **Snapper**: its root stays where it came (`Mob.Root`, `CreatureKind.Tether`), its head goes up to 2.9 tiles from it on its vine and bites; only the head can be struck. With nobody near it draws in again.
- **Stoolies**: an old one, two or three small ones and one that glows, one behind the other (`CreatureKind.Files`, `States/Line.cs`). Come too near and one after another they let go of their spores, seen swelling for a second before.
- **Rootling** (turnip, carrot, beet): leaves in the grass. Trodden near it bawls, pulls itself up, runs, and digs itself in again somewhere else.
- **Stumper** (oak, birch, burnt): a stump until somebody is beside it. It strikes the ground, and roots come up one behind the other toward them (`BlowKind.Drives`).
- **Pitcher**: fills for a second, and spits an orb that bursts into a pool.

**A cloud** is what is in the air or on the ground for a while and does something to whoever is in it: a line of `CloudKinds`, begun by `Clouds.Begins`, by a blow that `Clouds` or a shot that does. Clouds are hashed and not saved, as shots are not.

**What they leave** is each of some use from the first:

| From | What | What it does |
| --- | --- | --- |
| Cactus | needles | for any bow, three at once |
| Cactus, one in 22 | its flower, worn | ten more armour while one stands still |
| Snapper, one in four | its jaws | laid down, they bite and hold whatever treads on them, and open again by themselves |
| Rootling | itself | two hearts raw, six and more off a fire |
| Rootling, one in 14 | a cap of leaves, worn | nothing sees one who stands quite still |
| Stumper, one in twelve | its branch | a heavy blow, and roots come up where it lands |
| Pitcher | sour sap | thrown, a pool that burns whatever wades in it |

Standing still (`Player.StillFor`) is a thing of its own now that two things worn go by; it is saved.

## Consequences

- Who comes, counted in three worlds in each land: 15 to 22 in a hundred are plants; slimes and beetles are 26 to 32.
- A spawn line may have somebody who comes last (`SpawnRule.Last`), behind those it comes with.
- Two habits for whoever comes later: `Rooted` and `Tether` (what grows, and what hangs on something), and `Files`.
- The numbers of pictures are no longer in the hash of fires, clouds and feats: a world opened again had others, and nothing goes by them.
- Drawn by `tools/mockups/foes/cactus.py`, `snapper.py`, `toadstool.py`, `rootling.py`, `stumper.py`, `pitcher.py`, their poses `poses_more.py`; `LivingPlantTests`, `PlantFilmTests`.
