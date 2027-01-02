// Sleeping in a bed of one's own, and where one wakes (decision 0209). E at a bed, and the player lies in it; the light goes, and they get up whole, with all their Glow, by day of an evening and by night of a morning: a sleep brings the world's hours to the next turn of the day. From then on that bed is where they wake if they fall, and where a compass points, for as
// long as it stands: the last one slept in. Nobody lies down who was hurt a moment ago, or while something is after them; and whoever is struck in bed is up at once.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Rest(GameSession session)
{
    const int TS = World.TS;

    /// <summary>From how far off the middle of its foot a bed is lain down in, and how near something may be that is after the player before they do not, in art pixels.</summary>
    public const double Reach = 40, Wakeful = 13 * TS;

    /// <summary>How long somebody lies there before the light goes, and how long until they get up, in seconds.</summary>
    public const double FallsAsleep = 2.4, GetsUp = FallsAsleep + (Tavern.GetsUp - Tavern.FallsAsleep);

    /// <summary>When it is evening, in hours of the day: whoever lies down by day gets up then. (By night they do of a morning: Tavern.WakesAt.)</summary>
    public const double Evening = 19.5;

    readonly GameSession s = session;

    /// <summary>The bed the player lies in, by its west front tile, and for how many seconds they have; less than nothing while they are up.</summary>
    public (int X, int Y) Bed { get; private set; }
    public double SleepsFor { get; private set; } = -1;

    /// <summary>How many seconds of the world's days were slept away in beds of one's own.</summary>
    public double Slept { get; private set; }

    /// <summary>The bed one wakes in after falling, and where one stood beside it: nothing until one has slept in any.</summary>
    public (int X, int Y, double StandX, double StandY)? Wakes { get; private set; }

    /// <summary>True while the player lies in a bed: then they do nothing else.</summary>
    public bool Holds => SleepsFor >= 0;

    /// <summary>Raised as they lie down, as it is morning or evening, and as they get up; with the middle of the bed's foot.</summary>
    public event Action<RestMoment, double, double>? Told;

    static bool IsBed(World world, int x, int y) =>
        world.GetTile(TileLayer.Object, x, y) is var tile && Tiles.IsBed(tile) && Tiles.PartOf(tile, world.GetState(TileLayer.Object, x, y)) == (0, 0);

    (double X, double Y) FootOf(int x, int y) => ((x + Tiles.Of(s.World.GetTile(TileLayer.Object, x, y)).Wide / 2.0) * TS, (y + 1) * TS - 1);

    // The beds about the player.
    internal void Offers(ref Wild.Search look)
    {
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
        for (int y = py - 2; y <= py + 3; y++)
            for (int x = px - 4; x <= px + 3; x++)
            {
                if (!IsBed(s.World, x, y) || look.Pointed && Items.Of(s.Player.Held.Item).Blow == "pick") continue;
                (double fx, double fy) = FootOf(x, y);
                look.Offer(WildThing.Bed, Wild.Pack(x, y), fx, fy, Tiles.Of(s.World.GetTile(TileLayer.Object, x, y)).Wide * TS, 44, Reach);
            }
    }

    /// <summary>The player lies down in the bed on a tile, if nothing keeps them up. It says whether anything came of it.</summary>
    public bool Use(int x, int y)
    {
        if (Holds || !IsBed(s.World, x, y)) return false;
        if (s.Player.Sore > 0 || Hunted())
        {
            s.Note(new Note(NoteKind.Told, "Not with something after you"));
            return true;
        }
        (Bed, SleepsFor) = ((x, y), 0);
        Lays(true);
        s.Chests.Shut();
        (double fx, double fy) = FootOf(x, y);
        s.Sounds.At(Cues.LiesDown, fx, fy);
        Told?.Invoke(RestMoment.LiesDown, fx, fy);
        return true;
    }

    // A bed with somebody in it says so in its tiles: what they lie under is seen to lie over them.
    void Lays(bool somebody)
    {
        if (!IsBed(s.World, Bed.X, Bed.Y)) return;
        ushort bed = s.World.GetTile(TileLayer.Object, Bed.X, Bed.Y);
        for (int east = 0; east < Tiles.Of(bed).Wide; east++) s.World.SetTile(TileLayer.Object, Bed.X + east, Bed.Y, bed, Tiles.PartState(bed, east, 0, somebody ? 1 : 0));
    }

    bool Hunted()
    {
        foreach (Mob mob in s.Mobs.All)
        {
            double dx = mob.Body.X - s.Player.Body.X, dy = mob.Body.Y - s.Player.Body.Y;
            if (mob.Alive && mob.State is MobState.Chase or MobState.Attack && dx * dx + dy * dy < Wakeful * Wakeful) return true;
        }
        return false;
    }

    /// <summary>One tick of a sleep.</summary>
    public void Step(double dt)
    {
        if (!Holds) return;
        if (!s.Player.Alive)
        {
            Lays(false);
            (Bed, SleepsFor) = ((0, 0), -1);
            return;
        }
        double before = SleepsFor;
        SleepsFor += dt;
        if (s.Player.Sore > 0 || !IsBed(s.World, Bed.X, Bed.Y) || SleepsFor >= GetsUp)
        {
            Lays(false);
            (Bed, SleepsFor) = ((0, 0), -1);
            s.Sounds.At(Cues.GetsUp, s.Player.Body.X, s.Player.Body.Y);
            Told?.Invoke(RestMoment.GetsUp, s.Player.Body.X, s.Player.Body.Y);
        }
        else if (before < FallsAsleep && SleepsFor >= FallsAsleep) Sleeps();
    }

    // The night is over at once, or the day.
    void Sleeps()
    {
        double hours = s.Tavern.Hours, day = Math.Floor(hours / 24), hour = hours - day * 24;
        bool night = hour is >= Tavern.DrowsyFrom or < Tavern.DrowsyUntil;
        double until = !night ? day * 24 + Evening : (hour < Tavern.WakesAt ? day : day + 1) * 24 + Tavern.WakesAt;
        Slept += Calendar.PlayedAt(until) - Calendar.PlayedAt(hours);
        s.Player.Mend(s.Player.MaxHealth);
        s.Player.Glow = GlowStore.Most;
        bool first = Wakes is not { } was || (was.X, was.Y) != Bed;
        Wakes = (Bed.X, Bed.Y, s.Player.Body.X, s.Player.Body.Y);
        s.Player.HomeIsHere();
        (double fx, double fy) = FootOf(Bed.X, Bed.Y);
        s.Sounds.At(Cues.Slumbers, fx, fy);
        Told?.Invoke(RestMoment.Morning, fx, fy);
        s.Note(new Note(NoteKind.Told, night ? "It is morning" : "It is evening"));
        if (first) s.Note(new Note(NoteKind.Told, "You wake here from now on"));
        if (s.Player.Bag.Has(Trick.Dreams) && s.Hermit.Secret(Bed.X, Bed.Y) is { } place)
        {
            s.Chart.Tell(place);
            s.Note(new Note(NoteKind.Told, "You dreamt of a place. It is on your map"));
        }
    }

    /// <summary>
    /// Where the player wakes after they fell: in the bed they last slept in, where they are seen to lie as the light comes back, and then get up beside it. Nothing if they never slept in one, or it is not there any more.
    /// </summary>
    internal (double X, double Y)? WakesInBed()
    {
        if (Wakes is not { } w) return null;
        s.Generation.EnsureAt(w.StandX, w.StandY);
        (int tx, int ty) = (Num.FloorToInt(w.StandX / TS), Num.FloorToInt(w.StandY / TS));
        // (A part of the world that cannot be read just now is taken to be as it was left.)
        if (s.World.ChunkAt(w.X, w.Y) == null) return (w.StandX, w.StandY);
        if (!IsBed(s.World, w.X, w.Y))
        {
            Wakes = null;
            s.Note(new Note(NoteKind.Told, "Your bed is gone"));
            return null;
        }
        (double X, double Y)? stands = Open(tx, ty) ? (w.StandX, w.StandY) : Nearest.Tile(tx, ty, 4, Open) is { } at ? ((at.X + 0.5) * TS, (at.Y + 0.5) * TS) : null;
        if (stands == null) return null;
        (Bed, SleepsFor) = ((w.X, w.Y), FallsAsleep + 0.1);
        Lays(true);
        return stands;
    }

    bool Open(int x, int y) => (Collision.At(s.World, x, y) & Layers.Feet) == 0;

    // ---- what is kept ----

    /// <summary>Goes on to a time, in hours since the first day, as if somebody had slept until then (the console's /time).</summary>
    internal void Skips(double until)
    {
        double hours = s.Tavern.Hours;
        if (until > hours) Slept += Calendar.PlayedAt(until) - Calendar.PlayedAt(hours);
    }

    internal void Resume(RestKept kept) => (Bed, SleepsFor, Slept, Wakes) = (kept.Bed, kept.SleepsFor, kept.Slept, kept.Wakes);

    /// <summary>What a save holds of it.</summary>
    public RestKept Keep() => new(Bed, SleepsFor, Slept, Wakes);

    internal ulong Mixed(ulong h)
    {
        h = Hashing.Mix(Hashing.Mix(h, SleepsFor), Slept);
        if (Holds) h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)Bed.X), (ulong)(uint)Bed.Y);
        return Wakes is { } w ? Hashing.Mix(Hashing.Mix(Hashing.Mix(Hashing.Mix(h, (ulong)(uint)w.X), (ulong)(uint)w.Y), w.StandX), w.StandY) : h;
    }
}
