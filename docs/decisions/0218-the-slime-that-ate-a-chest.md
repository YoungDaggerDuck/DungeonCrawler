# 0218: The slime that ate a chest

**Status:** decided, 29 December 2026 (milestone 29; how hard it is and what it gives are proposed, the owner's to judge)

## Context

The owner chose it of picture 120 (29 December): "It sleeps, and you can see what is in it. Burst it, and all of it comes out, in a great many small slimes." It is a place with one great thing in it and a fight that is a fight of its own, not another creature that comes at one.

## Decision

- **It is tiles, and a system over them** (`Sim/Gulps`), as the waking stone is. `gulp` and `gulp-side` stop feet and are not drawn; the state of the middle one says how much of its supper it has spat already, and stays so for good. `GulpState` is there only while somebody is near one that has been woken or could be; it is saved (`gulp` in `world.json`) and hashed.
- **It cannot move, for it is too full.** What it does follows from that: struck, it wakes, and spits its supper at whoever did it, a thing at a time, in the order one sees it hang there: coins, a boot, a sword, the bones of a fish, a skull. Whatever is a thing lies there then for whoever wants it. After that it spits itself.
  Where a thing comes down is shown on the floor for all the time it is in the air (0.95 s), and it is aimed a little ahead of whoever keeps walking. Whoever stands right by it for more than a second it lands on: it draws itself up for 0.9 s first.
- **Small ones come off it** as it grows less, four times, and six more as it bursts: `slimelet`, the smallest slime there is, which shines as it did.
- **Burst, it leaves the chest**, whole, where it was; what it had not spat; and its jelly, which lies about and shines for half a minute (the client's alone).
- **Left alone it falls asleep and is whole again**, but what it has spat stays spat.
- **It is drawn in parts** (`tools/mockups/gulp.py`): its body in ten shapes with nothing in it, the light on its skin, each thing that hangs in it, its faces. So what is spat is gone from it, and what is left swings as it is struck. It has no dark rim (the owner's word on slimes).

## Consequences

- It stands once near home, in Mossdeep, and in one plot of twenty-four of that land farther out.
- Measured with `GulpFighter`, who fights by what can be seen (`SANDBOX_MEASURE=1`): with a stone sword and no armour some 4 to 5 hearts and half a minute, with a bronze one 1 to 2 hearts and twenty seconds.
- A shot flies over its tiles and hits it, since they are low.
