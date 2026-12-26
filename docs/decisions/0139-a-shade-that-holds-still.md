# 0139: A shade that holds still, and petals on the wind

Status: accepted. Date: 24 December 2026. Amends 0137 (the Blushgrove: the shade under its trees, how one behind the old cherry is seen, its petals) and, there only, 0085 (a tree's shade that stirs).

## Context

The owner, having seen the Blushgrove in the game: "This is so good! Only thing is the shadow that changes under large tree - not a big fan! Next thing is I would maybe like a few more blossom petals in the air!"

Four things changed the shade under the old cherry:

1. Its picture was the meadow trees' dappled one (0085), one of three every two and a half seconds, so that it seemed to stir with the crown. Over a tile or two that is a flicker of sun; over fourteen tiles it was the whole ground changing.
2. A cloud's shadow passed over it, up to six hundredths of the day.
3. The explorer's own small light went with them, and lifted the shade round them wherever they walked.
4. The pieces of the crown before them thinned out in steps of sixteen pixels, and with them what the crown hid.

## Decision

**The shade under a cherry of the Blushgrove never changes while one is there.** It is one flat tone with a ragged edge, as in the approved mock-up (`GroveArt.OldShade`, `YoungShades`; `Canopy`). No cloud passes over the place (`Daylight.InGrove` takes no clock). It fades only as the evening comes.

**The explorer has no light of their own under that sky by day**, and a third of it of an evening (`Scene.UnderGroveSky`): by how much of the ground about them is under it, over most of a second.

**The crown stays whole.** Somebody behind the tree is drawn once more over it, at half strength (`Mover.Seen`), so they are seen through trunk and blossom alike.

**Petals on the wind** (`Scene.Grove.Petals.cs`): the place is squares of 46 pixels, and each has one petal, most of the time in the air. It comes in high, goes with the wind as it sinks, and is gone for a moment; the next comes in elsewhere in the square. When the wind freshens and rings the bells, all of them go faster. Thirty-four come down off the old cherry, one after the other; there were eighteen. Two in five are large, two in five small, the rest a fleck. One that would pass a gate, the house or the rock anywhere on its way is not there at all, so none goes out of sight at a stroke.

All of it is worked out from the clock and the place. Nothing is kept and nothing is random.

## Consequences

`GroveViewTests.TheShadeUnderTheOldCherryHoldsStill` looks at the same grass nine times over twenty seconds, by day and of an evening, with the explorer standing about in it: less than a tenth of it may change, which is what the petals do. The stirring shade and the explorer's light each change 22 hundredths, and fail it.

The meadow's trees still have the stirring shade of 0085, and a cloud still passes over a meadow. Whether those are to hold still too is the owner's to say.
