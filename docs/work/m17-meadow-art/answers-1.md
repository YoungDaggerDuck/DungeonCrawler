# m17-meadow-art: answers to review 1

The builder's answers, finding by finding. Fixed means the code, a test and the documents changed in the commit named
"review 1"; the full check is green with it. Art round 13 in `docs/art/log.md` has the look.

## Must

**M1. False numbers in the log for round 10.** Fixed. Round 10's table and round 11's "Round 10" column now hold the
pinned run's readings (`light-side` 1.23, `shape-overlap` 0.79, 0.79, 0.75, `tone-spread` 0.13), with a line saying
they were corrected and why. They were readings from a pass before the last two.

## Should

**S1. The lab does not see form.** Fixed, as proposed and a little further.
- `light-side-off`: scored, 1 within a tenth of theirs, 0 at four tenths.
- `lump-scale-off`: the texture's scale inside the thing's mask, ours against theirs; scored.
- `texture-off`: a stretch of grass against its own part; scored against A's (whose form we follow), shown for B's two,
  which are painterly. `texture-scale` is shown only.
- `ArtLabTests.TheMatchesSeeWhatTheyAreMeantToSee` holds that a thing lit from the lower right, a crown of noise and
  grass of noise each fail theirs.
- The two sentences (decision 0077, `process.md`) are corrected, and `process.md` now says that where the eye and the
  score differ the eye is right and the measure is mended.
- Honest reading: ours scores 0.51 on `texture-off` (1.5 pixels against A's 0.9). It is left showing.

**S2. Six designs, one silhouette.** Fixed. Three crowns are written out (a dome, a wide crown, a tiered one) and each
design has proportions of its own (`BroadDesigns`). The test holds every pair under 88 % overlap on one foot and the
set's widths 8 pixels apart and heights 6. Not as proposed: under 0.8 could not be had for two trees of one size on
one foot without making one of them not a tree (the two most alike are at 0.86); mutation T3 (every design one crown)
gives 1.00 and fails.

**S3. Earth as mounds and holes.** Fixed. Earth is about as bright as the grass and warmer; `GrassBare` 640 to 230
(1.3 % of a fringe's grass), `SkyGrassBare` 50 to 40. Tufts already lie over a patch (N6). Earth only near trees and
stumps is not done: the ground's painter reads tiles two away and no objects; it would be a strewn object, and the
leaf clump of step 8 is that.

**S4. Grass costs twice the bound.** Fixed. `Earth` asks whether a patch is there (the hash, then the tile under its
middle) and whether the pixel is within its reach before any root or lattice. `PlaceCostTests.AMeadowsChunkIsPaintedInBounds`
is brought forward: grass 9.6 ms a chunk against clay's 5.7 at the least of thirty, bound three times and 40 ms. The
drift is still read once a pixel, as the plan says: a clump's chance is the drift's where the pixel is.

**S5. The two-tile rule unguarded for earth.** Fixed. `MeadowArtTests.APatchOfEarthReachesNoFurtherThanAPixelMayRead`
asks, for every pixel of earth in 64 by 64 tiles of each grass, how far its patch's middle tile is (1 at most now; the
bound is `Reads`). `Earth` also refuses a pixel further than `EarthReach` from a middle outright.

**S6. Petalfall's edge of blades.** Fixed, both ways proposed. No teeth, tip or blade shade between two grounds that
both end in blades; and petalfall is textured as grass (`TerrainLooks.Texture`), so swaths, clover and earth run on
across the line and only the petals differ. `MeadowArtTests.FallenPetalsLieOnTheGrassItself`.

**S7. Step 7 is cuttable.** The plan now says it is not (and the lead agreed to the fix round). Its paragraph on what
may be cut is rewritten.

**S8. A target pulled by a study part.** Fixed. `Lab.Run` refuses a part of a kind `owner-…` whose picture may not be
followed closely, and the test holds both the refusal and that no part is such.

**S9. The crown lost its leaves.** Fixed, in round 13: leaves as scales over the whole mass, the crown lit as a whole,
the fork lower so the boughs show, wedge roots, darker and fewer blades at the foot. The shade's place is left to
step 13, which replaces the oval.

**S10. Stamped clover, flat grass.** Fixed, in round 13: six shapes of clump from three pixels to seven, each with a
leaflet in the sun and one away from it, up to half a cell of jitter both ways; patches of light as well as shade
between drifts; grain 28 to 44 and blades 22 to 44. The gap's shade is one tone, not two: two made a stretch's
contrast half again the owner's.

## Nits

- **N1.** `SideMargin` stays 3, and decision 0078 says why: the third tile is for what is wider than a crown and drawn
  from the same list (its shade, 62 pixels now and a dappled picture at step 13) and its sway.
- **N2.** `structure.md`'s sentence is corrected.
- **N3.** Corrected in round 11 already: 45 % in their three darkest, 20 % in their two lightest.
- **N4.** `CLAUDE.md` says three crowns are written out and designs grown from them.
- **N5.** `Thickness` reads its lattices at thirteen sixteenths. The flecks, and their lattice, are gone.
- **N6.** Meant; a comment at `Details` says so.
- **N7.** The jitter is `h % 3 − 1`, even.
- **N8.** The crown test's comment says which half can fail. `AGroundAndItsSkyKindAreOneMaterial` now asks the painter
  where a patch would lie (`EarthOrItsEdgeAt`) and excuses no pixel by its tone.
- **N9.** `CloverOverEarthAt` reads the middle of the patch `Earth` itself took.
