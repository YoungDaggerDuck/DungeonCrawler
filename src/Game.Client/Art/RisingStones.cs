// The stones that dig themselves up out of the ground (decision 0245; Old Stone's Tooth's third stroke): each of four, at each of its moments, made when it is first asked for. The stone is of its own grey; the plates of the floor round it, and the earth under those, are of whatever ground it
// comes up out of (StoneDrawings.g.cs says only how light each pixel is, and what it is of; tools/mockups/risingstones.py makes them).

using Engine.Graphics;
using Game.Art.Terrain;

namespace Game.Art;

public sealed class RisingStones
{
    /// <summary>For how long one is seen, in seconds since its ground first moved.</summary>
    public const double Lasts = 56 / 60.0;

    // To the 26th tick there is a picture to every second one, and from the 42nd again; between them it stands.
    const int Until = 26, From = 42, Still = Until / 2;

    // (Cooler than it was drawn to be seen, as all the rock of the caves is: a torch's light is warm.)
    static readonly Rgba[] Stone = [Rgba.Hex("#373048"), Rgba.Hex("#4c4461"), Rgba.Hex("#675e7e"), Rgba.Hex("#857c9c"), Rgba.Hex("#a299b6"), Rgba.Hex("#c0b8d0"), Rgba.Hex("#dcd5e8")];
    static readonly double[] Floor = [0.62, 0.84, 1.06, 1.26], Earth = [0.44, 0.60, 0.78, 0.96];
    static readonly Rgba Shade = new(30, 24, 44, 86);

    readonly Dictionary<(int Stone, int Moment, ushort Ground), Picture> made = [];

    public static int MomentAt(double since)
    {
        int tick = (int)(since * 60 + 1e-6);
        return tick < Until ? tick / 2 : tick < From ? Still : Math.Min(StoneDrawings.All[0].Length - 1, Still + 1 + (tick - From) / 2);
    }

    /// <summary>One of the four, at one of its moments, out of a kind of ground. Its foot is the middle of where it stands.</summary>
    public Picture At(int stone, int moment, ushort ground)
    {
        if (made.TryGetValue((stone, moment, ground), out Picture? picture)) return picture;
        StoneDrawings.Moment of = StoneDrawings.All[stone][moment];
        string[] rows = of.Rows.Split('/');
        (int wide, int high) = (rows[0].Length, rows.Length);
        Rgba body = Body(ground);
        var colour = new PixelCanvas(wide, high);
        var cast = new PixelCanvas(wide + 5, high + 3);
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                char c = rows[y][x];
                if (c == '.') continue;
                colour.SetPixel(x, y, c >= 'a' ? Stone[c - 'a'] : c >= 'E' ? Times(body, Earth[c - 'E'], warm: true) : Times(body, Floor[c - 'A'], warm: false));
                // (Its shade lies to the lower right, thrown by what is near the ground.)
                if (of.Y + y > -9) for (int q = 1; q <= 4; q++) cast.SetPixel(x + q, y + (q + 1) / 2, Shade);
            }
        return made[(stone, moment, ground)] = new Picture(colour, -of.X, -of.Y) { Cast = cast };
    }

    // What a ground is mostly of: between the tones of its body.
    static Rgba Body(ushort ground)
    {
        if (!TerrainLooks.HasGround(ground)) return Rgba.Hex("#8a7a70");
        Rgba[] tones = TerrainLooks.Ground(ground).Tones;
        return Rgba.Lerp(tones[Math.Min(2, tones.Length - 1)], tones[Math.Min(3, tones.Length - 1)], 128);
    }

    static Rgba Times(Rgba c, double much, bool warm) => new((byte)Math.Min(255, c.R * much * (warm ? 1.08 : 1)), (byte)Math.Min(255, c.G * much * (warm ? 0.94 : 1)), (byte)Math.Min(255, c.B * much * (warm ? 0.86 : 1)));
}
