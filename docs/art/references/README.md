# Reference pictures

The thirty-five pictures here are what the game's art is studied and measured against. The owner supplied
twenty-five on 10 December 2026, nineteen first and then six of walls, and asked for them to be kept in the
repository; on 17 December 2026 two of their own; and on 18 December 2026 five more (28 to 32) for the return to
tiles (milestone 18, decision 0088): ground as a tile repeated with little variance, one thing to a tile, and a pond
sunk into the ground as a hole. 28 to 31 are another game's screenshots. On 19 December 2026 the owner said 32, the
pond, is their own (now `owner/32-pond.jpg`), and gave their own sheet of tile styles (`owner/33-tile-styles.jpg`) and
two pictures of grass (34, another game's floor close up, and 35, from where is not known).

**All but the group `owner` are other people's work**: screenshots of games, and preview sheets and sprites from art
packs. The owner states that each is from a public source or that they hold the licence for it. Their rights stay with
their makers, and nothing this repository says about its own code or art applies to them.

**The pictures in `owner/` are the owner's own art** (32 and 33 too, since 19 December 2026): their drafts of how a meadow is to look, the first for its
overall look and the second for its colouring and its pond. The owner's words: "You can get VERY close to this look,
as it is my art - almost copy some places but adapt to the game." So these two, and only these two, may be followed
closely (`"mayBeFollowedClosely": true` in `references.json`; decision 0077). Where they and an older reference
disagree about a meadow, they win. They are still not part of the game: no build or package includes them.

**Reference 04 is also the study of light and foliage** (the owner, 17 December 2026: "for lighting and foliage design
really learn from and lean into this look"). It is another game's screenshot like the rest: its principles are learnt
from, and nothing of it is copied, traced or matched.

How they are used:

- Other people's work is for study and measurement only. Nothing in the game is copied or traced from it: every
  picture in the game is painted in code (`CLAUDE.md`, "Rules that are not to be bent"). The art lab measures each of
  those pictures alone; it sets ours beside a part and matches the two only for the owner's own (`Matches.cs`), and
  refuses any other.
- They are not part of the game. No build, package or asset folder includes them.
- `references.json` names every picture, its group, what it shows, what is known of where it came from, and
  its SHA-256, so the art lab can tell that it is measuring the same pictures as before. A test checks it.
- `parts.json` names the parts of them that the art lab measures. `parts/` holds those parts cut out and
  reduced to one pixel for each art pixel, made by `tools/artlab/prepare_references.py`. They are what the
  lab reads; `docs/art/process.md` says how. A part of the owner's pictures may have a mask, its thing's outline
  drawn by hand (`parts/<name>.mask.png`); `parts/cut.json` records the `parts.json` the parts were cut from.

## The groups

| Group | What it is for | Pictures |
|---|---|---|
| `cohesive/` | Whole scenes: how terrain, things, figures, light and dark sit together on one screen. | 01 to 08 |
| `terrain/` | Ground, walls and what grows. The cohesive scenes are also measured for terrain, by named parts. | 09 to 11; 20 to 25: walls as blocks (`docs/art/walls.md`); 28 to 32: the return to tiles |
| `creatures/` | Figures and creatures: proportions, shading, facings and movement. | 12 to 19 |
| `owner/` | The owner's own art: how a meadow is to look. It may be followed closely. | 26 and 27 |
| (interface) | No folder of its own: the interface's proportions, from the pictures that show one. Only proportions are kept; the interface is our own design (decision 0032). Its parts are cut from 01. | 01, 08, 20, 22 and 23 |

A picture is filed under one group and may serve others: `references.json` says which (`also`).

## Where each came from

`references.json` records what is known. Where it says "source not recorded", the owner knows the source and
it has not been written down yet. Add it there when it is known.

## Taking one out

Delete the file, its entry in `references.json`, and the parts cut from it in `parts.json` and `parts/`. The art
lab then measures without it. Its targets will move, so run it and pin again if the art still stands.
