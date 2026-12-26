// Where one can hide in the hall of the Sleepy Mole when the Stranger gets up (decision 0149; the owner: "Barkeeper hides behind bar - panic across the room!"): behind the bar, under the two long tables, in the corners, in the doorways. Each holds one. In pixels from the hollow's north-west corner,
// as AmberhollowPlan's places are.

namespace Game.Content;

public static class TavernHides
{
    public static readonly IReadOnlyList<TavernHide> All =
    [
        // Behind the bar.
        new(TavernHideKind.Behind, 393, 125, 125, SpotWay.South, 24, 7), new(TavernHideKind.Behind, 419, 125, 125, SpotWay.South, 26, 7), new(TavernHideKind.Behind, 366, 125, 125, SpotWay.South, 22, 7), new(TavernHideKind.Behind, 445, 125, 125, SpotWay.South, 27, 7),
        // Under the long table by the bar, in the dark between it and its bench, and under the great one.
        new(TavernHideKind.Under, 409, 203, 206.5, SpotWay.South, 24, 13), new(TavernHideKind.Under, 428, 203, 206.5, SpotWay.South, 24, 12), new(TavernHideKind.Under, 446, 203, 206.5, SpotWay.South, 29, 13),
        new(TavernHideKind.Under, 431, 275, 288.5, SpotWay.South, 25, 19), new(TavernHideKind.Under, 455, 276, 288.5, SpotWay.South, 28, 19),
        // By the mole, who sleeps on; the corner by the cards; behind the piano; the corner by the barrel.
        new(TavernHideKind.Corner, 648, 180, 180, SpotWay.West, 40, 11), new(TavernHideKind.Corner, 632, 190, 190, SpotWay.West, 39, 11), new(TavernHideKind.Corner, 650, 250, 250, SpotWay.West, 40, 15), new(TavernHideKind.Corner, 634, 256, 256, SpotWay.West, 39, 15),
        new(TavernHideKind.Corner, 600, 316, 316, SpotWay.North, 37, 19), new(TavernHideKind.Corner, 632, 316, 316, SpotWay.North, 39, 19), new(TavernHideKind.Corner, 568, 316, 316, SpotWay.North, 35, 19), new(TavernHideKind.Corner, 616, 316, 316, SpotWay.North, 38, 19),
        new(TavernHideKind.Corner, 344, 170, 170, SpotWay.East, 21, 10), new(TavernHideKind.Corner, 344, 186, 186, SpotWay.East, 21, 11), new(TavernHideKind.Corner, 360, 168, 168, SpotWay.South, 22, 10),
        // The doorways: to the kitchen, to the stairs, to the yard.
        new(TavernHideKind.Corner, 322, 170, 170, SpotWay.East, 20, 10), new(TavernHideKind.Corner, 322, 234, 234, SpotWay.East, 20, 14), new(TavernHideKind.Corner, 666, 172, 172, SpotWay.West, 41, 10), new(TavernHideKind.Corner, 666, 188, 188, SpotWay.West, 41, 11),
        new(TavernHideKind.Corner, 504, 326, 326, SpotWay.North, 31, 20), new(TavernHideKind.Corner, 536, 326, 326, SpotWay.North, 33, 20), new(TavernHideKind.Corner, 520, 344, 344, SpotWay.North, 32, 21),
    ];
}
