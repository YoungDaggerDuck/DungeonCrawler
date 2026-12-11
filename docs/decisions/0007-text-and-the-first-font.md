# 0007: How text is drawn, and the first font

- **Status:** accepted; the font itself is the owner's to approve
- **Date:** 2026-12-10

## Context

The guide (§4) says how text works: TrueType through stb_truetype, a glyph painted at four times its size and
shrunk, outlines from a distance field, each glyph kept once for its size, quarter-pixel offset and outline
width on an atlas of 1,024 that starts over when full, and upright text on whole pixels. It leaves open which
font, what "size" means, and how a pixel font stays as crisp as the art.

## Decision

- **Size is pixels to the em.** A pixel font is crisp at the size it was drawn for and at whole multiples of it.
- **A font is `Crisp` unless told otherwise**: after shrinking, each pixel of a glyph is made wholly there or
  wholly not. Text then has hard edges like everything else. Clearing the flag gives smooth text.
- **An outline is everything within its width of the letters**, counted so that a width of 1 covers all eight
  neighbours of a letter's pixel. That is the chunky outline pixel art uses, and it is what makes a label read
  over anything.
- **Under a scale, glyphs are painted at the scaled size** and placed straight onto the screen's pixels, so text
  is never stretched or blurred. Turned or mirrored text is laid out along a line and put through the transform.
- **Text is laid out once, in `Font.Layout`**, and both `Font.Paint` (into a picture) and `Renderer2D`'s
  `FillText` and `StrokeText` use it. A test compares the two exactly.
- **The first font is Tiny5** (the Tiny5 Project Authors, SIL Open Font License 1.1), a pixel font five pixels
  tall, used at 8 pixels to the em and at multiples. It is in `assets/fonts/` with its licence beside it. It was
  chosen from eight open-licence pixel fonts for being the smallest that still has lower case and reads at the
  game's size.

## Consequences

- Fonts are the only asset files, as the rules say, and a test fails if a font has no licence beside it or if
  anything else appears under `assets/`.
- The font is a matter of how the game looks, so it is shown to the owner on a review sheet
  (`docs/shots/m2/font-review.png`). Swapping it is one file and one name.
- Drawing a line of text allocates a small closure. If a profile ever shows it, the layout can be turned into a
  loop without changing callers.
