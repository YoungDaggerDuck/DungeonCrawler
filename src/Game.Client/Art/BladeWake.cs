// What one of the swords there is only one of leaves in the air where it has just been (decision 0238; the owner, 30 December 2026: "Think terraria! And more more cool effects!"): not a white swoosh but a stroke of what the sword is made of, each its own. The Stranger's draws a stroke of ink, as a
// brush does; the Starwell's cuts the night open, and its stars can be seen; the ember leaves fire, the captain's a sheet of sea, the slime's a ribbon of jelly, the geode's planes of crystal; where the letters of the stone went by, five lines of light stay; the rail lays a piece of track; and the
// sharks' teeth on the whale's rib draw five lines side by side. A picture is painted anew for each frame it is seen in, pixel by pixel, in the flat tones of everything else, by where each pixel lies between the blade and where the blade was a moment ago. It makes nothing new.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class BladeWake
{
    /// <summary>How far the picture reaches from its middle, where the hand is, in art pixels.</summary>
    public const int Far = 72;
    const int Side = 2 * Far + 1;

    public PixelCanvas Picture { get; } = new(Side, Side);

    // How far each pixel is from the hand, and which way.
    static readonly float[] fars = new float[Side * Side], ways = new float[Side * Side];

    static BladeWake()
    {
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                (double dx, double dy) = (x - Far, y - Far);
                fars[y * Side + x] = (float)Math.Sqrt(dx * dx + dy * dy);
                ways[y * Side + x] = (float)Math.Atan2(dy, dx);
            }
    }

    static uint[] Tones(params string[] hex) => [.. hex.Select(static h => Rgba.Hex(h).Packed)];

    static readonly uint[] Ink = Tones("#312a58", "#403973", "#544c94", "#7469bd", "#5c70f0", "#9aaaff"), Jelly = Tones("#387c46", "#4fa44c", "#79c84e", "#a6e462", "#daf996", "#fdfff2"),
        Lamp = Tones("#d67a30", "#f8ae42", "#ffdc68", "#fff3b4", "#fffef4"), Fire = Tones("#a4383e", "#e05632", "#fb8f32", "#ffc64c", "#ffeb8c", "#fffde4"), Crystal = Tones("#8450c4", "#b276e8", "#dea8fa", "#f8e0ff", "#9ae8f8", "#fa92ce", "#ffd0ec", "#ffffff"),
        Night = Tones("#22285c", "#262f72", "#2d429a", "#3b5cc6", "#6394f6", "#deefff"), Stars = Tones("#ffffff", "#fff8cc", "#ffe08a", "#c0a8ff", "#9ac8ff"), Sea = Tones("#2f6f96", "#4796b4", "#74c4d2", "#b4ece6", "#f6fffc"),
        Petal = Tones("#d6628a", "#f694b2", "#ffcada", "#fff6fa", "#ffffff"), Rails = Tones("#5ab4dc", "#8fdcf4", "#c8f4ff", "#ffffff", "#ffe06c", "#f29c36"), Letters = Tones("#2f7f7a", "#4fc8a8", "#9cf9d2", "#f6fff9");

    /// <summary>For how long what a sword leaves is seen, in seconds: a moment; and nothing for most of them, of whom only specks are left.</summary>
    public static double Hangs(Feat feat) => feat switch { Feat.Feathers or Feat.Stars or Feat.Fire => 0.085, Feat.Tide => 0.07, _ => 0 };

    /// <summary>How much of it is not lit by itself but by the place it is in: ink and water, and not light.</summary>
    public static double Dims(Feat feat) => feat switch { Feat.Feathers => 0.45, Feat.Jelly => 0.55, Feat.Tide or Feat.Whale => 0.4, Feat.Petals => 0.25, _ => 0 };

    // Where the letters of the old stone are along it, from the hand, in art pixels (relics.py).
    static readonly float[] letters = [17.8f, 24.0f, 30.3f, 36.5f, 42.7f];

    /// <summary>
    /// Paints what is there now of a stroke that has got from one way to another (in radians, as the clock turns), the end of the blade so far from the hand. Which stroke it is tells one from the next; where the hand is in the world keeps what belongs to the world, the stars, where it is.
    /// </summary>
    public void Paint(Feat feat, double from, double to, double reach, double clock, int stroke, int atX, int atY)
    {
        Span<uint> pixels = Picture.Edit();
        pixels.Clear();
        float span = (float)Math.Abs(to - from), way = to >= from ? 1 : -1, head = (float)to, end = (float)Math.Min(reach, Far - 8), moment = (float)clock;
        if (span < 0.03f || Hangs(feat) <= 0) return;
        float thick = end * 0.24f, over = feat == Feat.Fire ? 4 : feat == Feat.Tide ? 1 : 0;
        // (The last of it draws together: no broad piece of it is left standing where the sword is gone.)
        if (feat is not (Feat.Fangs or Feat.Cart or Feat.Whale)) thick *= Math.Min(1, span / 0.8f);
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                int i = y * Side + x;
                float r = fars[i];
                if (r > end + over || r < end - thick - 1) continue;
                float off = (head - ways[i]) * way;
                off -= MathF.Tau * MathF.Floor(off / MathF.Tau);
                if (off > span) continue;
                // 1 at the blade, 0 where it was as long ago as is seen; and how far in from the end of the blade, 0 to 1.
                float s = 1 - off / span, v = (end - r) / thick;
                uint tone = feat switch
                {
                    Feat.Feathers => InInk(s, v, r, off * end, stroke),
                    Feat.Jelly => InJelly(s, v, r, ways[i], end, thick, moment, atX + x, atY + y),
                    Feat.Light => InLight(s, v),
                    Feat.Fire => InFire(s, r, ways[i] * end, end, thick, moment),
                    Feat.Splinters => InCrystal(s, v, r, ways[i] * end),
                    Feat.Stars => InStars(s, v, atX + x, atY + y, moment),
                    Feat.Tide => InSea(s, v, r, end, atX + x, atY + y, moment),
                    Feat.Petals => InPetals(s, v),
                    Feat.Cart => OnRails(s, r, ways[i] * end, end),
                    Feat.Whale => ByTeeth(s, r, end, atX + x, atY + y),
                    Feat.Fangs => ByLetters(s, r),
                    _ => 0,
                };
                if (tone != 0) pixels[i] = tone;
            }
    }

    // A brush: every one of its hairs leaves off somewhere else, and where it runs dry the ground shows between them.
    static uint InInk(float s, float v, float r, float back, int stroke)
    {
        int hair = (int)(r * 0.72f);
        double ends = Hash.Hash2(hair, stroke, 71), dry = Hash.Hash2(hair, stroke, 72);
        if (s < 0.05 + 0.78 * ends * (0.35 + 0.65 * v)) return 0;
        if (dry > 0.5 && Noise.VNoise(back / 8, hair * 0.9, 73) > 0.60 + 0.34 * s) return 0;
        if (v < 0.07f) return s > 0.35f ? Ink[5] : Ink[4];
        if (v < 0.14f) return Ink[4];
        return Ink[dry < 0.17 ? 3 : v < 0.40f ? 2 : v < 0.76f ? 1 : 0];
    }

    // A ribbon that wobbles, clear, with light along its edge and bubbles in it.
    static uint InJelly(float s, float v, float r, float way, float end, float thick, float clock, int wx, int wy)
    {
        float edge = 1.8f * MathF.Sin(way * 8 + clock * 26) * (1.2f - s), broad = MathF.Pow(s, 0.55f);
        v = (end + edge - r) / (thick * 0.86f * broad + 0.5f);
        if (v is < 0 or > 1) return 0;
        if (Noise.VNoise(wx / 3.4, wy / 3.4, 81) > 0.60 + 0.30 * s) return 0;
        return Jelly[v < 0.10f ? 5 : v < 0.22f ? 4 : v < 0.50f ? 3 : v < 0.78f ? 2 : v < 0.92f ? 1 : 0];
    }

    // Light: white at the blade, and cooler and thinner the longer ago it was there.
    static uint InLight(float s, float v)
    {
        float broad = MathF.Pow(s, 0.8f), heat = 1.18f * s - v / (broad + 0.02f) * 0.42f;
        if (v > broad || heat < 0.08f) return 0;
        return Lamp[heat > 0.76f ? 4 : heat > 0.56f ? 3 : heat > 0.36f ? 2 : heat > 0.20f ? 1 : 0];
    }

    // Fire: it licks out beyond the end of the blade and lies back from the way it went.
    static uint InFire(float s, float r, float along, float end, float thick, float clock)
    {
        double licks = Noise.VNoise(along / 6.5, (r - clock * 95) / 11, 91), small = Noise.VNoise(along / 3.2, (r - clock * 130) / 6, 92);
        double at = (end - r) / thick, heat = 1.22 * Math.Pow(s, 0.75) - Math.Abs(at - 0.12) * (at < 0.12 ? 3.4 : 1.15) - 0.62 * licks - 0.26 * small + 0.20;
        if (heat < 0.02) return 0;
        return Fire[heat > 0.72 ? 5 : heat > 0.56 ? 4 : heat > 0.40 ? 3 : heat > 0.24 ? 2 : heat > 0.12 ? 1 : 0];
    }

    // Planes of crystal, three corners each, that go out one after another.
    static uint InCrystal(float s, float v, float r, float along)
    {
        double a = along / 9, b = r / 8 + 0.5 * Math.Floor(a);
        (int i, int j) = ((int)Math.Floor(a), (int)Math.Floor(b));
        double fa = a - i, fb = b - j;
        int half = fa + fb > 1 ? 1 : 0;
        double stays = Hash.Hash2(i * 2 + half, j, 101);
        if (stays > 1.18 * s - 0.26 * v) return 0;
        int tone = (int)(Hash.Hash2(i * 2 + half, j, 102) * 7);
        // Each is lit along one of its edges.
        return Math.Abs(fa + fb - 1) < 0.10 ? Crystal[7] : Crystal[tone];
    }

    // The night, as if one looked through a tear in the air: its stars stand where they are, whatever the blade does.
    static uint InStars(float s, float v, int wx, int wy, float clock)
    {
        float broad = MathF.Pow(s, 0.5f);
        if (v > broad) return 0;
        double star = Hash.Hash2(wx, wy, 111);
        bool great = Hash.Hash2(wx, wy, 112) > 0.9945, arm = !great && (Hash.Hash2(wx + 1, wy, 112) > 0.9945 || Hash.Hash2(wx - 1, wy, 112) > 0.9945 || Hash.Hash2(wx, wy + 1, 112) > 0.9945 || Hash.Hash2(wx, wy - 1, 112) > 0.9945);
        if (great) return Stars[0];
        if (arm) return Stars[Hash.Hash2(wx >> 2, wy >> 2, 113) > 0.5 ? 2 : 4];
        // It closes again from where it began, and the stars are the last of it that is seen.
        bool closed = s < 0.62f && Noise.VNoise(wx / 3.6, wy / 3.6, 114) > s * 1.75;
        if (star > 0.968) return MathF.Sin(clock * 9 + wx * 1.7f + wy) > -0.5f ? Stars[1 + (int)(star * 4000) % 4] : closed ? 0 : Night[4];
        if (closed) return 0;
        if (v < 0.06f) return Night[5];
        if (v < 0.13f) return Night[4];
        double band = Noise.VNoise(wx / 13.0, wy / 9.0, 115);
        if (band > 0.60) return Night[band > 0.72 ? 4 : 3];
        return Night[v > broad - 0.05f ? 0 : v < 0.34f ? 3 : v < 0.66f ? 2 : 1];
    }

    // A sheet of water, foam along its edge, that breaks up into lace.
    static uint InSea(float s, float v, float r, float end, int wx, int wy, float clock)
    {
        float broad = MathF.Pow(s, 0.6f);
        if (v > broad || r > end + 2 * MathF.Sin(wx * 0.5f + wy * 0.4f + clock * 20)) return 0;
        double lace = Math.Abs(Noise.VNoise(wx / 5.0, wy / 5.0, 121) - 0.5);
        if (v < 0.10f || lace < 0.035 + 0.05 * (1 - s)) return Sea[4];
        if (s < 0.5f && Noise.VNoise(wx / 4.0, wy / 4.0, 122) > s * 2) return 0;
        return Sea[v < 0.26f ? 3 : v < 0.54f * broad + 0.1f ? 2 : v < 0.82f * broad ? 1 : 0];
    }

    static uint InPetals(float s, float v)
    {
        float broad = MathF.Pow(s, 0.85f);
        if (v > broad) return 0;
        return Petal[v < 0.22f * broad ? 4 : v < 0.46f * broad ? 3 : v < 0.70f * broad ? 2 : s > 0.4f ? 1 : 0];
    }

    // A piece of track, bent as the blade went: two rails of light and what they lie on, the end of it still hot.
    static uint OnRails(float s, float r, float along, float end)
    {
        float outer = end - 2, inner = end - 15, fresh = s > 0.72f ? 1 : 0;
        if (Math.Abs(r - outer) < 0.9f || Math.Abs(r - inner) < 0.9f) return Rails[fresh > 0 ? 4 : s > 0.44f ? 3 : s > 0.2f ? 2 : 1];
        float tie = along / 6.5f;
        if (r > inner - 3 && r < outer + 3 && s > 0.12f + 0.3f * (float)Hash.Hash2((int)MathF.Floor(tie), 0, 131) && tie - MathF.Floor(tie) < 0.26f) return Rails[fresh > 0 ? 5 : s > 0.5f ? 2 : s > 0.3f ? 1 : 0];
        return 0;
    }

    // Five lines side by side, the inner ones shorter.
    static uint ByTeeth(float s, float r, float end, int wx, int wy)
    {
        for (int k = 0; k < 5; k++)
        {
            float line = end - 2 - 7.4f * k, ends = 0.06f + 0.11f * k;
            if (s < ends) continue;
            float half = 2.3f * MathF.Pow((s - ends) / (1 - ends), 0.7f) * (1 - 0.10f * k), at = Math.Abs(r - line);
            if (at > half) continue;
            return Sea[at < half * 0.42f ? 4 : at < half * 0.75f ? 3 : 2];
        }
        return s > 0.35f && Hash.Hash2(wx, wy, 141) > 0.985 ? Sea[4] : 0;
    }

    static uint ByLetters(float s, float r)
    {
        for (int k = 0; k < letters.Length; k++)
        {
            float ends = 0.05f + 0.4f * (float)Hash.Hash2(k, 3, 151), half = 1.7f * s, at = Math.Abs(r - letters[k]);
            if (s < ends || at > half) continue;
            return Letters[at < 0.6f && s > 0.4f ? 3 : s > 0.55f ? 2 : s > 0.3f ? 1 : 0];
        }
        return 0;
    }
}
