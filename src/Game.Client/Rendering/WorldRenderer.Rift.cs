// A rift one can look down into (milestone 31; WorldRenderer.cs is the hub). Its tiles are ground that is an edge; what is seen in them is painted here each frame, over the chunk's own picture and under everything that stands: the rock of its far side going down and out of sight, and a land deep under it, which moves only half as fast as one walks, so that it is seen to be far off.
// It is worked out from the tiles alone: whatever lies north of a tile of the rift, a bank or a pillar that has been left standing, has its rock under it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    const int FarAcross = 512, FaceAcross = 128, FaceDown = 96;

    static readonly Lazy<(PixelCanvas Far, PixelCanvas Cloud, PixelCanvas Face, PixelCanvas Fall)> rift = new(() => (PaintFar(), PaintCloud(), PaintFace(), PaintFall()));

    static Rgba Mixed(Rgba a, Rgba b, double share) => new((byte)(a.R + (b.R - a.R) * share), (byte)(a.G + (b.G - a.G) * share), (byte)(a.B + (b.B - a.B) * share), (byte)(a.A + (b.A - a.A) * share));

    // A noise that fits itself round a sheet.
    static double Fitting(double x, double y, int cells, int salt)
    {
        double u = x * cells, v = y * cells;
        (int i, int j) = ((int)Math.Floor(u), (int)Math.Floor(v));
        double f = u - i, g = v - j;
        (f, g) = (f * f * (3 - 2 * f), g * g * (3 - 2 * g));
        double At(int a, int b) => Hash.Hash2(Num.FloorMod(a, cells), Num.FloorMod(b, cells), salt);
        return (At(i, j) * (1 - f) + At(i + 1, j) * f) * (1 - g) + (At(i, j + 1) * (1 - f) + At(i + 1, j + 1) * f) * g;
    }

    // Fields and woods and a river, as small as they are from up here, and the air between lies over them.
    static PixelCanvas PaintFar()
    {
        var sheet = new PixelCanvas(FarAcross, FarAcross);
        Rgba mist = Rgba.Hex("#a4c4cc");
        Rgba[] fields = [Rgba.Hex("#7fa468"), Rgba.Hex("#94b070"), Rgba.Hex("#6b9566"), Rgba.Hex("#b0b678"), Rgba.Hex("#87a862"), Rgba.Hex("#c0b67e")];
        const int cells = 40;
        for (int y = 0; y < FarAcross; y++)
            for (int x = 0; x < FarAcross; x++)
            {
                double u = (x + 0.5) * cells / FarAcross, v = (y + 0.5) * cells / FarAcross;
                (double first, double second, int who) = (9, 9, 0);
                for (int j = (int)v - 2; j <= (int)v + 2; j++)
                    for (int i = (int)u - 2; i <= (int)u + 2; i++)
                    {
                        (int a, int b) = (Num.FloorMod(i, cells), Num.FloorMod(j, cells));
                        double dx = i + 0.2 + 0.6 * Hash.Hash2(a, b, 0x4F01) - u, dy = (j + 0.2 + 0.6 * Hash.Hash2(a, b, 0x4F02) - v) * 1.2, d = Math.Max(Math.Abs(dx * 0.9 + dy * 0.3), Math.Abs(dy * 0.9 - dx * 0.3)) + 0.25 * Math.Sqrt(dx * dx + dy * dy);
                        if (d < first) (second, first, who) = (first, d, a * 97 + b);
                        else if (d < second) second = d;
                    }
                double wood = 0.65 * Fitting(x / (double)FarAcross, y / (double)FarAcross, 9, 0x4F03) + 0.35 * Fitting(x / (double)FarAcross, y / (double)FarAcross, 23, 0x4F04);
                Rgba c = fields[Hash.Below(who, 3, 0x4F05, fields.Length)];
                if (second - first < 0.09) c = Rgba.Hex("#5e8a64");
                if (wood > 0.57)
                {
                    // (Crowns, three pixels across, each light at its upper left.)
                    (int tx, int ty) = ((x + y / 3 % 2 * 2) % 3, y % 3);
                    c = tx == 0 && ty == 0 ? Rgba.Hex("#6c9a70") : tx == 2 && ty == 2 ? Rgba.Hex("#3c6a56") : Rgba.Hex("#4e8060");
                }
                // The river, and its way round the sheet.
                double way = FarAcross * (0.5 + 0.13 * Math.Sin(Math.Tau * y / FarAcross) + 0.05 * Math.Sin(Math.Tau * 3 * y / FarAcross + 1)), off = Math.Abs(x - way + 7 * (Fitting(x / (double)FarAcross, y / (double)FarAcross, 31, 0x4F07) - 0.5));
                if (off < 3.9) c = off < 2.6 ? ((x * 3 + y * 7) % 23 == 0 ? Rgba.Hex("#f4fcfc") : Rgba.Hex("#a8dcec")) : Rgba.Hex("#c8c49c");
                double haze = 0.40 + 0.24 * (Fitting(x / (double)FarAcross, y / (double)FarAcross, 6, 0x4F08) - 0.5);
                sheet.SetPixel(x, y, Mixed(c, mist, haze));
            }
        // Roofs, three or four together.
        for (int k = 0; k < 26; k++)
        {
            (int hx, int hy) = (Hash.Below(k, 1, 0x4F09, FarAcross), Hash.Below(k, 2, 0x4F09, FarAcross));
            for (int n = 0; n < 4; n++)
            {
                (int x, int y) = (hx + Hash.Below(k, n, 0x4F0A, 15) - 7, hy + Hash.Below(k, n, 0x4F0B, 11) - 5);
                for (int j = 0; j < 3; j++) for (int i = 0; i < 4; i++) sheet.SetPixel(Num.FloorMod(x + i, FarAcross), Num.FloorMod(y + j, FarAcross), Mixed(j == 0 ? Rgba.Hex("#d88a68") : j == 1 ? Rgba.Hex("#b8624e") : Rgba.Hex("#efe2c4"), mist, 0.30));
            }
        }
        return sheet;
    }

    // White clouds, flat underneath, a good way down.
    static PixelCanvas PaintCloud()
    {
        var sheet = new PixelCanvas(FarAcross, FarAcross);
        for (int k = 0; k < 15; k++)
        {
            (int cx, int cy) = (Hash.Below(k, 1, 0x4F0C, FarAcross), (k * 34 + Hash.Below(k, 2, 0x4F0C, 20)) % FarAcross);
            for (int n = 0; n < 7; n++)
            {
                double r = 5 + 7 * Hash.Hash2(k, n, 0x4F0D), x0 = cx + (n - 3) * 7.5 + 3 * Hash.Hash2(k, n, 0x4F0E), y0 = cy - r * 0.34 + (n is 0 or 6 ? 2 : 0);
                if (n is 0 or 6) r *= 0.55;
                for (int y = (int)(y0 - r); y <= cy + 1; y++)
                    for (int x = (int)(x0 - r - 2); x <= x0 + r + 2; x++)
                    {
                        double d = ((x - x0) * (x - x0) + (y - y0) * (y - y0) * 1.7) / (r * r);
                        if (d > 1) continue;
                        double light = ((x0 - x) * 0.5 + (y0 - y) * 0.86) / r;
                        Rgba tone = light > 0.28 ? new Rgba(255, 255, 255, 214) : light > -0.22 ? new Rgba(236, 244, 248, 200) : new Rgba(206, 222, 232, 184);
                        (int px, int py) = (Num.FloorMod(x, FarAcross), Num.FloorMod(y, FarAcross));
                        if (sheet.GetPixel(px, py) is { A: > 0 } was && was.G > tone.G) continue;
                        sheet.SetPixel(px, py, tone);
                    }
            }
        }
        return sheet;
    }

    // The rock of the far side: blocks as the game's own rock has them, each with its light along its upper left and a dark seam round it, a ledge with grass on it here and there; smaller the deeper they lie, and six tiles down it is gone in the air.
    static PixelCanvas PaintFace()
    {
        var sheet = new PixelCanvas(FaceAcross, FaceDown);
        Rgba[] rock = [Rgba.Hex("#37323f"), Rgba.Hex("#4b4553"), Rgba.Hex("#605966"), Rgba.Hex("#777079"), Rgba.Hex("#8f888c"), Rgba.Hex("#aaa3a1")], green = [Rgba.Hex("#3f6a36"), Rgba.Hex("#5d8f3c"), Rgba.Hex("#86b04e")];
        Rgba mist = Rgba.Hex("#a4c4cc");
        // How deep a row of the picture lies, in rows of blocks: each is a little lower than the one over it.
        double Row(double y) => 5.4 * Math.Log(1 + y / 46.0) / Math.Log(1 + 96 / 46.0) * 1.9;
        for (int y = 0; y < FaceDown; y++)
            for (int x = 0; x < FaceAcross; x++)
            {
                double v = Row(y) + 0.24 * (Fitting(x / (double)FaceAcross, y / 128.0, 13, 0x4F14) - 0.5);
                int row = (int)Math.Floor(v), across = row < 3 ? 8 : row < 6 ? 11 : 16;
                // Which block, in its row: they are of every breadth, and one row's joints lie over the middles of the next one's.
                double u = (x + 0.5) * across / FaceAcross + 0.5 * (row & 1) + 0.16 * (Fitting(x / (double)FaceAcross, y / 128.0, 21, 0x4F15) - 0.5);
                int i = (int)Math.Floor(u);
                double left = 0.30 * (Hash.Hash2(Num.FloorMod(i, across), row, 0x4F16) - 0.5), right = 1 + 0.30 * (Hash.Hash2(Num.FloorMod(i + 1, across), row, 0x4F16) - 0.5), at = u - i;
                if (at < left) { i--; right = 1 + left; left = 0.30 * (Hash.Hash2(Num.FloorMod(i, across), row, 0x4F16) - 0.5); at += 1; }
                else if (at > right) { i++; at -= 1; left = right - 1; right = 1 + 0.30 * (Hash.Hash2(Num.FloorMod(i + 1, across), row, 0x4F16) - 0.5); }
                double wide = (right - left) * FaceAcross / across, high = 1 / (Row(y + 1) - Row(y)), l = (at - left) * FaceAcross / across, t = (v - row) * high, r = wide - l, b = high - t, own = Hash.Hash2(Num.FloorMod(i, across), row, 0x4F17);
                double edge = Math.Min(Math.Min(l, r), Math.Min(t, b)) - (Math.Min(l, r) < 2.5 && Math.Min(t, b) < 2.5 ? 0.9 : 0);
                double tone = 2.35 + 1.5 * (own - 0.5) + 0.7 * (Fitting(x / (double)FaceAcross, y / 128.0, 31, 0x4F18) - 0.5);
                if (edge < 0.75) tone = 0.35;
                else if (Math.Min(l, t) < 2.1 && Math.Min(l, t) < Math.Min(r, b)) tone += 1.5;
                else if (Math.Min(r, b) < 2.3) tone -= 1.1;
                double far = Math.Clamp((y - 14) / 66.0, 0, 1);
                Rgba c = rock[Math.Clamp((int)Math.Round(tone), 0, rock.Length - 1)];
                // (Grass on the back of a block that stands out.)
                if (own > 0.80 && t < 3.4 - 1.6 * Hash.Hash2(x, row, 0x4F19) && edge >= 0) c = green[t < 1.1 ? 2 : t < 2.2 ? 1 : 0];
                c = Mixed(c, mist, 0.04 + 0.66 * far * (0.5 + 0.5 * far));
                double gone = Math.Clamp((y - 46) / 44.0, 0, 1);
                byte a = (byte)(255 * (1 - gone * gone * (3 - 2 * gone)));
                if (a > 0) sheet.SetPixel(x, y, new Rgba(c.R, c.G, c.B, a));
            }
        return sheet;
    }

    // Water that goes over the edge: white cords of it, and it is blown to dust before it gets there.
    static PixelCanvas PaintFall()
    {
        var sheet = new PixelCanvas(64, 128);
        for (int y = 0; y < 128; y++)
            for (int x = 0; x < 64; x++)
            {
                double cord = Fitting(x / 64.0, 0.3, 16, 0x4F20), broken = Fitting(x / 64.0, y / 128.0, 16, 0x4F21), v = 0.62 * cord + 0.38 * broken;
                Rgba c = v > 0.64 ? new Rgba(248, 254, 255, 240) : v > 0.48 ? new Rgba(190, 230, 244, 232) : v > 0.34 ? new Rgba(126, 190, 222, 226) : new Rgba(78, 146, 192, 214);
                sheet.SetPixel(x, y, c);
            }
        return sheet;
    }

    // Where a brook comes to a rift it does not end in a shore: its last rows run together and go over, with a line of light where they bend.
    void DrawBrinks(in View view, double clock, int tx0, int ty0, int tx1, int ty1)
    {
        int s = view.S;
        for (int y = ty0; y <= ty1; y++)
            for (int x = tx0; x <= tx1; x++)
            {
                if (world.GetTile(TileLayer.Ground, x, y) != Tiles.BrookWater || world.GetTile(TileLayer.Ground, x, y + 1) != Tiles.Rift) continue;
                PixelCanvas fall = rift.Value.Fall;
                (int dx, int dy, int sy) = (view.TileX(x), view.TileY(y), Num.FloorMod((int)(-clock * 40), fall.Height - TS));
                for (int k = 0; k < 3; k++)
                {
                    renderer.Alpha = new[] { 0.34, 0.66, 1 }[k];
                    renderer.DrawImage(fall, Num.FloorMod(x * TS, fall.Width), sy + 3 * k, TS, 3, dx, dy + (7 + 3 * k) * s, TS * s, 3 * s);
                }
                renderer.Alpha = 1;
                renderer.FillRect(dx, dy + 15 * s, TS * s, s, new Rgba(220, 242, 250, 96));
            }
    }

    void DrawRift(in View view, double clock, int tx0, int ty0, int tx1, int ty1)
    {
        int s = view.S;
        for (int y = ty0; y <= ty1; y++)
            for (int x = tx0; x <= tx1; x++)
            {
                if (world.GetTile(TileLayer.Ground, x, y) != Tiles.Rift || world.IsWall(x, y)) continue;
                (PixelCanvas far, PixelCanvas cloud, PixelCanvas face, PixelCanvas fall) = rift.Value;
                (int dx, int dy, int px, int py) = (view.TileX(x), view.TileY(y), x * TS, y * TS);
                void Lay(PixelCanvas sheet, int sx, int sy)
                {
                    // (A piece that runs over the sheet's edge is laid in parts.)
                    (sx, sy) = (Num.FloorMod(sx, sheet.Width), Num.FloorMod(sy, sheet.Height));
                    int w = Math.Min(TS, sheet.Width - sx), h = Math.Min(TS, sheet.Height - sy);
                    renderer.DrawImage(sheet, sx, sy, w, h, dx, dy, w * s, h * s);
                    if (w < TS) renderer.DrawImage(sheet, 0, sy, TS - w, h, dx + w * s, dy, (TS - w) * s, h * s);
                    if (h < TS) renderer.DrawImage(sheet, sx, 0, w, TS - h, dx, dy + h * s, w * s, (TS - h) * s);
                    if (w < TS && h < TS) renderer.DrawImage(sheet, 0, 0, TS - w, TS - h, dx + w * s, dy + h * s, (TS - w) * s, (TS - h) * s);
                }
                double camX = view.CamX / (double)s, camY = view.CamY / (double)s;
                Lay(far, px - (int)Math.Round(camX * 0.52), py - (int)Math.Round(camY * 0.52));
                Lay(cloud, px - (int)Math.Round(camX * 0.34 + clock * 5), py - (int)Math.Round(camY * 0.34));
                int down = 0;
                while (down < FaceDown / TS && world.GetTile(TileLayer.Ground, x, y - down - 1) == Tiles.Rift && !world.IsWall(x, y - down - 1)) down++;
                if (down < FaceDown / TS)
                {
                    renderer.DrawImage(face, Num.FloorMod(px, FaceAcross), down * TS, TS, TS, dx, dy, TS * s, TS * s);
                    ushort over = world.GetTile(TileLayer.Ground, x, y - down - 1);
                    if (over == Tiles.BrookWater)
                    {
                        renderer.Alpha = new[] { 1, 0.94, 0.80, 0.58, 0.34, 0.14 }[down];
                        int roll = (int)(-clock * 92 + down * TS);
                        Lay(fall, px, roll);
                        renderer.Alpha = 1;
                    }
                }
                // Its two sides are seen edge on: the one to our left in its own shade, the one to our right with the light on it.
                if (world.GetTile(TileLayer.Ground, x - 1, y) != Tiles.Rift) for (int k = 0; k < 3; k++) renderer.FillRect(dx + k * s, dy, s, TS * s, new Rgba(52, 50, 66, (byte)(210 - 60 * k)));
                if (world.GetTile(TileLayer.Ground, x + 1, y) != Tiles.Rift) for (int k = 0; k < 2; k++) renderer.FillRect(dx + (TS - 1 - k) * s, dy, s, TS * s, new Rgba(190, 184, 174, (byte)(200 - 80 * k)));
            }
    }
}
