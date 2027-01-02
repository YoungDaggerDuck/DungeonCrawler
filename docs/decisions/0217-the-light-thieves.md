# 0217: The light thieves

**Status:** withdrawn, 30 December 2026. The owner, having seen them in the film: "Not a big fan of the light oeople. Remove this thing." Nothing of them is in the game any more; what follows is what they were.

## Context

"A torch of yours is gone, and a small light bobs off down the tunnel. Follow it. They do not fight. Bring them something brighter, and pick what you like from the heap." It had to be something one sees happen, not something one reads; and nothing in it may cost the player anything worth being cross about.

## Decision

**They are candles** (`tools/mockups/wick.py`), and so they hop: three shapes of one body, low as it lands and longer as it is up, and never a leg. The flame on the head is a picture of its own; the wax near it is seen through whatever light there is, since light goes through wax (`Art/WickPictures.cs`). They are nobody's enemy and no creature (`Mob`): nothing strikes them.

**One system for all their dens** (`Sim/Wicks`), one or more to a world, two on home's land. Its people are there only while the player is near, and what each does next is a number of the den, itself and the tick.

**A torch is taken while the player can see it go**: of all that stand within forty tiles of the heap with a way to it, the one some eight tiles from the player. One goes out at a time, some half a minute apart, and never within arm's length of the player; caught on the way it lets go, and runs. With nothing bright in the hand, E at the heap gives back every torch there is of the player's, and for ten hours nobody goes out.

**What they want is shown, never said**: whoever holds something bright (`WickPlan.Brightness`: an ember, a pearl; a gem; a moon pearl) is followed about by four of them, and with empty hands one sees one of them think of a stone that shines.

**For a gift three things are set out, and one may be taken**: a light, something found, and one of themselves, that would like to come along. The brighter the gift, the better all three. They wait for the answer as long as it takes. No window: what lies there says what it is to whoever stands by it.

**One that comes along lights the way** for a day to each step of brightness, carries nothing, fights nobody, and is beside the player again a moment after it was left behind.

**The way round things is looked for within 44 tiles now** (`Wayfinding.Half`, 30 before), since a torch may stand that far from the den.

## Consequences

- `WickTests` plays all of it; `SiteFolkFilmTests` scene 13 films it.
- A thing on its head puts a light thief's flame out, so whoever adds something for them to carry adds nothing to their pictures.
- `Walker` hashes where somebody is going only while they go: it is not saved while they stand.
