# 0121. Moss draws back from fire, and the way up shows it

Status: accepted (the owner's asking, 22 December 2026: "have a pathway to the ruins giving hints about torches removing moss (not like in text, but showcasing)"). The numbers are proposed.

## Context

The fight turns on moss drawing back from a torch. Whoever comes to it must have seen that happen. The owner asked that they be shown, on the way there, with no word.

## Decision

**Moss is a layer over a floor** (`moss-carpet`), as boards are, never a ground. Its state holds two numbers from 0 to 6: how far it has grown, and how far it would grow if nothing
kept it back. The nearest fire decides (`Moss.Kept`): within two tiles none at all, then a little more with every ring, and past three and a half as much as it likes. Only **fire** does it
(`TileKind.Fire`: a torch, a lamp with a flame in it), not light: the temple's own blue lamps stand in deep moss, and so may a glowcap.

**It moves by itself** (`Overgrowth`, ten beats a second, a little farther round the player than a window shows): back a step a beat, in again a step in seven. So setting a torch down clears a ring in a
second, and taking it up is slow to close. It is what a tile's state says, so it is saved and hashed as every tile is, and it looks at no clock but the tick.

**A thicket** (`moss-thicket`) is moss heaped in a way. No tool clears it. Kept back below half it lies flat and is walked over; grown again it closes, but never on anybody. It shines a very little, so that
what bars the way is seen in the dark.

**It is drawn apart from the ground** (`MossCover`, `MossArt`), eased between steps, since a floor is baked and moss moves.

**The way up shows it three times**, each asking a little more than the last:

1. A torch burns in deep moss, a ring of bare stone round it. (See: there is none by the fire.)
2. A lamp is failing. Each time it flares the moss draws back, each time it dies the moss creeps in. (See: the fire does it.) Out, its embers light the moss as it comes, and are no fire to it.
3. Moss chokes the way. Beside it stand a lamp long out and a pot of torches. (Do it.) A torch set down, and the way opens.

Nothing else on the way needs doing, and somebody who brings their own torches may walk through.

## Consequences

A torch is a tool in this biome and not only a light. Moss may be laid anywhere a structure names it; wild moss that spreads is not made. A torch taken away behind the player closes the thicket: they can
always set another, and `MossTests` holds that nobody is shut in one.
