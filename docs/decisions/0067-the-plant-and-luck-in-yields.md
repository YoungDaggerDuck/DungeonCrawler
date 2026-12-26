# 0067: The plant, and luck in yields: moss planted grows into a glowcap; how many a thing gives is drawn in one place

- **Status:** accepted, at the owner's word (a plant that proves growth, 11 December 2026: "Just think core keeper and
  stardew valley! ... Don't create spreading moss for now!"); its times, its names and its looks are the owner's to
  judge
- **Date:** 2026-12-17

## Context

Decision 0065 writes time down; decision 0066 uses it to give back what was taken. The owner asked for growth that goes
on out of sight, and for nothing that spreads. One plant shows it: something a player sets down, leaves, and comes back
to find grown. Moss is already in the game (every mossback leaves it, and things are made of it), and the glowcap is
mossdeep's light (decision 0049), so moss growing into glowcaps ties the first area to the ring, and lets a player
light a place and make it feel like mossdeep (decision 0060).

The plan (`docs/work/m14-living/plan.md`, §6.3 and §6.6) also found one idea done two ways: a creature's drops drew a
number even when its kind dropped one at most, while tiles drew nothing (the review's N8).

## Decision

- **Moss is planted.** `Items.Moss.Places = "moss-sprout"`: held, the left button puts a **moss sprout** on the tile
  aimed at, as earth or a torch is put down.
- **Only on soft ground.** A line of the growth table may name the grounds what it times is planted on
  (`GrowthRule.On`); `Building.CanPlace` refuses any other. The sprout's are earth and loam: never stone, rimstone or
  ash.
- **Three stages, two lines** (`Growths.cs`, the owner's numbers to judge):
  - `moss-sprout` (flat) becomes a `moss-clump` in 2 to 3 minutes;
  - `moss-clump` (standing, blocking nothing, two dark buds rising from it) becomes a `glowcap` in 3 to 5 minutes;
  - so a glowcap 5 to 8 minutes after planting, each plant at a time of its own. The clump's time is counted from the
    sprout's due tick (decision 0065), so it is the same near or away.
- **The glowcap is ripe**: it gives light, as mossdeep's do, and taken up it gives one or two moss. A sprout or a clump
  taken up gives back the moss that was planted, so a plant set down in the wrong place costs nothing. Nothing of the
  plant spreads, and a glowcap does not grow again where it was taken: moss must be planted again.
- **Luck in a count is one helper** (`Luck.Count(random, least, most)`), which draws from the session's chance only when
  the most is above the least. A tile's yield is `DropCount` to `DropsUpTo` (`TileKind.DropsUpTo`, 0 for exactly
  `DropCount`): roots 2 to 3 wood, a glowcap 1 to 2 moss. A creature's drops go through it too (`Die`), 1 to its kind's
  `DropsUpTo`: for both creatures, whose most is 2, it draws exactly as before; a kind that drops one at most no longer
  draws. The spawn director's groups already went through it (decision 0062).
- **A garden is felt.** Mossdeep's felt line weighs a glowcap 8 (decision 0060), so sixty grown in the first area make
  it felt as mossdeep there, and taking one up makes it the hollows again (`PlantTests`).

## Consequences

- A player can grow light, and make a place of the first area feel like mossdeep: what comes there, its name and its
  song follow the felt biome.
- The names (moss sprout, moss clump), the looks and the times are first ones, shown in the art lab and in a film
  (`docs/shots/m15/`), for the owner to judge; whether a "root cutting" should be planted too is theirs to ask for.
- Nothing about the plant is saved but its tile and its timer (decision 0065).
