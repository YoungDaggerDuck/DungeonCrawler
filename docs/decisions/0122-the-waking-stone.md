# 0122. The waking stone: a fight with whole tiles, that is won with a pick and a torch

Status: accepted (the owner's word on the film, 22 December 2026), amended by 0123 (its look, five pieces of mask, how hard it is). What it gives, what its offering costs, and its name are proposed, the owner's to judge.

## Context

The owner asked for a fight that is "super unique and engaging", chose the square stone, and on the film of it: "This is fucking amazing!" The rules it was filmed with are in
`docs/work/m18-tiles/temple-fight.md`.

## Decision

**It is not a creature.** A creature is a body with states that is hurt (0086, 0114). This is a set piece that takes over a room: hands of its own, a body that goes only where moss
grows, blocks that come up, light that goes out. So it is a system of the session (`Game.Sim`'s `Waking`, four partial files by trick) with one state (`WakingState`), and that state is there only
while it is awake. Asleep or free it is tiles, and costs nothing.

**It is never hurt, it is freed.** Two cuffs and a mask in pieces (three here, five since 0123) hold it; only a pick that is a match for stone breaks them (the hardness of stone, 81: a stone pick). The corner of the screen
shows those stones and no bar.

| Trick | What is seen | What answers it |
| --- | --- | --- |
| Its hands | the sign on a hand burns, a square of shade follows the player and darkens, then the hand falls on that tile and sticks | step off; mine the cuff |
| Its moss | it goes down, moss spreads, and it slides wherever moss is deep, and bursts up under the player | a torch: with no moss over it it is stranded, and bows |
| Its hunger | it drinks every light, the day too; two signs of the lock flash and the blocks between them come up | stand off the line; set a torch down: it comes for the fire, and bows to drink |

A piece of the mask comes off at each bow, however hard the blow, so nobody skips a trick. Whoever knew how was done in 40 seconds, hardly hurt (`TempleFighter`, over ten turns of luck); 0123 made it longer and harder.

**It can be left.** Dead or 23 tiles away, it sleeps again as it was and every torch it drank burns; the slabs it broke stay broken.

**It gives** (proposed): flowers in the moss, and the coffer behind the altar opens. The first time a crown of glowcaps lies in it, which lights the dark three tiles round its wearer; every time some embers and blossoms, and
from the second time a dozen temple walls, to build with.

**Again.** An altar mask (twelve stone, six moss, two blooms, at a workbench) laid on the altar binds it and shuts the coffer. Each time it is a tenth quicker, half as quick again at the most.

**It has a song** (`Music.Waking.cs`; a first try, the owner's to judge): heard while it is awake, in C minor on the notes the signs of its lock ring, a drum and a bass going by three, three and two. As the mask breaks it falls
silent, and the bells of the freeing are the same notes turned to E flat. Then daylight's song comes back.

**Saved in the middle of it, it plays on** (`waking` in `world.json`, in the world's hash). Nothing comes of itself while it is awake.

## Consequences

Whatever is seen or heard of it is told by one event (`Waking.Told`) with a kind and a place. A second set piece of this sort should share what is general here (told moments, bindings in the corner, light drunk) when
it comes, and not before.
