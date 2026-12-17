// A piece of world written as rows of letters: for hand-made rooms that generation stamps in, and for tests,
// which need small exact worlds.
//
//   #  stone wall (on stone ground)      e  earth wall (on earth ground)
//   .  earth ground                      ,  stone ground
//   t  a torch on earth ground           f  a fence on earth ground
//   r  roots on earth ground             o  loose stones on earth ground (O on stone ground)
//   %  rimstone wall (on its ground)     ;  rimstone ground
//   k  mossrock wall (on loam)           j  loam
//   b  basalt wall (on ash)              h  ash
//   d  deeprock wall (on rimstone ground) g  a glowcap on loam
//   (a space)  nothing at all: a pit
//   any other letter or sign is earth ground, and its place is kept as a mark under that letter
//
// The first row is the northmost, and the first letter of a row the westmost.

using Game.Content;
using Game.Worlds;

namespace Game.Gen;

public sealed class TextMap
{
    readonly string[] rows;

    public int Width { get; }
    public int Height => rows.Length;

    public TextMap(params string[] rows)
    {
        this.rows = rows;
        Width = rows.Length == 0 ? 0 : rows.Max(r => r.Length);
    }

    /// <summary>The places of a mark, in tiles from the map's own corner, in reading order.</summary>
    public IEnumerable<(int X, int Y)> Marks(char mark)
    {
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] == mark) yield return (x, y);
    }

    /// <summary>The one place of a mark that appears once.</summary>
    public (int X, int Y) Mark(char mark) => Marks(mark).Single();

    /// <summary>What one letter stands for, layer by layer.</summary>
    public static (ushort Ground, ushort Wall, ushort Object) Meaning(char letter) => letter switch
    {
        '#' => (Tiles.StoneGround, Tiles.StoneWall, Tiles.None),
        'e' => (Tiles.EarthGround, Tiles.EarthWall, Tiles.None),
        '.' => (Tiles.EarthGround, Tiles.None, Tiles.None),
        ',' => (Tiles.StoneGround, Tiles.None, Tiles.None),
        't' => (Tiles.EarthGround, Tiles.None, Tiles.Torch),
        'f' => (Tiles.EarthGround, Tiles.None, Tiles.Fence),
        'r' => (Tiles.EarthGround, Tiles.None, Tiles.Roots),
        'o' => (Tiles.EarthGround, Tiles.None, Tiles.LooseStones),
        'O' => (Tiles.StoneGround, Tiles.None, Tiles.LooseStones),
        '%' => (Tiles.RimstoneGround, Tiles.RimstoneWall, Tiles.None),
        ';' => (Tiles.RimstoneGround, Tiles.None, Tiles.None),
        'k' => (Tiles.Loam, Tiles.MossrockWall, Tiles.None),
        'j' => (Tiles.Loam, Tiles.None, Tiles.None),
        'b' => (Tiles.Ash, Tiles.BasaltWall, Tiles.None),
        'h' => (Tiles.Ash, Tiles.None, Tiles.None),
        'd' => (Tiles.RimstoneGround, Tiles.DeeprockWall, Tiles.None),
        'g' => (Tiles.Loam, Tiles.None, Tiles.Glowcap),
        ' ' => (Tiles.None, Tiles.None, Tiles.None),
        _ => (Tiles.EarthGround, Tiles.None, Tiles.None),
    };

    /// <summary>The letter at a place of the map. Outside it, a space.</summary>
    public char Letter(int x, int y) => y >= 0 && y < rows.Length && x >= 0 && x < rows[y].Length ? rows[y][x] : ' ';

    /// <summary>What the map has at a place of its own, or nothing outside it.</summary>
    public (ushort Ground, ushort Wall, ushort Object) At(int x, int y) =>
        y >= 0 && y < rows.Length && x >= 0 && x < rows[y].Length ? Meaning(rows[y][x]) : (Tiles.None, Tiles.None, Tiles.None);

    /// <summary>
    /// A world that holds just this map, its corner at (originX, originY), in whole chunks. Tiles are written
    /// straight into the chunks, as loading does, so no events are raised.
    /// </summary>
    public World ToWorld(int originX = 0, int originY = 0, int seed = 0)
    {
        var world = new World(seed);
        int cx0 = Engine.Num.FloorDiv(originX, Chunk.Size), cy0 = Engine.Num.FloorDiv(originY, Chunk.Size);
        int cx1 = Engine.Num.FloorDiv(originX + Math.Max(Width, 1) - 1, Chunk.Size), cy1 = Engine.Num.FloorDiv(originY + Math.Max(Height, 1) - 1, Chunk.Size);
        for (int cy = cy0; cy <= cy1; cy++)
        {
            for (int cx = cx0; cx <= cx1; cx++)
            {
                var chunk = new Chunk(cx, cy);
                StampInto(chunk, originX, originY);
                world.AddChunk(chunk);
            }
        }
        return world;
    }

    /// <summary>Writes the part of the map that falls inside a chunk into it, when the map's corner is at (originX, originY).</summary>
    public void StampInto(Chunk chunk, int originX, int originY)
    {
        ushort[] ground = chunk.Tiles(TileLayer.Ground), wall = chunk.Tiles(TileLayer.Wall), obj = chunk.Tiles(TileLayer.Object);
        for (int ly = 0; ly < Chunk.Size; ly++)
        {
            int my = chunk.TileY + ly - originY;
            if (my < 0 || my >= rows.Length) continue;
            for (int lx = 0; lx < Chunk.Size; lx++)
            {
                int mx = chunk.TileX + lx - originX;
                if (mx < 0 || mx >= rows[my].Length) continue;
                var (g, w, o) = Meaning(rows[my][mx]);
                int i = Chunk.Index(lx, ly);
                ground[i] = g;
                wall[i] = w;
                obj[i] = o;
            }
        }
    }
}
