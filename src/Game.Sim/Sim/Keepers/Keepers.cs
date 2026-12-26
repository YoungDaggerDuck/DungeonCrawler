// The keepers' house (decision 0126): three rooms round a hall, and in each one thing that behaves as it does in the world, and wakes the room when it is let.
//
//   the garden   daylight falls through a crack on a mirror. A hand turns it an eighth at a time; whatever the light passes over grows; and at the end of its turning it lies on the mural.
//   the sun      the room is full of sand that came in where its wall fell. A stone lid stops a grate in its floor: struck off, the sand runs away through it, and a sun lies in the floor. Its two bowls take fire.
//   the court    a court of water with an island. The stone in its sluice struck out, the water sinks, and there are stones to walk to the island on, where a chest is.
//
// From each its light runs to the hall and wakes its petals of the stone flower there. When all three are awake the flower opens, and under it lies a wand.
//
// What is done is in the tiles, and there is state only while somebody is near: how long since. Nothing here can be done wrong, undone or lost.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Keepers(GameSession session)
{
    /// <summary>How far from the middle of its flower somebody is there, long before anything of it is seen, how far one goes for it to be left, and how near one is to be in its hall, in tiles.</summary>
    public const int Near = Rings.Ready;
    public const double Leaves = Rings.Leaves, Hall = 5.5;

    // Nearer than this to the middle of one, in tiles, no other can be nearer.
    const int Beside = 20;

    /// <summary>Where things are, from the middle of the flower: the mirror, the lid of the grate, the stone in the sluice, the way to the island, the bowls in the room of the sun, and the chest.</summary>
    public static readonly (int X, int Y) Glass = (-14, 0), Lid = (14, 0), Sluice = (0, -7), Way = (0, -9), Coffer = (0, -11);
    public static readonly (int X, int Y)[] Bowls = [(10, -3), (17, -3)];

    /// <summary>For how long the sand runs before its room is awake; the water sinks before there is a way across it; and all three are awake before the flower opens, and before what is under it can be taken.</summary>
    public const double SandFor = 6.5, WaterFor = 4, OpensAfter = 1.6, GivesAfter = 6.5;

    readonly GameSession s = session;

    /// <summary>The house somebody is at; nothing while nobody is.</summary>
    public HouseState? State { get; private set; }

    /// <summary>Raised for what is seen and heard as it happens: where, in art pixels.</summary>
    public event Action<HouseMoment, double, double>? Told;

    void Tell(HouseMoment moment, int x, int y)
    {
        (double px, double py) = ((x + 0.5) * World.TS, (y + 0.5) * World.TS);
        string sound = moment switch
        {
            HouseMoment.Turns => Cues.GlassTurns, HouseMoment.SandRuns => Cues.SandRuns, HouseMoment.WaterSinks => Cues.WaterSinks, HouseMoment.Wakes => Cues.RoomWakes, HouseMoment.Opens => Cues.FlowerOpens,
            HouseMoment.Gives => Cues.GiftLands, _ => "",
        };
        if (sound.Length > 0) s.Sounds.At(sound, px, py);
        Told?.Invoke(moment, px, py);
    }

    ushort Object(HouseState st, (int X, int Y) at) => s.World.GetTile(TileLayer.Object, st.HomeX + at.X, st.HomeY + at.Y);

    /// <summary>How many turns the mirror has still to go: 0 once the daylight lies on the mural.</summary>
    public int TurnsLeft(HouseState st) => Object(st, Glass) == Tiles.SunGlass ? s.World.GetState(TileLayer.Object, st.HomeX + Glass.X, st.HomeY + Glass.Y) & 7 : 0;

    /// <summary>Whether the garden, the room of the sun and the court are awake.</summary>
    public bool GardenAwake(HouseState st) => TurnsLeft(st) == 0;
    public bool SunAwake(HouseState st) => st.Runs >= SandFor;
    public bool CourtAwake(HouseState st) => s.World.GetTile(TileLayer.Ground, st.HomeX + Way.X, st.HomeY + Way.Y) == Tiles.CourtWayDry;

    /// <summary>Whether its flower has opened and been emptied.</summary>
    public bool Given(HouseState st) => s.World.GetTile(TileLayer.Ground, st.HomeX, st.HomeY) == Tiles.BloomHeartGiven;

    /// <summary>One tick, after everybody has moved.</summary>
    public void Step(double dt)
    {
        if (State is not { } st)
        {
            if (s.TickNo % 10 == 0) Look(Near);
            return;
        }
        double dx = s.Player.Body.X - (st.HomeX + 0.5) * World.TS, dy = s.Player.Body.Y - (st.HomeY + 0.5) * World.TS, away = Math.Max(Math.Abs(dx), Math.Abs(dy));
        if (away > Leaves * World.TS)
        {
            State = null;
            return;
        }
        // Between two houses, the nearer one is awake.
        if (away > Beside * World.TS && s.TickNo % 10 == 0) Look((int)(away / World.TS) - 1);

        if (Object(st, Lid) != Tiles.GrateLid && st.Runs < SandFor)
        {
            if (st.Runs == 0) Tell(HouseMoment.SandRuns, st.HomeX + Lid.X, st.HomeY + Lid.Y);
            st.Runs += dt;
            if (st.Runs >= SandFor)
            {
                Tell(HouseMoment.Wakes, st.HomeX + Lid.X, st.HomeY + Lid.Y);
                LightBowls(st);
            }
        }
        if (Object(st, Sluice) != Tiles.SluiceStone && !CourtAwake(st))
        {
            if (st.Sinks == 0) Tell(HouseMoment.WaterSinks, st.HomeX + Sluice.X, st.HomeY + Sluice.Y);
            st.Sinks += dt;
            if (st.Sinks >= WaterFor)
            {
                s.World.SetTile(TileLayer.Ground, st.HomeX + Way.X, st.HomeY + Way.Y, Tiles.CourtWayDry);
                Tell(HouseMoment.Wakes, st.HomeX + Way.X, st.HomeY + Way.Y);
            }
        }
        if (Given(st) || !GardenAwake(st) || !SunAwake(st) || !CourtAwake(st)) return;
        // It waits for somebody to be in the hall.
        if (st.Awake == 0 && dx * dx + dy * dy > Hall * World.TS * Hall * World.TS) return;
        double before = st.Awake;
        st.Awake += dt;
        if (before < OpensAfter && st.Awake >= OpensAfter) Tell(HouseMoment.Opens, st.HomeX, st.HomeY);
        if (before < GivesAfter && st.Awake >= GivesAfter)
        {
            s.World.SetTile(TileLayer.Ground, st.HomeX, st.HomeY, Tiles.BloomHeartGiven);
            s.Drops.Burst(Items.BloomWand, 1, (st.HomeX + 0.5) * World.TS, (st.HomeY + 0.5) * World.TS);
            Tell(HouseMoment.Gives, st.HomeX, st.HomeY);
        }
    }

    void LightBowls(HouseState st)
    {
        foreach ((int X, int Y) bowl in Bowls)
            if (Object(st, bowl) == Tiles.DeadLamp) s.World.SetTile(TileLayer.Object, st.HomeX + bowl.X, st.HomeY + bowl.Y, Tiles.FireLamp);
    }

    // The nearest house's flower no farther than so many tiles from the player, if there is one. One that is come back to is as it was left: what had run out has run out.
    void Look(int within)
    {
        int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS), cx = Num.FloorDiv(px, Chunk.Size), cy = Num.FloorDiv(py, Chunk.Size);
        for (int j = -Generation.Around; j <= Generation.Around; j++)
            for (int i = -Generation.Around; i <= Generation.Around; i++)
                foreach (ushort heart in (ReadOnlySpan<ushort>)[Tiles.BloomHeart, Tiles.BloomHeartGiven])
                {
                    if (s.Census.Count(cx + i, cy + j, heart) == 0 || s.World.GetChunk(cx + i, cy + j) is not { } chunk) continue;
                    int at = Array.IndexOf(chunk.Tiles(TileLayer.Ground), heart), x = chunk.TileX + at % Chunk.Size, y = chunk.TileY + at / Chunk.Size, away = Math.Max(Math.Abs(px - x), Math.Abs(py - y));
                    if (away > within || State is { } had && (had.HomeX, had.HomeY) == (x, y)) continue;
                    // All of it must be in the world, or a stone not yet there would be taken for one struck out.
                    if (s.World.ChunkAt(x + Glass.X, y) == null || s.World.ChunkAt(x + Lid.X, y) == null || s.World.ChunkAt(x, y + Coffer.Y) == null || s.World.ChunkAt(x + Bowls[1].X, y + Bowls[1].Y) == null) continue;
                    var st = new HouseState { HomeX = x, HomeY = y };
                    if (Object(st, Lid) != Tiles.GrateLid)
                    {
                        st.Runs = SandFor;
                        LightBowls(st);
                    }
                    (State, within) = (st, away);
                }
    }

    /// <summary>True for what a hand works, aimed at: the mirror until it is set, and the chest until it is open.</summary>
    public bool Worked(int x, int y) => s.World.GetTile(TileLayer.Object, x, y) switch
    {
        Tiles.SunGlass => (s.World.GetState(TileLayer.Object, x, y) & 7) != 0,
        Tiles.HouseCoffer => true,
        _ => false,
    };

    /// <summary>Turns the mirror an eighth, or opens the chest. It gives back whether there was anything to do.</summary>
    public bool Work(int x, int y)
    {
        if (!Worked(x, y)) return false;
        if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.HouseCoffer)
        {
            s.World.SetTile(TileLayer.Object, x, y, Tiles.HouseCofferOpen);
            s.Sounds.At(Cues.CofferOpens, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
            foreach ((string item, int count) in Chest)
                if (Items.Named(item) is { } kind) s.Drops.Burst(kind.Id, count, (x + 0.5) * World.TS, (y + 1.2) * World.TS);
            return true;
        }
        int left = s.World.GetState(TileLayer.Object, x, y) & 7, homeX = x - Glass.X, homeY = y - Glass.Y;
        s.World.SetTile(TileLayer.Object, x, y, Tiles.SunGlass, (byte)(left - 1));
        Tell(HouseMoment.Turns, x, y);
        foreach ((int gx, int gy, string flower, int turn) in KeepersPlan.Grows)
        {
            (int tx, int ty) = (homeX + gx, homeY + gy);
            // It grows where there is still grass for it and nothing stands.
            if (turn != left || Tiles.Named(flower) is not { } kind || s.World.GetTile(TileLayer.Object, tx, ty) != Tiles.None || s.World.GetTile(TileLayer.Ground, tx, ty) != Tiles.SkyGrass || s.World.IsWall(tx, ty)) continue;
            s.World.SetTile(TileLayer.Object, tx, ty, kind.Id);
            Tell(HouseMoment.Grows, tx, ty);
        }
        if (left == 1) Tell(HouseMoment.Wakes, x, y);
        return true;
    }

    /// <summary>What lies in the chest on the island.</summary>
    public static readonly (string Item, int Count)[] Chest = [("torch", 8), ("bloom", 5), ("mushroom", 4), ("gel", 6)];

    /// <summary>Puts back a house somebody was at as the world was saved.</summary>
    public void Resume(HouseState? state) => State = state;

    /// <summary>All of it that decides what comes next, mixed into a hash; nothing while nobody is at one.</summary>
    internal ulong Mixed(ulong h)
    {
        if (State is not { } st) return h;
        h = Hashing.Mix(h, ((ulong)(uint)st.HomeX << 32) | (uint)st.HomeY);
        foreach (double v in (ReadOnlySpan<double>)[st.Runs, st.Sinks, st.Awake]) h = Hashing.Mix(h, v);
        return h;
    }
}
