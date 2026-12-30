// The water of the drowned room (decisions 0228 and 0243; Content's DrownedPlan says how high it stands with so much in it, Game.Sim's Drowned how much that is). The floor under it lies as deep as a tile is long: one sees that at the wall on its far side. So of every pixel under it is known how high over the floor
// what is seen there is, and all that is lower than the water lies in it, bluer the deeper; whatever is higher stands out of it. When the stone is lifted it sinks down that wall, and out of it come the lids of jars, the chest, and the floor; the last of it is a film that runs together to the drain.
//
// Over the drain it turns: arms of light and dark that wind as the kraken's do on the floor, and flecks of foam that go round with them. While it is calm it is as every other water of the game: a few glints, and a net of light on what lies under it. Where it has gone the stones are wet, and here and there a puddle stays.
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
    const int TS = World.TS, Wide = DrownedPlan.BasinWide * TS, High = DrownedPlan.BasinHigh * TS, Face = DrownedPlan.FaceHigh, Foot = High - 4;

    static readonly Vector4 Deep = Tone("#1f5f7c"), Middle = Tone("#3d9aa0"), Shallow = Tone("#93dcc9"), Glint = Tone("#bdf0e2"), Bright = Tone("#f4fffb"), Foam = Tone("#e6fbf5"), Wet = Tone("#0e1c2c"), Hole = Tone("#0b1722");
    static readonly Vector4 Through = new(0.80f, 0.95f, 0.96f, 0);
    static Vector4 Tone(string hex) => Rgba.Hex(hex) is var c ? new Vector4(c.R, c.G, c.B, 0) : default;

    // A fleck of foam that goes round: how far out it begins, where, how fast it is drawn in, and how long it is.
    readonly record struct Fleck(float Out, float Turn, float Draws, float Begins, int Long);
    const int Flecks = 34;
    static readonly Fleck[] flecks = [.. Enumerable.Range(0, Flecks).Select(static k => new Fleck(26 + 62 * (float)Hash.Hash2(k, 1, 0x9E70), 6.2832f * (float)Hash.Hash2(k, 2, 0x9E70), 0.24f + 0.16f * (float)Hash.Hash2(k, 3, 0x9E70), (float)Hash.Hash2(k, 4, 0x9E70), 4 + Hash.Below(k, 5, 0x9E70, 6)))];

    public DrownedRoom Room { get; }
    public int Left => (Room.X + DrownedPlan.BasinX) * TS;
    public int Top => (Room.Y + DrownedPlan.BasinY) * TS;
    public static int Across => Wide;
    public static int Down => High;

    /// <summary>What lies on the ground, laid over the floor before the light.</summary>
    public PixelCanvas Under { get; } = new(Wide, High);

    /// <summary>Its surface: whoever wants a ring on it presses it.</summary>
    public WaterSurface Surface { get; }

    readonly float[] order = new float[Wide * High], hollow = new float[Wide * High], sidewise = new float[High], downwise = new float[Wide];
    readonly byte[] high = new byte[Wide * High];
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
                double low = DrownedPlan.Rough(x, y * 1.25, 21, 0x9E66) + 0.35 * (DrownedPlan.Rough(x, y, 6, 0x9E67) - 0.5), dx = x - DrownedPlan.DrainX, dy = y - DrownedPlan.DrainY;
                hollow[i] = y < Face + 5 || dx * dx + dy * dy < 420 ? 0 : (float)Math.Clamp((low - 0.74) * 6, 0, 1);
                // (Its kerb is over the water on every side.)
                basin[i] = x >= 3 && y >= 4 && x < Wide - 3 && y < Foot;
            }
        Surface = new WaterSurface(Left, Top, Wide, High, basin);
        Floor([]);
    }

    /// <summary>What is seen under the water: the floor, and whatever stands or lies on it, drawn over it, by where its foot is from the basin's corner; and whether it stays there when the water is out, lying flat (weed).</summary>
    public void Floor(IEnumerable<(PixelCanvas Picture, int OriginX, int OriginY, double X, double Y, bool Stays)> things)
    {
        Array.Clear(lies);
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++) (floor[y * Wide + x], high[y * Wide + x]) = (Of(TerrainPainter.DrownedTone(x, y)), (byte)Math.Max(0, Face - y));
        foreach ((PixelCanvas picture, int ox, int oy, double fx, double fy, bool stays) in things)
        {
            int left = (int)Math.Round(fx) - ox, foot = (int)Math.Round(fy), top = foot - oy;
            for (int y = 0; y < picture.Height; y++)
                for (int x = 0; x < picture.Width; x++)
                    if (picture.GetPacked(x, y) is var p && p >> 24 > 199 && left + x is >= 0 and < Wide and var tx && top + y is >= 0 and < High and var ty)
                        (floor[ty * Wide + tx], lies[ty * Wide + tx], high[ty * Wide + tx]) = (Of(p), stays, (byte)(stays ? 0 : Math.Clamp(foot - 1 - ty, 0, 40)));
        }
        moment = -1;
    }

    static Vector4 Of(uint p) => new(p & 255, (p >> 8) & 255, (p >> 16) & 255, 0);

    /// <summary>How high it stands just now, in art pixels over the floor.</summary>
    public double Stands => DrownedPlan.Height(Room.Level);

    /// <summary>Paints it as it is at a moment of the clock, if it has moved since it was painted.</summary>
    public void Paint(double clock)
    {
        if (moment == Surface.Moment) return;
        moment = Surface.Moment;
        DrownedPhase phase = Room.Phase;
        float t = (float)clock, stands = (float)Stands, film = (float)DrownedPlan.Film(Room.Level);
        bool sinks = phase == DrownedPhase.Sinks, rises = phase == DrownedPhase.Rises, moves = sinks || rises;
        // How wet the stones still are, once it is all out.
        float dried = phase == DrownedPhase.Out ? (float)Math.Clamp(Room.Since / 16, 0, 1) : 0, puddles = phase == DrownedPhase.Full ? 0 : 1 - 0.45f * dried, calm = moves ? 0.9f : 0.62f;
        // How far the turning over the drain has spread.
        float whirl = sinks ? (float)Math.Min(1, Room.Since * 1.5) : 0, reach = 10 + 66 * whirl, middleX = (float)DrownedPlan.DrainX, middleY = (float)DrownedPlan.DrainY - stands;
        Surface.Shape(2, 2, Wide - 2, High - 2, t, 0, 0, 0);
        (float[] leans, float[] broads, sbyte[] aside, sbyte[] along) = (Surface.Leans, Surface.Broads, Surface.Aside, Surface.Along);
        for (int y = 0; y < High; y++) sidewise[y] = 3.0f * MathF.Sin(y / 10.5f + t * 0.9f) + 1.6f * MathF.Sin(y / 5.7f - t * 1.3f);
        for (int x = 0; x < Wide; x++) downwise[x] = 2.6f * MathF.Sin(x / 12.5f + t * 1.1f) + 1.5f * MathF.Sin(x / 7.1f - t * 0.8f);
        Span<uint> to = Under.Edit();
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int i = y * Wide + x;
                if (!basin[i]) { to[i] = 0; continue; }
                float dx = x + 0.5f - middleX, dy = (y + 0.5f - middleY) * 1.25f, far = MathF.Sqrt(dx * dx + dy * dy), over = stands - high[i];
                bool water = stands > 0 ? over > 0 : film - order[i] > 0 && y >= Face;
                if (!water)
                {
                    to[i] = stands > 0 ? Packed(OutOfIt(i, y, over, moves, t)) : Dry(i, x, y, film - order[i], rises, dried, puddles, leans);
                    continue;
                }
                // How deep what is seen here lies, from 0 to 1, and how much of the water's own colour lies over it.
                float deep = stands > 0 ? over / DrownedPlan.Deep : Math.Min(0.16f, (film - order[i]) * 0.5f), inner = 1 - Math.Min(1, order[i]);
                int near = stands > 0 ? 3 : 1, u = Math.Clamp(x + aside[i] * near / 3, 3, Wide - 4), v = Math.Clamp(y + along[i] * near / 3, 4, Foot - 1), from = v * Wide + u;
                // (What stands out of it is not seen through it.)
                Vector4 seen = stands > 0 && high[from] >= stands ? floor[i] : floor[from];
                // A net of light on what lies under it.
                if (deep > 0.12f && Net[((int)(y + downwise[x] + t * 1.5f) & 127) * 128 + ((int)(x + sidewise[y] - t * 2.1f) & 127)]) seen *= 1 + 0.17f * Math.Min(1, deep * 2);
                float how = 0.11f + 0.25f * deep + 0.12f * deep * inner;
                Vector4 colour = Vector4.Lerp(seen * Vector4.Lerp(Vector4.One, Through, Math.Min(1, deep * 2.2f)), deep < 0.3f ? Vector4.Lerp(Shallow, Middle, deep / 0.3f) : Vector4.Lerp(Middle, Deep, (deep - 0.3f) / 0.7f * (0.55f + 0.45f * inner)), how);
                float lean = leans[i] * calm, broad = broads[i] * calm;
                if (broad < -0.02f) colour *= broad < -0.07f ? 0.82f : 0.92f;
                else if (broad > 0.02f) colour *= broad > 0.07f ? 1.12f : 1.05f;
                if (whirl > 0 && far < reach)
                {
                    // It turns: arms of light and dark, broad and flat, that wind in as the kraken's do, and its throat.
                    float much = MathF.Pow(1 - far / reach, 0.55f) * whirl, arm = MathF.Sin(3 * MathF.Atan2(dy, dx) - 6.4f * MathF.Log(far + 4) + t * 8.5f);
                    if (arm > 0.52f) colour = Vector4.Lerp(colour, Glint, (arm > 0.80f ? 0.74f : 0.42f) * much);
                    else if (arm < -0.45f) colour = Vector4.Lerp(colour, Deep, (arm < -0.8f ? 0.66f : 0.40f) * much);
                    float throat = 7.5f * Math.Min(1, whirl * 1.4f);
                    if (far < throat) colour = Vector4.Lerp(colour, Hole, 0.86f);
                    else if (far < throat + 1.5f) colour = Foam;
                }
                else if (rises && far < 26 && stands < 6)
                {
                    // It comes up: it boils over the drain.
                    float boils = MathF.Sin(far * 0.62f - t * 9) + 0.6f * MathF.Sin(x * 0.7f + t * 5) * MathF.Sin(y * 0.8f - t * 6);
                    if (boils > 0.75f) colour = Vector4.Lerp(colour, Foam, (boils > 1.15f ? 0.85f : 0.5f) * (1 - far / 26));
                }
                bool crest = lean > 0.045f && (leans[i] >= leans[i - Wide] && leans[i] > leans[i + Wide] || leans[i] >= leans[i - 1] && leans[i] > leans[i + 1] && lean > 0.095f);
                // (Where it turns there are its arms and its flecks to be seen, and no small waves.)
                if (crest && deep > 0.1f && stands > 1 && (whirl == 0 || far > reach * 0.92f)) colour = lean > 0.105f ? Bright : Vector4.Lerp(colour, Glint, lean > 0.075f ? 0.7f : lean > 0.058f ? 0.38f : 0.14f);
                // Its edge: at the wall and round whatever stands in it a line of light; of a film that runs, foam.
                if (stands > 0)
                {
                    if (high[i] > 0 && over <= 1) colour = Vector4.Lerp(colour, Foam, moves ? 0.92f : 0.50f);
                    else if (moves && high[i] > 0 && over <= 2.5f && Rough(x + (int)(t * 5), y)) colour = Vector4.Lerp(colour, Foam, 0.55f);
                    else if ((x < 5 || x >= Wide - 5 || y >= Foot - 2) && Rough(x + (int)(t * 2), y + 9)) colour = Vector4.Lerp(colour, Foam, moves ? 0.55f : 0.26f);
                }
                else
                {
                    float edge = film - order[i];
                    if (edge < 0.034f) colour = Foam;
                    else if (edge < 0.15f && Rough(x - (int)(dx * 0.02f * t % 64), y + (int)(t * 6))) colour = Vector4.Lerp(colour, Foam, 0.55f * (1 - edge / 0.15f));
                }
                to[i] = Packed(colour);
            }
        if (whirl > 0 && stands > 0) Turning(to, t, whirl, middleX, middleY);
        Runs(to, t, stands, 56);
        Runs(to, t + 3.7f, stands, 168);
    }

    // What is over the water: the wall down which it has sunk, wet yet, and whatever stands out of it.
    Vector4 OutOfIt(int i, int y, float over, bool moves, float t)
    {
        Vector4 c = floor[i];
        if (y >= Face || !lies[i] && high[i] != Face - y) return over > -1 && moves ? Vector4.Lerp(c, Foam, 0.4f) : c;
        return moves ? Vector4.Lerp(c, Wet, Rough(i % Wide, y * 3 - (int)(t * 14)) ? 0.16f : 0.30f) : c;
    }

    // Where it has gone: wet stones that dry slowly, and what is left in the hollows of the floor.
    uint Dry(int i, int x, int y, float edge, bool rises, float dried, float puddles, float[] leans)
    {
        float pool = hollow[i] * puddles;
        if (pool > 0.42f)
        {
            Vector4 c = Vector4.Lerp(floor[i] * Through, Middle, 0.38f);
            if (hollow[i - Wide] * puddles <= 0.42f) c = Vector4.Lerp(c, Deep, 0.5f);
            else if (hollow[i + Wide] * puddles <= 0.42f || hollow[i - 1] * puddles <= 0.42f) c = Vector4.Lerp(c, Foam, 0.55f);
            else if (leans[i] > 0.05f && leans[i] >= leans[i - Wide] && leans[i] > leans[i + Wide]) c = Vector4.Lerp(c, Bright, 0.6f);
            return Packed(c);
        }
        if (y < Face) return rises || dried >= 1 ? 0 : Packed(Vector4.Lerp(floor[i], Wet, 0.24f * (1 - dried)));
        float wet = rises ? 0 : MathF.Max(0.26f * (1 - dried), 0.42f * Math.Clamp(1 + edge / 0.22f, 0, 1));
        // (Wet stone shines here and there.)
        if (wet > 0.06f && Net[(y * 2 & 127) * 128 + (x * 2 + 40 & 127)] && Rough(x * 3, y * 3 + 20)) return Packed(Vector4.Lerp(floor[i], Bright, 0.42f * wet));
        return wet < 0.03f && !lies[i] ? 0 : Packed(Vector4.Lerp(floor[i], Wet, wet));
    }

    // Water runs from the mouth of each of the two heads in the far wall, a thread of it, down to what there is of it below, or to the wet stones.
    void Runs(Span<uint> to, float t, float stands, int x)
    {
        int down = stands > 0 ? Face - (int)stands + 1 : Face + 2;
        for (int y = 12; y <= down; y++)
            for (int k = 0; k < 2; k++)
            {
                int i = y * Wide + x + k;
                bool bright = ((y * 2 - (int)(t * 40) + k * 3) % 9 + 9) % 9 < 4;
                to[i] = Packed(Vector4.Lerp(floor[i], bright ? Bright : Shallow, bright ? 0.85f : k == 0 ? 0.62f : 0.45f));
            }
        // Where it comes down: a ring that goes out, and another.
        for (int ring = 0; ring < 2; ring++)
        {
            float u = (t * 1.3f + ring * 0.5f) % 1, r = 1.5f + 6 * u;
            for (int k = 0; k < 20; k++)
            {
                (float sin, float cos) = MathF.SinCos(k * 0.31416f);
                int px = (int)(x + 1 + r * cos), py = (int)(down + r * 0.55f * sin);
                if (py < Face - (int)stands + 1 || py >= Foot || px < 4 || px >= Wide - 4) continue;
                int i = py * Wide + px;
                if (to[i] != 0 || stands <= 0) to[i] = Packed(Vector4.Lerp(to[i] == 0 ? floor[i] : Of(to[i]), Foam, 0.62f * (1 - u)));
            }
        }
    }

    // Flecks of foam that go round over the drain, faster the nearer, until it has them.
    void Turning(Span<uint> to, float t, float whirl, float middleX, float middleY)
    {
        foreach (Fleck f in flecks)
        {
            float u = (t * f.Draws + f.Begins) % 1, out_ = 7 + (f.Out - 7) * MathF.Pow(1 - u, 0.75f), much = Math.Min(1, u * 6) * whirl;
            if (much < 0.3f) continue;
            float turn = f.Turn + 2.13f * MathF.Log(out_ + 4) - t * 2.83f, step = 0.8f / out_;
            for (int k = 0; k < f.Long; k++)
            {
                float a = turn + k * step * 1.2f, r = out_ + k * 0.35f;
                int x = (int)(middleX + r * MathF.Cos(a)), y = (int)(middleY + r * MathF.Sin(a) / 1.25f);
                if (x < 4 || y < Face - (int)Stands + 2 || x >= Wide - 4 || y >= Foot - 1) continue;
                int i = y * Wide + x;
                if (basin[i] && high[i] < Stands) to[i] = Packed(Vector4.Lerp(Of(to[i]), Foam, (k == 0 ? 0.95f : 0.75f - 0.06f * k) * much));
            }
        }
    }

    // A net of light over a sheet of 128 pixels that fits itself: true along its threads, which lie half way between one point and the next. And what breaks a line of foam, over one of 64.
    static readonly bool[] Net = MakeNet();
    static readonly bool[] Breaks = [.. Enumerable.Range(0, 64 * 64).Select(static i => DrownedPlan.Rough(i % 64, i / 64, 5, 0x9E72) > 0.46)];
    static bool Rough(int x, int y) => Breaks[(y & 63) * 64 + (x & 63)];

    static bool[] MakeNet()
    {
        const int Side = 128, Cells = 7;
        const double Cell = Side / (double)Cells;
        var net = new bool[Side * Side];
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                int i = (int)(x / Cell), j = (int)(y / Cell);
                double one = 1e9, two = 1e9;
                for (int b = j - 1; b <= j + 1; b++)
                    for (int a = i - 1; a <= i + 1; a++)
                    {
                        int ca = (a + Cells) % Cells, cb = (b + Cells) % Cells;
                        double px = (a + 0.15 + 0.7 * Hash.Hash2(ca, cb, 0x9E71)) * Cell - x, py = (b + 0.15 + 0.7 * Hash.Hash2(cb, ca, 0x9E73)) * Cell - y, d = Math.Sqrt(px * px + py * py * 1.5);
                        if (d < one) (one, two) = (d, one); else if (d < two) two = d;
                    }
                net[y * Side + x] = two - one < 1.7;
            }
        return net;
    }

    static uint Packed(Vector4 c) => 0xFF000000u | (uint)Math.Clamp(c.Z, 0, 255) << 16 | (uint)Math.Clamp(c.Y, 0, 255) << 8 | (uint)Math.Clamp(c.X, 0, 255);
}
