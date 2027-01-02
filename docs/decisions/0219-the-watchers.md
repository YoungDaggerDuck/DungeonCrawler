# 0219: The watchers

**Status:** withdrawn by 0260 (31 December 2026: a large place one does one thing in, once); decided, 30 December 2026 (milestone 29; how hard they are is the owner's to judge)

## Context

The owner chose them of picture 122, and did not see what torches had to do with them. They were told to him anew: they only move while one is not looking; one looks where one points.

## Decision

- **A hall of old stone, longer than it is broad** (`WatcherPlan`, a stamp of castle walls and the temple's paving), six figures down its sides, a chest at the far end. No torch has anything to do with them.
- **Whoever looks at one holds it.** One sees some 42 degrees to either side of where one points, 15 tiles far (`Watchers.Looks`). A figure that is looked at is stone, wherever it is on its way. Whatever is not looked at comes nearer, a tile at a time, and stands a moment after each. Beside somebody it needs 0.8 s unseen before it strikes; two at the most come right up, the others stand off two tiles away.
- **One's look is to be seen**: in that hall it lies on the floor before one as light does, exactly as broad as it holds (`Scene.Watchers.cs`), and the eyes of whatever it does not reach are lit.
- **Opening the chest wakes them for good**: they go nearly twice as fast from then on.
- **They never leave their hall**, and go back to where they belong once nobody is in it.
- They are no creatures: nothing harms them, and nobody walks through them. They go by whole tiles, by the way anybody would walk (`Wayfinding`), and no chance is drawn.

## Consequences

- `WatcherTests.NoneEverMovesInSomebodysSight` plays a minute and more of somebody looking about, and checks each tick.
- Where they are is saved while somebody is near; where the chest stands open, its own tile says.
