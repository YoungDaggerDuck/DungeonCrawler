# 0019: A first area: the plan, chunks made as they are needed, a start room, and golden worlds

- **Status:** accepted; the shape of the cave and the start room are the owner's to change once they have played
- **Date:** 2026-12-10

## Context

Milestone 7 is the guide's build step 7 without saves (§8.8; the brief leaves saving and the endless world for
later): a cave from a seed, about 200 × 200 tiles, made chunk by chunk, with golden hashes. It is also the
last piece of the first playable, which is to be played from `--seed 1`.

## Decision

**Two levels**, as the guide's [new] design has them.

- **The plan** (`Game.Gen.Plan`) is made once from the seed. It holds the chambers, the passages that join
  them, the creatures and the torches, as lists.
  - Chambers are chosen by cost, as §8.8 says: one candidate to a square of a jittered grid, a cost that
    prefers a ring half way out, a little noise to break ties, and a sort with a stated order for ties.
  - Each chamber is joined to the nearest thing already joined (a door of the start room, or a chamber) by a
    passage with one bend. So every chamber can be walked to. A passage is never planned through the start
    room, whose walls would cut it: the other bend is tried, then the next nearest thing.
  - Each part (chambers, passages, what lives there) draws from a generator of its own, seeded from the
    world's seed and the part's number, so a part added later leaves the earlier ones as they were.
  - No sine, cosine or power is taken anywhere in generation, and every sum that decides a tile is of whole
    numbers or of `+ − × ÷` and square roots on doubles, which give the same bits on every machine.
- **A chunk** (`ChunkGen.Make`) is a pure function of the plan and its place: noise by position for the
  cave's own rock and pockets, then the plan's chambers and passages, then a few pits, then the start room.
  Nothing is carried from one chunk to the next.

**The lists live in the plan, not in the world.** The guide says to record what generation places "as lists
in the world". Our world is made piece by piece and the plan exists before any piece, so the plan is where the
lists are whole from the start; the session holds the plan (`session.Generation.Plan`). `Worlds` is also below
`Gen` in the layers and could not name a chamber. The rule is kept: the simulation asks a list and never
searches the tiles.

**The first area** is a disc of 96 tiles round the centre (192 across, the brief's "about 200"). Beyond it is
solid stone, which no pick yet made can dig, so the area is closed by the game's own rules and not by an
edge: chunks out there are still made as the player comes near, and are stone. A chunk is our 16 × 16 tiles
(the guide's model makes pieces of 64 × 64; the baked chunk has been 16 since milestone 3, and one size for
both keeps "a chunk" one thing).

**Made as it is needed** (`Sim/Generation`). A new game makes the chunks within three of the player's at
once. After that, when the player enters another chunk, the chunks next to theirs are made at once and the
rest two to a tick, nearest first, in a set order. What the plan says lives in a chunk is put there when it
is made, once. The queue is where a chunk made on a worker thread would be handed over (§8.8); no thread is
used yet, since a chunk takes a third of a millisecond.

**The start room** (`Gen/StartRoom`) is a set piece written as text and stamped in by each chunk it touches.
It is a torch-lit hall with one of everything the first playable asks for:

- earth to dig, and a pillar of stone that a first pick rings off;
- two fences to shoot over, with that pillar beyond them;
- an unlit closet: light falls in through its doorway, and the floor behind the wall beside it stays dark;
- a pen with a mossback behind a fence. It sees the player through the bars and can be shot over them, but
  cannot come out until the player takes a fence down. So the first fight starts when the player chooses.

This replaces the hand-made `DemoWorld` in the window. (`DemoWorld` stays as the art lab's fixed scene.)

**Golden worlds** (`tests/Game/GenTests.cs`). Twelve seeds, among them 0, −1 and the largest whole number,
are pinned by a hash of every layer of the whole first area. Two (1 and 42) are kept in full in
`tests/Golden/`, a letter to a tile, so a difference is named tile by tile and reads in a diff. They are made
again only on purpose, with a rise in `Plan.GenVersion`: the failing test says how. The tests also make the
same chunks in a shuffled order, make a chunk alone and compare it with the whole, and check the rules every
world must keep for every golden seed: the start room as written, every chamber and every creature of the
cave on ground that can be walked to from the start, the pen's creature shut in until the fence comes down,
nothing open at the rim, and both kinds of rock to dig. CI runs them on Linux and on Windows.

**Painting keeps up with walking.** The renderer already painted one chunk ahead of the view a frame. A chunk
takes about 9 ms to paint here, most of a frame, so it now paints ahead a strip of four rows of tiles a frame
(`WorldRenderer.PaintAhead`, `ChunkBaker.Bake(…, rows)`), and finishes a chunk at once only if the view
reaches it first. A chunk that arrives in the world drops only the light stamps that reach into it. The film
test walks 52 tiles out into the cave drawing every frame, and no frame paints more than one strip.

## Consequences

- The window starts in a generated world: `sandbox --seed n`. `--overview` paints the seed's whole first area.
- The world is never unloaded. That is right for one area of 196 chunks and wrong for an endless world; it
  goes with saving (the guide's region files), which is where chunks would be put away.
- Creatures in chunks far from the player are stepped every tick. With a dozen that is nothing; a world with
  more wants them to sleep.
- The cave is noise and ten chambers. It has no ore, no biomes and nothing to find but moss; those are
  content, and each is a part with a generator of its own.
- A change to generation moves the golden hashes. Before anything is released that is free; after, it needs
  the guide's kept chunks (§8.9) so that worlds already seen stay as they are.
