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
  first that fits taken. A bearing is a whole number (decision 0047), within about 4.1° of the true angle, so two
  must differ by `Apart` degrees in units and 1,500 more. The stamp is turned to face out by the axis nearest the
  bearing, and set with its outer door 3 tiles past the zone's edge on the bearing, in the band. It fits if it keeps
  from the start room, the chambers and the passages as the first area's sites do (decision 0053), and the passage to
  its inner door begins on open ground of the first area, outside its closing edge. Its inner door is joined to the
  cave with the sites' doors; a door that opens onto the band is not.
- **Its way out** (`Key.Way`) runs from the outer door, three steps out, then on the bearing to 12 tiles past where the
  bearing first meets ground plots plan: three tiles wide, the one kind of way that cuts a band. The Ways pass opens
  it wherever it lies past the first area, band or not; it never comes near the start room nor reaches the great
  wall (checked over 600 seeds). The plot it ends in joins its end to the plot's own ways like a door, and the plots'
  structures keep off it.
- **The gate** is a hall of stone at the first area's edge, lit by two of the biome's lights on its stone floor (a
  letter of its own, `i`), with a short way north through the rimstone to the outer door, and across that way, inside
  the gate, **a seal of rimstone**: no pick yet made breaks it, so the ring is still reached only by `/go` until the
  next pick, as the roadmap has it. Opening it now is one letter of the gate's rows (the `%` across the way, made `;`).
  Two gates stand at least 120° apart round the centre; each hall lies within 100 tiles of it, in the golden area.
- **What a gate's door stands on.** A door is its biome's ground (decision 0052), so the outer door, in the band, is a
  tile of the first area's clay: a threshold. It is left so; the owner judges it with the gate.
- Generation version 25.

## Consequences

- The golden worlds hold both gates of every seed. The golden rules skip what a gate lays and what its way out opens
  when they hold the band and the first area's rim whole.
- From a gate's end in the ring, every structure, hollow and the other gate's end of the whole ring can be walked to,
  for seeds 1 and 42 (`GenTests.EveryStructureHasAWayInThatCanBeWalked`); and broken, a gate's seal leads from its
  hall into the ring (`KeyPlaceTests`).
- A key place of another kind (a boss's lair, a way through the great wall) is a line of the table and a stamp.
