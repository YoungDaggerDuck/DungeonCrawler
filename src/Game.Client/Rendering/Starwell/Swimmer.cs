// One of the two whales of a Starwell as she is seen (decision 0125): where her nose has been, kept a sixtieth of a second apart, and her body laid along that way behind it. So she bends as the way did, leans into a turn, and beats
// slowly up and down; and in the air she is still the same body on the same way. She is painted by StarWhale; what of her is over the water is a picture of its own, for the scene to stand up in the world.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art;

namespace Game.Rendering;

public sealed class Swimmer
{
    // Her nose at one moment: east, south and up, how far she has swum by then, and how she is turned over.
    readonly record struct Place(Vector3 At, float Far, float Roll);

    const int Kept = 1024;

    readonly Place[] places = new Place[Kept];
    int last = -1, count;
    double turned;
    float lean;

    /// <summary>Her body, and how much smaller it is than the great one's.</summary>
    public StarWhale Whale { get; }
    readonly float small;

    /// <summary>What of her is over the water; whether anything is; and the lowest she is there, for how near she is to it.</summary>
    public PixelCanvas Air { get; }
    public bool InAir { get; private set; }

    /// <summary>Her nose: where on the ground's pixels, and how high.</summary>
    public Vector3 Nose => count == 0 ? default : places[last].At with { Y = places[last].At.Y * StarWhale.Flat };

    /// <summary>Which way she goes, in the ground's own pixels.</summary>
    public (double X, double Y) Going { get; private set; } = (1, 0);

    public Swimmer(double length)
    {
        Whale = new StarWhale(length);
        small = (float)(length / 172);
        Air = new PixelCanvas(Whale.Picture.Width, Whale.Picture.Height);
    }

    /// <summary>Forgets where she has been: she comes from far off, straight to a place.</summary>
    public void Come(double x, double y, double z, double dirX, double dirY)
    {
        (last, count, lean, turned) = (-1, 0, 0, 0);
        double back = Whale.Length * 1.3;
        for (int k = 60; k >= 0; k--) Add(x - dirX * back * k / 60, y - dirY * back * k / 60, z, 0);
    }

    /// <summary>Her nose a sixtieth of a second later: on the ground's pixels, how high over the water (under it below 0), and how she is turned over of her own will.</summary>
    public void Add(double x, double y, double z, double roll)
    {
        var at = new Vector3((float)x, (float)(y / StarWhale.Flat), (float)z);
        float far = 0;
        if (count > 0)
        {
            Vector3 was = places[last].At, step = at - was;
            float length = step.Length();
            if (length < 0.02f) return; // she stands: nothing of her way is new
            far = places[last].Far + length;
            double turn = Math.Atan2(step.Y, step.X), more = turn - turned;
            while (more > Math.PI) more -= 2 * Math.PI;
            while (more < -Math.PI) more += 2 * Math.PI;
            // She leans into a turn, slowly, and not in the air.
            float bend = z > 0 ? 0 : (float)Math.Clamp(more * 60, -1.6, 1.6);
            lean += (-0.42f * bend - lean) * 0.045f;
            turned = turn;
            double l = Math.Sqrt(step.X * step.X + step.Y * step.Y * StarWhale.Flat * StarWhale.Flat) + 1e-6;
            Going = (step.X / l, step.Y * StarWhale.Flat / l);
        }
        last = (last + 1) % Kept;
        places[last] = new Place(at, far, lean + (float)roll);
        count = Math.Min(Kept, count + 1);
    }

    // The place she was at, so far back along her way.
    Place Back(float far, ref int from)
    {
        float want = places[last].Far - far;
        while (from < count - 1 && places[(last - from - 1 + Kept) % Kept].Far > want) from++;
        Place b = places[(last - from + Kept) % Kept];
        if (from >= count - 1) return b;
        Place a = places[(last - from - 1 + Kept) % Kept];
        float u = Math.Clamp((want - a.Far) / Math.Max(1e-4f, b.Far - a.Far), 0, 1);
        return new Place(Vector3.Lerp(a.At, b.At, u), 0, a.Roll + (b.Roll - a.Roll) * u);
    }

    /// <summary>Paints her as she is. `leap` is how far she is in a leap's own hold of herself, from 0 to 1; `glow` the light that comes up to her from the water.</summary>
    public void Paint(double clock, double leap, double wrung, double glow = 0)
    {
        if (count == 0) return;
        Span<Vector3> way = stackalloc Vector3[StarWhale.Joints], spine = stackalloc Vector3[StarWhale.Joints];
        Span<float> roll = stackalloc float[StarWhale.Joints];
        float length = (float)Whale.Length;
        int from = 0;
        for (int i = 0; i < StarWhale.Joints; i++)
        {
            float s = StarWhale.First + (StarWhale.Last - StarWhale.First) * i / (StarWhale.Joints - 1);
            way[i] = Back(Math.Max(0, s) * length, ref from).At;
            if (s < 0) way[i] += new Vector3((float)Going.X, (float)Going.Y, 0) * (-s * length);
        }
        // Her back is stiff: no part of it bends as sharply as the way did.
        for (int i = 0; i < StarWhale.Joints; i++)
        {
            Vector3 sum = default;
            int half = Math.Min(4, Math.Min(i, StarWhale.Joints - 1 - i));
            for (int k = i - half; k <= i + half; k++) sum += way[k];
            spine[i] = sum / (2 * half + 1);
        }
        from = 0;
        for (int i = 0; i < StarWhale.Joints; i++)
        {
            float s = Math.Max(0, StarWhale.First + (StarWhale.Last - StarWhale.First) * i / (StarWhale.Joints - 1));
            if (spine[i].Z < 0) spine[i].Z += 2.2f * small * MathF.Sin((float)(clock * 1.9) - s * 4) * MathF.Pow(s, 1.3f);
            roll[i] = Back(s * length * 0.7f, ref from).Roll * (1 - 0.88f * (float)(leap * wrung) * MathF.Pow(Math.Min(1, s), 1.2f));
        }
        Whale.Paint(spine, roll, new StarWhale.Pose(clock * 0.8, 1 + 0.75 * leap, 1.25 * leap * wrung, -0.26 * Math.Sin(clock * 1.9 - 3.6), 0.55 * leap + glow, Stars: true));
        // What is over the water stands up in the world; the row of it that comes out of the water is white.
        ReadOnlySpan<uint> all = Whale.Picture.Pixels;
        bool any = false;
        for (int i = 0; i < all.Length && !any; i++) any = all[i] != 0 && Whale.Height[i] > 0.5f;
        if (!any && !InAir) return;
        InAir = any;
        Span<uint> air = Air.Edit();
        air.Clear();
        if (!any) return;
        uint foam = Rgba.Hex("#f4ffff").Packed;
        int wide = Air.Width;
        for (int i = 0; i < all.Length; i++)
        {
            float z = Whale.Height[i];
            if (all[i] == 0 || z <= 0.5f) continue;
            air[i] = z < 3.4f + 1.8f * MathF.Sin(i % wide * 0.9f + (float)clock * 12) ? foam : all[i];
        }
    }
}
