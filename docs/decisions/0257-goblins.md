# 0257: Goblins, one small folk everywhere

- **Status:** accepted
- **Date:** 31 December 2026
- **Adds to:** 0062, 0171 (how creatures come and fight), 0256 (how the enemies of the wide world are written down and drawn)

## Context

The owner, 31 December 2026: "like some of these goblin things too - but should look much better! Maybe they also have some camps here and there?" (16:09); "like terraria has Eskimo zombie, raincoat zombie, etc. I think it adds coherence and consistency to have some reappear across biomes! Maybe this is the goblins for us!" (16:32); of the first ones "I want them to feel a bit more like LOTR type goblins
over Nordic mythology trolls" (17:17); and of the second kind, lean and bent and long-eared, "Much better! ... rest is amazing" (17:36). They are the second kind.

And of the skeletons, once he had seen them in the game (19:57): "skeletons seem too easy! Have them hit better, faster, more accurate? Seems like the hit and face the wrong ways too often?"

## Decision

**Six trades** (`Creatures.Goblins.cs`), each with one thing to be learnt about it: the plain one runs in, hits, runs out, and laughs if it got away with it (`Ploy.Jeers`: a good moment to go after it); the archer keeps away; the brute lifts its maul with both hands, and one had better move; the witch mends whoever is hurt, or makes one furious (`Mob.Fury`), and does nothing else while there is somebody to
do it to; the runt has only a horn, which it blows once, and all of them within twenty tiles know where to (`States/Helping.cs`); the chief sits in a camp. What the witch and the runt do takes a while, is seen coming, and any hit puts them off it.

**And a dress for where it is**: of the ash, black with soot, who throws hot coals that burn where they come down; of the harder rock, with a candle on its hat and a pick; of the shore, with a crab's claw that holds one for a moment. Snow, marsh and the rest wait for those lands.

**They come in small bands** (`Spawns.Goblins.cs`), everywhere there is a roof and on the shore. They leave coins, arrows, iron, coal and ore, by who they are, and rags: two and some moss are a bandage. What they wear, they will leave too: with a pass over all that is worn, later.

**Whoever strikes from their feet strikes at where one is** (this for everybody, `Attack.Follows`): with its arm up it turns after them, and presses on if its line says so (`BlowKind.Presses`), until `SetFor` before the blow, and then it strikes to where they will be if they go on (`Leads`, for shots too). Before, the way of a blow was settled as the arm went up. Of the blows of a skeleton with a pick at somebody
who walks round it 8 of 44 met; now all do. A heavy blow is settled sooner (a third of a second), so that one can still step out from under it.

**The dead never take their eyes off one** (`MannerKind.Eyes`), come on faster, strike sooner, press on, and hardly stop when they are struck (`CreatureKind.Reels`). Two of them cost a careful hand with a stone sword some two hearts, where it was less than half of one.

## Consequences

- A walker's feet go by how far it has gone, whichever way it looks (`Scene.FoeStep`), since it may go sideways.
- `FoeTests.ABlowGoesWhereTheyAreAndNotWhereTheyWere` holds the aim. A new blow from the feet says its `SetFor`.
- `Mob.Calling` and `MobState.Calls` are for whatever one does for another; what it is, its kind says (`CallsUp`, `Mends`, `Horn`).
- Their camps are the next step (as the raven camps live, 0216).
