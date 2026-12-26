# Milestone 13: what the owner judges

Each item is a picture or a number, and the question in a line. Nothing here holds the work up: every look and
number is a first try, held to the rules, and changes with a line of a table.

## How each structure looks

`docs/shots/structures/artlab-structures.png` shows each kind in each biome it stands in, as seed 1's plan places it,
under a torch. In play: `warren-film.png` (a walk through a warren, a frame every third of a second),
`warren-1-door.png` (from the clearing before its door), `warren-2-in.png`; `gate-film.png` (a gate's hall, its seal broken, out into the ring),
`gate-1-hall.png`, `gate-2-seal.png`, `gate-3-ring.png`. `map-1.png` is seed 1's world, every structure outlined.

- **Shrine** (two in the first area; one plot of mossdeep in six): a room in the rock, a slate cross round a stone
  pillar with loose stones at its foot, two lights. In mossdeep it stands in the open caverns as a ring of mossrock,
  like a ruin. **Does it read as a made place? Should its walls be stone rather than the biome's rock?**
- **Warren** (one plot of cinderways in three): four to seven small rooms cut into a mass of basalt, joined by
  narrow ways, one way out; a torch in a room in three. **Is it a den you would want to go into?**
- **Barrow** (one plot of mossdeep in four): halls, corridors, crossings and tombs of stone, lit by glowcaps on its
  stone floor. (Its guardians' places were small plots of loam; since the first review its floor is stone throughout,
  `StructureKind.Floor`.) **Should a guardian's place be marked, as a grave?**
- **Gate** (two, at the first area's edge): a stone hall lit by two torches, a short way out through the rimstone,
  sealed across with rimstone. Its floor is stone, where the player stands and its way in too; its way out lies on the
  rimstone of the way inside it (it was a square of clay under the player, and a threshold of clay, then of stone, in
  the rimstone, until the reviews).

## Whether the gates' seals open now

The seal is rimstone, which no pick yet made breaks, so the ring is reached only by `/go` until the next pick, as
the roadmap has it. **Open them now (one letter of the gate: the stone pick, or nothing, would then lead into the
ring), or with the next pick?**

## The map

`docs/shots/structures/map-1.png` (`sandbox --overview map.png --seed 1`): every structure outlined in a warm white.
**Is that useful, or should kinds be told apart on the map?**

## Names (placeholders)

Shrine, warren, barrow, gate.

## How often, by feel

Two shrines and two gates in the first area; in the ring, a shrine in one plot (64 tiles square) of mossdeep in
six, a barrow in one in four, a warren in one of cinderways in three; mossdeep's hollows three to a plot,
cinderways' two. **Too many, too few?**

## Open ground round a structure, by feel (your words of 17 December 2026)

"Structures can definitely be behind 'minable' walls from start, so player has to develop to get there so to speak!
But ideally they have some openness near opening and/or around them to look more 'alive' and natural with people
being there etc." So (decision 0053, `src/Game.Sim/Gen/Clearing.cs`), every number below a first try:

- **A structure may stand behind rock** the player digs through: earth, stone, mossrock and basalt, which a stone pick
  breaks; never behind rimstone (but a gate's seal) or deeprock. Where a passage can be laid to its door without being
  cut, it is: in 200 worlds every one of 5,242 structures can in fact be walked to.
- **Before every door, a clearing**: a blob of radius **3** round the tile **3** out of the door, and a smaller lobe of
  radius **2** a step further out and **2** to one side. Its edge wanders as a hollow's does (up to **1.1** tiles out
  or in), so it is never a disc. A gate has one before its hall's door, none on its way out.
- **Round it, a few bays**: hollows of radius **2** or **3** against its edge, one to every **24** tiles of it, each
  a tile or two out, at places hashed from the structure; the rock comes up to it between them. (A first try opened
  the ground all round, which ran as a ditch along a warren's straight sides, lined with loose stones.) No bay opens a
  pocket a structure walls in, though the cave's own noise still leaves a few, such as a courtyard by the barrow in
  mossdeep. Measured: bays open about **0.17** of the ground beside structures' walls, and no run
  of it along a side is longer than **13** tiles.
- `artlab-structures.png`, `warren-1-door.png` and `map-1.png` show them. **More open, less, or only before the door?
  Should some structures be left with no passage to them on purpose, so that you dig to them?**
