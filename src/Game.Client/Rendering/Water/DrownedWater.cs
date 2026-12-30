// The water of the drowned room (decision 0228; Content's DrownedPlan says how deep each of its pixels lies, Game.Sim's Drowned how much water there is). It is seen through: under it lies the floor of small stones, and what stands and lies on that, moved about by the slopes of its waves (WaterSurface, as in every pool), the deeper the bluer. Its edge is where its depth ends, pixel by pixel, so it sinks and
// rises by no step. Where it has just gone the stones are wet, and here and there a puddle stays.
//
// It is the client's alone, and a frame of it makes nothing new. It lies on the ground before the light falls.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art.Terrain;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed class DrownedWater
{
    const int TS = World.TS, Wide = DrownedPlan.BasinWide * TS, High = DrownedPlan.BasinHigh * TS;

    static readonly Vector4 Deep = Tone("#174766"), Middle = Tone("#277391"), Shallow = Tone("#5fb4bf"), Glint = Tone("#8fd6d8"), Bright = Tone("#eefcff"), Foam = Tone("#dff6f2"), Wet = Tone("#0e1c2c"), Hole = Tone("#0a1420");
    static Vector4 Tone(string hex) => Rgba.Hex(hex) is var c ? new Vector4(c.R, c.G, c.B, 0) : default;

    public DrownedRoom Room { get; }
    public int Left => (Room.X + DrownedPlan.BasinX) * TS;
    public int Top => (Room.Y + DrownedPlan.BasinY) * TS;
    public static int Across => Wide;
    public static int Down => High;

    /// <summary>What lies on the ground, laid over the floor before the light.</summary>
    public PixelCanvas Under { get; } = new(Wide, High);

    /// <summary>Its surface: whoever wants a ring on it presses it.</summary>
    public WaterSurface Surface { get; }

    readonly float[] order = new float[Wide * High], hollow = new float[Wide * High];
    readonly bool[] basin = new bool[Wide * High], lies = new bool[Wide * High];
    readonly Vector4[] floor = new Vector4[Wide * High];
    int moment = -1;

    public DrownedWater(DrownedRoom room)
    {
        Room = room;
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++)
            {
                int i = y * Wide + x;
                order[i] = (float)DrownedPlan.Order(x + 0.5, y + 0.5);
                // Hollows in the floor, in which a puddle stays.
                double low = DrownedPlan.Rough(x, y * 1.25, 21, 0x9E66) + 0.35 * (DrownedPlan.Rough(x, y, 6, 0x9E67) - 0.5);
                hollow[i] = (x - Wide / 2) * (x - Wide / 2) + (y - High / 2) * (y - High / 2) < 200 ? 0 : (float)Math.Clamp((low - 0.72) * 6, 0, 1);
                // (The kerb it is set in is over the water, and the top of the wall at its far side.)
                basin[i] = x >= 3 && y >= 5 && x < Wide - 3 && y < High - 3;
            }
        Surface = new WaterSurface(Left, Top, Wide, High, basin);
        Floor([]);
    }

    /// <summary>What is seen under the water: the floor, and whatever stands or lies on it, drawn over it, by where its foot is from the basin's corner; and whether it stays there when the water is out (weed).</summary>
    public void Floor(IEnumerable<(PixelCanvas Picture, int OriginX, int OriginY, double X, double Y, bool Stays)> things)
    {
        Array.Clear(lies);
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++) floor[y * Wide + x] = Of(TerrainPainter.DrownedTone(x, y));
        foreach ((PixelCanvas picture, int ox, int oy, double fx, double fy, bool stays) in things)
        {
            int left = (int)Math.Round(fx) - ox, top = (int)Math.Round(fy) - oy;
            for (int y = 0; y < picture.Height; y++)
                for (int x = 0; x < picture.Width; x++)
                    if (picture.GetPacked(x, y) is var p && p >> 24 > 199 && left + x is >= 0 and < Wide and var tx && top + y is >= 0 and < High and var ty) (floor[ty * Wide + tx], lies[ty * Wide + tx]) = (Of(p), stays);
        }
        moment = -1;
    }

    static Vector4 Of(uint p) => new(p & 255, (p >> 8) & 255, (p >> 16) & 255, 0);

    /// <summary>Paints it as it is at a moment of the clock, if it has moved since it was painted.</summary>
    public void Paint(double clock)
    {
        if (moment == Surface.Moment) return;
        moment = Surface.Moment;
        DrownedPhase phase = Room.Phase;
        float level = (float)(Room.Level * DrownedPlan.Full), t = (float)clock;
        bool sinks = phase == DrownedPhase.Sinks, rises = phase == DrownedPhase.Rises, moves = sinks || rises;
        // How wet the stones still are, once it is all out.
        float dried = phase == DrownedPhase.Out ? (float)Math.Clamp(Room.Since / 16, 0, 1) : 0, puddles = phase == DrownedPhase.Full ? 0 : 1 - 0.45f * dried;
        Surface.Shape(2, 2, Wide - 2, High - 2, t, 0, 0, 0);
        (float[] leans, float[] broads, sbyte[] aside, sbyte[] along) = (Surface.Leans, Surface.Broads, Surface.Aside, Surface.Along);
        Span<uint> to = Under.Edit();
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int i = y * Wide + x;
                if (!basin[i]) { to[i] = 0; continue; }
                float deep = level - order[i];
                float dx = x + 0.5f - Wide / 2f, dy = y + 0.5f - High / 2f, far = MathF.Sqrt(dx * dx + dy * dy);
                if (deep <= 0)
                {
                    // Dry: wet stones that dry slowly, and what is left in the hollows.
                    float pool = hollow[i] * puddles;
                    if (pool > 0.42f)
                    {
                        Vector4 c = Vector4.Lerp(floor[i], Shallow * 0.62f, 0.50f);
                        if (pool < 0.52f) c = Vector4.Lerp(c, Foam, 0.34f);
                        else if (leans[i] > 0.05f && leans[i] >= leans[i - Wide] && leans[i] > leans[i + Wide]) c = Vector4.Lerp(c, Bright, 0.6f);
                        to[i] = Packed(c);
                        continue;
                    }
                    float wet = (rises ? 0 : MathF.Max(0.34f * (1 - dried), 0.52f * Math.Clamp(1 + deep / 0.22f, 0, 1)));
                    to[i] = wet < 0.03f && !lies[i] ? 0 : Packed(Vector4.Lerp(floor[i], Wet, wet));
                    continue;
                }
                float lean = leans[i], broad = broads[i];
                int near = Math.Min(3, (int)(deep * 40)), u = Math.Clamp(x + aside[i] * near / 3, 3, Wide - 4), v = Math.Clamp(y + along[i] * near / 3, 5, High - 4);
                Vector4 seen = floor[v * Wide + u];
                // The deeper the bluer, in steps whose edges are rough.
                float d = deep + 0.05f * (order[i] * 37 % 1 - 0.5f), how = d < 0.05f ? 0.14f : d < 0.14f ? 0.25f : d < 0.28f ? 0.36f : d < 0.46f ? 0.46f : d < 0.68f ? 0.55f : d < 0.92f ? 0.63f : 0.70f;
                Vector4 water = d < 0.28f ? Vector4.Lerp(Shallow * 0.75f, Middle, d / 0.28f) : Vector4.Lerp(Middle, Deep, Math.Min(1, (d - 0.28f) / 0.8f)), colour = Vector4.Lerp(seen * new Vector4(0.80f, 0.98f, 1.0f, 0), water, how);
                if (broad < -0.02f) colour *= broad < -0.07f ? 0.80f : 0.90f;
                else if (broad > 0.02f) colour *= broad > 0.07f ? 1.15f : 1.07f;
                bool crest = lean > 0.045f && (leans[i] >= leans[i - Wide] && leans[i] > leans[i + Wide] || leans[i] >= leans[i - 1] && leans[i] > leans[i + 1] && lean > 0.095f);
                if (crest && deep > 0.03f) colour = lean > 0.105f ? Bright : Vector4.Lerp(colour, Glint, lean > 0.075f ? 0.75f : lean > 0.058f ? 0.42f : 0.18f);
                // Its edge: a thin bright line, and lace behind it while it goes or comes.
                float lace = Hash01((int)MathF.Floor(x / 2f), (int)MathF.Floor(y / 2f), (int)(t * 7));
                if (deep < (moves ? 0.026f : 0.012f)) colour = Foam;
                else if (moves && deep < 0.10f && lace > 0.45f + deep * 4) colour = Vector4.Lerp(colour, Foam, 0.7f);
                // Where it goes down: arms of foam that wind into the drain; and where it comes up, it boils.
                if (moves && far < 34)
                {
                    float turn = MathF.Atan2(dy, dx), arm = MathF.Sin(3 * turn + (sinks ? 34 / (far * 0.16f + 1) + t * 9 : t * 4 - far * 0.5f));
                    float much = (1 - far / 34) * (sinks ? Math.Min(1, (float)Room.Since * 1.6f) : 0.8f);
                    if (arm > 1.12f - 0.7f * much) colour = Vector4.Lerp(colour, Foam, 0.35f + 0.5f * much);
                    else if (sinks && far < 9 * much) colour = Vector4.Lerp(colour, Hole, 0.75f);
                }
                to[i] = Packed(colour);
            }
    }

    static float Hash01(int x, int y, int z) => (float)Hash.Hash2(x, y, 0x9E68 + z);

    static uint Packed(Vector4 c) => 0xFF000000u | (uint)Math.Clamp(c.Z, 0, 255) << 16 | (uint)Math.Clamp(c.Y, 0, 255) << 8 | (uint)Math.Clamp(c.X, 0, 255);
}
