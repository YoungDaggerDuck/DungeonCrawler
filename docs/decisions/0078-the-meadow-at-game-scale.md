# 0078: The meadow at game scale: trees four tiles across, grown by rule, lit along their tops

- **Status:** accepted (milestone 17, step 3). How big the trees are and how they look is the owner's to judge, on
  the lab's sheets and the film
- **Date:** 2026-12-18

## Context

The owner's pictures of a meadow (decision 0077) are "more zoomed out than it will be in gameplay". Before anything in
them can be followed, their scale has to be settled. And milestone 16's one tree in leaf, 36 by 44, is half the size
of theirs and has a quarter of its tones: five pale masses over a thin straight trunk, where theirs is a dozen lumps
of leaf with dark between, on a trunk that flares and forks.

## Decision

- **Two picture pixels are one art pixel, and 32 picture pixels are a tile.** The animals' blocks are two picture
  pixels; the glowcaps in the first picture's cave rooms are then the size of ours; and at that scale a screen of ours
  (480 by 270) shows less than either picture, as the owner said it would. So the first picture is 43 tiles by 36,
  its lit meadow about 39 by 28, which is our meadow's size already.
- **What is rooted is drawn at that scale.** A broad tree is 64 to 72 across and 68 to 76 high, four tiles, in a
  picture of 76 by 80 (`ObjectArt.BroadWidth`, `BroadHeight`). The other kinds follow in their steps.
- **Animals are sized to the delver**, at three quarters of that, or a fawn would stand taller than the player. It is
  the one place the pictures' proportions are left, and the owner chooses on a sheet that shows both (step 15).
- **Ramps of six and seven steps** (`Palette.Canopy`, `Bark`, and `Meadow` of decision 0079), where the guide asks
  for two to five tones to a material: the owner's crowns use seven. They are the second picture's colours, the one the owner called
  better coloured (round 12: a body takes its middle tones, the light its brightest and the shade its deep
  blue-green; its middle tones laid flat all over were what read grey-olive), taken
  back from how they show under the day to full white light, and they turn hue with the light: the dark steps are the
  bluer greens, the light ones the yellow, so leaves in shade are cool and dull. **No step is near black**, though the
  pictures' own outline greens are (the lab's rule 1 would fail them): each ramp's darkest is lifted clear.
- **A crown is lumps of leaf, painted by one painter** (`ObjectArt.PaintCrown`, `ObjectArt.Crowns.cs`), back to
  front, the lower lumps in front so that every lump shows its lit cap:
  - a lump is **a rosette of eight leaves** round a lit middle, turned one of three ways, each leaf its own length
    and ending in a round, so that a lump's outline is gently scalloped (round 11: pointed leaves read as spikes),
    the crease between two leaves a tone down. The leaves are found by slopes; no
    angle is taken. (The plan's first rule, a round with leaf points only along its underside, read as stacked
    hedges, not as leaves. The owner's second picture draws each lump as a rosette.)
  - it is a rounded mass lit from the upper left, in tones 1 to 6, **with a cap of light of its own** (round 11),
    moved a little by where the lump stands in the whole crown, so that the crown's upper left is in the light and
    its lower right in its own shade; its underside is in its own shade, to tone 0;
  - a lump shades the lump behind it for four rows under its lower edge: the dark pocket between lumps;
  - what is left open inside the crown is its dark inside, not a hole to see grass through;
  - **the edge of the whole crown is dark only where it faces down or right.** Where it faces up or left it keeps its
    tone and a step more: a rim of light. A dark ring all round reads as an outline; the owner's second picture and
    the study of light and foliage light their top edges.
  - Two fifths of a crown and more is its three darkest tones and a third its three lightest (the owner's: 45 % in
    their three darkest, 20 % in their two lightest).
- **A trunk** (`PaintTrunk`) is twelve pixels wide, flares over its lowest eleven rows to twice that and into root
  wedges that taper along the ground, is lit on its left third and furrowed, bends as it rises, and forks well under
  the crown into three boughs that are seen going up into it.
  Blades of grass across its foot seat it.
- **Leaves** (round 13, review 1: a lump of three flat bands read as a cloud): the mass of a lump is leaves laid like
  scales four pixels by three, a leaf's upper left a tone up and its lower right a tone down, one in four lit all
  over, so a cap of light is several pale leaf shapes with a toothed edge. **The crown is lit as a whole** too: its
  top lumps a tone brighter, its lowest a tone darker.
- **Designs are grown by rule from a design number.** The broad tree has six, each with proportions of its own
  (`BroadDesigns`: which crown, which way round, how broad, how deep, how far lifted off the fork), out of three
  whole crowns written out as the owner's three are: a dome, a wide crown, a crown in tiers (round 13: six designs
  of one silhouette were one tree). Crowns are 58 to 74 across and trees 66 to 79 high. As first built, two were written out and four grown from them: one of the two laid the other way round across (the light is worked out afresh, so nothing is
  mirrored), drawn a little taller or broader, every lump moved and resized by the design. (Rows of lumps laid by a
  rule of their own left a gap in the crown's middle; growing from whole crowns cannot.) A tree is never mirrored.
- **A crown sways** as before: its lumps a pixel left, in the middle, a pixel right over the same trunk.
- **A side margin.** What stands was gathered a tile either side of the view; a crown reaches two tiles and more from
  its trunk. `WorldRenderer.SideMargin` is 3, beside the margins north and south, so a tree whose trunk is off the
  side of the view still shows its crown, and the overview gathers the same. Two tiles would do for a crown of 76
  pixels (review 1, N1); the third is for what is wider than a crown and drawn from the same list: its shade on the
  grass (62 pixels now, a dappled picture wider than the crown at step 13) and its sway. The light field is wider by
  as much: 45 tiles by 33 for a 16:9 view, where it was 41 by 33 (decision 0072).
- **A shadow may be flatter than half its width** (`Picture.ShadowHeight`) **and of a tone of its own**
  (`Picture.ShadowTone`): a broad tree's is 62 by 22 and a deep green (`ObjectArt.Shade`), the owner's shade on grass
  and not the ink's plum, until its dappled shade (step 13).

## Consequences

- A tree hides a figure for three tiles north of its trunk. Step 7 thins a crown the player stands behind.
- `MeadowArtTests` holds the size, the shares of shade and light, the lit top edge and that no two designs are alike;
  `WorldRendererTests.ATreeAtTheScreensEdgeDoesNotPop` holds the margin.
- The lab's `tree-leaf-*` are six subjects, shown in `terrain` and matched in `owner` against the three broad trees.
- The blossom tree and the bare tree keep the older painter and size until the grove's round.
