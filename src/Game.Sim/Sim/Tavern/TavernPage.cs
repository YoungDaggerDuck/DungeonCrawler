// Which page of a talk is open (TavernVisit.Page; decision 0145): what there is to choose on each is Tavern.Talk.cs's.

namespace Game.Sim;

public enum TavernPage
{
    /// <summary>All one can say to somebody.</summary>
    Talk,

    /// <summary>What there is to eat and drink.</summary>
    Menu,

    /// <summary>For how many days somebody is hired.</summary>
    Hire,

    /// <summary>What somebody sells and buys.</summary>
    Trade,

    /// <summary>The notes on the board.</summary>
    Board,

    /// <summary>A game of dice, or what to play it for (decision 0150).</summary>
    Dice,
}
