# Milestone 12: what the owner judges

Each item is a picture or a number, and the question in a line. Nothing here holds the work up: every look and
number is a first try, held to the rules, and changes with a line of a table.

## The look of each biome

- `docs/shots/world/artlab-biomes.png`: each biome of seed 1 as the game makes it, under a torch: Clay Hollows
  at its middle (the start), Rimstone and the Great Wall where their faces stand over the ring's caves, Mossdeep
  and Cinderways at their middles, then mossdeep into cinderways. **Do the five new looks read as places of their
  own: loam and mossrock (olive), ash and basalt (steel grey, blue charcoal), deeprock (oxblood)?**
- Ash and basalt are cool in plain light so that the torch's warm light leaves them grey (round G): under the
  torch the first ash was a khaki tan, a dim copy of clay. **Is cinderways now its own place, and do its patches
  of slate still show on the ash?**
- `docs/shots/world/artlab-terrain.png`, the scene `borders` at its foot: every kind of wall and ground beside
  each other. **Does a wall of one biome stand right on another's ground?**
- Mossdeep keeps patches of clay's orange earth on its loam (the biome sheet, and pink-orange on
  `docs/shots/world/map-1.png`). On the olive loam they are saturated slabs with near-straight sides, bigger than a
  glowcap's pool of light, and the review read them as holes cut into another biome. **Keep them, make them
  fewer, or give mossdeep a patch ground of its own (a darker mould, a carpet of moss)?**
- Cinderways is dark: nothing in it glows, so only the player's light and torches show it, and a cinderback
  is a dark beetle on dark ground until it is in that light
  (`docs/shots/world/border-3-cinderways.png`). **Is that the dark you want, or too empty?**
- `docs/shots/world/artlab-creatures.png`: the glowcap (cold sea-green caps) and the cinderback (the mossback's
  shape with a shell of charcoal and embers, eyes of flame). **Their colours?**
- In play: `docs/shots/world/border-1-mossdeep.png`, `border-2-crossing.png`, `border-3-cinderways.png`, a
  border of seed 1 crossed on foot (`/go -83 112`, then walk east). **Does the border feel like a change of
  place?**
- Deeprock, the great wall, is a dark oxblood (it was a warm umber, which read as clay's earth walls in
  shadow): its faces on `artlab-biomes.png` and on the `borders` scene. **Is that the end of the world's colour?**

## How it plays

- Basalt: a stone pick breaks it, slowly, in twenty strikes (stone takes eight, mossrock four); a wooden pick
  rings off it. **Should basalt wait for the next pick instead?** It is one number (its threshold).

## Names (placeholders, all the owner's to choose)

Biomes: Clay Hollows, Rimstone, Mossdeep, Cinderways, The Great Wall. Rock and ground: mossrock, loam, basalt,
ash, deeprock. A glowing object: glowcap. A creature: cinderback.

## How big and how often, by feel

- The first area is a disc of 96 tiles; the rimstone band runs to 116; the ring to 320, in four sectors (two of
  each biome, turned by the seed); the great wall past it. `docs/shots/world/map-1.png` is seed 1's map, a pixel
  to a tile. **Is the ring wide enough, and four sectors the right number?**
- How open each biome is: Mossdeep wide caverns, Cinderways narrow winding ways, both joined by the ring's own
  ways. **More open, or less?**
- Glowcaps: one in 8 tiles at the foot of mossrock, one in 90 out on the loam. Creatures: a mossback on one open
  tile of mossdeep in 500, a cinderback on one of cinderways in 350. (These creatures are interim: milestone 14's
  spawn director will put creatures at random as the world is played.) **Too many, too few?**

## The edge of the world

- The great wall of deeprock has no end and nothing digs it; `/go` refuses it. The machinery has no edge, so
  outer biomes can come later with nothing changed. **Is an endless wall right for now?**

## Worlds and versions

- A world made by another version of the game is refused on the title, untouched (your word of 11 December).
  Every change to generation now means a new world, until the first release. **Nothing to judge unless that
  should change.**

## The overview map

- `sandbox --overview map.png --seed 1` paints the seed's world as a map with the biomes named
  (`docs/shots/world/map-1.png`; the great wall's name in its lower right corner). **Is it useful as it is?**

## The console

- `/go mossdeep`, `/go cinderways`, `/go -83 112` (a place in tiles) and `/go start`; `/find mossdeep` names the
  nearest ground of a biome, to within a few tiles far out. They are developers' tools, to see each biome before
  gates (milestone 13) lead there. **Nothing to judge unless they should go.**

## How the work was checked (for the summary, not a question)

- The review's N7: the pull request was opened at the milestone's last push, so CI built and published it only
  then. Generation versions 4 and 5, which came and went within the milestone, were never built by CI; version 6
  is, on Linux and Windows. That is the lead's to change for the milestones after; nothing for the owner to do.
