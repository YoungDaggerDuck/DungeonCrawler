# 0076: Pictures by place and by the clock, and what comes back

- **Status:** accepted (milestone 16, steps 12 and 13: what stands, a flat light, petals; step 18: what comes back). How
  the trees look, how large they are and whether their crowns sway are the owner's to judge, and so are the times things
  take to come back, and whether a tree should ever give wood
- **Date:** 2026-12-17

## Context

A natural place is many of a few things: a field of flowers, a grove of trees. One picture a kind would put the same
cluster on every tile and the same tree in a row, which breaks the style's rule that nothing repeats (style rule 4).
The engine guide (§5.8) notes that the model's trees sway, and §5.10 that what moves is drawn from the clock and
nothing is stored. What stands is drawn each frame from a chunk's list (decision 0021): a frame of it is another
picture of the atlas, so movement costs no repainting.

## Decision

- **Designs by place.** `ObjectArt.Designs(kind)` says how many pictures a kind has, `Mirrors(kind)` whether it is
  mirrored, `Frames(kind)` how many frames. A tile's picture is `ObjectArt.PictureAt(kind, x, y, frame)`: its design by a
  hash of its place from the half of the list that goes with its square of the chessboard (as the ground's details
  choose, `TerrainPainter.DetailOf`), so two side by side never match, and mirrored by another bit. Flowers have six
  designs and are mirrored; their stems two. Nothing is stored.
- **Trees** (`ObjectArt.Trees.cs`), measured first against references 09, 10 and 11 (`docs/art/log.md`, round K): a
  blossom tree is 34 across and 42 high in a picture of 36 by 44, its trunk's foot at the middle of the bottom, about
  twice a figure high and two figures across, its crown 70 % of it. Three designs, each drawn from a line of action
  (a trunk leaning and bending, its boughs, a crown of five uneven masses lit as spheres from the upper left, clumped
  edges, blossom in clusters), with no circles and no mirrored halves. **Trees are not mirrored**: the plan had them
  mirrored, but a mirrored tree is lit from the upper right against everything else. The bare tree is the same three
  trunks with bare boughs and buds; its design at a place is the blossom tree's, since `PictureAt` gives both the same.
- **Crowns sway.** A blossom tree and a greatfern have three frames (`ObjectArt.SwayFrames`): the crown a pixel to the
  left, in the middle and to the right over the same trunk. `WorldRenderer.ObjectFrame` takes the frame by the clock,
  a step every 0.9 s (`SwayStep`) through left, middle, right, middle, each tree out of step with the next by a hash of
  its place; a flame's frames are as they were. `Look.CrownsSway` turns it off in one line; it sets the renderer's own
  `WorldRenderer.CrownsSway`, which a test may make otherwise, so no static is written. Held still, a crown shows its
  middle frame. Swaying paints no chunk again.
- A tree is taller than a figure and hides one standing behind its crown, by the base line as everything that stands.
- **A flat light is a light.** `ChunkBaker.Bake` lists a light in the chunk's `Lights` whether it stands or lies flat,
  and lists a flat one in no list of what stands: the pale lily lights the pond round it with its stamp, as the
  simulation's census already counted it. Its halo is drawn in the halo pass where its picture's `GlowCentre` falls when
  the picture is laid in its tile (`ObjectArt.FlatSpot`). `ObjectArt.Halo(kind)` gives a light's halo, its radius and
  colour: a flame's as before (15, warm), a lily's 9 and its own pale blue-green.
- **Petals in the air** are the client's alone, nothing stored. `ObjectArt.Sheds(kind)` gives a blossom tree three. A
  petal is a hard-edged picture of 2 by 2 or 3 by 2 pixels in two of the blossom's tones (`ArtLibrary.Petal`, painted
  once). Where it is (`ObjectArt.PetalAt`) is a function of the clock and the tree's place: it falls from the crown with
  a sway from side to side, in a loop of four to six seconds, out of step with the next by a hash, and is hidden for the
  last part of the loop, lying on the grass among the petals painted there. It goes into the standing pass on the base
  line of where it will land, so it is in front of what is north of that and behind what is south, lit as the ground
  there is. At most three quads a tree in view (`WorldRenderer.PetalsDrawn`); nothing is made a frame. A tree held
  still (`CrownsSway` off) sheds none.

- **What comes back** (step 18), by m15's time written down (decisions 0065 to 0067), nothing new in the simulation:
  - Flowers picked (`Health` 1, at a stroke) give one or two blooms (`DropsUpTo` 2, `Luck.Count`) and leave their
    stems (`Leaves`), which flower again in 5 to 9 minutes (`Growths.cs`); stems struck are cleared and nothing comes
    back, as a stump is.
  - A blossom tree struck to its end (`Health` 60) gives one to three blossoms and leaves a bare tree, which blooms
    again in 8 to 14 minutes. A bare tree has no health, so it cannot be felled: a grove stands for ever. Wood from
    trees is the owner's to ask for.
  - Generation lays flowers and trees in bloom, never stems or bare trees, so nothing it lays is timed. Nothing
    spreads: each line changes the tile it is on.
  - **m15's rule is relaxed.** `GrowthRules` refused a timed tile or a result that blocks, so that a timer never traps
    a body or closes a way. A bare tree and a tree in bloom block alike, so the refusal is now of a line whose tile and
    result stop feet differently (`Blocks`, `Low`), said with a sentence naming both. A timer still never traps a body
    nor opens or closes a way.
  - **What a gathered tree gives falls at the gatherer's feet.** `Digging.Strike` burst a drop at the middle of the
    tile; the bare tree left there blocks, so the drop would lie inside it, where no player reaches. It now takes the
    striker's place (`Player` gives its body's): where what a strike leaves blocks, the drop bursts there instead.
    Struck with no striker named (a test, the console), it bursts at the middle as before.
  - Reeds and lilies have no health and are not taken at all, so a stray swing never puts out a pond's light.
  - The two items, a bloom and a blossom, have had their icons since step 1 (shown in the lab, held to its rules).

### Review 1

- **The greatfern is redrawn** (review 1, M2): it was rows of mirrored halves, lit alike on both sides, smaller than the
  reeds. Now it is drawn from a line of action: a scaled trunk that bends east, and nine unequal fronds arching from
  its top, each a stalk with leaflets either side that hang a little, lit by the way it faces and the side of the stalk
  (upper left lit, right shaded); 34 by 42, a figure and three quarters high, over the reeds. Its fronds' tips sway.
  The lab holds every tree and standing plant to a rule: at most 60 % of a left half matches its right across the
  middle (`no-mirrored-halves`), and the greatfern keeps it.
- **What stands in a meadow** (review 1): a tree in leaf (`LeafTree`: the blossom tree's three trunks under a crown of
  leaf, its edge the leaf's deep green, lit a little more than a blossom's; measured against reference 09's green
  trees, scored), a low bush and a boulder in two designs each, and tall grass in three; the skywell's fanleaf in two.
  `ObjectArt.Places.cs`. None is mirrored.
- **A tree's design is drawn from all its designs alike** (review 1, S5): the chessboard is for kinds strewn side by
  side (`ObjectArt.SideBySide`: flowers and stems); a kind never side by side (trees) takes `Hash.Below` over all its
  designs, so a grove is a third of each. A bare tree still shows its blossom tree's design.
- **The third tree design's gap is closed** (review 1, N6): a mass behind the others where the boughs showed through,
  which read as a ring.
- The lab's rounds (`docs/art/log.md`, round M, then round 7, pinned): a tree's leaf is the leaf ramp muted a fifth of
  the way to grey (`ObjectArt.Foliage`), as reference 09's green trees are, and every leaf tree's reading scores 1.00.
  Terrain 0.981, creatures 0.978, cohesive 1.00.

## Consequences

- A grove is no row of copies, and a meadow's flowers never match side by side.
- `WorldRendererTests.ACrownSwaysByTheClockAndNothingIsBakedAgain` holds the sway, the same trunk under every frame and
  that nothing is painted again; `ATreeHidesWhatIsBehindItAndIsHiddenByWhatIsInFront` the crown's place in the depth.
- A new kind with designs or frames is a line in `Designs`, `Mirrors` or `Frames` and its pictures; a kind whose frames
  are a crown's is named in `ObjectArt.Sways`; a new flat light needs nothing more; a kind that sheds is a line in
  `Sheds`.
- `PlaceLightTests` holds the lily's light, its listing and its halo, and the petals' count, their fall and that a grove
  of them makes nothing in 240 frames.
- `PlaceGrowthTests`: a bed of flowers picked comes back, tile for tile and timer for timer the same whether its chunk
  stayed or was put away, none before five minutes, all by ten, and none where there was none; a tree gathered with a
  stone pick is bare at once, its blossoms taken up by its gatherer, stops feet on every tick until it blooms (11.7
  minutes in the test's world), and cannot be felled; struck with no striker, its blossoms lie inside it and are never
  taken up; a growth line that changes what stops feet is refused with a sentence, one between things that stop feet
  alike is taken, and a swing at a lily or at reeds takes nothing.
- `ReachTests` already never dug through a thing that leaves a thing that blocks; a blossom tree now is one.
- Decision 0066 had what an object leaves block nothing; it is now what stops feet as the object did
  (`PlayTests.EveryNameInTheTablesIsAnswered`), which holds the stump and the chips as before.
