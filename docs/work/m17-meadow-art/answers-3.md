# Answers to review 3

Review 3 (`review-3.md`, at 4afb934): no must, 5 shoulds, 8 nits.

| Finding | Answer | Where |
| --- | --- | --- |
| **S1** the pool is not the owner's pond | **Fixed in round 21 and after.** The shore is drawn round in the painter (`WaterLook.Round`, `TerrainPainter.RoundShore`: the water's tiles weighed round each pixel, one tile out), so the bank curves across tiles; no pale rim (the line is the water's own tone with a short stroke of light here and there); grass blades end at the shore and the earthen cut follows it; pads are round, of three sizes, strewn in groups of two to four, half the designs with a pink lily; pebbles are rounded stones in twos and threes. Not done: flowers lying over the bank | `TerrainPainter.Water.cs`, `Ground.cs`, `ObjectArt.Undergrowth.cs`, `Structures.cs`, decision 0081 |
| **S2** the grass is dull and weak in fine texture | **Taken**: the clover's sunlit leaflets reach the ramp's lime (`CloverLook.Lime`), the darkest body tone is a more saturated green (`#3a8230`), fewer small dark blotches; the lie of the land kept. Not done: a lab measure of the bright-leaf share and of fine against broad | `TerrainLooks.cs`, `TerrainPainter.Grass.cs` |
| **S3** the painting bound fails under changing load | **Fixed**: clay, grass and sky grass are painted turn and turn about for thirty rounds, each one's least over the same stretch of time | `PlaceCostTests.cs` |
| **S4** the pool is not beside the owner's pond in the lab | **Fixed**: the three `owner-water` parts each have a patch of our pool beside them, scored for palette and tone, and are in the list that may only shrink. They score low on `tone-spread` (0.65 to 0.86 off): the owner's parts hold bank, flowers and grass round the water where ours are mostly water | `Subjects.Owner.cs` (`PoolPatch`), `Lab.Report.Owner.cs` |
| **S5** the smaller art | Pebbles done. Flower tufts, deeper blue spikes, the spruce's drooping tips and its masks: with the art round at step 16 | to come |
| **N1** a stamp that closes in its own tile | Refused by `StructureRules`, with a sentence; tested | `StructureRules.cs`, `NatureTests.AStrewnLineThatWillNotDoIsRefusedWithASentence` |
| **N2** a "Shown by" line astray | Moved | `docs/structure.md` |
| **N3** `CLAUDE.md` | Lily pads, cut reeds, cut fanleaf (and amber caps) in the list of what lies flat; `&` among the letters | `CLAUDE.md` |
| **N4** stale figures | Decision 0080 says 5.8 floods and about a millisecond; the test's comment says five times | decision 0080, `PlaceCostTests.cs` |
| **N5** a comment above the wrong field | Moved | `ArtLibrary.cs` |
| **N6** east for west | Corrected | `TakingTests.cs` |
| **N7** the number 4 twice | `Scene` uses `WorldRenderer.PlayerOrder` | `Scene.cs` |
| **N8** no test of a thinned crown's frames | `WorldRendererTests.FramesWithAThinnedCrownMakeNothingNew`: 240 frames, 0 bytes | as named |
