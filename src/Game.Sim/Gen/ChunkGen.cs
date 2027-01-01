// Makes a chunk (engine guide §8.8): a pure function of the seed, the plan and the chunk's position. It uses
// noise by position and the plan's lists, and nothing is carried from one chunk to the next, so chunks come
// out the same whichever is made first, and one could be made on another thread.
//
// Generation is passes over a tile (decision 0045), each a file of its own, run in this order, each reading only
// what the passes before it wrote:
//   1  Biome    the tile's zone and biome, from the seed and the tables (BiomeMap.cs, the plan's)
//   1b Masses   a mass of harder rock, in layers, with its hollows: a tile of one is wholly its, and passes 2 to 5 are not asked (Masses.cs, decision 0181)
//   5b Girdles  the rock round a place that has rock of its own about it: sandstone round an oasis (Girdles.cs, decision 0185)
//   2  Cave     the biome's rock and floor, and whether its noise leaves the tile open (Cave.cs)
//   3  Ways     the plan's chambers and passages open what they cover (Ways.cs)
//   4  Pits     a few pits in the cave's own pockets (Pits.cs)
//   4b City     on the isle of ruins, streets and what is left of houses (City.cs, decision 0272)
//   5  Lay      the plan's torches, then its structures as they were laid, then the start room as it is written (Lay.cs)
//   6  Grottos  in the rock behind an island's beaches, small rooms with a chest in them (Grottos.cs, decision 0169)
//   6b Landings on an island's strand, the places where goblins camp are kept bare (Landings.cs, decision 0258)
//   7  Washed   on an island's shore, what the sea has brought (Washed.cs, decision 0168)
//   8  Veins    ore in what is natural rock (Veins.cs, decision 0187); in a mass of harder rock it is told with the mass
//   9  Lumps    groups of lumps of ore that have come up through the floor (Lumps.cs)
//   9b Caches   a chest with its back to the rock, where one has to look for it (Caches.cs, decision 0212)
//   9c Puddles  a tile of a far land's pool that rock has left by itself is filled, from the eight tiles round it (Puddles.cs, decision 0271)
//   10 Loose    what lies loose, from the four tiles beside it (Loose.cs)
// The first nine read nothing past their tile: Cell runs them. (Grottos, Washed, Lumps and Caches look for a place by the first five, worked out again.) Loose reads its four neighbours, as the first nine
// left them, worked out again by the same pure functions and never read from the world: so Make works out the
// first nine over the chunk and an apron of Apron tiles round it, and Tile does the same for one tile. The two
// agree (GenTests). What lives in a chunk when it is first made is Life.cs's.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Gen;

public static class ChunkGen
{
    /// <summary>How far past its tile any pass reads: Puddles the eight tiles round it, Loose the four beside it.</summary>
    public const int Apron = 1;

    /// <summary>A finished chunk for a place, not yet in any world.</summary>
    public static Chunk Make(Plan plan, int cx, int cy)
    {
        var chunk = new Chunk(cx, cy) { MadeBy = Plan.GenVersion };
        ushort[] ground = chunk.Tiles(TileLayer.Ground), wall = chunk.Tiles(TileLayer.Wall), obj = chunk.Tiles(TileLayer.Object);
        // The tiles of the chunk and of an apron round it, worked out once up to the pass that reads past its tile.
        const int Side = Chunk.Size + 2 * Apron;
        Cell[] cells = new Cell[Side * Side], around = new Cell[9];
        for (int by = 0; by < Side; by++)
            for (int bx = 0; bx < Side; bx++)
                cells[by * Side + bx] = Cell(plan, chunk.TileX + bx - Apron, chunk.TileY + by - Apron);
        // (Every one is told by what its neighbours were before any was filled; those past the apron are worked out, where there is a pool at its edge.)
        List<(int At, Cell Cell)>? filled = null;
        for (int at = 0; at < cells.Length; at++)
        {
            if (!Puddles.MayBe(cells[at])) continue;
            Cell cell = cells[at];
            int bx = at % Side, by = at / Side;
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                    around[3 * b + a + 4] = (uint)(bx + a) < Side && (uint)(by + b) < Side ? cells[at + b * Side + a] : Cell(plan, chunk.TileX + bx + a - Apron, chunk.TileY + by + b - Apron);
            if (Puddles.Fills(plan, ref cell, around)) (filled ??= []).Add((at, cell));
        }
        if (filled != null) foreach ((int at, Cell cell) in filled) cells[at] = cell;
        for (int ly = 0; ly < Chunk.Size; ly++)
        {
            for (int lx = 0; lx < Chunk.Size; lx++)
            {
                int i = Chunk.Index(lx, ly), at = (ly + Apron) * Side + lx + Apron;
                Cell cell = cells[at];
                Loose.Apply(plan, chunk.TileX + lx, chunk.TileY + ly, ref cell, cells[at - 1], cells[at + 1], cells[at - Side], cells[at + Side]);
                (ground[i], wall[i], obj[i]) = cell.Layers;
                // What few structures lay with a state of their own, and over their floor (decisions 0120 and 0121).
                if (cell.StateOf(cell.Ground, cell.GroundState) is var lies and not 0) chunk.States(TileLayer.Ground)[i] = lies;
                if (cell.StateOf(cell.Wall, cell.WallState) is var stands and not 0) chunk.States(TileLayer.Wall)[i] = stands;
                if (cell.ObjectState != 0) chunk.States(TileLayer.Object)[i] = cell.ObjectState;
                if (cell.Over != Tiles.None) (chunk.Tiles(TileLayer.Floor)[i], chunk.States(TileLayer.Floor)[i]) = (cell.Over, cell.OverState);
            }
        }
        return chunk;
    }

    /// <summary>What generation puts at a tile: every pass, its neighbours worked out again for the one that reads them.</summary>
    public static (ushort Ground, ushort Wall, ushort Object) Tile(Plan plan, int x, int y)
    {
        Cell cell = Filled(plan, x, y);
        Loose.Apply(plan, x, y, ref cell, Filled(plan, x - 1, y), Filled(plan, x + 1, y), Filled(plan, x, y - 1), Filled(plan, x, y + 1));
        return cell.Layers;
    }

    // A tile as Loose reads it: with what rock has left of a pool filled.
    static Cell Filled(Plan plan, int x, int y)
    {
        Cell cell = Cell(plan, x, y);
        if (!Puddles.MayBe(cell)) return cell;
        var around = new Cell[9];
        for (int b = -1; b <= 1; b++)
            for (int a = -1; a <= 1; a++) around[3 * b + a + 4] = (a, b) == (0, 0) ? cell : Cell(plan, x + a, y + b);
        Puddles.Fills(plan, ref cell, around);
        return cell;
    }

    /// <summary>
    /// The nearest tile to a place, within so many tiles across or down, that generation makes open ground of a
    /// biome that feet stand on (not a pit, nor still water) with nothing on it that stops feet, and from which at least `room` such tiles of any biome can be
    /// walked to (the tile among them): never a pocket sealed by rock and pits (the review of milestone 12, M2), nor a hollow in a mass of harder rock, which is no ground of the land's.
    /// Nearest by Engine.Nearest's rule. For finding a biome's ground (the console's /go, the art lab), never for
    /// deciding a tile.
    /// </summary>
    public static (int X, int Y)? OpenNear(Plan plan, int biome, int x, int y, int within, int room = 1)
    {
        var open = new Dictionary<(int, int), bool>();
        var joined = new HashSet<(int, int)>();
        var sealedIn = new HashSet<(int, int)>();
        bool Open((int X, int Y) at)
        {
            if (open.TryGetValue(at, out bool known)) return known;
            (ushort ground, ushort wall, ushort obj) = Tile(plan, at.X, at.Y);
            return open[at] = !Tiles.NoFooting(ground) && wall == Tiles.None && !Tiles.Of(obj).Blocks && plan.Masses?.At(at.X, at.Y) == null;
        }
        // Whether `room` open tiles can be walked to from a tile: a flood over open tiles, side by side, that stops
        // once it has that many or meets a tile already known to have them. What it learns is kept for the next.
        bool Room((int X, int Y) from)
        {
            if (room <= 1 || joined.Contains(from)) return true;
            if (sealedIn.Contains(from)) return false;
            var seen = new HashSet<(int, int)> { from };
            var edge = new Queue<(int X, int Y)>();
            edge.Enqueue(from);
            bool enough = false;
            while (edge.Count > 0 && !enough)
            {
                (int ex, int ey) = edge.Dequeue();
                foreach ((int dx, int dy) in Sides)
                {
                    (int, int) next = (ex + dx, ey + dy);
                    if (seen.Contains(next) || !Open(next)) continue;
                    if (joined.Contains(next) || seen.Count + 1 >= room)
                    {
                        enough = true;
                        break;
                    }
                    seen.Add(next);
                    edge.Enqueue(next);
                }
            }
            enough |= seen.Count >= room;
            (enough ? joined : sealedIn).UnionWith(seen);
            return enough;
        }
        return Nearest.Tile(x, y, within, (tx, ty) => plan.Map.At(tx, ty).Biome == biome && Open((tx, ty)) && Room((tx, ty)));
    }

    static readonly (int, int)[] Sides = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    /// <summary>A tile as the passes that read nothing past it leave it: everything but what lies loose.</summary>
    public static Cell Cell(Plan plan, int x, int y)
    {
        Cell cell = Before(plan, x, y);
        Grottos.Apply(plan, x, y, ref cell);
        Landings.Apply(plan, x, y, ref cell);
        Washed.Apply(plan, x, y, ref cell);
        Veins.Apply(plan, x, y, ref cell);
        Lumps.Apply(plan, x, y, ref cell);
        Caches.Apply(plan, x, y, ref cell);
        return cell;
    }

    /// <summary>The same without grottos and what the sea has brought: what those look for a place by.</summary>
    internal static Cell Before(Plan plan, int x, int y)
    {
        var cell = new Cell { Biome = plan.Map.At(x, y) };
        if (Masses.Apply(plan, x, y, ref cell)) // a mass of harder rock is its own (decision 0181), and all of it is laid; its ore is told with it
        {
            Veins.Lay(plan, x, y, ref cell);
            return cell;
        }
        Cave.Apply(plan, x, y, ref cell);
        Ways.Apply(plan, x, y, ref cell);
        Vales.Apply(plan, x, y, ref cell);
        Pits.Apply(plan, x, y, ref cell);
        City.Apply(plan, x, y, ref cell);
        Lay.Apply(plan, x, y, ref cell);
        Girdles.Apply(plan, x, y, ref cell);
        return cell;
    }
}
