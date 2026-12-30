// What flies from the swords there is only one of and what they call up (decision 0238): some of it drawn pixel by pixel (tools/mockups/relicbits.py, RelicDrawings.g.cs), and what has to go any way at all, light, water and fire, worked out here. Each is made when it is first asked for, and kept.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed partial class RelicPictures
{
    public const int Ways = ToolArt.Ways, ArcWays = 32, ArcMoments = 3, WaveMoments = 5, Flames = 8, FlameSizes = 4, Splashes = 10;

    static Picture Of(Drawing d) => new(d.Colour(), d.OriginX, d.OriginY, d.Shining());

    public readonly Picture[] Fangs = [.. RelicDrawings.Fangs.Select(Of)], Jellies = [.. RelicDrawings.Jellies.Select(Of)], Stars = [.. RelicDrawings.Stars.Select(Of)];

    readonly PixelCanvas?[] feathers = new PixelCanvas?[Ways], splinters = new PixelCanvas?[2 * Ways], arcs = new PixelCanvas?[ArcWays * ArcMoments], waves = new PixelCanvas?[Ways * WaveMoments], flames = new PixelCanvas?[FlameSizes * Flames], bees = new PixelCanvas?[4];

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

    static readonly Rgba[] Sea = [Rgba.Hex("#14566a"), Rgba.Hex("#1f7f93"), Rgba.Hex("#46b8b4"), Rgba.Hex("#a6ecdc"), Rgba.Hex("#ffffff")];

    /// <summary>A wave that runs over the ground on dry land: two tiles broad, its crest half a tile high, white along the top and clear under it; behind it the water runs out in lace. Seen as it is from whichever side it goes.</summary>
    public PixelCanvas Wave(int way, int moment) => waves[way * WaveMoments + moment] ??= PaintWave(way, moment);

    static PixelCanvas PaintWave(int way, int moment)
    {
        const int Wide = 2 * WaveX + 1, High = 96;
        const double Half = 18, Flat = 0.80;
        var picture = new PixelCanvas(Wide, High);
        (double sin, double cos) = Math.SinCos(way * Math.Tau / Ways);
        double tall = moment switch { 0 => 6, 4 => 5, _ => 11 };
        for (int x = 0; x < Wide; x++)
        {
            // Down the picture, from what is farthest to what is nearest: each piece of the water is laid where it is seen, over what lies behind it, and what falls away toward us is seen from its side.
            int last = -1;
            double was = 0;
            for (double j = -WaveY; j < High - WaveY; j += 0.3)
            {
                double px = x - WaveX, py = j / Flat, v = py * cos - px * sin, u = px * cos + py * sin, there = 1 - v * v / (Half * Half), back = 6 - v * v / 32 - u, runs = there <= 0.02 ? 0 : 17 * Math.Sqrt(there);
                bool on = back >= 0 && back <= runs;
                // (Where the water ends its side goes down to the ground.)
                if (!on && (last < 0 || was > 6)) { last = -1; continue; }
                double crest = there <= 0.02 ? 0 : tall * Math.Pow(there, 0.62), part = !on ? 0 : back < 3 ? Math.Sqrt(back / 3) : Math.Pow(Math.Max(0, 1 - (back - 3) / 12), 1.7), ends = on ? back / runs : 1;
                int at = (int)Math.Round(WaveY + j - crest * part), tone;
                if (!on || back < 2.2) tone = part > 0.90 ? 4 : part > 0.70 ? 3 : part > 0.40 ? 2 : part > 0.14 ? 1 : 0;
                else if (back < 6.2) tone = Noise.VNoise(u * 0.5, v * 0.5 + moment, 172) > 0.24 ? 4 : 3;
                else
                {
                    tone = Math.Abs(Noise.VNoise(u * 0.22 - moment * 0.7, v * 0.17, 171) - 0.5) < 0.045 + 0.05 * ends ? 4 : ends < 0.44 ? 2 : ends < 0.70 ? 1 : 0;
                    if (ends > 0.55 && tone != 4 && Noise.VNoise(u * 0.3, v * 0.3 + 40, 173) > 1.35 - ends) { (last, was) = (at, back); continue; }
                }
                for (int y = last < 0 ? at : Math.Min(at, last + 1); y <= at; y++) Put(x, y, Sea[tone]);
                (last, was) = (on ? at : -1, back);
            }
        }
        return picture;

        void Put(int px, int py, Rgba tone)
        {
            if (px >= 0 && py >= 0 && px < Wide && py < High) picture.SetPixel(px, py, tone);
        }
    }

    /// <summary>The pixel of a wave's picture that is its middle on the ground.</summary>
    public const int WaveX = 40, WaveY = 54;

    /// <summary>Water that has come down on dry ground, at one of its moments: a ring of foam that runs out and breaks into lace, and the ground wet inside it.</summary>
    public PixelCanvas Splashed(int moment) => splashes[moment] ??= PaintSplash(moment);
    readonly PixelCanvas?[] splashes = new PixelCanvas?[Splashes];

    static PixelCanvas PaintSplash(int moment)
    {
        const int Wide = 97, High = 71;
        const double Flat = 0.72;
        var picture = new PixelCanvas(Wide, High);
        double t = (moment + 0.5) / Splashes, ring = 6 + 22 * Math.Pow(t, 0.62), thick = 1.5 + 5 * (1 - t);
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++)
            {
                double dx = x - Wide / 2, dy = (y - High / 2) / Flat, far = Math.Sqrt(dx * dx + dy * dy), way = Math.Atan2(dy, dx), bent = ring * (1 + 0.055 * Math.Sin(way * 5 + 1) + 0.035 * Math.Sin(way * 9 + 2.4)), off = bent - far, second = bent * 0.58 - far;
                if (off < 0) continue;
                double holes = Noise.VNoise(x / 2.6 + 30, y / 2.2, 182);
                if (off < thick && holes > 0.16 + 0.66 * t * (0.4 + 0.6 * off / thick)) picture.SetPixel(x, y, Sea[off < 1.4 ? 4 : off < thick * 0.5 ? 3 : 2]);
                else if (second is > 0 and < 2.4 && t is > 0.12 and < 0.66 && holes > 0.34 + 0.5 * t) picture.SetPixel(x, y, Sea[3]);
                else if (t < 0.94)
                {
                    // Water, deeper toward its middle and light over the shallows at its rim, with a glint here and there; it sinks away as the ring goes out.
                    double deep = Math.Min(1, off / (0.75 * bent)), glint = (y & 1) == 0 ? Noise.VNoise(x / 4.2 + 11 + moment * 0.35, y * 1.9 + 7, 183) : 0;
                    Rgba of = glint > 0.84 ? Sea[4] : deep < 0.34 ? Sea[3] : deep < 0.66 ? Sea[2] : Sea[1];
                    picture.SetPixel(x, y, of.WithAlpha((byte)((glint > 0.84 ? 190 : deep < 0.34 ? 120 : 158) * Math.Min(1, (0.94 - t) / 0.4))));
                }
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
        Feat.Fangs => [Rgba.Hex("#4fc8a8"), Rgba.Hex("#9cf9d2"), Rgba.Hex("#f6fff9")],
        Feat.Feathers => [Rgba.Hex("#5c70f0"), Rgba.Hex("#a59ae2"), Rgba.Hex("#fbf6ff")],
        Feat.Jelly => [Rgba.Hex("#79c84e"), Rgba.Hex("#daf996"), Rgba.Hex("#fdfff2")],
        Feat.Fire => [Rgba.Hex("#e05632"), Rgba.Hex("#ffc64c"), Rgba.Hex("#fffde4")],
        Feat.Splinters => [Rgba.Hex("#b276e8"), Rgba.Hex("#fa92ce"), Rgba.Hex("#ffffff")],
        Feat.Stars => [Rgba.Hex("#6394f6"), Rgba.Hex("#ffe08a"), Rgba.Hex("#ffffff")],
        Feat.Tide or Feat.Whale => [Rgba.Hex("#4796b4"), Rgba.Hex("#b4ece6"), Rgba.Hex("#f6fffc")],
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

    static readonly Rgba[] Fire = [Rgba.Hex("#a4383e"), Rgba.Hex("#e05632"), Rgba.Hex("#fb8f32"), Rgba.Hex("#ffc64c"), Rgba.Hex("#ffeb8c"), Rgba.Hex("#fffde4")];

    /// <summary>A flame of the wave of fire, of four sizes, at one of eight moments: broad at its foot, licking up, its tongue torn off now and then. Its foot is the middle of its last row.</summary>
    public PixelCanvas Flame(int size, int moment) => flames[size * Flames + moment] ??= PaintFlame(size, moment);

    static PixelCanvas PaintFlame(int size, int moment)
    {
        (int wide, int high) = size switch { 0 => (9, 11), 1 => (13, 17), 2 => (17, 25), _ => (21, 33) };
        var picture = new PixelCanvas(wide, high);
        double t = moment * Math.Tau / Flames, tall = (high - 3) * (0.90 + 0.10 * Math.Sin(t));
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                double u = (high - 0.5 - y) / tall;
                if (u > 1.1) continue;
                // Two tongues that swing against each other, the second lower.
                double heat = 0;
                for (int k = 0; k < 2; k++)
                {
                    double top = k == 0 ? 1 : 0.66 + 0.10 * Math.Sin(t * 2 + 1), w = u / top;
                    if (w > 1) continue;
                    double middle = wide / 2.0 - 0.5 + (k == 0 ? 0.6 : -1.6) * wide / 11 + wide * 0.16 * w * Math.Sin(t + k * 2.4 - 4.2 * w), half = wide * (k == 0 ? 0.42 : 0.31) * Math.Min(1, 0.42 + 2.9 * Math.Max(0, w)) * Math.Pow(1 - w, 0.70) * (0.78 + 0.9 * w * (1 - w)), off = Math.Abs(x - middle) / Math.Max(0.5, half);
                    if (off < 1) heat = Math.Max(heat, (1 - off * off) * (1 - 0.80 * w) * Math.Min(1, 0.62 + 2.2 * Math.Max(0, w)) + 0.05);
                }
                if (heat <= 0) continue;
                picture.SetPixel(x, y, Fire[heat > 0.80 ? 5 : heat > 0.62 ? 4 : heat > 0.42 ? 3 : heat > 0.24 ? 2 : heat > 0.10 ? 1 : 0]);
            }
        return picture;
    }
}
