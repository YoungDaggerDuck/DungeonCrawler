// Somebody who waits for the player out in the world, where an errand leads, and not at the tavern (Errand.Waits; Errands.cs is the hub; decision 0159): from the evening until the morning they sit there at the water, and say a word to whoever comes. By day they are where they always are.
// Birger does, for the last of his: the fish he lost when he was nineteen comes to the bank once more, and he sees her.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Errands
{
    /// <summary>The errand of the one that got away.</summary>
    public const string GotAway = "got-away";

    /// <summary>From when until when somebody waits out there, in hours of the day; and within how many tiles of them she bites.</summary>
    public const double WaitsFrom = 18, WaitsUntil = 6, BesideThem = 9;

    /// <summary>Who waits, where their feet are in the world's art pixels, and which way there is water from there; nobody most of the time.</summary>
    public (Folk Who, double X, double Y, SpotWay Way)? Waiting { get; private set; }

    /// <summary>Raised as somebody out there says something.</summary>
    public event Action<Folk, string>? Says;

    /// <summary>True for somebody who is out waiting for the player just now, and not at the tavern.</summary>
    public bool IsOut(Folk who)
    {
        if (s.Tavern.Hour is < WaitsFrom and >= WaitsUntil) return false;
        foreach (ErrandState line in lines)
            if (line is { Taken: true, Now.Waits: true } && line.Taker == who) return true;
        return false;
    }

    // Three times a second: whether anybody waits, and where.
    void Wait()
    {
        foreach (ErrandState line in lines)
        {
            if (line is not { Taken: true, Now.Waits: true } || line.Places.Length == 0 || !IsOut(line.Taker)) continue;
            (int X, int Y, int Wide, int High) at = line.Places[0].At;
            if (at.Wide == 0 || !Rings.Within(s.Player.Body, at.X, at.Y, at.Wide, at.High, Rings.Ready)) continue;
            if (Waiting is { } now && now.Who == line.Taker) return;
            Waiting = Seat(line.Taker, at);
            return;
        }
        Waiting = null;
    }

    // The bank of a water in a place where somebody can sit and look at it: the south one if there is one, with the most water before it.
    (Folk, double, double, SpotWay)? Seat(Folk who, (int X, int Y, int Wide, int High) at)
    {
        (Folk, double, double, SpotWay)? best = null;
        int most = 0;
        for (int y = at.Y; y < at.Y + at.High; y++)
            for (int x = at.X; x < at.X + at.Wide; x++)
            {
                if (s.World.ChunkAt(x, y) == null || Body.Blocked(s.World, x, y) || s.World.GetTile(TileLayer.Object, x, y) != Tiles.None) continue;
                foreach ((int dx, int dy, SpotWay way, int better) in (ReadOnlySpan<(int, int, SpotWay, int)>)[(0, -1, SpotWay.North, 0), (1, 0, SpotWay.East, 3), (-1, 0, SpotWay.West, 3), (0, 1, SpotWay.South, 2)])
                {
                    int much = better;
                    for (int j = 1; j <= 4; j++)
                        for (int i = -2; i <= 2; i++) much += s.Angling.WaterAt((x + dx * j + dy * i + 0.5) * TS, (y + dy * j + dx * i + 0.5) * TS) != FishWater.None ? 1 : 0;
                    if (s.Angling.WaterAt((x + dx + 0.5) * TS, (y + dy + 0.5) * TS) == FishWater.None || much <= most) continue;
                    (most, best) = (much, (who, (x + 0.5) * TS, (y + 1) * TS - 3, way));
                }
            }
        return best;
    }

    // Whether the player stands by whoever waits.
    bool Beside() => Waiting is { } w && Math.Abs(w.X - s.Player.Body.X) < BesideThem * TS && Math.Abs(w.Y - s.Player.Body.Y) < BesideThem * TS;

    /// <summary>True for a line with the one that got away on it, with him beside: she lies at the bank for a while, and then she is let go.</summary>
    public bool Again(AnglingState line) => line.Fish is { Name: "black-moon" } && this["birger"] is { Taken: true, Now.Name: GotAway } birger && !Ready(birger) && Beside();

    // What he says to her, and when, in seconds from when she lies there.
    static readonly (double At, string Says)[] again = [(0.7, "…Hello."), (2.6, "You have not changed at all. I have."), (5.4, "I told everybody how long you were. I never said how beautiful."), (8.4, "Put her back now. Gently. Both hands.")];

    /// <summary>One tick of her at the bank.</summary>
    internal void Looks(double before, double now)
    {
        foreach ((double at, string says) in again)
            if (before < at && now >= at) Says?.Invoke(Folk.Birger, says);
    }

    /// <summary>She is in the water again. He has what he came for, and gives the player his rod: there is nobody to be told of it, who was not there.</summary>
    internal void MetAgain()
    {
        ErrandState birger = this["birger"];
        Did(GotAway);
        if (HandOver(birger) is not { } done) return;
        Says?.Invoke(Folk.Birger, "*Take my rod. The real one. I will just sit here a little.");
        foreach ((string item, int count) in done.Gives)
            for (int k = 0; k < count; k++) s.Giving.Give(Items.Named(item)!.Id, Waiting?.X ?? s.Player.Body.X, (Waiting?.Y ?? s.Player.Body.Y) - 14);
        if (done.Coins > 0 && s.Player.Bag.Add(Items.Coin, done.Coins) is > 0 and var over) s.Drops.Burst(Items.Coin, over, s.Player.Body.X, s.Player.Body.Y);
    }

    /// <summary>The player speaks to whoever waits.</summary>
    internal bool Speak()
    {
        if (Waiting is not { } w) return false;
        ErrandState? line = Array.Find(lines, l => l is { Taken: true, Now.Waits: true } && l.Taker == w.Who);
        if (line?.Now is not { } now) return false;
        Says?.Invoke(w.Who, now.Waited[(int)(s.TickNo / 60 % now.Waited.Length)]);
        return true;
    }
}
