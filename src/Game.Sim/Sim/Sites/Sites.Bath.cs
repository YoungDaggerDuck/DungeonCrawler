// A bath (Sites.cs is the hub; the owner's choice of 29 December 2026: "A bath gives hearts back"). E beside a hot spring, and the player goes in and sits down in it up to the shoulders; hearts come back one after another, and Glow with them; a key that walks, or E, and they get out
// again where they went in.
//
// And a spring is a kettle as large as a room (30 December 2026). With something in hand that has a savour, the hermit's own (Brews.Savour), E throws one of it in: from where it falls the water takes the colour of it, all of it, and whoever sits in it for a while carries that away with them, for as long as a strong brew does. What does what is
// for them to find out, or to have learnt at his kettle.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>How fast one wades in and out, in art pixels a second; how often a heart comes back, in seconds, and how much Glow with it; and from how far off one can get in.</summary>
    public const double WadesAt = 58, HeartEvery = 0.6, GlowEach = 8, BathReach = 26;

    /// <summary>For how long a spring keeps what is thrown into it, and how long one has to sit in it to carry it away, in seconds; and how far a spring reaches from where that fell, in tiles.</summary>
    public const double SteepsFor = 300, SoaksAfter = 3.5;
    public const int SteepsWithin = 16;

    SiteBath? bath;
    readonly List<SiteSteep> steeps = [];

    /// <summary>What the springs have in them.</summary>
    public IReadOnlyList<SiteSteep> Steeps => steeps;

    /// <summary>What is in the spring a tile is of; None for clear water.</summary>
    public MealKind SteepAt(int x, int y)
    {
        foreach (SiteSteep steep in steeps)
            if (Math.Abs(steep.X - x) <= SteepsWithin && Math.Abs(steep.Y - y) <= SteepsWithin) return steep.What;
        return MealKind.None;
    }

    // E at a spring: something with a savour goes in first, if the water is not of that colour already; else whoever it is.
    bool UsesSpring(int x, int y)
    {
        ushort held = s.Player.Held.Item;
        MealKind savour = held == Items.None ? MealKind.None : Brews.Savour(held);
        if (savour == MealKind.None || savour == SteepAt(x, y) || !Sits(x, y)) return StepIn(x, y);
        s.Player.Bag.Take(s.Player.Slot, 1);
        for (int k = steeps.Count - 1; k >= 0; k--)
            if (Math.Abs(steeps[k].X - x) <= SteepsWithin && Math.Abs(steeps[k].Y - y) <= SteepsWithin) steeps.RemoveAt(k);
        steeps.Add(new SiteSteep(x, y, savour, SteepsFor));
        s.Sounds.At(Cues.KettlePlop, (x + 0.5) * TS, (y + 0.5) * TS);
        Tell(SiteMoment.Steeps, (x + 0.5) * TS, (y + 0.5) * TS, held);
        return true;
    }

    void StepSteeps(double dt)
    {
        for (int k = steeps.Count - 1; k >= 0; k--)
        {
            steeps[k] = steeps[k] with { Left = steeps[k].Left - dt };
            if (steeps[k].Left <= 0) steeps.RemoveAt(k);
        }
    }

    /// <summary>The bath the player is in, or on the way into or out of; nothing for most of the time.</summary>
    public SiteBath? Bath => bath;

    public bool Bathes => bath != null;

    // The water nearest to where the player stands: a hot spring's alone, for the lagoon is nobody's bath.
    void OffersBath(ref Wild.Search look)
    {
        double feetX = s.Player.Body.X, feetY = s.Player.Body.Y + s.Player.Body.HalfH, least = BathReach * BathReach;
        int px = Num.FloorToInt(feetX / TS), py = Num.FloorToInt(feetY / TS);
        (int X, int Y)? best = null;
        for (int y = py - 2; y <= py + 2; y++)
            for (int x = px - 2; x <= px + 2; x++)
            {
                if (!Sits(x, y)) continue;
                double dx = (x + 0.5) * TS - feetX, dy = (y + 0.5) * TS - feetY, far = dx * dx + dy * dy;
                if (far >= least) continue;
                (least, best) = (far, (x, y));
            }
        if (best is { } at) look.Offer(WildThing.Site, Wild.Pack(at.X, at.Y), (at.X + 0.5) * TS, (at.Y + 0.75) * TS, 20, 18, BathReach + 8);
    }

    // Water one can sit in: nothing in it, and more of it on two sides at the least.
    bool Sits(int x, int y)
    {
        bool Water(int tx, int ty) => s.World.GetTile(TileLayer.Ground, tx, ty) == Tiles.HotSpring && !s.World.IsWall(tx, ty) && s.World.GetTile(TileLayer.Object, tx, ty) == Tiles.None && s.World.GetTile(TileLayer.Floor, tx, ty) == Tiles.None;
        return Water(x, y) && (Water(x - 1, y) ? 1 : 0) + (Water(x + 1, y) ? 1 : 0) + (Water(x, y - 1) ? 1 : 0) + (Water(x, y + 1) ? 1 : 0) >= 2;
    }

    bool StepIn(int x, int y)
    {
        if (!Sits(x, y)) return false;
        // A step further out than the edge where there is one, away from where they stand.
        double feetX = s.Player.Body.X, feetY = s.Player.Body.Y + s.Player.Body.HalfH;
        int dx = Math.Sign(x - Num.FloorToInt(feetX / TS)), dy = Math.Sign(y - Num.FloorToInt(feetY / TS));
        if ((dx != 0 || dy != 0) && Sits(x + dx, y + dy)) (x, y) = (x + dx, y + dy);
        bath = new SiteBath((x + 0.5) * TS, (y + 0.7) * TS - s.Player.Body.HalfH, s.Player.Body.X, s.Player.Body.Y, 0, -1);
        s.Sounds.At(Cues.StepsInWater, s.Player.Body.X, s.Player.Body.Y);
        Tell(SiteMoment.StepsIn, (x + 0.5) * TS, (y + 0.5) * TS);
        return true;
    }

    void StepBath(in PlayerInput input, double dt)
    {
        if (bath is not { } b) return;
        Player player = s.Player;
        if (!player.Alive)
        {
            bath = null;
            return;
        }
        double dx = b.X - b.FromX, dy = b.Y - b.FromY, takes = Math.Max(dt, Math.Sqrt(dx * dx + dy * dy) / WadesAt);
        if (b.OutFor >= 0)
        {
            double u = Math.Min(1, (b.OutFor + dt) / takes);
            player.Lead(b.X - dx * u, b.Y - dy * u);
            bath = u < 1 ? b with { OutFor = b.OutFor + dt } : null;
            return;
        }
        double now = b.For + dt, v = Math.Min(1, now / takes);
        player.Lead(b.FromX + dx * v, b.FromY + dy * v);
        bath = b with { For = now };
        if (v < 1) return;
        player.LookTo(0, 1);
        if ((input.InteractPressed || Math.Abs(input.MoveX) + Math.Abs(input.MoveY) > 0.3) && now > takes + 0.35)
        {
            bath = b with { For = now, OutFor = 0 };
            s.Sounds.At(Cues.StepsInWater, player.Body.X, player.Body.Y);
            Tell(SiteMoment.StepsOut, b.X, b.Y);
            return;
        }
        // What is in the water goes over into whoever has sat in it for a while.
        if (now - takes >= SoaksAfter && b.For - takes < SoaksAfter && SteepAt(Num.FloorToInt(b.X / TS), Num.FloorToInt((b.Y + player.Body.HalfH) / TS)) is not MealKind.None and var what)
        {
            player.Drinks(what, Brews.LastsLong);
            s.Sounds.At(Cues.BathSoaks, player.Body.X, player.Body.Y);
            s.Note(new Note(NoteKind.Told, Soaked(what)));
            Tell(SiteMoment.Soaks, b.X, b.Y, (int)what);
        }
        if (Math.Floor((now - takes) / HeartEvery) <= Math.Floor(Math.Max(0, b.For - takes) / HeartEvery)) return;
        player.Glow = Math.Min(GlowStore.Most, player.Glow + GlowEach);
        if (player.Health >= player.MaxHealth) return;
        player.Mend(Player.PerHeart);
        s.Sounds.At(Cues.HeartFills, player.Body.X, player.Body.Y);
        Tell(SiteMoment.Mends, b.X, b.Y - 12);
    }

    static string Soaked(MealKind what) => what switch
    {
        MealKind.Mends => "It goes right through you. You will mend for a while",
        MealKind.Sight => "Your skin shines. You will see further for a while",
        MealKind.Glow => "It smells of flowers. Your Glow will come back faster",
        MealKind.Stout => "You feel like a tree. Things will hurt less",
        MealKind.Digs => "Heavy hands. You will dig harder for a while",
        MealKind.Blows => "It burns, and it is wonderful. You will hit harder",
        MealKind.Strides => "Your feet tingle. You will be quicker for a while",
        MealKind.Luck => "It is like bathing in gold. You feel lucky",
        _ => "",
    };
}
