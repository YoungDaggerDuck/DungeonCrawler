# Changelog

What each change added, newest first. Kept up to date with each change.

## Unreleased

### Milestone 2: the renderer

- `PixelCanvas` is a painter: rectangles, discs, pictures whole or in part, scaled, flipped or turned, a clip,
  opacity, eight blend modes, `Save` and `Restore`. Its colour arithmetic is in whole numbers.
- `Renderer2D` is the same painter on the GPU: quads in batches of 2,048, two effects that come with FNA, the
  eight blend modes as blend states, and three depth modes (`Off`, `Cut`, `Read`) with a depth for each quad.
- `GpuCanvas`: render targets with their own painter state; the screen is one, with a depth buffer.
- `GpuImages`: pictures are uploaded when first drawn and when changed, packed onto four atlas pages with a
  border each, and the pages start over when full.
- Text: `Font` reads TrueType through StbTrueTypeSharp; `FillText` and `StrokeText` draw crisp glyphs from an
  atlas of their own. The first font is Tiny5, under the SIL Open Font License.
- Seeded randomness (`Mulberry32`, `Hash2`, value noise), `Num`, `Rect`, `Affine`, `StableMath`.
- Counters open to tests: batches, quads, uploads, atlas restarts.

### Milestone 1: foundations

- The four projects (`Engine.Core`, `Engine.Fna`, `Game.Sim`, `Game.Client`) and one test executable, with
  shared build properties: .NET 10, nullable, warnings as errors, no NuGet packages.
- FNA 26.12 and StbTrueTypeSharp 1.26.10 as submodules. FNA is built for .NET 10 through its own settings hook.
- `tools/build-natives.sh` builds SDL3 3.4.22 and FNA3D from source.
- A window called `sandbox`, cleared to the ink colour, with the command line of the guide's §3:
  `--seed`, `--data`, `--calm`, `--shot`, `--frames`, `--overview`, `--help`. `--shot` works; the others are
  read and wait for their milestones.
- If no graphics driver starts, the game starts itself again once with OpenGL.
- The test runner (`[Test]`, `[GpuTest]`, `Check`) with GPU tests in one small real window.
- `tools/check.sh` builds and tests; `tools/package.sh` makes the downloadable build and starts it once.
- CI on Linux and Windows, publishing a build from each.
- PNG writing and reading, and the colour type `Rgba`.
