# 0167: Waves break on what stands in the sea

Status: accepted (the owner's asking); how strong, how high and how loud are his to judge from the clip. Date: 27 December 2026. Amends 0162 (the foam where an open sea meets rock) and 0164 (where a rock meets the water).

## Context

The owner, of the island's beach in the game (27 December 2026): "This is perfect! Can we create the "physics" around it? Not sure what it is called? A wavemap? […] So it also breaks on rocks etc. and not right through! Same on boat etc in future! […] I want the look basically exactly as is - where it works along shore fx!!" And, as it was made: "The sprays need to naturally wrap around and be drawn etc. so based on the rocks, shape of rocks, etc. think we have to be careful with the predrawn splashes! Very smooth and organic!"; "sometimes the rocks don't take up entire tile - so we have to make sure, that the crash is where the rocks visually are!"; "Still efficient and not laggy of course!"; "rocks stand "up" tall - so from the top, the outer pixel edge is not necessarily "where the water hits" that is below and "behind" a bit!"

Until now a line of foam knew only how far it was from the sand. It went through a rock as if none were there, and a rock had a rim of white of its own, always, on an oval that a script had written beside its picture and that lay as much as ten pixels off from what is seen.

## What there is

It is called a wave map, or a phase map: for each place, what of a wave comes there, and when. What was looked at:

| Method | Who does so | For us |
|---|---|---|
| The whole surface worked out as a grid of heights, step by step | Ripple and boat simulations (Tessendorf's iWave; Müller and Chentanez; Crest's second simulation) | True to life in how waves bend and come back, but knows no breaking and no spray, has to be kept and stepped, differs with the window, and would replace the shore the owner calls perfect |
| Waves as particles that spread and part | Yuksel's wave particles | Good for a wake; thousands of them for a shore |
| A great ocean of summed waves, foam where depth says something is near | Sea of Thieves and the like | Wants a graphics card's depth picture and shaders; the waves still go through, only foam hides it |
| Waves drawn along a map made beforehand of how far each place is from the shore, and by what way round | Phase maps (Gamito and Musgrave); Amikin Village's coast; Survival Kids' distance picture of its coast | Keeps the look we have, costs nothing while it stands still, needs only the tiles |
| Splashes thrown up as points that fly and fall | Müller's breaking waves; most games' sprays | Yes, for the water in the air |

So: a wave map, made from the tiles, once, for each chunk of the sea; the shore's own lines drawn by it; and water in the air that is worked out from the edge it strikes.

How far a wave is late behind a rock, and how much of it comes there, was checked against the full equation of waves run on its own beside the game (waves 59 pixels long, rocks 16 to 80 broad). What comes round is late by some 1.7 times what the longer way alone would make it (`SeaChunk.Lags`). And an unbroken wave is hardly less behind a small rock: that a line of foam is gone there for a while, and stands again farther in, is a choice for the eye. A line that has broken on the rock is spent.

## Decision

**Where something meets the water, its own picture says** (`Art/Waterline.cs`). Height is drawn straight up the screen (`docs/art/view.md`). So the lowest pixel of each column of a picture is where the thing goes into the water in front, to the pixel; and behind it the water is met lower than the top of the picture, hidden by it, about three quarters as far back as the thing is broad and never farther than it hides. Set beside the solids the twenty rocks were made from, the front is right in all of them, and what is covered overlaps what is true by 86 % (76 at the least; the ovals had 35 to 56). Nothing is written down for any rock: whatever is ever drawn standing in water has its waterline of itself. A wall's is read from its block as the terrain painter paints it.

**The wave map** (`SeaChunk.Waves.cs`): from points four pixels apart one looks out to sea over a fan of seventeen ways, since a sea comes from a spread of them, as far as nine tiles. The share that is open is how much of a wave comes (`Comers`); how much longer the way round is, how much later (`Late`). So it is still right behind a rock, a line of foam bends in from both sides and closes, and nine tiles on nothing is left of it. Where nothing stands in reach there is no map, and the sea is painted, pixel for pixel, as it was.

**A wave is seen to come before it strikes.** The first film showed waves that broke on the rocks farthest out with nothing to be seen before (the owner: "sometimes it seems waves break on rocks despite there being no visible wave/foam in the water? […] don't change a lot as rest is amazing!!"). The wave was there and in time, but a line of foam begins 118 pixels from the shore, and rocks stand as much as twelve tiles out; and past nine tiles the sea no longer knew how far out it was, so all of a rock's side was struck at once. Now the map says too how near before rock a place lies (`Ahead`, over 56 pixels), and there a wave that will strike rises: first a shade, then a pale crest, then a white one, as broad as the rock and tapering, as hard as it will strike; and how much farther out than nine tiles it lies (`Farther`), for the waves alone, the water's look being as it was.

**A strike** (`OpenSea.Strikes.cs`) is not kept: it is the moment a wave's line is as near the shore as that pixel of the rock's edge is, by the clock and the place alone, so it is the same through any window. The water piles up along the side it comes in on, white water is thrown back from there, close at first, that opens into lace with green between its threads, a ring goes back out to sea, and foam trails in behind. No two waves leave the same lace. At rest the water only laps at the rock: the white rim is gone.

**The water in the air is worked out, not drawn beforehand** (`WaterSheet.cs`). From each pixel of the edge, at the moment the wave is there, water heaps up, and from two in five of them a tongue is thrown up and a little out, that flies as a stone would, thick at the water and thin at its tip, and comes down as drops. All of a rock's water is one field, and what is drawn is its skin, with a light side and a dark one. So it runs along whatever edge there is, begins where the wave is first and goes round with it. It is drawn before the rock and behind it, each by its own line.

**What moves is struck in the same way**: it takes its own edge along (`OpenSea.ShapeOf`, `Throw`). Today that is whoever wades, to the shins, in the open and not behind a rock, and only by a line of foam that is there to be seen. A boat will be another: its hull's picture gives its waterline, and what is left to do for it then is its own lee and its wake.

**Some of the strikes are heard** (`wave.strikes`), at the moment they are seen, those near the player, one a second at the most.

## What it costs

On the machine it was made on (two slow cores, no graphics card): a painting of the sea, twenty a second, over two frames each, takes 10 to 25 % longer than before where rocks stand (12.4 ms for 10.6 at the most rocky place that was found), and no longer where none do; all the water in the air 0.05 to 0.14 ms a frame. A chunk of the sea with rocks takes 20 to 45 ms to make, once, before it can be seen: a frame now takes on a fair share of that (`OpenSea.WorkAFrame`, by what each step has in it), where it took two steps however long they were. A frame makes nothing new.

## Consequences

- `Waterlines` replaces `SeaFootAt`, and the ovals are gone from `CoastDrawings.g.cs`.
- A rock set down or broken in the sea changes the waves of what lies in its lee, so a chunk reads a chunk past itself, and is made again in part (`SeaChunk.StaleWaves`: the map alone).
- Boards on posts let a wave through below them.
- `WaveTests` holds it, in a sea made by hand: a waterline is its picture's own foot, for every rock there is; a wave breaks from whichever side the sea lies and does not go through; behind it is calm and farther in whole again; a wave that strikes is seen to come, from whichever side and however far out; nothing else of the sea is another; it is the same through any window; nothing new is made. `CoastShotsTests` saves one wave on a crag in eight frames.
- The hidden beach's sea is one of its own (`OpenWater`, 0130), older than this one, with two rocks in it. Its waves still go by them; it is told apart from this only by whoever looks for it, and could be made an `OpenSea` when the owner wishes.
