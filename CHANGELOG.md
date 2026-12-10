# Changelog

What each change added, newest first. Kept up to date with each change.

## Unreleased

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
