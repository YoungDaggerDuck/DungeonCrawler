# 0247 Five things that shoot which there is only one of

Status: accepted
Date: 2026-12-31
Adds to 0168, 0198, 0236 and 0238.

## Context

Twelve wands and ranged weapons were drawn, four ways each (pictures 172 to 175). The owner chose five on 30 December: "Other weapons 7B 8C 9A 10C 12A. All the rest and all wands need heavy rework." Of their looks he said: "Nice weapons! Only in hand when using like sword! Maybe a tad smaller!"; and of what one of them did,
a web that stayed on the floor: "Remove web from spider bow."

## Decision

Each does one plain thing no other does, and is found in one place.

- **Blackbeak**, a crossbow of black iron. Its bolt takes whoever it meets along, up to seven tiles, and nails them to the rock it brings them to, where they hang for a moment (`ShotKind.Nails`, `Carries`, `Against`; `Sim/Flight.Nails.cs`). Whoever is `Steady` is only shoved; whoever dies of it lets it fly on. One of the first three raven captains has it, the
  third for certain (`Camps.CaptainFell`).
- **The moonbow** is held to be drawn (`ItemKind.FullAfter`, `FullShot`; `Sim/Player.Draws.cs`): let go early it looses a small arrow of light, drawn full a moth that goes through everybody. In a chest that opens at night.
- **The skimmer**, a plate off the old shell, is thrown, leaps from one to the next and off rock, and comes home over everything (`Skips`, `SkipsFar`; `Sim/Flight.Skips.cs`). It comes loose the first time the old shell has walked somewhere.
- **Paper cranes** are let go, three of them, and circle their owner until somebody comes near; then they dive, one by one, and unfold in light (`Sim/Kit/Kit.Cranes.cs`). The old man of the Blushgrove folds them while the second cup of tea draws.
- **The weaver's bow** looses an arrow with silk on it, which winds round the legs of whoever it hits: for a while they can only crawl (`Binds`; `Mob.BoundFor`). Nothing of it lies on the ground. In a chest that has legs.

They are seen in the hand only while they are used, a third smaller than they were drawn at first, and lit as the swords are: reliefs (`Art/ShooterArt.cs`, `ShooterDrawings.g.cs`, written by `tools/mockups/export_shooters.py`).

## Consequences

- What is under way (who hangs on a bolt, who is bound, the cranes in the air, how long a bow has been drawn) is saved and hashed; `ShooterTests` holds what each does, `ShooterFilmTests` films each in a fight.
- The seven others and all wands are begun again, looks and what they do, once the owner has the time to choose.
