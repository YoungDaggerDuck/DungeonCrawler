# 0253: Great foes have health bars

- **Status:** accepted
- **Date:** 2026-12-31
- **Changes:** 0122 (the three stones in the corner of the window), 0149 and 0152 (the skulls there): both are gone, the bar says what they said.

## Context

The owner, 30 December 2026: "Bosses should generally have health bars!" Until now the waking stone showed what binds it as three small stones in a corner, the Stranger a skull for each third of him, and the slime that ate a chest, the queen of the petal slimes and a raven captain nothing at all.

## Decision

- **A bar at the head of the window**, in the brass of the bag's window (0251): the foe's face on a round of brass (`BossArt`), its name, and the bar filled with a colour of its own.
- **It says three things**: how much is left; what the last blow took, pale for 0.4 s and then gone; and where the fight changes, a brass line across it (the Stranger's thirds, the raven king's half, where the slime tears loose). The waking stone is freed and not hurt: its bar is what binds it, in three parts, a
  cuff, the mask and a cuff, each as long as it holds.
- **It is there from when the foe is roused** until a moment after it has fallen. Whoever sleeps has none: it would tell of a surprise. Two are shown at the most, the nearer first.
- **Who is a great foe** is said on a creature's line (`CreatureKind.Boss`); a fight that is a system of its own is read in `BossBars`. It is the client's, worked out each frame from the session, and saved nowhere.
- **Notices and the name of a place** stand under the bars (`Layout.Notices`). While a chest, the board or a trade is open there are none, for those stand there; with the bag open they stay.

## Consequences

- A new great foe is `Boss = true` on its line, a face in `BossArt` (eleven rows of letters) and a line in `BossBars.Read(Mob)`; a fight with a system of its own is a method beside `ReadGulp`.
- `BossBarTests` holds that each is there when it should be, tells what is left, stands clear of all else at every size, and makes nothing new in a frame.
