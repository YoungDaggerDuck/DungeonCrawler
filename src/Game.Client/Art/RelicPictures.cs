// What flies from the swords there is only one of and what they call up (decision 0238): some of it drawn pixel by pixel (tools/mockups/relicbits.py, RelicDrawings.g.cs), and what has to go any way at all, light, water and fire, worked out here. Each is made when it is first asked for, and kept.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed partial class RelicPictures
{
    public const int Ways = ToolArt.Ways, ArcWays = 32, ArcMoments = 3;

    /// <summary>The stones that dig themselves up.</summary>
    public RisingStones Rising { get; } = new();

    static Picture Of(Drawing d) => new(d.Colour(), d.OriginX, d.OriginY, d.Shining());

    public readonly Picture[] Jellies = [.. RelicDrawings.Jellies.Select(Of)], Stars = [.. RelicDrawings.Stars.Select(Of)];

    readonly PixelCanvas?[] feathers = new PixelCanvas?[Ways], splinters = new PixelCanvas?[2 * Ways], arcs = new PixelCanvas?[ArcWays * ArcMoments], bees = new PixelCanvas?[4];

    public PixelCanvas Feather(int way) => feathers[way] ??= Turned(RelicDrawings.Feathers[0], way);
    public PixelCanvas Splinter(int hue, int way) => splinters[hue * Ways + way] ??= Turned(RelicDrawings.Splinters[hue], way);
    public PixelCanvas Bee(bool east, int beat) => bees[(east ? 2 : 0) + (beat & 1)] ??= BeeArt.Of(east, beat & 1);

    static PixelCanvas Turned(Drawing d, int way) => ToolArt.Round(d.Colour(), d.Width / 2.0, d.Height / 2.0, 0, way, d.Width + 5 | 1);

    static readonly Rgba[] Glare = [Rgba.Hex("#d67a30"), Rgba.Hex("#f8ae42"), Rgba.Hex("#ffdc68"), Rgba.Hex("#fff3b4"), Rgba.Hex("#fffef4")];

    /// <summary>A cut of light on its way, pointing one of thirty-two ways: a crescent, whole and sharp at both ends, white before and cooler behind, its hinder edge torn into rays; a little thinner from moment to moment. Its middle is on what flies.</summary>
    public PixelCanvas Arc(int way, int moment) => arcs[way * ArcMoments + moment] ??= PaintArc(way, moment);

    static PixelCanvas PaintArc(int way, int moment)
    {
        const int Side = 47;
        const double Round = 19, Off = 10;
        // Between a circle and a larger one that lies behind it: that is a crescent, and its ends come to a point of themselves.
        double thick = 7.5 - 1.5 * moment, larger = Round + Off - thick;
        var picture = new PixelCanvas(Side, Side);
        (double sin, double cos) = Math.SinCos(way * Math.Tau / ArcWays);
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                double dx = x - Side / 2, dy = y - Side / 2, u = dx * cos + dy * sin + Round - 6, v = dy * cos - dx * sin, before = Round - Math.Sqrt(u * u + v * v), behind = Math.Sqrt((u + Off) * (u + Off) + v * v) - larger;
                // (Rays: what lies behind is torn, longer here and shorter there.)
                double torn = (Hash.Hash2((int)Math.Floor(v / 1.6 + 100), moment, 161) - 0.35) * 3.5;
                if (before < 0 || behind < -Math.Max(0, torn) || u < 0) continue;
                double deep = behind < 0 ? 1 : before / (before + behind + 0.01);
                picture.SetPixel(x, y, Glare[deep < 0.24 ? 4 : deep < 0.44 ? 3 : deep < 0.66 ? 2 : deep < 0.88 ? 1 : 0]);
            }
        return picture;
    }

    // What is seen for a moment where a blade meets somebody: one short cut, in the colours of the sword; and how many ways it may lie.
    public const int ImpactMoments = 2, ImpactLooks = 4;
    readonly Dictionary<int, PixelCanvas> impacts = [];

    /// <summary>The blade of one has met somebody: at one of two moments, one of four looks.</summary>
    public PixelCanvas Impact(Feat feat, int look, int moment)
    {
        int key = ((int)feat * ImpactLooks + look) * ImpactMoments + moment;
        if (!impacts.TryGetValue(key, out PixelCanvas? picture)) impacts[key] = picture = PaintImpact(TonesOf(feat), look, moment);
        return picture;
    }

    static Rgba[] TonesOf(Feat feat) => feat switch
    {
        Feat.Stones => [Rgba.Hex("#4fc8a8"), Rgba.Hex("#9cf9d2"), Rgba.Hex("#f6fff9")],
        Feat.Feathers => [Rgba.Hex("#5c70f0"), Rgba.Hex("#a59ae2"), Rgba.Hex("#fbf6ff")],
        Feat.Jelly => [Rgba.Hex("#79c84e"), Rgba.Hex("#daf996"), Rgba.Hex("#fdfff2")],
        Feat.Fire => [Rgba.Hex("#e05632"), Rgba.Hex("#ffc64c"), Rgba.Hex("#fffde4")],
        Feat.Splinters => [Rgba.Hex("#b276e8"), Rgba.Hex("#fa92ce"), Rgba.Hex("#ffffff")],
        Feat.Stars => [Rgba.Hex("#6394f6"), Rgba.Hex("#ffe08a"), Rgba.Hex("#ffffff")],
        Feat.Tide or Feat.Call => [Rgba.Hex("#4796b4"), Rgba.Hex("#b4ece6"), Rgba.Hex("#f6fffc")],
        Feat.Petals => [Rgba.Hex("#d6628a"), Rgba.Hex("#ffcada"), Rgba.Hex("#ffffff")],
        Feat.Sting => [Rgba.Hex("#ee9e34"), Rgba.Hex("#ffe876"), Rgba.Hex("#fffde8")],
        _ => [Rgba.Hex("#f29c36"), Rgba.Hex("#ffe06c"), Rgba.Hex("#fffde0")],
    };

    static PixelCanvas PaintImpact(Rgba[] tones, int look, int moment)
    {
        const int Side = 31;
        var picture = new PixelCanvas(Side, Side);
        (double sin, double cos) = Math.SinCos(-0.9 + 0.55 * look + (look % 2 == 0 ? 0 : 1.5));
        double half = moment == 0 ? 10 : 13.5, thick = moment == 0 ? 2.1 : 1.0;
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                double dx = x - Side / 2, dy = y - Side / 2, along = (dx * cos + dy * sin) / half, aside = Math.Abs(dy * cos - dx * sin);
                if (Math.Abs(along) > 1 || moment == 1 && Math.Abs(along) < 0.35) continue;
                double broad = thick * (1 - along * along) + 0.3;
                if (aside <= broad) picture.SetPixel(x, y, tones[aside < broad * 0.5 ? 2 : aside < broad * 0.85 ? 1 : 0]);
            }
        return picture;
    }
}
