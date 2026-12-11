# 0006: One painter, two canvases, and what only the GPU has

- **Status:** accepted
- **Date:** 2026-12-10

## Context

The guide (§5.2, §5.3) gives the CPU canvas and the GPU renderer one interface, `IPainter`, so that one piece of
drawing code can paint into a picture or onto the screen. It marks as new the depth buffer, the three depth
modes, a depth for each quad, `Multiply`, and light as vertex colours. It also passes on a lesson: the reference
copied a browser's canvas to the bit, and a new engine needs much less.

## Decision

- **The rule of coverage is the GPU's rule, on both painters**: a pixel is painted when its centre is inside the
  shape, with left and top edges counting as inside. Scaling takes the nearest pixel unless `Smooth` is set. With
  whole-number places and scales the two painters give the same pixels, and a test draws random scenes on both and
  compares them exactly.
- **`IPainter` holds only what both can do**: `FillRect`, `ClearRect`, `FillCircle`, `DrawImage` in three forms,
  `Save`, `Restore`, `Translate`, `Scale`, `Rotate`, `ClipRect`, `Alpha`, `Blend`, `Smooth`.
- **What only the GPU has is on `Renderer2D` itself**: `Depth` (the mode), `Z` (the depth of what is drawn next,
  0 nearest to 1 farthest), `Tint` (a colour everything is multiplied by, which is how what stands will take its
  light), text, and drawing from a `GpuCanvas`. The CPU canvas has no depth and needs no tint.
- **Colour arithmetic on the CPU is in whole numbers, rounded to nearest** (`Blending.cs`). Places are doubles:
  IEEE addition, multiplication, division, `Sqrt` and `Floor` are exact on every machine, and `Sin` and `Cos` go
  through `StableMath`.
- **A disc on the GPU is a picture** painted by the CPU canvas's own `FillCircle`, kept for its radius and for
  where its middle falls within a pixel, to a quarter. So discs agree between the painters too.
- **A rectangle on the GPU is one white pixel, tinted, and that pixel lives in the picture atlas.** Rectangles
  and pictures therefore share a batch.
- **A picture carries its own place on the GPU** (`PixelCanvas.GpuSlot`), so finding it costs nothing and the
  entry dies with the picture.
- **The glyph atlas is a second `GpuImages`** (one page of 1,024), not a second piece of code.
- **Tests that read pixels back exactly choose colours that need no rounding** (steps of 25, alphas in fifths).
  The guide asks for exact pixels for every blend mode; this makes that true on any GPU and not only on the
  software one CI uses.

## Consequences

- Art, chunk baking and review sheets can be painted on the CPU and will look the same when drawn on the GPU.
- `Smooth` is honoured by both painters and agrees to within two steps of a channel, not exactly: the GPU's
  filter is its own.
- A clip under a turn is the box round the turned rectangle, on both painters. Nothing needs more yet.
- `Engine.Core`'s `PixelCanvas` has one field that exists for `Engine.Fna`'s sake. It is typed `object` and
  nothing in the core reads it.
