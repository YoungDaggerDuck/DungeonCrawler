# 0016: The art is made by rounds in an art lab, against the owner's references

- **Status:** accepted; the process is the owner's request, the design is ours
- **Date:** 2026-12-10

## Context

The owner asked for "a pixel art creation process that iteratively makes amazing pixel art (code, not PNGs).
Stress tests, analyzes, evaluates, improves", with their reference pictures grouped into terrain, creatures and
cohesive, to evaluate against and to take the style from. They then asked for the pictures to be kept in the
repository, saying each is from a public source or licensed to them: "more robust and allows for more accurate
process".

Art painted in code has no artist's eye on it by default. It needs a way to be looked at in the places it can
go wrong, a way to say in numbers how it differs from what the owner wants, and a way to stop approved art
from getting quietly worse.

## Decision

- **The references are in the repository** (`docs/art/references`), in the owner's three groups, with a
  manifest that names each one and its SHA-256. They are for study and measurement only: nothing is copied or
  traced, and no build includes them. A test checks every picture against the manifest.
- **Parts of them are cut out and reduced to art pixels** by `tools/artlab/prepare_references.py`, as
  `parts.json` lists, and committed as PNG. That is the only step that needs Python and Pillow.
- **The art lab** (`tools/ArtLab`, run by `tools/artlab.sh`) is a C# program with no window. It:
  1. paints our art in **stress scenes** with the game's own painters: plain surfaces, rows of walls, a world
     with every kind of meeting, a scattering of everything;
  2. **measures** our art and the reference parts **with the same code** (`Measures`): how a surface is made,
     its colour under a torch, a thing's edge and tones, how dark and how coloured a whole screen is;
  3. makes a **target** for each measure from what the references show, and **scores** ours against it;
  4. checks the **rules** that are the owner's own and need no reference: no ink outline, hard edges, no pure
     black in a thing, no repeat from tile to tile, a figure's size, a figure standing out from the floor;
  5. writes a **report** and **sheets** with ours beside the references, to `build/artlab`.
- **A round** is: look at the sheets and the report, change the art, run the lab again. When a round is judged
  good its scores are **pinned** (`docs/art/scores.json`) and written up in `docs/art/log.md`.
- **The tests run the lab** (`ArtLabTests`): they fail if a rule is broken or a group scores more than 0.03
  under its pinned score. The GPU test adds whole lit screens of the game, which only a window can make.
- Colour is compared **under a torch**: our art is painted for full white light and the references are lit
  screens, so ours is multiplied by the torch's colour first, as the game's light does it.

## Consequences

- A score is a guide and not a judge. The targets come from a few pictures, and a measure sees one thing. The
  sheets are what is looked at; the owner's eye is what decides. `docs/art/process.md` says how to read both.
- A measure that is a fault (noise, a black edge, a repeat) is judged one-sidedly: less is as good as theirs.
- Where our art is meant to differ from the references (slate is grey, clay is not), the measure is shown and
  not scored, and the subject says so.
- The repository holds other people's pictures. `docs/art/references/README.md` says what they are and how to
  take one out. If the repository's visibility or the owner's rights change, that folder is what to look at.
- New references are a file, a line in the manifest, and parts in `parts.json`.
