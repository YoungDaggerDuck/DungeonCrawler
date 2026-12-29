// What the player is seen doing (decision 0144): the pictures there are of their body and head, from each side, in the order tools/mockups/explorer.py poses them (FigureDrawings.g.cs holds them, FigureParts.cs lays them together).

namespace Game.Art;

public enum FigurePose
{
    /// <summary>Standing; and with their eyes shut for a moment.</summary>
    Stand, Shut,

    /// <summary>Walking: eight to two steps. One foot comes down at the first, the other at the fifth.</summary>
    Walk, Walk1, Walk2, Walk3, Walk4, Walk5, Walk6, Walk7,

    /// <summary>Striking with what is in their hand: nine places of a swing, from drawn back to struck.</summary>
    Blow, Blow1, Blow2, Blow3, Blow4, Blow5, Blow6, Blow7, Blow8,

    /// <summary>A pick swung over the head, toward us or away from us, in one hand: five places, from lifted to struck (decision 0193).</summary>
    Chop, Chop1, Chop2, Chop3, Chop4,

    /// <summary>A pick used on rock close beside them (decision 0201): from over the shoulder until its tip meets the side of the block, and a little deeper as it bites. Toward us and away from us it is a Chop.</summary>
    Dig, Dig1, Dig2, Dig3, Dig4,

    /// <summary>A hand held out, to put something down or point a wand; a rod pulled with both.</summary>
    Out, Draw,

    /// <summary>Shooting with a bow (decision 0198): an arrow being laid on it, and drawn; each the five of the sixteen ways that are to a side of theirs, from two before its own to two after it as the clock turns.</summary>
    Nock, Nock1, Nock2, Nock3, Nock4, Aim, Aim1, Aim2, Aim3, Aim4,

    /// <summary>A torch carried; both arms up.</summary>
    Bear, Cheer,

    /// <summary>Sitting; with their eyes shut for a moment; with a mug before them; and drinking from it.</summary>
    Sit, SitShut, SitHold, SitDrink,
}
