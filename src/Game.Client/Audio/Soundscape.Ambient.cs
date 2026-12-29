// What places give of themselves (Soundscape.cs is the hub; decision 0075): the ambience, heard with no one doing
// anything. The lines are Game.Content's Ambience: a sound, the family of tiles that give it, whether only ground
// open to the sky does, a wait, and how many tiles give it at full strength.
//
// Every half second of real time (ScanEvery) it scans the tiles within hearing of the listener, chunk by chunk, the
// ground's family and what stands on it, and keeps for each line how many give it, the nearest, and one drawn among
// them. Each line waits a time drawn from its range; when the wait is over, if any tile gives it, it plays once with
// the chance min(1, count / Full), from the side of the tile drawn, at the nearest tile's strength times that share
// (Placed), at AmbientLevel, unless that is under AmbientFloor. So a sound starts at most once a wait, and a place far
// off or small is seldomer as well as fainter, and silent before it is out of hearing. It draws from the soundscape's own source, reads tiles and the player's body, changes nothing and
// makes nothing: the world plays out the same with it or without it.

using Engine;
using Engine.Audio;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Audio;

public sealed partial class Soundscape
{
    /// <summary>Seconds of real time between two scans of the tiles within hearing.</summary>
    public const double ScanEvery = 0.5;

    /// <summary>What the ambience is played at against the sounds of what is done (before Lift).</summary>
    public const double AmbientLevel = 0.6;

    /// <summary>
    /// The faintest a sound of the ambience is played at (before Lift): fainter, it would not be heard under anything,
    /// so its chance passes and it takes no voice. A place left behind falls silent before it is out of hearing.
    /// </summary>
    public const double AmbientFloor = 0.02;

    // The lines, resolved as the soundscape is made: its sound (none if the bank has it not), and by tile id whether a
    // tile gives it.
    readonly Sound?[] lineSound = new Sound?[Ambience.All.Length];
    readonly bool[][] lineGives = new bool[Ambience.All.Length][];

    // What the last scan found for each line: how many give it, the nearest's distance squared (in art pixels) and
    // where it is, and the one drawn; and each line's wait, and how often it started.
    readonly int[] counts = new int[Ambience.All.Length];
    readonly double[] nearest = new double[Ambience.All.Length];
    readonly double[] nearX = new double[Ambience.All.Length], nearY = new double[Ambience.All.Length];
    readonly int[] drawnX = new int[Ambience.All.Length], drawnY = new int[Ambience.All.Length];
    readonly double[] waits = new double[Ambience.All.Length];
    readonly int[] started = new int[Ambience.All.Length];
    readonly double[] lastGain = new double[Ambience.All.Length], lastPan = new double[Ambience.All.Length];
    double scanLeft;

    /// <summary>How many scans there have been, and how many tiles the last read.</summary>
    public int Scans { get; private set; }
    public int ScanRead { get; private set; }

    /// <summary>
    /// A line of the ambience (its place in Ambience.All): how many tiles gave it at the last scan, how often it has
    /// started, and the strength and side it last started at (before Lift).
    /// </summary>
    public (int Count, int Started, double Gain, double Pan) Ambient(int line) => (counts[line], started[line], lastGain[line], lastPan[line]);

    void ResolveAmbience()
    {
        for (int i = 0; i < Ambience.All.Length; i++)
        {
            AmbientRule rule = Ambience.All[i];
            lineSound[i] = bank.Named(rule.Sound);
            lineGives[i] = new bool[Tiles.Count];
            for (int id = 0; id < Tiles.Count; id++) lineGives[i][id] = id != Tiles.None && Tiles.Of((ushort)id) is var kind && (rule.Tile.Length > 0 ? kind.Name.StartsWith(rule.Tile, StringComparison.Ordinal) : kind.Family == rule.Family);
            waits[i] = random.Between(rule.Shortest, rule.Longest);
        }
    }

    // A session listened to afresh: scanned at its next frame, its lines' counts forgotten, its calls counted from now.
    void ForgetAmbience()
    {
        scanLeft = 0;
        listened = 0;
        Array.Clear(counts);
    }

    /// <summary>
    /// A frame's real seconds go by: the tiles within hearing are scanned when it is time, each line whose wait is over
    /// may play, and creatures whose call came round call (Soundscape.Calls.cs). Nothing with no session listened to.
    /// It changes nothing and makes nothing.
    /// </summary>
    public void Frame(double seconds)
    {
        if (session == null) return;
        HearCalls(seconds);
        scanLeft -= seconds;
        if (scanLeft <= 0)
        {
            Scan();
            scanLeft = ScanEvery;
        }
        Body ear = session.Player.Body;
        for (int i = 0; i < waits.Length; i++)
        {
            waits[i] -= seconds;
            if (waits[i] > 0) continue;
            AmbientRule rule = Ambience.All[i];
            waits[i] = random.Between(rule.Shortest, rule.Longest);
            if (counts[i] == 0 || lineSound[i] is not { } sound) continue;
            // Of an evening in the Blushgrove no bird sings, and the grass is still (decision 0137): crickets do, which the simulation says.
            if (rule.Sky && session.Blushgrove is { Here: true, State.Dusk: > 0.45 }) continue;
            double share = Math.Min(1, counts[i] / (double)rule.Full);
            if (random.Next() >= share) continue;
            if (Placed(nearX[i] - ear.X, nearY[i] - ear.Y) is not { } near) continue;
            double pan = Placed((drawnX[i] + 0.5) * World.TS - ear.X, (drawnY[i] + 0.5) * World.TS - ear.Y) is { } from ? from.Pan : near.Pan;
            double gain = near.Gain * share * AmbientLevel * rule.Level;
            if (gain < AmbientFloor) continue;
            started[i]++;
            (lastGain[i], lastPan[i]) = (gain, pan);
            Play(sound, gain, pan);
        }
    }

    // The tiles within hearing, a disc of them in a square read chunk by chunk.
    void Scan()
    {
        Scans++;
        Array.Clear(counts);
        World world = session!.World;
        Body ear = session.Player.Body;
        int px = Num.FloorToInt(ear.X / World.TS), py = Num.FloorToInt(ear.Y / World.TS);
        int r = (int)Hearing;
        double reach = Hearing * World.TS * (Hearing * World.TS);
        int read = 0;
        for (int ty = py - r; ty <= py + r; ty++)
        {
            Chunk? chunk = null;
            for (int tx = px - r; tx <= px + r; tx++)
            {
                if (chunk == null || (tx & (Chunk.Size - 1)) == 0) chunk = world.ChunkAt(tx, ty);
                if (chunk == null) continue;
                read++;
                double dx = (tx + 0.5) * World.TS - ear.X, dy = (ty + 0.5) * World.TS - ear.Y, d2 = dx * dx + dy * dy;
                if (d2 >= reach) continue;
                int at = Chunk.Index(tx & (Chunk.Size - 1), ty & (Chunk.Size - 1));
                ushort ground = chunk.Tiles(TileLayer.Ground)[at], thing = chunk.Tiles(TileLayer.Object)[at];
                bool sky = Tiles.IsSky[ground];
                for (int i = 0; i < counts.Length; i++)
                {
                    bool[] gives = lineGives[i];
                    if (!(gives[ground] && (sky || !Ambience.All[i].Sky)) && !(gives[thing] && !Ambience.All[i].Sky)) continue;
                    counts[i]++;
                    if (counts[i] == 1 || d2 < nearest[i]) (nearest[i], nearX[i], nearY[i]) = (d2, (tx + 0.5) * World.TS, (ty + 0.5) * World.TS);
                    if (random.Below(counts[i]) == 0) (drawnX[i], drawnY[i]) = (tx, ty);
                }
            }
        }
        ScanRead = read;
    }
}
