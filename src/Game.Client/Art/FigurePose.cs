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

    /// <summary>The same on rock right before them, nearer than an arm is long (decision 0248): down close before the chest, their feet where they are. Toward us and away from us the hand is held nearer to the middle, for rock right beside it.</summary>
    Peck, Peck1, Peck2, Peck3, Peck4,

    /// <summary>A hand held out, to put something down or point a wand; a rod pulled with both.</summary>
    Out, Draw,

    /// <summary>Shooting with a bow (decision 0198): an arrow being laid on it, and drawn; each the five of the sixteen ways that are to a side of theirs, from two before its own to two after it as the clock turns.</summary>
    Nock, Nock1, Nock2, Nock3, Nock4, Aim, Aim1, Aim2, Aim3, Aim4,

    /// <summary>A torch carried; both arms up.</summary>
    Bear, Cheer,

    /// <summary>Sitting; with their eyes shut for a moment; with a mug before them; and drinking from it.</summary>
    Sit, SitShut, SitHold, SitDrink,

    /// <summary>A sword swung round before them, as the clock turns, and back against it (decision 0244): the arm pointing each of the sixteen ways, level about them, and all of them going with it.</summary>
    Cut, Cut1, Cut2, Cut3, Cut4, Cut5, Cut6, Cut7, Cut8, Cut9, Cut10, Cut11, Cut12, Cut13, Cut14, Cut15,
    Back, Back1, Back2, Back3, Back4, Back5, Back6, Back7, Back8, Back9, Back10, Back11, Back12, Back13, Back14, Back15,

    /// <summary>A stroke that went up beyond them has come to rest: held high before their face. And the legs of whoever has stepped into a stroke, one way and the other.</summary>
    Raised, Stepped, SteppedBack,

    /// <summary>A thrust along one of the five of the sixteen ways that are to a side of theirs: drawn back, half out, and as far as an arm goes; five of each.</summary>
    Lunge, Lunge1, Lunge2, Lunge3, Lunge4, Lunge5, Lunge6, Lunge7, Lunge8, Lunge9, Lunge10, Lunge11, Lunge12, Lunge13, Lunge14,

    /// <summary>Both hands over the head and down on the ground, toward their own side or half between it and the next: three ways, four places of each, from lifted to struck.</summary>
    Smash, Smash1, Smash2, Smash3, Smash4, Smash5, Smash6, Smash7, Smash8, Smash9, Smash10, Smash11,

    /// <summary>Their hand at their mouth, eyes shut: what is drunk or eaten (decision 0286); and both hands before them, one going round the other arm: what is bound on, two pictures in turn.</summary>
    Sip, Bind, Bind1,
}
