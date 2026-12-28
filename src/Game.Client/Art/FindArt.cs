// What is seen round the finds of the shore and what comes of them (decision 0168): the light of a pearl on the water and in its shell, as the owner saw it in the clam's film; the light out of a chest; the jelly that floats along; a compass's needle; the flash of a gun. Painted here or written out by tools/mockups/export_finds.py, once each, and kept.

using Engine.Graphics;

namespace Game.Art;

public sealed class FindArt
{
    /// <summary>The light of a pearl of each kind of clam; and of the four sparks that go up from one, the arms of each (their middles are white).</summary>
    public static readonly Rgba CoralLight = new(255, 214, 226), VioletLight = new(214, 198, 255);
    public static readonly Rgba[] Sparks = [new(255, 150, 214), new(255, 214, 96), new(150, 240, 255), new(206, 160, 255)];

    /// <summary>How far a pearl's light reaches on the water about it, and in its shell, in art pixels.</summary>
    const int PoolReach = 25, ShellReach = 13;

    readonly PixelCanvas?[] pools = new PixelCanvas?[2], shells = new PixelCanvas?[2 * 6], needles = new PixelCanvas?[ToolArt.Ways], flashes = new PixelCanvas?[ToolArt.Ways * 2];
    readonly Picture?[] jelly = new Picture?[8];
    PixelCanvas? chest;

    /// <summary>The pool of light a pearl lays on the water round its clam: in steps, its own colour, and to be laid in full.</summary>
    public PixelCanvas Pool(bool violet)
    {
        ref PixelCanvas? made = ref pools[violet ? 1 : 0];
        if (made != null) return made;
        made = new PixelCanvas(2 * PoolReach + 1, 2 * PoolReach - 3);
        for (int y = 0; y < made.Height; y++)
            for (int x = 0; x < made.Width; x++)
            {
                double dx = x - made.Width / 2, dy = (y - made.Height / 2) * 1.1, k = Math.Round(Math.Pow(Math.Clamp(1 - Math.Sqrt(dx * dx + dy * dy) / PoolReach, 0, 1), 1.2) * 9) / 9;
                if (k > 0) made.SetPixel(x, y, (violet ? VioletLight : CoralLight).WithAlpha((byte)(k * 255)));
            }
        return made;
    }

    /// <summary>And what it lights of the shell it lies in, in one of the clam's pictures: white, to be added; the pearl itself is left as it is.</summary>
    public PixelCanvas InShell(bool violet, int frame)
    {
        ref PixelCanvas? made = ref shells[(violet ? 6 : 0) + frame];
        if (made != null) return made;
        Drawing clam = (violet ? FindDrawings.VioletClam : FindDrawings.CoralClam)[frame].Behind!;
        made = new PixelCanvas(clam.Width, clam.Height);
        for (int y = 0; y < clam.Height; y++)
            for (int x = 0; x < clam.Width; x++)
            {
                if (clam.Rows[y][x] == '.') continue;
                double dx = x + 0.5 - clam.OriginX - FindDrawings.PearlX, dy = (y - clam.OriginY - FindDrawings.PearlY) * 1.1, far = Math.Sqrt(dx * dx + dy * dy), k = far < 4.4 ? 0 : Math.Round(Math.Pow(Math.Clamp(1 - far / ShellReach, 0, 1), 1.3) * 8) / 8;
                if (k > 0) made.SetPixel(x, y, new Rgba(255, 255, 255, (byte)(k * 200)));
            }
        return made;
    }

    /// <summary>The gold light that stands over an open chest: broad at its lid, gone a tile and a half above it, in beams. To be added.</summary>
    public PixelCanvas Chest()
    {
        if (chest != null) return chest;
        const int wide = 46, high = 40;
        chest = new PixelCanvas(wide, high);
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                double up = (high - y) / (double)high, dx = (x + 0.5 - wide / 2.0) / (8.5 + 13 * up), beam = 0.62 + 0.38 * Math.Sin((x + 0.5 - wide / 2.0) / (0.55 + 0.9 * up) * 0.55 + 0.7);
                double k = Math.Round(Math.Clamp(1 - dx * dx, 0, 1) * Math.Pow(1 - up, 1.25) * beam * 9) / 9;
                if (k > 0) chest.SetPixel(x, y, new Rgba(255, 206, 110, (byte)(k * 190)));
            }
        return chest;
    }

    /// <summary>The jelly out of its jar, at one of the eight pictures of a beat of its bell: all of it shines.</summary>
    public Picture Jelly(int beat)
    {
        ref Picture? made = ref jelly[beat & 7];
        if (made != null) return made;
        Drawing drawn = FindDrawings.Jelly[beat & 7];
        return made = new Picture(drawn.Colour(), drawn.OriginX, drawn.OriginY, drawn.Colour());
    }

    /// <summary>A compass's needle, pointing one of sixteen ways (0 is east, then as the clock turns): its red half where it points, a white one behind it, a brass pin between them.</summary>
    public PixelCanvas Needle(int way)
    {
        ref PixelCanvas? made = ref needles[(way % ToolArt.Ways + ToolArt.Ways) % ToolArt.Ways];
        if (made != null) return made;
        const int side = 17;
        made = new PixelCanvas(side, side);
        double turn = way * 2 * Math.PI / ToolArt.Ways, cos = Math.Cos(turn), sin = Math.Sin(turn);
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                double dx = x - side / 2, dy = y - side / 2, along = dx * cos + dy * sin, across = -dx * sin + dy * cos, wide = along >= 0 ? 2.3 * (1 - along / 8.2) : 1.9 * (1 + along / 6.2);
                if (Math.Abs(across) > wide) continue;
                bool light = across < 0 == (cos - sin > 0); // (the light is at the upper left)
                made.SetPixel(x, y, along * along + across * across < 2.4 ? Rgba.Hex("#ffd35c") : along >= 0 ? Rgba.Hex(light ? "#f2675a" : "#b42f3a") : Rgba.Hex(light ? "#fbfcff" : "#b9c2d6"));
            }
        return made;
    }

    /// <summary>The fire at a gun's mouth, one of two pictures: a star drawn out along the way it was fired. To be added.</summary>
    public PixelCanvas Flash(int way, int step)
    {
        ref PixelCanvas? made = ref flashes[(way % ToolArt.Ways + ToolArt.Ways) % ToolArt.Ways * 2 + (step & 1)];
        if (made != null) return made;
        const int side = 29;
        made = new PixelCanvas(side, side);
        double turn = way * 2 * Math.PI / ToolArt.Ways, cos = Math.Cos(turn), sin = Math.Sin(turn), big = step == 0 ? 1 : 0.72;
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                double dx = x - side / 2, dy = y - side / 2, along = dx * cos + dy * sin, across = Math.Abs(-dx * sin + dy * cos);
                double ahead = along >= 0 ? Math.Max(1 - (along / (13 * big) + across / (3.1 * big)), 1 - (Math.Abs(along - across * 1.1) / (2.4 * big) + across / (8.5 * big))) : 1 - (-along / (3.5 * big) + across / (5.5 * big));
                if (ahead <= 0) continue;
                made.SetPixel(x, y, ahead > 0.55 ? new Rgba(255, 250, 226) : ahead > 0.3 ? new Rgba(255, 214, 120, 235) : new Rgba(255, 142, 56, 190));
            }
        return made;
    }
}
