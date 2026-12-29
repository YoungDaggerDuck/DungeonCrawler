// Lumps of ore on the floors of caves (ChunkGen.cs, decision 0187): in groups of one to four, a large one and smaller ones a step or two from it, come up through the floor of the rock they are of.
//
// The caves are told in squares of tiles. A square's hash says whether it has a group; then its generator gives it some places to look at, and the first that is open floor with room round it is the group's heart: a floor that has ore under it (OreRule.Floor), nothing on it, no wall on any side, no passage that was
// planned, no valley, no mass, no grotto. Round it the others find places by the same rules, none beside another. A great one lies over two tiles. Whichever tile asks first, a square has the same; what it has is kept with the plan, as what the sea brought is (Washed.cs), and never saved.
//
// Ore of copper is broken by the first pick there is, so no lump ever shuts a way for good; and since there is open floor all round each, none shuts one at all.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class Lumps(Plan plan)
{
    /// <summary>How many tiles a square is across; how far inside it the heart of its group lies, and how far from that the others; how many places it looks at.</summary>
    public const int Across = 22, Inside = 4, Spread = 3, Looks = 10;

    /// <summary>How far past its square a look for a group reads: the others stand as far as Spread and a tile from its heart, and room is asked for two tiles about each (Plots.For).</summary>
    public const int Past = 2;

    /// <summary>How near a lump may stand to the line a way runs along: its middle is always free, and so are its ends.</summary>
    const double OffAWay = 1.6;

    /// <summary>One lump of a group: its tile, which for a great one is the west of its two, and what it is.</summary>
    public readonly record struct Lump(int X, int Y, ushort Tile)
    {
        public int Wide => Tiles.Of(Tile).Wide;
    }

    readonly Dictionary<(int, int), Lump[]> known = [];
    readonly int salt = plan.Seed ^ Parts.Lumps;

    /// <summary>The lumps of a square; none for most.</summary>
    public IReadOnlyList<Lump> In(int sx, int sy) => known.TryGetValue((sx, sy), out Lump[]? found) ? found : known[(sx, sy)] = Seek(sx, sy);

    Lump[] Seek(int sx, int sy)
    {
        IReadOnlyList<OreRule> ores = plan.Rules.Ores;
        bool any = false;
        for (int k = 0; k < ores.Count; k++) any |= Drawn(ores[k], sx, sy);
        if (!any) return [];
        var chance = new Mulberry32(Hash.Bits(sx, sy, salt));
        for (int look = 0; look < Looks; look++)
        {
            int x = sx * Across + Inside + chance.Below(Across - 2 * Inside), y = sy * Across + Inside + chance.Below(Across - 2 * Inside);
            Cell cell = ChunkGen.Before(plan, x, y);
            if (!Bare(cell) || plan.Rules.OreUnder(cell.Ground) is not { } ore || !Drawn(ore, sx, sy)) continue;
            // A group in three has a great one at its heart, if there is room for it; the others a middling one.
            bool great = chance.Below(3) == 0;
            if (great && !Fits(x, y, 2, cell.Ground, [])) great = false;
            if (!great && !Fits(x, y, 1, cell.Ground, [])) continue;
            var group = new List<Lump> { new(x, y, ore.Lumps[great ? 2 : 1]) };
            int more = chance.Below(4);
            for (int tries = 0; more > 0 && tries < 9; tries++)
            {
                int ox = x + chance.Below(2 * Spread + 1 + (great ? 1 : 0)) - Spread, oy = y + chance.Below(2 * Spread + 1) - Spread, size = chance.Below(5) < 3 ? 0 : 1;
                if (!Fits(ox, oy, 1, cell.Ground, group)) continue;
                group.Add(new Lump(ox, oy, ore.Lumps[size]));
                more--;
            }
            return [.. group];
        }
        return [];
    }

    // Whether a square is one of those that have a group, for an ore: each ore asks a hash of its own.
    static bool Drawn(OreRule ore, int sx, int sy, int salt) => ore.Lumps.Length > 0 && Hash.Below(sx, sy, salt ^ ore.LumpSalt, ore.Kind.LumpsOneIn) == 0;
    bool Drawn(OreRule ore, int sx, int sy) => Drawn(ore, sx, sy, plan.Seed);

    static bool Bare(in Cell cell) => cell.Open && !cell.Laid && !cell.Vale && cell.Wall == Tiles.None && cell.Object == Tiles.None && cell.Biome.Border == 0;

    // Room for a lump so many tiles wide: its own tiles bare floor of the one kind, open ground on every side of it and at its corners, and no other lump beside it. Where a way was planned, only in a room: open ground two tiles about it, which no passage is broad enough for.
    bool Fits(int x, int y, int wide, ushort floor, List<Lump> others)
    {
        foreach (Lump other in others)
            if (x <= other.X + other.Wide && x + wide >= other.X && Math.Abs(y - other.Y) <= 1) return false;
        foreach (Spawn lives in plan.Spawns)
            if (Math.Abs(lives.X - x) <= 2 && Math.Abs(lives.Y - y) <= 2) return false;
        if (OnAWay(x, y, wide)) return false;
        if (ChunkGen.Before(plan, x, y).Planned)
            for (int j = -2; j <= 2; j++)
                for (int i = -2; i <= wide + 1; i++)
                    if (ChunkGen.Before(plan, x + i, y + j).Wall != Tiles.None) return false;
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= wide; i++)
            {
                Cell cell = ChunkGen.Before(plan, x + i, y + j);
                bool under = j == 0 && i >= 0 && i < wide;
                if (under ? !Bare(cell) || cell.Ground != floor : cell.Wall != Tiles.None || Tiles.NoFooting(cell.Ground) || cell.Laid) return false;
                if (plan.Grottos is { } grottos && grottos.At(x + i, y + j) != ' ') return false;
            }
        return true;
    }

    bool OnAWay(int x, int y, int wide) => NearAWay(plan, x, y, wide, OffAWay);

    /// <summary>Whether the line some way runs along comes nearer than so many tiles to a thing so many tiles wide: a passage's of the first area or of a plot, or a gate's way out.</summary>
    internal static bool NearAWay(Plan plan, int x, int y, int wide, double off)
    {
        foreach (Passage way in plan.Passages)
            if (Near(way)) return true;
        foreach (Key key in plan.Keys)
            if (Near(key.Way)) return true;
        (int px0, int py0, int px1, int py1) = Plots.Touching(x - 2, y - 2, x + wide + 1, y + 2);
        for (int py = py0; py <= py1; py++)
            for (int px = px0; px <= px1; px++)
                foreach (Passage way in plan.Plots.At(px, py).Passages)
                    if (Near(way)) return true;
        return false;

        bool Near(Passage way)
        {
            for (int i = 0; i < wide; i++)
                if (Ways.FromSegment(x + i, y, way.X0, way.Y0, way.BendX, way.BendY) < off || Ways.FromSegment(x + i, y, way.BendX, way.BendY, way.X1, way.Y1) < off) return true;
            return false;
        }
    }

    /// <summary>Lays the lump there is on a tile, and keeps the tiles beside one free of what lies loose.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (plan.Lumps is not { } lumps || !cell.Open || cell.Laid || cell.Vale || cell.Wall != Tiles.None) return;
        foreach (Lump lump in lumps.In(Num.FloorDiv(x, Across), Num.FloorDiv(y, Across)))
        {
            int east = x - lump.X, wide = lump.Wide;
            if (y < lump.Y - 1 || y > lump.Y + 1 || east < -1 || east > wide) continue;
            cell.Laid = true;
            if (y != lump.Y || east < 0 || east >= wide) continue;
            (cell.Object, cell.ObjectState) = (lump.Tile, wide > 1 ? Tiles.PartState(lump.Tile, east, 0) : (byte)0);
            return;
        }
    }

    /// <summary>The lump of a group nearest to a tile that still stands, within so many squares each way; nothing if there is none (the console's /go).</summary>
    public Lump? Nearest(int x, int y, int squares, Func<Lump, bool> still)
    {
        (int sx, int sy) = (Num.FloorDiv(x, Across), Num.FloorDiv(y, Across));
        Lump? best = null;
        long least = long.MaxValue;
        for (int ring = 0; ring <= squares; ring++)
        {
            long edge = Math.Max(0, (ring - 1) * (long)Across);
            if (best != null && edge * edge > least) break;
            for (int j = -ring; j <= ring; j++)
                for (int i = -ring; i <= ring; i += Math.Abs(j) == ring || ring == 0 ? 1 : 2 * ring)
                    foreach (Lump lump in In(sx + i, sy + j))
                    {
                        long dx = lump.X - x, dy = lump.Y - y, far = dx * dx + dy * dy;
                        if (far < least && still(lump)) (least, best) = (far, lump);
                    }
        }
        return best;
    }
}
