# Reference pictures

The twenty-five pictures here are what the game's art is studied and measured against. The owner supplied them
on 10 December 2026, nineteen first and then six of walls, and asked for them to be kept in the repository.

**They are other people's work**: screenshots of games, and preview sheets and sprites from art packs. The
owner states that each is from a public source or that they hold the licence for it. Their rights stay with
their makers, and nothing this repository says about its own code or art applies to them.

How they are used:

- For study and measurement only. Nothing in the game is copied or traced from them: every picture in the
  game is painted in code (`CLAUDE.md`, "Rules that are not to be bent").
- They are not part of the game. No build, package or asset folder includes them.
- `references.json` names every picture, its group, what it shows, what is known of where it came from, and
  its SHA-256, so the art lab can tell that it is measuring the same pictures as before. A test checks it.
- `parts.json` names the parts of them that the art lab measures. `parts/` holds those parts cut out and
  reduced to one pixel for each art pixel, made by `tools/artlab/prepare_references.py`. They are what the
  lab reads; `docs/art/process.md` says how.

## The groups

| Group | What it is for | Pictures |
|---|---|---|
| `cohesive/` | Whole scenes: how terrain, things, figures, light and dark sit together on one screen. | 01 to 08 |
| `terrain/` | Ground, walls and what grows. The cohesive scenes are also measured for terrain, by named parts. | 09 to 11, and 20 to 25: walls as blocks (`docs/art/walls.md`) |
| `creatures/` | Figures and creatures: proportions, shading, facings and movement. | 12 to 19 |
| (interface) | No folder of its own: the interface's proportions, from the pictures that show one. Only proportions are kept; the interface is our own design (decision 0032). Its parts are cut from 01. | 01, 08, 20, 22 and 23 |

A picture is filed under one group and may serve others: `references.json` says which (`also`).

## Where each came from

`references.json` records what is known. Where it says "source not recorded", the owner knows the source and
it has not been written down yet. Add it there when it is known.

## Taking one out

Delete the file, its entry in `references.json`, and the parts cut from it in `parts.json` and `parts/`. The art
lab then measures without it. Its targets will move, so run it and pin again if the art still stands.
