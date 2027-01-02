# 0274: Wraiths, ghosts and dragons of stone

- **Status:** accepted
- **Date:** 1 January 2027
- **Adds to:** 0170 and 0171 (creatures with habits and manners), 0259 (gone and there again), 0263 (several moves), 0265 (whoever lies in wait)

## Context

The owner, 1 January 2027, 1:54: "suggesting and perfecting: regular ghost, wraith (floating cloak), gargoyle! Then we have enough for now!" It took six rounds to draw them. He said of the first ones that they were like play dough, then too dark and flat, then too grainy, and at 11:35 what it really was: "shading and details way different than other characters.. please fix this across! ... take a step back and do 10 wraiths from scratch". At 11:54 he chose: "Gargoyle 1 and 3 but fix back details (mostly wings. / Ghosts all, but fix gravedigger shovel (on front view? Looks like it disappears over face? Maybe he holds side of him? Remove patch from 1 / Wraith 1, 4, 7, 9, 10! / Show me animation films of all once fixed! Including any particles!"

## Decision

**They are made with the little folk's own kit** (`tools/mockups/little_folk.py`), in its size, its colours and its light, as the Stranger and the lantern-keeper are: `foes/wraiths.py`, `foes/ghosts.py`, `foes/stonedragons.py`. A hood is round; folds and torn hems are in the sculpture; by hand are only the eyes and the edge of a hood, a pixel broad and without a gap. The scripts for everybody before had light and grain of their own, and that, and nothing else, was what he saw each time.

**Each does one thing nobody else does, and it is what one would say of it.**

- *A wraith is a cloak with nobody in it.* To get behind somebody it falls to the floor, goes along it under them, and is filled again on the other side (`CreatureKind.Sinks`, `States/Sink.cs`; it is what its move `Behind` is). Until the last of it is down it can be struck; on the floor there is nothing of it to strike. Whoever it goes under has cold in their legs; whoever steps aside once it has made up its mind has not, and has it with its back to nobody. Struck three or four times running it lets go of itself at once (`MannerKind.SlipsAfter`), so nobody stands before one and cuts it down. Five of them: the hollow cloak; the cold flame, which throws some of itself, and that burns on where it comes down; the moth, who opens his wings, and who is as many small moths on his way; the white one, with ice; and the gleaner, whose scythe goes wide.
- *A ghost goes through rock* (`CreatureKind.Haunts`): it sees somebody through it, and in it nothing reaches it, nor does it strike. It does not stay there: unless it is just getting away it comes out where they are. The sheet goes right through somebody and on (`BlowKind.Through`). The sleepwalker is after nobody until he is struck (`LetsBe`). The grey lady keeps off, and cries out. What the gravedigger digs puts up its hands, one after another (`Feat.BoneHands`). The little one plays tag.
- *What sits at a gate is a statue* until somebody is near. Then it leaps, and the floor says where to. Struck four times it folds its wings about it and is stone again. While it is stone a blade does a fifth, and a pick three times as much (`OfStone`). The one from the roof goes up, is over somebody, and comes down.

**What is about each of them in the air is few and its own**: cold light that rises, sparks, wing dust, snow, chaff; petals; a candle's sparks; crumbs. Ghosts are seen through a little (`Mover.Clear`) and have some light of their own; in rock they are a glimmer.

**Where**: wraiths seldom and never two, in the dark of either land; ghosts in a barrow, and a few astray; dragons in the temple and in the harder rock. The cemetery, the abandoned village and the snow are to have more of them.

## Consequences

- A new wraith is a function in `wraiths.py`, a line in `Creatures.Haunts.cs`, and its air in `Scene.Foes.Wraiths.cs`.
- Whoever goes through rock needs `Airborne` while it is in it, which `Mobs.Step` sets; a state must not.
- `HauntTests` holds all of this, `HauntFilmTests` films each (`SANDBOX_SCENES=51` to `62`).
- What they leave is what others leave, for now. Something of each worth coming for is to be drawn with the owner.
