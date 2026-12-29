# 0198: Shooting with a bow

Status: accepted (29 December 2026; the owner: "Bow animation is off and backwards"; and of what was made of it: "New bow animation good! Looks like wood/bow stretches more than the string though! Have string stretch more and wood only a tiny bit")

## Context

A bow was one picture held out for a third of a second, its string to the enemy and its belly to the archer, and only drawn when shot. And whoever walks looked where they walk, every tick (`Player.Walks`), so one who backed off and shot had their back to what they shot at, the bow behind them.

## Decision

**One faces what one is at until it is done**, whichever way one walks meanwhile (`Player.Busy`): a blow, a bow, a pick, a wand. With what is pointed one turns as one aims. Walking the other way than one looks, one's steps go backwards.

**The bow points where one aims**, one of sixteen ways, and the archer with it: ten poses more in the sculpture (`tools/mockups/explorer.py`: `Nock`, `Aim`, five to a side), both arms along the arrow's line, the fore hand on the grip and the other at the string. **The string does the stretching**: from 5.4 pixels behind the grip to 11 (`STRING`, `DRAWN` there; `ToolArt.StringRests`, `StringDrawn` here), and the wood's tips give one.

**In time** (`Scene.BowAt`): the arrow goes the moment one asks for it, as it always did, so what is seen first is the end of a draw. The string flies, trembles a pixel past where it rests, and is still. If the button is held an arrow is laid on it (from 0.42 of the wait to the next) and drawn (from 0.70), so that the next goes from a drawn bow. If not, the bow is put away after 0.3 seconds.

**The arrow leaves from the bow** (`Scene.FromTheBow`): in the simulation it starts in the middle of whoever shot it, and it is drawn on the bow's own line, coming over to its own within some four tiles. An arrow has sixteen ways too now, and a head of what its bow is of.

## Consequences

- Nothing of what a bow does has changed: how often, how far, how hard, where the arrow goes. Which way somebody looks after they struck while walking has, and that is saved and hashed as it was.
- The figure has ten poses more to a side; all that were there are the same to the pixel (`FigureLayersTests`).
- `BowTests` plays all sixteen ways and holds that the string gives five pixels or more, and the wood one at the most.
