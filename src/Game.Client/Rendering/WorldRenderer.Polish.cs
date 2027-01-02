// Floors so smooth that what stands on them is seen in them (decision 0183): marble, and deeprock, which its own weight has polished. WorldRenderer.cs is the hub; what is seen of a thing is Art/Mirror.cs's.
//
// Reflections are laid on the ground with the shadows, before the walls and before the light: so a wall hides what would reach behind it, and the dark lies on them as on the floor they are in. Each is laid tile by tile, where the tile is of such a floor and nothing lies
// over it. The front of a wall is seen in marble too, but that is still, and painted with the ground (TerrainPainter.Polish.cs).
//
// And on marble tiny glints come and go (the owner, of bars of light that were tried: "the light stripes are not very fitting"): a small star here and there, or a pixel or two, each at a moment of its own by the clock, its place and where one stands, so that they
// are quicker while one walks. Nothing of it is kept.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    // One glint to so many pixels across and down, in so many squares of a hundred; how long it is from one to the next at a place, in seconds, for how much of that it is there; and how far one walks for as much as that.
    const int GlintAcross = 54, GlintDown = 42, GlintShare = 74;
    const double GlintEvery = 5, GlintLasts = 0.42, GlintWalk = 260;

    /// <summary>Reflections laid in the last frame, and glints: for tests to read.</summary>
    public int MirroredDrawn { get; private set; }
    public int GlintsDrawn { get; private set; }

    // 0 for a floor in which nothing is seen, 1 for marble, 2 for deeprock, 3 for the ice of a pond.
    int PolishOf(int x, int y)
    {
        ushort ground = world.GetTile(TileLayer.Ground, x, y);
        if (!Tiles.IsMarble(ground) && ground is not (Tiles.DeeprockGround or Tiles.PondIce)) return 0;
        return world.IsWall(x, y) || world.GetTile(TileLayer.Floor, x, y) != Tiles.None ? 0 : ground == Tiles.DeeprockGround ? 2 : ground == Tiles.PondIce ? 3 : 1;
    }

    void DrawPolish(in View view, double clock, ReadOnlySpan<Mover> movers, int tx0, int ty0, int tx1, int ty1)
    {
        (MirroredDrawn, GlintsDrawn) = (0, 0);
        bool any = false;
        for (int y = ty0; y <= ty1 && !any; y += 2)
            for (int x = tx0; x <= tx1 && !any; x += 2) any = PolishOf(x, y) != 0;
        if (!any) return;
        int s = view.S;
        foreach (Stander stander in standers)
            Reflect(view, stander.Picture.Colour, stander.Dx, stander.Dy, 0, stander.Tile.X, stander.Tile.Y);
        foreach (Mover mover in movers)
        {
            if (mover.Broad || mover.Sunk > 0 || mover.Depth != 0 || mover.Seen > 0 && mover.Order != PlayerOrder) continue;
            int x = Num.FloorToInt(mover.X / TS), y = Num.FloorToInt((mover.Y - 1) / TS);
            Reflect(view, mover.Picture, view.MoverX(mover.X) - mover.OriginX * s, view.MoverY(mover.Y) - mover.OriginY * s, mover.H, x, y);
        }
        DrawGlints(view, clock);
    }

    // What the floor shows of a picture whose foot is on a tile, as high over it as is said.
    void Reflect(in View view, PixelCanvas picture, double dx, double dy, double high, int tx, int ty)
    {
        int polish = PolishOf(tx, ty);
        if (polish == 0) polish = PolishOf(tx, ty + 1);
        if (polish == 0 || art.Mirrored(picture, polish) is not { } mirror) return;
        int s = view.S, wide = mirror.Picture.Width, tall = mirror.Picture.Height;
        double left = dx + mirror.Left * s, top = dy + (mirror.Foot + 1 + Math.Round(high)) * s;
        if (left >= view.Width || top >= view.Height || left + wide * s <= 0 || top + tall * s <= 0) return;
        // Tile by tile, by whole art pixels of the world.
        int wx0 = (int)Math.Round((left + view.CamX) / s), wy0 = (int)Math.Round((top + view.CamY) / s);
        for (int y = Num.FloorDiv(wy0, TS); y <= Num.FloorDiv(wy0 + tall - 1, TS); y++)
            for (int x = Num.FloorDiv(wx0, TS); x <= Num.FloorDiv(wx0 + wide - 1, TS); x++)
            {
                if (PolishOf(x, y) == 0) continue;
                int from = Math.Max(wx0, x * TS), to = Math.Min(wx0 + wide, (x + 1) * TS), up = Math.Max(wy0, y * TS), down = Math.Min(wy0 + tall, (y + 1) * TS);
                if (polish != 3)
                {
                    renderer.DrawImage(mirror.Picture, from - wx0, up - wy0, to - from, down - up, left + (from - wx0) * s, top + (up - wy0) * s, (to - from) * s, (down - up) * s);
                    continue;
                }
                // On ice, a row at a time where snow lies on it: nothing is seen in that.
                PlainLook ice = TerrainLooks.Ground(Tiles.PondIce).Plain!;
                for (int row = up; row < down; row++)
                    for (int at = from; at < to; at++)
                    {
                        if (ice.SnowAt(at, row)) continue;
                        int end = at + 1, rows = 1;
                        while (end < to && !ice.SnowAt(end, row)) end++;
                        // (As many rows at once as are ice from side to side.)
                        if (at == from && end == to)
                        {
                            while (row + rows < down && Clear(ice, from, to, row + rows)) rows++;
                        }
                        renderer.DrawImage(mirror.Picture, at - wx0, row - wy0, end - at, rows, left + (at - wx0) * s, top + (row - wy0) * s, (end - at) * s, rows * s);
                        at = end;
                        if (rows > 1) row += rows - 1;
                    }
            }
        MirroredDrawn++;
    }

    static bool Clear(PlainLook ice, int from, int to, int row)
    {
        for (int x = from; x < to; x++) if (ice.SnowAt(x, row)) return false;
        return true;
    }

    void DrawGlints(in View view, double clock)
    {
        double at = clock / GlintEvery + (view.Left + view.Right + view.Top + view.Bottom) / 2 / GlintWalk;
        for (int j = Num.FloorToInt(view.Top / GlintDown) - 1; j <= Num.FloorToInt(view.Bottom / GlintDown) + 1; j++)
            for (int i = Num.FloorToInt(view.Left / GlintAcross) - 1; i <= Num.FloorToInt(view.Right / GlintAcross) + 1; i++)
            {
                if (Hash.Below(i, j, 0x6A05, 100) >= GlintShare) continue;
                int px = (int)((i + 0.12 + 0.76 * Hash.Hash2(i, j, 0x6A01)) * GlintAcross), py = (int)((j + 0.12 + 0.76 * Hash.Hash2(i, j, 0x6A02)) * GlintDown);
                for (int k = 0; k < 3; k++)
                {
                    if (k > 0 && Hash.Hash2(i, j, 0x6A14 + k) >= (k == 1 ? 0.6 : 0.4)) continue;
                    double z = at * (Hash.Hash2(i, j, 0x6A20 + k) < 0.4 ? 2 : 1) + Hash.Hash2(i, j, 0x6A24 + k);
                    z -= Math.Floor(z);
                    if (z >= GlintLasts) continue;
                    int full = k == 0 ? 1 + (Hash.Hash2(i, j, 0x6A18) < 0.5 ? 1 : 0) : 0, arm = Math.Min(full, (int)Math.Floor((full + 1) * Math.Sin(Math.PI * z / GlintLasts) - 0.01));
                    if (arm < 0) continue;
                    int gx = px + (k == 0 ? 0 : (int)Math.Floor((Hash.Hash2(i, j, 0x6A10 + k) - 0.5) * 24)), gy = py + (k == 0 ? 0 : (int)Math.Floor((Hash.Hash2(i, j, 0x6A12 + k) - 0.5) * 16));
                    Star(view, gx, gy, arm);
                }
            }
    }

    // A pixel, or a cross of one or two to each side, its ends fainter; where the floor is marble.
    void Star(in View view, int x, int y, int arm)
    {
        ushort ground = world.GetTile(TileLayer.Ground, Num.FloorDiv(x, TS), Num.FloorDiv(y, TS));
        if (!Tiles.IsMarble(ground)) return;
        Rgba white = TerrainLooks.Ground(ground).Plain!.Brightest;
        bool drawn = false;
        for (int k = -arm; k <= arm; k++)
            for (int way = 0; way < (k == 0 ? 1 : 2); way++)
            {
                (int px, int py) = way == 0 ? (x + k, y) : (x, y + k);
                if (PolishOf(Num.FloorDiv(px, TS), Num.FloorDiv(py, TS)) != 1) continue;
                renderer.FillRect(view.TileX(0) + px * view.S, view.TileY(0) + py * view.S, view.S, view.S, Math.Abs(k) == 2 ? white.WithAlpha(140) : white);
                drawn = true;
            }
        if (drawn) GlintsDrawn++;
    }
}
