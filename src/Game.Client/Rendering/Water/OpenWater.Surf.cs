// A sea and its shore (decision 0130, tools/mockups/cove.py; OpenWater.cs is the hub). The shore follows the tiles, never more than about three pixels off them, its corners round (tools/mockups/lively.py, `tiled`), so that the game can say of
// every tile what it is. Over it the sea breathes: a wave comes up the sand in two seconds, about a tile at the most, and runs back in four; a second, lower one comes between. Where one has been the sand is wet and dries from the top.
// Farther out lines of foam roll in, and fall in on the shallows: all the foam of it is spent toward the sand (decision 0166), as an open sea's is (Rendering/Sea/OpenSea.Surf.cs). A wave carries a lace of foam up the sand that opens and is gone.
//
// How far the sea is up the sand is by the place along the shore, which runs across; feet go by the tiles still. All of it is by the clock, but for how wet the sand is.

using System.Numerics;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    /// <summary>How far up its shore a sea is ever seen, in pixels; and how many tiles north of its own it so draws.</summary>
    const int Highest = 26, ShoreTiles = 2;

    const double WaveEvery = 6.6;
    static readonly Vector4 FoamPale = new(214, 240, 232, 0), Foam = new(255, 255, 250, 0), FoamFilm = new(188, 226, 212, 0), Crest = new(150, 214, 200, 0);

    // For a sea: how far each pixel lies in the water, above 0, or up the land, below; and for each column how far up the sand it stands, how long since it was at its highest (0 to 1), and how far up it is wet.
    float[] coast = [];
    float[] stands = [], ages = [], wetTo = [];

    // The two lines of foam that roll in, by the column: where, how tall, how far on.
    readonly float[][] rolls = [[], []], talls = [[], []];
    readonly float[] going = new float[2];
    double surfTo = double.NaN;

    /// <summary>How far up the sand a sea stands at a place along it, at a moment, in pixels past its shore; the client's own creatures keep out of it.</summary>
    public float Reaches(double x) => stands.Length == 0 ? 0 : stands[Math.Clamp((int)x - Left, 0, Wide - 1)];

    /// <summary>How far a place lies up the land from a sea, in pixels, or below 0 out in it; far for a place it does not reach.</summary>
    public float Up(double x, double y)
    {
        int px = (int)Math.Floor(x) - Left, py = (int)Math.Floor(y) - Top;
        return coast.Length > 0 && (uint)px < (uint)Wide && (uint)py < (uint)High ? -coast[py * Wide + px] : 400;
    }

    // The shore: the tiles as a soft picture, a rock taken for what it stands by, and the line where it is half; then how far each pixel lies from that.
    void Coast()
    {
        const int reach = 12;
        const double soft = 4.6;
        var tiles = new sbyte[TilesWide * TilesHigh];
        for (int k = 0; k < tiles.Length; k++)
        {
            int tx = TileX + k % TilesWide, ty = TileY + k / TilesWide;
            tiles[k] = world.IsWall(tx, ty) ? (sbyte)-1 : TerrainPainter.WaterUnder(world.GetTile(TileLayer.Ground, tx, ty)) == Kind ? (sbyte)1 : (sbyte)0;
        }
        for (bool more = true; more;)
        {
            more = false;
            for (int k = 0; k < tiles.Length; k++)
            {
                if (tiles[k] >= 0) continue;
                int x = k % TilesWide, y = k / TilesWide, by = -1;
                if (x > 0 && tiles[k - 1] is 0 or 1) by = tiles[k - 1];
                else if (x < TilesWide - 1 && tiles[k + 1] is 0 or 1) by = tiles[k + 1];
                else if (y > 0 && tiles[k - TilesWide] is 0 or 1) by = tiles[k - TilesWide];
                else if (y < TilesHigh - 1 && tiles[k + TilesWide] is 0 or 1) by = tiles[k + TilesWide];
                if (by < 0) continue;
                (tiles[k], more) = ((sbyte)(by + 2), true);
            }
            for (int k = 0; k < tiles.Length; k++) if (tiles[k] > 1) tiles[k] -= 2;
        }
        var weights = new float[2 * reach + 1];
        float all = 0;
        for (int k = -reach; k <= reach; k++) all += weights[k + reach] = (float)Math.Exp(-k * k / (2 * soft * soft));
        for (int k = 0; k < weights.Length; k++) weights[k] /= all;
        var across = new float[TilesHigh * Wide];
        for (int ty = 0; ty < TilesHigh; ty++)
            for (int x = 0; x < Wide; x++)
                for (int k = -reach; k <= reach; k++) across[ty * Wide + x] += weights[k + reach] * Math.Max((sbyte)0, tiles[ty * TilesWide + Math.Clamp(x + k, 0, Wide - 1) / TS]);
        coast = new float[Wide * High];
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++)
            {
                float g = 0;
                for (int k = -reach; k <= reach; k++) g += weights[k + reach] * across[Math.Clamp(y + k, 0, High - 1) / TS * Wide + x];
                bool sea = g > 0.02f && (g > 0.98f || g + 0.34 * (Field(Left + x, Top + y, 14, 75) - 0.5) + 0.16 * (Field(Left + x, Top + y, 5, 76) - 0.5) > 0.5);
                water[y * Wide + x] = sea;
                (far[y * Wide + x], coast[y * Wide + x]) = sea ? (400, 0) : (0, 400);
            }
        Chamfer(far);
        Chamfer(coast);
        for (int k = 0; k < coast.Length; k++) coast[k] = water[k] ? far[k] - 0.4f : 0.4f - coast[k];
        (stands, ages, wetTo) = (new float[Wide], new float[Wide], new float[Wide]);
        for (int k = 0; k < 2; k++) (rolls[k], talls[k]) = (new float[Wide], new float[Wide]);
    }

    // Where the waves are along the part of the shore in view at a moment.
    void Swell(double t)
    {
        double dt = double.IsNaN(surfTo) || t - surfTo is < 0 or > 5 ? 5 : t - surfTo;
        surfTo = t;
        for (int k = 0; k < 2; k++)
        {
            (double off, double tall, int seed) = k == 0 ? (0.0, 15.0, 0) : (0.52, 8.0, 7);
            for (int x = ax; x < bx; x++)
            {
                double wx = Left + x, p = t / WaveEvery + off + 0.10 * Math.Sin(wx / 120 + seed) + 0.05 * Math.Sin(wx / 47 + 2 + seed), n = Math.Floor(p), u = p - n;
                double high = tall * (0.72 + 0.34 * Math.Sin(wx / 58 + n * 2.1 + seed) * Math.Sin(wx / 143 + n));
                float up = (float)((u < 0.32 ? Math.Sin(u / 0.32 * Math.PI / 2) : 0.5 + 0.5 * Math.Cos((u - 0.32) / 0.68 * Math.PI)) * high - 3);
                if (k == 0 || up > stands[x]) (stands[x], ages[x]) = (up, (float)u);
                double go = Math.Clamp((u - 0.42) / 0.58, 0, 1), along = 0.65 * Field(wx + 300 * n, 9, 60, 11 + seed) + 0.35 * Field(wx + 300 * n, 9, 21, 12 + seed);
                talls[k][x] = go is <= 0.02 or >= 0.995 ? 0 : (float)(Math.Clamp((along - 0.60 + 0.36 * Smooth(0.05, 0.75, go)) / 0.16, 0, 1) * (0.35 + 0.65 * Smooth(0.10, 0.70, go)));
                rolls[k][x] = (float)(62 * Math.Pow(1 - go, 1.15) + 2 + 6 * Math.Sin(wx / 44 + seed) + 7 * (Field(wx, 40 * seed + 3, 26, 17) - 0.5) + 2.2 * (Field(wx + 6 * t, 3, 6, 18) - 0.5));
            }
        }
        for (int x = ax; x < bx; x++) wetTo[x] = Math.Max(stands[x], wetTo[x] - (float)(0.8 * dt));
    }

    static double Smooth(double a, double b, double x)
    {
        x = Math.Clamp((x - a) / (b - a), 0, 1);
        return x * x * (3 - 2 * x);
    }

    // A pixel of the land by a sea: wet, or under the thin of a wave; what is laid over the ground's own there.
    uint Land(int x, int y, int i, float t)
    {
        float up = -coast[i], stand = stands[x];
        if (up > Highest) return 0;
        if (up >= stand)
        {
            float top = wetTo[x] + 2 + 1.5f * MathF.Sin((Left + x) / 5f) - up;
            if (top <= 0) return 0;
            float shine = up < stand + 12 ? Math.Clamp((ages[x] - 0.30f) * 5, 0, 1) * Math.Clamp((1 - ages[x]) * 6, 0, 1) : 0;
            return Mixed(new Vector4(30 * shine, 40 * shine, 26 + 30 * shine, 0), top < 2 ? 0.12f : top < 5 ? 0.21f : 0.30f);
        }
        Vector4 c = under[i];
        float covers = 0.50f + 0.35f * Math.Min(1, (stand - up) / 12);
        Foamed(ref c, ref covers, x, y, i, t);
        return Mixed(c, covers);
    }

    static uint Mixed(Vector4 c, float covers)
    {
        c = Vector4.Clamp(c, Vector4.Zero, new Vector4(255)) * covers;
        return (uint)c.X | ((uint)c.Y << 8) | ((uint)c.Z << 16) | ((uint)(255 * covers) << 24);
    }

    // Where a line of foam falls in as it nears the sand, in pixels from it: whole farther out than the one, and nothing of it nearer than the other.
    const float DiesFrom = 42, DiesTo = 4;

    // The foam over a pixel of a sea or of the thin of a wave: spent toward the sand, faint at the water's edge (decision 0166).
    void Foamed(ref Vector4 c, ref float covers, int x, int y, int i, float t)
    {
        float s = coast[i], back = stands[x] + s, age = ages[x], spent = Math.Min(age * (1 / 0.32f), 1);
        if (s > 90) return;
        int wx = Left + x, wy = Top + y, roll = (int)(wy + stands[x] * 0.7f);
        float lace = 99;
        if (back < 32 || talls[0][x] > 0 || talls[1][x] > 0)
        {
            float a = Noises[(roll & 255) * 256 + (wx & 255)] / 255f - 0.5f, b = Noises[((roll + 91) & 255) * 256 + ((wx + 57) & 255)] / 255f - 0.5f, wide = Broader[((int)(roll * 1.8f) & 255) * 256 + (wx & 255)] / 255f;
            lace = Laces[((int)(roll + 13 * a) & 255) * 256 + ((int)(wx + 15 * b) & 255)] / 8f + 9 * Math.Clamp((0.50f - wide) / 0.14f, 0, 1);
        }
        if (back is >= 0 and < 9) c = Vector4.Lerp(c, FoamFilm, 0.30f * (1 - back / 14));
        if (back > 0 && back < 32 && age < 0.80f)
        {
            float fore = Math.Min(back / 11, 1), aft = Math.Min((32 - back) / 15, 1);
            if (lace < 2.1f * (0.38f + 0.62f * fore) * aft * Math.Min(1.12f - age * 1.4f, 1)) Foams(ref c, ref covers, FoamPale, (0.34f + 0.48f * fore) * (1 - 0.25f * spent));
        }
        for (int k = 0; k < 2 && s > DiesTo; k++)
        {
            float tall = talls[k][x];
            if (tall <= 0.05f) continue;
            float z = s - rolls[k][x];
            if (z is < -4 or > 12) continue;
            float n = Noises[((40 * k + 17) & 255) * 256 + ((int)(wx + 9 * t) & 255)] / 255f, near = Math.Clamp((s - DiesTo) / (DiesFrom - DiesTo), 0, 1), left = near * near * (3 - 2 * near), stand = tall * left, web = Math.Min(near * 2.4f, 1);
            if (z < -0.6f) c *= 1 - 0.14f * web * web;
            else if (Math.Abs(z) < 0.35f + 1.25f * stand * (0.55f + 0.9f * n) && stand > 0.08f + 0.30f * n)
                c = Vector4.Lerp(c, Vector4.Lerp(FoamPale, Foam, Math.Clamp((stand - 0.22f) / 0.33f, 0, 1)), Math.Min(0.42f + 1.05f * stand, 1));
            else if (z >= 0 && z < 7 * stand + 1.5f) c = Vector4.Lerp(c, Crest, 0.20f * web);
            if (z > 1 && lace < 1.5f * tall * web * (1.7f - 0.7f * left) * (1 - z / 12)) c = Vector4.Lerp(c, FoamPale, 0.40f + 0.60f * web);
        }
        if (back is < 0 or >= 2.4f) return;
        float lip = Noises[((int)(wy * 0.4f + t * 2) & 255) * 256 + (wx & 255)] / 255f;
        if (age < 0.36f)
        {
            if (back < 1 + lip * (1 - spent) && lip > 0.24f + 0.20f * spent) Foams(ref c, ref covers, Foam, 0.72f - 0.40f * spent);
        }
        else if (back < 0.9f && lip > 0.42f) Foams(ref c, ref covers, FoamPale, 0.45f * (1 - age));
    }

    // Foam of a tone over a pixel, so much of it: the thin of a wave on the sand is laid over the ground by at least as much.
    static void Foams(ref Vector4 c, ref float covers, Vector4 tone, float much)
    {
        c = Vector4.Lerp(c, tone, much);
        covers = Math.Max(covers, much);
    }

    // Sheets that fit themselves on every side, 256 pixels across: soft chance of two breadths; and the lace of foam, how far a pixel lies from the seam between two cells, in eighths. And the long waves that come in, how they lean.
    // An open sea's waves and foam are of the same sheets (Rendering/Sea/OpenSea.cs).
    internal static readonly byte[] Noises = MakeNoise(28, 0x5D1), Broader = MakeNoise(12, 0x5D2), Laces = MakeLace();
    internal static readonly float[] Rollers = MakeRollers();

    internal static byte[] MakeNoise(int cells, int salt)
    {
        var sheet = new byte[256 * 256];
        for (int k = 0; k < sheet.Length; k++) sheet[k] = (byte)(255 * Fitted(k % 256, k / 256, cells, 256.0 / cells, salt));
        return sheet;
    }

    static byte[] MakeLace()
    {
        // A cell of 14 pixels has a point somewhere in it; the two nearest of those round a pixel say where the seams are.
        const int cells = 18;
        const double cell = 256.0 / cells;
        var sheet = new byte[256 * 256];
        for (int y = 0; y < 256; y++)
            for (int x = 0; x < 256; x++)
            {
                int cx = (int)(x / cell), cy = (int)(y / cell);
                double one = 1e9, two = 1e9;
                for (int j = cy - 2; j <= cy + 2; j++)
                    for (int i = cx - 2; i <= cx + 2; i++)
                    {
                        int a = (i + cells) % cells, b = (j + cells) % cells;
                        double dx = (i + Engine.Hash.Hash2(a, b, 0x5D3)) * cell - x, dy = ((j + Engine.Hash.Hash2(a, b, 0x5D4)) * cell - y) * 1.5, d = Math.Sqrt(dx * dx + dy * dy);
                        if (d < one) (one, two) = (d, one);
                        else if (d < two) two = d;
                    }
                sheet[y * 256 + x] = (byte)Math.Min(255, 8 * (two - one));
            }
        return sheet;
    }

    static float[] MakeRollers()
    {
        var high = new double[256 * 256];
        for (int k = 0; k < high.Length; k++) high[k] = 0.7 * Uneven(k % 256, k / 256, 4, 11, 0x5D5) + 0.3 * Uneven(k % 256, k / 256, 7, 18, 0x5D6);
        var sheet = new float[256 * 256];
        for (int k = 0; k < sheet.Length; k++) sheet[k] = (float)(high[(k + 256) & 65535] - high[(k - 256) & 65535]) * 9;
        return sheet;

        // Soft chance, its cells wide and low, as waves are that come in to a shore.
        static double Uneven(int x, int y, int acrossCells, int downCells, int salt)
        {
            double u = x * acrossCells / 256.0, v = y * downCells / 256.0;
            int i = (int)u, j = (int)v;
            (u, v) = (u - i, v - j);
            (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
            double At(int a, int b) => Engine.Hash.Hash2(a % acrossCells, b % downCells, salt);
            return (At(i, j) + (At(i + 1, j) - At(i, j)) * u) * (1 - v) + (At(i, j + 1) + (At(i + 1, j + 1) - At(i, j + 1)) * u) * v;
        }
    }
}
