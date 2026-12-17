# 0074: Critters

- **Status:** begun (milestone 16, step 15: critters in the simulation); how they come (the director's two changes)
  follows in step 16, their pictures and call in step 17. Their names, how many there are and whether they may be
  caught are the owner's
- **Date:** 2026-12-17

## Context

A natural place should feel alive: wings over a meadow, a frog on a pond's bank. The creatures there are (mossbacks,
cinderbacks) notice, chase and bite; a place under the sky is calm (decision 0072), and what lives there should be
harmless. The spawn director of decision 0062 brings creatures by lines of a table; critters should come the same way,
as lines, with nothing in the simulation that knows one critter from another.

## Decision

- **A critter is a creature with `CreatureKind.Critter`.** `CreatureKind` gains four fields: `Critter` (harmless),
  `Flies` (its body crosses edges and low things: still water, pits and fences, `Body.Crosses`), `Keeps` (grounds by
  name it keeps to, resolved once into a flat array by tile id in `Creatures.KeepsTo`, content naming content, and
  refused with a sentence if one is no ground) and `Call` (a sound it makes of itself, step 17).
- **Two lines** (`Creatures.cs`; the names are the owner's): the **motewing**, a moth that flies and keeps to sky grass
  and sky petalfall; the **mudhop**, a small frog that keeps to silt, sky silt, grass and sky grass. Both are of the
  family `critter`, which has no sound of a body struck, health 1, no blow, nothing dropped.
- **`Side.Critter`**, and `Sides.Hostile` answers no for it either way. So no blow or shot lands on one, nothing is
  dropped and no skill is trained on them; and a mossback does not go for one. `Mobs.Make` sets the side and what the
  body crosses from the kind.
- **`Idle` is the only state a critter is ever in.** It does not ask `Mobs.Sees`; it wanders as any creature does, with
  the same draws; and where the tile half a tile ahead is not one it keeps to, standing on one that is, it turns its
  wander back. No new state and no new saved field: a critter is saved and hashed as any `Mob` is, by its kind's name.

## Consequences

- `CritterTests`: a sword swung through a motewing lands nothing; a mudhop beside the player for a minute stays idle;
  ten minutes on a meadow, six motewings never leave the sky grass, three mudhops never the silt; a motewing pushed
  east crosses four tiles of water, a mudhop stops at the edge. `SavingTests` plays with two critters in the world.
- A critter that is put on ground it does not keep to wanders freely until it finds one.
- The art lab shows the critters unscored: the references' creatures are figures, and these are specks.
