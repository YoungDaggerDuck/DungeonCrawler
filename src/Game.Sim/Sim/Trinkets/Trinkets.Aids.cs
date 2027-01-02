// What comes of the useful things for iron and steel (decision 0286; Trinkets.cs is the hub, Items.Aids.cs has their lines): a belt whose wearer gets faster the longer they go straight on, boots for the dark, a shield that lets nothing of every fourth blow through, a bell that knows of chests, a flask that
// is filled again where there is fresh water, and silver on a wound. A grapnel is the player's own way of going (Player.Hook.cs); what a spyglass shows is the client's; and where a rod points is asked of the world (Dowsing.cs).

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Trinkets
{
    /// <summary>A runner's belt: how much faster each second straight on makes, and how much at the most; how near to the old way the new one is still straight on (the cosine between them), and how much of it is left after a turn.</summary>
    public const double RaceGains = 0.10, RaceMost = 0.50, RaceTurns = 0.94, RaceKeeps = 0.35;

    /// <summary>How much quicker night boots are in the dark; and every how many blows a kite shield lets nothing through.</summary>
    public const double NightsFaster = 0.35;
    public const int BlocksEvery = 4;

    /// <summary>From how far off the bell knows of a chest, in tiles; and every how many ticks it rings, for one right there and for one as far as that.</summary>
    public const int TollsWithin = 26, TollsSoonest = 40, TollsLatest = 190;

    TrinketAids aids;

    // When the bell may ring again: what it does decides nothing, so it is not saved.
    long tollsAt;

    /// <summary>How many gulps are gone out of their flask, and for how long yet nothing burns or poisons them.</summary>
    public int Gulped => aids.Gulped;
    public double Clean => aids.Clean;

    /// <summary>How much faster they go for a belt and boots.</summary>
    public double Hastens => Racing + (InTheDark ? NightsFaster : 0);

    /// <summary>How much of that a runner's belt has gathered.</summary>
    public double Racing => Math.Min(RaceMost, RaceGains * aids.Straight);

    /// <summary>True for whoever wears night boots where no light falls.</summary>
    public bool InTheDark => s.Player.Bag.Has(Trick.Nights) && !s.Census.Lit(Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));

    void StepAids(double dt)
    {
        Player p = s.Player;
        p.Bag.Gulped = aids.Gulped;
        if (aids.Clean > 0) aids = aids with { Clean = aids.Clean - dt < dt / 2 ? 0 : aids.Clean - dt };
        double fast = Math.Sqrt(p.Body.VX * p.Body.VX + p.Body.VY * p.Body.VY);
        if (!p.Alive || !p.Striding || fast < 1 || !p.Bag.Has(Trick.Races)) aids = aids with { Straight = 0, WayX = 0, WayY = 0 };
        else
        {
            (double x, double y) = (p.Body.VX / fast, p.Body.VY / fast);
            aids = x * aids.WayX + y * aids.WayY >= RaceTurns
                ? aids with { Straight = Math.Min(RaceMost / RaceGains, aids.Straight + dt) }
                : aids with { Straight = aids.Straight * RaceKeeps, WayX = x, WayY = y };
        }
        if (p.Alive && s.TickNo >= tollsAt && p.Bag.CountInSlots(Items.ChestBell) > 0) Tolls(p);
    }

    // The nearest chest nobody has opened: the bell is heard beside them, on the side it lies.
    void Tolls(Player p)
    {
        if (s.Chests.NearestUnopened(Num.FloorToInt(p.Body.X / TS), Num.FloorToInt(p.Body.Y / TS), TollsWithin) is not { } chest)
        {
            tollsAt = s.TickNo + 30;
            return;
        }
        double dx = (chest.X + 0.5) * TS - p.Body.X, dy = (chest.Y + 0.5) * TS - p.Body.Y, far = Math.Sqrt(dx * dx + dy * dy), aside = Math.Min(far, 2.2 * TS);
        tollsAt = s.TickNo + TollsSoonest + (int)((TollsLatest - TollsSoonest) * Math.Min(1, far / (TollsWithin * TS)));
        Tell(TrinketMoment.Tolls, p.Body.X + (far > 1 ? dx / far * aside : 0), p.Body.Y + (far > 1 ? dy / far * aside : 0));
    }

    // One more blow has come to their shield: true for the one that does nothing.
    bool Stops(Player p)
    {
        if (!p.Bag.Has(Trick.Blocks)) return false;
        bool stops = aids.Blows + 1 >= BlocksEvery;
        aids = aids with { Blows = stops ? 0 : aids.Blows + 1 };
        if (!stops) return false;
        p.SafeFor = Math.Max(p.SafeFor, Fighting.PlayerSafeFor);
        Tell(TrinketMoment.ShieldStops, p.Body.X, p.Body.Y);
        return true;
    }

    /// <summary>A gulp is taken out of a flask that holds so many: false if it is empty.</summary>
    internal bool Gulps(int holds)
    {
        if (aids.Gulped >= holds) return false;
        aids = aids with { Gulped = aids.Gulped + 1 };
        return true;
    }

    /// <summary>The flask is held to a tile: true if there is fresh water there and it was not full. (The sea is salt, and nobody drinks out of a hot spring.)</summary>
    internal bool Fills(int tx, int ty)
    {
        if (aids.Gulped == 0) return false;
        bool water = s.World.GetTile(TileLayer.Wall, tx, ty) == Tiles.SpringWall
            || !s.World.IsWall(tx, ty) && s.World.GetTile(TileLayer.Floor, tx, ty) == Tiles.None && Fishes.WaterOf(s.World.GetTile(TileLayer.Ground, tx, ty)) is not (FishWater.None or FishWater.Sea);
        if (!water) return false;
        aids = aids with { Gulped = 0 };
        Tell(TrinketMoment.Fills, (tx + 0.5) * TS, (ty + 0.5) * TS);
        return true;
    }

    /// <summary>Silver is on their wounds: for so long nothing burns or poisons them.</summary>
    internal void Cleans(double seconds) => aids = aids with { Clean = Math.Max(aids.Clean, seconds) };

    ulong MixedAids(ulong h)
    {
        if (aids == default) return h;
        foreach (double v in (ReadOnlySpan<double>)[aids.Straight, aids.WayX, aids.WayY, aids.Clean]) h = Hashing.Mix(h, v);
        return Hashing.Mix(h, ((ulong)(uint)aids.Blows << 32) | (uint)aids.Gulped | 5UL << 60);
    }
}
