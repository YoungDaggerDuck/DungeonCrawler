// An open sea's surf (OpenSea.cs is the hub; the hidden beach's own, OpenWater.Surf.cs and decision 0130, for a shore that runs any way): a wave comes up the land in two seconds and runs back in four, and a second, lower one comes
// between; where one has been the land is wet, and dries from the top. Farther out lines of foam roll in toward the shore and fall in on the shallows: what was a white line breaks up into lace, thins, and is gone before the sand, and
// the wave runs on up it with a lace that opens and is gone, faint at its front (decision 0166: the foam is spent toward the edge of the water). Where the
// sea meets rock it lifts and falls along it, white where it breaks. Whoever stands in the shallows is seen in the water to the shins, with rings going out.
//
// All of it is by the clock and the place: where a wave is in its coming and going differs softly along the shore, and what is said of a line along the shore is said of the foot of each place on it, so that a line of foam keeps its
// shape as it comes in.

using System.Numerics;
using Engine;

namespace Game.Rendering;

public sealed partial class OpenSea
{
    // A place's waves, for a frame: how far up the land the sea stands there, and how long since the wave that holds it there began (0 to 1); how far up it is wet; where the first of the two waves is in its coming and going
    // (Coming); and which way the open sea lies.
    struct Surf
    {
        public float Stand, Age, Wet, Coming, WayX, WayY;
    }

    // How high a wave stands by how far it is in its coming and going: up in a third of its time, back down in the rest. How far a line of foam still has to come, by how far it is on its way; and one that is
    // not a line yet, by how long before that it is. And how much of a line breaks, and how tall it stands, by how far it is on its way.
    static readonly float[] Shape = MakeTable(static u => u < 0.32 ? Math.Sin(u / 0.32 * Math.PI / 2) : 0.5 + 0.5 * Math.Cos((u - 0.32) / 0.68 * Math.PI));
    static readonly float[] Fades = MakeTable(static go => Math.Pow(1 - go, 1.15)), Farther = MakeTable(static go => Math.Pow(1 + go, 1.15)), Breaking = MakeTable(static go => 0.36 * Smooth(0.05, 0.75, go)), Standing = MakeTable(static go => 0.35 + 0.65 * Smooth(0.10, 0.70, go));

    // Sheets that fit themselves, 256 pixels across, of what differs along a shore: how far a line of foam is before or behind where it is on the whole, in pixels (a soft field of cells of 64 and one of 26, laid together); and how
    // readily a line breaks there, from 0 to 1 (cells of 64 and of 21).
    static readonly float[] Winding = MakeAlong(4, 10, 0x5E71, 12, 7, -9.5f), Readily = MakeAlong(4, 12, 0x5E73, 0.65f, 0.35f, 0);

    // How far either side of where a line of foam is on the whole it may be at a place along the shore, in pixels.
    const float Winds = 11;

    static float[] MakeAlong(int cells, int finer, int salt, float much, float fine, float plus)
    {
        byte[] a = OpenWater.MakeNoise(cells, salt), b = OpenWater.MakeNoise(finer, salt + 1);
        var sheet = new float[a.Length];
        for (int k = 0; k < sheet.Length; k++) sheet[k] = much * a[k] * (1 / 255f) + fine * b[(k + 77 * 256 + 131) & 65535] * (1 / 255f) + plus;
        return sheet;
    }

    static float[] MakeTable(Func<double, double> of)
    {
        var table = new float[1025];
        for (int k = 0; k < table.Length; k++) table[k] = (float)of(k / 1024.0);
        return table;
    }

    static double Smooth(double a, double b, double x)
    {
        x = Math.Clamp((x - a) / (b - a), 0, 1);
        return x * x * (3 - 2 * x);
    }

    // The clock in waves: how many have been, and how far the one that is has come.
    int waves;
    float wavePart;

    // For a frame, at every corner of the window's tiles: how high each of the two waves runs there, and where the sea comes and goes how far up the land it is wet: as far as it has lately been, drying from the top.
    void Swell(float t)
    {
        double at = t / look.Every, whole = Math.Floor(at);
        (waves, wavePart) = ((int)(long)whole, (float)(at - whole));
        for (int j = 0; j < cornersHigh; j++)
            for (int i = 0; i < cornersWide; i++)
            {
                int k = j * cornersWide + i;
                double x = (cornerX + i) * TS, y = (cornerY + j) * TS, a = (0.6 * x - 0.8 * y) / 58, b = (0.8 * x + 0.6 * y) / 143, p0 = wavePart + phase[k], p1 = p0 + 0.5, n0 = Math.Floor(p0), n1 = Math.Floor(p1);
                first[k] = Tall(look.Surf.First, a, b, waves + (int)n0, 0);
                second[k] = Tall(look.Surf.Second, a, b, waves + (int)n1, 7);
                // (Behind rock a lower wave runs up the land.)
                if (stoodAt[k] < 1)
                {
                    float lower = 0.35f + 0.65f * stoodAt[k];
                    (first[k], second[k]) = (first[k] * lower, second[k] * lower);
                }
                if (!comes[k])
                {
                    wet[k] = -9;
                    continue;
                }
                float before0 = Tall(look.Surf.First, a, b, waves + (int)n0 - 1, 0), before1 = Tall(look.Surf.Second, a, b, waves + (int)n1 - 1, 7), most = -9;
                for (int m = 0; m <= 20; m++)
                {
                    double ago = m * 0.33, back = ago / look.Every, q0 = p0 - back, q1 = p1 - back, f0 = Math.Floor(q0), f1 = Math.Floor(q1);
                    float r0 = Shape[(int)((q0 - f0) * 1024)] * (f0 == n0 ? first[k] : before0) - 3, r1 = Shape[(int)((q1 - f1) * 1024)] * (f1 == n1 ? second[k] : before1) - 3;
                    most = MathF.Max(most, MathF.Max(r0, r1) - (float)(0.8 * ago));
                }
                wet[k] = most;
            }
    }

    // How far up the land a wave of a number runs at a place along the shore: every wave its own, and none the same all along.
    static float Tall(float tall, double a, double b, int wave, int seed) => (float)(tall * (0.72 + 0.34 * Math.Sin(a + wave * 2.1 + seed) * Math.Sin(b + wave)));

    // Where the first of the two waves is in its coming and going at a pixel of the row that Row was last asked for, counted from 8 so that it is never below 0; the second is half a wave on.
    float Coming(int wx)
    {
        int c = Num.FloorDiv(wx, TS) - cornerX;
        return wavePart + rowPhase[c] + (rowPhase[c + 1] - rowPhase[c]) * ((wx - (cornerX + c) * TS + 0.5f) * (1f / TS)) + 8;
    }

    // The waves at a pixel of the row that Row was last asked for.
    Surf SurfAt(int wx)
    {
        int c = Num.FloorDiv(wx, TS) - cornerX;
        float u = (wx - (cornerX + c) * TS + 0.5f) * (1f / TS), p0 = wavePart + rowPhase[c] + (rowPhase[c + 1] - rowPhase[c]) * u + 8, p1 = p0 + 0.5f;
        float u0 = p0 - (int)p0, u1 = p1 - (int)p1;
        Surf surf;
        surf.Coming = p0;
        float r0 = Shape[(int)(u0 * 1024)] * (rowFirst[c] + (rowFirst[c + 1] - rowFirst[c]) * u) - 3, r1 = Shape[(int)(u1 * 1024)] * (rowSecond[c] + (rowSecond[c + 1] - rowSecond[c]) * u) - 3;
        (surf.Stand, surf.Age) = r1 > r0 ? (r1, u1) : (r0, u0);
        surf.Wet = rowWet[c] + (rowWet[c + 1] - rowWet[c]) * u;
        (surf.WayX, surf.WayY) = (rowWayX[c] + (rowWayX[c + 1] - rowWayX[c]) * u, rowWayY[c] + (rowWayY[c + 1] - rowWayY[c]) * u);
        return surf;
    }

    // A pixel of the land by the sea: wet, or under the thin of a wave; what is laid over the ground's own there. `thin` is the water's colour there.
    uint Land(uint thin, int wx, int wy, float s, float t, in Surf surf, float later, float stood)
    {
        float up = -s, stand = surf.Stand, age = surf.Age;
        if (up >= stand)
        {
            float top = surf.Wet + 2 + 1.5f * (OpenWater.Noises[((wy & 255) << 8) | (wx & 255)] * (2 / 255f) - 1) - up;
            if (top <= 0) return 0;
            float shine = up < stand + 12 ? Math.Clamp((age - 0.30f) * 5, 0, 1) * Math.Clamp((1 - age) * 6, 0, 1) : 0;
            // (Lighter toward its top, where it dries: no hard line runs along the sand.)
            return Mixed(new Vector4(30 * shine, 40 * shine, 26 + 30 * shine, 0), top < 2 ? 0.12f : top < 5 ? 0.21f : 0.30f);
        }
        var c = new Vector4(thin & 255, (thin >> 8) & 255, (thin >> 16) & 255, 0);
        float covers = 0.50f + 0.35f * Math.Min(1, (stand - up) / 12);
        Foamed(ref c, ref covers, wx, wy, s, t, surf, later, stood, 0);
        return Mixed(c, covers);
    }

    static uint Mixed(Vector4 c, float covers)
    {
        c = Vector4.Clamp(c, Vector4.Zero, new Vector4(255)) * covers;
        return (uint)c.X | ((uint)c.Y << 8) | ((uint)c.Z << 16) | ((uint)(255 * covers) << 24);
    }

    // The foam over a pixel near the shore, of the sea or of the thin of a wave: the lace a wave carries up the land with it, which opens and is gone; a thread of foam along its front; and the lines that roll in, as far as they come.
    // All of it is spent toward the sand (the owner, 27 December 2026: "make the shallow (white foamy) waves fade more toward the edge of the water! Right now they continue up until the very edge which looks a bit odd"): the
    // front of a wave is bright only as it sets out, and thins, breaks and pales the farther up it runs; what is left at the top of its way is a film.
    void Foamed(ref Vector4 c, ref float covers, int wx, int wy, float s, float t, in Surf surf, float later, float stood, float meets)
    {
        float back = surf.Stand + s, age = surf.Age, spent = Math.Min(age * (1 / 0.32f), 1);
        if (back is >= 0 and < 9) c = Vector4.Lerp(c, foamFilm, 0.30f * (1 - back * (1 / 14f)));
        // (Faint and thin at its front, thicker some way behind it, and gone farther back; opening all the while.)
        if (back > 0 && back < 32 && age < 0.80f)
        {
            float fore = Math.Min(back * (1 / 11f), 1), aft = Math.Min((32 - back) * (1 / 15f), 1);
            if (Lace(wx, wy, surf.WayX * surf.Stand, surf.WayY * surf.Stand) < 2.1f * (0.38f + 0.62f * fore) * aft * Math.Min(1.12f - age * 1.4f, 1)) Foam(ref c, ref covers, foamPale, (0.34f + 0.48f * fore) * (1 - 0.25f * spent));
        }
        if (s > 0 && stood > 0) Rolled(ref c, Rolling(wx, wy, s, t, surf.Coming, surf.Stand, later, stood, meets));
        if (back < 0 || back >= 2.4f) return;
        float lip = OpenWater.Noises[(((int)(wy * 0.4f + t * 2) & 255) << 8) | (wx & 255)] * (1 / 255f);
        if (age < 0.36f)
        {
            if (back < 1 + lip * (1 - spent) && lip > 0.24f + 0.20f * spent) Foam(ref c, ref covers, foamWhite, 0.72f - 0.40f * spent);
        }
        else if (back < 0.9f && lip > 0.42f) Foam(ref c, ref covers, foamPale, 0.45f * (1 - age));
    }

    // Foam of a tone over a pixel, so much of it: the thin of a wave on the land is laid over the ground by at least as much.
    static void Foam(ref Vector4 c, ref float covers, Vector4 tone, float much)
    {
        c = Vector4.Lerp(c, tone, much);
        covers = MathF.Max(covers, much);
    }

    // The lace of foam at a place: how far it is from a seam of it, in pixels. It goes up the land with the wave, which stands so far up it, told along the way to the open sea.
    static float Lace(int wx, int wy, float upX, float upY)
    {
        int lx = wx + (int)(upX * 0.7f), ly = wy + (int)(upY * 0.7f);
        float wide = OpenWater.Broader[(((int)(ly * 1.8f) & 255) << 8) | (lx & 255)] * (1 / 255f);
        return Web(lx, ly) + (wide < 0.50f ? 9 * MathF.Min((0.50f - wide) * (1 / 0.14f), 1) : 0);
    }

    // The same with no place left out of it (a lace is seen only where a broad field lets it, so that a wave leaves none in broad patches).
    static float Web(int lx, int ly)
    {
        byte[] noises = OpenWater.Noises;
        float a = noises[((ly & 255) << 8) | (lx & 255)] * (1 / 255f) - 0.5f, b = noises[(((ly + 91) & 255) << 8) | ((lx + 57) & 255)] * (1 / 255f) - 0.5f;
        return OpenWater.Laces[(((int)(ly + 13 * a) & 255) << 8) | ((int)(lx + 15 * b) & 255)] * (1 / 8f);
    }

    // What a line of foam does to a pixel: the water before it is shaded, its crest is white where it breaks, its back green, and a lace of foam trails behind it. Over those four, how much of each there is: how strong the crest's
    // foam is (from bit 8, of 255), how white (from 16, of 255: at 0 it is pale foam), and how much of the lace is left so near the shore (from 24, of 127).
    const int Shaded = 1, White = 2, Green = 4, Pale = 8, StrongAt = 8, WhiteAt = 16, LeftAt = 24;

    /// <summary>
    /// What the two lines of foam that roll in do to a pixel of the sea, of the row that Row was last asked for: none of the four above for most. `coming` is where the first wave is in its coming and going there (Coming), `stand` how
    /// far up the land the sea stands there (0 far from the shore, where it does not matter). A line is whole until it is SeaLook.Dies.Whole from the shore; from there in it falls in: its crest thins, breaks and pales, what was a
    /// line spreads behind it as lace, and that thins too, and none of it comes nearer than Dies.Gone. The wave runs on up the land from there (Foamed).
    /// `later` is how much later the wave comes there for having gone round rock, in pixels of its way, `stood` how much of a line of foam is left past it (1 where nothing stands in the way, 0 right behind a rock: SeaChunk.Waves.cs), and
    /// `meets` how near the place lies before a rock the wave is on its way to (0 for none, 1 right before it): there a wave that will strike is seen to rise, however far out that is.
    /// </summary>
    int Rolling(int wx, int wy, float s, float t, float coming, float stand, float later, float stood, float meets)
    {
        int does = 0;
        if (s <= look.Dies.Gone) return does;
        // (Before rock that stands farther out than a line of foam begins, each of the two waves after these is one already.)
        for (int which = 0; which < (meets > 0 && s > look.Roll - Winds - 2 ? 4 : 2); which++)
        {
            int k = which & 1;
            float at = coming + 0.5f * k;
            int wave = (int)at + (which >> 1);
            // (It is where a line is gone just as the wave begins to run up the land, so that the one goes over into the other.)
            float go = (at - wave) * (1 / 1.10f);
            if (which < 2 && go <= 0.02f) continue;
            int g = Math.Max((int)(go * 1024), 0);
            float past = s - later - look.Roll * (go > 0 ? Fades[g] : Farther[Math.Min((int)(-go * 1024), 1024)]) - 2;
            if (past <= -4 - Winds || past >= look.Wake + Winds) continue;
            // The foot of this place on the shore: a line of foam is told by where along the shore it is, so it keeps its shape as it comes.
            int c = Num.FloorDiv(wx, TS) - cornerX;
            float u = (wx - (cornerX + c) * TS + 0.5f) * (1f / TS), wayX = rowWayX[c] + (rowWayX[c + 1] - rowWayX[c]) * u, wayY = rowWayY[c] + (rowWayY[c + 1] - rowWayY[c]) * u;
            int ix = Whole(wx - wayX * s), iy = Whole(wy - wayY * s), turn = (waves + wave) * 77 + k * 40;
            byte[] noises = OpenWater.Noises;
            float z = past - Winding[(((iy + turn) & 255) << 8) | ((ix + 3 * turn) & 255)] - 2.2f * (noises[((iy & 255) << 8) | ((ix + (int)(6 * t)) & 255)] * (1 / 255f) - 0.5f);
            if (z < -4 || z > look.Wake) continue;
            float ready = Readily[(((iy + 131 + 3 * turn) & 255) << 8) | ((ix + 5 * turn) & 255)], high = which < 2 ? Math.Clamp((ready - look.Breaks + Breaking[g]) * (1 / 0.24f), 0, 1) * Standing[g] * stood : 0;
            // (Before rock a wave stands up and breaks whether it would have or not: as hard as it will strike.)
            if (meets > 0) high = MathF.Max(high, Unbroken(ready) * meets * stood);
            if (high <= 0.05f) continue;
            // How much of its crest is left so near the shore, and how much of its lace, which lasts longer.
            float near = Math.Clamp((s - look.Dies.Gone) * diesOver, 0, 1), left = near * near * (3 - 2 * near), web = Math.Clamp((s - look.Dies.Gone) * diesOver * 2.4f, 0, 1);
            if (stood < 1) web *= stood;
            // (Toward rock at the edge of the water it is not spent as it is toward sand.)
            if (meets > 0) (left, web) = (MathF.Max(left, meets), MathF.Max(web, meets));
            float stands = high * left;
            does = (does & ~(127 << LeftAt)) | (Math.Max(does >> LeftAt & 127, (int)(127 * web)) << LeftAt);
            if (z < -0.6f) does |= Shaded;
            else
            {
                float n = noises[(((iy + 17 + 40 * k) & 255) << 8) | ((ix + (int)(9 * t)) & 255)] * (1 / 255f), m = noises[(((iy + 71) & 255) << 8) | ((ix + 99 + (int)(7 * t)) & 255)] * (1 / 255f);
                if (MathF.Abs(z) < 0.35f + 1.25f * look.Crest * stands * (0.55f + 0.9f * n) && stands > 0.08f + 0.30f * m)
                {
                    int strong = (int)(255 * Math.Min(0.42f + 1.05f * stands, 1)), white = (int)(255 * Math.Clamp((stands - 0.22f) * (1 / 0.33f), 0, 1));
                    does = (does & ~((255 << StrongAt) | (255 << WhiteAt))) | White | (Math.Max(does >> StrongAt & 255, strong) << StrongAt) | (Math.Max(does >> WhiteAt & 255, white) << WhiteAt);
                }
                else if (z >= 0 && z < 7 * stands + 1.5f) does |= Green;
            }
            // (As its crest falls in, the lace behind it spreads; then that is spent too.)
            if (z > 1 && Lace(wx, wy, wayX * stand, wayY * stand) < 1.5f * high * web * (1.7f - 0.7f * left) * (1 - z / look.Wake)) does |= Pale;
        }
        return does;
    }

    void Rolled(ref Vector4 c, int does)
    {
        if ((does & 15) == 0) return;
        float left = (does >> LeftAt & 127) * (1 / 127f);
        if ((does & Shaded) != 0) c *= 1 - 0.14f * left * left;
        if ((does & White) != 0) c = Vector4.Lerp(c, Vector4.Lerp(foamPale, foamWhite, (does >> WhiteAt & 255) * (1 / 255f)), (does >> StrongAt & 255) * (1 / 255f));
        else if ((does & Green) != 0) c = Vector4.Lerp(c, foamBack, 0.20f * left);
        if ((does & Pale) != 0) c = Vector4.Lerp(c, foamPale, 0.40f + 0.60f * left);
    }

    Vector4 foamFilm, foamPale, foamWhite, foamBack;

    // One over how far a line of foam takes to fall in (SeaLook.Dies).
    readonly float diesOver;

    // Where the sea meets rock, or a floor laid in it: it lifts and falls along it, white where it breaks, and a lace of foam drifts off. `far` is how far the pixel lies from it.
    void Breaks(ref Vector4 c, int wx, int wy, float s, float far, float t)
    {
        if (s <= 4 || far <= 0) return;
        byte[] noises = OpenWater.Noises;
        float lift = 0.5f + 0.5f * MathF.Sin(t * 1.3f + wx / 23f + wy / 17f), fine = noises[(((wy + (int)(2 * t)) & 255) << 8) | ((wx - (int)(2 * t)) & 255)] * (1 / 255f);
        // (Ragged along it: here it breaks high and there not at all, by a field that stands still, or along a straight foot it is a ruled line.)
        float ragged = Math.Clamp((OpenWater.Broader[((wy & 255) << 8) | (wx & 255)] * (1 / 255f) - 0.40f) * 4.5f, 0, 1.7f);
        if (far < (0.7f + 1.6f * lift) * ragged && fine > 0.42f)
        {
            c = foamWhite;
            return;
        }
        float hit = (float)Smooth(0.52, 0.70, OpenWater.Broader[(((wy + (int)(3 * MathF.Cos(t * 0.5f))) & 255) << 8) | ((wx + (int)(4 * MathF.Sin(t * 0.6f))) & 255)] * (1 / 255f)) * (0.55f + 0.45f * MathF.Sin(t * 1.4f + wx / 37f + wy / 29f));
        float coarse = noises[(((wy - (int)(3 * t)) & 255) << 8) | ((wx + (int)(5 * t)) & 255)] * (1 / 255f);
        if (far < 3.4f * hit * (0.5f + coarse))
        {
            c = foamWhite;
            return;
        }
        if (far >= 2.4f + 1.3f * lift && far < 4 + 2 * lift && fine > 0.60f) c = Vector4.Lerp(c, foamPale, 0.65f);
        else if (far >= 1 && far < 11 && hit > 0.15f && OpenWater.Laces[(((wy + (int)(5 * (fine - 0.5f))) & 255) << 8) | ((wx + (int)(7 * (coarse - 0.5f)) + (int)(3 * t)) & 255)] * (1 / 8f) < 2.2f * hit * (1 - far / 11))
            c = Vector4.Lerp(c, foamPale, 0.8f);
    }

    // Whoever stands in it: what of them is under the water, laid on the bed there as it is seen through the water. The waves bend it with the bed.
    void Sink(in Mover mover)
    {
        ReadOnlySpan<uint> pixels = mover.Picture.Pixels;
        int wide = mover.Picture.Width, left = Num.RoundToInt(mover.X) - mover.OriginX - atX, top = Num.RoundToInt(mover.Y - mover.H) - mover.OriginY - atY;
        for (int row = Math.Max(0, mover.OriginY + 1 - mover.Sunk); row < mover.Picture.Height; row++)
        {
            int y = top + row;
            if (y < 0 || y >= High) continue;
            for (int k = 0; k < wide; k++)
            {
                uint p = pixels[row * wide + k];
                int x = left + k;
                if (p >> 24 < 200 || x < 0 || x >= Wide || shore[y * Wide + x] <= 0) continue;
                uint under = body[y * Wide + x];
                var through = new Vector4(p & 255, (p >> 8) & 255, (p >> 16) & 255, 0) * new Vector4(0.55f, 0.80f, 0.84f, 0) + new Vector4(10, 34, 38, 0);
                Vector4 c = Vector4.Lerp(new Vector4(under & 255, (under >> 8) & 255, (under >> 16) & 255, 0), through, 0.45f);
                seen[y * Wide + x] = (uint)c.X | ((uint)c.Y << 8) | ((uint)c.Z << 16) | 0xFF000000u;
            }
        }
    }

    // And the rings that go out from their shins: three, one after the other, broken as they go.
    void Ripple(in Mover mover, float t)
    {
        Span<uint> low = Under.Edit();
        byte[] noises = OpenWater.Noises;
        int cx = Num.RoundToInt(mover.X) - atX, cy = Num.RoundToInt(mover.Y) - 2 - atY;
        for (int y = Math.Max(Bend, cy - 11); y <= Math.Min(High - Bend - 1, cy + 11); y++)
            for (int x = Math.Max(Bend, cx - 20); x <= Math.Min(Wide - Bend - 1, cx + 20); x++)
            {
                int i = y * Wide + x;
                if (shore[i] <= 0 || low[i] >> 24 != 255 || (aux[i] & SeaChunk.Covered) != 0) continue;
                float far = MathF.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy) * 3.61f);
                for (int ring = 0; ring < 3; ring++)
                {
                    float r = 5.5f + (t * 5 + ring * 4.3f + mover.Id * 3.1f) % 13;
                    if (MathF.Abs(far - r) >= 0.6f || noises[(((atY + y) * 2 & 255) << 8) | (((atX + x) * 2 + 9 * ring) & 255)] * (1 / 255f) <= 0.22f + 0.022f * r) continue;
                    uint p = low[i];
                    Vector4 c = Vector4.Lerp(new Vector4(p & 255, (p >> 8) & 255, (p >> 16) & 255, 0), new Vector4(240, 255, 248, 0), 0.65f);
                    low[i] = (uint)c.X | ((uint)c.Y << 8) | ((uint)c.Z << 16) | 0xFF000000u;
                }
            }
    }
}
