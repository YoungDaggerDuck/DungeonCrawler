# The structure guide

Where things go, and each shared pattern with the files that show it. It is a living document: a new pattern is
written in here in the same pull request that introduces it. The engine guide (`docs/engine-guide.md`) says why;
this says where.

## The projects

| Project | Holds | May use |
| --- | --- | --- |
| `src/Engine.Core` | What any pixel game needs and nothing of this game: numbers, seeded randomness, colour, the CPU canvas, PNG, fonts, sound made and mixed offline (`Engine.Audio`), files kept for the player and JSON read field by field, the test runner | .NET, StbTrueTypeSharp's source files |
| `src/Engine.Fna` | The half of the engine that touches the GPU and the hardware: the renderer, canvases on the GPU, the GPU's copies of pictures, text, input, sound out (`AudioOut`), the window GPU tests run in | Engine.Core, FNA |
| `src/Game.Sim` | Content, Worlds, Gen, Sim, Saves: everything that happens | Engine.Core |
| `src/Game.Client` | Art, Rendering, Ui, Audio, Input, Program: everything that is seen and heard | all of the above |
| `tests` | One executable holding every test | all of the above |
| `tools/ArtLab` | The art lab: paints the art in stress scenes, measures it and the reference pictures, scores, reports. No window | Engine.Core, Game.Sim, Game.Client |

The compiler holds the lines between projects: `Game.Sim` cannot see a window, a texture or a key
(`tests/Game/LayersTests.cs` checks the project files).

Namespaces follow the folders: `Engine`, `Engine.Graphics`, `Engine.Text`, `Engine.Audio`, `Engine.Testing`; `Game.Client` and so on. Both
engine projects share the `Engine` namespaces, so a caller does not care which half a type is in.

The only asset files are fonts, in `assets/fonts/`, each with its licence beside it as `Name-OFL.txt`
(`TextTests.EveryFontFileHasItsLicenceBesideIt` checks). A project that sets `UsesAssets` gets them copied
beside its executable, into `fonts/`.

## The layers

Inside `Game.Sim` and `Game.Client` the layers are folders, and a lower one never names a higher one
(`tests/Game/LayersTests.cs` reads the source to check the simulation's, and
`LayoutTests.TheClientsLayersNeverCallUp` the client's):

```
Game.Sim/Content     what things are: tables of records. Data only            Tiles.cs, TileKind.cs
Game.Sim/Worlds      tiles in chunks, the one door for change                 World.cs, Chunk.cs
Game.Sim/Gen         worlds from a seed; maps written as text                 Plan.cs, ChunkGen.cs, StartRoom.cs, TextMap.cs
Game.Sim/Sim         the session and its systems: everything that happens       GameSession.cs, Player.cs, Body.cs
Game.Sim/Saves       worlds kept in files: opening, saving, region files        SavedGame.cs, Saving.cs, Regions.cs
------------------   the compiler holds this line
Game.Client/Art      every picture of a thing, painted in code                ArtLibrary.cs is the one door
Game.Client/Art/Terrain  ground and walls, painted from the world             TerrainPainter.cs, TerrainLooks.cs
Game.Client/Rendering  the world drawn, and its light                         WorldRenderer.cs is the frame
Game.Client/Ui       the interface, drawn from one layout; it acts on input first  Layout.cs, Interface.cs, BagView.cs
Game.Client/Audio    what is heard: the library, the music, the soundscape       SoundLibrary.cs, Music.cs, Soundscape.cs
Game.Client/Life     what lives for the eye alone (birds), never saved       Flock.cs, Bird.cs, BirdKind.cs
Game.Client/Input    what the interface did not take, turned into intents       Controls.cs (reads Ui's Taken)
Game.Client/Program  the game without its window, the window, the command line  Playing.cs, App.cs, Ticker.cs
```

## Every new thing answers four questions

| Question | Place |
| --- | --- |
| What is it? | `Game.Sim/Content`: a line in a table (and its sounds: a family in a sound table) |
| What does it do? | `Game.Sim/Sim`: the system that all of its kind go through |
| What does it look like? | `Game.Client/Art`, in a file for its subject |
| How is it shown? | `Game.Client/Rendering` or `Game.Client/Ui` |

And, where they apply: its sound (a line in a table), its save (a field with a default), its test, its docs.

## Patterns

### A file opens with a comment in prose

What the file holds, and where the rest of the thing is. One type to a file; a big type is split by subject
into partial files named `Type.Subject.cs`, and the file with the bare name is the hub.
Shown by: every file, for instance `src/Engine.Core/Testing/TestRun.cs`.

### A test is a sentence

A public static method marked `[Test]`, or `[GpuTest]` for one that takes the `Renderer2D`. Its name says what
is true, and every check carries a sentence saying what should be true. Test files mirror the source tree:
`tests/Engine/…` for the engine, `tests/Game/…` for the game. Screenshots go through `Repo.SaveShot`, into
`build/shots/`, and are looked at.
Shown by: `tests/Engine/PngTests.cs`, `tests/Engine/WindowTests.cs`, `tests/Support/Repo.cs`.

### The runner is in two halves

`Engine.Core`'s `TestRun` finds and runs tests and knows nothing of the GPU. `Engine.Fna`'s `GpuTestHost` opens
one small real window and hands each GPU test the renderer.
Shown by: `src/Engine.Core/Testing/TestRun.cs`, `src/Engine.Fna/Testing/GpuTestHost.cs`, `tests/Program.cs`.

### The command line is parsed apart from the program

`Options.Parse` turns arguments into a record and refuses mistakes with a sentence; `Program` acts on it.
Shown by: `src/Game.Client/Program/Options.cs`, `tests/Game/OptionsTests.cs`.

### One painter, two canvases

`IPainter` is what both painters can do: `PixelCanvas` paints into a picture in memory, `Renderer2D` onto the
screen. A pixel is painted when its centre is inside the shape, on both, so the same calls give the same pixels.
Drawing code that should work on either takes an `IPainter`. What only the GPU has (the depth mode, the depth,
the tint, text from the glyph atlas, drawing from a `GpuCanvas`) is on `Renderer2D` itself.
Shown by: `src/Engine.Core/Graphics/IPainter.cs`, `PixelCanvas.Painting.cs`, `src/Engine.Fna/Graphics/Renderer2D.Painting.cs`,
and the test `RendererTests.TheTwoPaintersAgreePixelForPixel`.

### Pictures are just drawn

Nothing builds an atlas by hand. A `PixelCanvas` is drawn with `DrawImage`; `GpuImages` uploads it the first
time and again whenever its `Version` has moved, and packs small pictures onto shared pages. Change a picture
and it is simply right the next time it is drawn.
Shown by: `src/Engine.Fna/Graphics/GpuImages.cs`, `tests/Engine/GpuImagesTests.cs`.

### A frame on the GPU

`Begin(screen)`, then draws, with `PushTarget(other)` and `PopTarget()` round anything drawn into another
canvas, then `Present(screen, background)`. Tests draw into a `GpuCanvas` of their own, call `End()` and read it
back with `Read()`.
Shown by: `src/Game.Client/Program/App.cs`, `tests/Engine/RendererTests.cs`.

### Exact tests choose colours that need no rounding

A test that reads pixels back exactly uses colours in steps of 25 and alphas in fifths (51, 102, 153, 204), so
that every product in a blend sum is a whole number. The test then holds on any GPU, however it rounds.
Shown by: `tests/Engine/RendererTests.cs`.

### A sheet to look at

A test whose point is how something looks saves a picture with `Repo.SaveShot` and has little or nothing to
assert. `Pixels.Enlarged`, `Pixels.Row` and `Pixels.Column` put pictures together. Review sheets for the owner
show the game's size first and an enlargement second, and are copied to `docs/shots/` for the pull request.
Sheets of the art come from the art lab, with ours beside the references.

`docs/shots/` keeps two kinds of picture. A milestone's folder (`docs/shots/crafting/`, `interface/`, …) is
the evidence of its pull request: it shows that milestone as it was reviewed and is not taken again when later
work changes how the game looks. `docs/shots/now/` is how the game looks now: every pull request that changes
the look copies into it, from `build/shots/` after `tools/check.sh`, the title (`title.png`), the start of a
world (`window.png`) and the newest thing to see (now `meadow.png`, a meadow under the sky with motewings over it,
`PlaceFilmTests`' `meadow-alive.png`), and the README and any doc that shows the
game as it is point there and nowhere else.
Shown by: `TextTests.TheFontReviewSheet`, `tests/Support/Pixels.cs`, `tools/ArtLab/Sheet.cs`.

### A film is thin in the suite, and whole when it is made to be watched

`Film` plays a session through its `Hands` and saves the window's frames, numbered, in a folder of `build/shots/`: one each quarter of a second in the suite, enough to look at and cheap; one each
thirtieth under `SANDBOX_FILM=1`, with `sound.wav` beside them, what the game's own soundscape and mixer make of it. `tools/film.sh` joins the two into a file a phone plays.
Shown by: `tests/Support/Film.cs`, `tests/Game/TempleFilmTests.cs`, `tools/film.sh`.

### Anything a seed decides goes through three doors

`Mulberry32` for one number after another, `Hash.Hash2` for a number at a place, `Noise` for smooth fields; and
`StableMath` for `Sin`, `Cos` and `Pow` (never in generation). A name becomes a number by `Hash.Text`, never
`GetHashCode`. Nothing a seed decides uses `System.Random` or `Math.Sin`.
Shown by: `src/Engine.Core/Core/`, `tests/Engine/RandomTests.cs`.

### A kind of thing is a line in a table

`Tiles.All` is the table of tile kinds: an id that is a constant, a name that never changes, and numbers. It is
data only. What a tile does is in the system all of its kind go through; what it looks like is in the client's
art. A test checks that every kind has its look.
Shown by: `src/Game.Sim/Content/Tiles.cs`, `ArtTests.EveryKindOfTileHasItsLook`.

### One door for change

A tile changes through `World.SetTile` and nowhere else. It raises `TileChanging`, writes, and raises
`TileChanged`. Whatever is worked out from the tiles listens, and lets go of the events in `Dispose`.
Shown by: `src/Game.Sim/Worlds/World.cs`, `src/Game.Client/Rendering/WorldRenderer.cs` (`OnTileChanged`).

### One door for the pictures of things

Everything that draws asks `ArtLibrary` for the pictures of things, by what the thing is. The painters are
plain functions, one file to a subject, that return a `PixelCanvas`. What comes in many combinations is painted
when first wanted and kept by a key of the facts it was painted for.
Shown by: `src/Game.Client/Art/ArtLibrary.cs`, `ObjectArt.cs`, `FigureArt.cs`.

### Terrain is painted from the world

Ground and walls are not pictures of tiles. `TerrainPainter` paints a rectangle of tiles a pixel at a time,
each pixel from its place in the world and the tiles up to two away. Texture is noise of the place; the edge
between two grounds bulges by a shared field with no grit in it (`Wobble`); the higher-ranking ground reaches
into the lower and never the other way. What a kind looks like is data: a `GroundLook` or a `WallLook` in
`TerrainLooks`; what one ground alone has (grass: clover in drifts, blotches, bare earth in whole patches, an
edge of blades over lower ground) is fields of its look that are off for every other, painted from the place alone in
a file of its own (`TerrainPainter.Grass.cs`, decision 0079). The two tests of it are that a place comes out the same whatever is painted with it, and that
a change reaches no further than `TerrainPainter.Reads`.
Shown by: `src/Game.Client/Art/Terrain/`, `tests/Game/TerrainTests.cs`, `tests/Game/MeadowArtTests.cs`, decisions 0013 and 0079.

A plain ground of the caves is a sheet that fits itself on every side, thirty-two tiles across, made once and laid over the world: it says one thing the same all over (`PlainHand`), and in it lie patches by the tile, the same a shade darker or paler and what else belongs in it. A new one is a look with tones of its own, or a hand if it says something new.
Shown by: `src/Game.Client/Art/Terrain/PlainLook.cs`, `TerrainPainter.Plain.cs`, `TerrainLooks.Plain.cs`, decision 0174.

### A wall is a block

The ground's picture (`PaintGround`) is floor alone, with less light on it before the rock's fronts, and runs on under the
walls. A wall's picture (`PaintWalls`) is a tile wide and `BlockHeight` high: six rows of its top (`TerrainPainter.BandHigh`)
over a front of eighteen (`FrontHigh`), if open ground is south of it (`TerrainPainter.IsFaced`), and up to `Look.FootOver`
rows of what lies at its foot. Every rock has the same. A top is drawn `Look.TopRise` up the screen from its tile.
Whatever must know where a wall is drawn asks `Look` for the rise and `View.TileAt` for the tile under a pointer;
nothing works either out again.
Shown by: `src/Game.Client/Art/Look.cs`, `Art/Terrain/TerrainPainter.Walls.cs`, `Rendering/View.cs`,
`tests/Game/ApprovedWallTests.cs`, decisions 0021 and 0188.

### Rock is carved first, then painted, and lit last

For a front it is worked out how far out the rock stands at each pixel and which way it faces (`TerrainPainter.Carving.cs`),
by one of a few hands: a mass that has broken (`.Mass.cs`), stones among each other (`.Cobbles.cs`), rock that drips
(`.Drips.cs`), a stack of plates (`.Slate.cs`), columns (`.Columns.cs`), one sheet of rock (`.Rock.cs`). A `WallLook` says
which and in what tones. The painter then writes two pictures: the colour of the stuff alone, and beside it the `Relief`, a
word a pixel: which way it faces, how much light comes to it. A top is painted in the language of its front, is the lighter
of the two, and goes down in five steps to black (`.Tops.cs`). Where rock stands in the ground is `.Foot.cs`. What lies on it
(moss, ash, turf) is a cover over both (`.Cover.cs`), and ore lies in hollows of it (`.Ore.cs`). What is a thing of its own in a rock, with the piece of rock broken
out round it, is a picture laid over the finished front, carved from solids by a mock-up script and written out (`.Carved.cs`, `OreLook.Carved`): coal, iron, lodestone, gems.
A new rock is a look with one of these hands, tones of its own, darker than its own ground, and a line in `ApprovedWallTests`; a new ore a line of `Ores`, its walls and lumps in `Tiles.Ores.cs`, and an `OreLook`.
A tile that is set *in* a rock, as a spring is, says in its state which, and the painter reads it as that rock (`Tiles.SpringIn`, `RockOf(wall, state)`).
Shown by: `tests/Game/ReliefTests.cs`, `WallCasesTests.cs`, `OreLookTests.cs`, decisions 0187, 0188, 0190, 0203 and 0206.

### Nothing has an outline

A thing ends in a darker shade of its own colour, drawn as part of it. Pure black (`Palette.Void`) is only for
what is not seen. The art lab checks both.
Shown by: `src/Game.Client/Art/FigureArt.cs`, `docs/art/style.md`, decision 0015.

### The art is made in rounds, in the art lab

`tools/artlab.sh` paints the art in stress scenes, measures it and the owner's reference pictures with the
same measures, scores the one against the other, checks the owner's rules, and writes a report and sheets to
`build/artlab`. A round that is judged good is pinned (`docs/art/scores.json`) and written up
(`docs/art/log.md`); the tests fail if a rule breaks or a group scores worse than pinned. What has no reference
is shown and not scored: a subject with its measures `Unscored` (`Subjects.Shown`), or a sheet of its own (`interface.png`,
`biomes.png`, screens of real generated cave found by `ChunkGen.OpenNear` and painted by `Overview.Paint`, and
`structures.png`, a screen round each kind of structure as seed 1's plan places it; `places.png` and `place-edges.png`,
the natural places lit by the game's own light field, `Subjects.LitScreen`). A thing or surface with no likeness among
the references' kinds is a kind of its own (`tree`, `grass`, `water`), so its references move no other kind's target.
The owner's own pictures of a meadow are a group of their own, and the only ones ours is matched against: a thing of
ours names the part it follows (`Subject.Against`, a line of `Subjects.Beside`), is painted in its setting, and is
compared with it by measures of two pictures (`Matches.cs`); any other reference is measured alone, and the lab
refuses a match against one. What the owner is to look at in a minute is a sheet of its own, shown and never scored
(`beside.png`, each thing of theirs and ours; `colourings.png`, ours in each of their pictures' colours, turned tone
for tone by `Subjects.Turned`); the side-by-sides of an owner's page are set together from the sheets and the shots by
`tools/mockups/owner_pack.py`, which finds every picture by its size and paints nothing.
Shown by: `tools/ArtLab/`, `tools/ArtLab/Subjects.Biomes.cs`, `Subjects.Places.cs`, `Subjects.Owner.cs`, `Subjects.Colourings.cs`, `Matches.cs`, `tests/Game/ArtLabTests.cs`, `tools/mockups/owner_pack.py`, `docs/art/process.md`, decisions 0016 and 0077.

### A small picture is rows of letters and a palette

`Sprites.Sprite(rows, palette)`: a letter is a pixel and `.` is empty. Colours come from the shared ramps in
`Palette.cs`, named by ramp and step. A figure is parts laid on a fixed frame, in three facings.
Shown by: `src/Game.Client/Art/Sprites.cs`, `ObjectArt.cs`, `FigureArt.cs`.

### A thing that grows is a table of drawn designs

A tree, and what grows low (plants, mushrooms, moss, roots, stubs), is a table of drawn designs: a palette and rows of
letters, written by a script of `tools/mockups` from the drawing and never by hand (`ObjectArt.Trees.cs`,
`ObjectArt.Plants.cs`, decisions 0132 to 0134, 0276 and 0279). What is leaf and what is wood is told by the letter's case, so that
the wind, a leaf that falls and a test can ask.
A thing that lies over several tiles is painted whole into one canvas and cut at the tile lines, a kind a piece, each
piece anchored on its own tile and its design taken from the place of the thing's west end (`ObjectArt.Logs.cs`,
`TileKind.Piece`, decision 0084).
Shown by: `src/Game.Client/Art/ObjectArt.Trees.cs`, `ObjectArt.Logs.cs`, `tests/Game/TreeArtTests.cs`, decisions 0084 and 0276.

### A part of a place with a generator of its own

What a ringed place holds beside its bands (the meadow's pool, `RingedRule.Pool`) is laid from a generator made from the
place's nature and a name (`Parts.Pool`), every number drawn before anything is decided, after the doors and before the
strewing. So adding such a part moves no lobe, door or line of any place, and a line may be strewn on it or beside it.
Shown by: `src/Game.Sim/Gen/Forms/Ringed.cs` (`Pool`), `Content/RingPool.cs`, `tests/Game/PoolTests.cs`, decision 0081.

### Baked, and equal to made fresh

The still world is painted once into baked chunks and drawn from them every frame. A change marks the tiles
within its reach dirty, and only those are painted again, from the tiles alone; nothing is patched by hand. The test of every such cache is the same: after any run of changes,
the one that followed them draws the same pixels as one made fresh.
Shown by: `src/Game.Client/Rendering/ChunkBaker.cs`, `WorldRendererTests.ARendererKeptUpToDateDrawsWhatOneMadeFreshDraws`.

### What stands has a base line, and nothing is sorted

Everything that stands is one picture with the `y` where it meets the ground. It is drawn with one depth from
that line, in the cut-out depth mode, in any order. So its pixels are each wholly there or wholly not. Walls
stand too, top and face as one picture, and are drawn in a pass of their own before the light: a row of walls
in a baked chunk is one quad, with the row's south edge as its base line (decision 0021). Objects and movers
come after the light, each tinted with the light where it stands, and are hidden where a wall is nearer.
Shown by: `src/Game.Client/Rendering/WorldRenderer.cs`, `BakedChunk.cs`, `ArtTests.WhatStandsHasHardEdges`.

### What stands may bring its ground, and the light casts its shadow

A picture may carry a `Ground`, what lies under it (earth broken round its foot), and a `Cast`, the shadow the light casts
from its own pixels by one rule (`ObjectArt.Cast`). Both share the picture's corner and are drawn in pass 2 on the ground,
every ground before every shadow, so nothing of a shadow is ever drawn into a picture. A picture chosen from a mock-up is
exported as code (rows of letters and a palette, a picture's and a ground's) and never edited by hand.
Shown by: `src/Game.Client/Art/ObjectArt.Foliage.cs`, `ObjectArt.Cast.cs`, `tools/mockups/export_foliage.py`,
`MeadowArtTests.TheSmallThingsAreTheOnesTheOwnerChose`.

### What stands is lit from the side its light is on, and what grows bends

In a cave a thing has a lit side by where the light comes from (`Art/LitSides.cs`) and throws one soft shade away from it
(`Art/ThrownShade.cs`), both kept by kind and by way. Under the open sky a tree's shade is no picture of its own: it is
less light in the ground's picture, a plain round a kind (`ObjectArt.CrownShade`, `TerrainPainter.Trees.cs`, decision 0194), so
neighbours' run together and it lies the same on grass and on a path. What grows has a `Pliant`: how far each row of its picture goes aside
when its top does. The wind (`Rendering/Breeze.cs`) is by the place and the clock; whoever walks through a plant pushes it, and
it is a spring until it is still (`Life/Rustling.cs`). A new plant is a line in `ObjectArt.Pliant.cs` and never a second picture;
its foot is the bottom row of its tile of itself (`ObjectArt.Foot.cs`).
Shown by: `src/Game.Client/Rendering/WorldRenderer.Bending.cs`, `tests/Game/RustlingTests.cs`, `PlantFeetTests.cs`, decisions
0190, 0191 and 0192.

### What the player is seen doing is read, never told

The figure's picture is chosen each frame from what the session already holds (`Scene.Player.cs`): how far through a stride the
player is, how long ago the last use was, what is held. The simulation is never asked to say "now the arm is up", and a
moment of a blow is timed from the blow's own line in the table, so the picture and the harm land together.
Shown by: `src/Game.Client/Rendering/Scene.Player.cs`, `Art/FigureArt.cs`, `Art/FigurePose.cs`, `tests/Game/FigureTests.cs`.

### Whoever is seen from every side is one sculpture

A figure is made of rounds that flow into each other, looked at from the game's angle and cut to pixels in few tones, by a script; the game holds only the pictures, packed, in the order of an enum of what can be seen being done.
So any pose from any side is the same person, and nobody draws a side view. What must be told in pixels is told so and set by eye (eyes). What is worn in any mixture is written as layers, each pixel with how near it lies, and the game lays them together, the nearest seen.
Shown by: `tools/mockups/sculpt.py`, `little_folk.py`, `explorer.py`, `export_folk.py`, `export_figure.py`, `src/Game.Client/Art/FolkPictures.cs`, `FigureParts.cs`, decisions 0142 and 0144.

### What is worn is a line that names its pieces, and never a picture of a mixture

The explorer is nine layers (`FigureLayer`), and what there is to wear adds up in each and multiplies nowhere. A piece is a shape in `explorer.py`; an item's line in `FigureWears` names its pieces, layer by layer; no list anywhere says what lies over what, for each pixel knows how near it is. What one layer does to another is said once, by the piece that does it: a hat says how the hair lies under it. What is a colour (skin, hair, eyes) is a row of tones. Pictures are laid together when they are first wanted and kept for the last few outfits (`Wardrobe`). A test holds every outfit there was to the pixels it had.
Shown by: `src/Game.Client/Art/FigureLayer.cs`, `FigureWears.cs`, `FigureLook.cs`, `FigureParts.cs`, `Wardrobe.cs`, `tools/mockups/explorer.py` (`LAYERS`, `UNDER`, `SETS`), `tests/Game/FigureLayersTests.cs`, decision 0177.

### What lies on somebody is worked out from their picture, never drawn

Ash on a hat, on hair, on the back of a beast: where it can lie follows from the finished picture (how near each pixel is, so which way it faces; or, with no nearness, its outline), once for each outfit and side (`SettleMap`), and how much of that is covered is a number that goes up and down by steps (`Settlings`). It is a picture of its own laid over theirs, so whatever else is done with a figure need not know of it. What can settle is a line in a table (`SettleKinds`), and so is what throws it up. It decides nothing, so it is the client's.
Shown by: `src/Game.Client/Art/Settling/`, `Life/Settlings.cs`, `Rendering/Scene.Settles.cs`, `tests/Game/SettlingTests.cs`, decision 0178.

### What joins has its picture by its neighbours

A fence's picture is chosen by a small number worked out from the tiles round it as its chunk is baked (`FenceShape`, 256 of
them), kept with what stands there (`StandingTile.Shape`), and drawn once from parts exported as code. The simulation knows
only that it joins (`TileKind.Joins`). It reads two tiles out and no further, as every picture of the terrain, so the
repainting after a change covers it. What a run casts is painted into the ground as one shadow, never by each piece.
Shown by: `src/Game.Client/Art/FenceShape.cs`, `ObjectArt.Fences.cs`, `Art/Terrain/TerrainPainter.Fences.cs`,
`tests/Game/BuildKitTests.cs`.

### What is laid over the ground is a layer, not a ground

A floor is a tile of a layer of its own (`TileLayer.Floor`), so whatever reads the ground (the sky, footing, how a place is
felt) reads it as it was, and taking the floor up needs no memory of what lay there. A layer added is empty in every old
save, and an empty layer adds nothing to a chunk's hash, so no golden world moves.
Shown by: `src/Game.Sim/Worlds/Chunk.cs`, `src/Game.Sim/Sim/Building.cs`, `Digging.cs`,
`src/Game.Client/Art/Terrain/TerrainPainter.Floors.cs`.

### What moves on the ground is drawn over it, not baked into it

The ground's picture is baked by the chunk. Moss (`MossCover`) goes and comes back in a second, so it has pictures of its own, one a tile, painted again a few a frame when what they show has
changed and drawn between the ground and the shadows. The tile says where the moss has got to; the picture eases after it.
Shown by: `src/Game.Client/Rendering/MossCover.cs`, `src/Game.Client/Art/Terrain/MossArt.cs`, `src/Game.Sim/Sim/Overgrowth.cs`, decision 0121.

### Light is worked out from the tiles each frame

A source's light is a stamp; the frame's light is the stamps added up and bounced, then made into a fine grid of
four values to a tile from which the ground and everything standing on it are lit alike. A wall takes the light
of the floor beside it, so none passes through (decision 0014), and each point of the grid also says where its light comes
from: a front takes the light at its foot, a top that of the brightest floor within a tile and a half (`LightField.Points.cs`),
and `ReliefLight` puts light and relief together for the walls that can be seen, eight pixels at a time (decision 0190).
Nothing about light is
stored except a still source's stamp, which is dropped when a tile changes inside its square. What glows has
a second picture of its lit pixels. A flame's flicker and its frame come from the clock and its place. The day is
no stamp: ground open to the sky takes it by its depth under the opening, read from the tiles each frame
(`LightField.AddDaylight`, `Daylight.cs`), and falls off round it, both by a chamfer in whole thirds of a tile so that
it is round; the field begins a margin past what can show (two tiles for the top of a built wall, three for the bounce), so a tile's light is the same in any view. A distance that
must be round in whole numbers is a chamfer of 3 and 4 (the light, and a ringed place's bands, `Gen/Forms/Ringed.cs`). Where the sky opens, rays stand on its north rim: listed by the baker
as lights are (`BakedChunk.Rays`), drawn as halos are.
Shown by: `src/Game.Client/Rendering/LightStamp.cs`, `LightField.cs`, `Daylight.cs`, `WorldRenderer.cs` (`WorkOutLight`, `LayLight`), `tests/Game/LightTests.cs`, `DaylightTests.cs`.

### The session, and the order of a tick

`GameSession` makes every system, each a class given the session, and they reach each other through it.
`Step` is one tick, and the order of everything is written out in it, top to bottom. Nothing registers itself.
Chance comes from the one `Mulberry32` the session is given.
Shown by: `src/Game.Sim/Sim/GameSession.cs`, `Digging.cs`, `Drops.cs`.

### A fight that takes over a room is a system, with a state only while it runs

`Waking` is no creature: it has hands, tiles it raises, light it drinks. Its whole state is one object that is there while it is awake, saved field by field and hashed; asleep it is tiles. Each of its tricks is a
partial file. What is seen and heard is told by one event with a kind and a place, which the client answers with dust, shaking and sound. A test plays it with a player who knows only what can be seen
(`TempleFighter`), over several turns of luck; the same player plays it in the window for the film.
Shown by: `src/Game.Sim/Sim/Waking/`, `src/Game.Client/Rendering/TempleView.cs`, `tests/Support/TempleFighter.cs`, `tests/Game/WakingTests.cs`, decisions 0122 and 0123.

### A creature is its states, each a file

A kind of creature is a line in `Creatures`; one may wear another's figure (`Figure`) in a palette of its own
name. `Mobs` spawns, steps, moves and removes them all. A state is a
file with one function, `Chase.Step(mob, kind, session, dt)`, which gives back the state to be in next. What
only one state needs is in that state's own record on the creature.
Shown by: `src/Game.Sim/Sim/Mobs.cs`, `Mob.cs`, `States/Chase.cs`, `States/Attack.cs`.

### Every hit goes through one function

Blows and shots both end in `Fighting.Land(target, hit)`: it refuses what cannot be hit, works out the harm,
takes it, pushes, flashes and raises one event. A blow is a line in `Blows` and a shot a line in `Shots`;
shots are swept along their step and never stepped and tested. Tiles are struck through the world's door.
Shown by: `src/Game.Sim/Sim/Fighting.cs`, `Flight.cs`, `Collision.cs`, `tests/Game/FightTests.cs`.

### Input is three steps, and the simulation reads only intents

`InputState` (engine) says what the hardware did, from frames of plain data. `Controls` (client) decides what
that means now. `PlayerInput` (simulation) holds the intents. The simulation never reads a key, and tests
write intents directly. A press is kept until a step has seen it.
Shown by: `src/Engine.Fna/Input/InputState.cs`, `src/Game.Client/Input/Controls.cs`, `src/Game.Sim/Sim/PlayerInput.cs`, `tests/Game/ControlsTests.cs`.

### A play test steps a session by intents

`new Play(map)` is a session in a world written as text. A test stands the player somewhere, points at a
tile, holds something, and steps for some seconds or until something comes true. The same script played twice
gives the same hash.
Shown by: `tests/Support/Play.cs`, `tests/Game/PlayTests.cs`.

### The game is played without its window, and a test plays it with keys

`Playing` is the session, the controls, the ticker, the camera and the scene: a frame's input in, its ticks
and its view out, with no window. `App` owns one and adds the window and the drawing. `Hands` owns one too and
feeds it the hardware's state as plain data (keys, a pointer kept over a place in the world, a gamepad), so a
test plays through the code the window plays through. It walks as a player does and finds its way by
searching the tiles. `Play` is for tests of the simulation alone; `Hands` is for tests of the game.
Shown by: `src/Game.Client/Program/Playing.cs`, `App.cs`, `tests/Support/Hands.cs`, `tests/Game/FirstPlayableTests.cs`, `FirstPlayableFilmTests.cs`.

### The game starts at the title, and a test drives it there too

`Running` is the game from its first screen: the title menu (`TitleMenu`, over `Front`, the start room of a
world never saved), or a `Playing`, and the moves between them. Leaving a world goes through
`Playing.Close()`. A world that cannot be opened now leaves the title as it is, and the title says why
(`WorldUnavailableException`). The window owns a `Running`; a test of the title drives one with frames of plain input
(`TitleDriver`), and a test of play uses `Hands` over a `Playing` as before. `WindowShots` saves a window's frames
for tests that want pictures.
Shown by: `src/Game.Client/Program/Running.cs`, `Front.cs`, `src/Game.Client/Ui/TitleMenu.cs`, `tests/Support/TitleDriver.cs`, `tests/Game/TitleTests.cs`, `tests/Game/VersionTests.cs`, `tests/Support/WindowShots.cs`.

### What moves is drawn between ticks, by looking

The simulation steps in fixed ticks (`Ticker`); `Scene` makes the frame's movers, lights and marks from the
session, each between where it was a tick ago and where it is now. A thing of the simulation has no picture
and knows nothing of being drawn.
Shown by: `src/Game.Client/Program/Ticker.cs`, `src/Game.Client/Rendering/Scene.cs`, `tests/Game/PlayFilmTests.cs`.

### The interface is drawn from one layout

One record of every position (`Layout`, in parts by subject), worked out from the window's size and the
interface-size setting, kept until either changes. Drawing, clicking (`Layout.At`) and the gamepad's focus
(`Layout.Focusable`, `Navigation`) read the same rectangles. Every view draws through `IPainter` and
`Lettering`, so the interface paints alike on the screen and on a picture of the CPU (tests, the art lab).
A list longer than its room scrolls in the layout itself: the layout keeps the first row shown
(`Layout.RecipeTop`), clamps it, places by it, and is asked whether a part is shown (`RecipeShown`); a part not
shown keeps a place above or below the room, for the focus to move to and scroll into sight, but is neither
drawn nor pointed at. A new layout for another size takes the scroll of the last.
Shown by: `src/Game.Client/Ui/Layout.cs` and its parts, `Interface.Draw.cs`, `Lettering.cs`, `tests/Game/LayoutTests.cs`, `tests/Game/CraftingWindowTests.cs`.

### No window but the pause menu covers the player

The chat stops short of the middle of the window, and the open bag, with crafting to one side of the player and the glass
to the other, leaves the middle free, so the camera stays where it is: on the player, every frame, to the pixel
(`Camera.Follow`). On any frame where the view would leave the player under a window that cannot keep off the
middle (`Layout.Covers`), they are put where they are seen at once (`Camera.SnapLead`, in `Playing.Compose`). A new
window keeps off the middle, and is named in `Layout.Covers`; `CoverTests` checks every size and every frame from the opening on.
Shown by: `src/Game.Client/Ui/Layout.World.cs`, `Layout.Chat.cs`, `src/Game.Client/Rendering/Camera.cs`, `src/Game.Client/Program/Playing.cs`, `tests/Game/CoverTests.cs`.

### A frame makes nothing new

What is drawn every frame is made once and kept: counts and levels as words (`Figures`, a table filled in its
type's start-up), lines broken and their widths (`Lettering.Wrap`), the chat line's fit (`LineFit`, the chat's
own), the gamepad's focus lists; a line of text is laid out into a struct (`IGlyphSink`) rather than a closure;
flags are tested with `&`, since `Enum.HasFlag` boxes until the JIT optimises a method; a method run each frame
has no lambda that captures, since it is made as the method begins. The window's reading of the hardware fills
two kept frames in turn (`InputState.Read`). `InterfaceCostTests` counts all that 240 frames with the bag
open, or 240 readings, allocate, and fails them on a byte. The world's drawing keeps what changes size as the view moves
by its size (`WorldRenderer`'s light pictures: the field grows and shrinks by a row as a tile is crossed), and
`PlaceCostTests.AFrameInAMeadowIsBoundedAndKeepsWhatItPaints` walks a whole meadow and fails on a byte made.

What is kept is an instance's, never a static that changes (guide §2). `LayersTests.NothingStaticChangesAfterStartUp`
holds it two ways. By reflection over Engine.Core, Engine.Fna, Game.Sim and Game.Client (the compiler's own
types and the StbTrueTypeSharp sources passed over): every static field is readonly or a constant, and no
static property has a setter. And from the source, every file of it, with static constructors and the statics'
first values taken out as start-up: no readonly static table is written into by an index or a member, changed
by a method of its own or by `Array`'s, handed on by `ref` or taken as a span; and a table that can grow (a
collection that is not an array, a builder) is not handed on at all, so one passed to be read has a type that
cannot grow (`CreatureArt.MotewingPal` is an `IReadOnlyDictionary`). An array handed to a method is taken to be
read: the test cannot follow it in.
Shown by: `src/Game.Client/Ui/Figures.cs`, `LineFit.cs`, `src/Engine.Core/Text/IGlyphSink.cs`, `src/Engine.Fna/Graphics/Renderer2D.Text.cs`, `src/Engine.Fna/Input/InputState.cs`, `src/Game.Client/Rendering/WorldRenderer.cs`, `tests/Game/InterfaceCostTests.cs`, `tests/Game/PlaceCostTests.cs`, `tests/Game/LayersTests.cs`.

### Nothing is made in the frame that first wants it

What is costly to make and wanted sooner or later (the sheets of a ground, the tables of a sea, the pictures of a
bird) is made as the game starts, on a quiet thread of the lowest rank, and so is the code: every method is compiled
before anybody walks into the place that first calls it (`Rehearsal`). What is made there is made once by whoever comes
first (`Lazy`, a class's own start-up), never drawn from a list that says it is ready.
Shown by: `src/Game.Client/Program/Rehearsal.cs`, `src/Game.Client/Art/ArtLibrary.cs` (`MakeReady`), `tests/Game/RehearsalTests.cs`, decision 0252.

### A bar of a great foe is read from the fight, and kept by the interface alone

`BossBars` asks the session each frame who is there: a creature whose line says `Boss`, or a fight that is a system of
its own; how much is left of each part; where the fight changes. What was left a moment ago is its own, so that the last blow
is seen. The simulation knows nothing of it.
Shown by: `src/Game.Client/Ui/BossBars.cs`, `BossView.cs`, `src/Game.Client/Art/BossArt.cs`, `tests/Game/BossBarTests.cs`, decision 0253.

### What is worn and what is learnt are the bag's and the player's

Gear slots are slots of the bag after its forty (`Bag.FirstGear`), each taking only what is worn there
(`ItemKind.Wear`); the bag's rules cover them. Skills are the player's experience by use (`Player.Train`), a
level worked out from it by the table (`Skills.LevelOf`). Glow is the player's, its name and numbers in one
file (`GlowStore`). All are saved with defaults and hashed.
Shown by: `src/Game.Sim/Sim/Bag.cs`, `Content/Wear.cs`, `Content/Skills.cs`, `Content/GlowStore.cs`, `tests/Game/GearTests.cs`, `SkillTests.cs`, `GlowTests.cs`.

### The interface acts first, and says what it took

Each frame the interface reads the input before anything else (`Interface.Update`), opens and shuts windows,
and gives back what it took (`Taken`); the controls leave that alone. A press belongs to where it began, each
button and the trigger on its own (`Taken.LeftButton`, `RightButton`, `Trigger`); one begun while a window was
open at the start of the frame stays the interface's until it is let go, even if that window shut with it. A
window's state is the interface's; what changes the world is an order.
Shown by: `src/Game.Client/Ui/Interface.Input.cs`, `Taken.cs`, `src/Game.Client/Input/Controls.cs`, `src/Game.Client/Program/Playing.cs` (`Update`).

### What the interface asks of the world is an order

An order (a click on a slot, a throw, a line of the console) is queued in the session and carried out at the
start of the next tick, in the order given (`Orders`). Orders are input: never saved, never hashed. The
interface shows the bag as the waiting orders will leave it (`Orders.Preview`). Tests write orders directly.
Shown by: `src/Game.Sim/Sim/Order.cs`, `Orders.cs`, `Bag.Moves.cs`, `tests/Game/OrderTests.cs`, `tests/Support/Play.cs` (`Ask`).

### A making is an order, and a station is found by looking

A recipe is a line in a table (`Recipes`), naming what it makes, what it needs and where, by string. Making
it is an order like a move in the bag (`Order.Craft`), carried out by the session's `Crafting` at the next
tick and shown by the preview. Whether a station is near is worked out from the tiles when asked; nothing of
it is kept. The window lists what can be made where one stands, by hand and at every station near, or at the one it was
opened at: the interface asks which are near each frame and tells the layout when that changes (`Layout.List`), so no recipe
needs a thought about where it is shown. A station may be of use beside another alone (`TileKind.Beside`: a bellows and its
furnace). A test plays the whole loop through the window's frame, from a new game to a pickaxe made by clicking.
Shown by: `src/Game.Sim/Content/Recipes.cs`, `src/Game.Sim/Sim/Crafting.cs`, `src/Game.Client/Ui/Interface.Crafting.cs`, `tests/Game/CraftingTests.cs`, `SmithyTests.cs`, `CraftingWindowTests.cs`, `FirstCraftTests.cs`, decisions 0036, 0203 and 0205.

### What is given is a moment, and what is worn is numbers and a picture

Whoever gives something says only what and from where (`Giving.Give`); that it is held up, put on, put away or taken in is one path for everything. What an item does while it is worn is numbers on its line, summed by the bag each tick, so nothing asks which hat it is; a ring is a line of one number by its gem and its metal, asked for where that number counts (`GemRings`, `Bag.FromRings`). The figure is put together from parts, and what is worn is a part.
Shown by: `src/Game.Sim/Sim/Giving.cs`, `src/Game.Sim/Content/Items.cs`, `WornSets.cs`, `src/Game.Client/Art/FigureParts.cs`, `FigureLook.cs`, `src/Game.Client/Ui/GiftCards.cs`, `tests/Game/WornTests.cs`, decision 0138.

### A thing cut into parts is lit at its corners

What is too broad to be lit by one light is cut into parts, each a mover, and a part takes the light at its four corners (`Mover.Broad`, `Renderer2D.Corners`), which it shares with the parts beside it: so no step shows. It is never thinned for a figure behind it: the figure is drawn once more, faint, over all that stands (`Mover.Seen`, decision 0139).
Shown by: `src/Game.Client/Rendering/Scene.Grove.cs` (`AddOldCherry`), `tests/Engine/RendererTests.cs`, decision 0137.

### A long story is filmed in scenes

One test plays a whole story in the window with keys alone and checks each step as a player would see it (what the key would use, what is given). `Film.Scene` begins a scene in a folder of its own, `Cut` ends it, and what lies between is played but not kept.
Shown by: `tests/Support/Film.cs`, `tests/Game/GroveFilmTests.cs`, `tools/film.sh`.

### What lies flat is painted with the ground

An object that lies on the floor and blocks nothing (`TileKind.Flat`: loose stones, chips, lily pads, sherds) is painted into the
ground's picture, unless `ObjectArt.Stands` says its picture stands (mushrooms, roots, moss, stubs: decision 0134),
inside its own tile, after the ground's details; it is in no list of what stands, so whatever stands on it
is drawn over it, and a change repaints it with the ground. Before natural rock it has as
much less light on it as the floor there (`TerrainPainter.Foot.cs`); in the shadow of what is built its pixels step down
their own ramp (`StepDown`). A kind
strewn in fields has several designs (`ObjectArt.Designs`; none is mirrored since decision 0087): which a tile shows is a function of
its place (`ObjectArt.PictureAt`, by the half of the list its square of a chessboard takes, as `DetailOf` chooses a
detail), so two side by side never match and nothing is stored. What stands asks the same, through
`WorldRenderer.ObjectFrame`, which adds a frame by the clock and the place, a flame's. A frame is another picture of the atlas, so
nothing is painted again; a crown in the wind needs none (decision 0192).
Shown by: `src/Game.Client/Art/Terrain/TerrainPainter.Ground.cs` (`FlatObjects`), `src/Game.Client/Art/ObjectArt.cs` (`FlatSpot`),
`ObjectArt.Trees.cs`, `src/Game.Client/Rendering/ChunkBaker.cs`, `WorldRenderer.cs` (`ObjectFrame`), decision 0076.

### The session tells, the interface shows

What the player should be told (what was taken up, no room, too hard, the console's answers) is a note the
session raises as an event (`GameSession.Noted`); nothing in the simulation reads it back. The interface keeps
what it shows on real time, so it fades while paused too.
Shown by: `src/Game.Sim/Sim/Note.cs`, `src/Game.Client/Ui/Notes.cs`, `Chat.cs`.

### The developer's console is the simulation's

A command is a line of the chat that begins with a /, sent as an order; the session carries it out and answers
with a note. Each command is a file of its own, chosen by a switch on its first word; kinds are found by name,
title or beginning, and a beginning of several is answered with them to choose from.
No command draws from the random source. A command that moves the player (`/go`) asks the keeper first whether
the world there can be read (`IChunkKeeper.WaitsFor`), makes it as a jump does (`Generation.EnsureAround`), and
stands the player on what the world has open now, not on what generation made. The ground it asks generation
for has room to walk (`ChunkGen.OpenNear`'s `room`, a flood over generation's tiles), never a sealed pocket. The
biomes a command completes and knows are the session's plan's, never the game's table read straight.
Whatever looks for the nearest tile to a place uses one rule, `Engine.Nearest`: nearest by the square of the
distance, then the lower row, then the column further west, in squares growing outwards until no further one
can hold a nearer tile. `/find` of a biome (`BiomeMap.NearestOf`) reads the map a few tiles apart far out, with
the same ties and the same stop, and so is nearest to within that gap.
Shown by: `src/Game.Sim/Sim/Commands.cs` and its parts (`Commands.Go.cs`), `src/Engine.Core/Core/Nearest.cs`,
`tests/Game/CommandTests.cs`.

### Content names things by string

An item names the tile it places, and a tile the item it drops, by name. The layer above looks the name up; a
test checks that every name is answered and every item has its picture.
Shown by: `src/Game.Sim/Content/Items.cs`, `Tiles.cs`, `PlayTests.EveryNameInTheTablesIsAnswered`.

### A biome is a line in a table, resolved once

A biome (`BiomeKind`) names its zone, its rock and grounds, its rules of noise, what lies loose, its native
creature and how it is felt, all by string; the world's shape is a table of zones (`WorldShape`), and the two together are the world's
tables (`WorldTables`). A plan resolves them once (`BiomeRules`): names to ids, rules to fields with their salts,
and anything not answered refused with a sentence. The passes read only what is resolved. A test makes a world
from tables of its own by handing them to the plan (`TestTables`). A tile's biome is the first pass: the plan's
`BiomeMap`, from the seed and the place alone, by zones, a warp and sectors round a whole-number bearing.
The map is where things *begin*: what generation makes at a place. The biome a place is *felt* to be once the
world is played, counted from the tiles round it, is what is read at run time (below).
The map of a world (`Rendering/WorldMap`, a pixel to a tile from the plan alone) and its names
(`Ui/WorldMapView`) are what `--overview` saves.
Shown by: `src/Game.Sim/Content/Biomes.cs`, `BiomeKind.cs`, `WorldShape.cs`, `WorldTables.cs`, `src/Game.Sim/Gen/BiomeRules.cs`,
`BiomeMap.cs`, `Bearing.cs`, `Parts.cs`, `src/Game.Client/Rendering/WorldMap.cs`, `src/Game.Client/Ui/WorldMapView.cs`,
`tests/Support/TestTables.cs`, `tests/Game/BiomeTests.cs`, `tests/Game/OverviewTests.cs`, decisions 0046 and 0047.

### A border is a line in a table, and lands run together by the tile

Which land a place is of goes by its side of a line, and all that is planned goes by that. What a tile is *made of* near that line is told apart (`BiomeAt.Of`, `On`, `Cave`): rock, floor and caves of either land lie strewn in the other over a belt (`Gen/Meeting.cs`), from the place and the seed alone. What a border has of its own is a line in `Borders`: a rock, a ground, what lies loose, how much of the length has it. How far a tile of it leans to one land or the other is the tile's state, given by generation and read by the painter (`Basalt`). A place that stands on a border is a structure like any other whose site says so (`StructureSite.OnBorder`); a letter of it may name one thing on the damp side and another on the dry (`DryObject`).
Shown by: `src/Game.Sim/Content/BorderKind.cs`, `Borders.cs`, `Basalt.cs`, `src/Game.Sim/Gen/Meeting.cs`, `tests/Game/StillfireTests.cs`, `BorderPlaceTests.cs`, decisions 0172, 0173, 0175 and 0176.

## Rock in masses, and hollows in it

A mass of harder rock is a pass of its own that comes before all others (`Gen/Masses.cs`): a tile of one is wholly its. What it is made of is a line in a table (`Content/MassKinds.cs`), how large and how many are numbers (`MassShape.cs`). What was there first is laid first, without knowing of any mass: what a world has a set number of (`Landmarks`), and the broad place of a plot (`HeldPlots.cs`). The masses keep off both, and what is placed after them keeps off the masses (`Plot.Ground`, `Masses.Touches`).

A hollow is a structure like any other (`Structures.Masses.cs`), whose site says which rock it lies in (`StructureSite.InMass`). It is laid with its mass, not by a plot, and shaped by its layer before anything is laid in it (`MassHollow`, `Room`, `Masses.Shut`). So a new room is a line: its breadth, its letters, what is strewn over it.

Rock round a place that is not the land's own is a line on the structure or on the kind of valley (`Girdle`, `Gen/Girdles.cs`): sandstone round an oasis, rock under grass round a meadow and along a green valley. The line says too what is under that rock and
what lies on what is open among it (ground open to the sky, so that the day reaches it: decision 0202).

A rock's look is a hand and rows of tones (`RockSheet`, `PlainLook`), told from its place in the world and running on over its edges, so it can be dug and set down by the block. Sand that lies on its own rock says so (`GroundLook.Over`), and the two lie in each other by whole plates (`TerrainPainter.Blown.cs`). Stone that is polished is a set of grounds, and what is seen in it is drawn between the ground and the walls (`WorldRenderer.Polish.cs`).

Shown by: `tests/Game/MassTests.cs`, `HollowLookTests.cs`, `LayerRockTests.cs`, `LayerFilmTests.cs`, decisions 0180 to 0185.

### The last zone of the game's world is an island and its sea

A zone may be an island (`Zone.Island`, an `IslandShape` of numbers): it has no sectors and no end. `Gen/Island.cs` makes
its shore from the seed and answers for any tile how far it lies from the water (`Shore`), how much of a bay it lies in,
how broad the beach and the shallows are there, and where it lies between the lands (`Land`, `Pocket`); `BiomeMap.Islanded`
turns that into a biome: a kind of sea by how far out, the strand within the beach's breadth, else a land. A biome with no
rock is `Flat` (the strand, each kind of sea): `Cave` opens every tile of it onto its ground. **The coast has a rock of
its own** (decision 0163): `BiomeAt.Coast` marks the land's tiles within a few of the water or of a beach's back, whose
rock `Cave` makes the zone's `CoastWall` and whose floor the beach's sand, under the sky for the first tiles and under
the roof (`CoastGround`) after; in the shallows the same mark says rock stands in the sea. A land's caves close toward a
shore with no beach (`BiomeAt.Other` is then `BiomeMap.Solid`, no biome). What lies loose may lie by handfuls
(`LooseRule.ClumpAcross`), and a rock in the sea is a thing (`sea-rock`), not a wall. **A loose rule may lay a thing two
tiles long** (decision 0164, `LooseRule.East`: a crag): its west piece on every other tile of a row where the roll passes
and both tiles are bare, its east piece on the next by the same questions of the same two tiles, so the pieces agree
across chunks; the client paints it whole and cuts it at the line between (`ObjectArt.CragPiece`, as a short log), and a
stroke takes both (`TileKind.Piece`). A picture chosen from a mock-up comes in through an export script
(`tools/mockups/export_coast.py` into `CoastDrawings.g.cs`). What needs the whole shore (how far a tile is from it) is a coarse field worked out once, when the shore is
first asked after; near the centre there is land whatever the seed (`Island.Home`), and nothing asks. A field of noise is
read turned out of line with the tiles (`Turned`, `Aslant`), or a shore follows its grid dead straight. A new salt goes
into `Parts.Salts`. A test that looks at what lies round home measures by `RoundHome.Far`, not by the last zone.
Shown by: `src/Game.Sim/Content/IslandShape.cs`, `Tiles.Island.cs`, `src/Game.Sim/Gen/Island.cs`, `BiomeMap.cs` (`Islanded`,
`Landed`), `Cave.cs`, `Loose.cs`, `src/Game.Client/Art/ObjectArt.Coast.cs`, `tests/Game/IslandTests.cs`,
`tests/Support/RoundHome.cs`, decisions 0160, 0161, 0163 and 0164.

### A far land is grown, an isle is thrown, and each is a line

Past the lands that share the island lie the far ones (`FarLand`, `IslandShape.Far`): a biome, a share of the land, and how it lies. `Gen/Island.Far.cs` draws some throws of where they lie and takes the roomiest, then grows each from its middle over the island's coarse field until it is as large as its line says. An isle (`IsleShape`) is thrown a way out from the
middle and lies as near as leaves it its sea (`Gen/Island.Isles.cs`). Both are of the coarse field, so whatever looks round home must not ask for them, and the field is worked out on a thread of its own as a world opens. What an isle has a number of is chosen for the whole isle once somebody comes near (`StructureSite.OnIsle`, `Gen/IsleMarks.cs`), a try a tick.
A town that is an isle wide is no structure: it is told by the tile (`Gen/City.cs`), a pass of generation like any other. What lies open is strewn in drifts (`LooseRule.In`, `Apart`), and what lies in its floor are grounds with a bank round them (`BiomeKind.Grounds`, `GroundPatch`). A land may name a shore of its own (`FarLand.Shore`), and then nothing of warm sand lies near it.
Shown by: `src/Game.Sim/Content/FarLand.cs`, `IsleShape.cs`, `Biomes.Far.cs`, `src/Game.Sim/Gen/Island.Far.cs`, `Island.Isles.cs`, `IsleMarks.cs`, `City.cs`, `tests/Game/FarLandTests.cs`, `FarShoreTests.cs`, `FarLivesTests.cs`, decisions 0271, 0272, 0278 and 0280.

### What is picked comes back, and is a line

A plant that is picked and grows again is a line of `Content/Harvests.cs`: its name, whether a stubble is left of it or the plant without its fruit, and how long it takes. The tile that is left is made from that line (`Tiles.Harvest.cs`), so is its growth (`Growths.cs`), and so is its picture: a stubble is worked out from the plant's own (`ObjectArt.Harvest.cs`), and only a plant
that loses its fruit has a second drawing. New lines go at the end, since the tiles' numbers go by their order. What the plant gives is on its own tile (`Drops`, `Also`).
Shown by: `src/Game.Sim/Content/Harvests.cs`, `Tiles.Harvest.cs`, `src/Game.Client/Art/ObjectArt.Harvest.cs`, `tests/Game/HarvestTests.cs`, decision 0282.

### What stands is built in space and looked at once

A tree's crown, a mushroom, a boulder, a house of snow, a hut: each is a few rounds, limbs and flat-sided bodies in space (`tools/mockups/far/space.py`; `open/swift.py` for hundreds of them), looked at with the game's own camera and light, and written out as pixels by a script. So tops are light, fronts a step or two darker, what goes in is deep, and a second thing of the
kind is another set of numbers and no other drawing. Who lives is made with the kits the approved people and beasts were made with (`little_folk.py`, `foes/living.py`), never with a light or a size of its own.
Shown by: `tools/mockups/far/space.py`, `tools/mockups/leafcrowns.py`, `tools/mockups/open/village.py`, `tools/mockups/foes/living.py`, decisions 0274, 0276 and 0279.

### A valley is a line walked out of the seed, and a pass

A way nobody built (decision 0165). `Content/ValeShape.cs` holds the numbers and `Content/ValeKinds.cs` what one is made of in each land (a biome
names its kind, `BiomeKind.Vale`); `Gen/Vales.cs` walks the lines, keeps them by squares of 32 tiles for asking, and is the pass that opens their
tiles (`Vales.Apply`, between `Ways` and `Pits`). Two things keep it the seed's alone: **it is laid by region, not by whoever asks** (home's sure land
at once; past it a tile's valleys are those begun in the squares round its own, as far as one reaches), and **a tile far from any is told nothing**,
so no answer depends on what was asked before. What is strewn over a valley is a plot's (`Plot.Vale`, a `ValeStamp` made by
`Gen/Forms/ValeStrewing.cs` when the plot is planned): the meadow's own `Strewing` over each piece of valley in the plot's square, by chances where a
place has counts. A pattern to copy for anything long that crosses plots: reserve the plot's outermost tiles and the thing's own middle, let each plot
keep its own pieces walkable, and let a planned way win over what was strewn. A structure asks `Plot.InAVale` before it asks the map.
Shown by: the files named, `src/Game.Sim/Gen/ValeRule.cs`, `ValeAt.cs`, `ValeStamp.cs`, `tests/Game/ValeTests.cs`, `ValeShotsTests.cs`.

### A place is felt from its counted tiles

The census (`Census`) counts every kind of tile in every chunk in the world, in all its layers, and lists where its
lights are; it hears every chunk come and go and every tile change through the one door, so what it holds is what a
count afresh would find, and it is never saved. A biome's felt line (`BiomeKind.Felt`, resolved as a `Feeling`) names
the tiles that make it, each with a weight, and the score that makes it felt, over the 3 × 3 chunks round a place or
its own chunk alone. `Felt.At` works the felt biome out whenever it is asked, keeping nothing: the highest rank, then
the strongest, then the first in the table; the map where none is. Whether a place is lit is a yes or no from the
same census (`Census.Lit`), never the client's light. Run time reads the felt biome; generation reads only the map.
A natural place is felt from its own ground: a biome of no zone (a biome of places, which no map holds) has a felt
line gated by the ground underfoot (`FeltRule.Underfoot`, one read) and counted near (`FeltOver.Near`: the tiles within
its `Reach`, read from the world into a kept array only once a gate has passed), so its border is its own outline.
Anything that goes through the biomes by index asks `BiomeRule.OfPlaces` first.
Shown by: `src/Game.Sim/Sim/Census.cs`, `Census.Lights.cs`, `Felt.cs`, `src/Game.Sim/Content/FeltRule.cs`,
`Biomes.cs`, `src/Game.Sim/Gen/BiomeRules.cs`, `src/Game.Sim/Sim/Commands.Felt.cs`, `tests/Game/CensusTests.cs`,
`tests/Game/FeltTests.cs`, decisions 0060, 0061 and 0073.

### Creatures come from rules, by a director that draws from the session's chance, in a band of distance

What comes of itself is a line in a table (`Spawns`, `SpawnRule`), resolved once into `SpawnLine`s and refused with
a sentence (`SpawnRules`). One system, the director (`Spawning`), beats on a divisor of the tick, tries a few places
drawn from the session's one random source in a band of tiles round the player, and takes the lines in order: the
first whose conditions hold and whose roll passes brings its creature, which roams. It keeps nothing of its own, so
how much it draws is a function of the saved state; a beat that no line could pass draws nothing; and it never reads
the window, the camera or the zoom. A place in a lit home the player closed gets nothing, and a group's every member
passes what its first passed. What it brings roams, and is let go far away or with its chunk; what generation put
stays. A world made by hand is quiet until a test asks. Critters have a purse of their own, and a line's crowd counts
its own sort; a line of a place names its grounds, and once a beat, if nothing came, one try is aimed at them, found
in the census of the chunks round the band, never in the plan.
Shown by: `src/Game.Sim/Content/Spawns.cs`, `SpawnRule.cs`, `src/Game.Sim/Sim/SpawnRules.cs`, `Spawning.cs`,
`Spawning.Places.cs`, `Spawning.Home.cs`, `Spawning.Group.cs`, `Spawning.LetGo.cs`, `Spawning.Aimed.cs`,
`tests/Game/SpawningTests.cs`, `CritterSpawnTests.cs`, decisions 0062, 0063 and 0074.

### What a creature leaves is on its line, and what is rare comes in the end

`Drops` always, `Also` one time in so many, and `Treasure`, one in so many, counted for each kind while it is in vain, so that it is certain in the end (`Spoils`). A treasure is a name on a line, never a case in the code.
Shown by: `src/Game.Sim/Sim/Spoils.cs`, `src/Game.Sim/Content/Creatures.cs`, `tests/Game/SpoilsTests.cs`, decision 0254.

### No window shows as far as the band

The simulation says how far from the player things come (`Spawning.Near`); the client keeps every window inside
that, never the other way round. The camera's scale has a floor that keeps a window with nothing open within
`Spawning.Shown` tiles of its middle, and the world renderer paints the dark of what is not seen past `Shown` tiles of
where the player is drawn, for the windows that push the player aside; the window and the tests draw the world through
one door that sets it (`Playing.DrawWorld`). What is shown of a felt biome (its name, its song) is the client's too,
worked out each frame from the session and kept on real time.
Shown by: `src/Game.Client/Rendering/Camera.cs` (`Floor`), `WorldRenderer.cs` (`ShownAround`, `ShownOn`, `Darken`),
`src/Game.Client/Program/Playing.cs` (`DrawWorld`, the song),
`src/Game.Client/Ui/PlaceName.cs`, `PlaceNameView.cs`, `tests/Game/ViewTests.cs`, `ViewFilmTests.cs`,
`PlaceNameTests.cs`, decisions 0060 and 0062.

### A world is a plan, and chunks made from it alone

`new Plan(seed)` decides once what is where: chambers, passages, creatures, as lists that the simulation asks.
`ChunkGen.Make(plan, cx, cy)` is a pure function: noise by position and the plan, nothing carried from chunk
to chunk, so chunks come out the same in any order. Each part of the plan has a generator of its own, seeded
from the seed and the part's number. Nothing in `Game.Gen` takes a sine, a cosine or a power. `Generation`
(a system of the session) makes chunks as the player comes near, a few to a tick, and puts what lives in a
chunk there when it is made (`Life.In`: only what a place is built to hold, its chambers' creatures and its
structures' guardians; ordinary creatures come of themselves); a chunk made before and put away is brought back instead, and nothing
is put in it again.
Shown by: `src/Game.Sim/Gen/Plan.cs`, `ChunkGen.cs`, `Life.cs`, `src/Game.Sim/Sim/Generation.cs`, `NewGame.cs`, `tests/Game/GenTests.cs`.

### Generation is passes over a tile

A tile is built by passes, each a file with one function, `Cave.Apply(plan, x, y, ref cell)`, run in the order
`ChunkGen.Cell` writes out, top to bottom, as `GameSession.Step` writes out a tick. A pass writes into a `Cell`
(the tile's layers and the few facts a later pass reads) and reads only what earlier passes wrote. A pass never
reads the world: one that reads past its tile (`Loose`, the four beside it) reads its neighbours' earlier
passes worked out again, so `Make` works them out over the chunk and an apron round it (`ChunkGen.Apron`), and
`Tile` for one tile; the two agree. Which pass beats which (a torch beats a pit; the start room beats all; a
loose rule applies when its condition and roll both pass) is a rule a test holds over many seeds, not only the
golden ones.
Shown by: `src/Game.Sim/Gen/ChunkGen.cs`, `Cell.cs`, `Cave.cs`, `Ways.cs`, `Pits.cs`, `Lay.cs`, `Loose.cs`,
`tests/Game/GenTests.cs` (`EveryPlannedTorchStands`, `TheStartRoomIsAsItIsWrittenAndNothingElseLiesInIt`), decision 0045.

### A set piece is a map written as text, stamped in by each chunk it touches

`StartRoom.Map` is rows of letters; `?` leaves whatever the cave has. The `Lay` pass stamps it last, so it
overrules the cave and every structure, and nothing lies loose in its rectangle. The plan keeps passages from crossing it.
Shown by: `src/Game.Sim/Gen/StartRoom.cs`, `Lay.cs`.

### A structure is a line in a table, laid into letters when it is placed

A kind of structure (`StructureKind`) names its form, its letters and where it stands, by string; the plan resolves
the table once (`StructureRules`), refusing what will not do with a sentence. Everything is written in one table of
letters (`Letters`): the fixed letters of a text map, which mean the same everywhere, letters relative to the biome
it is laid in (`W S G P L C`), `+` a door, `@` a place to stand, `?` the cave, and a kind's own. When placed, its
form gives a rectangle of letters from the structure's own generator (a stamp in one of eight turnings, rooms grown
over a grid of slots by a bounded walk, pieces joined at their doors with bounded tries, or a natural place grown in
rings: round lobes in a row, bands by depth from the outline in, things strewn by rules of nature (decision 0080: `Content/RingStrewn.cs` the rule, `Gen/Forms/Strewing.cs` the engine, each line from a generator of its own) so that what blocks never cuts the walk
from its door, `Forms/Ringed.cs`, decision 0070), and the
letters are resolved in the biome there into a `Laid`: its tiles, a mask for `?`, its doors, its `@` and `C`
places. Laying is one path for every form. What a structure is built to hold (its biome's native creature at each
`C`) is put there with its chunk (`Life.In`); the console finds the nearest of a kind (`Commands.Structures.cs`), and
the map outlines each one. Where it stands is decided from the seed alone before any chunk asks,
by cost (the first area's, `Plan.Sites.cs`), and its doors are joined to the ways by `Joining`; the `Lay` pass then
stamps it into every chunk it touches, so it is the same whichever chunk is made first. A plan's list of what was
placed (`Plan.Placed`) says what generation put there; what is there now is read from the tiles.
Shown by: `src/Game.Sim/Content/Structures.cs`, `StructureKind.cs`, `src/Game.Sim/Gen/Letters.cs`, `Laid.cs`,
`StructureRules.cs`, `Forms/Stamp.cs`, `Forms/Grown.cs`, `Forms/Joined.cs`, `Forms/Ringed.cs`, `Plan.Sites.cs`, `Joining.cs`,
`tests/Game/StructureTests.cs`, `tests/Game/PlaceTests.cs`, decisions 0052, 0053 and 0070.

### A set piece too large for one map is written in several, laid over each other

The temple (`TemplePlan`) is three maps of one size: its ground and walls, what stands on it, and a number a tile for its moss. They are read together
when it is laid (`Laid`), and `StructureRules` refuses maps that do not match. What one letter cannot say, a letter's `State` does. The maps were written by a script from the mock-up the
owner chose, so that what was approved is what is built.
Shown by: `src/Game.Sim/Content/TemplePlan.cs`, `Structures.Temple.cs`, `tests/Game/TempleTests.cs`, decision 0120.

**A place where something happens** is a stamp, a system of its own and a view of its own: the plan in `Game.Content`, what goes on in `Sim/<Place>/` (what is done for good written in tiles, what is under way in a small state that is
saved and hashed), its save in `Saves/<Place>Json.cs`, its pictures in `Rendering/<Place>/` with a `Scene.<Place>.cs` that lists what moves and shines each frame, and its sounds in `Audio/SoundLibrary.<Place>.cs`.
Shown by: `src/Game.Sim/Sim/Keepers/`, `src/Game.Sim/Sim/Starwell/`, `src/Game.Client/Rendering/Keepers/`, `tests/Game/WonderTests.cs`, decisions 0125 and 0126.

**A place with much to do in it** has one list of what can be used: where each thing's foot is, how large it is seen, from how far off it may be used, and only while it can be. The key and the click both ask that list, one for the nearest and one for the thing under the pointer, and the client lights what the key would use. So a new
thing is written once, and what is lit is what answers. Shown by: `src/Game.Sim/Sim/Blushgrove/Blushgrove.Uses.cs`, `src/Game.Client/Rendering/Scene.Grove.Use.cs`, `tests/Game/GroveStoryTests.cs`, decision 0137.

**A place where people live** is spots and a calendar. A spot is a place where somebody can be, with the tile one comes to it from and the way one looks there; the plan's script writes them. What somebody does next is weighed (`Tavern.Rounds.cs`), never a list they run by. Who is there on which day is worked out from the seed, the person
and the day, so it can be asked at any time and is never kept; the people themselves are there only while the player is near, and whoever comes back finds them where they would be by then. What the player says is an order; what they say among themselves is the client's.
Shown by: `src/Game.Sim/Sim/Tavern/`, `src/Game.Sim/Content/Folks.cs`, `src/Game.Client/Rendering/Scene.Tavern.Folk.cs`, `tests/Game/TavernLifeTests.cs`, decisions 0140 to 0145.

**A fight in parts** is a being that does one act at a time. What he does now and since when is a small state that is saved and hashed (`DareState`); what he does next is drawn from a row of tricks for each part (`Dare.Tricks.cs`), a file to each new kind of trick; what
happened in a tick is told as moments (`DareMoment`), and from those the client makes its sounds, its sparks and what the house calls out. Every blow has its sign, as long before as its number says, and what is drawn on the floor and what hurts are worked out from the same numbers. A fighter in the tests plays
it by what can be seen, so many hundredths of a second late, and that says how hard it is. Shown by: `src/Game.Sim/Sim/Dare/`, `src/Game.Client/Rendering/Scene.Dare.cs`, `tests/Support/DareFighter.cs`, decisions 0149, 0152 and 0153.

**Words over somebody's head** are a mark that says so (`Mark.Words`). Once the frame's view is known they are moved into the window and out from under what the interface shows in its corner, never with a jump (`Scene.HoldWords`, `Layout.Corner`). Shown by: `src/Game.Client/Rendering/Scene.Words.cs`,
`tests/Game/WordsTests.cs`.

**A place where nearly every tile is a picture of its own** is laid by a list, not by letters: letters say its ground, and `StructureKind.Sets` says of each kind of thing where it lies and in which state. One broader than a plot lies over several (`PlotsAcross`), each plot laying its own part. Shown by: `src/Game.Sim/Content/BlushgrovePlan.cs`,
`Structures.Blushgrove.cs`, decision 0137.

**A place that is only there to be found** is a stamp and its pictures, and what moves in it is the client's: the mock-up's script writes its map (`Content/<Place>Plan.cs`) and its drawings (`Art/<Place>Drawings.g.cs`), `Structures.<Place>.cs`
says what the letters mean, and `Scene.<Place>.cs` adds what lives there. A thing over many tiles is cut into pieces, a state to each (`StructureKind.Marks`). Shown by: the hidden beach and the forest path, decisions 0130 and 0131.

**Water that moves** is a `LivingLook` on a ground's `WaterLook` and nothing more: `Rendering/Water/OpenWater.cs` finds it, and `Surf`, `Flows` and `Banks` make a sea or a brook of it. What stands in water and is walked on (a landing, a stepping
stone) is a ground of its own that `TerrainPainter.WaterUnder` names the water of. Shown by: `TerrainLooks.cs`, decisions 0128 to 0131, `tests/Game/LivelyPlacesTests.cs`.

**A water with no far shore is kept by the chunk and painted a window at a time** (decision 0162). A pool is one body, held whole; a sea is not, so what never changes of it is worked out once a chunk from the tiles (`SeaChunk`: its shore, its bed, the
still water over it), and a frame is painted from that for the window alone, by the clock and the place and nothing kept, so that any two windows show the same water. What is costly and unchanging goes into the chunk; what moves is a few look-ups a
pixel. A chunk is made some steps a frame while it is far (`Rings.Ready`), and at once only if it is in sight unmade; a painting is spread over two frames where frames come faster than the water moves. Whoever stands in it tells the renderer how
much of them is under (`Mover.Sunk`), and the water shows that part. Shown by: `src/Game.Client/Rendering/Sea/` (`OpenSea.cs` is the hub), `Art/Terrain/SeaLook.cs`, `tests/Game/SeaTests.cs`, `CoastShotsTests.cs`, `CoastFilmTests.cs`.

**What is hidden to be found is two tables and a pass** (decision 0168). What lies somewhere is a line (`Finds`: its tile, how long, where, its share, what it holds, whether it comes again); what is in it another (`Hoards`: what it always holds, groups it holds so many lines of, treasures of which it holds one); where, a pass of generation says from the seed alone, square by square (`Washed`), so that
anybody may ask it for the nearest without a world being made. The system that opens it (`Shore`) keeps only what the tiles do not say. A new hiding place on land goes the same way. Shown by: `src/Game.Sim/Content/Finds.cs`, `Hoards.cs`, `Gen/Washed.cs`, `Sim/Shore/`, `tests/Game/ShoreTests.cs`.

**What holds things is the bag numbered on** (decision 0169). A chest's slots follow the bag's own, and can be reached for as long as it is open; so a click on one, a half stack, a drag, shift, the gamepad and the preview are what they are for the bag, with no second set of orders. What is in it is kept beside the world, by its tile (`Chests`), since a chunk has no room for it; what takes the tile away lets it fall out. Another
thing that stores (a barrel, a shelf) is a tile that says so. Shown by: `src/Game.Sim/Sim/Chests/Chests.cs`, `Sim/Bag.Chest.cs`, `src/Game.Client/Ui/Interface.Chest.cs`, `tests/Game/ChestTests.cs`, `ChestWindowTests.cs`.

**What stands over several tiles is one thing** (decisions 0207 and 0209). Its kind says how many (`Wide`, `Deep`); each of its tiles has in its state which part it is and, over that, something of the thing's own (a logo, a lid, somebody in a bed). `Building` sets all of it down or none; whatever takes one part takes them all; its front row alone is drawn, a piece to a tile. A shelf, a table or a stove goes the same way.
Shown by: `src/Game.Sim/Content/Tiles.Furniture.cs`, `src/Game.Client/Art/ObjectArt.Home.cs`, `tests/Game/HomeChestTests.cs`, `BedTests.cs`.

**What is seen of something already done is told, and nothing waits for it** (decisions 0208 to 0210). Things put away are in their chest at once; that they fly there, one after another, is an event (`Tossed`) the client shows for as long as it likes. So are the letters of sleep and the light of a morning (`Rest.Told`). Shown by: `src/Game.Sim/Sim/Chests/Toss.cs`, `src/Game.Client/Rendering/Scene.Tosses.cs`, `Scene.Rest.cs`.

**A small place is a line, a thing that is handy, and one moment that is told** (decision 0213 on). Its map or its rule is a line in `Content/Structures.Sites*.cs`; what one can do there is a tile with `Handy`, offered and used in `Sim/Sites` (or, with more to it, a system of its own beside that, whose state is there only while something is under way); what has been done for good is tiles; and every moment of it is told (`Told`), for the scene to
show and the soundscape to say. A place that knows only one answer to whoever comes is not finished: there is a careless way, a clever one, and best a kind one too. Shown by: `src/Game.Sim/Sim/Sites/Sites.Bees.cs`, `Sites.Roof.cs`, `Sites.Bell.cs`, `src/Game.Client/Rendering/Scene.Bell.cs`, `tests/Game/SiteTests.cs`, `RoofTests.cs`, `BellTests.cs`.

**A thing one uses is told by its line; only what lasts has a system** (decision 0236). How a shot slows, leaps on, bursts, burns or litters is on its `ShotKind`; what happens as a thing is used is its `Trick`; what a drink does is its `Draught`. Only what goes on after the press (a fuse, a straw man, a wren, a bridge that rolls) is kept, in one place, saved and hashed, and every moment of it is told (`KitMoment`).
Shown by: `src/Game.Sim/Content/Items.Useful.cs`, `Shots.cs`, `Draughts.cs`, `src/Game.Sim/Sim/Kit/`, `src/Game.Client/Rendering/Scene.Kit.cs`, `tests/Game/KitTests.cs`.

**What costs too much to find at once is looked for ahead** (decision 0169). Where a grotto fits takes hundreds of tiles asked. The looking is an object that remembers how far it has come (`GrottoLook`) and does one small piece when asked (`Grottos.Further`); generation asks it a piece a tick for the squares the player is coming to, and whoever needs the answer first asks for all the pieces that are left. Both ways end in the same answer, which a test plays.
Shown by: `src/Game.Sim/Gen/Grottos.cs`, `GrottoLook.cs`, `Generation.cs`, `tests/Game/GrottoTests.cs`.

**A creature with several moves** (decision 0263) has a list of them on its line (`CreatureKind.Moves`, `MoveKind`): a blow or a shot by name, from how far off to how far off, how often, and from which share of its health. `States/Repertoire.cs` picks one as its turn comes and keeps to it while it fits; `Mob.Moves.cs` answers what its blow, its shot and its reach are now, so that nothing else

**What one does that no other does is a habit on its line** (decisions 0170, 0256, 0265), and a file of its own in `States/` or beside it: `Hides` with `Rises` and `Wakes`, `Brittle` (a blade slides off, `BlowKind.Cracks` breaks it), `Flees` with `FleeFor`, `FleeSpeed` and `FleesFor` (`States/Flee.cs`), `Tunnels` (`States/Tunnel.cs`), `Rouses` (`Sim/Rousing.cs`). A new one that needs to remember something keeps it in `Mob.<Subject>.cs`, in `ThingsJson` and in `Hashing`, and a test saves it in the middle of it. Shown by: `tests/Game/OddTests.cs`.

**What is so at a place for a while and many things ask about** (decision 0269) is a question of the session's with one answer: `s.Rain.At(x, y)` is asked by fires, torches, whoever is on fire, the growth table and the angler, and says yes under a cloud that rains and where a bottle of it was broken. Nothing is told that it rains; it asks. A

**What is small comes in a round of its own** (decision 0270): the spawn director has two rounds in turn, and a line is in one of them by its creature. Both ask the same of a place (`Spawning.Places.cs`); what differs is the purse, how many tries, and where they are aimed. A third sort would be a third round with a purse, never a cap shared by more.

**A thing that is another thing, caught or put away, is made from its line** (decision 0270): the forty things in the bag are written by `Items.Netted.cs` out of `Netted.All`, as the bowls' fish are out of `Fishes.All`: a name, a worth and a page are said once.
growth line that waits for dry weather says `Dry`. `src/Game.Sim/Sim/Rain.cs`.

**What hangs in the air, or lies on the ground, for a while** (decision 0266) is a cloud: a line of `Content/CloudKinds.cs` (how far it reaches, how long, what it does and how often), begun by `s.Clouds.Begins(kind, x, y, of)`, by a blow or by a shot that `Clouds`. `Sim/Clouds.cs` asks each tick who is in one. It is hashed and not saved. What of it is seen is `Scene.Foes.Plants.cs`. What grows and
does not go anywhere is `Rooted`; what goes out from where it grows is `Tether`ed to `Mob.Root`; those that go one behind another are `Files`.
asks its kind's line. What it means to do, what it did last and how often it has called for help are saved and hashed. What is about to happen on the floor is drawn by `Art/WarnArt.cs`, made ready as the game starts.

**A creature that is a sculpture is drawn by poses** (decision 0170). A script looks at it from four sides (the goblins, the dead and the raven thieves from six, decision 0261) in everything it does and packs that (`export_backs.py`, `BackDrawings.g.cs`); the client unpacks it when one is first seen (`BackPictures`); which pose shows is worked out each frame from the creature alone (`Scene.Backs.cs`: its state, how long it has been in it, what its blow says, and, for a step, where it is on the ground), and nothing is kept but what it was seen
doing in the last frame, for the dust that throws up. Another family goes the same way: the enemies of the wide world (decision 0256) are figures of `tools/mockups/foes/poses.py`, each with the poses it needs by name, one file of them all (`export_foes.py`, `FoeDrawings.g.cs`, `FoePictures.cs`), and a `Scene.Foes.<Family>.cs` that says which shows. Shown by: `src/Game.Client/Art/BackPictures.cs`, `Rendering/Scene.Backs.cs`, `tests/Game/BackTests.cs`, `WalkTests.cs`.

**How a creature bears itself in a fight is a line of data and a small set of ploys** (decision 0171). `Content/Manners.cs` has one `MannerKind` to a creature; `Sim/States/Chase.cs` asks whether it strikes now (rested, near enough, its turn), and otherwise `Ploys.cs` steps whatever it is up to, one file for all of them; `Sim/Crowd.cs` is all that goes on among several (turns, room, spreading). A trick only one or two have is a state of its own beside them (`Shell.cs`, `Charge.cs`). A chance is drawn as it makes up its mind, never each tick. How hard it comes out is measured by somebody who plays by what can be seen (`tests/Support/BeastFighter.cs`), and filmed on a stage (`FightStage.cs`).

**What strikes what is worked out from the pictures themselves, by the clock** (decision 0167). Where a thing meets the water is read from the picture it is drawn with (`Waterline`), never written down beside it, so it is true for whatever is
drawn next. What stands in the way of the waves is told once a chunk, as a map of how much comes to each place and how late; when a wave is at an edge is then a question of the clock and the place, asked afresh each time, and what it throws up is
laid into one field of water each frame, whose skin is what is drawn. Nothing is kept from one frame to the next, so any window shows the same, and a thing that moves is asked about in the same way as one that stands. Shown by:
`src/Game.Client/Art/Waterline.cs`, `Rendering/Sea/SeaChunk.Waves.cs`, `OpenSea.Strikes.cs`, `WaterSheet.cs`, `Rendering/Scene.Spray.cs`, `tests/Game/WaveTests.cs`.

### What there is a set number of is placed first, for the whole world

One plot in so many leaves some worlds without. A site that says `InWorld` has its plots chosen once from the seed (`Landmarks`): every plot of its biome in order of a hash,
the first with room taking it. It is a cache like the plots', never saved. On the island they are chosen near home, every tile of their plots within its sure land (decision 0160), and they keep
`Landmarks.Apart` from each other, as every other structure does from them: no ground lies within the feel of two great places.
Shown by: `src/Game.Sim/Gen/Landmarks.cs`, `Plot.cs` (`PlaceStructures`), `TempleTests.EveryWorldHasItsTemples`, decision 0120.

### A key place is a line in a table, fixed when the world is made

A key place (`KeyPlace`) names a stamp written facing north, the zone at whose edge it stands, how many and how far
apart. The plan places key places first, at bearings its generator draws (`Plan.Keys.cs`), turns each to face out,
and gives it a way out (`Key.Way`) through the band beyond: the one kind of way the Ways pass opens in solid rock. The
plot where that way ends joins it like a door. The gates are the first.
Shown by: `src/Game.Sim/Content/KeyPlace.cs`, `Structures.cs` (`Keys`), `src/Game.Sim/Gen/Plan.Keys.cs`, `Key.cs`,
`tests/Game/KeyPlaceTests.cs`, decision 0054.

### Past the first area, the world is planned in plots: a cache that decides nothing

A plot is a square of 64 tiles, planned from the seed and its place alone when first asked for: its doors on its
edges (each placed by the edge alone, so both neighbours agree), its biome's hollows, and passages joining them,
nothing reaching more than `Plots.Reach` past its edge. The plan keeps plots in a cache of its own, which is never
saved, never iterated, and never decides when anything happens: `Generation` plans a few a tick ahead of the chunks
that will need them, and a chunk made in its turn plans what it still needs. The test of it is that a game which
forgets its plots every tick is the same game. A new thing a plot plans keeps to its plot and is planned by its
generator in a fixed order.
Shown by: `src/Game.Sim/Gen/Plots.cs`, `Plot.cs`, `Ways.cs`, `src/Game.Sim/Sim/Generation.cs`, `tests/Game/PlotTests.cs`,
decision 0053.

### A passage is laid only where it can be walked; what it cannot reach is left to the pick

What joins places in generation is one function (`Joining.Join`), given the tiles a passage may run through (what the
Ways pass opens there, off what is laid over it) and the bounds of its bends. It takes the first bend that can be
walked, and never lays one that something would cut; a place it cannot join is left for the player to dig to, never
behind what no pick of the time breaks. The clearings before a structure's doors (`Clearing`) are chambers like any
other in the plan's or the plot's list; the bays round it, a few hollows against its edge, are the structure's own
(`Laid.Bays`, asked by `Laid.Hugs`, which never opens a pocket it walls in); the same pass opens both. The test of reaching is a search over whole worlds that may dig at a cost (`tests/Support/Reach.cs`,
the one flood fill the tests share, over worlds and over letters), many worlds made side by side, each from its own
plan, and checked in order.
Shown by: `src/Game.Sim/Gen/Joining.cs`, `Clearing.cs`, `Plan.cs` (`PassageOpens`), `Plot.cs`, `tests/Support/Reach.cs`,
`tests/Game/ReachTests.cs`, decision 0053.

### A kept file is written whole, and read with the copy before it

`Storage.Write` writes a file beside its old self, flushes it to the disk and moves it into place, keeping the
old one as `.bak`, and on Linux and macOS flushes the folder after the move (`FolderSync`). `Storage.Read`
takes a function that throws `InvalidDataException` for bytes it cannot read; it tries the file, then the
`.bak`, sets aside what it could not read under a name nothing writes to, and puts a copy read from the `.bak`
back in the file's place, so a recovery is said once. Errors of the file system are thrown, not taken for
unreadable files, and a file that could not be read is never written over. `Storage.WriteOver` writes in
place of a file not worth keeping as the copy before; `Storage.Hold` keeps a file open against other copies
of the game. The engine knows nothing of what is in the files.
Shown by: `src/Engine.Core/Platform/Storage.cs`, `FolderSync.cs`, `tests/Engine/StorageTests.cs`, decision 0024.

### Small state is JSON, read field by field with a default for each

Written by hand with `Utf8JsonWriter`, one line to a field; read by hand with `JsonFields`, each field with
its default beside its name. A field missing is noted quietly, one of the wrong kind is noted as lost, one not
known is left alone and noted; the notes are how a loader says what it could not read. A field a file cannot
do without (`Required`) has no default: without it the file is unreadable. Things go by name, never by id.
Doubles come back to the bit.
Shown by: `src/Engine.Core/Platform/JsonFields.cs`, `src/Game.Sim/Saves/ThingsJson.cs`, `WorldJson.cs`,
`src/Game.Client/Program/Settings.cs`, `tests/Engine/JsonFieldsTests.cs`, decision 0025.

### How far off anything is there: the rings

Every distance from the player at which the world is made, alive, painted or let go is in one table, `Rings`, each ring
inside the next, all far past what a window shows. A system that wakes by nearness asks `Rings.Ready` (and `Rings.Leaves`
to let go), a large place is found from the plan (`PlaceFinder`), a scene leaves a thing out when it is `Far`, and what is
small and many when it is `OffScreen`; the renderer looks at all within `Rings.Buffer` tiles of the view and draws what
touches it (`Picture.Reaches`, `WorldRenderer.Touches`). A chunk's lists are made without its pictures (`ChunkBaker.List`),
and its pictures a strip a frame ahead of need (`PaintAhead`). A new place is added to the list of `InSightTests`, which
compares the rim of a window, from eight sides, with the same place in the middle of a broad one.
Shown by: `src/Game.Sim/Sim/Rings.cs`, `PlaceFinder.cs`, `src/Game.Client/Rendering/WorldRenderer.cs`, `Scene.Grove.cs`
(`Far`, `OffScreen`), `tests/Game/InSightTests.cs`, `RingsTests.cs`, decision 0151.

### The world is put away, and brought back as it was left

`Keeping` puts away every chunk more than six chunks from the player, with the creatures and drops in it (but
those that roam, which are let go), into the session's `IChunkKeeper`, and steps creatures and drops only within five. `Generation` asks it to bring
a chunk back before it would make one, and is told what became of it (`Brought`): a chunk kept but not to be
read just now is never made in its place, but asked for again. The simulation knows only the seam;
`KeptAside` keeps chunks in memory, `Game.Saves.Regions` in region files.
Shown by: `src/Game.Sim/Sim/Keeping.cs`, `IChunkKeeper.cs`, `KeptAside.cs`, `Generation.cs`,
`src/Game.Sim/Saves/Regions.cs`, `tests/Game/SavingTests.cs`, decision 0026.

### A save is copied on the main thread and written by a worker

`Saving` asks `Regions.Snapshot` for copies of the chunks changed since they were written, and `WorldJson` for
`world.json`'s bytes, in a moment; a worker packs the chunks into region files (`RegionFile`, `ChunkRecord`)
and writes them, `world.json` last. One save at a time. When it is done, `Regions.Saved` marks what it wrote
and lets go of what was kept in memory only until then. The worker never touches the session. A save waits
rather than write over a region file it could not read.
Shown by: `src/Game.Sim/Saves/Saving.cs`, `SaveJob.cs`, `SaveResult.cs`, `Regions.cs`, decision 0024.

### What the player has seen is theirs, not the world's

What is only ever shown, and decides nothing, is kept beside the world and not in it: the map (`Chart`) is not hashed, has a
file of its own that need not be of the same save, and is begun again if that file cannot be read. What it hands to the save's
worker is shared, not copied: a sheet changed after that is copied first (`Chart.Share`).
Shown by: `src/Game.Sim/Sim/Chart.cs`, `src/Game.Sim/Saves/ChartFile.cs`, `src/Game.Client/Ui/MapSheet.cs`, decision 0155.

### A line of errands is words; what the world does for it is its own code

`ErrandLines.<Who>.cs` holds a line: what somebody asks, one errand after another, with every word that is said. `Sim/Errands` knows what is under way and when it is done; the talk, the
sign over the head, the corner of the screen, the map, the book and the save ask it and need nothing for a new line. What an errand wants of the world is named on it (`Lead`: a kind of
place, a flower that grows there, a thing that lies there and how) or is a rule of its own beside it (`Sim/Herbal`, `Errands.Waits.cs`), which tells it `Did("…")`. Nothing an errand needs is
part of generation: it is there while the errand is, and found again if it was lost.
A line is played through whole in a test, by what a player can do: `LinePlay` asks for it, takes it on and hands it in; between that the test does the thing itself.
Shown by: `src/Game.Sim/Content/ErrandLines.Agnete.cs`, `src/Game.Sim/Sim/Errands/`, `src/Game.Sim/Sim/Wild/Spots.cs`, `tests/Support/LinePlay.cs`, `tests/Game/HerbalTests.cs`, decisions
0156 and 0158.

### What one learns opens a recipe

A recipe with `RecipeKind.Learnt` is one that somebody teaches: the crafting window shows it from the start with who knows how, and it can be made once that errand is done
(`Crafting.Known`). Nothing of it is kept apart: what is known is asked of the lines.
Shown by: `src/Game.Sim/Content/Recipes.cs`, `src/Game.Sim/Sim/Crafting.cs`, `src/Game.Client/Ui/CraftingView.cs`, decision 0158.

### A world is opened whole, by one copy of the game

`SavedGame.Open` holds the world's `.lock` (`Storage.Hold`), reads `world.json`, and looks over every region
file before anything else is read: one from a save later than `world.json`'s did not finish, and is set aside
with the copy before it put back. A world opens only in the version of the game that began it: a `world.json` of
another format or begun with another generation, or a region file of another format, earlier or later, is another
version's (`AnotherVersionException`), and the world is not opened and not touched (decisions 0050 and 0065). Then the chunks `world.json`
lists come back without what their records hold besides, and the rest come back as the player walks, from
files of that save or before. An `OpenedWorld` is let go of (`Dispose`) before the world is opened again: the
window does it on closing (`Playing.Close`), a test does it itself. What the file system refuses at opening is
tried a few times (`SavedGame.Tries`); a world that still cannot be opened is not opened at all
(`WorldUnavailableException`): the title stays and says why, leaving the settings alone. A region
file that cannot be read during play is tried again every 30 ticks, never by waiting. Each way a save went
wrong that review found has a test of its own.
Shown by: `src/Game.Sim/Saves/SavedGame.cs`, `Regions.cs`, `OpenedWorld.cs`, `WorldUnavailableException.cs`,
`tests/Game/SaveRecoveryTests.cs`, `tests/Game/SavedWindowTests.cs`, decision 0024.

### Luck is stirred on opening, never in a tick

Fresh luck reaches a session one way: a stir given to `SavedGame` or `NewGame` as a world is opened or begun, mixed
into the session's random state alone, never the plan's generators, so the world's layout never moves. The window
gives the stir, from the operating system (`Entropy`) or the command line; the simulation never reads the operating
system. A stir is kept where a session can be played again from it: a line of `luck.txt` before the first tick, the
save's `stirs`, the console. With none, an opening is exact, and saved, loaded and played on is played straight
through. The window's path takes its entropy with no default, so nothing is given the operating system's unasked:
`App` alone names it, and a test gives `TestLuck.Never`, which fails if drawn, and opens with `--exact`.
Shown by: `src/Game.Sim/Sim/Luck.cs`, `src/Game.Sim/Saves/SavedGame.cs` (`Record`), `Stir.cs`, `WorldJson.cs`,
`src/Engine.Core/Platform/Entropy.cs`, `src/Game.Client/Program/App.cs` (`StirFor`), `Options.cs`,
`tests/Support/TestLuck.cs`, `tests/Game/LuckTests.cs`, decision 0064.

### A time written down, fired when due, near or as it comes back

What changes with time is a line of a table (`Growths`, `GrowthRule`), resolved once into `GrowthLine`s and refused
with a sentence (`GrowthRules`). A tile of such a kind keeps, in its chunk, the tick it is due and the lot it was
drawn (`TileTimer`, `Chunk.Timers`): set by `Growth` as the tile comes through the world's one door, dropped by any
other change to it, and saved, hashed and kept with the chunk wherever it goes. `Growth.Step` fires what is due in
the chunks in the world; `Keeping.BringBack`, the one way a chunk comes back, fires what came due while it was away
(`Growth.CatchUp`) before anything acts in it. A chain's next due is counted from the last due, not from now, and a
firing draws no chance, so a chunk is the same tile for tile and timer for timer near or away. Nothing is stepped
while away, and nothing spreads: a timer changes its own tile and reads nothing else. A test of it plays tables of
its own with growths of seconds. What is planted is a line with grounds (`GrowthRule.On`), which `Building` asks; how
many a thing gives is drawn in one place (`Luck.Count`), only when there is a range.
Shown by: `src/Game.Sim/Sim/Growth.cs`, `GrowthRules.cs`, `GrowthLine.cs`, `src/Game.Sim/Worlds/TileTimer.cs`,
`Chunk.cs`, `src/Game.Sim/Content/Growths.cs`, `GrowthRule.cs`, `src/Game.Sim/Sim/Keeping.cs` (`BringBack`),
`Building.cs`, `Luck.cs`, `tests/Game/GrowthTests.cs`, `GrowthCostTests.cs`, `TimerTests.cs`, `GivenBackTests.cs`,
`PlantTests.cs`, decisions 0065 to 0067.

### Saved, loaded and played on is played straight through

The session's `Hash` covers everything that decides what happens next (`Hashing.cs`). A scripted run is played
straight through, and saved, loaded and played on from several moments; the hashes agree at the moment of
loading and at the end. A field of state not saved, or not hashed, breaks it.
Shown by: `src/Game.Sim/Sim/Hashing.cs`, `tests/Game/SavingTests.cs`.

### A test that writes files has a folder of its own

`new TempFolder(name)` is an empty folder under `build/tmp`, taken away when the test is done. A test of the
window's saving gives `App.Open` that folder with `--data`, and the seed new worlds get. A test that saves on
the worker ends with `SaveNow` and lets go of its world before its folder is taken away, or the worker writes
the folder again. A test of what happens while a save is being written holds the worker at its start
(`Saving.HoldWrites`, a seam for tests alone) rather than count on it being slow, and lets go of it in a
`finally`.
Shown by: `tests/Support/TempFolder.cs`, `tests/Game/SavedWindowTests.cs`, `tests/Game/InterfaceTests.cs`
(`APauseWhileASaveIsBeingWrittenSavesWhenItHasFinished`).

### The player is told in a sentence, and the console in full

What went wrong is a short sentence for the player, shown at the top of the window a while (`Notices`,
`NoticeView`); the reasons the files gave go apart, to the console (`OpenedWorld.Details`,
`Regions.Details`, `Playing.Details`), where every notice goes as well.
Shown by: `src/Game.Client/Ui/Notices.cs`, `NoticeView.cs`, `src/Game.Sim/Saves/SavedGame.cs`.

### Golden worlds are pinned on purpose

A fixed set of seeds is pinned by a hash of every layer of the golden area (16 by 16 chunks round the centre)
and of a border window (6 by 6 chunks where two biomes of the ring meet), and of what generation puts living in
their chunks (`Life.In`, creature and tile, in order), and two seeds are kept in full as text
in `tests/Golden/` (`world-n.txt`, `border-n.txt`). A test that fails says what the hashes are now and which
tiles differ. To change generation on purpose: raise `Plan.GenVersion` to the next number of the milestone's
range (decision 0050), paste the new hashes into `GenTests.Golden`, and copy `build/golden/*.txt` over
`tests/Golden/`. The rules every world must keep are checked for every golden seed: every tile its biome's rock
or floor, what lies loose by its biome's rules, each biome of the ring open in the window, the great wall whole.
Shown by: `tests/Game/GenTests.cs`, `tests/Golden/`.

### A test world is a map written as text

`new TextMap("#####", "#.@.#", "#####").ToWorld()` is a world, and `Mark('@')` is a place in it.
Shown by: `src/Game.Sim/Gen/TextMap.cs`, `tests/Game/WorldTests.cs`.

### Sound is made offline, and mixed in blocks that wait for nothing

A sound is a recipe of gestures laid on a `Tape` (`Gestures`), finished clean at a level by `Tape.Peak`, made
into a few takes from seeds once (`SoundBank`). The `Mixer` mixes blocks of 256 samples: 48 voices, a most per
sound kept by the oldest giving way in its own voice, a bus for sounds and one for music, a look-ahead
`Limiter`; every start, stop and change fades. The game posts plain `MixOrder`s through an `OrderQueue` (one
writer, one reader, a fixed ring) that the mixer drains at the start of each block; a setting (a bus's volume,
the song wanted) is not queued but read by the mixer at each block, the latest winning. So the same orders
before the same blocks give the same samples, live (`AudioOut`, SDL3's stream pulling on its thread) or offline
(tests). Nothing on the mixer's thread is made, waited for or locked; counters are volatile fields. Tests
measure pitch, loudness and clicks (`Measure`).
Shown by: `src/Engine.Core/Audio/`, `src/Engine.Fna/Audio/AudioOut.cs`, `tests/Engine/TapeTests.cs`,
`MixerTests.cs`, `AudioOutTests.cs`, decisions 0040 and 0041.

### The simulation says a sound, a table names it, the library sounds it

The simulation says what happened and where (`Sounds.At`), with a name from a content table, by family
(`TileSounds`, `BodySounds`, a blow's or a shot's, `Cues`), and draws nothing; the interface raises its own
(`UiSounds`, `Interface.Cue`). The client's `Soundscape` hears both, from the side and distance of the player,
with a random source of its own, and posts to the mixer. The library (`SoundLibrary`, a file a subject) says how
each name sounds. A test reads the names both ways; another plays with and without a listener and compares the
world's hash. What a place gives of itself, with no one doing anything, is a line of a content table too
(`Ambience`), but the simulation never says it: the soundscape scans the tiles within hearing on real time and plays
each line at most once a wait (`Soundscape.Ambient.cs`), so the world is the same heard or not. A creature's call
is a field of its kind, heard the same way: once a wait by its id, kept nowhere (`Soundscape.Calls.cs`).
Shown by: `src/Game.Sim/Sim/Sounds.cs`, `src/Game.Sim/Content/TileSounds.cs`, `SoundNames.cs`, `Ambience.cs`,
`src/Game.Client/Audio/`, `tests/Game/SoundTests.cs`, `tests/Game/AmbienceTests.cs`, `CritterArtTests.cs`, decisions
0042, 0074 and 0075.

What lives for the eye alone goes the same way: birds (`Game.Client/Life/Flock`), the leaves they shake (`Leaves`), the shore's gulls (`Gulls`) and its crabs (`Crabs`) read the tiles round the player, move
by the game's clock with a random source of their own, and are drawn as movers; nothing of them is saved or hashed, and
the world plays out the same with them or without them. Shown by: `src/Game.Client/Life/`, `tests/Game/BirdTests.cs`, `ShoreLifeTests.cs`,
decisions 0101, 0102 and 0168.

### A song is text, checked as it loads, played as it goes

A song is lines of text: settings, chords by name, melodies, and an arpeggio, a bass and a pad drawn from the
chords (`Song.Parse`), every bar counted and a slip named. A `SongBook` holds the songs and the `Instrument`s
(numbers, not code), and the mixer plays a song note by note on its music bus, looping it with no seam. Which
song plays is the soundscape's, by place: the title's on the title, and in a world the felt biome's
(`BiomeKind.Song`, `Music.For`), settled as the place's name is (`Playing`, decision 0060). A song is a partial file
of `Music` of its own (`Music.Cave.cs`, `Music.Daylight.cs`), named in `Music.Songs`.
Shown by: `src/Engine.Core/Audio/Song.cs`, `Mixer.Music.cs`, `src/Game.Client/Audio/Music.cs`,
`tests/Engine/SongTests.cs`, `tests/Game/MusicTests.cs`, decisions 0044 and 0075.

### Sound is listened to, as pictures are looked at

`SoundRenderTests` writes every take, both songs past their seams and a stretch of play at the default volumes
to `build/sounds/` as WAV files (`Wav`), with `list.md`: what each is, how long, how loud. CI uploads them.
Shown by: `tests/Game/SoundRenderTests.cs`, `src/Engine.Core/Audio/Wav.cs`.

### Everything built goes under `build/`

Binaries, native libraries, screenshots and packages. The tree holds only what is written by hand.
Shown by: `Directory.Build.props`, `tools/build-natives.sh`.
