// Which of the owner's two pictures the meadow takes its colour from (milestone 17, for owner.md). The owner said their
// second picture "has better coloring", and the meadow has had its colour since art round 12; before that, round 11 had
// the first picture's, more vivid. So that the owner can say which they meant, a strip of our grass with a broad tree
// on it is shown twice: as the game paints it now, and with each tone of grass, leaf, bark and earth turned to round
// 11's (git show ec6c92a:src/Game.Client/Art/Palette.cs), each beside a tree of the owner's from that picture. Only the
// colour differs: the shapes are today's. Shown, never scored. The hub is Subjects.cs; the sheet is colourings.png
// (Lab.Report.cs).

using Engine.Graphics;
using Game.Art;
using Game.Content;

namespace ArtLab;

public static partial class Subjects
{
    // Round 11's ramps beside today's, tone for tone: grass's own ramp and its two tones of its own (its darkest is its
    // ramp's second since art round 25), the leaf's, the bark's and the earth's.
    static readonly (Rgba[] Now, Rgba[] Then)[] FirstColouring =
    [
        (Palette.Meadow, Hexes("#235526", "#307727", "#3a8528", "#46952a", "#54a42d", "#69b62f", "#86ca35", "#ace154")),
        (Hexes("#34702d", "#20482a"), Hexes("#2c6a26", "#1d4424")),
        (Palette.Canopy, Hexes("#1d4221", "#285d26", "#347128", "#438629", "#63aa2c", "#8dca30", "#b4e23e")),
        (Palette.Bark, Hexes("#3a2a1c", "#553a22", "#74502a", "#946a34", "#b58a48", "#dcb46c")),
        (Palette.Earth, Hexes("#463630", "#58453a", "#6a5446", "#7a6250", "#8c735c")),
    ];

    static Rgba[] Hexes(params string[] hexes) => [.. hexes.Select(Rgba.Hex)];

    /// <summary>
    /// The strip in each colouring, each beside the owner's tree from that picture: the first picture's, then the
    /// second's, which is the game's now.
    /// </summary>
    public static List<(string Name, PixelCanvas Picture)> Colourings()
    {
        var art = new ArtLibrary();
        (PixelCanvas now, _) = InSetting("colourings", ThingOf(Tiles.LeafTree, 1, art), art, 200, 100, 60, 94);
        PixelCanvas Part(string name) => Png.Read(PathOf("docs", "art", "references", "parts", name + ".png"));
        return
        [
            ("your first picture", Part("owner-tree-broad-a")),
            ("ours in its colouring (art round 11's, vivid)", Turned(now)),
            ("your second picture", Part("owner-tree-broad-c")),
            ("ours in its colouring: the game now", now),
        ];
    }

    /// <summary>
    /// A picture with each of today's tones of grass, leaf, bark and earth turned to round 11's: a tone of a ramp to the
    /// same tone of the old one, and any other colour moved as the nearest tone of a ramp moved.
    /// </summary>
    public static PixelCanvas Turned(PixelCanvas picture)
    {
        var turned = new PixelCanvas(picture.Width, picture.Height);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                Rgba c = picture.GetPixel(x, y);
                if (c.A == 0) continue;
                (Rgba from, Rgba to) = (c, c);
                int nearest = int.MaxValue;
                foreach ((Rgba[] now, Rgba[] then) in FirstColouring)
                    for (int i = 0; i < now.Length; i++)
                    {
                        int d = (now[i].R - c.R) * (now[i].R - c.R) + (now[i].G - c.G) * (now[i].G - c.G) + (now[i].B - c.B) * (now[i].B - c.B);
                        if (d < nearest) (nearest, from, to) = (d, now[i], then[i]);
                    }
                turned.SetPixel(x, y, new Rgba((byte)Math.Clamp(c.R + to.R - from.R, 0, 255), (byte)Math.Clamp(c.G + to.G - from.G, 0, 255), (byte)Math.Clamp(c.B + to.B - from.B, 0, 255), c.A));
            }
        return turned;
    }
}
