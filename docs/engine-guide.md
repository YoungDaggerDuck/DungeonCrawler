# Engine guide: a top-down pixel-art sandbox in C# on FNA

**What this is.** A blueprint for the engine and the code structure of a top-down, tile-based pixel-art sandbox. The
player digs, builds, farms, crafts, fights and automates in a dark, endless, generated world, lit by what they place.
Single-player. It is written for an agent starting from an empty repository.

**It has two sources.**

- *The reference* is a finished side-view sandbox built on this stack: an engine of about 4,800 lines, a game of
  about 72,000, and 650 automated tests. **The technology comes from it.**
- *The model* is the top-down game that this one should look and play like. **The behaviour comes from it.** What is
  known of its insides comes from its public modding kit (its sprite shaders, render settings, collision layers, an
  example creature, example weapons), from a line in its server's log, and from its players' wiki. Its own code is
  not public.

**The marks.**

- Unmarked text is what the reference does today, with its own numbers. It is proven: build it as written.
- **[model]** is what the model does. Match the behaviour. Its numbers are quoted as found, as a place to start.
- **[new]** is designed here, to get the model's behaviour from the reference's technology. It is the starting
  design.
- **[lesson]** is where the reference paid for a choice, and what to do instead.

**How to read it.** §1 is the model in one table, and §2 the rules. §5, §7 and §8 are the heart. §13 is the order to
build in.

## 1. The model, and what is done here

| | The model | Here |
| --- | --- | --- |
| Space | A real 3D scene. Ground and walls are meshes. Every sprite is a flat picture, standing upright or lying on the ground. A depth buffer decides what hides what. | The same idea on a flat screen: a place on the ground, a height, and a depth buffer (§5.5) |
| Sprites | Opaque with cut-out edges, gathered in big lists and drawn unsorted in very few calls. See-through effects are drawn apart. | A cut-out pass in any order, then a sorted see-through pass (§5.3, §5.6) |
| Pixels | 16 art pixels to a tile. The scene is 3D, so nothing holds it to a pixel grid: its sprite shader can snap a sprite to whole art pixels of the world, and has a pixel-art upscaling filter. | 16 to a tile, a whole-number scale, no filter (§5.1) |
| Light | A light is a point with a radius, a colour and a stepped fall-off. Walls and things cast shadows. Some light bounces. A sprite has a colour picture and a glow picture; some have a third that says which way the surface faces. Shown = colour × light + glow. | Light worked out on the CPU for each tile, along lines of sight. Laid on as a multiply and as vertex colours, with glow drawn after (§5.9, §5.10). No facing pictures: they need a shader |
| Time | Fixed steps: its server logs a budget of 20 updates a second. The screen is drawn every frame; its networking simulates the player's own figure ahead between steps and eases the rest. | A fixed tick of 60 a second, eased when drawn (§7) |
| Things | Whatever acts is an entity: plain data, run by systems. Tiles are not entities and have no logic. Each thing is two parts: its logic, and a picture part that exists only to be seen. | Tables, systems and one session. The simulation knows nothing of drawing (§8) |
| Hits | Shapes on about twenty named layers. A body has one shape that blocks and one that can be hit. Low things stop feet but not shots. A shot is an entity: it flies straight at a set speed for a set time, and ends at the first wall or enemy unless it pierces or bounces. | Flat shapes with layers and two heights. Shots are swept along their path each tick (§8.5) |
| World | Endless. Made in pieces of 64 × 64 tiles as a player comes near. Biomes in rings and sectors round the centre. Key places are fixed when the world is created. | A plan, and chunks that are each a pure function of the seed (§8.8) |

**Not found out:** the model's camera (its angle, and whether it has perspective), how high its walls are, and how
fast its figures walk. Where one matters, the text says so and gives a value to start from.

## 2. The rules

1. **Own a small engine.** C# on .NET 10 and FNA, with an engine of your own that knows nothing of the game. No
   packages. No shaders of your own: only the effects that come with FNA.
2. **Paint once on the CPU, draw every frame on the GPU.** Every picture is painted in code into memory, and the GPU
   only draws pictures. The only asset files are fonts.
3. **The world has height, and the screen is flat.** A thing has a place on the ground and a height above it. A step
   north and a step up move it the same way up the screen. A depth buffer decides what hides what, so nothing that
   stands is ever sorted.
4. **Stay on the pixel grid.** One art pixel is S × S window pixels, S a whole number. Nothing is smoothed or scaled
   by a fraction.
5. **One session holds all state.** No static changes after start-up. A new world is a new session.
6. **The world is the only truth.** Pictures, light, paths and networks are worked out from the tiles. Any of them
   can be thrown away and made again exactly.
7. **One door for change.** A tile changes through one method, which raises events. Whatever is worked out from the
   tiles listens.
8. **Lower layers never call up.** Content knows nothing of the world, the world nothing of the simulation, the
   simulation nothing of drawing, sound or the interface. News travels up as events. A thing's logic and its picture
   are two things, and the logic never knows the picture.
9. **The simulation runs on a fixed tick.** Drawing runs as fast as the screen and never changes what happens.
10. **Same seed, same world, on every machine.** Seeded generators, integer hashes, golden worlds.
11. **Pay only for what changed, for what is awake, for what is near, and when there is time.**
12. **Tests play the game, and their pictures are looked at.**

## 3. Stack and repository

```
src/Engine.Core/    numbers, noise, colour, the CPU canvas, PNG, fonts, sound, storage, the test runner
                    uses: .NET and StbTrueTypeSharp only
src/Engine.Fna/     the GPU renderer, GPU pictures, text on the GPU, input, sound out
                    uses: Engine.Core, FNA, SDL3
src/Game.Sim/       Content · Worlds · Gen · Sim · Saves
                    uses: Engine.Core only
src/Game.Client/    Art · Rendering · Ui · Audio · Input · Program (the window and its frame)
                    uses: all of the above
tests/              one executable: plain tests and GPU tests
lib/                FNA and StbTrueTypeSharp: git submodules at release tags, never edited
tools/              art scripts (Python with Pillow); build, test and packaging scripts
docs/               decisions/, the structure guide, the roadmap, the generated encyclopedia
```

- **[new]** The reference has one engine project and one game project, layered by convention only, and its
  simulation ended up holding the art library. With four projects the compiler holds the layers, and the simulation
  builds and is tested with no window. That also keeps co-op possible later.
- `Directory.Build.props` for every project: `net10.0`, `Nullable` enabled, `TreatWarningsAsErrors`, `Deterministic`,
  `InvariantGlobalization`, `AllowUnsafeBlocks`. No NuGet packages: .NET, FNA and your own code are all it is built
  from, so the build repeats and works offline.
- The window: `IsFixedTimeStep = false`, VSync on, resizable, high DPI on (`FNA_GRAPHICS_ENABLE_HIGHDPI=1`). FNA picks
  the graphics driver. If none starts, the process starts itself again once with `FNA3D_FORCE_DRIVER=OpenGL`.
- FNA's native libraries (SDL3, FNA3D and the rest) are built from source by a script. CI caches them by FNA's
  commit.
- Command line, from the first day:

  | Flag | Does |
  | --- | --- |
  | `--seed n` | a fresh world from that seed, not saved |
  | `--data folder` | keeps saves there instead of the player's data folder |
  | `--calm` | no shake, no flicker: for reduced motion and for steady screenshots |
  | `--shot out.png --frames n` | opens the window, draws n frames, saves the screen, exits |
  | `--overview out.png` | paints a stretch of world to a picture, with no window |

## 4. The engine

Keep it small. It holds what any pixel game needs and nothing of this game.

| Module | Holds | More |
| --- | --- | --- |
| Core | seeded randomness (below); `Num` (clamp, lerp, smoothstep, approach); `Rect` | |
| Graphics | `Rgba`, `Affine`, `BlendMode`, `DepthMode`, `IPainter`, `PixelCanvas`, `Png.Write`; on the GPU `Renderer2D`, `GpuCanvas`, `GpuImages` | §5 |
| Text | `Font` (below) | |
| Audio | filters, envelopes, oscillators, reverb, echo, a limiter; `Tape`, `Clip`, `Mixer`, `Score`, `Song`, `AudioOut` | §10 |
| Input | `InputState` | §9 |
| Platform | `Storage`, the clipboard, the pointer's shape | §8.9 |
| Testing | the runner, `[Test]`, `[GpuTest]`, `Check` | §11 |

**Seeded randomness** is three things, in integer arithmetic so that they agree on every machine:

- `Mulberry32(seed).Next()`: one number after another, from 0 up to 1.
- `Hash2(x, y, salt)`: the same number every time for a place and a salt. It is an integer hash (multiply each input
  by a large odd constant, xor them together, then two rounds of xor-shift and multiply).
- `VNoise(x, y, salt)` blends `Hash2` at the four corners of a grid square with a smoothstep. `Fbm` sums octaves of
  it, each twice as fine and half as strong, with a different salt for each octave.

Anything a seed decides uses nothing else. Where it needs `Sin`, `Cos` or `Pow`, it calls them through one wrapper,
so that one place can be changed if a platform's maths library ever rounds differently.

**Text.** `Font` reads TrueType through stb_truetype: metrics, advances and kerning, a glyph painted at 4× and
shrunk, outlines from a distance field. The renderer draws a line with `FillText` or `StrokeText`. It keeps each
glyph once for its size, quarter-pixel offset and outline width, on a 1,024² atlas that starts over when full.
Upright text sits on whole pixels.

## 5. Drawing

### 5.1 The pixel grid

- **[model]** 16 art pixels to a tile, and a tile is one unit of the world.
- **[new] Three numbers place a thing**: `x` east and `y` south on the ground, and `h` above the ground. All are in
  art pixels, as doubles. Speeds are per second. A tile is `TS = 16`.
- **[new] On screen**: `sx = x·S − camX` and `sy = (y − h)·S − camY`. So a tile of ground is a square, and a step up
  moves a thing as far up the screen as a step north. This is the classic top-down view. The model's own camera was
  not found out.
- `S` is the window pixels to one art pixel: `S = clamp(round(min(h / 250, w / 330)), 2, 12)` for a window w × h,
  then moved by zoom steps within 1 to 14. That shows roughly 250 art pixels of height at any window size.
- Each frame, read the window's size. If it changed, resize the screen's canvas and work `S` out again.
- The camera eases after its target on both axes: `x += (target − x) · (1 − exp(−9·dt))`. It is placed each frame on
  whole window pixels: `camX = round(x·S − w/2)`. A shake moves it by whole art pixels.
- Where things land, across the screen (and the same down it, with `y − h`):

  | What | Left edge on screen |
  | --- | --- |
  | a tile | `tx·TS·S − camX` |
  | something that moves | `round(x·S) − camX` |
  | a speck (particle, spark) | `round(x)·S − camX` |

- **[model]** The model's sprite shader can snap a sprite to a whole art pixel of the world. The reference puts what
  moves on a whole *window* pixel, which is smoother at a large `S`. Keep the reference's way.
- A sprite is always drawn `w·S` by `h·S`, with point sampling. Turning is kept for what turns: a shot in flight, a
  thing aimed, a wheel.
- **[new]** Settle a wall height `WallH` with a mock-up before any art is drawn. Start from 12. A wall hides `WallH`
  art pixels of the floor north of it, so look at a corridor one tile wide. (The model's wall height was not found
  out.)

### 5.2 The CPU canvas

- `PixelCanvas`: a `uint[]` of premultiplied pixels packed `R | G<<8 | B<<16 | A<<24`. That is what a texture takes,
  so a picture goes to the GPU as it is.
- `Version` goes up on every change. That is how the GPU's copy knows it is out of date.
- It implements `IPainter`: `FillRect`, `ClearRect`, `DrawImage` (whole, into a rectangle, or a part into a
  rectangle), `FillCircle`; `Save` and `Restore`; `Translate`, `Scale`, `Rotate`; `ClipRect`; `Alpha`, `Blend`,
  `Smooth`. It also reads and writes pixels as straight RGBA, for art made a pixel at a time.
- `Renderer2D` implements the same `IPainter`. So one piece of drawing code can paint into a picture or onto the
  screen.
- Painting must give the same picture on every machine, so keep its arithmetic in whole numbers. The reference
  checks thousands of its pictures to the pixel.
- **[lesson]** The reference's canvas copies a browser's canvas to the bit (soft edges, its rounding), because that
  game was ported from a browser. A new engine needs only: fill, copy with a flip, point-sampled scaling, the clip,
  the blend modes and circles.

### 5.3 The GPU renderer

- A `GpuCanvas` is a render target (colour only, contents preserved) with its own painter state. The screen is one,
  the size of the back buffer. `Begin(screen)` clears it to transparent. `PushTarget` and `PopTarget` draw into
  another for a while. `Present(screen, background)` shows it.
- **[new]** The screen's canvas also has a depth buffer (`DepthFormat.Depth24`), cleared to 1 along with the colour.
  The reference has none anywhere.
- Every draw is one quad: four `VertexPositionColorTexture` and six indices, its corners put through the current
  transform on the CPU. The arrays hold 2,048 quads (8,192 vertices, 12,288 indices), drawn with
  `DrawUserIndexedPrimitives`.
- One `BasicEffect` (a texture and vertex colour, no lighting) with an orthographic projection. No custom shaders, so
  no shader toolchain. The reference makes light, fog and glow from blend modes, render targets and pictures painted
  on the CPU. Here vertex colours join them.
- **[new] Three depth modes.** The mode is part of the batch's state, like the blend:

  | Mode | Tests depth | Writes depth | Effect | For |
  | --- | --- | --- | --- | --- |
  | `Off` | no | no | `BasicEffect` | the ground, what lies on it, light, the interface: drawn in order |
  | `Cut` | yes | yes | `AlphaTestEffect` | everything that stands: each pixel opaque or absent |
  | `Read` | yes | no | `BasicEffect` | what is see-through, and glow: drawn afterwards |

  `AlphaTestEffect` comes with FNA. Set `AlphaFunction = Greater` and `ReferenceAlpha = 127`, and it drops every
  pixel that is not more than half there. The device states are `DepthStencilState.None`, `.Default` and
  `.DepthRead`.
- **[new] A quad has a depth** `d`, from 0 (nearest) to 1. Under `CreateOrthographicOffCenter(0, w, h, 0, 0, 1)`
  that is a vertex `z` of `−d`. The test is less-or-equal, so of two equal depths the later drawn wins.
- **A batch ends only when the texture, the blend, the sampling or the clip changes, or when it is full** (**[new]**
  and when the depth mode changes). The clip is the scissor rectangle. Count the batches of each frame, and check
  the count in a test.
- Everything is premultiplied. A picture's opacity is its vertex colour `(a, a, a, a)`. A rectangle is a 1 × 1 white
  texture, tinted.
- The blend modes, as FNA's `Blend` factors (s is what is drawn, d what is there):

  ```
  mode             result              colour: source, destination            alpha: source, destination
  SourceOver       s + d(1 − sa)       One, InverseSourceAlpha                One, InverseSourceAlpha
  Lighter          s + d               One, One                               One, One
  DestinationOver  s(1 − da) + d       InverseDestinationAlpha, One           InverseDestinationAlpha, One
  SourceAtop       s·da + d(1 − sa)    DestinationAlpha, InverseSourceAlpha   Zero, One
  SourceIn         s·da                DestinationAlpha, Zero                 DestinationAlpha, Zero
  Copy             s                   One, Zero                              One, Zero
  DestinationOut   d(1 − sa)           Zero, InverseSourceAlpha               Zero, InverseSourceAlpha
  Multiply [new]   s·d                 DestinationColor, Zero                 Zero, One
  ```

  `Lighter` is light adding to light. `DestinationOver` draws behind what is there. `SourceAtop` draws only on what
  is there. `Multiply` is light falling on what is there. On the GPU, `Copy` and `SourceIn` change only the pixels
  under the quad.

### 5.4 The GPU's copies of pictures

- `GpuImages` uploads a `PixelCanvas` the first time it is drawn, and again whenever its `Version` has moved on.
- Pictures up to 256 × 256 are packed onto atlas pages of 2,048², shelf by shelf, each with a border of one pixel
  copied from its own edge. Larger pictures get a texture of their own.
- There are at most 4 pages. When they are full the pages start over, and each picture is packed again as it is next
  drawn.
- If a picture already waiting in the current batch changes, the batch is drawn first.
- So the game never builds an atlas by hand. It draws small pictures, and a screenful changes texture seldom.

### 5.5 Depth

**[model]** The world is a real 3D scene, looked at from above at a slant.

- Ground and walls are meshes, built a piece of map at a time.
- A sprite is a flat rectangle placed in that scene. It stands upright, or it lies flat on the ground.
- Nothing is sorted. Sprites are gathered into big lists and drawn in very few calls. Each pixel is opaque or cut
  away (kept when its alpha is over a half), and the depth buffer keeps the nearest.
- What is see-through cannot be drawn that way. It goes by a separate, ordinary path.
- A thing's parts are placed by hand. An example creature is an upright sprite, a flat shadow just above the ground
  beneath it, and a point where its particles appear.

**[new]** The same on a flat screen:

- Everything that stands is a picture with a **base line**: the `y` where it meets the ground. A mover's is its feet.
  A wall's or an object's is the south edge of its tiles.
- It is drawn with its foot at `(x, y − h)`, and with one depth for the whole picture, from its base line:
  `d = (bottom − y) / (bottom − top)`. Here `top` and `bottom` are the north and south edges of what is drawn: the
  view, and 2 tiles more to the north and 6 to the south, since tall things south of the view reach up into it.
  Further south is nearer, and the nearer pixel wins.
- A wall is one picture, `TS` wide and `TS + WallH` tall: its top face over its front face. It is drawn as two quads
  on one base line, the top and the face, so that each can take its own light (§5.9).
- So someone north of a wall has the smaller `y`, and is hidden as far up as the wall reaches. Someone south of it
  has the larger, and is drawn over its face. No list is sorted and the order of drawing is free, so draw by texture.
- **Ties.** Two things on one base line: the later drawn wins. Draw the kinds in a set order (walls, objects, drops,
  creatures, the player, shots) and each kind by id, so that a tie comes out the same every frame.
- **In the air.** A thing with `h > 0` is drawn higher. Its base line is still its place over the ground, and its
  shadow is drawn there.
- **Why not sort instead**, as the reference would? The picture would be the same. But with a depth buffer nothing is
  sorted each frame, batches follow textures and not rows, and whatever is drawn later (glow, a health bar) is hidden
  by what stands nearer at no cost. The price: what stands must have hard edges, which pixel art has, and what is
  see-through needs a sorted pass of its own.
- **Pointer to tile.** With the pointer at `(px, py)` on the ground's art pixels, try the tile in row
  `floor((py + WallH) / TS)`. If it holds a wall, the pointer is on that wall's top. Otherwise it is the tile in row
  `floor(py / TS)`.

### 5.6 The frame

**[new]** A frame is a fixed list of passes:

```
     pass            depth   what
1    ground          Off     baked chunks: ground, its edges, decals, pits
2    on the ground   Off     liquid surfaces, belts, rails, plates; then the shadow of everything that stands
3    ground light    Off     the light picture, multiplied over passes 1 and 2
4    standing        Cut     walls, objects, drops, creatures, the player, shots; each lit by its vertex colour
5    see-through     Read    glass, ghosts, smoke, sparks, the arc of a swing; sorted north to south, lit the same way
6    glow            Read    each thing's glow picture, at its owner's depth, unlit
7    halos           Off     a soft disc round each light, added with Lighter
8    marks           Off     the cursor, numbers, labels
9    interface       Off
```

- Passes 1 to 3 need no depth: the ground is behind everything, and all of it lies at one height, so one picture of
  light fits it exactly.
- Glow is drawn at its owner's depth. So it shows where its owner shows, and is hidden where something nearer covers
  the owner. Glow on the ground (lava, a glowing floor) is drawn at depth 1, the farthest.
- (The reference draws a side view as passes too, back to front: water's body, the baked tiles, live things, what
  moves, water's veil, lava, light, fog, the sky drawn *behind* with `DestinationOver`, what shines, the interface.)

### 5.7 The baked world: chunks

- The still world is painted into pictures of 16 × 16 tiles, each painted once and drawn every frame.
- A chunk is repainted when a tile in it, or within 2 tiles of it, changes. It is painted with a border of 2 tiles
  taken from its neighbours, so that what reaches over an edge is whole.
- A chunk where only liquid moved is marked *soft*: repainted at most once in 20 frames.
- Keep enough chunks for the view, a ring round it and 24 more. Past that, the one unseen the longest is reused.
  (The reference never keeps fewer than 96 of its 128-pixel chunks.) **[new]** At `TS = 16` a chunk picture is
  256 × 256, the largest the atlas packs, and a page holds 49. The usual view and its ring need about 20.
- With time to spare (§7), paint one chunk just outside the view, on the side the camera is moving towards first.
  (Decision 0151: a strip of one a frame, out to 48 tiles from the view's middle, the soonest wanted first.)
- **Baking a chunk also makes its lists**: which tiles hold things drawn fresh each frame (by their top-left tile),
  what sways, what shines. The frame draws from those lists instead of searching the tiles.
- **[new]** Here a chunk's picture is the ground pass. Its walls and objects go in a list, each with its picture, its
  place and its base line, and are drawn in the standing pass from small pictures of their own. Its lights go in a
  list too.

### 5.8 Baked or live: three rules

Some things cannot be baked, because they move or are too big for a chunk. The reference's trees sway in the wind.
Three rules keep what is drawn true:

1. **Every tile is drawn exactly once**: by its chunk, or by exactly one live thing. A chunk asks, as it paints each
   tile, whether something live has it.
2. **The world is the only truth.** A live thing's picture and its claim on tiles are made from the tiles alone, so
   either can be dropped and made again the same. How far a tree is bent is for show and is never saved.
3. **A change lets go of whatever rests on it.** A change at or beside a claimed tile makes that claim out of date.
   It is decided again before any chunk is painted. Wherever a tile moved between its chunk and a live thing, the
   chunks concerned are repainted.

One test holds all three: after any run of changes, a renderer that followed them draws the same pixels as one made
fresh.

### 5.9 Light

**[model]**

- A light is a point with a reach and a colour. Its brightness falls with distance along a stepped curve: at 0, 19,
  41 and 100 per cent of its reach it is 1.00, 0.89, 0.52 and 0. It holds, drops quickly, then tails off.
- Walls and things cast shadows. Its settings give shadow maps of 128 pixels, at most 4 of them made again in a
  frame. A second, soft term stands for light that bounces.
- What is shown is colour × light + glow. Opaque sprites are lit after they are drawn, from their stored colour, glow
  and facing. See-through ones read their light from a 3D grid of light, at their place in the world.

**[new]** Here light is worked out on the CPU, a value to a tile, and laid on in two ways.

- **The grid.** One RGB value to a tile, over the view and a pad of the largest radius. It is two arrays: `Floor` for
  open tiles and `Top` for the tops of walls. Both are worked out afresh each frame from the stamps below.
- **A stamp** is one source's light: one number for each tile within its radius R, `f = curve(distance / R)`, with
  the model's curve.
  - A wall takes `f` on its top, with no shadow: light passes over walls, which are all one height.
  - An open tile takes `f` only if a straight line from the source to its middle crosses no wall. Walk the grid along
    the line. For softer edges, test the lines to the tile's four corners and take the share that are clear.
  - A still source's stamp is kept. It is dropped when a tile changes inside its square. A moving source's stamp is
    made afresh each frame from its exact place, so its light glides and does not jump from tile to tile.
- **The frame.** Clear the grid. Add every stamp in reach, each in its source's colour, and cap each channel at 1.
  Then **bounce**: flood from lit open tiles into darker open neighbours, × 0.5 a step, for three steps. A shadow is
  then dim and not black.
- The bounce is the reference's whole method of lighting, kept small. There each source floods outward breadth
  first, through one buffer of `float` for each colour:

  ```
  pass = light[cell] × (0.6 if the cell is solid, otherwise the colour's reach, 0.83 to 0.915)
  stop when pass < 0.05
  each of the 4 neighbours darker than pass − 0.002 is set to pass and queued
  ```

- **The ground** takes the light as a picture, a pixel to a tile, made from `Floor`. A wall's pixel takes the mean of
  the open tiles beside it, so that a lit wall top does not shine onto shadowed floor.
- **Keep the grain.** Draw that picture, smoothed, into a `GpuCanvas` of one dot to an art pixel, the size of the
  view. Then draw that canvas over the ground at × S with point sampling and `Multiply`. Light and shade then step in
  whole art pixels, like everything they fall on. (The reference lays its darkness over the screen in just this
  way, with `SourceAtop`.)
- **What stands** takes the light as its vertex colour: a wall's top from its own `Top`, its face from the `Floor`
  south of it, anything else from `Floor` blended at its base point. One colour to a quad: flat, like the art.
- **Sources** come from the chunks' lists (torches, lamps, glowing tiles and liquids) and from what moves (a creature
  that glows, a shot, the player). The player always carries a small light, so the dark is never total where they
  stand.
- Unlit is black. Nothing is shown of a place no light reaches, except what glows.

### 5.10 What glows, what flashes, and what moves by the clock

- **[model]** A sprite or a tile set can have a glow picture beside its colour picture. Glow is added after the
  light, so the dark never dims it.
- The reference does the same with less: each pass notes what gives light in a list for the frame (a flame and its
  place, an ore's glint, a glowing eye), and after the light they are drawn again. Art keeps what glows apart: the
  lit pixels of a sprite are a second picture, cut from the first. **[new]** Here that second picture is drawn in the
  glow pass, at its owner's depth.
- A halo is a painted picture drawn with `Lighter` round each light. That is the glow in the air, with no shader.
- **[new] A flash.** The model's shader takes a flash colour and an outline colour for each sprite. Without a shader,
  make a white silhouette of the sprite once on the CPU, and draw it over the sprite at the same depth for a few
  ticks after a hit. The outline round whatever the pointer is on is made the same way.
- **Animate from the clock, not from stored state**: `frame = (floor(clock × rate) + hash(place)) mod n`. A thousand
  torches flicker out of step, and nothing is stepped or saved.

## 6. Art in code

- **A small picture is rows of letters and a palette.** `Sprite(rows, palette)` makes a `PixelCanvas`. A letter is a
  pixel and `.` is empty:

  ```csharp
  var c = new PixelCanvas(7, 7);
  c.DrawImage(Sprite(["..fFf", ".kfff", "kkbBb", "k.bBb", "kkbBb", ".bbbb"],
      new Pal { { 'f', "#f6eedc" }, { 'F', "#ffffff" }, { 'b', "#8a5a32" }, { 'B', "#c8945a" }, { 'k', "#5e3a22" } }), 1, 0);
  AddOutline(c, Palette.Ink);                              // a mug, outlined in ink
  ```

- **Colours come from shared ramps**, 4 to 6 steps from dark to light (stone: `#211b30 #36304a #504a64 #6f6c80
  #908d9e #b5b3bf`). Along a ramp the hue turns warmer towards the light and bluer towards the shade. The darks lean
  to indigo (the ink is `#1a1320`). No pure black, no pure grey, and white only for glints. Light comes from the
  upper left.
- **Outlines.** An icon gets an ink outline. A creature or figure gets a tinted one: each empty pixel beside the
  drawing takes its darkest neighbour's colour × (0.34, 0.26, 0.36) + (8, 5, 12).
- **[new] Edges are hard.** A pixel of anything that stands is there or not there, because the cut-out pass keeps a
  pixel or drops it (§5.3). Soft things (smoke, a shadow) go in the see-through pass or on the ground.
- **Figures are put together from parts**: head, body, near arm, far arm, legs. Each part is rows of colour keys
  placed on a fixed frame, in poses, with a palette for each person.
  - Where one part lies over another, the pixels under its edge are darkened into a seam (× 0.45, 0.40, 0.50).
  - Gear is a *finish* laid on the figure: colours swapped one for one, pieces laid on, marks that follow a limb
    through the stride. So every pose of every outfit comes from the same parts.
  - A finished figure is made when first wanted and cached by look, pose and tool.
- **[model] Three facings.** An example creature's pictures come as three sets: towards the camera, sideways and
  away. A set can have its own glow picture, and the creature has a separate shadow. **[new]** Build every look in
  those three, the sideways one mirrored for the other side, with a test that every piece of gear has every facing.
  The reference builds each look from the side and from behind this way.
- **[model] An animation** is a strip of frames with a rate (10 to 20 a second in the example), a loop flag, the
  animation that follows it, and events marked on frames. **[new]** Keep the same as a line in a table, with events
  such as a footstep or the moment a blow lands. The simulation reads the events' times; the client reads the
  frames.
- **Blocks.** Each kind has 16 designs, and a tile takes one by a hash of its place, so the ground never repeats. How
  a block is painted also depends on which of its sides are open (a rim of light, a dark edge, moss) and on what lies
  beside it (the ground that ranks higher reaches into the lower). Each way is painted when first wanted and cached
  by a key of those facts. **[new]** A wall is painted the same way as a top and a front face.
- **Big creatures** are drawn by hand in Python scripts (Pillow). A script writes its frames into a generated C# file
  as packed rows, which are unpacked with a palette at start-up. To change one, change the drawing and run its
  script.
- **When to paint.** What is small and fixed is painted at start-up, while the sounds are made on other cores. What
  comes in many combinations is painted when first wanted and cached by key.
- **Approval.** New art is shown to the owner as a sheet, at the game's size first and a close-up second. Once
  approved it is pinned: a tool rebuilds the approved drawing and compares it with the game's, pixel for pixel.
- **How to draw.** At true size, never shrunk. Start from a line of action, and build nothing from circles, boxes or
  mirrored halves. Two to five tones to a material, set by hand. Filled black, the outline must still say what it is
  and which way it faces. It must read on every ground it will stand on.

## 7. Time

**[model]** The simulation runs in fixed steps, apart from drawing.

- Its server logs a frame budget for "20 updates/s". How often it sends is a setting: 20 a second by default, 30 in
  some versions.
- The screen is drawn every frame. Its networking simulates the player's own figure ahead between steps, and eases
  everything else between the last two.
- Its data is in seconds and in tiles a second: 0.3 s between a bow's shots, 15 tiles a second for a bolt.

**[new]** Here the tick is 60 a second. A low rate suits a server with players on a network, where every step must
also be sent, and it then takes simulating ahead to hide it from the player. With one player on one machine, 60
costs little and needs none of that. Every number in the content is in seconds, so `Tick` is one constant.

```csharp
const double Tick = 1.0 / 60;

// Update(frameTime): the real time since the last frame
input.Update(frameTime);                       // a press is kept until a tick has seen it
ui.Tick(frameTime); controls.Frame(input);     // the interface acts first, then leaves intents for the simulation
if (!paused)
{
    acc = Math.Min(acc + frameTime, 0.1);      // a long frame is cut short: the game slows, it never spirals
    while (acc >= Tick) { session.Step(Tick); acc -= Tick; }
}
soundscape.Frame(frameTime);

// Draw: each mover at previous + (now − previous) × (acc / Tick), then placed on the pixel grid (§5.1)
```

- **[lesson]** The reference steps the simulation by the frame's own time, cut into steps of at most 1/120 s, while
  its tests step at 1/60 s. So a fault that showed only at about 500 frames a second reached players before any test:
  a body standing still flickered into its jumping pose, because a step's fall had become too small to find the floor.
  It was mended and given a test at several frame rates. A fixed tick removes the whole class: players and tests run
  the very same steps.
- **The order of a tick is written out in one method**, top to bottom: clocks, the player, creatures, shots,
  machines, liquids, drops, growth, effects, spawners. Nothing registers itself. Reading that method tells the order
  of everything.
- **Clocks.** `session.Clock` runs whenever the simulation steps, and animation reads it. `world.Time` is the world's
  hours and is saved. **[new]** `session.TickNo` counts ticks.
- **Short waits are counted down** in seconds, by the tick's length.
- **Long waits are a time written down.** In the reference a fruit picked, a bush stripped and leaves growing back
  each keep the world time it happened, and the stage is worked out when asked. Nothing is stepped. It costs nothing
  while the player is far away, and it is right the moment they come back. Do the same for crops and smelting.
- **Slow systems keep their own beat.** In the reference water steps 15 times a second and lava a quarter of that.
  **[new]** Moving, shots and hits run every tick. Deciding (targets, paths, a change of state), machines and liquids
  may run every third tick, which is the model's whole rate. Give each a divisor of the tick and an offset, so that
  two heavy ones never share a tick.
- **Spare time.** After a frame is shown, if it took under 30 ms, do one piece of work ahead: paint one chunk that is
  about to come into view. Never more than one a frame.
- The interface runs on real time and the simulation on ticks. While paused, the simulation is not stepped and the
  interface still is.

## 8. The world and the simulation

### 8.1 Layers

```
Content     what things are: tables of records. Data only
Worlds      tiles in chunks, the one door for change, the questions asked of tiles
Gen         the plan and the chunks, from a seed
Sim         the session and its systems: everything that happens
─────────── the compiler holds this line: nothing above it can see anything below it
Art         every picture, painted in code
Rendering   the world drawn
Ui          the interface
Audio       what is heard
Input       keys and buttons turned into intents
```

**[model]** The model draws the same line. Each thing is two objects: one of logic, which the simulation owns, and
one of pictures, which exists only where the game is shown and only looks at the first.

Every new thing answers four questions, each in its own place:

| Question | Place |
| --- | --- |
| What is it? | `Content`: a line in a table (id, name, numbers, recipe, words) |
| What does it do? | `Sim`: the system that all of its kind go through. A class of its own only if it does what no other does |
| What does it look like? | `Art`, in a file for its subject |
| How is it shown? | `Rendering` or `Ui` |

And, where they apply: its sound (a line in a table), its save (a field with a default), its test, its docs.

### 8.2 The session and its systems

- `GameSession(world, random)` makes every system, each a class given the session (`class Liquids(GameSession s)`),
  and wires every event in its constructor. Systems reach each other through it: `s.Mobs.Spawn(…)`.
- A static holds tables and nothing that changes.
- A kind's numbers are public constants on its own type. So the system, the renderer, the tests and the encyclopedia
  all read the same number.
- **Shared once, own in its own file.** What all of a kind do is written once, in the system they go through. What
  one thing alone does is in a file named after it. Writing the same thing for a second kind is the sign to lift it
  into the shared place.
- **Content never reaches up.** A table names things by string (`Shot = "petal"`). The layer above looks the name up.
  A test checks that every name is answered and has its picture.
- **Chance in the simulation** comes from the one `Random` the session is given. Tests pass a seeded one, so a test
  plays out the same every time.
- The presentation mirrors the session. One `WorldRenderer` belongs to one session, listens to its events and lets
  go of them in `Dispose`. The interface belongs to the window and has sessions attached to it.
- **[lesson]** In the reference the camera is simulation state, creatures spawn "just outside the view", the map's
  memory reads the lights gathered for the view, and the camera's shake draws from the simulation's random numbers.
  Here the simulation never asks about the window, the camera or the zoom: it uses distances from the player. The
  client keeps the camera and has a random source of its own, as the reference's sound already does.

### 8.3 Tiles

- **[model]** Tiles are not entities and have no logic. A cell holds a small stack of tiles. Each is a *type*
  (ground, wall, floor, rug, bridge, fence, pit, water, dug ground, watered ground, roots) from a *tile set*,
  which is its material (earth, stone). A tile set has a picture for each type, with glow and seasonal versions, and
  the edges are chosen by the neighbours. A thing with a state of its own that should look like a tile is an entity
  shown as one.
- **A kind of tile is a record** in a table: name, whether it is solid, hardness, the tool it wants, what it drops,
  its size in tiles if it is an object, whether it glows, the colours of its dust. Its sounds are a line in a table
  of their own, by family. Its id is a constant. Build flat arrays from the table once (`Solid[id]`) for the inner
  loops.
- **[lesson]** The reference's ids are bytes kept in 7 bits of a save, and 113 of the 128 are used. Use `ushort`, and
  write a table of names into each save, so that ids can change between versions and names never do.
- **[new] A cell's layers**: ground (none is a pit), wall, object, liquid, and a byte of state for each (a design, a
  growth stage, a part of an object).
- **The one door** is `World.SetTile(layer, x, y, tile, state)`. In this order it: returns if nothing would change;
  raises `TileChanging`, for whatever must act first (a tree being cut lays itself down); writes the tile; notes the
  change for saving; raises `TileChanged` with the place and the tile before and after. Light stamps, liquids, the
  baked chunks, paths and machine networks listen. Loading writes tiles without events, before anything is worked
  out from them.
- **[model] Breaking a wall.** A wall has health and a threshold. A strike takes `harm − threshold` from its health.
  At or under the threshold it takes nothing, with a different sound and a knock back: the tool is too weak. Health
  comes back after 5 s without a strike. Soft earth has 150 health and a threshold of 1; stone has 445 and 81.
  **[new]** Keep the health of struck tiles in a small table by place, emptied as they heal. It is never saved.
- **[model] Liquids.** A liquid lies where there is no ground. It fills a pit or it does not: no depths were found.
  It flows into any empty pit beside it, without limit, however small its source. The seven kinds are ranked, and
  where two meet the higher slowly turns the lower into its own kind. Lava and water make rock.
- **The one exception** to the door is what changes too often. Liquid is written directly and raises a lighter event
  of its own, which marks chunks soft.
- **An object of several tiles** fills every one of its tiles with its id. Each tile's state says which part it is
  (its column and row within the object), so the object's top-left tile is found from any of them. What belongs to
  an object (a chest's contents) is kept by that top-left tile.
- **[new] Storage.** Tiles live in chunks of 16 × 16, in a dictionary by chunk position. It is the same chunk for
  storing, generating, baking and saving. Inner loops take a chunk and index its arrays. They never look up the
  dictionary for each tile. The world raises an event when a chunk comes or goes, and the caches listen.

### 8.4 Bodies

- A body is a box on the ground, in art pixels, with a speed. Move it one axis at a time. On meeting something that
  blocks, put it against that tile's edge and stop it on that axis.
- **[new]** The box is the feet, smaller than the sprite. Split any move longer than half a tile.
- **[model] Pushes and drag.** An example creature is a physics body of mass 15 with a drag of 10 a second, which
  cannot spin. A blow carries a push on its target and a forward lunge for the one who strikes, both as forces.
  Belts push what lies on them.
- **[new]** So one line moves everything. With `top = push / drag`, each tick: `v = top + (v − top) × exp(−drag ×
  Tick)`, then move by `v × Tick`. Walking is a push towards where the creature wants to go. A knock-back is added
  to `v` once, and with a drag of 10 it has died away in about a third of a second. Ice is less drag. A belt is a
  push on whatever is on it. (The model's walking speeds were not found out: set them by feel.)
- **[new] Height** is two things only. `h` lifts the picture (a jump, a lobbed shell). `Airborne` says the thing
  blocks nothing and cannot be hit until it lands.

### 8.5 Hits: blows and shots

**[model]** Collision is a world of shapes on about twenty named layers. There are layers for what blocks (the
default, the player, enemies, critters, *low* things, water, the shoreline), for what can be hit (the player,
enemies, the default, *low* things), and for shots, pick-ups, light, electricity, pushes and placement. Each
shape says which layer it is on and which layers it meets.

**[new]** Three kinds of shape, all flat on the ground:

```
Body     blocks movement    a box or a circle           a layer, a mask of layers that stop it, a height: Low or Full
Hurt     can be hit         a circle round the middle   a layer
Reach    hits               a circle, an arc or a box   placed for a moment (a blow) or swept along a path (a shot)
```

- The layers, as flags in one enum: `Terrain`, `Low`, `Edge`, `PlayerBody`, `CreatureBody`, `CritterBody`,
  `PlayerHurt`, `CreatureHurt`, `ObjectHurt`, `Shot`, `Drop`, `Sense`.
- **Tiles and objects answer from their tables.** A wall is `Terrain` and Full. A fence or a table is `Low`. A pit
  or a liquid is `Edge`: it stops feet that cannot cross it, and nothing else. So a body and a shot ask the same
  question: `Blocks(tile, mask, height)`.
- **[model]** Low things stop feet and not shots: its players shoot over fences. An example creature's two shapes
  are both a ball of radius 0.375 tile. Its body stops at terrain, at other creatures, at low things and at water.
- **[model] Sides.** A creature has a faction, and fights only those that are not its friends. **[new]** `Hostile(a,
  b)` is one small table, and every hit asks it. A shot takes its owner's side and never hits its owner.
- **[new] Finding what is near.** A grid of buckets, 4 tiles a side, holds the `Hurt` shapes of the active area. It
  is filled again each tick. Every reach asks only the buckets it touches.

**A blow.** A blow is a reach placed for a moment.

- **[model]** An example creature tries a blow when its target is within 1.5 tiles. It winds up for 0.35 s, which is
  the warning the player reads. The blow then lasts 0.35 s and lands 0.05 s in. Its reach is a circle of radius
  0.6 tile, 0.3 tile in front. It lunges forward and cannot turn while it strikes. Then it waits 1 to 3 s.
- **[model]** An example sword: 0.6 s between swings, and a hit area of size 1.5 tiles.
- **[new]** So a blow is three times and a shape, in a table. At the landing time, place the reach: towards the aim
  point for the player, towards the target for a creature. Everything hostile whose `Hurt` circle it touches is hit
  once. The player's blow also strikes the tile under the aim point, if it is within reach and no creature was hit.

**A shot.** A shot is a thing of its own.

- **[model]** It has an owner, a speed, a time to live, and what it does on meeting something. It flies straight.
  From the wiki: a sceptre's bolt goes 8 tiles a second for 0.8 s; a turret's goes 15 a second for up to 10 s; most
  pierce neither enemies nor walls; some bounce up to 3 or 4 times; a shell also bursts with a radius of 2 tiles.
  Range is speed × life.
- **[new]** Each tick, for each shot:
  1. Its step is `direction × speed × Tick`. Sweep its circle along the step.
  2. Find the first thing met on the way: a tile that blocks shots (walk the grid along the step), or a hostile
     `Hurt` circle that is not yet on the shot's own list. The nearest wins, and equal ones go by id.
  3. If it is a creature: hit it and put it on the list. A piercing shot goes on. One with bounces left bounces.
     Any other ends.
  4. If it is a wall: a shot that breaks or passes that kind of wall does so. One with bounces left bounces. Any
     other ends.
  5. A bounce mirrors the direction in the surface met (a wall's face, the round edge of a creature's circle), and
     the shot flies the rest of its step.
  6. Count down its life. At nothing it ends. An end may be a burst: everything hostile within a radius is hit.
- **Sweep, never step and test.** At 50 tiles a second a tick's step is most of a tile. A shot that only tested
  where it landed would pass through a small creature or the corner of a wall.
- **[model] Lobbed shots** are another kind: a target point and a time in the air, which can grow with the distance.
  **[new]** They are not swept. `h` follows an arc, the shadow runs along the ground, and the shot bursts where it
  lands.
- **[model] Aim.** The player has an aim position, which the simulation keeps. **[new]** A shot leaves the player
  towards the aim point, at any angle. Extra shots fan out evenly over an angle (**[model]** an example bow lists 5
  extra shots over 45°).
- **[model] Winding up.** Holding a weapon's second use builds for a set time (0.7 s for an example sword) at half
  walking speed. At the top the weapon does its own thing: more shots, a shot that pierces, one that bounces, a
  wider blow.

**What a hit does.** One function, `Land(target, hit)`, for blows, shots and bursts alike:

1. Refuse if the target cannot be hit: not hostile, in the air, or inside its moment of safety after the last hit.
2. Work out the harm. **[model]** From its wiki: `base − 0.75 × armour`, but never under a quarter of the base;
   times any shield's or boss's reduction; times a random 0.9 to 1.1. A critical hit multiplies it.
3. Take it from health. Push the target back (§8.4). Flash it (§5.10). Put a creature in its *hurt* state for a
   moment (**[model]** 0.3 s in the example). Remember who did it.
4. Raise one event. The number that floats up, the sound, and the loot of what dies all listen to it.

Tiles are struck through the world's door (§8.3), never through `Land`.

### 8.6 Creatures

- A kind of creature is a line: id, type, health, harm, size, colours, its own light. Its sounds and what it leaves
  are lines in tables of their own. One system spawns, hurts, knocks back and removes them all. Each type has a
  mover, in a file for its family. A boss has a class of its own, which the system hands its moves and its hurts to.
- **[model] A creature is its states.** Beside its numbers it has a set of states, each with numbers of its own:
  idle, wandering, chasing, a melee attack, a ranged attack, a jump attack, a charge, hurt, asleep, dying. One is
  current.
- **[model]** The example creature notices players and hostile creatures within 8 tiles that it has a clear line to.
  It chases, keeps 0.5 to 2 tiles off and side-steps inside 1.5. Left alone for 5 s, it heals fully over the next 5.
  After 20 to 120 s of peace it sleeps for 20 to 60 s, and it wakes when a player it can see comes within 2 tiles.
- **[new]** Here states take the place of the reference's movers. A state is a file with one function,
  `Chase.Step(mob, def, s)`, which returns the state to be in next. The creature system calls the current one. What
  every creature does (being hurt, pushed, dying, dropping) stays in the system.
- **[lesson]** The reference's base creature class carries the fields of its first kind (a slime's crouch and
  squash). Keep what only one state or kind needs in that state's own record from the start.
- **[model] Where they come from.** Each kind spawns from its own ground: enough of that tile, near a player. Each
  player has their own set of creatures spawned round them. An entity far from every player is switched off and not
  stepped, and some kinds are removed.
- **[new] The active area.** Keep creatures and drops in lists by chunk. Step the chunks within a set distance of
  the player (start with 4 chunks). Keep a ring more loaded. Save and drop the rest. Wild creatures far away are
  simply let go, as the reference does past 110 tiles.

### 8.7 Scaling

Four habits keep the reference fast:

- **Pay only for what changed.** Events mark things out of date. A chunk picture is painted again when it is next
  drawn. The reference's daylight is flooded again only in a box round a change. **[new]** Here a light's stamp is
  made again only when a tile changes inside it.
- **Pay only for what is awake.** Water keeps a set of the cells that were disturbed and steps only those. A change
  wakes the water round it. Settled water costs nothing, so a still sea is free.
- **Pay only for what is near.** Caches have a cap and reuse what went unseen longest. Light and live things are
  worked out over the view and a pad.
- **Pay only when there is time.** Slow systems step less often, and one piece of work is done ahead in a spare
  frame (§7).

Two more: store no more than you must (§8.9), and keep the frame's lists and refill them, so that a frame allocates
little.

**[new]** The same habits carry a top-down game's heavy systems:

- **Liquids** spread through connected dug-out cells from a set of woken cells.
- **Paths**: one flow field (breadth-first distances from the player over the active area), made again when a tile
  changes or the player enters another tile. Creatures that cannot go straight step downhill on it.
- **Machines**: a power or logic network is found again by flood fill when a wire or a machine changes, never each
  tick. Belts and arms move on a divisor of the tick, in one fixed order.

### 8.8 Generation

- Draw from seeded generators only. A part added later takes a generator of its own, seeded from the world's seed
  and a number of its own, so that the numbers drawn by earlier parts stay the same.
- Choose a site by cost: gather the candidates, give each a cost with a little `Hash2` noise to break ties, and sort
  with a stable sort.
- Record what generation places (rooms, sites, chests) as lists in the world, so that the simulation can ask without
  searching.
- **[model]** The world has no edge. It is made in pieces of 64 × 64 tiles, when a player comes within about 30
  tiles of a piece not yet made. The first biome is a circle of 140 tiles round the centre. A ring out to 450 is
  shared by two more. A great wall runs from 450 to 520, and the outer biomes lie beyond it in sectors. The seed
  turns the sectors. Bosses and key places are fixed when the world is created, at random angles along set
  distances. Set-piece rooms are stamped in as pieces are made, and a large one can span 3 × 3 pieces.
- **[new] Two levels**, for a world with no edge:
  - **The plan**, once, from the seed and the world's settings: ring radii, biome sectors, the key sites and where
    their structures go.
  - **A chunk**, when first needed, as a pure function of the seed, the plan and its position. It uses noise by
    position, and a generator seeded from a hash of the seed and the position. A structure that spans chunks comes
    from the plan, and each chunk stamps its own part. Nothing is carried from one chunk to the next.
  - Being a pure function, a chunk can be made on a worker thread and handed over at the start of a tick. Nothing
    else in the simulation leaves the main thread.
- **Golden worlds.** For a fixed set of seeds (the reference: 18), hash every layer and compare, with two kept in
  full so that a difference can be shown tile by tile. They are made again only on purpose, together with a rise in
  `GenVersion`. **[new]** Also generate the same chunks in two orders and compare.
- **Rules every world must keep** are tests run over every golden seed: each ore in its own rock, each dungeon whole
  with a way in that can be walked.
- CI runs the golden worlds on Windows and on Linux.

### 8.9 Saving

- **Derive, don't store.** Save what the player changed and what time cannot give back. Which relic a shrine holds
  comes from the seed and its place. A fruit's stage comes from when it was picked.
- Small state (the player, the bag, the journal, quests) is JSON. **Every new field has a default**, so an older
  save still loads.
- `Storage` keeps files in the player's data folder (`%APPDATA%/<name>`, `~/.local/share/<name>`). A file is written
  beside its old self, flushed, then moved into place, and the old one is kept as `.bak`.
- Save every 45 s of play, on pausing, on leaving for the menu and on closing.
- If a save cannot be read, the copy kept before it is tried. If that fails too, the game starts fresh and says
  why. **[new]** Set the unreadable one aside first, so that the next save does not write over it.
- The player's settings are a file of their own.
- **[lesson]** The reference saves the seed and the tiles changed, and makes the world again on loading. That is
  small and exact, but any change to generation makes every saved world unloadable: they are set aside, and players
  start again. **[new]** Keep each chunk once it is generated, with the version that made it, run-length packed, in
  region files of 32 × 32 chunks. Then a change to generation shapes only chunks nobody has seen.

## 9. Input and interface

- **Three steps.** `InputState` says what the hardware did. `Controls` decides what that means now. `PlayerInput`
  holds the intents that the simulation reads. The simulation never reads a key, and tests write intents directly.
- **[model]** The player's input reaches the simulation as one small record for each step. An example mod turns its
  direction of movement round.
- **[new]** The intents here: a direction to move, the aim point on the ground's art pixels, use held, use pressed,
  second use held, interact, the hotbar slot.
- `InputState` is read once a frame: down, pressed and released for keys and buttons. Keys go by their place on the
  keyboard (scancodes), typed text by what it prints. A press shorter than a frame still counts (watch SDL's
  events). Keys repeat after 0.45 s, then 30 times a second. When the window loses focus, everything counts as let
  go.
- The interface acts on input first. What it does not take goes to the world, and a click over the interface never
  reaches it.
- A press is kept until a step has seen it. A press that comes a moment too early is kept for a fraction of a second
  and then acted on (the reference keeps a jump pressed just before landing).
- **[new]** Gamepads: FNA reads them. Fold them into the same intents: the right stick sets the aim point.
- **The interface is drawn each frame from a layout**: a record of every position, worked out from the window's size
  and the display's scale, and kept until either changes. Drawing and clicking read the same record, so a button is
  always where it looks.
- Its art is pixel art at a whole-number scale of its own. A label is text with a dark outline, so it reads over
  anything.
- Which windows are open belongs to the session where the simulation needs it (a chest closes when the player walks
  away).
- **Commands in the chat** (`/give`, `/spawn`, `/time`, `/find`) are the developer's console. People and tests both
  use them.

## 10. Sound

- **The mixer.** Up to 48 voices. A sound may set a most for itself, and then its oldest voice gives way. A bus for
  music and one for sounds, then a look-ahead limiter. Nothing starts or stops dead: everything fades, if only for
  milliseconds.
- **Threads.** SDL3's audio stream (48 kHz, stereo, float) pulls blocks on its own thread. The game only posts
  orders to a queue, which are carried out at the start of the next block. Neither thread waits for the other. With
  no device, the game is silent and says why.
- **The same orders give the same samples**, live or offline. So tests render offline and measure the pitch, the
  loudness, clicks, and the seam where a song loops.
- **A sound effect is a recipe**: gestures (a knock of a few resonances, a burst of noise, a swish, a ting, grains)
  laid on a `Tape`. Each sound has a few takes from different seeds. Each time it is played, it picks a take and
  strays its pitch:

  ```csharp
  yield return Def("ui.click", 3, (h) =>                   // three takes; h is a seeded source of noise
  {
      var t = new Tape(0.09);
      Knock(t, 0, 1650 * h.Between(0.97, 1.03), 0.012, 1, (1, 1, 1), (2.76, 0.35, 0.5), (5.4, 0.12, 0.3));
      Burst(t, 0, 0.0015, 3000, 9000, 0.4, h);
      return t.Peak(-16);
  }, stray: 0.25, most: 3, ui: true);
  ```

- **A song is text**: `"B4 - D5 - G5 - - F#5 | …"`, where `-` holds a note, `.` rests and `|` ends a bar. Every bar
  is counted, so a slip is caught at once. Chords are written by name, and the arpeggio, bass and pad are drawn from
  them. The game's own synthesized instruments play it as it goes.
- **Three layers keep sound out of the simulation's code**:
  1. The simulation says what happened and where: `s.Sounds.At(name, x, y, loudness)`. That only raises an event, and
     draws no random numbers.
  2. Content tables say which sound a thing makes, by family: `TileSounds.Of(tile).Step` gives `"step.snow"`. A new
     block or creature usually needs no new sound.
  3. The library says how each name sounds.
- The client's `Soundscape` listens. It plays each sound from its side, fainter with distance and not at all past
  the edge of hearing, with a random source of its own. It also picks the music by place and hour.
- Tests: every sound named anywhere exists, and every sound made is used. The world plays out the same with or
  without anyone listening.

## 11. Tests and tools

- **The runner** is in the engine. A test is a public static method marked `[Test]`, or `[GpuTest]` for one that
  takes a `Renderer2D`. Plain tests run first, then all the GPU tests in one small real window. The command's
  arguments filter by name. Checks are `Check.That(ok, "…")` and `Check.Equal(expected, actual, "…")`, the message a
  sentence saying what should be true.
- **Play helpers**: a session from a seed with a seeded `Random`; step for some seconds, or until something comes
  true; point at a tile; stand the player somewhere; quiet the world (no spawns). A second helper adds the interface
  and the controls.
- **Look at it.** GPU tests save screenshots. Open them: a test that passes can still look wrong. For motion, tests
  save frames and a tool makes a film of them.
- **Fixed points**: golden worlds by hash, approved art by pixel, sound by measurement.
- **Invariants**: kept up to date equals made fresh (§5.8). The reference has 548 plain tests and 102 GPU tests.
- **[new]** For the world and its saves:
  - chunks come out the same in any order;
  - save, load and play on equals playing straight through, by world hash;
  - the same seed and the same intents for 10,000 ticks give the same world hash.
- **[new]** For depth and light:
  - a figure north of a wall is hidden as far up as the wall, and one south of it covers its face, read back as
    pixels;
  - the standing pass drawn in a shuffled order gives the same pixels, where no two things share a base line;
  - a wall between a torch and a floor tile leaves that tile dim, and the wall tops round the torch are lit.
- **[new]** For hits:
  - a shot at 50 tiles a second passes neither a creature 0.75 tile wide nor a wall one tile thick;
  - a shot crosses a fence and stops at a wall;
  - a piercing shot hurts each creature in a row once, and a bouncing shot turns as many times as its table says;
  - a blow lands at its time and not before, and hits nothing behind the one who strikes.
- **The real window, end to end**: a script starts the game and sends real keys and clicks for a minute, saving
  screenshots.
- **One script builds and tests.** On Linux it runs under `xvfb-run` (1280 × 720) with `FNA3D_FORCE_DRIVER=OpenGL`
  and `SDL_AUDIO_DRIVER=dummy`, so CI needs no screen, graphics card or sound card.
- **CI.** Linux builds, runs every test and packages. Windows builds, runs the golden worlds and packages. Each
  package is started once to prove it runs. Every merge publishes a build to play.
- **Counters**, open to tests: batches, uploads and atlas restarts, chunks painted this frame, light stamps made
  this frame, voices, how hard the limiter works.

## 12. How the work is done

- **Decisions**: `docs/decisions/NNNN-title.md` (status, date, context, decision, consequences) for every choice
  that shapes the code. Change a decision with a new one.
- **The roadmap** is a list of milestones, each ending in something to play, with a line saying how to try it. One
  branch and one pull request a milestone, with screenshots, merged when CI is green.
- **The structure guide** is a living document: where things go (§8.1, §8.2) and each shared pattern with the files
  that show it. A new pattern is written into it in the same pull request.
- **Files**: one type to a file. A big type is split by subject into partial files, `Type.Subject.cs`, and the file
  with the bare name is the hub. Every file opens with a comment in prose: what it holds and where the rest of the
  thing is. Generated files (`*.g.cs`) are never edited by hand.
- **The encyclopedia** is written from the game's own tables and art by a test, and the tests fail while it is out
  of date. So it cannot drift from the game.
- **The changelog** is kept up to date with each change.

## 13. Build order

Each step ends with something to try, and a check that proves it.

| # | Build | Done when |
| --- | --- | --- |
| 1 | The four projects, FNA, a window, the runner, the build-and-test script, CI on both systems, `--shot` | CI saves a screenshot of an empty window |
| 2 | `PixelCanvas`, `IPainter`, `Renderer2D` with its depth modes, `GpuImages`, text | GPU tests read back exact pixels for every blend mode at S = 1 to 4, and for a nearer quad drawn before a farther one; a thousand sprites take two batches at most |
| 3 | Tile tables, chunks, `SetTile` and its events, the camera, the ground pass and the standing pass | A screenshot shows a figure hidden behind one wall and in front of another; a shuffled standing pass gives the same pixels where no base lines tie; kept up to date equals made fresh after random edits |
| 4 | Light: stamps along lines of sight, the bounce, the multiply over the ground, vertex colours, glow and halos | A torch lights a room, the floor behind a wall stays dim, and the wall tops round it are lit; the grain holds at every S |
| 5 | The fixed tick, the session, intents, bodies with push and drag, digging and placing, drops | A scripted test digs a tunnel and sets a torch; the same intents give the same world hash |
| 6 | Shapes and layers, blows, shots, the one `Land`, a first creature with three states | The tests of §11 for hits pass; a creature winds up, strikes and is knocked back, in a film of frames |
| 7 | The plan, chunk generation, golden chunks, saves | The any-order test and the save-and-load test pass; walking far generates and saves without a hitch |
| 8 | Palettes, sprite tools, figures with three facings and gear, block and wall designs, review sheets | The owner approves a sheet, and it is pinned |
| 9 | The mixer, sound out, a dozen recipes, one song, the sound tables | Offline tests measure them; every name is answered |
| 10 | The interface: layout, hotbar, bag, crafting, chat commands | A scripted test crafts a pickaxe by clicking |
| 11 | Then content, a milestone each: more creatures and paths, liquids, farming, machines, bosses | Each ends with a line saying how to try it |
