// The one door for the pictures of things. Everything that draws asks here for its pictures, by what the
// thing is, and never paints for itself. What comes in many combinations is painted when first wanted and
// kept by a key of the facts it was painted for (engine guide §6); the painting itself is in the file for its
// subject (ObjectArt, FigureArt).
//
// Terrain is not kept here: ground and walls are painted straight from the world, pixel by pixel, by
// TerrainPainter (Art/Terrain), into the pictures ChunkBaker keeps for each chunk
// (docs/decisions/0013-terrain-from-the-world.md).
//
// Because pictures are only ever reached through here and through TerrainPainter, where one comes from is
// the art layer's business alone. Every picture is painted in code today. If the owner ever allows a drawn
// file to stand in for one, this is where that would change (docs/decisions/0009-one-door-for-art.md).
//
// The library belongs to the window and holds only what can be painted again, so it can be thrown away whole.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed class ArtLibrary
{
    readonly Dictionary<(ushort Kind, int Frame), Picture> objects = [];
    readonly Dictionary<(string Look, Facing Facing, bool Mirrored), PixelCanvas> figures = [];
    readonly Dictionary<(string Look, Facing Facing, int Step, bool Mirrored), PixelCanvas> walks = [];
    readonly Dictionary<(string Look, Facing Facing, Doing Doing, ushort Item, int Step, bool Mirrored), PixelCanvas> uses = [];
    readonly Dictionary<(Facing Facing, bool Down, bool Mirrored), PixelCanvas> slashes = [];
    readonly Dictionary<ushort, PixelCanvas> items = [];
    readonly Dictionary<(ushort Kind, Facing Facing, bool Mirrored, int Frame), Picture> creatures = [];
    readonly Dictionary<PixelCanvas, PixelCanvas> flashes = [];
    readonly PixelCanvas?[] arrows = new PixelCanvas?[8];
    readonly Dictionary<string, PixelCanvas> marks = [];
    readonly Dictionary<(int Width, int Height, Rgba Tone), PixelCanvas> shadows = [];
    readonly Dictionary<(int Radius, Rgba Colour), PixelCanvas> halos = [];
    readonly Dictionary<(int Width, int Height, int Stir), PixelCanvas> shades = [];
    readonly Dictionary<(int Wide, int High, Rgba Colour), PixelCanvas> pools = [];
    PixelCanvas? mote;
    readonly PixelCanvas[] petals = [.. Enumerable.Range(0, ObjectArt.PetalLooks).Select(ObjectArt.Petal)];
    readonly Dictionary<(int Length, int Width, Rgba Colour), PixelCanvas> rays = [];
    readonly Dictionary<InterfacePicture, PixelCanvas> interfacePictures = [];

    readonly Dictionary<(ushort Kind, int Frame), PixelCanvas> thinned = [];

    /// <summary>How many pictures have been painted so far: tests watch it to see that nothing is painted twice.</summary>

    public int Painted { get; private set; }

    /// <summary>An object, by the number of its picture: its design, mirroring and frame (ObjectArt.PictureAt).</summary>
    public Picture Object(ushort kind, int frame = 0)
    {
        frame %= ObjectArt.Pictures(kind);
        if (!objects.TryGetValue((kind, frame), out Picture? picture))
        {
            objects[(kind, frame)] = picture = ObjectArt.Paint(kind, frame);
            Painted++;
        }
        return picture;
    }

    /// <summary>
    /// A tree's picture with its crown thinned (decision 0082): every other pixel of its crown rows dropped, as a
    /// chessboard, its trunk below them whole. Each pixel is still wholly there or not. Made once and kept.
    /// </summary>
    public PixelCanvas Thinned(ushort kind, int frame)
    {
        frame %= ObjectArt.Pictures(kind);
        if (!thinned.TryGetValue((kind, frame), out PixelCanvas? picture))
        {
            Picture whole = Object(kind, frame);
            picture = new PixelCanvas(whole.Width, whole.Height);
            for (int y = 0; y < whole.Height; y++)
                for (int x = 0; x < whole.Width; x++)
                    if (y >= whole.Thins || ((x + y) & 1) == 0) picture.SetPixel(x, y, whole.Colour.GetPixel(x, y));
            thinned[(kind, frame)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>A figure standing still. A sideways figure faces east unless it is mirrored.</summary>
    public PixelCanvas Figure(FigureLook look, Facing facing, bool mirrored = false)
    {
        if (!figures.TryGetValue((look.Name, facing, mirrored), out PixelCanvas? picture))
        {
            picture = mirrored ? Sprites.Mirrored(Figure(look, facing)) : FigureArt.Standing(look, facing);
            figures[(look.Name, facing, mirrored)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>A figure at a step of its walk (FigureArt.Walk.cs).</summary>
    public PixelCanvas Walking(FigureLook look, Facing facing, int step, bool mirrored = false)
    {
        if (!walks.TryGetValue((look.Name, facing, step, mirrored), out PixelCanvas? picture))
        {
            picture = mirrored ? Sprites.Mirrored(Walking(look, facing, step)) : FigureArt.Walking(look, facing, step);
            walks[(look.Name, facing, step, mirrored)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>A figure using an item (FigureArt.Blows.cs), on a frame of its own: its feet are at FigureArt.BlowFeetX, or as far from the right if it is mirrored.</summary>
    public PixelCanvas Using(FigureLook look, Facing facing, Doing doing, ushort item, int step = -1, bool mirrored = false)
    {
        if (!uses.TryGetValue((look.Name, facing, doing, item, step, mirrored), out PixelCanvas? picture))
        {
            picture = mirrored ? Sprites.Mirrored(Using(look, facing, doing, item, step)) : FigureArt.Using(look, facing, doing, item, step);
            uses[(look.Name, facing, doing, item, step, mirrored)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>The path a sword has just cut (SlashArt.cs).</summary>
    public PixelCanvas Slash(Facing facing, bool down, bool mirrored = false)
    {
        if (!slashes.TryGetValue((facing, down, mirrored), out PixelCanvas? picture))
        {
            picture = mirrored ? Sprites.Mirrored(Slash(facing, down)) : SlashArt.Paint(facing, down);
            slashes[(facing, down, mirrored)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>An item: in a slot of the hotbar, or lying on the ground.</summary>
    public PixelCanvas Item(ushort item)
    {
        if (!items.TryGetValue(item, out PixelCanvas? picture))
        {
            items[item] = picture = ItemArt.Paint(item);
            Painted++;
        }
        return picture;
    }

    /// <summary>One of the interface's own pictures: a slot's well, the held slot, the gamepad's focus, the pointer.</summary>
    public PixelCanvas Interface(InterfacePicture which)
    {
        if (!interfacePictures.TryGetValue(which, out PixelCanvas? picture))
        {
            interfacePictures[which] = picture = InterfaceArt.Paint(which);
            Painted++;
        }
        return picture;
    }

    /// <summary>A creature, in one of its three facings and one of its frames (CreatureArt.Frames). A sideways one faces east unless it is mirrored.</summary>
    public Picture Creature(ushort kind, Facing facing, bool mirrored = false, int frame = 0)
    {
        if (!creatures.TryGetValue((kind, facing, mirrored, frame), out Picture? picture))
        {
            if (!mirrored) picture = CreatureArt.Paint(kind, facing, frame);
            else
            {
                Picture unmirrored = Creature(kind, facing, frame: frame);
                picture = new Picture(Sprites.Mirrored(unmirrored.Colour), unmirrored.Width - 1 - unmirrored.OriginX, unmirrored.OriginY,
                    unmirrored.Glow == null ? null : Sprites.Mirrored(unmirrored.Glow)) { ShadowWidth = unmirrored.ShadowWidth, ShadowHeight = unmirrored.ShadowHeight };
            }
            creatures[(kind, facing, mirrored, frame)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>A picture's shape in white: what a thing that has just been hit is drawn as for a moment (engine guide §5.10).</summary>
    public PixelCanvas Flash(PixelCanvas of)
    {
        if (!flashes.TryGetValue(of, out PixelCanvas? picture))
        {
            flashes[of] = picture = Sprites.Silhouette(of, Palette.Bone[4]);
            Painted++;
        }
        return picture;
    }

    /// <summary>An arrow in flight, for one of eight ways: 0 is east, 2 south, 4 west, 6 north.</summary>
    public PixelCanvas Arrow(int octant)
    {
        octant &= 7;
        if (arrows[octant] is not { } picture)
        {
            arrows[octant] = picture = ItemArt.Arrow(octant);
            Painted++;
        }
        return picture;
    }

    /// <summary>
    /// The mark round what the player aims at: four corners, a tile wide. It is a tile high for a tile of
    /// floor, and as high as is asked for a wall, whose picture stands taller than its tile.
    /// </summary>
    public PixelCanvas TargetMark(int high = Look.TS)
    {
        string key = "target" + high;
        if (!marks.TryGetValue(key, out PixelCanvas? picture))
        {
            const int wide = Look.TS;
            picture = new PixelCanvas(wide, high);
            Rgba light = Palette.Bone[3].WithAlpha(230), shade = Palette.Bone[1].WithAlpha(230);
            foreach ((int cx, int cy, int dx, int dy) in new[] { (0, 0, 1, 1), (wide - 1, 0, -1, 1), (0, high - 1, 1, -1), (wide - 1, high - 1, -1, -1) })
            {
                for (int i = 0; i < 4; i++)
                {
                    picture.SetPixel(cx + dx * i, cy, i == 3 ? shade : light);
                    picture.SetPixel(cx, cy + dy * i, i == 3 ? shade : light);
                }
            }
            marks[key] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>The cracks over something being dug: three stages, 1 for a little hurt to 3 for nearly broken.</summary>
    public PixelCanvas Cracks(int stage)
    {
        stage = Math.Clamp(stage, 1, 3);
        if (!marks.TryGetValue("cracks" + stage, out PixelCanvas? picture))
        {
            string[][] stages =
            [
                ["................", "................", "................", "......d.........", "......dd........", ".......d........", ".......dd.......", "........d.......", "................", "................", "................", "................", "................", "................", "................", "................"],
                ["................", "................", "....d...........", ".....d..........", ".....dd.....d...", "......d....d....", "......ddd.dd....", "........ddd.....", "........d.......", ".......dd.......", ".......d........", "......d.........", "................", "................", "................", "................"],
                ["................", "..d.........d...", "...d.......d....", "...dd.....dd....", "....d....dd.....", "....ddd..d......", "......dddd..dd..", ".....dd..dddd...", "....dd....d.....", "...dd.....dd....", "...d.......d....", "..dd.......dd...", "..d.........d...", "................", "................", "................"],
            ];
            picture = Sprites.Sprite(stages[stage - 1], new Pal { { 'd', Palette.Ink.WithAlpha(200) } });
            marks["cracks" + stage] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>A petal in the air (decision 0076), one of ObjectArt.PetalLooks, painted once.</summary>
    public PixelCanvas Petal(int look) => petals[(look % petals.Length + petals.Length) % petals.Length];

    /// <summary>The soft shadow on the ground under a picture that stands (its ShadowWidth and ShadowHigh).</summary>
    public PixelCanvas Shadow(Picture of) => Shadow(of.ShadowWidth, of.ShadowHigh, of.ShadowTone);

    /// <summary>
    /// The soft shadow on the ground under something that stands, for a thing this many pixels wide; so high, or half that
    /// if not said; in the ink's plum, or a tone of its own (a tree's shade on grass is a deep green).
    /// </summary>
    public PixelCanvas Shadow(int width, int height = 0, Rgba? tone = null)
    {
        if (height <= 0) height = Math.Max(3, width / 2);
        Rgba ink = tone ?? Palette.Ink;
        if (!shadows.TryGetValue((width, height, ink), out PixelCanvas? picture))
        {
            picture = new PixelCanvas(width, height);
            double cx = width / 2.0, cy = height / 2.0;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    double dx = (x + 0.5 - cx) / cx, dy = (y + 0.5 - cy) / cy, d = dx * dx + dy * dy;
                    if (d <= 1) picture.SetPixel(x, y, ink.WithAlpha((byte)(d < 0.45 ? 120 : 70)));
                }
            }
            shadows[(width, height, ink)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>The deep green of a tree's shade on the ground (decision 0085).</summary>
    public static readonly Rgba ShadeGreen = Rgba.Hex("#123a1c");

    /// <summary>
    /// How strong a tree's shade is at its middle and at its edge, as alphas (art round 25: deeper than round 24's 150 and
    /// 95, so that the shade under trees, not shade over bare grass, makes the meadow's pools of light).
    /// </summary>
    public const byte ShadeDeep = 158, ShadeLight = 102;

    /// <summary>The size of a cell of a tree's shade that may be a fleck of sun, and one cell in so many is.</summary>
    public const int FleckWide = 3, FleckHigh = 2, FleckOneIn = 6;

    /// <summary>
    /// The dappled shade under a tree (decision 0085): so wide and high, in a deep green at two strengths with a
    /// checked edge between them, its outline lumpy as a crown's is, and one cell in six of it a hole where the sun
    /// comes through. `stir` is which of its stirrings it is: the holes of one differ from another's, so that drawn by
    /// the crown's sway the shade stirs as the crown does.
    /// </summary>
    public PixelCanvas Shade(int width, int height, int stir)
    {
        if (!shades.TryGetValue((width, height, stir), out PixelCanvas? picture))
        {
            picture = new PixelCanvas(width, height);
            double cx = width / 2.0, cy = height / 2.0;
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    // Lumps along its edge: the outline moves in and out by a lattice, some five pixels to a lump.
                    double dx = (x + 0.5 - cx) / cx, dy = (y + 0.5 - cy) / cy;
                    double d = dx * dx + dy * dy + (Noise.Lattice(x, y * 2, 2, 0x5AD + width) - 128) / 700.0;
                    if (d > 1) continue;
                    // A fleck of sun: a whole cell left open, by a hash of the cell and the stirring; never at the very middle.
                    int fx = x / FleckWide, fy = y / FleckHigh;
                    if (d > 0.08 && Hash.Below(fx + stir * 31, fy + stir * 17, 0x5AE + width, FleckOneIn) == 0) continue;
                    double level = d < 0.4 ? 2 : d < 0.55 ? 1.5 : 1;
                    int step = level == 1.5 ? ((x + y) % 2 == 0 ? 2 : 1) : (int)level;
                    picture.SetPixel(x, y, ShadeGreen.WithAlpha(step == 2 ? ShadeDeep : ShadeLight));
                }
            shades[(width, height, stir)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>
    /// A pool of light on the ground where a ray lands (decision 0085): a soft oval in the sun's colour, to be added
    /// with Lighter, in steps with a checked edge between them as a halo is.
    /// </summary>
    public PixelCanvas Pool(int wide, int high, Rgba colour)
    {
        if (!pools.TryGetValue((wide, high, colour), out PixelCanvas? picture))
        {
            picture = new PixelCanvas(wide, high);
            const int steps = 4, peak = 70;
            for (int y = 0; y < high; y++)
                for (int x = 0; x < wide; x++)
                {
                    double dx = (x + 0.5 - wide / 2.0) / (wide / 2.0), dy = (y + 0.5 - high / 2.0) / (high / 2.0), d = Math.Sqrt(dx * dx + dy * dy);
                    if (d >= 1) continue;
                    double level = (1 - d) * (1 - d) * steps * 1.6;
                    int step = (int)level;
                    if (level - step > 0.5 && (x + y) % 2 == 0) step++;
                    int alpha = Math.Min(steps, step) * peak / steps;
                    if (alpha > 0) picture.SetPixel(x, y, colour.WithAlpha((byte)alpha));
                }
            pools[(wide, high, colour)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>A mote of light in a ray (decision 0085): one art pixel of a warm white, to be added with Lighter.</summary>
    public PixelCanvas Mote()
    {
        if (mote == null)
        {
            mote = new PixelCanvas(1, 1);
            mote.SetPixel(0, 0, new Rgba(255, 244, 200));
            Painted++;
        }
        return mote;
    }

    /// <summary>
    /// The glow in the air round a light (engine guide §5.10): a soft disc, to be added with Lighter. It is
    /// painted in steps, with a checked edge between one step and the next, so that it keeps the grain of
    /// the art when it is drawn at the game's scale.
    /// </summary>
    public PixelCanvas Halo(int radius, Rgba colour)
    {
        if (!halos.TryGetValue((radius, colour), out PixelCanvas? picture))
        {
            picture = new PixelCanvas(radius * 2, radius * 2);
            const int steps = 5, peak = 84;
            for (int y = 0; y < radius * 2; y++)
            {
                for (int x = 0; x < radius * 2; x++)
                {
                    double dx = x + 0.5 - radius, dy = y + 0.5 - radius, d = Math.Sqrt(dx * dx + dy * dy) / radius;
                    if (d >= 1) continue;
                    double level = (1 - d) * (1 - d) * steps;
                    int step = (int)level;
                    // Between two steps, the pixels on one colour of a chessboard take the higher step.
                    if (level - step > 0.5 && (x + y) % 2 == 0) step++;
                    int alpha = Math.Min(steps, step) * peak / steps;
                    if (alpha > 0) picture.SetPixel(x, y, colour.WithAlpha((byte)alpha));
                }
            }
            halos[(radius, colour)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>
    /// A ray of daylight falling through an opening's rim (decision 0072): a soft, broad shaft slanting from the upper
    /// left, a pixel across for every three down, so many art pixels long and wide, in a colour (the sun's), to be added with Lighter. It
    /// is brightest along its middle and fades out at both ends; painted in steps with a checked edge between one step
    /// and the next, as a halo is, so that it keeps the grain of the art.
    /// </summary>
    public PixelCanvas Ray(int length, int width, Rgba colour)
    {
        if (!rays.TryGetValue((length, width, colour), out PixelCanvas? picture))
        {
            // Even each way, so that its middle falls on a whole art pixel where it is drawn round its middle.
            int wide = (length / 3 + width + 1) & ~1;
            int high = (length + 1) & ~1;
            picture = new PixelCanvas(wide, high);
            const int steps = 4, peak = 52;
            double half = width / 2.0;
            for (int y = 0; y < high; y++)
            {
                double along = (y + 0.5) / high;                   // 0 at its top, 1 at its foot on the rim
                double mid = half + (y + 0.5) / 3;                   // where its middle is on this row
                double ends = Math.Min(1, Math.Min(along / 0.6, (1 - along) / 0.12));
                for (int x = 0; x < wide; x++)
                {
                    double across = Math.Abs(x + 0.5 - mid) / half;
                    if (across >= 1) continue;
                    double level = (1 - across * across) * ends * steps;
                    int step = (int)level;
                    if (level - step > 0.5 && (x + y) % 2 == 0) step++;
                    int alpha = Math.Min(steps, step) * peak / steps;
                    if (alpha > 0) picture.SetPixel(x, y, colour.WithAlpha((byte)alpha));
                }
            }
            rays[(length, width, colour)] = picture;
            Painted++;
        }
        return picture;
    }
}
