// Whoever walks with the player (decision 0148): a being on the player's side, one at a time, with a line of Content/Friends.cs. Company.cs steps them. Saved (Saves/FriendJson.cs) and hashed (Company.Mixed): a new field goes into both.

using Engine;
using Game.Content;

namespace Game.Sim;

public sealed class Friend : Being
{
    public required FriendKind Kind { get; init; }

    /// <summary>What decides all that chance decides of them: their own, so that nobody's luck elsewhere turns on it.</summary>
    public required Mulberry32 Chance { get; init; }

    /// <summary>Until when they are paid, in hours since the first midnight (Tavern.Hours); and whether they have said that it is soon.</summary>
    public double Until { get; set; }
    public bool Warned { get; set; }

    public FriendAct Act { get; set; }
    public double For { get; set; }

    /// <summary>How long until they can strike again; which creature they are after, by its number (0 none); and how long since there was any.</summary>
    public double Rest { get; set; }
    public int After { get; set; }
    public double Calm { get; set; }

    /// <summary>The way of the blow under way, whether it has landed, and which of Villads' spells it is.</summary>
    public double WayX { get; set; }
    public double WayY { get; set; }
    public bool Landed { get; set; }
    public int Spell { get; set; }

    /// <summary>How far they have walked, for their steps; and for how long they have pushed and got nowhere.</summary>
    public double Walked { get; set; }
    public double Stuck { get; set; }

    /// <summary>Where the player has gone since they were last beside them, in art pixels, the oldest first; and, for the way home, where they have gone themselves.</summary>
    public List<(int X, int Y)> Trail { get; } = [];
    public List<(int X, int Y)> Back { get; } = [];

    /// <summary>When they next say something of themselves on the way, and when they may next call something out in a fight, in seconds of the clock.</summary>
    public double NextWords { get; set; }
    public double NextCall { get; set; }

    /// <summary>Which of their stories were told on the way, a bit each.</summary>
    public uint Told { get; set; }

    public override BodySounds Voice => BodySounds.Of("friend");

    /// <summary>They look some way, whichever of the four it is nearest to.</summary>
    internal void LookTo(double dx, double dy)
    {
        if (dx == 0 && dy == 0) return;
        Heading = Math.Abs(dx) > Math.Abs(dy) ? dx > 0 ? Heading.East : Heading.West : dy > 0 ? Heading.South : Heading.North;
    }

    internal void BeginTick(double dt)
    {
        (PreviousX, PreviousY) = (Body.X, Body.Y);
        StepHits(dt);
    }

    /// <summary>Where they were a tick ago, for the first picture of them after a save.</summary>
    internal void Begun(double x, double y) => (PreviousX, PreviousY) = (x, y);

    /// <summary>Stands them somewhere at once.</summary>
    internal void StandAt(double x, double y)
    {
        (Body.X, Body.Y, Body.VX, Body.VY) = (x, y, 0, 0);
        (PreviousX, PreviousY) = (x, y);
    }
}
