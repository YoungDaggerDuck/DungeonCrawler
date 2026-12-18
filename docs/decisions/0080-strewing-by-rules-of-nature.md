# 0080: Strewing by rules of nature

- **Status:** accepted (milestone 17, step 4). The meadow's own lines follow in later steps; their numbers are the
  owner's to judge on the lab's sheets
- **Date:** 2026-12-18

## Context

The owner: "I still want some natural variation … Some nice randomness to it, but with rules etc. for what makes sense
next to each other, close to each other etc." Their pictures show spruces in small stands with young ones beside
them, birches in twos and threes, ferns and mushrooms by trees and logs, pebbles round boulders, reeds at the bank,
pads away from it, flowers in clusters a few tiles apart, bushes along the edge and an open middle.

A natural place is a ringed structure (decision 0070): lobes, bands, doors, and things strewn over a band, a tile in
so many or a count, kept apart, with a guard so that what blocks never cuts the walk from the door. That could say
none of the above. And it had three faults of its own:

- Strewing drew from the structure's own generator, which then drew where the place stands. So any change to a
  strewn line moved every place of that kind, and every line after it.
- A capped `OneIn` line rolled over its band in reading order and filled its cap in the north.
- A count line's tries were drawn over the whole band, so a narrow rule would have found no tile.

## Decision

**New fields of a strewn line** (`RingStrewn`), each off unless a line says otherwise:

| Field | Meaning |
| --- | --- |
| `GroupLeast`, `GroupMost`, `Spread` | Each thing placed brings a group, a stand or a patch: so many of its letter in all, the others within `Spread` of the first |
| `GroupsApart` | No two groups' first tiles nearer than this. `Apart` is still between any two tiles the line lays |
| `Near`, `Within` | Only on a tile within `Within` of a tile holding one of the letters `Near` |
| `Off`, `Clear` | Never on a tile within `Clear` of a tile holding one of the letters `Off` |
| `From`, `To` | Only this deep in its band, counted from the band's outer edge (1 is its outermost ring) |
| `Rows` | A stamp of several letters laid whole or not at all, its upper left on the tile chosen; the line's `Letter` is its first |
| `Where` | `Anywhere`, `AtWater` (water at one of the tile's four sides) or `OffShore` (a tile of water with water on all eight) |

Distances are the most of across and down, in whole tiles. Nearness is read from a map made once a line (two sweeps of
the rectangle, capped at 8), **as the place stands when the line begins**: so the order of the lines is the order
things grow in, trees first, then what grows by them.

**A place's nature.** Once its lobes and doors are drawn, as before and in the same order, a place draws one more
number from its structure's generator: its nature. Line i then strews from
`Mulberry32(Hash.Mix(nature, Parts.Strewn(i, letter)))`, and the pool to come from `Parts.Pool`. So tuning a line
moves nothing another line draws, and where a place stands never again depends on what is strewn in it.

**How a line is strewn** (`Gen/Forms/Strewing.cs`):
- Its **eligible tiles** are listed once: its band's bare tiles that pass what does not change while it is laid
  (depth, near, clear of, where, not reserved for a way in).
- With `OneIn`, the list is **shuffled** by the line's generator and every tile of it rolled for in that order. A line
  that reaches its `Most` has taken from all over the place.
- With a count, each thing's first tile gets `Tries` (8) draws **among the eligible list**; each further member of its
  group, 8 draws of a step of up to `Spread` from the first.
- What changes as the line is laid is checked tile by tile: what is taken, `Apart`, `GroupsApart`, and the guard.

**The guard, cheaper.** Before a thing that blocks is written, the walk from `@` must still reach every tile feet
stand on. If every tile of the ring round it (the eight round a tile; round a stamp, the ring round the whole stamp)
is one feet stand on, it is kept with no flood: the ring joins whatever the thing parted. Otherwise the place is
flooded with the thing's tiles taken out, as before.

**`StructureRules` refuses**, with a sentence: a `Near` or `Off` letter that means nothing; a `Within` or `Clear` out
of 1 to 8; a `From` over a `To`; a stamp whose rows differ in length, that does not begin with its line's letter, or
that holds a letter that is no object on the band's own ground; a group whose most is under its least; `AtWater` or
`OffShore` in a place with no water; `OffShore` on a band that is not water. A line that strews what blocks has a
`Most`, so that laying is bounded (`PlaceTests`).

**Versions.** Milestone 17's range is 80 to 99 (amending decision 0050's list, as 0070 did). **80 is this step.** No
line of the game's table changes, but every ringed place (glade, pond, meadow, grove, skywell) is drawn to a new spot,
with the shape and doors version 63 drew for it (`NatureTests.EveryShapeAndDoorIsAsItWas` holds hashes of 500 lays of
each, taken from the code before), and what is strewn in it falls on other tiles. From here on a change to a line
moves only what that line strews.

**The meadow's and the glade's trees** are the first lines written by these rules (step 6, **version 81**): in the
meadow, two or three stands of one or two spruces, two to four young spruces within 3 of a spruce and never against
one, one or two stands of one to three birches, at most one stand of two or three golden birches clear of every
other birch by 6, three to five broad trees 7 apart, at most one lone tree nine deep and deeper, four or five young
trees; all but the lone one within eight tiles of the rim of the sky, so the middle is open. Some 13 to 27 trees,
20 on the mean (the owner's first picture: about 22). The glade has at most one spruce with a young one, at most one
pair of birches, one broad tree, a young tree or two and its one blossom tree.

**Twice as many, after review point 4** (version 85): the owner's first picture shows a whole meadow, and a screen of
the game a quarter of it, so a screen of ours held half the trees and bushes theirs does. Now four to six stands of
spruce, three or four of birch, seven to nine broad trees five apart, eight to eleven young trees, and bushes one
tile in four of the rim's four rings: 32 to 50 trees, 39 on the mean; the middle is still open, with a lone tree in
a third of meadows. A screen draws 130 standing things at the most.

**What lies and grows among them** follows (step 11, **version 82**): a log or two as stamps (`"123"`, `"54"`), a stump,
boulders with pebbles round them, bushes along the rim and on the fringe, ferns, mushrooms and leaf clumps near trees
and logs, tufts at the foot of things; then flowers, a line a colour (decision 0087), each in groups of two to four
with its groups five apart and clear of every colour laid before it by two, so a patch is one colour with open grass
round it: some 75 tiles of flowers to a meadow, a tenth of its open grass, where one tile in five was sprinkled. The
glade takes the same in small; the grove's flowers are patches of pink and white. A line's generator is now mixed from
its number and letter with no string made (`Parts.Strewn`; review 2, N6), which moved every line's draws: one more
reason for the version.

**A group that does not reach its least is taken back whole** (added with step 6): a stand of two is never one tree
alone, so no golden birch stands by itself.

## Not as the plan wrote it

- **A line on the pool's letter** waits for the pool (step 12, decision 0081). `AtWater` and `OffShore` are here
  already, said of water in general (ground that is an edge, decision 0071), so they hold for a band of water, as in
  the skywell, and will for a pool with no change.
- A count line with no eligible tile draws its count and nothing more.

## Consequences

- Worlds begun before version 80 are refused, as every change of generation refuses them until the first release
  (decision 0050).
- Laying a place costs a pass and at most four sweeps more a line, and far fewer floods: the meadow, with everything of steps 11 and 12 strewn, floods 5.8
  times a lay on the mean, where a place thick with trees flooded some 300 times. The median of 500 lays of a meadow is
  about a millisecond (1.0 to 1.1 on the machine that builds this), and the test bounds the median at 5: the slowest of 500 is
  the machine's doing as much as ours (4 to 16 ms on a shared machine, seen to pass 20 with other tests running), so it
  is printed and not bounded (`PlaceTests.LayingAPlaceVisitsABoundedNumberOfTiles`; review 2, S2).
- `NatureTests` holds each field on places made for the tests, and each was seen to fail with its rule dropped: the
  ring read as four tiles, the shuffle left out, one generator for all lines, tries over the whole band, and
  `GroupsApart`, `Near` and `From` ignored.
- Two film tests were bound to where seed 1's places happened to stand (how many trees stand within six tiles of a
  grove's door; whether the first gust a tile past a meadow is already fainter). Both are restated for what they mean.
