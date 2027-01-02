// What flies from the five things that shoot which there is only one of, and what comes of it (decision 0247), each picture made once, as it is first asked for: the captain's bolt, a moth of light with its wings in three places of their beat, the plate as it turns, an arrow with silk on
// it, the cranes of paper (ShooterDrawings.g.cs), the sheet of light one unfolds into, and small round clouds of what comes off rock. They are as the owner saw them in the film of the trial. Scene.Shooters.cs lays them.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class ShooterPictures
{
    public const int Ways = ToolArt.Ways, MothWays = 32, MothBeats = 3, MothSizes = 4, ShellTurns = 18, SheetStages = 6, Clouds = 7;

    readonly PixelCanvas?[] bolts = new PixelCanvas?[Ways], silks = new PixelCanvas?[Ways], rays = new PixelCanvas?[Ways], moths = new PixelCanvas?[MothWays * MothBeats * MothSizes], shells = new PixelCanvas?[ShellTurns], cranes = new PixelCanvas?[2 * 3], dives = new PixelCanvas?[2 * Ways],
        sheets = new PixelCanvas?[SheetStages], clouds = new PixelCanvas?[Clouds], crossbows = new PixelCanvas?[2 * Ways];
    readonly Picture?[] bows = new Picture?[2 * Ways * 4];

    // ---- in the hand ----

    public PixelCanvas Crossbow(int way, bool hasBolt) => crossbows[(way & Ways - 1) * 2 + (hasBolt ? 1 : 0)] ??= ShooterArt.Crossbow(way & Ways - 1, hasBolt);

    public Picture Bow(ushort item, int way, BowString is_) => bows[((way & Ways - 1) * 4 + (int)is_) * 2 + (item == Items.Moonbow ? 1 : 0)] ??= ShooterArt.Bow(item, way & Ways - 1, is_);

    // ---- in the air ----

    // Black iron, short and heavy, its feathers red; its middle is on what flies.
    static readonly string[] boltRows =
    [
        "rRR...........hh...",
        "rRRlllllllllllhhhH.",
        ".mmmmmmmmmmmmmmmHHH",
        "rRRdddddddddddhhhH.",
        "rRR...........hh...",
    ];

    /// <summary>The captain's bolt, pointing one of sixteen ways.</summary>
    public PixelCanvas Bolt(int way) => bolts[way & Ways - 1] ??= ToolArt.Round(Sprites.Sprite(boltRows, new Pal { { 'r', "#8c1c2c" }, { 'R', "#d03a3c" }, { 'l', "#7a80a0" }, { 'm', "#4c4f6c" }, { 'd', "#34364e" }, { 'h', "#b8c0d8" }, { 'H', "#eef2fa" } }), 9.5, 2.5, 0, way & Ways - 1, 23);

    static readonly string[] silkRows =
    [
        "ff......ss.h..",
        ".wwwwwwwsswhhh",
        "ff......ss.h..",
    ];

    /// <summary>An arrow with a ball of silk behind its head.</summary>
    public PixelCanvas Silk(int way) => silks[way & Ways - 1] ??= ToolArt.Round(Sprites.Sprite(silkRows, new Pal { { 'f', "#dcdaec" }, { 'w', "#8a5ab0" }, { 's', "#ffffff" }, { 'h', "#f6f4ff" } }), 7, 1.5, 0, way & Ways - 1, 17);

    static readonly string[] rayRows = ["ff......h..", ".wwwwwwwwhh", "ff......h.."];

    /// <summary>An arrow of the moth's bow that was let go early: light, and no more than that.</summary>
    public PixelCanvas Ray(int way) => rays[way & Ways - 1] ??= ToolArt.Round(Sprites.Sprite(rayRows, new Pal { { 'f', "#7edcb4" }, { 'w', "#c2f6d8" }, { 'h', "#ffffff" } }), 5.5, 1.5, 0, way & Ways - 1, 15);

    static readonly Rgba[] luna = [Rgba.Hex("#1f7a68"), Rgba.Hex("#3cab88"), Rgba.Hex("#7edcb4"), Rgba.Hex("#c2f6d8"), Rgba.Hex("#f2fff6")], rose = [Rgba.Hex("#c04a94"), Rgba.Hex("#f088c4")];

    /// <summary>The tones of the moth's light, from deep to pale, and the rose on its wings.</summary>
    public static ReadOnlySpan<Rgba> Luna => luna;
    public static ReadOnlySpan<Rgba> Rose => rose;

    /// <summary>How large each of the four sizes of the moth is: three of it as it gathers on the bow, and as it flies.</summary>
    static readonly double[] mothSizes = [0.34, 0.44, 0.56, 1.0];

    /// <summary>A moth of light on its way, one of thirty-two ways, its wings at one of three places of their beat: two broad ones laid back, and two long tails.</summary>
    public PixelCanvas Moth(int way, int beat, int size) => moths[((way & MothWays - 1) * MothBeats + beat % MothBeats) * MothSizes + size] ??= PaintMoth((way & MothWays - 1) * Math.Tau / MothWays, (beat % MothBeats) switch { 0 => 0.62, 1 => 0.82, _ => 1.0 }, mothSizes[size]);

    static readonly (double, double)[] wingRim = [(3, 0), (1, 7), (-6, 13.4), (-13, 14.6), (-12, 9), (-8, 2), (-6, 0)], wing = [(2.4, 0), (0.4, 6.2), (-6, 11.8), (-11.4, 13), (-10.6, 8.6), (-7, 2), (-5, 0)], wingPale = [(1.6, 0), (-0.8, 5.0), (-6, 9.4), (-8.6, 9.8), (-7.6, 6), (-5, 1)],
        tail = [(-4, 0), (-7, 5.6), (-13, 8), (-21, 6.6), (-27, 7.6), (-20, 4), (-13, 2.6), (-9, 0)], tailPale = [(-4, 0), (-7.4, 4.0), (-12.4, 5.6), (-18, 4.8), (-12, 1.8), (-8, 0)];

    static PixelCanvas PaintMoth(double turn, double beat, double size)
    {
        int half = (int)Math.Ceiling(28 * size) + 3;
        var picture = new PixelCanvas(2 * half + 1, 2 * half + 1);
        (double sin, double cos) = Math.SinCos(turn);
        for (int side = -1; side <= 1; side += 2)
        {
            Wing(wingRim, rose[1]);
            Wing(wing, luna[2]);
            Wing(wingPale, luna[3]);
            Wing(tail, luna[1]);
            Wing(tailPale, luna[2]);
            if (size > 0.5)
            {
                // The eye on each wing.
                (double ex, double ey) = Turned(-6.1 * size, side * 7.4 * beat * size);
                for (int k = 0; k < 4; k++) picture.SetPixel((int)Math.Floor(half + ex) + (k & 1), (int)Math.Floor(half + ey) + (k >> 1), rose[0]);
                picture.SetPixel((int)Math.Floor(half + ex), (int)Math.Floor(half + ey), Rgba.White);
            }
            void Wing((double X, double Y)[] of, Rgba tone)
            {
                Span<(double X, double Y)> at = stackalloc (double, double)[of.Length];
                for (int k = 0; k < of.Length; k++) at[k] = Turned(of[k].X * size, side * of[k].Y * beat * size);
                Fills(picture, at, half, tone);
            }
        }
        // Its body and its feelers.
        for (double a = -9 * size; a <= 5 * size; a += 0.5)
            for (double c = -1.3 * size; c <= 1.3 * size; c += 0.5)
            {
                (double x, double y) = Turned(a, c);
                picture.SetPixel((int)Math.Round(half + x), (int)Math.Round(half + y), a > -3 * size && Math.Abs(c) < 0.6 ? Rgba.White : luna[4]);
            }
        for (int side = -1; side <= 1; side += 2)
            for (double a = 0; a <= 4 * size; a += 0.5)
            {
                (double x, double y) = Turned(5 * size + a, side * (1 + 0.75 * a));
                picture.SetPixel((int)Math.Round(half + x), (int)Math.Round(half + y), luna[4]);
            }
        return picture;

        (double X, double Y) Turned(double a, double c) => (a * cos - c * sin, a * sin + c * cos);
    }

    // Every pixel whose middle lies inside a shape about the picture's middle.
    static void Fills(PixelCanvas to, ReadOnlySpan<(double X, double Y)> shape, int middle, Rgba tone)
    {
        for (int y = -middle; y <= middle; y++)
            for (int x = -middle; x <= middle; x++)
            {
                bool inside = false;
                for (int i = 0, j = shape.Length - 1; i < shape.Length; j = i++)
                {
                    ((double xi, double yi), (double xj, double yj)) = (shape[i], shape[j]);
                    if (yi > y != yj > y && x < (xj - xi) * (y - yi) / (yj - yi) + xi) inside = !inside;
                }
                if (inside) to.SetPixel(middle + x, middle + y, tone);
            }
    }

    /// <summary>The plate, turning.</summary>
    public PixelCanvas Shell(int turn) => shells[(turn % ShellTurns + ShellTurns) % ShellTurns] ??= ShooterArt.Shell((turn % ShellTurns + ShellTurns) % ShellTurns * 360.0 / ShellTurns);

    /// <summary>A crane of paper going round, its wings up, level or down, seen from its side: to the right, or to the left.</summary>
    public PixelCanvas Crane(int wings, bool west) => cranes[wings * 2 + (west ? 1 : 0)] ??= west ? Sprites.Mirrored(ShooterDrawings.Cranes[wings].Colour()) : ShooterDrawings.Cranes[wings].Colour();

    /// <summary>One that dives, its beak pointing so many sixteenths of a turn below level: to the right, or to the left.</summary>
    public PixelCanvas Dive(int down, bool west) => dives[(down & Ways - 1) * 2 + (west ? 1 : 0)] ??= west ? Sprites.Mirrored(Dive(down, false)) : ToolArt.Round(ShooterDrawings.Cranes[3].Colour(), ShooterDrawings.Cranes[3].Width / 2.0, ShooterDrawings.Cranes[3].Height / 2.0, 0.6, down & Ways - 1, 25);

    static readonly Rgba[] paper = [Rgba.Hex("#a8481f"), Rgba.Hex("#c8602c"), Rgba.Hex("#f49a40"), Rgba.Hex("#ffcc6c"), Rgba.Hex("#fff0b4"), Rgba.White];
    public static ReadOnlySpan<Rgba> Paper => paper;

    /// <summary>What a crane unfolds into: a sheet of light, creased in eight, that opens and is gone.</summary>
    public PixelCanvas Sheet(int stage) => sheets[stage] ??= PaintSheet(stage);

    static readonly double[] sheetReach = [6, 11, 15, 16.5, 17, 17], sheetThere = [1, 1, 0.95, 0.78, 0.5, 0.25];
    static readonly int[] creases = [4, 3, 3, 2, 3, 2, 4, 3];

    /// <summary>How much of it is there at each stage.</summary>
    public static double SheetThere(int stage) => sheetThere[stage];

    static PixelCanvas PaintSheet(int stage)
    {
        const int half = 18;
        double r = sheetReach[stage];
        var picture = new PixelCanvas(2 * half + 1, 2 * half + 1);
        Span<(double X, double Y)> fold = stackalloc (double, double)[3];
        for (int g = 0; g < 8; g++)
        {
            (double near, double far) = (g % 2 == 0 ? r : r * 0.72, g % 2 == 0 ? r * 0.72 : r);
            fold[0] = (0.01, 0.01);
            fold[1] = (near * Math.Cos(Math.PI / 4 * g), near * 0.86 * Math.Sin(Math.PI / 4 * g));
            fold[2] = (far * Math.Cos(Math.PI / 4 * (g + 1)), far * 0.86 * Math.Sin(Math.PI / 4 * (g + 1)));
            Fills(picture, fold, half, paper[Math.Min(5, creases[g] + (stage == 0 ? 1 : 0))]);
        }
        if (stage < 3)
            for (int y = -half; y <= half; y++)
                for (int x = -half; x <= half; x++)
                    if (x * x + y * y <= r * r * 0.115) picture.SetPixel(half + x, half + y, Rgba.White);
        return picture;
    }

    // ---- what comes of it ----

    static readonly Rgba[] silk = [Rgba.Hex("#6c6a88"), Rgba.Hex("#a8a6c4"), Rgba.Hex("#dcdaec"), Rgba.White];
    public static ReadOnlySpan<Rgba> Threads => silk;

    /// <summary>A small round cloud of what comes off rock, so many pixels from its middle to its edge: dark below, light above.</summary>
    public PixelCanvas Cloud(int reach) => clouds[Math.Clamp(reach, 1, Clouds) - 1] ??= PaintCloud(Math.Clamp(reach, 1, Clouds));

    static PixelCanvas PaintCloud(int r)
    {
        var picture = new PixelCanvas(2 * r + 3, 2 * r + 3);
        for (int y = -r - 1; y <= r + 1; y++)
            for (int x = -r - 1; x <= r + 1; x++)
            {
                double all = Math.Sqrt(x * x + y * y), more = Math.Sqrt((x + r * 0.12) * (x + r * 0.12) + (y + r * 0.16) * (y + r * 0.16)), top = Math.Sqrt((x + r * 0.26) * (x + r * 0.26) + (y + r * 0.32) * (y + r * 0.32));
                if (all > r + 0.2) continue;
                picture.SetPixel(r + 1 + x, r + 1 + y, top <= r * 0.46 ? cloudTones[2] : more <= r * 0.80 ? cloudTones[1] : cloudTones[0]);
            }
        return picture;
    }

    static readonly Rgba[] cloudTones = [Rgba.Hex("#6a6888"), Rgba.Hex("#918fb0"), Rgba.Hex("#bebcd8")];
}
