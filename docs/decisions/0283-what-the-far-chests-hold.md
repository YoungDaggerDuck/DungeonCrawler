# 0283: What the chests of the far lands hold, and no others

- **Status:** accepted; the numbers are first numbers, the owner's to judge by feel
- **Date:** 2 January 2027
- **Adds to:** 0212, 0236, 0271, 0272 and 0282

## Context

The owner, 1 January 2027, 22:25: "I would like there to be MANY MANY MANY more components, full items, sets, armors ... native to each land"; 2 January, 00:55: "I think you existing list is an AMAZING - starting point by the way!", "Some items are good and rare, some are fun alternatives to the classic with slightly
different effects!"; 00:16: "Having this many items each place and across may also require additional loot in some of the chests". Until now a far land's chests gave what those round home give. Of the things on the sheets 369 to 375 twenty lie in chests, and want nothing that is not in the game yet: no creature, no
station, no new slot.

## Decision

- **Twenty things, each in its own land's chests and nowhere else** (`Items.FarFinds.cs`, `Hoards.cs`): they come first, one to a chest, until all of a land's are had; then the chest gives what any other does.
  - Whitefell: a snow sling (shoots the snowballs in the bag), ice skates, a frost mirror, warm mittens. Reedmere: a club of bog oak, lily sandals. The Underglow: a lash of light, a spore satchel, a bulb pendant. The isle of fire: a hand cannon, pumice soles, a smith's apron. The isle of ruins: a discus, a
    messenger's sandals, a sun stone. The palm isle: twin boomerangs, a feather anklet. The quiet isles: granny's needles, a horseshoe, an hourglass.
- **What one does is a line wherever it can be**: a number (`SwingsFaster`, `Lucks`, `GlowSooner`), a shot's or a blow's own line, or a trick. New words for lines: `BlowStroke.Lash`, `BlowKind.Binds`, `ShotKind.BothWays`. The tricks are asked where it matters and nowhere else: `Player.Far.cs` how fast one goes and how
  well one does, `Trinkets.Far.cs` what hangs behind one and what goes back, `Crafting.Takes` what a making takes, `Fires`, `Body.Crosses`.
- **A smith's apron draws no chance**: of what needs four bars it takes three, of eight six. So the crafting window shows what will be taken, and the preview and the making agree.
- **Water with a pad on it is a layer of its own** (`Layers.Padded`): it stops everybody as water does, but whoever pads bear.
- **The lash is laid down afresh each frame** (`Scene.FarFinds.cs`), a pixel at a time along whichever way is the longer, as the gleaner's thread is: no picture of it exists.

## Consequences

- The first chest of a far land is worth the way there, and the second too.
- Left out of the sheets' chests until the owner has said yes to what they need: the moth brooch (falling asleep), the lamb, the cub, the parrot, the mite, the frog and the coal mite (pets), the small drum (friends).
- The feather anklet was to let one glide over holes; the strange cape does that. It keeps its wearer from being slowed instead.
- A water whose ground changes under it is looked for afresh (`Scene.OnWaterChanged`): it used to go on being shown where it no longer was. Nothing in the game changes such ground yet; a spell that turns magma to stone will.
- A glowing stoolie that falls goes dim and keeps its shape; its cap had turned into one black patch.
