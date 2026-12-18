# m17-meadow-art: the meadow, as the owner drew it

**The owner's words** (17 December 2026, 22:50), with two pictures of their own, in `owner-art/`:

> This is amazing! I think we can make it a bit easier for me to relate to, if we make some graphical art changes
> first - so it looks more like i want. Then answer more questions. So let's keep and refine the summary.
>
> But before we go down that path, I want a major graphics overhaul. I drafted some art of how I want the MEADOW to
> look, so let's take that first. I want e.g., this tree variation, nice looking grass, shrubs, etc. stones,
> animals, etc.
>
> You can get VERY close to this look, as it is my art - almost copy some places but adapt to the game. I still want
> some natural variation, grass edges, etc. which we can do as we draw the pixels with code right? Some nice
> randomness to it, but with rules etc. for what makes sense next to each other, close to each other etc.
>
> First attached image for overall look - second has better coloring. I like the "pond" from the second more (the
> second image is the one with the simple not long pond).
>
> This is of course more zoomed out than it will be in gameplay.

**The pictures.** Both are the owner's own art, given to follow closely.
- `owner-art/meadow-overall.png` (1371 × 1147) is **the overall look**: what grows, how it is spread, how the meadow
  falls off into the dark at its edge, and the cave rooms round it.
- `owner-art/meadow-colour.png` (1305 × 556) is **the colouring**, warmer and richer in flowers, and **the pond**: a
  simple, rounded pond with lily pads and pink lilies, grass and reeds to the water. The owner prefers it to the
  long stream of the first picture.

**Goal.** A meadow in the game looks like these pictures, at the game's own scale, which is closer in than the
pictures. Every picture is still painted in code. It should look varied and natural, but by rules: what grows where,
what clusters, what keeps apart, and where grass gives way at its edges.

**What the pictures show, to match.** The planner reads both pictures closely and may find more.
- **Trees, of several kinds:**
  - broad round trees in leaf, their crowns lumps of leaves, lit from the upper left, with roots flaring at the foot;
  - birches, with white trunks marked dark and lighter crowns (a golden one in the second picture);
  - dark pointed spruces in tiers;
  - young trees and saplings.
- **Undergrowth:** round leafy bushes and shrubs, ferns, and tufts of tall grass.
- **Grass:** rich and textured, with clover-like leaves, lighter and darker patches, and edges where it meets other
  ground.
- **Flowers in clusters:** yellow, white, pink, purple, and tall blue spikes. The second picture's mix of colours.
- **Brown mushrooms:** alone, in clusters, and on logs.
- **Fallen logs** (with mushrooms) and **cut stumps**.
- **Mossy grey boulders**, with small stones round them.
- **Animals:** a deer (a fawn), a fox, rabbits (brown and white), bluebirds (on a stone, on the ground) and orange
  butterflies.
- **The pond of the second picture:** a rounded pond, its bank grassy with a few stones, lily pads and pink water
  lilies on it, reeds at its edge.
- **The edge:** in the first picture, the meadow's light falls off into the dark, with the cave and its glowcaps
  beyond. That is the game's fringe now (decision 0072). The second picture shows rock walls close round. The
  owner's question 3 of the review pack, how a place under the sky ends, is still theirs; keep the fringe until they
  answer.

**In scope:** the meadow and the first area's glade (felt and named as a meadow), what grows and stands in them, their
grass and flowers, their pond, and the animals that live there. Parts that groves, skywells and ponds share with
the meadow (grass, a tree, the water) may change with it. Say so in the plan, and keep the other places whole.

**Not in scope:** the other places' own looks (the next rounds of the overhaul, at the owner's word); streams; new
gameplay beyond animals that come and wander as critters do (decision 0074).

**The rules that still hold** (CLAUDE.md): painted in code, original apart from following the owner's own pictures,
hard edges for what stands, no outline and no near-black edge, pure black only for what is not seen, no shaders of
our own, a terrain pixel reads tiles at most two away, generation the same on every machine, everything that decides
what happens next saved and hashed, a frame of the interface makes nothing new, cost counted.

**The owner's pictures as references.** They join `docs/art/references/` as a group of their own (`owner/`), with the
owner's words that they may be followed closely, unlike the other references, which are for study only. The art lab
cuts parts of them (each tree, a bush, a patch of grass, each flower cluster, a boulder, a log, a stump, mushrooms,
each animal, the pond's bank and its lilies) and measures our art against them, side by side, in rounds
(`docs/art/process.md`). A decision record says so.

**Done when:**
- a meadow at game scale, beside the owner's pictures, reads as the same place;
- every element listed above is in it, with variety by rule;
- the lab's sheets show each element beside the owner's;
- the walk film is taken again;
- the meadow's cost is counted and bounded;
- all tests and CI are green.

**Branch** `m17-meadow-art`, from `m16-natural-places` at 182e0b2 (PR 19 is open). **Worktree**
`/home/claude/dc-m17-meadow-art`.

**For the owner:**
- the side-by-side sheets: each element, and a meadow screen beside their pictures;
- the walk film;
- then the review pack, refined (their words: "let's keep and refine the summary").

## Added: light and foliage, to learn from (17 December 2026, 23:24)

**The owner's words**, with a third picture (`study/light-and-foliage.webp`, 800 × 450): "Also for lighting and foliage
design really learn from and lean into this look! I want you to include that in the strategy."

**What this picture is.** A screenshot of another game, unlike the owner's two meadow drafts. So it is a study
reference, like `docs/art/references/` 01 to 08. Its principles of light and foliage are to be learnt from and leaned
into, but nothing is copied or traced from it (CLAUDE.md). It joins the references as `cohesive/`, numbered after the
last, with "source not recorded" until the owner says where it came from.

**What it shows, to learn from.** The planner and reviewer read it closely and may find more.

**Light:**
- Light falls in soft shafts from above, slanting across the scene.
- Where the shafts land, the ground shows dappled pools of warm, yellow-green light.
- From those pools the light falls off softly into deep, cool shadow.
- Strong contrast: masses of near-black rock frame the lit ground.
- Glowing things (orange mushrooms) carry warm halos that light the ground round them.
- Small motes float in the light.
- Foliage in shadow is cooler and duller; where light reaches it, its top edges catch the light.

**Foliage:**
- Ground cover of clover-like leafy clumps, scattered and overlapping.
- Ferns.
- Short, rounded conifers.
- Bare earth (pinkish-brown) showing through the green in patches.
- Plants in dark and light green, set against each other.

**Where it goes.** Into the strategy for the meadow's light (daylight, rays, the fringe into the dark, halos), its
foliage, and the art lab's rounds:
- a part or two cut from this picture for light and ground cover;
- the meadow screen judged beside it as well as beside the owner's drafts.

All within the rules: no shaders of our own, so the shafts, pools and motes are painted, as the rays and halos are
now. Hard edges for what stands; soft light only on the ground and in the light picture.

## Added: what grows is in the grass, and the player can take it away (18 December 2026, 07:17)

The owner's words:

> "Amazing! I also feel like a cute little creature could look something like this. Let's also consider that like core keeper and terraria the player can impact the world! There is a base of grass with things on it (trees, shrubs, flowers, foliage). The player can remove most of those foliage things/trees! So we need so make it modular and not just have flowers as "part of the grass" but in the grass!"

With them: a picture of a small creature (`owner-art/creature.jpg`), and a pointer to a page listing another game's
decorative plants (bushes, short and tall grasses, meadow kinds) as objects of their own. That page is mechanics to
learn from; nothing is copied from it.

**What it asks.**
- **The ground is grass**: blades, clover leaves, light and shade, bare earth. Nothing in its texture is a flower or
  a coloured fleck.
- **Whatever reads as a plant or a thing standing in the grass is an object on a tile of its own, and the player can
  remove it**: every flower, tuft of tall grass, fern, bush, mushroom, pebble, log, stump, young tree and tree. For
  each it is decided and recorded how it is removed (by hand, or by which tool), what it gives, whether it comes back
  (milestone 15's timers), and that removing it never opens or closes a way the reach tests count on. Milestone 16's
  things (flowers, stems, blossom trees, reeds) follow the same rule.
- **A cute little creature**, after the picture: a small leafy forest creature, a bush-like body of leaves, twig
  antlers, a pale bone-white face with one dark eye hole, stubby brown legs, a soft shadow. A harmless critter of the
  meadow (decision 0074), painted in code by our rules (no black outline: its edge goes dark green and brown where the
  picture's is black), with idle and walk frames. Its name is the owner's to give.
