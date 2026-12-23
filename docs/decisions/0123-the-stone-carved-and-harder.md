# 0123. The waking stone carved, and its fight longer and harder

Status: accepted (the owner, 23 December 2026: "Do number 1 look. Then make the fight a bit harder and longer. Then this piece can be considered done I think!"). Amends 0122.

## Context

The owner chose the first of five versions of the stone (`tools/mockups/stone_versions.py`, "Carved"). The fight of 0122 was over in 40 seconds for whoever knew how, and even somebody half a second late to every
sign was never hurt in it: each trick was seen once, and forgiving.

## Decision

**The look.** A block with a coping round the grass on its top, four corner stones with a sign each, a beam of five signs over two pilasters, and the mask between them. The signs are lit while it is awake. The mask
comes off in five pieces: cracked, a corner gone, half gone, a shard over one eye, and then its own face. Freed and asleep it has its eyes shut, and smiles.

**Longer.** The mask has five pieces where it had three: one for its hands, two in the moss, two in its dark. A cuff takes six strikes of a stone pick where it took three, and never more than half of it at a time: loosened,
the hand tears itself free.

**Harder, by more to see and do, not by less time to see it.** Each trick comes a second time with something added, and what is added is shown before it strikes:

| Trick | What is added |
| --- | --- |
| Its hands | a loosened hand shakes the four tiles beside its own, whose edges burn while it aims; the other hand comes up while the first is stuck; the last one falls three times once it is loosened |
| Its moss | the second time it throws down the torches first, comes sooner, and slides hardly slower than anybody walks |
| Its hunger | the second time two lines of blocks come up at once, crossing at the player and never side by side |

Its blows are a little heavier (a hand 26, a burst 25, a block 20 of 100).

**How hard that is, measured.** `TempleFighter` can be told how long it takes to notice a sign. Ten or twenty turns of luck each:

| Who plays | Before | Now |
| --- | --- | --- |
| knows how, and is quick | 39 s, unhurt | 65 s, unhurt |
| a third of a second late, strays every third moment | 50 s, loses 14 of 100 | 80 s, loses 22 to 31 |
| half a second late, strays every second moment | 84 s, loses 26, 19 of 20 win | 112 s, loses 61, 16 of 20 win |

The first and the second are tests (`WakingTests`). A first try, longer but with more time to get out from under a hand, came out gentler than before for the slow ones; that was found only by measuring it.

## Consequences

`Waking.Pieces` and the faces of `StoneFace` go together: another number of pieces wants another face for each. `Waking.Harder` says whether a trick is at its second time. The stone is wider (`HalfWide`, `Deep`), and its
hands rest further out. Its state has no new field, so what is saved is as it was.
