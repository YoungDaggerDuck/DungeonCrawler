# 0046: Biomes are lines in a table; the world's tables are resolved once; rules are salted by their names

- **Status:** accepted; the biomes' names, numbers and looks are the owner's to judge
- **Date:** 2026-12-11

## Context

The owner asked for world generation that scales (11 December 2026): a new biome should be a definition, not a
change to the code round it. The guide says what a kind of thing is goes in a table and is named by string
(§8.1, §8.2), and that each part of generation draws from a generator of its own (§8.8). Version 3 had one
cave, whose numbers were written into `ChunkGen.Rock` and `Litter`.

## Decision

- **A biome is a line in `Content/Biomes.cs`** (`BiomeKind`, data only): its name, the title the player is
  shown, the zone of the world's shape it is in and its share of it; its wall, and a seam of a second wall
  with a `NoiseRule`; its ground, and a patch of a second ground with a rule; an open rule (none: never open,
  a band of solid rock); a pit rule; what lies loose (`LooseRule[]`: an object, the ground it lies on, beside a
  named wall, away from every wall or anywhere, one in N, a salt); and what lives there (`LifeRule[]`: a
  creature, one in N open tiles, a salt). Everything is named by string.
- **The ground under a wall is that wall's own**, said once, by the wall's tile (`TileKind.Under`): earth wall
  on earth, stone on stone, rimstone on rimstone ground. A biome names only walls.
- **The world's tables** (`WorldTables`) are the zones of its shape (`WorldShape`, decision 0047) and the
  biomes; `WorldTables.Game` is the game's. `new Plan(seed, tables)` takes others, so a test can make a world
  from tables of its own; with none, the game's.
- **They are resolved once, when a plan is made** (`Gen/BiomeRules.cs`): every name looked up to an id, every
  noise rule made a `Field` with its salt, every loose and life rule a `Litter` and a `Living`. A name not
  answered, a tile of the wrong layer, a zone with no biome, a biome in no zone, a first zone that is not the
  first area, or a world with an edge, is refused at once with a sentence ("The world's tables will not do:
  ..."). The passes read only what is resolved.
- **Every rule draws with a salt of its own.** A rule takes its salt from the table if it gives one; else the
  hash of its role name, `biome.role` (`mossdeep.open`, `hollows.loose.roots`, and `.2` for a second rule of
  one role), so a biome's rules never share a salt, and adding one moves no other.
- **`Hash.Text`** (`Engine.Core/Core/Hash.cs`) is that hash: FNV-1a of 32 bits over a string's UTF-16 code
  units, pinned by a test at three values. Never `string.GetHashCode`, which .NET changes from run to run.
- **One table of parts** (`Gen/Parts.cs`): version 3's generators keep their numbers (1 the chambers, 2 the
  session's chance, 3 the passages, 4 what lives where), and so do the salts the code draws with itself; a part
  added since is named, not numbered. A test collects every generator and every salt, each octave of a noise
  among them, and checks that none is shared.
- **The first biome**, `hollows` ("Clay Hollows"), holds version 3's numbers and salts as they were, and its
  fields are worked out as version 3's were (a scale divided by, never multiplied by its inverse). So the
  golden worlds did not move. Past it, `rimstone`, a biome with no open rule, without end. The first biome is
  free to change later with a raise of the version, as long as the first loop of decision 0037 holds over 600
  seeds.
- **No maths that may differ by machine.** A test reads every file of `Gen` and the table files of `Content`:
  any member of `Math`, `MathF`, `double` or `float` but `Sqrt`, `Abs`, `Min`, `Max`, `Floor`, `Clamp`,
  `Sign` and constants fails, and so does `StableMath`.

## Consequences

- A new biome is a line in `Biomes.cs` and, for any new tile it names, a line in `Tiles.cs` and a look.
- A table that will not do fails when the plan is made, with a sentence that names what is wrong, never in the
  middle of a chunk.
- `TerrainTests.AWallStandsOffTheGroundOfItsOwnRock` can read its pairs from the tiles: each wall over its own
  ground.
