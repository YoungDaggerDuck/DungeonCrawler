# 0229 The old shell: a hill that gets up, and goes where nobody has been

- Status: accepted (the place is the owner's choice: picture 124, "Feed the mossy hill glowcaps, and it stands up. It walks off through the rock and leaves a tunnel behind it. Follow it: it knows a place"; how it looks as a sculpture and that one can ride it are ours, for him to judge)
- Date: 30 December 2026

## Context

The one place of the owner's choice that is no place but a journey. It needs a beast as large as a house that belongs to the approved ones, a way through the rock that breaks nothing it should not, and somewhere worth going.

## Decision

- **It is a sculpture**, made as the backs are (`tools/mockups/oldshell.py`, with `mossback.py`'s sun, tones and rule for a walk: a body that moves, painted once as it stands), from four sides: asleep, breathing, waking, up, and six steps. Packed as they are (`OldShellDrawings.g.cs`, `OldShellPictures`).
- **Three mushrooms wake it** (or moss, or a bounce cap). E takes one up on to its back, and down again; nobody reaches whoever is up there. Whoever would rather walk follows it: it waits when they fall behind.
- **It goes to the nearest place the player has not found**, of those there is one or two of near home and the hermit has a word for, from 48 tiles off on, so that it is a journey: 20 to 45 seconds. It thinks out its way a leg at a time, as far as the world is there (`OldShells.Way.cs`): the shortest one, rock being hardly any hindrance.
- **It breaks what a stone pick breaks and nothing harder**, so it opens neither the band round home nor the masses' harder layers. It goes round water, every place but its goal, and whatever anybody has built. Ore falls out of what it breaks. Its tunnel stays: three tiles high, four broad, a little rubble in it.
- Where it comes it digs itself room, lies down and is a hill again. In two days it is hungry, and knows another place. With none left to show it goes nowhere.

## Consequences

- `Player.CarriedUp` says that somebody is out of reach.
- A structure is still reached by walking and digging without it; it only shows the way.
- The search of a leg is some 5,000 places at the most, once in ten or twenty seconds.
