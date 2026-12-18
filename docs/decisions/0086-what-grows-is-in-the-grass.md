# 0086: What grows is in the grass: every plant is an object, and the player can take it away

- **Status:** accepted (milestone 17, the owner's word of 18 December). The numbers are starting numbers, the owner's
  to judge by feel
- **Date:** 2026-12-18

## Context

The owner, on seeing the meadow's first grass and tree: "Let's also consider that like core keeper and terraria the
player can impact the world! There is a base of grass with things on it (trees, shrubs, flowers, foliage). The player
can remove most of those foliage things/trees! So we need so make it modular and not just have flowers as "part of
the grass" but in the grass!" They pointed to a page listing another game's decorative plants as objects of their
own: mechanics to learn from, nothing copied.

As milestone 16 and steps 2 and 3 left it: grass's texture held single pixels of tiny bloom in four colours (flecks);
the meadow's tree, bush, boulder and tall grass "stand for ever" (health 0), as do reeds, the fanleaf and the
greatfern; flowers are picked and come back from their stems; a blossom tree is gathered and blooms again, and a bare
tree cannot be felled.

## Decision

**The ground is grass and nothing else.** Its painter lays blades, clover leaves, light and shade, and bare earth
(decision 0079). It holds no flower and no coloured speck: the flecks are gone (`GroundLook.Flecks` is removed). Tufts
of blades among its details are grass. Fallen petals on the grove's ground are litter on the ground, not a plant.

**Whatever reads as a plant or a thing standing in the grass is an object on a tile of its own**, laid by generation's
rules (decision 0080), painted as an object (flat with the ground, or standing), and **the player can take it away**.
Taking is striking, as everything is taken (`Digging.Strike`): a thing's health says how long, its threshold which
tool. "By hand" is health 1 or 2 with no threshold, a stroke of anything held or of nothing. "A pick" is the wooden
pick and up.

| Thing | Taken | Gives | Then |
| --- | --- | --- | --- |
| Flowers of every colour, blue spikes | by hand, a stroke | the flower, 1 to 2 | stems, which flower again in 5 to 9 minutes (as now) |
| Flower stems | by hand | nothing | gone for good (as now) |
| Tall grass, a fern, reeds, a fanleaf | by hand | nothing | its own stubble (`cut-grass`, `cut-fern`, and the like for reeds and the fanleaf at step 12: flat, one kind a plant, so that what grows back is the plant that was cut), which is the same plant again in 3 to 6 minutes; stubble cleared is gone for good |
| A leaf clump | by hand | nothing | gone for good: it is litter |
| Mushrooms, amber caps | by hand | the mushroom, 1 to 2 | their spawn (flat), which fruits again in 6 to 10 minutes; cleared, gone |
| Pebbles | by hand | 1 stone | gone for good |
| A bush | a pick (three strokes of a wooden one, one of a stone one) | 1 wood | a cut bush (low, stops feet as a bush does), which is a bush again in 8 to 14 minutes; the cut bush struck again is gone and the tile is open |
| A young tree, a young spruce | a pick | 1 to 2 wood | gone for good |
| A leaf tree, a birch, a golden birch, a spruce, a greatfern | a pick, slowly (about five strokes of a stone pick) | 4 to 6 wood (a birch and a golden birch, the slighter trees, 3 to 5) | a tree stump |
| A blossom tree | gathered as now: blossom, 1 to 3, and it stands bare, blooming again in 8 to 14 minutes | | a bare tree is felled as any tree is, to a stump |
| A tree stump | a pick | 1 to 2 wood | gone for good |
| A log | a pick; the stroke that breaks one piece takes the whole log | 2 wood a piece | gone for good |
| A boulder | a stone pick, five strokes (a wooden one rings off it) | 2 to 4 stone | gone for good; its pebbles stay |
| Lily pads, the pale lily | not taken | | They lie on water no feet reach, and the lily is its pond's only light |

- **A tree does not grow back of itself.** A felled tree is a stump until the stump is dug. Planting (a sapling from
  a felled tree, held and set on grass, as moss is planted) is the natural next thing and is not in this milestone:
  it is put to the owner.
- **What comes back keeps its footing.** `GrowthRules` already refuses a line whose tile and result stop feet
  differently, so a timer never closes a way nor traps a body: stubble and what grows from it are both walked
  through, a cut bush and a bush both stop feet. A stump stops feet (low: a shot flies over it), and nothing grows
  from it.
- **Taking a thing never closes a way, and none the reach tests count on is opened by it.** Every tile of a natural
  place feet stand on is walked to from its door with nothing taken (the strewing's guard, decision 0070), and
  `ReachTests` holds it with everything standing. Taking only ever opens tiles.
- **Light.** An amber cap gives light; picked, its tile is dark until it fruits again. `Census.Lit` follows the tile,
  as for any light.
- **Sound and felt.** Each new kind names its family (`leaf`, `bough`, `wood`, `stone`), so a stroke and a fall are
  heard with no new line; a meadow is felt from its ground, so taking its plants changes nothing of where one is.
- **Saved.** Objects are tiles: a meadow cleared is saved cleared, and timers are in the chunk (decision 0065).

Each kind's numbers arrive with the kind: trees and stumps at step 5, the tall grass, bush, boulder and undergrowth
at step 8, flowers at step 9, logs at step 10, reeds with the pool at step 12. Milestone 16's kinds change at the
step that repaints them, and the grove's and the skywell's follow the same table.

## Consequences

- The meadow is a place to clear, gather from and, later, plant; nothing in it is only a picture.
- `Tiles` no longer says "stands for ever" of anything in a natural place but the lily and the pads.
- Decision 0084's "logs and stumps stand for ever" is not taken up: 0084, when written at step 10, says a log is
  taken whole.
- A meadow stripped bare is plain grass with clover. The owner may want some of it to return on its own (tall grass
  and ferns do; trees do not): asked in `owner.md`.
- `CLAUDE.md`'s lines on the bare tree and on what stands in a meadow change with the kinds.
