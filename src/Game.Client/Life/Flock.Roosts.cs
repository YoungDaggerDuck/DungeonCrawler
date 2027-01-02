// The trees the meadow's birds sit in (decision 0101; Flock.cs is the hub): the owner's broadleaves and birches within Reach
// of the player on ground under the sky, each with its perches found from its own picture as the film found them: places
// along the top of its crown, within ten pixels of its highest point, nine apart at least. A tree is kept while it is seen,
// and one gone (felled, or left behind) is let go, its birds taking flight from it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Life;

public sealed partial class Flock
{
    readonly Dictionary<(int, int), Roost> roosts = [];
    readonly List<Roost> trees = [];
    readonly List<(int, int)> gone = [];

    /// <summary>The trees near the player now.</summary>
    public IReadOnlyList<Roost> Trees => trees;

    static bool Roosting(ushort kind) => kind is Tiles.LeafTree or Tiles.Birch or Tiles.DeepTree or Tiles.GoldTree or Tiles.AppleTree or Tiles.PearTree or Tiles.PlumTree || Tiles.IsHarvested(kind) && Tiles.Of(kind).Family == "bough";

    void Look(World world)
    {
        foreach (Roost r in roosts.Values) r.Seen = false;
        int ptx = Num.FloorToInt(playerX / TS), pty = Num.FloorToInt(playerY / TS);
        for (int ty = pty - Reach; ty <= pty + Reach; ty++)
            for (int tx = ptx - Reach; tx <= ptx + Reach; tx++)
            {
                if (world.ChunkAt(tx, ty) == null) continue;
                ushort kind = world.GetTile(TileLayer.Object, tx, ty);
                if (!Roosting(kind) || !Tiles.IsSky[world.GetTile(TileLayer.Ground, tx, ty)]) continue;
                if (!roosts.TryGetValue((tx, ty), out Roost? roost)) roosts[(tx, ty)] = roost = Found(kind, tx, ty);
                roost.Seen = true;
            }
        gone.Clear();
        foreach (((int, int) at, Roost r) in roosts)
            if (!r.Seen) gone.Add(at);
        foreach ((int, int) at in gone)
        {
            Roost r = roosts[at];
            roosts.Remove(at);
            foreach (Bird b in birds)
                if (b.Tree == r && b.State == BirdState.Perched) Frighten(b);
                else if (b.ToTree == r && b.State == BirdState.Flying) b.ToTree = null;
        }
        trees.Clear();
        foreach (Roost r in roosts.Values) trees.Add(r);
        trees.Sort(static (a, b) => a.TileY != b.TileY ? a.TileY.CompareTo(b.TileY) : a.TileX.CompareTo(b.TileX));
    }

    // A tree's perches, from its picture as the window draws it on its tile.
    Roost Found(ushort kind, int tx, int ty)
    {
        Picture picture = art.Object(kind, ObjectArt.PictureAt(kind, tx, ty, 0));
        double left = tx * TS + TS / 2 - picture.OriginX, top = (ty + 1) * TS - picture.OriginY;
        int w = picture.Width;
        Span<int> tops = stackalloc int[w];
        int best = int.MaxValue;
        for (int c = 0; c < w; c++)
        {
            tops[c] = -1;
            if (c < 5 || c >= w - 5) continue;
            for (int y = 0; y < picture.Height; y++)
                if (picture.Colour.GetPixel(c, y).A > 0) { tops[c] = y; best = Math.Min(best, y); break; }
        }
        var perches = new List<(double, double)>();
        var taken = new List<int>();
        for (int c = 5; c < w - 5; c++)
        {
            if (tops[c] < 0 || tops[c] > best + 10) continue;
            bool apart = true;
            foreach (int pc in taken) apart &= Math.Abs(c - pc) >= 9;
            if (!apart) continue;
            taken.Add(c);
            perches.Add((left + c, top + tops[c] + 1));
        }
        // Where a leaf may fall from: a green pixel of the crown every third across and down, in its upper three quarters.
        var leaves = new List<(double, double, Rgba)>();
        for (int y = 1; y < picture.Height * 3 / 4; y += 3)
            for (int x = 1; x < w; x += 3)
            {
                Rgba c = picture.Colour.GetPixel(x, y);
                if (c.A == 255 && c.G > c.R + 10 && c.G > c.B) leaves.Add((left + x, (ty + 1) * TS - (top + y), c));
            }
        return new Roost
        {
            TileX = tx, TileY = ty, Foot = (ty + 1) * TS, MiddleX = tx * TS + TS / 2, Perches = [.. perches],
            Taken = new Bird?[perches.Count], Leaves = [.. leaves],
        };
    }

    // How many of a tree's perches are free for a bird (its own counted free), and how many birds are in it but it.
    static int Free(Roost r, Bird bird)
    {
        int n = 0;
        foreach (Bird? b in r.Taken) if (b == null || b == bird) n++;
        return n;
    }

    static int Others(Roost r, Bird bird, Bird? mate)
    {
        int n = 0;
        foreach (Bird? b in r.Taken) if (b != null && b != bird && b != mate) n++;
        return n;
    }

    // A free perch of a tree, drawn.
    int FreePerch(Roost r, Bird bird, int besides = -1)
    {
        int count = 0;
        for (int i = 0; i < r.Taken.Length; i++) if ((r.Taken[i] == null || r.Taken[i] == bird) && i != besides) count++;
        if (count == 0) return -1;
        int pick = random.Below(count);
        for (int i = 0; i < r.Taken.Length; i++)
            if ((r.Taken[i] == null || r.Taken[i] == bird) && i != besides && pick-- == 0) return i;
        return -1;
    }
}
