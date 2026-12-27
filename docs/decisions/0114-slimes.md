# 0114. Five slimes: they go by hops, and each has a trick of its own

Status: accepted (the owner's choice, 22 December 2026); the numbers are proposed, the owner's to judge by feel. Adds to guide §8.5
and §8.6, and to decisions 0049, 0062 and 0074.

## Context

The owner: "Next up let's focus on a few enemis and what they can do! Try to work on some different slime enemies". Of the eight
drawn and filmed (`tools/mockups/slimes.py`, `look_slimes.py`) they liked five: "I really like moss slime puddle slime, petal slime,
ember slime, bone slime!", and of our own drawing beside a pack licensed to them, "ours were as good! Maybe go back closer to ours -
just improve a little!" Then: "fix eyes on the magma slime though (dont like the squares around it!) ... Then implement". Until now
one kind of creature was hostile, in two colours: it walked up and bit.

## Decision

**They go by hops** (`CreatureKind.Hops`, `HopKind`, `Hopping`). A state pushes as it always has; a hopper turns the push into a squat, a
flight and a rest, and gets anywhere only in the air, at the speed that makes the whole hop as fast as its line says. Where in its
hop it is, is the creature's own, saved and hashed (`Mob.Hop`).

**Each has one trick, and each trick has an answer.** All of it is data on a line, so another creature may have it:

| slime | where | what it does | how it is beaten |
|---|---|---|---|
| moss | the hollows, mossdeep | squats, then leaps to where the player was; hits all round where it lands (`Leaps`, `Round`) | step aside as it leaves the ground; it lands flat |
| puddle | the hollows, mossdeep | lies as a puddle (`Hides`), leads whoever walks by, takes them in and squeezes (`Swallows`, `Hold`) | see it bubble, or its eyes; three blows from inside open it |
| petal | broad meadows | killed, it is two (`Splits`), thrown to either side | each half dies of one blow of a sword |
| ember | cinderways | leaves fire where it lands (`Burns`, `Fires`), and by the player swells for a second and blows itself up (`Ends`) | kill it first, for its embers, or get two tiles away |
| bone | barrows, and far out in the hollows | spits its skull, which goes eight tiles and comes home (`Shoots`, `ShotKind.Returns`) | while the skull is out it is blind and is hurt twice as much |

- **Held, the player goes nowhere** (`Player.SwallowedBy`, saved and hashed): they may strike, whichever way they aim, and nothing else.
  They are let go after three blows, five seconds, or its death. The owner was asked how one should get out and had not said; this
  is the nearest to "hit it from inside", and costs about a third of full health if nothing is done.
- **Fire** is a list of the session's, hashed and, as shots are, not saved (0024): each is gone in moments. Its harm gives no moment of
  safety (`Hit.Slight`), or standing in a fire would keep off the blast that lit it.
- **A blow finds what is on top of the one who strikes** whichever way they strike (`Fighting.OnTop`): a slime comes down on the player.
- **What they leave**: gel, which makes torches with wood as moss does; an ember, which makes three; a small petal slime, its bloom.
- **Drawn as the mock-ups are, pixel for pixel** (`SlimeArt`, three files): one body of any width and height in six tones, painted when first
  wanted, in 22 poses, five faces and four ticks. Which pose shows is read from the creature (`Scene.Slimes.cs`); nothing is kept. The
  glint in their eyes is lit, the ember is a light that grows as it swells, its fires are lights, and the skull shines.
- **Where they come** (`Spawns`): lines like any other. Generation is as it was: a barrow's guardians are still mossbacks, and bone slimes
  come there of themselves.

**No dark ring round them** (the owner, 27 December 2026: "Please reduce harsh outline of slimes - this is more in line with other mobs in our revised style!!"). The rim of a slime is its own jelly, shaded by where it faces: lighter up and to the left, a tone deeper down and to the right (`SlimeArt.RimAt`), as the backs and the people are.

## Consequences

The glowcap slime, the geode slime and the mother wait in the mock-ups ("So dont just forget these!"). A creature that leaps,
splits, burns or shoots is a line of the table and a look. The simulation's `MobState` has one more, `Hold`. The pack the owner has a
licence for is not used and not in this repository, which is public.
