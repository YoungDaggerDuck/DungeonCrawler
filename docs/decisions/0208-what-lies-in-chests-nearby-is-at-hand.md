# 0208: What lies in chests nearby is at hand

Date: 29 December 2026. Status: built, seen by the owner ("This is amazing!"). Adds to 0036 (a making is an order) and 0207.

## Context

With a row of chests at home, most of coming back is sorting. The owner was told of two helpers for that, to be built unless he said no.

## Decision

**Put away.** While a chest that holds something stands within fourteen tiles (`Chests.Nearby`), the bag has a button for it, and Q does the same: what lies in the bag's three rows goes into the chests that hold some of the same already, the nearest first. What none of them has stays, and so do the hotbar and what is worn. A chest nobody has opened is no chest of one's own and is left alone.

**Making takes from chests too.** What a recipe needs and the bag has too little of comes out of the chests within the same fourteen tiles, the bag's first. A little chest beside a number says that it does.

**It is seen.** Each thing flies, one a moment after the other, and the lids of the chests it goes into or comes from go up and shut again of themselves. That is told by the simulation (`Tossed`) and shown by the client; nothing waits for it.

## Consequences

- Both are orders, shown by the preview as every other is.
- A chest's lid that went up for something is saved with it (`fed`), so that none stays open.
- Fourteen tiles is proposed, the owner's to judge. An idea for later: a chest's logo as a rule for what goes into it.
