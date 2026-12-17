# 0060: The biome felt at a place: counted from the tiles round it, the bands from their own chunk, the map where nothing is felt

- **Status:** accepted; how much makes a place feel like a biome (the weights and the scores in `Biomes.cs`) is the
  owner's to judge by feel, with `/felt`
- **Date:** 2026-12-17

## Context

The owner (11 December 2026): "it seems too static that biomes are determined only by coordinates? Maybe this works
for world gen? ... there they can change over time based on what blocks are there". Generation lays the world out by
place (decision 0047's map), and that is where things begin. From then on what a place *is* should follow what is
there: a player who lays a garden of glowcaps in the first area has made a piece of mossdeep, and one who quarries
the mossrock out of a cavern has made it something else. What comes at a place (decision 0062), its name on the
screen and, later, what is heard read the biome felt there. Nothing spreads (the owner: "Don't create spreading moss
for now!"), so a felt biome changes only when the player digs, builds, or (milestone 15) grows things.

The plan for milestone 14 (`docs/work/m14-living/plan.md`, §3) and its review (`review-plan.md`, S1) found that a
band of rock no one can stand in, counted over a window of 48 tiles, is always felt as one of the biomes on either
side of it, so a gate's passage through the rimstone would read as the hollows or the ring.

## Decision

- **The census** (`Sim/Census.cs`) keeps how many of every kind of tile each chunk in the world holds, in all four
  layers (so the ground under a wall counts too), and where its lights are (decision 0061). It counts a chunk as it
  comes (`ChunkAdded`, 1,024 reads), drops it as it goes, and moves one count for each tile changed (`TileChanged`).
  It is made first in the session and counts the chunks a world made by hand already holds. A leaving chunk's arrays
  are kept for the next. It is derived: never saved, never hashed. Its test is the codebase's test of every cache:
  kept equals counted afresh.
- **A biome's felt line** is in its line of the table (`BiomeKind.Felt`, a `FeltRule`): the tiles that make it, by
  name, each with a weight; the score that makes it felt (`AtLeast`); a `Rank`; and what it counts over (`FeltOver`):
  the 3 × 3 chunks round the place (`Round`), or its own chunk alone (`Own`). `BiomeRules` resolves it once into a
  `Feeling`, refusing a name that is no tile, a tile named twice, a weight under 1, a score under 1 or no tiles,
  with a sentence.
- **Which biome is felt** (`Sim/Felt.cs`): each felt line's score is the sum of its tiles' counts times their weights
  over its window. Every biome whose score reaches its `AtLeast` is felt; the felt biome is the highest rank, then the
  strongest (`score_a · AtLeast_b` against `score_b · AtLeast_a`, in whole numbers), then the first in the table.
  Where none is felt, the generated map says (`plan.Map.At`); in a world made by hand, with no plan, the answer is
  none (−1). A chunk not in the world counts nothing.
- **The game's lines:**

  | Biome | Counts (weight) | Over | AtLeast | Rank |
  | --- | --- | --- | --- | --- |
  | hollows | earth wall 1, earth ground 1, stone wall 1, stone ground 1, roots 2 | Round | 900 | 1 |
  | rimstone | rimstone wall 2 | Own | 256 | 3 |
  | mossdeep | mossrock wall 1, loam 1, glowcap 8 | Round | 480 | 2 |
  | cinderways | basalt wall 1, ash 1 | Round | 600 | 2 |
  | great-wall | deeprock wall 2 | Own | 256 | 3 |

  A biome one walks in is felt from the 3 × 3 round the place (about 3,500 points in its middle). A band is felt from
  its own chunk where at least half of it is the band's rock, and outranks everything, so a gate's passage reads as
  the rim and the great wall's face as the wall where the chunk is mostly deeprock. Neither band counts
  `rimstone-ground`, which both stand on. The ring's biomes outrank the hollows, so sixty glowcaps (480) in the first
  area make it mossdeep.
- **It is a function of the tiles in the world now, and of which chunks are in it.** At a place 44 tiles from the
  player, the 3 × 3 reaches chunks that are in the world only if the player's walk made them before. Which chunks are
  in the world is saved (`world.json`'s `loaded`), so a world saved and loaded feels the same. Nothing about it is
  kept: it is worked out each time it is asked, from about a hundred numbers, and allocates nothing.
- **`/felt`** (`Commands.Felt.cs`) says the biome felt where the player stands, its score against what it needs, and
  the tiles counted; the others felt there less; or, where none is, what the map says and which came nearest. It
  draws no chance.
- **How a felt biome shows** (the owner judges):
  - **Its name** (`Ui/PlaceName.cs`, drawn by `PlaceNameView`): each frame of real time the interface asks the felt
    biome at the player's tile. Once it has been another for 1 s running (`PlaceName.Hold`), the biome's title shows
    at the top of the window, centred in the notices' band (`Layout.PlaceName`), in letters twice the interface's
    size where they fit, for 3 s, then fades over half a second. The hold keeps a border along a chunk's edge from
    naming the two biomes in turn. A world begun is not named: the first frame settles where it is. Notices move
    under the name while it shows; the name is drawn only where it fits above any open window, and is in
    `Layout.Covers` and among `Layout.Parts` (fix round 1). A frame of it makes nothing new.
  - **Its song** (`BiomeKind.Song`, "" for the cave's), which changes decision 0044's "a world plays `cave`": in a
    world the song is the felt biome's, settled as the name is (`PlaceName.Biome`: after a second there, so a border
    walked along never plays two in turn; a world begun plays its place's at once), chosen by `Music.For` and played by
    `Soundscape.PlaySong`, which goes on with a song already playing. Every biome of the game says "" now, as there are
    only two songs (the owner's placeholders), so the game sounds as before; `MusicTests` checks that each name is a
    song of the book, and plays a test's mossdeep with the title's song. (Added in fix round 1, when milestone 11's
    sound was merged into this line.)
  - Neither a tint of the light nor an ambience by felt biome is built.
- The session holds the world's tables and resolved rules (`GameSession.Tables`, `Rules`): its plan's, or for a world
  made by hand those a test gives, else the game's.

## Consequences

- The map stays where things *begin*: generation, `/go`, `/find`, the overview and the art lab read it. What happens at
  run time reads the felt biome.
- A border between two felt biomes falls on a chunk's edge. Along the first area's edge a chunk that is mostly band
  rock is felt as rimstone, and its few open tiles take nothing of the hollows' (accepted: plan §14, risk 4).
- Measured with the game's tables (`FeltTests.TheFeltMapOfThreeSeeds`, seeds 1, 42 and 7, every chunk within 22 of the
  centre): every chunk of the hollows is felt as the hollows; of mossdeep and cinderways' about 540 chunks each, all
  but about 2 % are felt as themselves, the rest as the other ring biome or the wall along their borders; nearly every
  chunk of the band and the wall is felt as itself. Round the band's middle, 117 to 119 places of 120 are in chunks
  mostly of band rock, each felt as rimstone.
- Tests: `CensusTests`, `FeltTests` (each biome at its middle; a band from its own chunk; the map where nothing is
  felt; the felt map of three seeds; a place built over; rank, strength and table order),
  `CommandTests.FeltSaysWhatIsFeltHereAndDrawsNoChance`, `PlaceNameTests` (after a second, for three, faded by four
  and a half; no flicker crossing a border every half second), `InterfaceCostTests.AFrameNamingAPlaceMakesNothingNew`.
- Near a border the name follows the felt biome, not the map: walking from mossdeep over the map's border into
  cinderways, the name stays "Mossdeep" until the chunks round the player are mostly basalt and ash.
