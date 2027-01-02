// What is used from the hand of all that the lands' chests hold (Trinkets.cs is the hub; decision 0211): a bell that brings whoever stands still beside it home, and a firefly in a jar, let out once, that leads to a chest nobody has opened. Once a press each. (The
// hook is thrown from the hand too, but what comes of it is a way of going: Player.Hook.cs.)

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Trinkets
{
    /// <summary>For how long the bell rings until it has brought them home, in seconds; and how far they may stir meanwhile, in art pixels.</summary>
    public const double RingsUntil = 3, Stirs = 3;

    /// <summary>
    /// How fast the firefly goes, in tiles a second; how far ahead of whoever follows it waits, and how near the end of its way it is taken to be there, in tiles; how long it stays out at the most, over what it has found, and when there is nothing, in seconds; and how
    /// far off a chest may be, in tiles.
    /// </summary>
    public const double FliesAt = 6.2, WaitsAhead = 6.5, ThereWithin = 0.6, OutAtMost = 90, StaysThere = 5, OutForNothing = 3;
    public const int LeadsWithin = 200;

    (double X, double Y) rungAt;

    /// <summary>For how long the bell has been ringing; −1 while it does not.</summary>
    public double RingsFor { get; private set; } = -1;

    /// <summary>The firefly, while it leads somebody.</summary>
    public Firefly? Fly { get; private set; }

    /// <summary>One of them is used, pointed at a place. It says whether anything came of it.</summary>
    internal bool Use(Trick trick, double aimX, double aimY) => trick switch
    {
        Trick.Hauls => s.Player.ThrowsHook(aimX, aimY),
        Trick.Homeward => Rings(),
        Trick.Leads => LetsOut(),
        Trick.Jar => UsesJar(),
        _ => false,
    };

    void StepHand(double dt)
    {
        Player player = s.Player;
        if (RingsFor >= 0)
        {
            double dx = player.Body.X - rungAt.X, dy = player.Body.Y - rungAt.Y;
            if (!player.Alive || player.SwallowedBy != 0 || player.FlashFor > 0 || dx * dx + dy * dy > Stirs * Stirs)
            {
                RingsFor = -1;
                Tell(TrinketMoment.Breaks, player.Body.X, player.Body.Y);
            }
            else if ((RingsFor += dt) >= RingsUntil - dt / 2) GoesHome(player);
        }
        if (Fly is { } fly) Flies(fly, player, dt);
    }

    bool Rings()
    {
        if (RingsFor >= 0) return false;
        (RingsFor, rungAt) = (0, (s.Player.Body.X, s.Player.Body.Y));
        Tell(TrinketMoment.Rings, s.Player.Body.X, s.Player.Body.Y);
        return true;
    }

    // Into the bed they last slept in, where they are seen to lie as the light comes back; or where they began.
    void GoesHome(Player player)
    {
        RingsFor = -1;
        (double x, double y) = s.Rest.WakesInBed() ?? player.Wake;
        s.Generation.EnsureAt(x, y);
        player.StandAt(x, y);
        Fly = null;
        Tell(TrinketMoment.Home, x, y);
    }

    bool LetsOut()
    {
        if (Fly != null) return false;
        Player player = s.Player;
        (int, int)? chest = s.Chests.NearestUnopened(Num.FloorToInt(player.Body.X / TS), Num.FloorToInt(player.Body.Y / TS), LeadsWithin);
        Fly = new Firefly(player.Body.X, player.Body.Y - 4, 0, chest != null, chest?.Item1 ?? 0, chest?.Item2 ?? 0, false);
        player.Bag.Take(player.Slot, 1);
        Tell(TrinketMoment.LetOut, player.Body.X, player.Body.Y);
        if (chest == null) s.Note(new Note(NoteKind.Told, "The firefly finds nothing near here"));
        return true;
    }

    void Flies(in Firefly fly, Player player, double dt)
    {
        double out_ = fly.For + dt, px = player.Body.X - fly.X, py = player.Body.Y - fly.Y, behind = Math.Sqrt(px * px + py * py);
        // It is done: there was nothing, or it has been long enough, or whoever it leads has opened what it led to, or is gone.
        bool opened = fly.Leads && s.Chests.WasOpened(fly.TileX, fly.TileY);
        if (!player.Alive || opened || out_ >= OutAtMost || (!fly.Leads && out_ >= OutForNothing) || behind > 40 * TS)
        {
            Fly = null;
            Tell(TrinketMoment.Leaves, fly.X, fly.Y);
            return;
        }
        double toX = (fly.TileX + 1) * TS - fly.X, toY = (fly.TileY + 0.5) * TS - fly.Y, left = Math.Sqrt(toX * toX + toY * toY);
        if (!fly.Leads || (left <= ThereWithin * TS))
        {
            if (fly.Leads && !fly.There) Tell(TrinketMoment.Finds, fly.X, fly.Y);
            Fly = fly with { For = out_, There = fly.Leads };
            return;
        }
        // It waits for whoever follows, rather than leave them behind.
        double step = behind > WaitsAhead * TS ? 0 : Math.Min(left, FliesAt * TS * dt * Math.Clamp(out_ / 0.6, 0.2, 1));
        Fly = fly with { X = fly.X + toX / left * step, Y = fly.Y + toY / left * step, For = out_ };
    }
}
