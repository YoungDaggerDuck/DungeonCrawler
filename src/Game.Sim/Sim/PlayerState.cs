// The player's whole state that decides what happens next (Player.Keep, Player.Resume): what a save holds
// of them. What is worked out afresh each tick from the intents (the tile aimed at, whether they walk) and
// where they were a tick ago are not in it. Where they wake is the session's to say (GameSession's start).

using Game.Content;

namespace Game.Sim;

public readonly record struct PlayerState
{
    public double X { get; init; }
    public double Y { get; init; }
    public double VX { get; init; }
    public double VY { get; init; }
    public Heading Heading { get; init; }
    public double Health { get; init; }
    public double SafeFor { get; init; }
    public double FlashFor { get; init; }

    /// <summary>The slot of the hotbar held.</summary>
    public int Slot { get; init; }

    /// <summary>Seconds until the next use, and since the last.</summary>
    public double Wait { get; init; }
    public double SinceUse { get; init; }

    /// <summary>Seconds lain dead (0 while alive), and how many times they have died.</summary>
    public double DeadFor { get; init; }
    public int Deaths { get; init; }

    /// <summary>What is in each slot of the bag, by slot; the first ten are the hotbar.</summary>
    public ItemStack[] Slots { get; init; }

    /// <summary>
    /// What a save had the player hold and no slot could take as it is read now (something worn where it is not
    /// worn any more, with the bag full): laid at the player's feet as the world opens (<c>SavedGame.Open</c>,
    /// once the drops kept are back). Never saved: a save holds every stack in its slot.
    /// </summary>
    public ItemStack[]? Loose { get; init; }

    /// <summary>A stack lifted out of the bag and not yet put down, and the slot it came from (−1 for none).</summary>
    public ItemStack Lifted { get; init; }
    public int LiftedFrom { get; init; }

    /// <summary>A blow begun and not yet landed.</summary>
    public Swing? Swing { get; init; }

    /// <summary>Glow, from 0 to its most (Content's GlowStore).</summary>
    public double Glow { get; init; }

    /// <summary>Experience in each skill, by the order of Content's Skills; and art pixels walked since walking last gave some.</summary>
    public int[] Experience { get; init; }
    public double Walked { get; init; }

    /// <summary>The tick the hold of use began, or nothing while use is let go: a held use strikes nothing whose time began since (decision 0066).</summary>
    public long? HeldSince { get; init; }

    /// <summary>True if that hold, or the last one if there is none, began on a floor laid (decision 0109).</summary>
    public bool HeldFloor { get; init; }

    /// <summary>How many strokes of a row they have struck with a sword, and with which: the next follows if it comes soon (decision 0244).</summary>
    public int InRow { get; init; }
    public ushort RowOf { get; init; }

    /// <summary>For how long they have been drawing a bow that is drawn as long as the button is held, in seconds (decision 0247); 0 while they draw none.</summary>
    public double DrawnFor { get; init; }

    /// <summary>True if the last of what was in the hand as that hold began is used up: the rest of it does nothing (decision 0159).</summary>
    public bool HeldSpent { get; init; }

    /// <summary>How many hearts they have been given for good beside those they began with, and for how long the set they wear has been mending them (decision 0138).</summary>
    public int Hearts { get; init; }
    public double Mending { get; init; }

    /// <summary>How much of a heart the rings they wear have gathered, from 0 to 1; and the place their compass points to, if they have said it is home (decision 0205).</summary>
    public double RingMending { get; init; }
    public (double X, double Y)? Home { get; init; }

    /// <summary>For how much longer they are well fed (decision 0145).</summary>
    public double Fed { get; init; }

    /// <summary>For how much longer they walk a third faster (decision 0146).</summary>
    public double Quick { get; init; }

    /// <summary>What the last good meal does for them, and for how much longer (decision 0157).</summary>
    public MealKind Meal { get; init; }
    public double MealFor { get; init; }

    /// <summary>For how many seconds each draught works yet, by its kind (Draught); null for none. And where they last stood on dry ground, while water bears them.</summary>
    public double[]? Draughts { get; init; }

    /// <summary>For how many seconds each thing that ails them does so yet, by its kind (Ailment); null for nothing.</summary>
    public double[]? Ailing { get; init; }

    /// <summary>For how long they have stood where they are (decision 0266).</summary>
    public double StillFor { get; init; }

    /// <summary>For how long they have walked without a stop (Player.Far.cs).</summary>
    public double RunFor { get; init; }

    public (double X, double Y)? LastDry { get; init; }

    /// <summary>How long it is yet until what mends by itself does so after a blow (decision 0158).</summary>
    public double Sore { get; init; }

    /// <summary>For how long they have been ravens (nothing while they are not), from where to where, and how long until they can be again (decision 0149).</summary>
    public double? RavensSince { get; init; }
    public (double X, double Y) RavensFrom { get; init; }
    public (double X, double Y) RavensTo { get; init; }
    public double RavensRest { get; init; }

    /// <summary>How they are on their way, if it is not by their own feet, and how long until they may throw the hook again (decision 0211).</summary>
    public Going Going { get; init; }

    /// <summary>The second line of a grapnel, while it is in the air (decision 0286).</summary>
    public Going Second { get; init; }
    public double GoingRest { get; init; }

    /// <summary>The number of the creature that has them inside it (decision 0114), or 0.</summary>
    public int SwallowedBy { get; init; }
}
