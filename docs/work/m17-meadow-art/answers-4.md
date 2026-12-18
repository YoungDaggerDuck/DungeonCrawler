# Answers to review 4

Review 4 (`review-4.md`, at 6e6577b): no must, 6 shoulds, 8 nits; with the lead's notes after review point 4.

| Finding | Answer | Where |
| --- | --- | --- |
| **S1** the pool's stepped outline | **Fixed.** The meadow's lobes lie in one row, so the pool is a capsule with no notch; `PoolTests` holds that every row is one stretch of water and the two middle rows run its length. The lab's pool is the game's (N6) | `Structures.cs`, `PoolTests.cs`, decision 0081 |
| **S2** the light short of warmth and contrast | **Fixed.** Rays are a warm gold; pools peak at 70; the dappled shade is a step deeper; and the open ground has standing shade (`Daylight.Dapple`), so bare lit grass is 1.84 to 1.90 (it was 1.36 to 1.47) and a whole screen 2.08 by the lab's `pool-contrast`, between the owner's 2.04 and 2.50. The margin is a tile wider and its shade deeper | `Daylight.cs`, `WorldRenderer.cs`, `ArtLibrary.cs`, decision 0085 |
| **S3** the glade's animals | **Fixed.** `SpawnRule.AtLeast`: the fox, the fawn, the white rabbit and the leaf creature come only where 500 tiles of sky grass lie within the place's breadth. A glade has the small ones, seven at the most. The leaf creature's roll is 30, from 50 | `Spawns.cs`, `Spawning.Places.cs`, decision 0083 |
| **S4** no test of the seven lines | **Fixed.** `CritterSpawnTests.EachOfTheMeadowsLinesBringsItsAnimalAndAGladeHasTheSmallOnesAlone` plays each line alone (it fails if a line cannot bring its animal), then all together at a meadow (11 at the most, the big animals come) and at a glade (none of the big four). `MeadowCritterTests.AFlightDrawsNoChanceAndIsStillAFlightWhenTheWorldIsOpenedAgain` saves and opens | as named |
| **S5** the animals not beside the owner's | **Fixed for the nine parts**: each has ours beside it (`Subjects.BesideCreatures`), scored, and the list of those not yet painted is empty (41 parts of 41). **Not done**: `creature.jpg` as a reference part; it is set beside ours in `owner.md` | `Subjects.Owner.cs`, `ArtLabTests.cs` |
| **S6** the leaf creature | **Drawn again**: a mask wider than high with a 2 by 2 eye hole high in it and a shaded foot; antlers two pixels wide, standing clear, a leaf at each tip; a lumpier body with lime lights and a tuft at its back | `CreatureArt.Meadow.cs` |
| **N1** a flight draws no chance | Tested by `Random.State` across the tick a flight begins | `MeadowCritterTests.cs` |
| **N2** `Look.AmberCaps` off leaves warm ground | No light of theirs is laid in the client with the switch off | `WorldRenderer.cs` |
| **N3** no switch for the dappled shade | `Look.DappledShade` | `Look.cs` |
| **N4** the bluebird jumps | Its lift eases over a quarter of a second at each end of its flight | `CreatureArt.cs`, `Scene.cs` |
| **N5** a young spruce's shade is 40 % flecks | **Not done.** Its shade is ten cells; the share is one hash's luck. Noted for the owner's round | |
| **N6** the lab's pool is not the game's | Painted from the first generated meadow that has a pool | `Subjects.Owner.cs` |
| **N7** stale lines | `CLAUDE.md` (the purse, the critters, the decisions), `docs/roadmap.md` | |
| **N8** `meadow-alive.png` shows no animal | The film now walks back to the nearest of the meadow's own animals, and the still shows it | `PlaceFilmTests.cs` |

The lead's notes: the contrast and the fringe (S2 above); the density doubled (decision 0080, version 85: 32 to 50
trees a meadow); the creature's mask (S6); the pool's pale line (a darker line, with a short stroke of light a pixel in
on one stretch in seven); the bluebird's perch (built: `ObjectArt.PerchHeight`, tested at three places in a tile).
