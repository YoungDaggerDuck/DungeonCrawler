# 0116. A tool turns round the hand, and nothing is drawn after it

Status: accepted (the owner's word, 22 December 2026). Amends 0113.

## Context

0113 drew a blow as three pictures and a white crescent along the blade's path. The owner: "plaese remove "swing" swoosh from items -
like terraria!"

## Decision

- **No crescent.** `SlashArt`, `BlowKind.Sweeps` and the three pictures of a blow (`Doing`) are gone.
- **The tool itself swings**: its picture is turned round the hand, sixteen ways (`ToolArt.Turned`), through nine places from over the
  shoulder to down in front, quick at first and slower as it comes down (`Scene.ArmOf`), in the time the tool's own swing takes, 0.4 s at
  most. It is turned from a copy four times as large with its corners smoothed, so it stays crisp at every angle and has no pixel
  half there.
- **The tool is a thing of its own in the scene** (`Mover`, the player's `Order`, `Id` 1), a hair in front of the figure or behind it; the figure
  on its frame of 32 by 32 has only its arm following the hand (`FigureArt.Blows.cs`). A bow points where the player aims.

## Consequences

0113's "never turned round" no longer holds: a turned tool is not the owner's pixels one for one, but it is their tool, and in the
slot and on the ground it still is pixel for pixel. A new tool needs its picture alone, and swings.
