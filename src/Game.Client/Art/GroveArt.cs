// The pictures of what moves in the Blushgrove, or changes as one uses it (decision 0137): made once, when the place is first come to, from GroveDrawings.g.cs, and a few that are worked out here: puffs of steam, the light behind a gift, a thin line of light round whatever is about to be
// used. Rendering/Scene.Grove.cs says where each is and when. What only stands there is in ObjectArt.Grove.cs.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed class GroveArt
{
    public readonly Reel Hearth = new(GroveDrawings.Hearth), Stove = new(GroveDrawings.Stove), Cloth = new(GroveDrawings.Cloth), ManStands = new(GroveDrawings.ManStands), ManWalks = new(GroveDrawings.ManWalks), ManSits = new(GroveDrawings.ManSits),
        ManOnMat = new(GroveDrawings.ManOnMat), ManPours = new(GroveDrawings.ManPours), Hazel = new(GroveDrawings.Hazel), Swing = new(GroveDrawings.Swing), Hammock = new(GroveDrawings.Hammock), Spout = new(GroveDrawings.Spout), FoxWalks = new(GroveDrawings.FoxWalks),
        FoxSits = new(GroveDrawings.FoxSits), FallWater = new(GroveDrawings.FallWater), FallFoam = new(GroveDrawings.FallFoam);

    public readonly Reel[] Bells = [.. GroveDrawings.Bells.Select(d => new Reel(d))];

    public readonly Picture[] Papers = All(GroveDrawings.Papers), Floats = All(GroveDrawings.Floats), Chest = All(GroveDrawings.Chest), CatSleeps = All(GroveDrawings.CatSleeps), CatWalks = All(GroveDrawings.CatWalks), Capybaras = All(GroveDrawings.Capybaras),
        Bubbles = All(GroveDrawings.Bubbles), KeyCap = All(GroveDrawings.KeyCap), Pads = All(GroveDrawings.Pads), Windows = All(GroveDrawings.Windows), Sunny = All(GroveDrawings.Sunny), Leaps = All(GroveDrawings.Leaps), Leaves = All(GroveDrawings.Leaves), Banks = All(GroveDrawings.Banks),
        Flames = All(GroveDrawings.Flames), Mist = All(GroveDrawings.Mist);

    public readonly Picture Cup = One(GroveDrawings.Cup), Seat = One(GroveDrawings.Seat), OldRim = One(GroveDrawings.OldRim), Bathes = One(GroveDrawings.Bathes), ShrineLit = One(GroveDrawings.ShrineLit), CatSits = One(GroveDrawings.CatSits);

    /// <summary>The shade each pad throws on the water beside it.</summary>
    public readonly PixelCanvas[] PadShades;

    internal static Picture One(Drawing d) => new(d.Colour(), d.OriginX, d.OriginY, d.Shining());
    internal static Picture[] All(Drawing[] all) => [.. all.Select(One)];

    // ---- the old cherry, in pieces a tile large, each lit where it is ----

    /// <summary>How large a piece of it is.</summary>
    public const int Piece = 16;

    /// <summary>A piece: its picture, what shines of it once it is awake, and where its upper left corner is from the tree's foot.</summary>
    public readonly record struct Part(PixelCanvas Colour, PixelCanvas? Glow, int X, int Y);

    public readonly Part[] Old;
    public readonly int OldFoot, OldWide, OldHigh;

    // ---- worked out here ----

    /// <summary>A petal in the air, by its tone and its turn: flat, on its edge, aslant, curled.</summary>
    public readonly PixelCanvas[,] Flakes = new PixelCanvas[5, 4];

    /// <summary>A whole petal in the air, by its look and its turn: two tones of a small one, then two of a larger.</summary>
    public readonly PixelCanvas[,] Blooms = new PixelCanvas[4, 4];
    static readonly string[][] bloomRows =
    [
        [".aa.", "aaab", ".bb."], ["aa.", "aab", ".bb"], [".a", "ab", "b."], ["aab", ".bb"],
        [".aaa.", "aaaab", ".aabb", "..b.."], ["..aa", ".aab", "aabb", ".bb."], [".a.", "aab", ".ab", ".b."], [".aa.", "aaab", "aabb", ".b.."],
    ];

    /// <summary>The shade the old cherry throws on the ground, and the young ones, four ways: one soft tone, its edge ragged as leaves are, and still: it never changes (the owner, 24 December 2026).</summary>
    public readonly PixelCanvas OldShade = Canopy(128, 0.46, new Rgba(20, 12, 20, 80), 5);
    public readonly PixelCanvas[] YoungShades = [.. Enumerable.Range(0, 4).Select(k => Canopy(40, 0.58, new Rgba(18, 18, 24, 90), k))];

    /// <summary>A round of steam with a loose edge, by its size and its look.</summary>
    public static readonly int[] PuffSizes = [3, 5, 7, 9, 12, 15, 19, 23];
    public readonly PixelCanvas[,] Puffs = new PixelCanvas[PuffSizes.Length, 3];

    /// <summary>The light behind a gift: a soft round, and eight rays that turn.</summary>
    public const int Turns = 16;
    public readonly PixelCanvas[] Radiance = new PixelCanvas[Turns];

    /// <summary>Where a fox of light set a foot.</summary>
    public readonly PixelCanvas Print = new(5, 4);

    /// <summary>Nothing: for what only shines, and has no picture of its own.</summary>
    public readonly PixelCanvas Blank = new(1, 1);

    /// <summary>The cords, each from its first end, and the threads under the old cherry.</summary>
    public readonly (PixelCanvas Picture, int X, int Y)[] Cords;
    public readonly PixelCanvas[] Threads;

    public GroveArt()
    {
        Drawing old = GroveDrawings.Old;
        (PixelCanvas colour, PixelCanvas? shine) = (old.Colour(), old.Shining());
        (OldFoot, OldWide, OldHigh) = (old.OriginY, old.Width, old.Height);
        var parts = new List<Part>();
        for (int j = 0; j < old.Height; j += Piece)
            for (int i = 0; i < old.Width; i += Piece)
            {
                PixelCanvas part = Cut(colour, i, j);
                bool any = false;
                for (int y = 0; y < Piece; y++)
                    for (int x = 0; x < Piece; x++) any |= part.GetPacked(x, y) != 0;
                if (any) parts.Add(new Part(part, shine == null ? null : Cut(shine, i, j), i - old.OriginX, j - old.OriginY));
            }
        Old = [.. parts];

        (int X, int Y, double Light)[][] turns = [[(0, 0, 1), (1, 0, 0.94)], [(0, 0, 0.97), (0, 1, 0.90)], [(0, 0, 1), (1, 1, 0.92)], [(0, 0, 1), (1, 0, 0.95), (0, 1, 0.88)]];
        for (int tone = 0; tone < 5; tone++)
            for (int turn = 0; turn < 4; turn++)
            {
                var flake = new PixelCanvas(2, 2);
                Rgba c = Rendering.PetalCover.Tones[tone];
                foreach ((int x, int y, double light) in turns[turn]) flake.SetPixel(x, y, new Rgba((byte)(c.R * light), (byte)(c.G * light), (byte)(c.B * light)));
                Flakes[tone, turn] = flake;
            }

        for (int look = 0; look < 4; look++)
            for (int turn = 0; turn < 4; turn++)
            {
                string[] rows = bloomRows[look / 2 * 4 + turn];
                var bloom = new PixelCanvas(rows[0].Length, rows.Length);
                for (int y = 0; y < rows.Length; y++)
                    for (int x = 0; x < rows[y].Length; x++)
                        if (rows[y][x] != '.') bloom.SetPixel(x, y, Rendering.PetalCover.Tones[(rows[y][x] == 'a' ? 4 : 2) - look % 2]);
                Blooms[look, turn] = bloom;
            }

        for (int size = 0; size < PuffSizes.Length; size++)
            for (int k = 0; k < 3; k++)
            {
                int r = PuffSizes[size];
                var puff = new PixelCanvas(2 * r + 3, 2 * r + 3);
                for (int y = 0; y < puff.Height; y++)
                    for (int x = 0; x < puff.Width; x++)
                    {
                        double dx = (x - r - 1) / (double)r, dy = (y - r - 1) / (r * 0.8), d = Math.Sqrt(dx * dx + dy * dy) + 0.5 * (Noise.VNoise(x / 5.0 + 40 * k, y / 5.0 + 7 * size, 0x5EA) - 0.5);
                        // Denser in its middle, in two steps.
                        if (d < 1) puff.SetPixel(x, y, d < 0.62 ? new Rgba(236, 232, 240) : new Rgba(236, 232, 240, 170));
                    }
                Puffs[size, k] = puff;
            }

        const int R = 23;
        for (int k = 0; k < Turns; k++)
        {
            var light = new PixelCanvas(2 * R + 1, 2 * R + 1);
            for (int y = -R; y <= R; y++)
                for (int x = -R; x <= R; x++)
                {
                    double r = Math.Sqrt(x * x + y * y), a = Math.Atan2(y, x) + Math.PI / 2 * k / Turns, whole = a - 2 * Math.PI * Math.Floor(a / (2 * Math.PI)), step = Math.PI / 4;
                    int which = (int)(whole / step);
                    bool ray = Math.Abs(whole - (which + 0.5) * step) * r < 2.5 - 0.055 * r && r < (which % 2 == 0 ? R : R - 5);
                    if (r < 11.5 || ray) light.SetPixel(x + R, y + R, Rgba.Hex(r < 8.5 ? "#fff6d2" : r < 11.5 ? "#ffe9a8" : "#ffe08e"));
                }
            Radiance[k] = light;
        }

        foreach ((int x, int y) in ((int, int)[])[(1, 2), (2, 2), (0, 1), (1, 0), (3, 1)]) Print.SetPixel(x, y, new Rgba(176, 220, 255));

        PadShades = [.. Pads.Select(p => Shade(p.Colour))];
        Cords = [.. GrovePlaces.Cords.Select(Cord)];
        Threads = [.. GrovePlaces.Hung.Select(h =>
        {
            var thread = new PixelCanvas(1, h.Long);
            thread.Fill(Rgba.Hex("#7a5038"));
            return thread;
        })];
    }

    // The shade of a crown, so far across and so flat: a round of one tone whose edge wanders and is ragged as leaves are.
    internal static PixelCanvas Canopy(int radius, double flat, Rgba tone, int seed)
    {
        int halfWide = (int)(radius * 1.34), halfHigh = (int)(radius * flat * 1.34);
        var shade = new PixelCanvas(2 * halfWide, 2 * halfHigh);
        for (int y = 0; y < shade.Height; y++)
            for (int x = 0; x < shade.Width; x++)
            {
                double u = (x + 0.5 - halfWide) / radius, v = (y + 0.5 - halfHigh) / (radius * flat);
                double edge = 0.72 + 0.44 * Noise.VNoise((x + 50 * seed) / 12.0, y * 1.3 / 12, 5) + 0.20 * (Hash.Hash2(x / 2, y / 2, seed + 3) - 0.5) + 0.12 * (Noise.VNoise(x / 4.0, y / 4.0, seed) - 0.5);
                if (u * u + v * v < edge * edge) shade.SetPixel(x, y, tone);
            }
        return shade;
    }

    internal static PixelCanvas Cut(PixelCanvas of, int left, int top)
    {
        var part = new PixelCanvas(Piece, Piece);
        for (int y = 0; y < Piece && top + y < of.Height; y++)
            for (int x = 0; x < Piece && left + x < of.Width; x++) part.SetPixel(x, y, of.GetPixel(left + x, top + y));
        return part;
    }

    // What lies a pixel and two down and to the right of a thing and not under it, a third dark.
    static PixelCanvas Shade(PixelCanvas of)
    {
        var shade = new PixelCanvas(of.Width + 2, of.Height + 2);
        for (int y = 0; y < shade.Height; y++)
            for (int x = 0; x < shade.Width; x++)
                if (!On(of, x, y) && (On(of, x - 1, y - 2) || On(of, x - 2, y - 2))) shade.SetPixel(x, y, new Rgba(0, 0, 0, 86));
        return shade;
    }

    static bool On(PixelCanvas of, int x, int y) => (uint)x < (uint)of.Width && (uint)y < (uint)of.Height && of.GetPacked(x, y) != 0;

    // A cord between two poles, that sags.
    internal static (PixelCanvas, int, int) Cord((int X0, int Y0, int X1, int Y1, int Sag, int Line, (int, int, int)[]) c)
    {
        int n = (int)Math.Sqrt((c.X1 - c.X0) * (c.X1 - c.X0) + (c.Y1 - c.Y0) * (c.Y1 - c.Y0)), x0 = Math.Min(c.X0, c.X1) - 1, y0 = Math.Min(c.Y0, c.Y1) - 1;
        var cord = new PixelCanvas(Math.Abs(c.X1 - c.X0) + 3, Math.Abs(c.Y1 - c.Y0) + c.Sag + 4);
        for (int i = 0; i <= n; i++)
        {
            double u = i / (double)n;
            cord.SetPixel((int)Math.Round(c.X0 + (c.X1 - c.X0) * u) - x0, (int)Math.Round(c.Y0 + (c.Y1 - c.Y0) * u + c.Sag * 4 * u * (1 - u)) - y0, Rgba.Hex(i % 3 == 0 ? "#9a6a48" : "#7a5038"));
        }
        return (cord, x0, y0);
    }

    // ---- made as they are asked for ----

    readonly Dictionary<PixelCanvas, PixelCanvas> rims = [], turned = [];
    readonly Dictionary<(PixelCanvas, int), PixelCanvas> sunk = [];

    /// <summary>A thin line of light round a picture, a pixel larger than it on every side: what is about to be used.</summary>
    public PixelCanvas Rim(PixelCanvas of)
    {
        if (rims.TryGetValue(of, out PixelCanvas? rim)) return rim;
        rim = new PixelCanvas(of.Width + 2, of.Height + 2);
        for (int y = 0; y < rim.Height; y++)
            for (int x = 0; x < rim.Width; x++)
                if (!On(of, x - 1, y - 1) && (On(of, x, y - 1) || On(of, x - 2, y - 1) || On(of, x - 1, y) || On(of, x - 1, y - 2))) rim.SetPixel(x, y, Rgba.Hex("#fff4d6"));
        return rims[of] = rim;
    }

    /// <summary>The same picture facing the other way.</summary>
    public PixelCanvas Turned(PixelCanvas of) => turned.TryGetValue(of, out PixelCanvas? picture) ? picture : turned[of] = Sprites.Mirrored(of);

    /// <summary>A picture without so many of its lowest rows: something that comes up out of the ground.</summary>
    public PixelCanvas Sunk(PixelCanvas of, int rows)
    {
        if (rows <= 0) return of;
        if (sunk.TryGetValue((of, rows), out PixelCanvas? cut)) return cut;
        cut = of.Clone();
        for (int y = Math.Max(0, of.Height - rows); y < of.Height; y++)
            for (int x = 0; x < of.Width; x++) cut.SetPixel(x, y, Rgba.Clear);
        return sunk[(of, rows)] = cut;
    }
}
