// The one door for art. Everything that draws asks here for its pictures, by what the thing is, and never
// paints for itself. What comes in many combinations is painted when first wanted and kept by a key of the
// facts it was painted for (engine guide §6); the painting itself is in the file for its subject (GroundArt,
// WallArt, ObjectArt, FigureArt).
//
// Because pictures are only ever reached through here, where one comes from is this file's business alone.
// Every picture is painted in code today. If the owner ever allows a drawn file to stand in for one, this is
// the only place that would change (docs/decisions/0009-one-door-for-art.md).
//
// The library belongs to the window and holds only what can be painted again, so it can be thrown away whole.

using Engine.Graphics;

namespace Game.Art;

public sealed class ArtLibrary
{
    readonly Dictionary<(ushort Kind, int Design), PixelCanvas> ground = [];
    readonly Dictionary<(ushort Kind, int Design, WallArt.Open Open), PixelCanvas> walls = [];
    readonly Dictionary<(ushort Kind, int Frame), Picture> objects = [];
    readonly Dictionary<(string Look, Facing Facing, bool Mirrored), PixelCanvas> figures = [];
    readonly Dictionary<int, PixelCanvas> shadows = [];
    readonly Dictionary<(int Radius, Rgba Colour), PixelCanvas> halos = [];

    /// <summary>How many pictures have been painted so far: tests watch it to see that nothing is painted twice.</summary>
    public int Painted { get; private set; }

    /// <summary>One tile of ground at a place in the world.</summary>
    public PixelCanvas GroundAt(ushort kind, int x, int y) => Ground(kind, GroundArt.DesignAt(x, y));

    public PixelCanvas Ground(ushort kind, int design)
    {
        if (!ground.TryGetValue((kind, design), out PixelCanvas? picture))
        {
            ground[(kind, design)] = picture = GroundArt.Paint(kind, design);
            Painted++;
        }
        return picture;
    }

    /// <summary>A wall: a tile wide, a tile and WallH tall, its top over its front face.</summary>
    public PixelCanvas Wall(ushort kind, int design, WallArt.Open open)
    {
        open = WallArt.Normalise(open);
        if (!walls.TryGetValue((kind, design, open), out PixelCanvas? picture))
        {
            walls[(kind, design, open)] = picture = WallArt.Paint(kind, design, open);
            Painted++;
        }
        return picture;
    }

    /// <summary>An object, in the frame its clock is at.</summary>
    public Picture Object(ushort kind, int frame = 0)
    {
        frame %= ObjectArt.Frames(kind);
        if (!objects.TryGetValue((kind, frame), out Picture? picture))
        {
            objects[(kind, frame)] = picture = ObjectArt.Paint(kind, frame);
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

    /// <summary>The soft shadow on the ground under something that stands, for a thing this many pixels wide.</summary>
    public PixelCanvas Shadow(int width)
    {
        if (!shadows.TryGetValue(width, out PixelCanvas? picture))
        {
            int height = Math.Max(3, width / 2);
            picture = new PixelCanvas(width, height);
            double cx = width / 2.0, cy = height / 2.0;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    double dx = (x + 0.5 - cx) / cx, dy = (y + 0.5 - cy) / cy, d = dx * dx + dy * dy;
                    if (d <= 1) picture.SetPixel(x, y, Palette.Ink.WithAlpha((byte)(d < 0.45 ? 120 : 70)));
                }
            }
            shadows[width] = picture;
            Painted++;
        }
        return picture;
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
}
