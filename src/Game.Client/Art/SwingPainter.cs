// What is seen of a stroke (decision 0244): the sword, all the way from where it is drawn back to where it comes to rest, and the trail it leaves. The trail is worked out from where the blade is and where it was, never from a picture of a stroke, so
// it goes whichever way somebody aims and as far as the blow reaches, and each sword's is of what that sword is of. All of it is painted anew for each frame it is seen in, into pictures that are kept: what of the trail is beyond whoever strikes and what is on this side of them, the sword and what of it shines, and the
// shade of all that on the ground. Where there is rock it is cut off, for a wall stands higher than a blade goes.
//   SwingPainter.Arc.cs     an arc, and what the edges of the swords do to it
//   SwingPainter.Extras.cs  stars on it, and the flames that stand up from a blade that burns
//   SwingPainter.Line.cs    a thrust: one line of light, a star at its end, and the wind of it
//   SwingPainter.Down.cs    a stroke over the head, and what it does to the ground
// SwordPicture.cs is the sword, SwingLook.cs what its strokes are like, Scene.Swings.cs moves it all. tools/mockups/swordart/arc.py has the same in Python: how it was drawn, and what else it might have been.

using Engine.Graphics;

namespace Game.Art;

public sealed partial class SwingPainter
{
    /// <summary>How far the pictures reach from their middle, which is over the feet of whoever strikes, as high as a blade goes round (High).</summary>
    public const int Far = 84, High = 9;
    const int Side = 2 * Far + 1;

    /// <summary>What of the arc is beyond whoever strikes, farther up the screen; and what is on this side of them.</summary>
    public PixelCanvas Beyond { get; } = new(Side, Side);
    public PixelCanvas Before { get; } = new(Side, Side);

    /// <summary>What of a trail lets things be seen through it: its inner side, and all of it toward its tail.</summary>
    public PixelCanvas Haze { get; } = new(Side, Side);

    /// <summary>The sword, and what of it shines.</summary>
    public PixelCanvas Blade { get; } = new(Side, Side);
    public PixelCanvas BladeGlow { get; } = new(Side, Side);

    /// <summary>What there is of it on the ground: its shade, and what the ground suffers.</summary>
    public PixelCanvas Ground { get; } = new(Side, Side);

    // One thing under way, before it is laid into the pictures, and as far as it goes.
    readonly PixelCanvas layer = new(Side, Side);
    (int Left, int Top, int Right, int Bottom) box = (0, 0, -1, -1);

    // The rock round about, a tile at a time, from the tile at (rockX, rockY), whose corner lies (offX, offY) from the pictures'.
    const int RockSide = 13, Tile = 16;
    readonly bool[] rock = new bool[RockSide * RockSide];
    int rockX, rockY, offX, offY;
    bool anyRock;

    static readonly uint ShadeTone = Share(new Rgba(12, 14, 22), 0.17);

    /// <summary>Clears them for another frame, for somebody whose feet are there, in art pixels of the world.</summary>
    public void Begin(double footX, double footY)
    {
        Beyond.Edit().Clear();
        Before.Edit().Clear();
        Haze.Edit().Clear();
        Blade.Edit().Clear();
        BladeGlow.Edit().Clear();
        Ground.Edit().Clear();
        (int left, int top) = ((int)Math.Round(footX) - Far, (int)Math.Round(footY) - Far);
        (rockX, rockY) = (Math.DivRem(left, Tile, out offX), Math.DivRem(top, Tile, out offY));
        if (offX < 0) (rockX, offX) = (rockX - 1, offX + Tile);
        if (offY < 0) (rockY, offY) = (rockY - 1, offY + Tile);
        Array.Clear(rock);
        anyRock = false;
    }

    /// <summary>The tiles that may be in the way, from the first across and down, so many each way: whoever paints says which of them are rock (Rock).</summary>
    public (int X, int Y, int Many) Tiles => (rockX, rockY, RockSide);

    public void Rock(int x, int y) => anyRock = rock[(y - rockY) * RockSide + x - rockX] = true;

    // Whether what is seen there is in rock, or hidden by it: it goes by the ground under it, which is as much lower on the screen as it is high, and the pictures' middle is that much over the feet.
    bool InRock(int x, int y) => anyRock && rock[(y + offY) / Tile * RockSide + (x + offX) / Tile];

    /// <summary>The sword itself, held there (from the middle), pointing so many degrees round; `bend` and `size` as SwordPicture.Paint has them.</summary>
    public void Sword(SwordPicture sword, double x, double y, double degrees, double bend, double size, bool mirrored)
    {
        (int left, int top, int right, int bottom) = sword.Paint(Blade, BladeGlow, Far + (int)Math.Round(x), Far + (int)Math.Round(y), degrees, bend, size, mirrored);
        if (!anyRock) return;
        Span<uint> blade = Blade.Edit(), glow = BladeGlow.Edit();
        for (int py = top; py <= bottom; py++)
            for (int px = left; px <= right; px++)
                if (blade[py * Side + px] != 0 && InRock(px, py)) blade[py * Side + px] = glow[py * Side + px] = 0;
    }

    // ---- one thing under way ----

    // Makes room for something that lies between these, from the middle of the pictures.
    void Bounds(double left, double top, double right, double bottom)
    {
        box = (Math.Max(0, Far + (int)Math.Floor(left)), Math.Max(0, Far + (int)Math.Floor(top)), Math.Min(Side - 1, Far + (int)Math.Ceiling(right)), Math.Min(Side - 1, Far + (int)Math.Ceiling(bottom)));
        Span<uint> all = layer.Edit();
        for (int y = box.Top; y <= box.Bottom; y++) all.Slice(y * Side + box.Left, Math.Max(0, box.Right - box.Left + 1)).Clear();
    }

    void Dot(int x, int y, uint tone)
    {
        if (x >= box.Left && x <= box.Right && y >= box.Top && y <= box.Bottom) layer.Edit()[y * Side + x] = tone;
    }

    // Lays what is under way into the pictures: what lies above a line on the screen beyond whoever strikes, what lies below it on this side of them. A pixel with none beside it is left out. `shade`: whether it is felt on the ground.
    void Settle(double split, bool shade = true)
    {
        ReadOnlySpan<uint> from = layer.Pixels;
        Span<uint> beyond = Beyond.Edit(), before = Before.Edit(), haze = Haze.Edit(), ground = Ground.Edit();
        for (int y = box.Top; y <= box.Bottom; y++)
        {
            Span<uint> to = y - Far < split ? beyond : before;
            for (int x = box.Left; x <= box.Right; x++)
            {
                int at = y * Side + x;
                uint colour = from[at];
                if (colour == 0) continue;
                if ((x == box.Left || from[at - 1] == 0) && (x == box.Right || from[at + 1] == 0) && (y == box.Top || from[at - Side] == 0) && (y == box.Bottom || from[at + Side] == 0)) continue;
                if (InRock(x, y)) continue;
                bool whole = colour >> 24 == 255;
                (whole ? to : haze)[at] = colour;
                if (whole && shade && y + High < Side) ground[at + High * Side] = ShadeTone;
            }
        }
    }

    // So much of a colour, as pictures hold it.
    static uint Share(Rgba of, double share) => of.WithAlpha((byte)Math.Round(255 * Clamp(share))).Packed;

    // What is seen of a trail: one of its five tones, whole; or, from Thin on, less and less of it, so that one sees through it.
    const int Thin = 5, Kinds = 8;
    static uint Toned(SwingLook look, int kind) => kind < Thin ? look.Tones[kind] : (kind - Thin) switch { 0 => look.Hazes[0], 1 => look.Hazes[1], _ => look.Hazes[2] };

    // Of nine looks at a pixel, what most of them saw, from 0; -1 if most saw nothing.
    static int Most(ReadOnlySpan<sbyte> seen)
    {
        int many = 0, best = -1, most = 0;
        foreach (sbyte tone in seen) if (tone >= 0) many++;
        if (many < 5) return -1;
        for (int tone = 0; tone < Kinds; tone++)
        {
            int n = 0;
            foreach (sbyte other in seen) if (other == tone) n++;
            if (n > most) (best, most) = (tone, n);
        }
        return best;
    }

    // A chance for each whole number, always the same: the one the mock-ups draw with.
    static double Some(double of, int what = 0)
    {
        double q = Math.Sin(of * 127.1 + what * 311.7) * 43758.5453;
        return q - Math.Floor(q);
    }

    static double Part(double x) => x - Math.Floor(x);
    static double Clamp(double x) => Math.Clamp(x, 0, 1);
    static double Wrapped(double degrees) => degrees - 360 * Math.Floor((degrees + 180) / 360);
}
