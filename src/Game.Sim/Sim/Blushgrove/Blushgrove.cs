// The Blushgrove (decision 0137; the owner, 23 December 2026: "Be creative for blushgrove! Make it so fucking insanely cozy!", and: "I also want the player to have to interact instead of things happening by themselves. Click E to pick up fire, click E to
// light alter (og click the thing itself?)"). Nobody is an enemy there and nothing can be done wrong. What there is to do, each with E at the thing or a click on it:
//
//   the old man     thinks of tea leaves; brought four of them he fills a cup, and the first time he gives his guest a hat, later a flask to take along (Blushgrove.Man.cs)
//   the koi         come for crumbs out of the crock on the bridge, and the first time one brings a pearl
//   the hot spring  is sat in, and hearts come back
//   the bells       are rung in their tune, and bring up a chest with a robe in it (Blushgrove.Bells.cs)
//   the evening     comes of itself after a while, or as somebody takes a flame from his fire, or sits down on the cushion under the old cherry and lets the day go by (Blushgrove.Hours.cs)
//   the flame       lights the stone lanterns, the cords of paper ones, the lights on the water, the altar
//   the fox         of light comes once the altar burns, and goes before to whatever lantern is still dark; when none is, it gives sandals (Blushgrove.Fox.cs)
//   the old cherry  wakes then, and gives a heart for good; from that evening on the lanterns light themselves, and all sit at the table under it
//
// What is lit, picked or opened is in the tiles; the rest is GroveState, one to a world. Blushgrove.Uses.cs says what can be used from where one stands. What is heard there of itself is in Blushgrove.Breath.cs. What it looks like is Rendering/Scene.Grove.cs's.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Blushgrove(GameSession session)
{
    const int TS = World.TS;

    /// <summary>What it has given, a bit each in GroveState.Gave.</summary>
    public const int Hat = 1, Pearl = 2, Robe = 4, Sandals = 8, Heart = 16;

    /// <summary>How long after the crumbs a koi leaps, the first time, and is at its highest, where it lets go of the pearl; and until they are eaten.</summary>
    public const double LeapsAfter = 2.4, LeapsHighest = 0.42, CrumbsLast = 7;

    /// <summary>How long after the lights are set out the one lantern on the island burns.</summary>
    public const double IsleAfter = 4.5;

    /// <summary>The lantern on the island in the pond, which only the lights on the water come to; and the one whose flame runs on to the cords by the spring.</summary>
    public const int IsleLantern = 15, SpringLantern = 11;

    /// <summary>How long after it was woken the old cherry gives its heart, while whoever woke it stands and looks up at it; and when all set out for the table.</summary>
    public const double HeartAfter = 4.2, PartyAfter = 8;

    readonly GameSession s = session;

    /// <summary>All of it, once somebody has been there; nothing before.</summary>
    public GroveState? State { get; private set; }

    /// <summary>True while the player is in it.</summary>
    public bool Here { get; private set; }

    /// <summary>What E would use from where the player stands: worked out each tick, for the client to show.</summary>
    public GroveUse Chosen { get; private set; }

    /// <summary>True while the player goes nowhere: they sit there, in the spring or at the table, or look on as the old cherry wakes.</summary>
    public bool Holds => State is { Sits: > 0 } or { WakesFor: >= 0 and < HeartAfter } && Here;

    /// <summary>True while they carry a flame.</summary>
    public bool Flame => State is { Flame: true } && Here;

    /// <summary>Raised for what is seen and heard as it happens: what, its number, and where in art pixels.</summary>
    public event Action<GroveMoment, int, double, double>? Told;

    void Tell(GroveMoment moment, double x, double y, int number = 0)
    {
        string sound = moment switch
        {
            GroveMoment.Thinks => Cues.GroveThinks, GroveMoment.TakesLeaves or GroveMoment.Picks => Cues.LeavesRustle, GroveMoment.Pours => Cues.TeaPours, GroveMoment.CupReady => Cues.CupSet, GroveMoment.Drinks => Cues.Drinks, GroveMoment.Crumbs => Cues.CrumbsFall,
            GroveMoment.KoiLeaps => Cues.KoiLeaps, GroveMoment.LightsSet => Cues.LightsSet, GroveMoment.StepsIn or GroveMoment.StepsOut => Cues.StepsInWater, GroveMoment.Mends => Cues.HeartFills, GroveMoment.Rings => Cues.BellFlowers[number], GroveMoment.WindRings => Cues.WindBells[number], GroveMoment.TuneBreaks => Cues.TuneBreaks,
            GroveMoment.ChestComes => Cues.ChestComes, GroveMoment.ChestOpens => Cues.CofferOpens, GroveMoment.FlameTaken => Cues.FlameTaken, GroveMoment.FlameOut => Cues.FlameOut, GroveMoment.LanternLit => Cues.LanternChimes[number % Cues.LanternChimes.Length],
            GroveMoment.CordLit or GroveMoment.PapersLit => Cues.CordLights, GroveMoment.AltarLit => Cues.AltarLights, GroveMoment.FoxComes => Cues.FoxComes, GroveMoment.TreeWakes => Cues.OldCherryWakes, GroveMoment.SitsDown or GroveMoment.GetsUp => Cues.Cushion, _ => "",
        };
        if (sound.Length > 0) s.Sounds.At(sound, x, y);
        Told?.Invoke(moment, number, x, y);
    }

    // A place of the plan, a tile's or a pixel's, in the world.
    ushort Object(GroveState st, (int X, int Y) at) => s.World.GetTile(TileLayer.Object, st.X + at.X, st.Y + at.Y);
    byte StateOf(GroveState st, (int X, int Y) at) => s.World.GetState(TileLayer.Object, st.X + at.X, st.Y + at.Y);
    void Set(GroveState st, (int X, int Y) at, ushort kind) => s.World.SetTile(TileLayer.Object, st.X + at.X, st.Y + at.Y, kind, StateOf(st, at));
    static (double X, double Y) Foot(GroveState st, (int X, int Y) at) => ((st.X + at.X + 0.5) * TS, (st.Y + at.Y + 1) * TS - 5);
    static (double X, double Y) Pixel(GroveState st, (int X, int Y) at) => (st.X * TS + at.X, st.Y * TS + at.Y);

    /// <summary>True for a lantern of the plan's list that burns.</summary>
    public bool Burns(GroveState st, int lantern) => Object(st, BlushgrovePlan.Lanterns[lantern]) == Tiles.GroveLanternLit;

    /// <summary>How many of the stone lanterns burn.</summary>
    public int Burning(GroveState st)
    {
        int lit = 0;
        for (int k = 0; k < BlushgrovePlan.Lanterns.Length; k++)
            if (Burns(st, k)) lit++;
        return lit;
    }

    /// <summary>True once the altar and every stone lantern burn: then the old cherry can be woken.</summary>
    public bool AllLit(GroveState st) => Object(st, BlushgrovePlan.Altar) == Tiles.GroveAltarLit && Burning(st) == BlushgrovePlan.Lanterns.Length;

    /// <summary>True once the old cherry has been woken.</summary>
    public static bool Awake(GroveState st) => st.WakesFor >= 0;

    /// <summary>True while all who live there sit at the table under the old cherry: of an evening, once it is awake.</summary>
    public static bool Party(GroveState st) => st.WakesFor >= PartyAfter && st.Dusk > 0.45;

    /// <summary>One tick, after everybody has moved.</summary>
    public void Step(in PlayerInput input, double dt)
    {
        if (State == null && s.TickNo % 10 == 0) Look();
        Chosen = default;
        if (State is not { } st) return;
        Player player = s.Player;
        double px = player.Body.X - st.X * TS, py = player.Body.Y - st.Y * TS;
        Here = px > -2 * TS && py > -2 * TS && px < (BlushgrovePlan.Wide + 2) * TS && py < (BlushgrovePlan.High + 2) * TS;
        if (!Here || !player.Alive)
        {
            // A flame does not go out into the dark with them, and nobody is left sitting.
            if (st.Flame) PutOut(st);
            (st.Sits, st.OutFor, st.Tune, st.CrumbsFor) = (0, -1, 0, -1);
            Here &= player.Alive;
            if (!Here) return;
        }
        Hours(st, dt);
        Man(st, dt);
        Bells(st, dt);
        Koi(st, dt);
        Sitting(st, input, dt);
        Fox(st, dt);
        Tree(st, dt);
        Breathe(st, dt);
        if (s.Giving.Now != null || st.WakesFor is >= 0 and < HeartAfter) return;
        Chosen = Nearest(st);
        if (input.InteractPressed && Chosen.Spot != GroveSpot.None) Use(Chosen);
    }

    // The crumbs, the koi, and the lights on the water.
    void Koi(GroveState st, double dt)
    {
        if (st.CrumbsFor >= 0)
        {
            double before = st.CrumbsFor;
            st.CrumbsFor += dt;
            (double x, double y) = Pixel(st, BlushgrovePlan.Feeding);
            if (before < LeapsAfter && st.CrumbsFor >= LeapsAfter && (st.Gave & Pearl) == 0) Tell(GroveMoment.KoiLeaps, x, y);
            if (st.CrumbsFor >= LeapsAfter + LeapsHighest && (st.Gave & Pearl) == 0)
            {
                st.Gave |= Pearl;
                s.Giving.Give(Items.KoiPearl, x, y - 14);
            }
            if (st.CrumbsFor >= CrumbsLast) st.CrumbsFor = -1;
        }
        if (!st.Boats || Awake(st)) return;
        st.BoatsFor += dt;
        if (st.BoatsFor >= IsleAfter && !Burns(st, IsleLantern)) Light(st, IsleLantern);
    }

    // The old cherry, from the moment it is woken: its heart, and then every evening.
    void Tree(GroveState st, double dt)
    {
        if (st.WakesFor < 0) return;
        double before = st.WakesFor;
        st.WakesFor += dt;
        if (before >= HeartAfter || st.WakesFor < HeartAfter || (st.Gave & Heart) != 0) return;
        st.Gave |= Heart;
        (double x, double y) = Foot(st, BlushgrovePlan.Old);
        s.Giving.Give(Items.CherryHeart, x + 6, y - 70);
    }

    // A lantern takes the flame; the one by the spring hands it on along its cords.
    void Light(GroveState st, int lantern)
    {
        Set(st, BlushgrovePlan.Lanterns[lantern], Tiles.GroveLanternLit);
        (double x, double y) = Foot(st, BlushgrovePlan.Lanterns[lantern]);
        Tell(GroveMoment.LanternLit, x, y, lantern);
    }

    void PutOut(GroveState st)
    {
        st.Flame = false;
        Tell(GroveMoment.FlameOut, s.Player.Body.X, s.Player.Body.Y);
    }

    /// <summary>The player has taken something else in hand: the flame they carried goes out.</summary>
    public void HandFull()
    {
        if (State is { Flame: true } st) PutOut(st);
    }

    // Whether the player has come to it: there is one in a world, found by its old cherry.
    void Look()
    {
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS), cx = Num.FloorDiv(px, Chunk.Size), cy = Num.FloorDiv(py, Chunk.Size);
        for (int j = -4; j <= 4; j++)
            for (int i = -4; i <= 4; i++)
                foreach (ushort old in (ReadOnlySpan<ushort>)[Tiles.OldCherry, Tiles.OldCherryAwake])
                {
                    if (s.Census.Count(cx + i, cy + j, old) == 0 || s.World.GetChunk(cx + i, cy + j) is not { } chunk) continue;
                    int at = Array.IndexOf(chunk.Tiles(TileLayer.Object), old), x = chunk.TileX + at % Chunk.Size - BlushgrovePlan.Old.X, y = chunk.TileY + at / Chunk.Size - BlushgrovePlan.Old.Y;
                    if (px < x - 2 || py < y - 2 || px >= x + BlushgrovePlan.Wide + 2 || py >= y + BlushgrovePlan.High + 2) continue;
                    State = new GroveState { X = x, Y = y };
                    return;
                }
    }

    /// <summary>Puts back what a save says of it.</summary>
    public void Resume(GroveState? state) => State = state;

    /// <summary>All of it that decides what comes next, mixed into a hash; nothing while nobody has been there.</summary>
    internal ulong Mixed(ulong h)
    {
        if (State is not { } st) return h;
        h = Hashing.Mix(h, ((ulong)(uint)st.X << 32) | (uint)st.Y);
        h = Hashing.Mix(h, ((ulong)(uint)(st.Gave | (int)st.Man << 8 | (int)st.ManFrom << 10 | st.Tea << 12 | st.Tune << 16 | st.Sits << 20 | st.Fox << 24) << 32) | (st.Evening ? 1u : 0) | (st.Flame ? 2u : 0) | (st.Boats ? 4u : 0) | (st.Papers ? 8u : 0) | (st.FoxWest ? 16u : 0) | (st.Told ? 32u : 0));
        foreach (double v in (ReadOnlySpan<double>)[st.ManGone, st.ManFor, st.TeaFor, st.Dusk, st.DayFor, st.BoatsFor, st.CrumbsFor, st.TuneFor, st.SitsFor, st.FromX, st.FromY, st.OutFor, st.FoxFor, st.FoxX, st.FoxY, st.FoxToX, st.FoxToY, st.WakesFor]) h = Hashing.Mix(h, v);
        return h;
    }
}
