# 0275: The gleaner lives off others, and wraiths one can lose to

- **Status:** accepted
- **Date:** 1 January 2027
- **Amends:** 0274

## Context

The owner, of the films of the five wraiths: "This is fucking amazing! The "death scythe" wraith maybe give it a life drain ability too? And generally make all wraiths substantially harder, hitting more often etc.!" And of the rootlings: "beets running away to the right
specifically just a tiny bit too dark toned, please fix!"

Measured, somebody in bronze lost half a heart to a wraith and had it down in five seconds; one that was only walked away from made ready to strike every three to four seconds.

## Decision

- **What his scythe takes is his** (`BlowKind.Drains`): a share of every harm it does goes to whoever struck. One sees it: a heart comes out of whoever was struck, flies to him in a bow, and lights him as it gets there.
- **And he need not come near for it** (`BlowKind.Reaps`, `States/Reap.cs`). He sets down his scythe and holds out a hand. A ring fills on the floor; then whoever is within it loses a little every quarter of a second, whatever they wear, is drawn nearer, and all of it goes to him. It ends as soon as
  they are out of the ring or behind rock, and **any blow he takes makes him let go**. So whoever keeps off has to come, and whoever comes has the scythe.
- **Each of the others has one more thing it does.** The hollow cloak comes right through one with both sleeves before it. The cold flame leaves fire along the floor where it slides, and throws three at once. The moth cloak goes through one up to three times running, and as it is moths they bite. The white cloak throws
  five icicles for three, and where it comes up out of the floor ice breaks out of it all round.
- **They are faster, rest half as long, and last longer.** One makes ready every 1.3 to 1.8 seconds now with somebody who stands there, where it was 2 to 3.2. Of ten hearts one costs somebody in bronze about three, a careless one up to eight; somebody in copper five to seven; the gleaner more than ten in bronze, and seven to
  nine in iron: there is one of him about at the most, seldom, and nobody has to fight him. `MannerTests.HowHardAWraithIs` measures it by metals (`SANDBOX_MEASURE=1`).
- **Whoever walks to the right had the sun behind them**: of the rootlings all that was seen of them then lay in the shade. `living.shot` takes some light from the other side for such a picture (`fill`), as much as makes it as bright as the one from the front.

## Consequences

- Harm that comes again and again and is in somebody already (`Hit.Slight` and `Within`) only reddens them, or they would be white all the while.
- A ring on the floor in the colour of hearts (`ArtLibrary.Takes`) means: somebody draws on whoever is within it. It is to mean nothing else.
- The raise in harm is meant for somebody in metal: in nothing but cloth a wraith kills in seconds. They come seldom, and one can walk away from each but the moth.
