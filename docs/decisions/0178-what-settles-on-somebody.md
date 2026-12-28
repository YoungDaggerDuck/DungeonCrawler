# 0178: What settles on somebody

Status: accepted (the owner's asking, 27 December 2026); how much lies there, and for how long, is his to judge by eye. Adds to 0101 and 0175.

## Context

The owner, of the ash in the silver meadow: "Not sure how we best do 'as in hair' so it would also work on hats, armor sets, etc. and ideally wear off gradually walking up to eg 20 steps outside ashy grass! Maybe we have some maps of hats, hair, etc. where ash, snow, etc. can go? Help me structure a scalable and robust and efficient approach!" And then: "do we really need a sheet with ash on all? Or can we do this by 'physics' and calculate it so we don't have to do gazillion drawing as armor sets increase etc.?"

## Decision

**Nobody draws it. Where it lies is worked out from the finished figure** (`Art/Settling/`).

- Every pixel of the explorer knows how near us it lies (0177), and that and its place on the screen is its place in the world: how high it is and how far back. From its neighbours follows which way it faces. **Something lies where it is flat and where nothing is above it** (`SettleMap`): on a brim and not under it, on shoulders and not on a face, on a pack's top. A hat made next year has it from the day it is made.
- **A beast or a rabbit has only its picture**, and there it is told from the outline: the farther down from its top in its own column, the steeper.
- Every place where it can lie has a rank, the flattest first, in patches. The ranks are spread evenly, so each step that takes some off takes as much as the last.
- **What settles is a line in a table** (`SettleKinds`): its tones, how fast it comes, how it goes, how flat a place must be, how broad its patches are. In the game there is ash. Snow, petals, sand and pollen are lines too, to be looked at, and fall nowhere yet.

**How much lies on whom goes by steps and by nothing else** (`Life/Settlings.cs`): fourteen steps in silver grass and one has all there is to have, twenty steps outside and it is gone, and whoever stands still keeps what they have. A blow shakes a good part of it off at once. One kind lies on one body at a time. What goes is seen to fall: the flakes in the air are the very pixels that were there.

It lies on the player, on a friend who goes with them, on beasts and on animals.

**It is the client's alone**, as birds are: it decides nothing, so it is neither saved nor hashed. Should a land ever make somebody cold, the amount moves into the simulation and what is seen of it stays as it is.

## Consequences

- It is painted as a picture of its own that is laid over the figure's, so nothing else that is done with a figure (a flash, a tint, a shadow) has to know of it. A picture takes some 0.01 ms to paint; ninety-six are kept, whoever they are of.
- `SettlingTests` paints it on every hat and coat (`build/shots/settles/ash.png`), and holds that a face stays clean, that nothing crawls over anybody as they walk, and that it is gone after twenty steps.
- A new land that throws something up is a line in `SettleKinds` and one in `ThrownUpBy`.
