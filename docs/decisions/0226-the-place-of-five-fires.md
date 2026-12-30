# 0226 · The place of five fires

Status: in the game; the owner has not seen it yet (he chose it of picture 121)
Date: 30 December 2026

## Context

Of the small places the owner chose one where a fight is as hard as one makes it. He wants "fucking amazing, engaging, interesting and interactive places! Feeling captivating and adventurous" (30 December).

## Decision

- **A round hall of old stone with five bowls of coals about a pale chest** (`Content/VigilPlan.cs`, `Sim/Vigils`). Nobody can force the chest: it has five seals, and every one of them is a fire's.
- **E lights a bowl.** Its fire runs along a channel cut into the floor to the chest and wakes a seal; and beasts step out of the flames, worse with each fire that burns: two ember slimes; three emberbacks; slimes and a cinderback; a slagback with its kin; a scorchback with its.
- **With none of them left the chest opens**, with one fire burning or with all five, and gives by how many: from torches and copper to iron, gems and the warm stone. It draws the fires into itself as it does, so it opens once. One may stop at one, light the next, or light all five at once: that is the whole of it, and it is the player's to say.
- **The beasts are creatures as any other, of ember** (`Mob.OfEmber`): in the tones of fire by their own light and dark (`Sprites.InTones`), shining; they leave nothing.
- Whoever falls or goes away lets the fires go out, and all that came of them. A burnt-out bowl has coals again after two days.

## Consequences

- The rings and channels are a ground of their own (`vigil-ring`), whose state says which part of them a tile shows, cut into the slabs that lie there (`VigilFloor.g.cs`, `TerrainPainter.Slabs.cs`).
- A burning bowl is fire: the moss along the walls draws back from it (0121).
