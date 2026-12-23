// The water of a Starwell as it is drawn (decision 0125; the look is tools/mockups/wonder_starwell.py and water.py, the owner's choice, and then their word: "much slower ripples - more aesthetic"). It is a sheet of dark water, so still
// that the lights of the roof lie in it, with a drift of violet and teal across it; and its surface is a real one: waves run out on it, slowly, from whatever touches it or moves through it, cross each other and are thrown back by the shore.
//
//   StarPool.cs           which pixels are its water, what is always seen in it, and where its lights lie
//   StarPool.Surface.cs   the waves, and the chop
//   StarPool.Paint.cs     a frame of it: what lies under it, bent by its slopes, and the glints on them
//
// Its shore is the terrain painter's (a sunken water's, TerrainPainter.Sunken.cs), so its outline is as natural as any pond's; what is always seen in it begins with what the painter painted there: the stones of its banks going down.
// It is drawn over that in two pictures: one with the ground, lit as the ground is, and one after the light, as strong at each pixel as that pixel shines of itself.
//
// It is the client's alone: nothing here is saved, hashed or decides anything. It is made once for a well that comes near, a row of its tiles a frame, and kept while it is near; a frame of it makes nothing new.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class StarPool
{
    const int TS = World.TS;

    // Its deep, dark to light; the violet and teal that drift in it; and its lines of light, from faint to white.
    static readonly Vector4[] Deep = Tones("#03050f", "#060b20", "#0a1431", "#10264f", "#1a427a", "#3580b4", "#86d4ea", "#f0ffff");
    static readonly Vector4[] Mist = Tones("#0a0a26", "#120f34", "#1f1848", "#18325e", "#1f5874");
    static readonly Vector4[] Line = Tones("#0a1a2c", "#3a7fae", "#8fd6ee", "#f4ffff");
    static readonly Vector4[] Star = [new(150, 220, 255, 0), new(232, 244, 255, 0), new(184, 164, 255, 0), new(140, 255, 232, 0), new(255, 226, 178, 0)];

    static Vector4[] Tones(params string[] hex) => [.. hex.Select(h => Rgba.Hex(h)).Select(c => new Vector4(c.R, c.G, c.B, 0))];

    /// <summary>How much of itself still water shines: the dark never quite dims it.</summary>
    const float Shines = 0.26f;

    /// <summary>The tile of its middle.</summary>
    public int HomeX { get; }
    public int HomeY { get; }

    /// <summary>Where its pictures lie, in the world's art pixels, and how large they are.</summary>
    public int Left { get; }
    public int Top { get; }
    public int Wide { get; }
    public int High { get; }

    /// <summary>The picture that lies with the ground, and the one that is laid after the light.</summary>
    public PixelCanvas Under { get; }
    public PixelCanvas Over { get; }

    // Which pixels are water; what is always seen at each, its fourth number how much it shines.
    readonly bool[] water;
    readonly Vector4[] floor;

    // The roof's lights: a pixel each, how bright, of which tone.
    (int X, int Y, float Bright, byte Tone)[] stars = [];

    readonly World world;

    StarPool(World world, int homeX, int homeY, int x0, int y0, int x1, int y1)
    {
        this.world = world;
        (HomeX, HomeY) = (homeX, homeY);
        (Left, Top, Wide, High) = (x0 * TS, y0 * TS, (x1 - x0 + 1) * TS, (y1 - y0 + 1) * TS);
        (Under, Over) = (new PixelCanvas(Wide, High), new PixelCanvas(Wide, High));
        water = new bool[Wide * High];
        floor = new Vector4[Wide * High];
        band = new float[Wide * High];
    }

    // How far it has been made: a row of its tiles at a time, so that a frame as it comes near is not held up; and where the night's band lies, until its lights are laid.
    int rowsMade;
    float[]? band;

    /// <summary>True once it is whole, and may be drawn.</summary>
    public bool Ready => band == null;

    /// <summary>Makes the next row of its tiles, and after the last its lights. A well is found well before it is seen, so that it is whole by then.</summary>
    public void Make()
    {
        if (band == null) return;
        int x0 = Left / TS, y0 = Top / TS, x1 = x0 + Wide / TS - 1, ty = y0 + rowsMade;
        if (rowsMade == High / TS)
        {
            LayLights(band);
            sheet = new DeepWater(Wide, High, (x, y) => water[y * Cell * Wide + x * Cell] && water[(y * Cell + 1) * Wide + x * Cell + 1]);
            band = null;
            Under.Edit().Clear();
            return;
        }
        rowsMade++;
        TerrainPainter.PaintGround(world, Under, x0, y0, x0, ty, x1, ty);
        ReadOnlySpan<uint> painted = Under.Pixels;
        Span<bool> tile = stackalloc bool[TS * TS];
        for (int tx = x0; tx <= x1; tx++)
        {
            // The far bank's face, over the water, is the ground's own: water begins under it.
            TerrainPainter.SunkenWater(world, tx, ty, tile);
            for (int k = 0; k < tile.Length; k++) water[((ty - y0) * TS + k / TS) * Wide + (tx - x0) * TS + k % TS] = tile[k];
        }
        (double mx, double my) = ((HomeX + 0.5) * TS - Left, (HomeY + 0.5) * TS - Top);
        for (int y = (ty - y0) * TS; y < (ty - y0 + 1) * TS; y++)
            for (int x = 0; x < Wide; x++)
            {
                int i = y * Wide + x;
                if (!water[i]) continue;
                Rgba c = Rgba.Unpack(painted[i]);
                var tone = new Vector4(c.R, c.G, c.B, Shines);
                // A band lies across it as one lies across the night, brighter with lights and with a drift of colour in it.
                int wx = Left + x, wy = Top + y;
                double across = ((x - mx) * 0.42 + (y - my) * 0.9 + 30 * Math.Sin((x - mx) / 60)) / 40, here = Math.Exp(-across * across), wide = here * 0.86 + 0.40 * Field(wx, wy * 1.3, 90, 6);
                band[i] = (float)here;
                // By the bank its stones are seen, and no drift.
                if (wide > 0.28 && c.B < 48)
                {
                    double cloud = wide * (Field(wx, wy * 1.2, 30, 7) * 0.7 + Field(wx, wy * 1.2, 12, 8) * 0.5);
                    Vector4? drift = cloud > 0.62 ? Mist[Field(wx, wy, 70, 9) > 0.5 ? 2 : 4] : cloud > 0.48 ? Mist[Field(wx, wy, 70, 9) > 0.5 ? 2 : 3] : cloud > 0.34 ? Mist[1] * 0.9f : null;
                    if (drift is { } d) tone = d with { W = Shines };
                }
                floor[i] = tone;
            }
    }

    // The roof's lights: about one to each eighty pixels, thicker along the band, most of them faint.
    void LayLights(float[] band)
    {
        double all = 0;
        int open = 0;
        for (int i = 0; i < band.Length; i++)
        {
            if (!water[i]) continue;
            open++;
            all += 0.22 + band[i] * 1.7;
        }
        var chance = new Mulberry32(Hash.Bits(HomeX, HomeY, 0x57A2));
        var found = new List<(int, int, float, byte)>();
        double each = all / Math.Max(1, open / 78), due = each * chance.Between(0.0, 1.0);
        for (int i = 0; i < band.Length; i++)
        {
            if (!water[i]) continue;
            due -= 0.22 + band[i] * 1.7;
            if (due > 0) continue;
            due += each * chance.Between(0.35, 1.65);
            // Moved off its row a little, so that they lie in no lines.
            int sx = i % Wide + chance.Below(23) - 11, sy = i / Wide + chance.Below(23) - 11;
            double bright = Math.Pow(chance.Between(0.0, 1.0), 2.3) * 0.95 + 0.10, tone = chance.Between(0.0, 1.0);
            if (sx < 0 || sy < 0 || sx >= Wide || sy >= High || !water[sy * Wide + sx]) continue;
            found.Add((sx, sy, (float)bright, (byte)(tone < 0.38 ? 0 : tone < 0.68 ? 1 : tone < 0.81 ? 2 : tone < 0.94 ? 3 : 4)));
        }
        stars = [.. found];
    }

    /// <summary>The pool whose middle is at a tile, or nothing if its water is not in the world yet.</summary>
    public static StarPool? Of(World world, int homeX, int homeY)
    {
        const int reach = Sim.Starwell.Reach + 4;
        (int x0, int y0, int x1, int y1) = (homeX, homeY, homeX, homeY);
        for (int y = homeY - reach; y <= homeY + reach; y++)
            for (int x = homeX - reach; x <= homeX + reach; x++)
            {
                if (world.ChunkAt(x, y) == null) return null;
                if (Tiles.IsStarWater(world.GetTile(TileLayer.Ground, x, y))) (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
            }
        return new StarPool(world, homeX, homeY, x0, y0, x1, y1);
    }

    /// <summary>True for a place that is its water, in the world's art pixels.</summary>
    public bool Wet(double x, double y)
    {
        int px = (int)Math.Floor(x) - Left, py = (int)Math.Floor(y) - Top;
        return (uint)px < (uint)Wide && (uint)py < (uint)High && water[py * Wide + px];
    }

    // Soft chance over the ground, from 0 to 1, a cell of so many pixels.
    static double Field(double x, double y, double cell, int salt)
    {
        (x, y) = (x / cell, y / cell);
        int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
        double u = x - ix, v = y - iy;
        (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
        double a = Hash.Hash2(ix, iy, 0x5A00 + salt), b = Hash.Hash2(ix + 1, iy, 0x5A00 + salt), c = Hash.Hash2(ix, iy + 1, 0x5A00 + salt), e = Hash.Hash2(ix + 1, iy + 1, 0x5A00 + salt);
        return (a + (b - a) * u) * (1 - v) + (c + (e - c) * u) * v;
    }
}
