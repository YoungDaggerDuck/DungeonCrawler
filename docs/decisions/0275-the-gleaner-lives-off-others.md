# 0275: The gleaner lives off others, and wraiths one can lose to

- **Status:** accepted
- **Date:** 1 January 2027
- **Amends:** 0274

## Context

The owner, of the films of the five wraiths: "This is fucking amazing! The "death scythe" wraith maybe give it a life drain ability too? And generally make all wraiths substantially harder, hitting more often etc.!" And of the rootlings: "beets running away to the right
specifically just a tiny bit too dark toned, please fix!"

And of the film of what came of it: "No circle for life drain attack! Just a green thread attaching to the player sucking hp. Otherwise amazing! What is the pellet attack from fire wraith? I dont like that! Rest is fine though!"

Measured, somebody in bronze lost half a heart to a wraith and had it down in five seconds; one that was only walked away from made ready to strike every three to four seconds.

## Decision

- **What his scythe takes is his** (`BlowKind.Drains`): a share of every harm it does goes to whoever struck. One sees it: three green drops leave whoever was struck and go to him, and light him as they get there.
- **And he need not come near for it** (`BlowKind.Reaps`, `States/Reap.cs`). He holds out a hand, and something green gathers in it. A thread goes out of it (`Throws`, a sixth of a second), and whoever is near enough then has it in them: they lose a little every quarter of a second, whatever they
  wear, are drawn nearer, and all of it goes to him, along the thread. It stretches some way (`Stretches`) and is drawn thin as it does, so one sees it is about to part; it parts if it is stretched too far or rock comes between, and **any blow he takes makes him let go**. So whoever keeps off has to
  come, and whoever comes has the scythe. At first there was a ring on the floor that said how far he reached, and hearts that flew: too much for one thing. The thread says it all, and nothing of it lies on the floor.
- **Each of the others has one more thing it does.** The hollow cloak comes right through one with both sleeves before it. The cold flame leaves fire along the floor where it slides. (For a day it also threw three small ones at once; nobody had drawn them, so they were seen as plain pellets. They are out: it throws its one flame, which burns on where it comes down.) The moth cloak goes through one up to three times running, and as it is moths they bite. The white cloak throws
  five icicles for three, and where it comes up out of the floor ice breaks out of it all round.
- **They are faster, rest half as long, and last longer.** One makes ready every 1.3 to 1.8 seconds now with somebody who stands there, where it was 2 to 3.2. Of ten hearts one costs somebody in bronze about three, a careless one up to eight; somebody in copper five to seven; the gleaner more than ten in bronze, and seven to
  nine in iron: there is one of him about at the most, seldom, and nobody has to fight him. `MannerTests.HowHardAWraithIs` measures it by metals (`SANDBOX_MEASURE=1`).
- **Whoever walks to the right had the sun behind them**: of the rootlings all that was seen of them then lay in the shade. `living.shot` takes some light from the other side for such a picture (`fill`), as much as makes it as bright as the one from the front.

## Consequences

- Harm that comes again and again and is in somebody already (`Hit.Slight` and `Within`) only reddens them, or they would be white all the while.
- Bright green that goes from one to another means life: nothing else is to be drawn so.
- A shot with no picture of its own is drawn as a plain ball, and nothing says so: look at each new one in a film before it is shown to anybody.
- The raise in harm is meant for somebody in metal: in nothing but cloth a wraith kills in seconds. They come seldom, and one can walk away from each but the moth.
