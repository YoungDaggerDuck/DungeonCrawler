# The waking stone: the fight in the temple, as rules

*A proposal for the owner, filmed on 22 December 2026 (`tools/mockups/film_sanctuary.py`), and accepted that evening ("This is fucking amazing! ... Then implement!"). It is in the game since
milestone 19: `docs/decisions/0122-the-waking-stone.md` says what was built, and `docs/work/m19-temple/` how.*

**What it is.** A block of the temple itself, with grass and a flower grown on it. People woke it once, grew afraid, and bound it: a mask of pale stone on its face
and a cuff on each hand. **It is never hurt. It is freed**: its "health" is those three stones, and the tool that breaks them is the pick. The corner of the screen
shows the stones, not a bar.

**Why it is this game's fight.** It is played with what the player does all day: walk, dig, place a torch. Each trick turns on whole tiles.

| | What it does | How it is seen coming | The answer |
|---|---|---|---|
| **1 Its hands** | A hand hangs over you, then falls on one tile and sticks. The slab breaks, and moss grows from there. | The sign on top of the hand burns. A square of shade, a tile across, follows you and darkens before it falls. | Step off that tile, then mine the cuff: three blows. The other hand is faster and strikes twice. With both gone it bows, and the mask is in reach. |
| **2 Its moss** | It sinks, moss spreads over the floor, and it slides wherever moss grows. It bursts up under you. | A square hump with a flower on it, and the moss heaving round it. | Moss draws back three tiles from a torch. Cut it off with torches (or dig the moss up) and it is stranded, and bows. |
| **3 Its hunger** | It drinks every light, the daylight too. The floor's own blocks shoot up in lines across the lock, and sink again. | Two signs of the lock flash, and the edges of the tiles between them burn. | Stand off the line. Then set a torch down: it comes hopping to drink it. Be beside it. |
| **Free** | The mask breaks. The day comes back and the moss flowers. | | It goes home and sleeps, and stays. |

**Again.** Carve a new mask (stone, moss, blossoms) and lay it in the dish on the altar. It wakes, a little stronger each time.

**Pieces to build, in order**: the temple as a structure of generation; a floor that breaks and moss that spreads and draws back from light, a number to a tile each;
its hands as bodies of their own (what sticks, what is mined); a body that goes only where a kind of ground is; the lock's signs and the blocks between them; the
lights going out; the mask. Everything of it is state that is saved and hashed.

**How it came to this.** The fight was filmed first with the Moss Mother, a creature under antlers and moss (`film_temple.py`, `mother.py`). The owner: "I REALLY
love how creative the boss fight is! But not quite a fan of the look of the boss", nor of the roots that broke through the floor. After five richly drawn ones
(`bosses.py`) they asked for "a simpler boss design", and of four (`simple_bosses.py`) said "the 'square' boss looks nice for now". So the boss is the stone, and
blocks come up where roots did.

**Theirs to say**: how hard it is; what it gives (proposed: a crown of glowcaps that lights the dark round whoever wears it, and a chest behind the altar that opens
when it is free); whether it fights again as asked for above; its name.
