// The outline of a hollow in a mass of harder rock (Content's RoomShape; decision 0181), for Ringed.cs, which then does with it what it does with any place: how deep each tile lies, its pools and patches, and what is strewn.
//
// A chamber is a disc squashed as its numbers say, and squared a little, as a room in rock is: its corners come farther out than a round one's. The smaller ones lie on its edge, each at a heading of its own of eight, so that they open into it broadly. The whole
// outline is moved by a field of noise some tiles across. Then it is made whole (Ringed.Smoothed): no way in it is a tile wide, it has no hole, and it is one piece. In its deepest parts a block of the rock is left standing, a tile to two across and down, never so
// near the edge or another block that one could not walk round it.

using Engine;
using Game.Content;

namespace Game.Gen.Forms;

static class Room
{
    // How far a field moves the outline, as a share of a chamber's size, and how far across its lumps are.
    const double Worn = 0.34, WornAcross = 2.6;

    /// <summary>
    /// The tiles of a room in a box with a margin of a tile all round, its breadth and its depth; and the blocks of rock left in it. Where the rock round it is `shut`, asked by how far a tile lies from the middle of the box, there is none of it: so what is laid
    /// in it afterwards, its water first of all, lies in the room there really is.
    /// </summary>
    public static bool[] Lay(RoomShape shape, Mulberry32 random, Func<int, int, bool>? shut, out int width, out int height, out List<int> blocks)
    {
        // Every number is drawn before anything is decided.
        var chambers = new List<(double X, double Y, double A, double B)>();
        int across = random.Between(shape.AcrossLeast, shape.AcrossMost), down = random.Between(shape.DownLeast, shape.DownMost), more = random.Between(shape.MoreLeast, shape.MoreMost), turn = random.Below(8), salt = (int)random.NextUInt();
        chambers.Add((0, 0, across + 0.5, down + 0.5));
        for (int k = 0; k < more; k++)
        {
            int a = random.Between(Math.Max(2, across * 2 / 5), RoomShape.Side(across)), b = random.Between(Math.Max(2, down / 2), RoomShape.Side(down)), heading = (turn + k * 8 / Math.Max(1, more) + random.Between(-1, 1)) & 7;
            double far = random.Between(0.80, 1.05);
            (int dx, int dy) = heading switch { 0 => (4, 0), 1 => (3, 3), 2 => (0, 4), 3 => (-3, 3), 4 => (-4, 0), 5 => (-3, -3), 6 => (0, -4), _ => (3, -3) };
            chambers.Add((dx / 4.0 * across * far, dy / 4.0 * down * far, a + 0.5, b + 0.5));
        }
        int wanted = random.Between(shape.BlocksLeast, shape.BlocksMost);
        double x0 = 0, y0 = 0, x1 = 0, y1 = 0;
        foreach ((double x, double y, double a, double b) in chambers) (x0, y0, x1, y1) = (Math.Min(x0, x - a), Math.Min(y0, y - b), Math.Max(x1, x + a), Math.Max(y1, y + b));
        int left = -(int)Math.Floor(x0) + 2, top = -(int)Math.Floor(y0) + 2;
        width = left + (int)Math.Floor(x1) + 4;
        height = top + (int)Math.Floor(y1) + 4;
        var inside = new bool[width * height];
        for (int j = 1; j < height - 1; j++)
            for (int i = 1; i < width - 1; i++)
            {
                double x = i - left, y = j - top, worn = 1 + 2 * Worn * (Noise.VNoise(i / WornAcross + 0.5, j / WornAcross + 0.5, salt) - 0.5);
                foreach ((double cx, double cy, double a, double b) in chambers)
                {
                    double u = Math.Abs(x - cx) / a, v = Math.Abs(y - cy) / b;
                    // (To the third power: between a disc and a box.)
                    if (u * u * u + v * v * v < worn) inside[j * width + i] = true;
                }
            }
        if (shut != null)
            for (int j = 1; j < height - 1; j++)
                for (int i = 1; i < width - 1; i++)
                    if (inside[j * width + i] && shut(i - width / 2, j - height / 2)) inside[j * width + i] = false;
        Ringed.Smoothed(inside, width, height);
        blocks = Blocks(shape, wanted, inside, width, height, random);
        return inside;
    }

    // A block of rock, two tiles across, or two down, or one alone, and never two by two: the top of one so broad goes dark in its middle, and it looks like a well. With two tiles of floor on every side of it, and four to the next.
    static List<int> Blocks(RoomShape shape, int wanted, bool[] inside, int width, int height, Mulberry32 random)
    {
        var blocks = new List<int>();
        for (int k = 0; k < wanted; k++)
            for (int t = 0; t < 12; t++)
            {
                (int wide, int high) = random.Below(5) switch { 0 => (1, 1), 1 or 2 => (1, 2), _ => (2, 1) };
                if (!shape.DeepBlocks) high = 1;
                int x = random.Between(3, Math.Max(3, width - 4 - wide)), y = random.Between(3, Math.Max(3, height - 4 - high));
                bool fits = true;
                for (int j = y - 2; j < y + high + 2 && fits; j++)
                    for (int i = x - 2; i < x + wide + 2 && fits; i++) fits = i > 0 && j > 0 && i < width - 1 && j < height - 1 && inside[j * width + i];
                foreach (int other in blocks) fits &= Math.Max(Math.Abs(other % width - x), Math.Abs(other / width - y)) > 5;
                if (!fits) continue;
                for (int j = y; j < y + high; j++)
                    for (int i = x; i < x + wide; i++) blocks.Add(j * width + i);
                break;
            }
        return blocks;
    }
}
