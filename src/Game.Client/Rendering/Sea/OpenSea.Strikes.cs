// What a wave does where it strikes rock (decision 0167; OpenSea.cs is the hub, SeaChunk.Rocks.cs says to the pixel where rock stands in the water, SeaChunk.Waves.cs where it keeps a wave from): it stands up and breaks along the side it
// comes in on, white and broad for a moment, runs round the rock, falls back and sends a ring out to sea again, and its foam trails in behind. What it throws up into the air is WaterSheet.cs's.
//
// When a wave strikes is kept nowhere: it is the moment its line comes so near the shore as the edge of the rock is, by the clock and the place alone, so what is seen of a strike is the same through any window. It is worked out once for
// each pixel of an edge, and every pixel of the water near the rock goes by the edge that is nearest.
//
// Something that moves is struck in the same way: it takes its own edge along (ShapeOf). Today that is whoever wades; a boat will be another.

using System.Numerics;
using System.Runtime.InteropServices;
using Engine;
using Game.Art;

namespace Game.Rendering;

public sealed partial class OpenSea
{
    // How much of a line of foam is left past rock, by how much of a wave comes there: a line that has struck is spent, so it is gone for some way behind a rock, and stands again where most of the sea is open.
    static readonly float[] Stood = MakeStood();

    /// <summary>The same, for how much of a wave comes to a place as the wave map has it (SeaChunk.Comers).</summary>
    public static float StoodBy(byte comers) => Stood[comers];

    static float[] MakeStood()
    {
        var table = new float[256];
        for (int k = 0; k < table.Length; k++) table[k] = (float)Smooth(0.22, 0.86, k / 255.0);
        table[255] = 1;
        return table;
    }

    // How far a wave has risen before rock, by how near it is (SeaChunk.Ahead): it is seen some way off, and stands up as it comes.
    static readonly float[] Met = MakeMet();

    static float[] MakeMet()
    {
        var table = new float[256];
        for (int k = 0; k < table.Length; k++) table[k] = (float)Smooth(0, 0.72, k / 255.0);
        return table;
    }

    // How hard a wave strikes that does not break of itself, by how readily a line breaks there.
    static float Unbroken(float ready) => 0.70f * Math.Clamp((ready - 0.16f) * 2.4f, 0, 1);

    // How far a wave is on its way when its line still has so much of it to come, by hundredths of the whole way: Fades the other way round. Before it is a line (more than the whole way to come) it is a wave already, and strikes.
    static readonly float[] OnItsWay = MakeOnItsWay();

    static float[] MakeOnItsWay()
    {
        var table = new float[402];
        for (int k = 0; k < table.Length; k++) table[k] = (float)(1 - Math.Pow(k / 100.0, 1 / 1.15));
        return table;
    }

    float WayGone(float far)
    {
        float k = Math.Clamp(far * 100 / look.Roll, 0, 400);
        int below = (int)k;
        return OnItsWay[below] + (OnItsWay[below + 1] - OnItsWay[below]) * (k - below);
    }

    // When the last wave struck at a pixel of an edge, of one of the two that come (`k`): how long ago, in seconds, how hard it was, from 0 to 1, and which wave. `coming` is where the first of them is in its coming and going there, counted
    // from the `been`th. With `seen`, only as hard as its line of foam is there to be seen.
    (float Ago, float Hard, int Wave) Since(in SeaEdge edge, float coming, int been, int k, bool seen = false)
    {
        coming += 0.5f * k;
        // The newest wave whose line could be there by now, wherever along the shore it runs ahead; and if it runs behind there and has not come, the one before it.
        int wave = (int)(coming - 1.10f * WayGone(edge.At - 2 + Winds));
        float ago = Line(edge, coming, been + wave, k, out float go) - wave;
        if (ago < 0) ago = Line(edge, coming, been + --wave, k, out go) - wave;
        int g = Math.Clamp((int)(go * 1024), 0, 1024), turn = (been + wave) * 77 + k * 40;
        float ready = Readily[(((edge.FootY + 131 + 3 * turn) & 255) << 8) | ((edge.FootX + 5 * turn) & 255)], high = Math.Clamp((ready - look.Breaks + Breaking[g]) * (1 / 0.24f), 0, 1) * Standing[g];
        if (seen)
        {
            // (Farther out than it begins there is none, and near the sand little is left of it.)
            float near = Math.Clamp((edge.At - look.Dies.Gone) * diesOver, 0, 1);
            return (MathF.Max(ago, 0) * (float)look.Every, go > 0.02f ? high * near * near * (3 - 2 * near) : 0, been + wave);
        }
        // (A wave that does not break of itself strikes too, but not as hard.)
        return (MathF.Max(ago, 0) * (float)look.Every, Math.Max(high, Unbroken(ready)), been + wave);
    }

    // Where a wave of a number is in its coming and going, counted from when its line was at an edge; and how far on its way it was then.
    float Line(in SeaEdge edge, float coming, int wave, int k, out float go)
    {
        int turn = wave * 77 + k * 40;
        go = WayGone(edge.At - 2 - Winding[(((edge.FootY + turn) & 255) << 8) | ((edge.FootX + 3 * turn) & 255)]);
        return coming - 1.10f * go;
    }

    // What a wave that has struck an edge does to the water before it, for a painting; all of it 0 for one that has long gone by. How far out the water is piled up against the rock; how far what is thrown back from there has got, and
    // how thick with foam that is; where the ring is that goes on out to sea (below 0 for none), and how strong; and how far the foam it leaves reaches, and how much of it there is. And its turn: by that no two waves leave the same lace.
    struct Hit
    {
        public float Piled, Back, Thick, Ring, Strong, Reach, Left;
        public int Turn;

        public static Hit Of((float Ago, float Hard, int Wave) strike, in SeaEdge edge)
        {
            (float ago, float hard, float square) = (strike.Ago, strike.Hard * edge.Comes, edge.Square);
            Hit hit = default;
            (hit.Ring, hit.Turn) = (-9, strike.Wave * 77);
            if (ago <= 0 || ago >= 3 || hard < 0.05f) return hit;
            // How much of a strike this side takes; and how much of what is left of it trails in here, in the lee.
            float open = Math.Clamp(0.40f + 0.60f * square, 0.10f, 1), lee = Math.Clamp(-square * 1.6f, 0, 1);
            float up = ago < 0.12f ? ago / 0.12f : MathF.Max(0, 1 - (ago - 0.12f) / 0.60f), thins = Math.Clamp(1.16f - ago / 1.4f, 0, 1);
            hit.Piled = (0.5f + 3.0f * hard) * up * open;
            // Out fast at first, then ever slower, and it thins as it goes.
            hit.Back = 1 + (2.5f + 10.5f * hard) * open * (1 - MathF.Exp(-ago / 0.30f));
            hit.Thick = MathF.Min(ago / 0.05f, 1) * MathF.Sqrt(hard) * thins * MathF.Sqrt(thins) * MathF.Min(open * 1.4f, 1);
            if (ago is > 0.12f and < 1.4f && square > -0.3f) (hit.Ring, hit.Strong) = (3 + 17 * (ago - 0.12f), (0.35f + 0.45f * hard) * (1.4f - ago));
            hit.Reach = lee > 0 ? 4 + 21 * hard * lee * (1 - MathF.Exp(-ago / 0.8f)) : 4 + 12 * hard * (1 - MathF.Exp(-ago / 0.4f));
            hit.Left = (0.35f + 0.65f * hard) * (1 - ago / 3);
            return hit;
        }
    }

    // What the last two waves did at a pixel of an edge, for a painting; and which way it looks: how squarely toward the waves, and whether away from the light.
    struct Blow
    {
        public Hit One, Two;
        public float Square;
        public bool Shades;
    }

    // Those of every edge of the chunks the window was copied from, one chunk's after another's; and from which on those of each chunk are, by its place across and down among them.
    Blow[] blows = new Blow[4096];
    readonly int[] blowsFrom = new int[24];
    int blowsAcross;

    // Works out what the waves do at every edge in the window, at the moment that Swell was last asked for.
    void Strike()
    {
        int x0 = Num.FloorDiv(atX, SeaChunk.Px), y0 = Num.FloorDiv(atY, SeaChunk.Px), x1 = Num.FloorDiv(atX + Wide - 1, SeaChunk.Px), y1 = Num.FloorDiv(atY + High - 1, SeaChunk.Px), count = 0;
        blowsAcross = x1 - x0 + 1;
        for (int cy = y0; cy <= y1; cy++)
            for (int cx = x0; cx <= x1; cx++)
            {
                int at = (cy - y0) * blowsAcross + cx - x0;
                if (at >= blowsFrom.Length) return;
                blowsFrom[at] = count;
                if (At(cx, cy) is not { Meets: true } chunk) continue;
                ReadOnlySpan<SeaEdge> edges = CollectionsMarshal.AsSpan(chunk.Edges);
                if (blows.Length < count + edges.Length) Array.Resize(ref blows, Math.Max(count + edges.Length, blows.Length * 2));
                for (int k = 0; k < edges.Length; k++)
                {
                    ref readonly SeaEdge edge = ref edges[k];
                    ref Blow blow = ref blows[count + k];
                    blow.One = Hit.Of(Since(edge, wavePart + edge.Phase + 8, waves, 0), edge);
                    blow.Two = Hit.Of(Since(edge, wavePart + edge.Phase + 8, waves, 1), edge);
                    (blow.Square, blow.Shades) = (edge.Square, edge.OutX * 0.6f + edge.OutY * 0.8f > 0.3f);
                }
                count += edges.Length;
            }
    }

    int BlowRow(int wy) => (Num.FloorDiv(wy, SeaChunk.Px) - Num.FloorDiv(atY, SeaChunk.Px)) * blowsAcross - Num.FloorDiv(atX, SeaChunk.Px);

    ref readonly Blow BlowAt(int row, int wx, ushort edge) => ref blows[blowsFrom[row + Num.FloorDiv(wx, SeaChunk.Px)] + edge - 1];

    // A pixel of the sea by rock. `far` is how far it lies from the rock's edge, `blow` what the waves do at the edge that is nearest.
    void Struck(ref Vector4 c, int wx, int wy, float far, in Blow blow, float t)
    {
        if (far <= 0) return;
        byte[] noises = OpenWater.Noises;
        float fine = noises[(((wy + (int)(2 * t)) & 255) << 8) | ((wx - (int)(2 * t)) & 255)] * (1 / 255f), square = blow.Square;
        // At rest the water laps at its foot: a faint line, broken, that comes and goes.
        if (far < 1.6f && square > -0.55f && fine > 0.46f)
        {
            float laps = OpenWater.Broader[(((wy + (int)(3 * t)) & 255) << 8) | ((wx + (int)(2 * t)) & 255)] * (1 / 255f) + 0.12f * MathF.Sin(t * 1.3f + wx / 23f + wy / 17f);
            if (laps > 0.54f) c = Vector4.Lerp(c, foamPale, 0.50f);
        }
        float broad = OpenWater.Broader[((wy & 255) << 8) | (wx & 255)] * (1 / 255f);
        for (int k = 0; k < 2; k++)
        {
            ref readonly Hit hit = ref k == 0 ? ref blow.One : ref blow.Two;
            if (hit.Left <= 0) continue;
            int turn = hit.Turn + 40 * k;
            // White where the water is piled up against it.
            if (far < hit.Piled * (0.62f + 0.76f * fine))
            {
                c = foamWhite;
                return;
            }
            // What is thrown back from there: white water, close at first, that opens into lace as it thins; between its threads the green of water with air in it; and on the side away from the light a line of shade before it.
            // (Its front runs ragged, as no two threads of it get as far.)
            float at = far - 2.6f * (fine - 0.5f) - 3.4f * (broad - 0.5f);
            if (hit.Thick > 0.04f && at < hit.Back)
            {
                // (A thread is thick here and thin there, and broken where it is thinnest.)
                float web = Web(wx + turn, wy + 3 * turn), thread = hit.Thick * (0.70f + 0.45f * MathF.Max(at, 0) / hit.Back) * (0.42f + 1.16f * fine);
                if (web < 3.3f * thread - 0.55f) c = foamWhite;
                else if (web < 5.4f * thread - 0.45f) c = Vector4.Lerp(c, foamPale, 0.86f);
                else c = Vector4.Lerp(c, foamBack, 0.55f * MathF.Min(hit.Thick * 1.6f, 1));
                continue;
            }
            if (blow.Shades && hit.Thick > 0.22f && at < hit.Back + 1.5f) c *= 1 - 0.20f * MathF.Min(hit.Thick * 1.5f, 1);
            // The ring that goes back out to sea.
            if (hit.Ring > 0 && MathF.Abs(far - hit.Ring) < 0.65f && fine > 0.26f + 0.018f * hit.Ring) c = Vector4.Lerp(c, foamPale, hit.Strong);
            // The foam it leaves: round the side it struck, and trailing in behind the rock; it opens and is gone.
            if (far < hit.Reach && Lace(wx + turn, wy + 3 * turn, 0, 0) < 3.4f * hit.Left * (1 - far / (hit.Reach + 3)) * (0.50f + 0.9f * broad)) c = Vector4.Lerp(c, foamPale, 0.30f + 0.62f * hit.Left);
        }
    }

    /// <summary>How hard a wave struck a rock within the last so many seconds, from 0 to 1, where it is struck hardest: 0 if none did. For the ear, which hears it the moment it is seen.</summary>
    public float StruckWithin(SeaChunk chunk, in SeaRock rock, double clock, double seconds)
    {
        SeaEdge edge = chunk.Edges[rock.Fore];
        if (edge.Takes < 0.06f) return 0;
        double at = clock / look.Every, whole = Math.Floor(at);
        for (int k = 0; k < 2; k++)
        {
            (float ago, float hard, _) = Since(edge, (float)(at - whole) + edge.Phase + 8, (int)(long)whole, k);
            if (ago > 0 && ago <= seconds) return hard * edge.Takes;
        }
        return 0;
    }

    /// <summary>
    /// Throws up the water of the waves that have just struck a rock, at a moment of the clock: into `before` what goes up before it and into `behind` what goes up behind it, two pictures whose corner lies at a pixel of the world. False if
    /// none has.
    /// </summary>
    public bool Throw(SeaChunk chunk, in SeaRock rock, double clock, WaterSheet before, WaterSheet behind, int left, int top)
    {
        double x = (rock.Left + rock.Right) / 2, y = (rock.Top + rock.Bottom) / 2;
        return Throw(CollectionsMarshal.AsSpan(chunk.Edges).Slice(rock.From, rock.Count), Way(Num.FloorToInt(x / TS + 0.5), Num.FloorToInt(y / TS + 0.5)), clock, before, behind, left, top);
    }

    /// <summary>
    /// The same for something that moves: `shape` is its edge as ShapeOf has it, and `x`, `y` where its foot is now, in the world's art pixels; `much` is how much it stands in a wave's way, from 0 to 1. Only a line of foam strikes it that is
    /// there to be seen (no wave rises before it, as one does before rock).
    /// </summary>
    public bool Throw(ReadOnlySpan<SeaEdge> shape, double x, double y, double much, double clock, WaterSheet before, WaterSheet behind, int left, int top)
    {
        if (shape.Length > moved.Length) moved = new SeaEdge[shape.Length];
        (float wayX, float wayY) = Way(Num.FloorToInt(x / TS + 0.5), Num.FloorToInt(y / TS + 0.5));
        for (int k = 0; k < shape.Length; k++)
        {
            ref SeaEdge edge = ref moved[k];
            edge = shape[k];
            (edge.X, edge.Y) = ((float)(x + edge.X), (float)(y + edge.Y));
            int px = Num.FloorToInt(edge.X), py = Num.FloorToInt(edge.Y);
            edge.Takes = 0;
            if (At(Num.FloorDiv(px, SeaChunk.Px), Num.FloorDiv(py, SeaChunk.Px)) is not { } chunk) continue;
            int i = (py & (SeaChunk.Px - 1)) * SeaChunk.Px + (px & (SeaChunk.Px - 1));
            float shore = chunk.Shore[i];
            if (shore <= 0) continue;
            edge.Square = edge.OutX * wayX + edge.OutY * wayY;
            (edge.At, edge.Phase) = (shore - (chunk.Meets ? chunk.Late[i] * 0.25f : 0), PhaseAt(edge.X, edge.Y));
            (edge.FootX, edge.FootY) = (Whole(edge.X - wayX * shore), Whole(edge.Y - wayY * shore));
            edge.Takes = (float)much * (chunk.Meets ? Stood[chunk.Comers[i]] : 1) * Math.Clamp(0.14f + 0.86f * edge.Square, 0, 1);
        }
        return Throw(moved.AsSpan(0, shape.Length), (wayX, wayY), clock, before, behind, left, top, seen: true);
    }

    SeaEdge[] moved = [];

    /// <summary>The edge of something with a waterline, all round it, off its foot: for something that moves, which has it once and takes it along.</summary>
    public static SeaEdge[] ShapeOf(Waterline line)
    {
        var shape = new List<SeaEdge>();
        for (int y = line.Top - 1; y <= line.Top + line.High; y++)
            for (int x = line.Left - 1; x <= line.Left + line.Wide; x++)
            {
                if (line.Covers(x, y) || !(line.Covers(x - 1, y) || line.Covers(x + 1, y) || line.Covers(x, y - 1) || line.Covers(x, y + 1))) continue;
                int awayX = 0, awayY = 0;
                for (int j = -3; j <= 3; j++)
                    for (int i = -3; i <= 3; i++)
                        if (line.Covers(x + i, y + j)) (awayX, awayY) = (awayX - i, awayY - j);
                float length = MathF.Sqrt(awayX * awayX + awayY * awayY);
                if (length >= 1) shape.Add(new SeaEdge { X = x + 0.5f, Y = y + 0.5f, OutX = awayX / length, OutY = awayY / length });
            }
        return [.. shape];
    }

    bool Throw(ReadOnlySpan<SeaEdge> edges, (float X, float Y) way, double clock, WaterSheet before, WaterSheet behind, int left, int top, bool seen = false)
    {
        double at = clock / look.Every, whole = Math.Floor(at);
        int been = (int)(long)whole;
        float part = (float)(at - whole) + 8;
        ref readonly SeaEdge middle = ref edges[edges.Length / 2];
        bool begun = false;
        for (int k = 0; k < 2; k++)
        {
            // (With the last wave long gone by, all its water is down again, and there is nothing to work out.)
            if (Since(middle, part + middle.Phase, been, k).Ago is > WaterSheet.Lasts + 1.8f and < 5) continue;
            foreach (ref readonly SeaEdge edge in edges)
            {
                if (edge.Takes < 0.06f) continue;
                (float ago, float hard, int wave) = Since(edge, part + edge.Phase, been, k, seen);
                if (ago >= WaterSheet.Lasts) continue;
                if (!begun)
                {
                    begun = true;
                    before.Begin(left, top);
                    behind.Begin(left, top);
                }
                (edge.OutY > -0.12f ? before : behind).Throw(edge, ago, hard * edge.Takes, way.X, way.Y, (wave * 2 + k) & 1023);
            }
        }
        return begun;
    }
}
