# 0009: One door for art, and where a drawn file could one day come in

- **Status:** accepted
- **Date:** 2026-12-10

## Context

The rules say every picture is painted in code, and the only asset files are fonts. While the foundations were
being built, the owner asked what drawn PNG sheets would give and cost compared with painting in code. The
answer given was:

- **Painted in code**: variety is nearly free (palettes, outfits, 16 designs to a block, edges that follow the
  neighbours); derived pictures (glow, the hit flash, outlines, shadows) come from a function; art is text, so it
  shows up in a diff and can be tested; it needs no pipeline; and it is provably original. It is weak at hand
  polish and at lively frame-by-frame animation, and no artist can open it in a drawing program.
- **Drawn files**: any artist can make them, and they are the best route to expressive animation; but someone
  has to draw them, every variant must be drawn or composited in code anyway, each sheet needs its own data
  (frames, base lines, glow masks), and they are binary files.

The recommendation was to keep painting in code, and to shape the code so that the choice need not be made now.
The owner has not changed the rule.

## Decision

- **Everything that draws asks `ArtLibrary` for its pictures, by what the thing is.** Nothing else paints, and
  nothing else knows where a picture comes from. The painters themselves are plain functions, one file to a
  subject (`GroundArt`, `WallArt`, `ObjectArt`, `FigureArt`), that return a `PixelCanvas`.
- **A picture of something that stands is a `Picture`**: its colour picture, the pixel that sits on its place on
  the ground, and its glow picture if it has one. That is everything the renderer needs, whoever made it.
- **What comes in many combinations is painted when first wanted and kept by a key of the facts it was painted
  for** (guide §6).
- **No drawn file is read today.** The seam is only this: because pictures are reached through one class, a
  drawn file standing in for one picture would be a change inside `ArtLibrary` and a relaxed rule, and nothing in
  the rendering or the simulation would move. `Engine.Core` can already read PNG, which was written for tests.

## Consequences

- The rule "the only asset files are fonts" still holds, and a test fails if anything else appears under
  `assets/`.
- Art that depends on other art (a wall's shadow on the ground, a ground reaching into its neighbour) asks the
  library for the neighbour's picture, so it too would follow a replaced picture.
- The library belongs to the window and holds only what can be painted again. It can be thrown away whole.
