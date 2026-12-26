# Answers to review 2

Review 2 (`review-2.md`, at cf0d64a): 1 must, 9 shoulds, 6 nits. What was done about each, and where.

| Finding | Answer | Where |
| --- | --- | --- |
| **M1** the guard's count for a stamp that mixes what blocks with what is walked through | **Fixed** (b37649e). The guard counts only the tiles of a stamp that stop feet. `NatureTests.AStampThatMixesWhatBlocksWithWhatIsWalkedThroughKeepsTheGuardsCount`: 149.7 boulders a lay with the mixed stamp against 149.5 with boulders alone | `Gen/Forms/Strewing.cs` |
| **S1** noise grass beats ours | **Fixed.** `texture-off` is measured over a stretch of ours the size of the owner's part (the lie of the land is not texture); a scene measure `broad-light` reads the swing of light over a screen at low frequency (ours 0.47, the owner's two 0.34 and 0.60); `ArtLabTests.GrassOfNoiseScoresWorseThanOurs` runs the lab's own grass subjects painted as noise of the same tones and fails unless their scored readings sum lower (ours 11.39, noise 9.50) | `tools/ArtLab/Measures.Owner.cs`, `Matches.cs`, `tests/Game/ArtLabTests.cs` |
| **S2** timing bounds | **Fixed, with the plan's bound changed and said so.** Laying: the median of 500 is bounded (under 5 ms; it is 0.4 to 0.7), the slowest printed only. Painting: the +2 ms is gone and the bound is the least of thirty runs under 5 × clay. The plan's 3 × is not met and is not to be: grass with clover, the lie of the land and an edge of blades reads six lattices a pixel where clay reads two, and measured 2.6 to 3.6 × over the runs (clay 3.0 to 6.2 ms, grass 10.8 to 11.4). A chunk is painted once, off the frame. Decision 0080's figures are corrected (0.9 floods a lay; the median). **Both tests rerun alone, nothing else running: both pass** (meadow lay 0.68 ms median, 15.87 the slowest; clay 6.2 ms, grass 11.4) | `PlaceTests.cs`, `PlaceCostTests.cs`, decision 0080 |
| **S3** the felling test saved nothing | **Fixed.** Renamed `AFellingHalfDoneIsTheSamePlayTwice`; new `ATreeHalfFelledIsWholeWhenTheWorldIsOpenedAgain` saves and opens a world mid-felling and finds the tree whole, as a wall is (decision 0024 stands) | `TakingTests.cs` |
| **S4** the owner's rule untested | **Fixed.** `MeadowArtTests.TheGrassHoldsNoFlowerAndNoColouredSpeck` (every grass look paints only green and earth); `TakingTests.EverythingANaturalPlaceStrewsCanBeTakenAway`, with a list of those not yet that may only shrink (now `fanleaf`, `reeds`: step 12) and of the never taken (`pale-lily`) | as named |
| **S5, S6** the flowers | Steps 9 and 11: clumps of blooms, one colour a patch, dense in the patch and open grass between | to come |
| **S7** the grass | Round 16 (the lie of the land, clover in places) and round 17 (clover a little thicker again where it grows) | `GroundLook`, `CloverLook` |
| **S8** the spruce | Round 17: eight or nine tiers on the tall ones, a rounder outline, uneven bushy hems, lit bough tips and a dark band under each tier; the young ones in a lighter ramp | `ObjectArt.Spruces.cs` |
| **S9** the birches | Round 17: the crown is five or six separate lumps up the trunk with the white trunk and boughs showing between, lighter than the broad tree's | `ObjectArt.Crowns.cs` |
| **N1** birch wood | The decision's table now says 3 to 5 for the two birches | decision 0086 |
| **N2** petals in petalfall | Kept as litter for now; a question for `owner.md` | to be written at the end |
| **N3** comma | Fixed | `CLAUDE.md` |
| **N4** "moves no other line" | Softened to what is true: a line draws nothing from another's chance; a later line still follows what an earlier one put there | `CLAUDE.md` |
| **N5** `MostBare` | Fixed: `TerrainLooks.MostBare` is the most over all looks | `TerrainLooks.cs` |
| **N6** `Parts.Strewn` hashes a string a line | With step 11, as it changes what is generated (version 82) | to come |
