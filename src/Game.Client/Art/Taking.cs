// How something that is used up is taken (decision 0286): which of the explorer's poses is seen for it, and which small picture is in their hand (SipArt.cs).

namespace Game.Art;

/// <summary>What the hand does with it: to the mouth and tipped, to the mouth and bitten, or wound round an arm.</summary>
public enum Taking
{
    None, Drinks, Eats, Binds,
}
