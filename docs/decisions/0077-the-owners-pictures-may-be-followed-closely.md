# 0077: The owner's own pictures may be followed closely, and only they are matched

- **Status:** accepted (milestone 17, step 1). Whether ours reads as theirs is the owner's to judge, on the lab's sheets
- **Date:** 2026-12-17

## Context

Until now every reference picture was other people's work: screenshots of games and sheets from art packs, kept at the
owner's wish for study and measurement only, with nothing copied or traced from them (`CLAUDE.md`, decision 0016). The
art lab measures each one alone and makes, for each measure of each kind of subject, a target from the span the
references show.

On 17 December 2026 the owner drew the meadow they want, two pictures of their own, and said: "You can get VERY close
to this look, as it is my art - almost copy some places but adapt to the game." And: "First attached image for overall
look - second has better coloring. I like the 'pond' from the second more." An hour later they gave a third picture,
for light and foliage: "really learn from and lean into this look". That third picture is a screenshot of another
game, byte for byte the picture already kept as reference 04 (`cohesive/04-dark-forest.webp`).

So there are now two kinds of reference, and the difference must be held by more than good intentions.

## Decision

- **The owner's two pictures are a reference group of their own, `owner`**: `docs/art/references/owner/
  26-meadow-overall.png` and `27-meadow-colour.png`, each flagged `"mayBeFollowedClosely": true` in `references.json`.
  They are the owner's own art and may be followed closely: shapes, kinds and spread from the first, colour and the
  pond from the second. They are still in no build or package. The copies in `docs/work/m17-meadow-art/owner-art/`
  stay, since the brief names them.
- **Where the owner's pictures and an older reference disagree about a meadow, the owner's pictures win.** Grass and
  the meadow's tree in leaf were scored against references 02, 05 and 09. They leave those on purpose: `floor-grass`
  and `tree-leaf-*` are shown only in the group `terrain`, and scored in the group `owner`. The blossom tree stays
  scored against reference 09. The fall this makes in what `terrain` holds is chosen, not slipped in.
- **A match is a measure of two pictures** (`tools/ArtLab/Matches.cs`). A subject of ours names the part of the
  owner's pictures it is set beside (`Subject.Against`); ours is painted in its setting (on our grass, in a canvas the
  size of the part, its foot on the part's mark `foot`, with its shadow, under the mean day), and the two are
  compared:

  | Match | What it says | Scored |
  | --- | --- | --- |
  | `palette-away` | The mean distance from each of our pixels to the nearest of the part's 24 commonest colours (binned at 4 bits a channel, each bin its mean), of 441 | 1 at 12 or under, 0 at 60 |
  | `palette-missed` | The same the other way round | 1 at 12 or under, 0 at 60 |
  | `tone-spread` | How far our contrast (95th centile of brightness less the 5th) is from theirs, as a share of theirs | 1 within a tenth, 0 at six tenths |
  | `shape-overlap` | Of what either thing's shape covers, the share both cover | 1 at 0.6, 0 at 0.2; only where the part has a mask |
  | `width`, `height`, `light-side` | Ours and theirs | shown |

  - A green thing cannot be cut from green grass by colour, so **the owner's shape is a mask drawn by hand**: a
    polygon in `parts.json`, cut by the prepare script as `parts/<name>.mask.png`, and shown on the sheet to be looked
    at. `shape-overlap` is taken only for a part that has one. The three broad trees have theirs.
  - A part may name matches that are **shown and not scored** for it (`"shown"`): the colour of a part of the first
    picture where the second, of the better colouring, shows the same thing.
  - The pictures have no pixel grid (their blocks are about two picture pixels, smoothed), so their parts are
    averaged, never exact: colour, contrast, outline and size can be compared, grain cannot.
- **Only a part of a picture that may be followed closely may be matched.** The study of light and foliage, and every
  other reference, is measured picture by picture as it always was, and nothing of ours is ever set against one of
  their parts to be pulled towards it: a match against another game's sprite would be a machine for tracing it.
  `Lab.Run` refuses such a subject with a sentence, and `ArtLabTests.NoMatchAgainstAStudyReference` holds both that no
  subject names one and that the lab refuses. Nor may a part of another's picture be of a kind of the owner's group
  (`owner-…`), whose parts give ours their targets: the lab refuses that too (review 1, S8).
- **Matches that see form** (review 1, S1: without them a crown lit from the lower right scored better than ours, and
  a crown or a grass of noise as well as ours): `light-side-off` (how far our thing's lit side is from theirs),
  `lump-scale-off` (the scale of the texture inside the thing's shape, ours against theirs) and `texture-off` (the
  scale of a stretch of grass against the one part whose form we follow, A's; B's two are painterly and shown).
  `ArtLabTests` holds that each fails what it is for. The eye still judges leaves.
- **Measures of one picture, new, for the group**: `texture-scale` for grass (the distance at which its brightness is
  half as like itself, which survives averaging; shown, since a span wide enough for all three of the owner's
  stretches takes noise too, and scored as `texture-off`), and for a screen the scene's measures
  with `canopy-share` and `bloom-share` shown (are there as many trees and flowers on a screen of ours as of theirs?).
  A screen of ours is of the kind `owner-scene`, so its targets come from the owner's two screens alone.
- **The group `owner` is scored and pinned like any group** (`Lab.Groups`, `docs/art/scores.json`): the mean of its
  matches and its measures.
- **Two sheets** (`Lab.Report.Owner.cs`): `owner.png`, every part with ours beside it, every design of ours at the
  game's size and enlarged, and the parts not yet painted; `meadow.png`, a screen of our meadow beside the owner's two.
- **A part not yet painted is on a list that only shrinks** (`ArtLabTests.EveryOwnerPartHasOursBesideIt`).
- **The parts are cut from `parts.json` as it is.** The prepare script records the file's SHA-256 in
  `parts/cut.json`, and a test compares it, so a box moved and not cut again is seen with no Python in the tests
  (the plan asked for `prepare_references.py --check` in the lab's test; CI and Windows have no Pillow, and the
  tests need none).
- **The study is reference 04 already.** No file is added; its entry gains `"study"` and its scale (1.667 picture
  pixels to an art pixel). The references are twenty-seven pictures.

## Consequences

- A match is a guide: it sees colour and outline and misses whether a crown reads as leaves. A round is pinned when
  its sheet reads as the owner's at the game's size (`docs/art/process.md`).
- `docs/art/references/README.md` says which pictures are other people's work and which are the owner's own.
- The `terrain` group's pinned score no longer holds grass or the leaf tree; `owner`'s first pin (round 8) is the art
  as milestone 16 left it, the "before".
