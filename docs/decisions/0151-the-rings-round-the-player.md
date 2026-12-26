# 0151: The rings round the player: made, alive and painted long before it is seen

Status: accepted. Date: 25 December 2026. It widens 0026 (the active area) and 0048 (how far generation reaches) by a chunk each, and replaces the margins of the world renderer.

## Context

The owner, of a film of the tavern: "it seems like some elements are loading after coming into view - this is not a good feel when playing!"; "always load things at least up to 15 tiles out of view in every direction"; and "make sure in robust, scalable, professional way we have substantial active area buffer beyond viewable area! Also covering active things, enemies etc.! Likely a good bit more than 15 tiles".

What was found:

- **Things that stand were looked for three tiles past the view**, by the tile of their foot. A long table reaches six and a half tiles from its foot: it came into sight all at once when its middle was near enough.
- **Large places had numbers of their own**: forty of them in the scene ("not farther than 420 pixels from the player", 330, 240 …), some less than a broad window shows.
- **A large place was found by a tile of its own** (the old cherry, the maple), whose chunk may be made when the place's edge has been in sight for a while; and the Blushgrove only once the player stood in it. Coming to it the first time, what is not a tile of it was missing until then.
- **Moving water** was looked for thirty tiles off and takes a second or two to make, so that a still water could begin to move in sight.
- The rest was sound: the world was made at least 48 tiles from the player, creatures were stepped at least 64 and kept 80, and creatures that come of themselves come 30 to 44 tiles off, where no window reaches.

## Decision

**One table of rings** (`Sim/Rings.cs`), each at least a chunk wider than the last, in tiles from the player: `Seen` 28 (no window shows more: 0062), `Ready` 48, `Made` 64, `Active` 80, `Kept` 96. `Generation.Around` is 4 chunks (it was 3), `Keeping.Active` 5, `Keeping.Loaded` 6. In an ordinary window, which shows 13 to 15 tiles to a side and 8 up and down, all is ready some 34 tiles past its edges, made for 50, alive for 66. No place has a distance of its own any more, but goes by these.

- **A place is known from the plan** (`PlaceFinder`), not from a tile of it, and comes to life within `Ready` of its edge: the tavern's people, the Blushgrove (whose day alone waits for the player), a keepers' house (the nearer of two), moss.
- **What stands is drawn if any of it touches the view** (`Picture.Reaches`): it, its glow, what lies under it, its shadows. All within `Rings.Buffer` (20) tiles of the view is asked. So no margin has to be as wide as the widest picture, and what is off the screen costs nothing on the graphics card. The same goes for all that moves (`WorldRenderer.Touches`), and a light whose reach does not touch the light field is left out.
- **A chunk's lists are made apart from its pictures** (`ChunkBaker.List`): what stands in a chunk can be known without painting it. The pictures are painted a strip a frame out to `Ready`, the soonest wanted first (`PaintAhead`); one chunk that comes makes only the edges of its neighbours be painted again, not all nine.
- **The scene has one rule** for a place's things: `Far` (past `Ready`: not put into the frame); and for what is small and many, a petal, a puff, a spark, `OffScreen`, which goes by what this frame's window shows.
- **Waters are looked for out to `Ready`**, the nearest first; one that is not all in the world yet is tried again only when another chunk has come.
- Two large places near each other each keep their own evening (`TempleView.Dusk`, `AmberDusk`).

## How it is held

- `InSightTests.WhatTheEdgeShowsIsWhatTheMiddleShows`: nine places are drawn once as the broadest window sees them, and then through an ordinary one from eight sides at the same moment. The rim of the small one must be what the broad one shows there, pixel for pixel. Anything left out, lit late or not yet made is a difference. It finds the old faults at once.
- `RingsTests`: each ring lies inside the next; a player at 240 pixels a second never sees the edge of the world that is made; both large places are alive from every side before their edge can be seen.

## Consequences

- 81 chunks are made as a world begins (it was 49), and at most 169 are kept. A frame draws fewer things than before: 47 in the tavern's hall where some 700 were sent to the graphics card.
- A water longer than 36 tiles begins to move only once its far end is in the world.
- A new picture may reach ten tiles from its foot; a larger one is made of parts, as the old cherry's crown is.
