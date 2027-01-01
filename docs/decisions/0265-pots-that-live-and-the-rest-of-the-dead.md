# 0265: Pots that live, an eye, and the rest of the dead

- **Status:** accepted
- **Date:** 1 January 2027
- **Adds to:** 0256 (the dead, and what a blow may leave in one), 0171 (manners)

## Context

The owner, 31 December 2026, of the creatures drawn for him to choose from: "love the "living pots"", and which: "For pots I like, 1, 2, 6, 7, 10, 11"; "Love dead miner! Very rare enemy though. / Like lantern keeper … Like dea of peeper but improve visual drastically … Same for Shroud. Same for Drowned"; "Swamp people throw triforks or attack melee! / Mummies attack melee"; and, drawn once more, "55, 56, 57 are good! / 58-62 good!", "65 and 54 good now!". Thirteen of them, and each was to be what its card had said.

## Decision

**The pots.** They stand there as pots do until somebody is within two or three tiles. A pot is fired clay: a blade slides off it (`CreatureKind.Brittle`: it takes three tenths), and a stroke or two of a pick is seven times as hard on it and cracks it (`BlowKind.Cracks`). What lives in all of them is one small dark thing, the potling, that runs once its pot is broken and is gone after nine seconds.

- *Crockling*: runs at one and butts. *Flowerpot*: hits all round with the plant. *Pile*: three on one pair of feet, and once it is broken, three. *Crab in a jar*: nips and holds.
- *The good vase* strikes nobody. It knows what it is worth and runs, by stretches, with a breath between that is longer each time (`States/Flee.cs`); caught, it is full of silver.

**The eye.** *Peeper*, in three coats, goes round one high and wide and shuts its eye before it comes: straight through, and far past. Whoever steps aside with rock behind them has it on the floor before them for a second and a half (`BlowKind.Stuns`).

**The dead.**

- *Shroud*: slow, arms before it, and then suddenly there with both fists. *Drowned*: throws its trident from afar and walks to fetch it, stabs near by.
- *Dead miner*: hears somebody through fourteen tiles of rock and digs to them, a stroke at a time, where a stone pick would (`States/Tunnel.cs`). He goes round what is harder and what somebody has built. One hears him long before one sees him, and sees him by his own lamp.
- *Lantern-keeper*: every heap of bones its light falls on gets up, as often as it falls (`Sim/Rousing.cs`). Strike the keeper and the lantern is out for four seconds, and they lie down.

**What they leave**: linen, for bandages; the trident, which is thrown and lies where it came down; a lens, of which with gold a glass eye is made, and whoever wears that sees a glint on whatever lies in wait; and now and then the keeper's lantern, which one can set down at home.

They are seen from six sides as the other dead are (0261); pots and eyes from four.

## Consequences

- Two habits are for whoever comes later: `Flees` with its stretches (and `FleesFor`, after which one is gone), and `Tunnels`.
- How often one that flees has run is kept where others keep how often they have struck; `OddTests.WhatTheyAreAtIsSaved` found that it was not saved.
- Who comes, counted in three worlds in each land: slimes and beetles are 39, 39 and 33 in a hundred (nine in ten, when the owner first played). Of all that come in mossdeep six in a hundred are pots, three are eyes; the miner and the keeper are one in four hundred each.
- Drawn by `tools/mockups/foes/living.py` (the kit), `potfolk.py`, `graves.py`, `peeper.py`, their poses `poses_more.py`; filmed by `OddFilmTests`.
