# 0097: The owner's rocks, and the foot of what stands in the grass

- Status: accepted (milestone 18)
- Date: 19 December 2026
- Amends: 0091 (the meadow's rocks, pebbles, stumps and logs: their pictures, their ground and their shadow)

## Context

With the new grass (decisions 0094 to 0096) the rocks, stumps and logs of decision 0091 stood in it badly: their feet were
the old, darker green, with clods of brown earth. The owner asked for the base where they meet the grass to be refined, saw
three ways of it (`tools/mockups/look_edges.py`), and then sent a drawing of their own, a rock in grass, twice (the second
less enlarged): "Get closer to this. This is more clean and natural for how objects place in the grass! ... Copy this rock
design as well. I love it! My design, so get VERY close." Read from it (`tools/mockups/look_rock.py`, rounds 1 to 4: the
drawing reduced to our pixels by averaging, snapped to its own colours, cleaned of blur): a cone of a rock, lavender down its
middle, a ridge of pale pink, a band of plum and dark; a deep green down its sides from the ridge, where the grass stands in
its shade; along its foot a skirt of thin blades, pale and dark, wider than it, a dark leg at each side; no shadow besides.
Then: "Make more different models! And remove the blue from the stones?"; "The dark green edge around top edges of the rock
not needed ... a slightly darker grey/rock-color"; the same foot under stumps and logs ("This is great!"), the mossy ones'
moss revised ("a tad"); "Amazing! Let's try to implement these".

## Decision

- **The rocks are the owner's** (`look_rock.py`, `models()`, `grown()`): their drawn rock and nine more grown by its grammar
  (a top edge of the rock's own darker tone; the top lit on its upper left, lavender down its middle, mauve-grey at its right;
  a band closed in plum; the ridge; a row of plum and dark; the skirt), rounded at the shoulders, larger ones with a crease.
  No blue. Boulders: theirs, a wide slab, a tall one, a leaning one, a broad one, a big one, a pair; pebbles: the pebble, the
  small one, three together. One colouring (`ObjectArt.BoulderUpto` is one group); another is a group and a share there.
- **The foot of what stands in the grass is theirs** (`look_rock.footed`): under every rock, stump and log, the deep green
  down each side from halfway, and the skirt over its lowest row and two rows under it. Stumps and logs keep their pictures
  (`look_foliage.py`); the mossy ones' moss is a ramp of its own in deep yellow-greens, a cushion over the top with drips
  (`look_rock.mossed`), no longer the trees' emerald.
- **They cast no shadow** (`Foliage.Reach` -1, `Picture.Cast` null): the drawing has none, its skirt is the grass in the
  thing's shade. The earth broken round a foot (`Picture.Ground`) is gone with the old foot.
- Written into the game as before: `python3 -I tools/mockups/export_foliage.py` (`ObjectArt.Foliage.g.cs`, never edited by
  hand). Flowers and the tall grasses are unchanged.
- The deep green down a rock's sides is the owner's design, which the art lab's edge rule allows (no tone near black).

## Consequences

- `MeadowArtTests.TheSmallThingsAreTheOnesTheOwnerChose` and `ALogsPiecesMeet`: the owner's rocks, stumps and logs cast none,
  and their skirt may reach a little past their tile (a tile and nine pixels; a short log two tiles and six).
- Generation is untouched: the same things lie in the same places; only their pictures changed.
