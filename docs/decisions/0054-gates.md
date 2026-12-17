# 0054: Gates: key places at bearings, a mouth facing out, a seal of rimstone, and the one way that cuts a band

- **Status:** accepted; whether the seals open now (with a stone pick) or with the next pick, and how a gate looks, are
  the owner's to judge
- **Date:** 2026-12-17

## Context

The guide (§8.8 [model]) fixes bosses and key places when the world is created, at random angles along set distances.
The first area is closed by a band of rimstone that no pick yet made breaks (decision 0037), and the ring beyond it
(decision 0047) could until now be reached only by `/go`. The plan for milestones 12 and 13
(`docs/work/m12-world/plan.md`, §3) puts two gates at the first area's edge, their ways out cut through the band,
sealed until the next pick.

## Decision

- **A key place is a line in a table** (`Content/KeyPlace.cs`, `WorldTables.Keys`, `Structures.Keys`): the structure
  it is (a stamp written facing north, its way out on its top edge and its way in on its bottom, which does not turn
  by itself), the zone at whose outer edge it stands, how many stand round it, how far apart at least (degrees), and
  how many tiles into the zone past the band its way out ends. It is resolved with the structures (`KeyRule`), and
  refused with a sentence where its structure is not there, is not such a stamp, its zone has no band of solid rock
  and a zone that opens beyond it, or more stand than fit round a turn.
- **Where they stand** (`Gen/Plan.Keys.cs`), placed before the first area's other structures, from a generator of
  their own (`Hash.Bits(Hash.Mix(seed, "keys"), Hash.Text(structure), n)`): up to 32 bearings are drawn for each, the
  first that fits taken; if none of those fits, the bearings round the turn from the last drawn, 128 units (0.7°)
  apart, so every one stands (the first review found a world of one gate in 20,000); if no bearing round the whole
  turn fits, the plan is refused with a sentence, which for the game's tables never happens (20,000 seeds,
  `KeyPlaceTests`; 140,000 in the second look's probe). New world does not catch it: a table that could reach it is a
  table to refuse, as `StructureRules` refuses key places that cannot keep apart round a turn. A bearing is a whole number (decision 0047), within about 4.1° of the true angle, and the outer
  door stands on the tile nearest its point, which moves the angle by at most another 0.4° at 100 tiles: so two
  must differ by `Apart` degrees in units and `StructureRules.KeyMargin` (1,700, 9.3°) more, which a test holds
  against the worst a bearing and a tile give (4.43°, measured over every bearing); and a table whose key places
  cannot all keep that far apart round a turn is refused. The stamp is turned to face out by the axis nearest the
  bearing, and set with its outer door `Plan.KeyDoorPast` (4) tiles past the zone's edge on the bearing, in the band,
  so that its seal, three tiles in along the axis, is in the band too. It fits if it keeps from the start room, the
  chambers and the passages as the first area's sites do (decision 0053), and the clearing before its inner door is
  ground of the first area, outside its closing edge. Its inner door is joined to the cave with the sites' doors; a
  door that opens onto the band is not.
- **Its way out** (`Key.Way`) runs from the outer door, three steps out, then on the bearing to 12 tiles past where the
  bearing first meets ground plots plan (and is on it there too): three tiles wide, the one kind of way that cuts a band. The Ways pass opens
  it wherever it lies past the first area, band or not; it never comes near the start room nor reaches the great
  wall (checked over 600 seeds). The plot it ends in joins its end to the plot's own ways like a door, and the plots'
  structures keep off it.
- **The gate** is a hall of stone at the first area's edge, lit by two of the biome's lights on its stone floor (its
  `Floor` is stone, decision 0052, so its lights, its doors and where the player stands are not squares of the
  first area's clay), with a short way north through the rimstone to the outer door, and across that way, inside
  the gate, **a seal of rimstone**: no pick yet made breaks it, so the ring is still reached only by `/go` until the
  next pick, as the roadmap has it. Opening it now is one letter of the gate's rows (the `%` across the way, made `;`).
  Two gates stand at least 120° apart round the centre; each hall lies within 100 tiles of it, in the golden area.
- **What a gate's door stands on.** The floor inside it (decision 0052): its way in on its stone, its way out on the
  rimstone of its way, no threshold of another ground.
- Generation version 25; 28 for the first review's changes (the margin, every gate placed, the door a tile further
  out, the stone floor, and the clearing before the inner door); 29 for the way out on rimstone.

## Consequences

- The golden worlds hold both gates of every seed. The golden rules skip what a gate lays and what its way out opens
  when they hold the band and the first area's rim whole.
- With its seals whole, nothing past the band is reached from the start even digging what a stone pick breaks; with
  them broken, every structure of the ring and every gate's end is (`ReachTests`, 200 whole worlds; decision 0053);
  and broken, a gate's seal leads from its hall into the ring (`KeyPlaceTests`).
- A key place of another kind (a boss's lair, a way through the great wall) is a line of the table and a stamp.
