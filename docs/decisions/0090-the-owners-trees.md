# 0090: The owner's broadleaf and birch, each to a side of a place

- Status: accepted (milestone 18)
- Date: 19 December 2026
- Amends: 0078 (the meadow's trees), 0080 (the meadow's and the glade's lines of trees), 0076 (trees that sway)

## Context

On 19 December 2026 the owner went through three rounds of trees drawn by rule (`tools/mockups/look_trees*.py`) and then
sent a picture of trees they hold a licence for, asking that its broadleaf and birch be taken "exactly 1:1 for starters!
And then work a little from there". They chose its broadleaf in ten versions ("Regular tree perfect!") and the birch in
nine versions that differ a little (`look_birch_minor.py`, all but its tenth: "Don't like bottom right!"). Then: "Start
implementing our new trees into the game! Have some rules to ensure variance but coherence so they grow in places that
make sense, next to similar ones, not necessarily in clusters but in similar areas! Remove other trees now".

## Decision

- **The picture is kept with the owner's word** (`docs/art/licensed/`), and the rule of originality now names pictures
  licensed to the owner beside their own. The game holds no picture file: `tools/mockups/export_trees.py` writes the
  chosen trees into `src/Game.Client/Art/ObjectArt.Trees.g.cs` as a palette and rows of letters (leaves lower case, bark
  upper case), and `ObjectArt.Trees.Licensed.cs` draws them. The broadleaf is `leaf-tree`, ten designs; the birch is
  `birch`, nine; `golden-birch` is the first three birches turned gold.
- **They stand still.** They are the owner's pictures as chosen: no frames of sway. A crown still thins while the player
  stands behind it (its rows of leaves, `Picture.Thins`) and casts the dappled shade.
- **Variance with coherence, in two ways:**
  - *Where they grow.* Every ringed place is parted by a line through its middle, at one of eight headings drawn from the
    place's nature, its course wandering a tile either way (`Strewing.Part`, `Parts.Parting`). A strewn line may keep to
    a side (`RingStrewn.Side`), and within `Mix` (2) tiles of the line either side may grow. The meadow's broadleaves keep
    to one side, in stands of one to three, and its birches to the other, in stands of two or three, both within seven
    tiles of the rim of the sky, with one lone broadleaf at most in the open middle. So each kind has an area of its own
    and they meet mixed. Over 200 meadows: 11 to 24 trees, 18 on the mean (9 of each); both kinds in every meadow; a
    tree's nearest tree is of its own kind 89 % of the time (`NatureTests`). A glade has a broadleaf or two and a birch
    or a stand of up to three, likewise.
  - *How they look.* A tree's design is chosen by its place (`ObjectArt.DrawnTreeDesignAt`): its colouring (a group of
    designs: plain greens, forest, emerald, olive for the broadleaf; plain, yellower, bluer, fresh for the birch) by a
    field that turns over some eight tiles, its shape within the group by the tile. So a stand reads as one kind of tree
    in one season of leaf, its trees each of their own shape (four pairs in five two tiles apart share a colouring).
- **The other trees are gone from meadows and glades**: spruces and their young, young broad trees, golden stands and the
  glade's blossom tree. Their kinds and pictures stay for other places and for later. Generation is version 102.
- **The art lab** shows the new trees and holds them to every rule of what stands but `no-ink-outline`: the darkest green
  of the owner's picture, at a crown's foot, is near black by our measure (`Subject.Licensed`). The `owner` group,
  which still measures the meadow's tree against the owner's old drafts, falls to 0.68; round 27 is pinned with that
  reason.

## Consequences

- Trees of the old painter (`ObjectArt.Crowns.cs`) are no longer the broadleaf's or the birch's; the young tree still
  uses it. The meadow-art tests of the old broad tree's crown still hold its painter.
- Changing a tree means changing its mock-up and running the export again; the `.g.cs` file is never edited.
- The licence's own terms are to be added beside the picture when the owner gives them.
