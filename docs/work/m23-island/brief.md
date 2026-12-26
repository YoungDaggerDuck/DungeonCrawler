# Milestone 23: the island and its coast

The first step of the plan for the whole game (the owner's doc "The whole game: content plan", stage 1, step 1). The owner,
26 December 2026, of three shapes a world could have: "I like A most, but some of the other islands can also be a tad larger!"
(A: one great island with every land on it, the sea its rim). 23:04: "Make sure there some places are natural pathways, open
areas, etc. as well! But I agree iwth the structure! Love caravans etc. but make sure they don't just fill up my paths! Super
rare, mostly between settlements! But I love it! Proceed with stage 1 step 1! Art we ALWAYS discuss. But before that you
iterate, perfect and always make sure its looking detailed, quality and that almost 3d feel! look at approved game art more so
than other references".

Branch `m23-island` from `main` at 8382fe3. Generation versions 200 to 219. Decision records from 0160.

## What the step is

A world is one island in a sea. Everything the game has today is laid on it: the Hollows inland, their ring of rimstone and
its gates, Mossdeep and the Cinderways running into one another, the natural places, the temples, the Blushgrove, Amberhollow
and the rest. It is mostly rock and never solid: ways nobody built lead from home to the coast (valleys open to the sky, a
river's banks, long caves, the beach itself), and there are open places all over. No roads. Round it a beach, shallows one
wades, a shelf of deep water (planks, or later a boat), and the deep, where the world ends.

What the owner sees and judges: ten islands from ten seeds, and a walk from the Hollows to the coast.

## Looks first

Nothing is built into the game before the owner has chosen (docs/art/process.md, "Looks first"). The mock-ups:

- `tools/mockups/coast.py`: a stretch of the island's edge on the game's own ground, trees, palms and sand
  (`stages/coast.layers`, from `stage_maps.py coast`), with the hidden beach's own sea (cove.py, decision 0130) carried out
  into three waters a tile can be told as: the shallows, the shelf and the deep. Three waters to choose between (a clear
  lagoon, a rolling surf, a green northern sea), and two ways the world may end (the dark deep, a wall of mist). Rock in the
  sea is the game's own wall with the water at its foot, and the owner's own boulders (garden.stone) in crags.
  `python3 -I tools/mockups/coast.py out sheets` writes what went to the owner.
- `tools/mockups/island.py`: the island seen whole, four tiles to a pixel: ten seeds, one island with its parts named, and
  one seed with its shore cut three ways. `python3 -I tools/mockups/island.py out`.

## The owner's to choose

1. The water at the home coast: 1, 2 or 3 (all three may be used, each on its own side of the island).
2. Where the world ends: the dark deep, or a wall of mist.
3. The island's shore: round, bays and capes, or cut deep; and whether rock may stand in the sea here and there, so that one
   wades round it, or the beach goes all the way round.
4. Its size for now: about 2,000 tiles across with the two lands the game has, growing toward 5,000 as lands are added.

## What is built once it is chosen

- Tiles: shallows (water feet go into, to the shins), the shelf and the deep (edges, as still water is), beach sand; what
  stands in the sea.
- Generation: the island's outline from the seed, its coast in bands, lands by fields with soft borders in place of rings and
  sectors, valleys, rivers and long caves, today's places laid on it. A new range of versions; new golden worlds; the reach
  tests walk from home to the sea.
- The client: the three waters on `OpenWater`, the figure wading, foam where the sea meets rock; the map's inks.
- Ten worlds painted for the owner (`TenWorldsTests`), and a walk from the Hollows to the coast filmed in the window.
