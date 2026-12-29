# How the art is made

The art is painted in code. Code has no eye, so the art is made in **rounds**, in an **art lab** that looks at
it where it can go wrong, measures it against the owner's reference pictures, and holds it to what was approved.
Decision 0016 says why it is built this way.

## Looks first, with the owner (19 December 2026)

The owner, after the pond: "This is FUCKING AMAZING!!!! ... See this is a great collaboration process for us!! Note it
down!" This is how a new look is made, before any round in the lab:

1. **Mock-ups only.** In `tools/mockups/` (Python, Pillow), a look alone: no code in the game, no tests, nothing round
   it, until the owner has chosen ("align PURELY on looks"). Several versions at once, different from each other, each
   named by a number, side by side on one sheet and each alone, shown on our own grass at the game's scale.
2. **The owner picks and steers**, a version or a mix ("1's colour with 3's height"), and we draw again, a few at a
   time, until they say it is right. Their own pictures may be followed closely; other people's are matched in style,
   never copied.
3. **Built with variation.** Then it goes into the game so that it is never the same twice: shapes from rules and
   their own generators (a run of blobs, as a cave sandbox lays its splotches), outlines that wander by place,
   details and designs by place, what grows placed by rules of nature. Tests hold the look and that it varies.
4. **Ten worlds.** The finished look is shown in ten random worlds as the game paints them (`TenWorldsTests`), so the
   owner judges whether they differ enough.

The pond went this way (decision 0089); trees and foliage go next.

## How anything walks (27 December 2026)

The owner, of the backs: "There seems to be a lot of twitching when they walk? Vs other characters"; and once it was mended: "Think it was the pixels changing too much before! Remember this! And also that we just have 4 directions!" (decision 0170). So, of everything that walks:

- **Its colours lie still on it.** The tone of a place on its body is settled once, on the body as it stands, and goes with it. No step is shaded afresh, dithered afresh or lit afresh.
- **The whole of it moves in each step**: its weight, its back, its head a beat behind, its legs from their hips. Not a still body with legs that slide about under it ("like they are plastered on").
- **Few steps, each held**, and a walk as long as its legs: about twelve pictures a second, not thirty.
- **Its step goes by where it is on the ground**, not by the clock, so its feet do not slide.
- **Four sides**: front, back and the two of them. No diagonals. Each side is a picture of its own, never the other mirrored: the light comes from the upper left.

`tests/Game/WalkTests.cs` counts how often a pixel changes its colour in a second and holds everybody to it. A new creature that walks is added there; and a film of it is looked at as the owner will see it, at the window's own size and speed.

## A land's own set (27 December 2026)

The owner, watching the border of moss and ash being drawn (`tools/mockups/borderland.py`, `borderland2.py`): "New biomes will require lots of new blocks, foliage, etc. which you are also free to suggest!"; "for artwork and world gen, generally play towards our tile setup - but with potential for larger structures (eg trees, sunken boats,
etc.).. but not random roots etc. stretching many blocks looking too out of place!"; "And eg skeleton on beach, etc. can be larger than tiles! So just make sure you are not too rigid!"; "Think what makes areas more alive is also mixing patches of tiles occasionally and only in a capacity that makes sense! As we do in meadows and sand/beaches etc!"

So a new land, and a border where two run into each other, is drawn as a set, and shown as a stretch of cave among the game's own things:

- **Rock, in the game's own shape**, with what grows or hangs on it. **A shape of its own is rare.** "I like that basalt is unique. Not all new biomes/borderlands have to have a new "shape" could easily just be a texture btw. So let's not overuse this!" Basalt's six-sided columns (`basalt.py`) are the one the owner chose ("100% a go"): the wall, the ground and what stands about are one thing, green toward the damp, aglow low
  down toward the fire. Two others drawn at the same time were not it: a wall of basins read as pots, a wall of trunks as pipes.
- **A ground**, calm, and patches in it (below).
- **Plants**: one or two of its own, and those of the lands beside it turned in colour (ferns gone gold).
- **Small things on a tile of their own**, in three or four sizes, and **one great thing** to walk over to.
- **What the game has already is used, in the place's own colours**, before anything new is drawn: the beach's black sand, the meadow's grass in silver, the game's own trees and boulders.
- **Whatever is of rock can be mined, and goes on making sense when it is.** "waterfall wont work imagine player wants to mine that block etc... Although I love the look of it?" So water does not run over the rock: it comes out of a block, under the edge of its top, and down that one block's front (`springrock.py`); three side by side are one
  broad fall, and one taken out leaves it so much narrower.
- **Its flowers are low** (of the silver meadow: "the tall flowers i dont really like! Those low ones are great!"), one kind, with a light in it that is warm in one part of the place and cold in another (`silverbloom.py`).
- **It answers to whoever walks in it**: ash blows up from the grass at each step and a little of it settles in their hair, and where they went the grass is green for a while. Nothing in the air goes over a face.
- **Something that lives there and does something**: two beasts that have met, two that bathe side by side.
- **Nothing runs over many tiles**: no seam of ember, no root, no rill.
- **One light that is the place's own**, and dark round it: a glow between columns, warm water, one tree like a coal.

### Grounds

Three rounds, and what the owner said of each (`tools/mockups/grounds.py`):

1. Told by shapes. "Loam is almost there. RIMSTONE fx is not "tile" enough. The others (stone, earth, ash) almost have too much variance and not coherent and "smooth"/fluid enough like our beaches and meadows etc."
2. All of the grass's hand. "I may have limited your creativity too much! The old dirt suggestion and loam suggestions were actually pretty close! Though ash and rimstone and stone were pretty far off! ... Not everything has to look like sand and grass!"
3. Each has one thing it says, the same all over, in steps of tone half as large as a wall's.

What holds: **one character to a ground** (clods, layers, drifts, pans), **all of it one tone or nearly**, no blotches; patches of the same a shade darker or lighter, or of what makes sense there (clay in earth, moss in loam, water in rimstone's pans), a few tiles each; **their edge random and curved and still close to the tiles** ("something I like with some randomness and curves but needs closer to tiles"): corners rounded by
some five pixels, sides bowed by two or three, whole stones or pans at the edge; and a rare small thing, one tile in fifteen or so. **Chosen on 27 December: ash B, rimstone B, stone B with fine cracks and grit in it, earth and loam new,
the loam's moss a little softer** (`python3 -W ignore tools/mockups/grounds.py out-folder` draws them beside the old ones). A blue ash with long ripples reads as water: ash is a plain grey. Grass, meadows with their patches, sand and water are as they are to be.

## A round

```
tools/check.sh                          # once, so that whole screens of the game are there to be measured
tools/artlab.sh                         # paint, stress, measure, score: about two seconds
```

1. **Stress.** The lab paints our art with the game's own painters, in scenes made to show faults: plain
   stretches of each ground, rows of each wall, a world with every kind of meeting (`Subjects.Meetings`), a
   scattering of everything, each figure and thing on our own floor.
2. **Analyse.** It measures our art and the reference parts with the same measures (below).
3. **Evaluate.** It makes a target for each measure from what the references show, scores ours against it,
   and checks the rules. It writes `build/artlab/`:
   - `report.md`: where the art stands, every reading with its target, and what each reference part shows;
   - `terrain.png`, `creatures.png`, `cohesive.png`: ours beside the references, at the same size;
   - `interface.png` and `biomes.png`: ours alone, shown and not scored (below);
   - `owner.png` and `meadow.png`: ours beside the owner's own pictures of a meadow (below).
4. **Improve.** Open the sheets first. Then read "furthest from the references" in the report. Change the
   look (`TerrainLooks.cs`, `Palette.cs`), the painting (`TerrainPainter.*.cs`), or the drawing (`FigureArt.cs`,
   `ObjectArt.cs`), and run the lab again.
5. **Pin.** When a round is judged good:
   ```
   tools/artlab.sh --pin "what this round changed"
   ```
   writes `docs/art/scores.json`. Write the round up in `log.md`, and commit both with the art.

## Reading the report

- **A score runs from 0 to 1.** It is 1 when our reading is inside what the references show for that measure
  of that kind of subject, and falls away with distance outside it, reaching 0 a whole target's width away.
  A group's score is the mean of its readings' scores.
- **A target** is from the least the references show to the most, with a margin. `from` says how many
  reference parts it was made from. A target from one or two parts is narrow and should be read with care.
- **"shown only"** means the measure is taken but not scored: it is a material's own (hue), or a weak sign
  (light from the upper left), or this subject is meant to differ (slate is grey, and the references' floors
  are not; the owner wants a block alone's top, and the band above a face, seen whole, where the references
  show some dark in them).
- **A fault is judged one-sidedly.** For noise or a black edge, less than the references show is as good.
- **A rule is kept or broken.** Rules are the owner's own (`style.md`) and no reference is needed for them.

A score is a guide and not a judge. The targets come from a few pictures, and each measure sees one thing.
What is looked at is the sheet, and what decides is the owner's eye.

## The measures

| Measure | Taken from | What it says |
| --- | --- | --- |
| `grain` | floors, faces | How much a pixel differs in brightness from the four beside it. |
| `specks` | floors | The share of pixels that stand out from the eight round them. |
| `details` | floors, faces | The share of pixels clearly darker than the ground round them: cracks, gaps. |
| `repeat` | floors, faces | How much more a surface looks like itself one tile along than at other distances. A rule holds it down. |
| `lit-brightness`, `lit-colour`, `lit-hue` | floors, faces | The brightest quarter of a surface, under a torch. |
| `face-to-floor` | a wall with its floor | How bright the face is against the floor at its foot. |
| `lip-rows` | a wall with its floor | How many rows of its top show lit above its face. Shown, not scored: the owner wants the whole band seen. |
| `block-height`, `top-share`, `top-dark` | a block alone | How tall it stands, how much of that is top, and how much of the top is dark. The last is shown, not scored: the owner wants it seen whole, and a rule holds it at none. |
| `edge-run`, `edge-bumps`, `edge-alone` | the rim of a wall's top | The line where the dark ends: how long its level stretches are, how big its bumps, and how many of its pixels stand alone. Stones give long stretches and few pixels alone; grit gives the reverse. |
| `colours`, `colour`, `contrast` | figures | How many colours, how strongly coloured, how far from dark to light. |
| `edge-black`, `edge-to-inside` | figures | Whether the edge is ink, and how much darker it is than the inside. |
| `orphans` | figures | The share of pixels that match none beside them. |
| `dark`, `lit-brightness`, `lit-colour`, `bright` | whole screens | How much of a screen is dark, and how the rest looks. |
| `slot-pitch`, `well-dark` | the hotbar | From one slot to the next, and how dark the slots are inside. Shown, never scored: the interface is our own design. |

**The interface** is a group of its own, shown and never scored (decision 0032): our interface painted on the
CPU by the game's own views in a window of 320 by 180, where its scale is 1 (the heads-up display over the
cave's black and over a lit clay floor, the inventory open with its gear page, the chat, the pause menu, the
hotbar and the hearts and droplets cut out, and its own pictures), beside the first reference's hotbar and
bars. Three rules hold it: its labels read over black and over a lit floor (`labels-read`), every item reads in
its slot (`icons-read-in-wells`), and it holds none of the black of the unseen (`no-void-in-the-interface`). Its
sheet is `interface.png`.

**The biomes** have no reference, so they are shown and never scored (decision 0047): `biomes.png` holds screens
of seed 1 as a fresh plan makes them, painted by the overview's painter under a torch (`Subjects.Biomes.cs`):
each biome that can be stood in at its middle (on ground with room round it, as `/go` finds it), each band where
most faces of its rock are seen over a cave, and mossdeep into cinderways where both are most open. A test holds
that every biome is there, every band's screen shows its rock's faces, and every screen shows the cave, not only
the inside of the rock. The stress scene
`borders` on the terrain sheet sets every kind of wall and ground beside each other.

**The natural places** (milestone 16) are measured where references show their like and shown whole where none
does. Grass, water and trees are kinds of their own (`grass`, `water`, `tree`), measured under the day
(`Subjects.Outdoors`) against stretches of grass and water from references 02 and 05 and trees cut from reference 09,
so their targets move no other kind's. `places.png` holds each place of the first seed from 1 that has all five, and
`place-edges.png` how a place under the sky ends (rock under grass, decision 0202, and as it was before, a fringe of grass), each a
meadow's north edge and its middle, beside references 02 and 05. The lab has no window, so it lights these screens
itself with the game's own light field (`Subjects.LitScreen`: the day on sky ground, the stamps of the lights near, each
pixel multiplied by the light shown there); rays and halos are left to the film.

**The owner's own pictures of a meadow** (milestone 17, decision 0077) are a group of their own, `owner`, and the one
group whose pictures may be followed closely. For these alone the lab has **matches**, measures of two pictures
(`Matches.cs`): a thing of ours is painted in its setting (on our grass, in a canvas the size of the owner's part, its
foot on the part's mark, with its shadow, under the mean day: `Subjects.Owner.cs`) and compared with the part it names
(`Subject.Against`).

| Match | What it says | Scored |
| --- | --- | --- |
| `palette-away`, `palette-missed` | How far our colours are from the nearest of the part's 24 commonest, and theirs from ours, of 441 | 1 at 12 or under, 0 at 60 |
| `tone-spread` | How far our contrast is from theirs, as a share of theirs | 1 within a tenth, 0 at six tenths |
| `shape-overlap` | The share of the two shapes that both cover. Theirs is a mask drawn by hand in `parts.json` | 1 at 0.6, 0 at 0.2, only for a part with a mask |
| `width`, `height`, `light-side` | Ours and theirs | shown |
| `light-side-off` | How far our lit side is from theirs, as a share of theirs | 1 within a tenth, 0 at four tenths |
| `lump-scale-off` | How far the scale of the texture inside our thing's shape is from theirs (lumps and leaves; noise is far finer) | 1 within a quarter, 0 at as much again |
| `texture-off` | The same for a stretch of grass, against the part whose form we follow | 1 within a quarter, 0 at as much again |

The last three see form: a thing lit from the wrong side, a crown of noise and grass of noise each score worse than
ours, and a test holds each. **They do not see leaves. Where the eye and the score differ, the eye is right, and the
measure is what is mended** (review 1, S1).

Grass's `texture-scale` (how far along it stays like itself) is shown beside the owner's three, and a screen of
our meadow by the scene's measures against the owner's two screens, with `canopy-share` and `bloom-share` shown. The
sheets are `owner.png` (every part, theirs beside ours, every design of ours) and `meadow.png` (the screens). A part
with nothing of ours beside it yet is on a list in `ArtLabTests` that only shrinks. No match is ever taken against any
other reference: the lab refuses it.

The first four compare a pixel with those near it as a share of their brightness, so they come out the same in
bright light and in dim, and can be taken from a lit screenshot and from unlit art alike. Colour cannot, so it
is compared under a torch: our art is multiplied by the torch's colour first, as the game's light does it.

## Where things are

```
docs/art/references/            the owner's pictures, their manifest, and parts.json
docs/art/references/parts/      the measured parts, an art pixel to a pixel (made by the script below), the masks
                                of the owner's things, and cut.json, the parts.json they were cut from
tools/artlab/prepare_references.py   cuts the parts out; the only step that needs Python and Pillow
tools/ArtLab/                   the lab: Subjects (what is looked at), Measures, Matches (ours beside the owner's
                                own), Lab (targets, scores, rules), Report and Sheet (what it writes), Pinned
                                (the scores held to)
tools/artlab.sh                 builds and runs it
docs/art/scores.json            the pinned scores
docs/art/log.md                 the rounds
tests/Game/ArtLabTests.cs       the lab as tests: rules kept, no group worse than pinned
```

## Adding to it

- **A subject of ours**: add it in `Subjects.Ours`, with its group and kind. A kind with no reference parts is
  measured and shown, and scored only by the rules.
- **A measure**: a function from a subject to a number in `Measures.*.cs`, and a line in `Measures.All`. Say in
  its sentence which way is which. Add a small test that it sees what it is meant to see
  (`ArtLabTests.TheMeasuresSeeWhatTheyAreMeantToSee`).
- **A reference**: put the file in its group's folder, add it to `references.json` with its SHA-256, name the
  parts to measure in `parts.json`, and run `python3 -I tools/artlab/prepare_references.py`. Commit the parts.
  A part is *exact* only if one art pixel is a whole number of the file's pixels and the file is not blurred.
- **A thing that follows the owner's pictures**: a line in `Subjects.Beside` naming the part it stands beside, and the
  part's mark `foot` in `parts.json`; take the part off `ArtLabTests.NotYetPainted`. For its shape to be scored, draw
  its mask (a polygon in the part's art pixels), cut the parts again and look at the mask on `owner.png`.
- **A stress scene**: a `TextMap` in `Subjects.Stress`. It appears on the terrain sheet.

## What the tests hold

`ArtLabTests` runs the lab on every `tools/check.sh` and in CI. It fails if a rule is broken, or if a group
scores more than 0.03 under its pinned score. So art that was approved cannot quietly get worse, and a change
to a painter that moves the art shows up as a number before anyone has to notice it by eye.

CI uploads `build/artlab` with the screenshots.
