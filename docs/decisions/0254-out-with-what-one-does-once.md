# 0254: Out with what one does once, and creatures leave something worth coming for

- **Status:** accepted: the owner's word
- **Date:** 2026-12-31
- **Changes:** withdraws 0227 (the house of yesterday), 0226 and 0240 (the place of five fires); 0238 (where one of the twelve swords is found, and its name).

## Context

The owner, 31 December 2026: "games like terraria have limited 'one-off' world structures. Eg you go here - do one thing, then it's basically useless", and: "I know core keeper has some 'one-off' puzzles and other scenes. This is nice and all, but I think I like terraria's style more! So maybe the 'house of yesterday'
and the 'five fires' also have to go. Potentially more."

## Decision

- **A place is worth finding because of what lives there, grows there and drops there**, so that it is worth coming back to. That is the rule every small place is judged by from now on; a trick that is played once is not a reason to have a place.
- **The house of yesterday and the place of five fires are gone**: their rules, their tiles, their pictures, their sounds and what the hermit said of them. The scripts that drew them stay among the mock-ups (`tools/mockups/yesterday.py`, `vigil.py`).
- **Creatures leave something worth coming for** (`Sim/Spoils`): a creature's line may name a `Treasure` and how rare it is, one in so many of them (`TreasureOneIn`, never more than a hundred). How often it was in vain is counted for each kind and saved, and whoever has had no luck twice as often has it with the next for certain.
  What there is only one of in a world is left once.
- **The sword of the fifth fire is the Last Ember now**, and one scorchback in twelve of the Cinderways has it.

## Consequences

- What was only in those two chests (none of it was) would have needed another place: `EveryTreasureIsAThingAndIsNotTooRare` and the tests of the hoards hold that whatever is named is there.
- A new creature is worth a treasure of its own: a line, no code.
- Generation is version 314.
