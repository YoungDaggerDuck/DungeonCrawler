# 0092: The owner's flowers, a single bloom each

- Status: accepted (milestone 18)
- Date: 19 December 2026
- Amends: 0087 (a flower's colour is its kind: now a species is its kind) and 0091 (the clumps of flowers it built)

## Context

Seeing the clumps of decision 0091 in the meadow, the owner asked for flowers "as one magical enchanting thing", to be used
in potions later, and for twenty species to choose from (`tools/mockups/look_flowers.py`, after a picture they sent for its
spirit only: nothing is copied from it). They kept eight: "3 6 8 9 10 12 15 18"; asked that the glints flying round them,
and the grass laid on their blooms, go; and then: "Save all those! For now, I think 1, 2 can be meadow flowers! Rest
elsewhere in game. Try implementing those instead of old flowers".

## Decision

- **A flower is one bloom on a stalk with its leaves**, a tile across, painted by `look_flowers.py`: petals laid back to
  front, each lit on the side that faces the light and toward its tip, darker into the heart, a petal in front darkening the
  one behind, the outline lit up and left and a tone down where it faces down or right; leaves and stalk a deep cool green
  that stands off the grass. Set into the turf only where it meets the ground (`settle(ground_only=True)`), its shadow cast
  by the light (decision 0091). Nothing flies round it.
- **The eight are saved, a species to a kind** (`export_foliage.py` into `ObjectArt.Foliage.g.cs`, each drawn four ways, its
  leaves and the turf at its foot differing): the sunburst is `flowers`, the starbloom `flowers-white` (drawn small, the owner's "Try meadow with small ones!": its
  petals about 9 pixels across where the others' are 13, and whitened, "whiten it up a tad": lighter, less violet shadows,
  since at that size most of a petal is its edge), the veilorchid
  `flowers-pink`, the nightshade `flowers-violet`, the bloodthorn `flowers-magenta`, the dewbud `flowers-peach`, the aurora
  lotus the kind once called `blue-spikes`; the lanternflower is kept (`ObjectArt.Lanternflower`, shown by the art lab) for
  a place of its own. "1, 2" is read as the first two of the eight as the owner saw them, the starbloom and the sunburst.
- **The meadow and the glade grow those two alone**, each in patches of three to five, two tiles clear of the other kind,
  and very rarely a stray (generation 104). The grove's pink flowers are veilorchids now and the skywell's white ones
  starblooms; the other kinds wait for places of their own.
- The stems a flower picked leaves keep their old picture for now.

## Consequences

- A species's names in the code are still its colour's (`flowers-magenta` is the bloodthorn); renaming the kinds, and the
  item a bloom gives, waits for potions, when each species will want a name of its own.
- A new species is a function in `look_flowers.py` and a line of `export_foliage.py`.
