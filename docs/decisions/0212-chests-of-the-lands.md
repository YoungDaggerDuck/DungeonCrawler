# 0212: Chests of the lands

Date: 29 December 2026. Status: the owner's choice (18:37: "Dont think we need this many chest mechanics! ... Most are just fine, and some rarer ones can be!"), built.

## Decision

**A chest that nobody has opened looks as its land made it, and is a chest for a home underneath** (`Content/FoundChests.cs`: a line each: its look, which chest it is, what is in it, its lock). Its east tile's state says which line it is (`Tiles.SealedState`), so nothing beside the tile is kept. Opened, it is the plain chest it was all along: it can be used, taken up and carried home.

**Five just open**: oak, mossy, ember (it only looks hot), deep, golden (one in fifty). **Three rare ones have a catch**: a strongbox wants the captain's key; a moon chest opens at night alone, and its moon lights up when it will; a chest with legs runs (`Sim/Chests/Bolt.cs`): caught hold of, it gives up.

**What is in one is drawn as it is first opened**, from a hoard's lines as the shore's are (decision 0169): one treasure, ore and bars, food, things of use, coins.

## Consequences

- A lock is a word on a line (`ChestLock`). A new land's chest is a line, a picture and a hoard.
- The chest with legs is a creature while it runs and a chest while it does not: what is in it goes with it.
