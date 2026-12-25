// The waking stone: the one great fight of the temple (decision 0122; its rules for the owner in docs/work/m18-tiles/temple-fight.md). It is a block of the temple itself, bound with three stones:
// a cuff on each hand and a mask. It is never hurt, it is freed, with a pick: "what is left of it" is what is left of those. And each of its three tricks turns on whole tiles and is answered
// with what the player does all day: step off a tile, set a torch down, dig.
//
//   its hands    one hangs over the player, then falls on one tile and sticks there: mine its cuff (Waking.Hands.cs)
//   its moss     it goes down into the moss and slides wherever moss grows. Moss draws back from a torch: with none over it, it is stranded, and bows (Waking.Moss.cs)
//   its hunger   it drinks every light, and sends the floor's blocks up along lines of the lock. It comes for a fire: be there (Waking.Hunger.cs)
//
// What strikes its stones is in Waking.Bindings.cs. This file is the hub: how it is woken and how it sleeps again, its own acts in order, what keeps the player out of it.
//
// While it sleeps it is tiles (`waking-stone` and its sides) and there is no state. It wakes when somebody stays in the lock while the signs light all round. If they die or go far away
// it is as if it had never woken: the stone is whole again and asleep, but the slabs it broke stay broken. Freed, it goes home and is tiles again (`freed-stone`, whose state says how many times it has
// been freed), until a mask of stone is laid on the altar.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Waking(GameSession session)
{
    /// <summary>
    /// How much a cuff holds: six strikes of a stone pick, three before it is loosened and the hand tears itself free, and three more. How much a piece of the mask holds: five, more than most will land in
    /// one bow. And how many pieces the mask breaks in: one for its hands, two in the moss, two in its dark, each second time harder than the first (decision 0123).
    /// </summary>
    public const double CuffHolds = 340, CuffLoose = 170, PieceHolds = 290;
    public const int Pieces = 5;

    /// <summary>How hard its stones are: a tool as weak as this takes nothing from them. Stone's own.</summary>
    public const int Hardness = 81;

    /// <summary>How near its middle one must be to stand in the lock, in tiles, and how far away one has to go for it to sleep again.</summary>
    public const double Lock = 4.7, Leaves = Rings.Seen + 2;

    /// <summary>How many signs light in a second while somebody is in the lock, and go out while nobody is.</summary>
    public const double Lights = 9, Dims = 16;

    /// <summary>How far round its foot it stops the player: to either side, and behind.</summary>
    public const double HalfWide = 27, Deep = 32;

    readonly GameSession s = session;

    /// <summary>The fight as it stands; nothing while the stone sleeps.</summary>
    public WakingState? State { get; private set; }

    /// <summary>True while it is awake, once every sign has lit.</summary>
    public bool Awake => State is { Act: not StoneAct.Stirs };

    /// <summary>The lock's signs round the stone, from the north-west corner's top going clockwise: their tiles from its own.</summary>
    public static readonly (int X, int Y)[] Ring =
    [
        (-2, -4), (-1, -4), (0, -4), (1, -4), (2, -4), (3, -3), (4, -2), (4, -1), (4, 0), (4, 1), (4, 2), (3, 3),
        (2, 4), (1, 4), (0, 4), (-1, 4), (-2, 4), (-3, 3), (-4, 2), (-4, 1), (-4, 0), (-4, -1), (-4, -2), (-3, -3),
    ];

    /// <summary>One tick, after everybody has moved.</summary>
    public void Step(double dt)
    {
        if (State is not { } st)
        {
            if (s.TickNo % 6 == 0) Look();
            return;
        }
        (st.PreviousX, st.PreviousY, st.PreviousLift) = (st.X, st.Y, st.Lift);
        foreach (StoneHand hand in st.Hands) (hand.PreviousX, hand.PreviousY, hand.PreviousUp) = (hand.X, hand.Y, hand.Up);
        if (!s.Player.Alive || Far(st) > Leaves * World.TS)
        {
            SleepAgain(st);
            return;
        }
        st.For += dt;
        st.Rest = Math.Max(0, st.Rest - dt);
        switch (st.Act)
        {
            case StoneAct.Stirs: Stir(st, dt); break;
            case StoneAct.Rises: if (st.For >= 1.7) Do(st, StoneAct.Fists, 0.7); break;
            case StoneAct.Fists: Fists(st); break;
            case StoneAct.Bows: Bow(st); break;
            case StoneAct.Reels: if (st.For >= 0.8) Reeled(st); break;
            case StoneAct.Dives: Dive(st); break;
            case StoneAct.Slides: Slide(st, dt); break;
            case StoneAct.Heaves: Heave(st); break;
            case StoneAct.Bursts: if (st.For >= 0.55) Do(st, StoneAct.Slides, (Harder(st) ? 0.6 : 1.1) / Pace(st)); break;
            case StoneAct.Strands: if (st.For >= 0.6) Do(st, StoneAct.Bows); break;
            case StoneAct.Stamps: Stamp(st); break;
            case StoneAct.Drinks: Drink(st); break;
            case StoneAct.Hungers: Hunger(st); break;
            case StoneAct.Hops: Hop(st); break;
            case StoneAct.Feeds: Feed(st); break;
            case StoneAct.Frees: Free(st, dt); break;
            case StoneAct.Settles: if (st.For >= 1.1) Sleep(st); break;
        }
        if (State != st) return;
        Hands(st, dt);
        Waves(st, dt);
        Grow(st, dt);
        KeepOut(st);
    }

    /// <summary>How much quicker it is than the first time: a tenth for each time it has been freed, half as quick again at the most.</summary>
    static double Pace(WakingState st) => Math.Min(1.5, 1 + 0.1 * st.Times);

    /// <summary>Whether it is at a trick for the second time, and does it harder: in the moss with two pieces of its mask off, in its dark with four.</summary>
    static bool Harder(WakingState st) => st.Broken is 2 or 4;

    /// <summary>Raised for what is seen and heard of the fight as it happens: where, in art pixels.</summary>
    public event Action<StoneMoment, double, double>? Told;

    // Something is seen and heard at a place.
    void Tell(StoneMoment moment, double x, double y, double loudness = 1)
    {
        s.Sounds.At(moment switch
        {
            StoneMoment.Wakes => Cues.StoneWakes, StoneMoment.Grinds => Cues.StoneGrinds, StoneMoment.Falls or StoneMoment.Lands => Cues.StoneFalls, StoneMoment.Chips => Cues.StoneChips,
            StoneMoment.Breaks => Cues.StoneBreaks, StoneMoment.Dives => Cues.StoneDives, StoneMoment.Bursts => Cues.StoneBursts, StoneMoment.Drinks => Cues.StoneDrinks, StoneMoment.Rises or StoneMoment.Shakes => Cues.BlockRises,
            StoneMoment.Sinks => Cues.BlockSinks, StoneMoment.Frees => Cues.StoneFree, _ => Cues.CofferOpens,
        }, x, y, loudness);
        Told?.Invoke(moment, x, y);
    }

    // Begins an act, with so long until the next thing.
    static void Do(WakingState st, StoneAct act, double rest = 0) => (st.Act, st.For, st.Rest) = (act, 0, rest);

    // How far the player is from where it sleeps, in art pixels.
    double Far(WakingState st) => Distance(s.Player.Body.X, s.Player.Body.Y, (st.HomeX + 0.5) * World.TS, (st.HomeY + 0.5) * World.TS);

    static double Distance(double ax, double ay, double bx, double by) => Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));

    // ---- Waking ----

    // Whether the player has come into the lock of a stone that sleeps.
    void Look()
    {
        if (!s.Player.Alive) return;
        int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS), cx = Num.FloorDiv(px, Chunk.Size), cy = Num.FloorDiv(py, Chunk.Size);
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
            {
                if (s.Census.Count(cx + i, cy + j, Tiles.WakingStone) == 0 || s.World.GetChunk(cx + i, cy + j) is not { } chunk) continue;
                int at = Array.IndexOf(chunk.Tiles(TileLayer.Object), Tiles.WakingStone), x = chunk.TileX + at % Chunk.Size, y = chunk.TileY + at / Chunk.Size;
                if (Distance(s.Player.Body.X, s.Player.Body.Y, (x + 0.5) * World.TS, (y + 0.5) * World.TS) > Lock * World.TS) continue;
                State = new WakingState { HomeX = x, HomeY = y, Times = chunk.States(TileLayer.Object)[at], X = (x + 0.5) * World.TS, Y = (y + 1) * World.TS };
                (State.PreviousX, State.PreviousY) = (State.X, State.Y);
                for (int k = 0; k < 2; k++) Put(State.Hands[k], RestX(State, k), RestY(State), 0);
                return;
            }
    }

    // Somebody is in the lock, or has gone out of it again: the signs light one after another, or go out.
    void Stir(WakingState st, double dt)
    {
        int before = (int)st.Lit;
        st.Lit = Far(st) <= Lock * World.TS ? Math.Min(Ring.Length, st.Lit + Lights * dt) : st.Lit - Dims * dt;
        if (st.Lit <= 0)
        {
            State = null;
            return;
        }
        for (int k = before; k < (int)st.Lit; k++)
            s.Sounds.At(Cues.SignLights, (st.HomeX + Ring[k].X + 0.5) * World.TS, (st.HomeY + Ring[k].Y + 0.5) * World.TS);
        if (st.Lit < Ring.Length) return;
        TakeUp(st, Tiles.WakingStone, Tiles.WakingStoneSide);
        Tell(StoneMoment.Wakes, st.X, st.Y);
        Do(st, StoneAct.Rises);
    }

    // The tiles it stands on, asleep: three across and two down, its own in the middle of the south row.
    static IEnumerable<(int X, int Y)> Seat(WakingState st)
    {
        for (int y = st.HomeY - 1; y <= st.HomeY; y++)
            for (int x = st.HomeX - 1; x <= st.HomeX + 1; x++) yield return (x, y);
    }

    void TakeUp(WakingState st, params ReadOnlySpan<ushort> kinds)
    {
        foreach ((int x, int y) in Seat(st))
            if (kinds.Contains(s.World.GetTile(TileLayer.Object, x, y))) s.World.SetTile(TileLayer.Object, x, y, Tiles.None);
    }

    // It is tiles again, one kind in the middle and one round it.
    void SitDown(WakingState st, ushort middle, byte state)
    {
        foreach ((int x, int y) in Seat(st))
        {
            // Whatever was set down there meanwhile falls to the floor.
            ushort was = s.World.GetTile(TileLayer.Object, x, y);
            if (was != Tiles.None && Items.Named(Tiles.Of(was).Drops) is { } item) s.Drops.Burst(item.Id, 1, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
            bool own = x == st.HomeX && y == st.HomeY;
            s.World.SetTile(TileLayer.Object, x, y, own ? middle : Tiles.WakingStoneSide, own ? state : (byte)0);
        }
    }

    // The player has died or gone: it sleeps as it did, whole, and what it had put out burns again.
    void SleepAgain(WakingState st)
    {
        bool rose = st.Act != StoneAct.Stirs;
        foreach (Wave wave in st.Waves) Lower(st, wave);
        if (rose)
        {
            Relight(st);
            SitDown(st, Tiles.WakingStone, (byte)st.Times);
        }
        State = null;
    }

    // Free, home and settled: it is tiles again, and stays.
    void Sleep(WakingState st)
    {
        SitDown(st, Tiles.FreedStone, (byte)Math.Min(255, st.Times + 1));
        State = null;
    }

    /// <summary>
    /// Lays a mask of stone on the altar at a tile (ItemKind.Offered): the stone that was freed before it is bound again, asleep in its lock, and may be woken, and the coffer behind the altar shuts.
    /// It gives back whether there was one.
    /// </summary>
    public bool Offer(int altarX, int altarY)
    {
        if (State != null) return false;
        const int within = 12;
        if (Nearest.Tile(altarX, altarY, within, (x, y) => s.World.GetTile(TileLayer.Object, x, y) == Tiles.FreedStone) is not { } at) return false;
        s.World.SetTile(TileLayer.Object, at.X, at.Y, Tiles.WakingStone, s.World.GetState(TileLayer.Object, at.X, at.Y));
        if (Nearest.Tile(at.X, at.Y, CofferWithin, (x, y) => s.World.GetTile(TileLayer.Object, x, y) == Tiles.TempleCofferOpen) is { } coffer) s.World.SetTile(TileLayer.Object, coffer.X, coffer.Y, Tiles.TempleCoffer);
        Tell(StoneMoment.Grinds, (at.X + 0.5) * World.TS, (at.Y + 0.5) * World.TS);
        s.Sounds.At(Cues.SignLights, (altarX + 0.5) * World.TS, (altarY + 0.5) * World.TS);
        return true;
    }

    // ---- What it does ----

    // Bent low, its mask in reach. When its time is over it goes on with what it was doing.
    void Bow(WakingState st)
    {
        double lasts = (st.Broken == 0 ? 3.0 : 3.4) / Pace(st);
        if (st.For < lasts) return;
        st.Turn = 0;
        Do(st, st.Broken == 0 ? StoneAct.Fists : StoneAct.Stamps, 0.6);
    }

    // A piece of the mask has come off: what comes next.
    void Reeled(WakingState st)
    {
        switch (st.Broken)
        {
            case 1: Do(st, StoneAct.Dives); break;
            // Into the moss again, and this time it throws the torches down first.
            case 2: Do(st, StoneAct.Stamps); break;
            case 3: GoTo(st, (st.HomeX + 0.5) * World.TS, (st.HomeY + 1) * World.TS, StoneAct.Drinks); break;
            default:
                // The fire it was drinking goes out, and it is hungrier than before.
                if (Drinking(st) is { } torch) s.World.SetTile(TileLayer.Object, torch.X, torch.Y, Tiles.SpentTorch);
                st.Turn = 0;
                GoTo(st, (st.HomeX + 0.5) * World.TS, (st.HomeY + 1) * World.TS, StoneAct.Hungers);
                break;
        }
    }

    /// <summary>How long a hop takes, how high it goes, and how far it carries it at the most.</summary>
    public const double HopFor = 0.42, HopHigh = 13, HopFar = 44;

    // Hops to a place, in as many hops as it takes, and then does something.
    static void GoTo(WakingState st, double x, double y, StoneAct after)
    {
        (st.ToX, st.ToY, st.After, st.FromX, st.FromY) = (x, y, after, st.X, st.Y);
        Do(st, StoneAct.Hops);
    }

    void Hop(WakingState st)
    {
        double left = Distance(st.FromX, st.FromY, st.ToX, st.ToY);
        if (left < 1)
        {
            (st.X, st.Y, st.Lift) = (st.ToX, st.ToY, 0);
            Do(st, st.After, 0.5);
            return;
        }
        double share = Math.Min(1, HopFar / left), nx = st.FromX + (st.ToX - st.FromX) * share, ny = st.FromY + (st.ToY - st.FromY) * share;
        // A moment's crouch before each.
        double u = Math.Clamp((st.For - 0.1) / HopFor, 0, 1);
        (st.X, st.Y, st.Lift) = (st.FromX + (nx - st.FromX) * u, st.FromY + (ny - st.FromY) * u, HopHigh * 4 * u * (1 - u));
        if (u < 1) return;
        (st.X, st.Y, st.Lift, st.FromX, st.FromY, st.For) = (nx, ny, 0, nx, ny, 0);
        Tell(StoneMoment.Lands, st.X, st.Y, 0.6);
        if (st.Mask > 0) Crush(st.X, st.Y - 8, 22, 15, 190);
    }

    // Harms the player if they are within so far of a place, and throws them off it.
    bool Crush(double x, double y, double within, double harm, double push)
    {
        Body body = s.Player.Body;
        double dx = body.X - x, dy = body.Y - y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far > within + 4) return false;
        if (far < 0.5) (dx, dy, far) = (0, 1, 1);
        return s.Fighting.Land(s.Player, new Hit(harm, dx / far * push, dy / far * push, null));
    }

    // Nobody walks through it, nor through a hand on the floor: whoever is in the way is put out of it by the nearest side that is open.
    void KeepOut(WakingState st)
    {
        if (st.Act is not (StoneAct.Dives or StoneAct.Slides or StoneAct.Heaves) && st.Lift < 6) KeepOut(st.X - HalfWide, st.Y - Deep, st.X + HalfWide, st.Y);
        for (int k = 0; k < 2; k++)
            if (HandShown(st, k) && st.Hands[k].Up < 6) KeepOut(st.Hands[k].X - 8, st.Hands[k].Y - 11, st.Hands[k].X + 8, st.Hands[k].Y);
    }

    void KeepOut(double x0, double y0, double x1, double y1)
    {
        ref Body body = ref s.Player.Body;
        double west = body.X + body.HalfW - x0, east = x1 - (body.X - body.HalfW), north = body.Y + body.HalfH - y0, south = y1 - (body.Y - body.HalfH);
        if (west <= 0 || east <= 0 || north <= 0 || south <= 0) return;
        Span<(double Far, double X, double Y)> ways = [(west, -west, 0), (east, east, 0), (north, 0, -north), (south, 0, south)];
        ways.Sort(static (a, b) => a.Far.CompareTo(b.Far));
        foreach ((_, double dx, double dy) in ways)
        {
            if (body.Overlaps(s.World, body.X + dx, body.Y + dy)) continue;
            (body.X, body.Y) = (body.X + dx, body.Y + dy);
            return;
        }
    }

    /// <summary>Whether a hand is anywhere to be seen: they go down into the moss with it.</summary>
    public static bool HandShown(WakingState st, int hand) => st.Act is not (StoneAct.Stirs or StoneAct.Dives or StoneAct.Slides or StoneAct.Heaves or StoneAct.Bursts);

    /// <summary>Whether its mask is where a pick reaches it.</summary>
    public static bool MaskInReach(WakingState st) => st.Act switch
    {
        StoneAct.Bows => st.For > 0.25,
        StoneAct.Feeds => st.For > 0.25,
        _ => false,
    };

    /// <summary>Puts the fight back as a save held it (Game.Saves).</summary>
    public void Resume(WakingState? state) => State = state;

    /// <summary>The whole of the fight, mixed into a hash; nothing while the stone sleeps.</summary>
    internal ulong Mixed(ulong h)
    {
        if (State is not { } st) return h;
        h = Hashing.Mix(h, ((ulong)(uint)st.HomeX << 32) | (uint)st.HomeY);
        h = Hashing.Mix(h, ((ulong)(uint)st.Times << 24) | ((ulong)st.Act << 16) | ((ulong)st.After << 8) | (uint)st.Hand);
        h = Hashing.Mix(h, (ulong)(uint)st.Turn);
        foreach (double v in (ReadOnlySpan<double>)[st.For, st.X, st.Y, st.Lift, st.FromX, st.FromY, st.ToX, st.ToY, st.Mask, st.Lit, st.Dark, st.Rest]) h = Hashing.Mix(h, v);
        foreach (StoneHand hand in st.Hands)
        {
            h = Hashing.Mix(h, ((ulong)hand.Act << 8) | (uint)hand.Again);
            h = Hashing.Mix(h, ((ulong)(uint)hand.TileX << 32) | (uint)hand.TileY);
            foreach (double v in (ReadOnlySpan<double>)[hand.For, hand.X, hand.Y, hand.Up, hand.FromX, hand.FromY, hand.FromUp, hand.Cuff]) h = Hashing.Mix(h, v);
        }
        foreach (Swell swell in st.Swells)
            foreach (double v in (ReadOnlySpan<double>)[swell.X, swell.Y, swell.Radius, swell.Most, swell.Grows, swell.Level]) h = Hashing.Mix(h, v);
        foreach (Wave wave in st.Waves)
        {
            h = Hashing.Mix(h, ((ulong)(uint)wave.From << 32) | ((ulong)(uint)wave.To << 16) | ((ulong)(uint)wave.Up << 8) | (uint)wave.Risen);
            h = Hashing.Mix(h, wave.For);
        }
        return h;
    }
}
