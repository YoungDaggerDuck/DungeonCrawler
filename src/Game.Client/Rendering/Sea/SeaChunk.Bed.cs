// A sea chunk's bed and the water over it as it lies still (SeaChunk.cs is the hub; the look is tools/mockups/coast.py's): the sand going on under the shallows, weed on it in dark beds that lean, shells, stones and sea stars, stones at
// the foot of rock; how deep each pixel is taken to be, deepening slowly across the shallows with a sand bar here and there, then going down in two steps at the shelf's edge and in two more at the deep's; the water's tone by that depth
// and how much of the bed is seen through it; and the three kinds of dark where the world ends, each a third of the way to night.
//
// Where two kinds of sea meet, the line follows the tiles with its corners round and wanders a little by its place, as the shore does.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art.Terrain;

namespace Game.Rendering;

public sealed partial class SeaChunk
{
    // A row of its tiles; says how many of them have the sea over them, which is what takes time.
    int Lay(SeaLook look, Work w, int ly)
    {
        TileLook sand = TerrainLooks.Ground(look.Bed).Tile ?? throw new InvalidOperationException("A sea's bed is a ground that is a tile repeated.");
        PlainLook? cold = w.AnyCold ? TerrainLooks.Ground(look.Coasts[w.Coast].Bed).Plain : null;
        int wet = 0;
        for (int lx = 0; lx < Size; lx++)
        {
            if (w.Kind[T(lx, ly)] >= 0) wet++;
            LayTile(look, sand, cold, w, lx, ly);
        }
        return wet;
    }

    void LayTile(SeaLook look, TileLook sand, PlainLook? coldSand, Work w, int lx, int ly)
    {
        int k = T(lx, ly), tx = Cx * Size + lx, ty = Cy * Size + ly;
        // (Under rock that stands in it the sea is painted as anywhere: the rock's own picture is over it, and where that is rounded off at a corner there is water. Under boards it is not painted at all: they lie in the ground's picture.)
        bool covered = w.Covered[k] && !w.Rock[k], runs = w.Kind[k] >= 0 ? !w.Covered[k] : w.Runs[k], below = w.Rock[T(lx, ly - 1)] && !w.Rock[k];
        // The kinds of sea round it, a tile each way: where they are all one there is no line to find. And whether anything stands within two tiles.
        int least = int.MaxValue, most = 0;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
            {
                int kind = Math.Max((int)w.Kind[T(lx + ox, ly + oy)], 0);
                (least, most) = (Math.Min(least, kind), Math.Max(most, kind));
            }
        bool stands = false, rocks = false;
        for (int oy = -2; oy <= 2; oy++)
            for (int ox = -2; ox <= 2; ox++)
            {
                stands |= w.Covered[T(lx + ox, ly + oy)] || w.Stone[T(lx + ox, ly + oy)];
                rocks |= w.Rock[T(lx + ox, ly + oy)];
            }
        // What lies on the bed in this tile: only well out in the shallows, off the weed. By handfuls: in some squares of three tiles by three every other tile has something, and elsewhere one tile in many.
        TileDetail? thing = null;
        int thingX = 0, thingY = 0;
        bool handful = Hash.Below(Num.FloorDiv(tx, 3), Num.FloorDiv(ty, 3), 0x5EA5, 100) < look.Handfuls;
        if (look.Things.Length > 0 && most == 0 && w.Kind[k] == 0 && !stands && Hash.Below(tx, ty, 0x5EA1, handful ? 2 : look.ThingsOneIn) == 0)
        {
            thing = look.Things[Hash.Below(tx, ty, 0x5EA2, look.Things.Length)];
            (thingX, thingY) = (1 + Hash.Below(tx, ty, 0x5EA3, TS - 1 - thing.Width), 1 + Hash.Below(tx, ty, 0x5EA4, TS - 1 - thing.Height));
            int at = (ly * TS + thingY) * Px + lx * TS + thingX;
            if (Shore[at] < 10 || Shore[at + (thing.Height - 1) * Px + thing.Width - 1] < 10 || Weedy(look, tx * TS + thingX + thing.Width / 2, ty * TS + thingY + thing.Height / 2) > look.WeedFrom - 0.03f) thing = null;
        }
        bool comes = false;
        Vector3 cast = new(look.BedCast.R, look.BedCast.G, look.BedCast.B), lift = new(look.Lift.R, look.Lift.G, look.Lift.B);
        Rgba[] tones = look.Tones, others = w.AnyCold ? look.Coasts[w.Coast].Tones : tones;
        Span<float> edge = stackalloc float[6];
        for (int py = 0; py < TS; py++)
        {
            float v = (py + 0.5f) / TS - 0.5f;
            int cy = v < 0 ? ly - 1 : ly;
            v -= cy - ly;
            for (int px = 0; px < TS; px++)
            {
                int i = (ly * TS + py) * Px + lx * TS + px, wx = tx * TS + px, wy = ty * TS + py;
                float s = Shore[i];
                int aux = (covered ? Covered : 0) | (runs ? Runs : 0);
                comes |= runs && s is > -Highest - 4 and < 14;
                if (s <= 0 && (!runs || s < -Highest - 2))
                {
                    (Body[i], Open[i], Aux[i], Tone[i]) = (0, 0, (byte)aux, 0);
                    continue;
                }

                // How far past each line between two kinds of sea, in pixels: far past, or far short of it, where no such line is near.
                for (int b = 1; b <= 5; b++) edge[b] = b <= least ? 18 : b > most ? -18 : Soft(w, lx, ly, px, py, b) + Wander(wx, wy, b);
                float out_ = MathF.Max(s, 0), depth;
                bool blade = false, stone = false, lies = false;
                if (edge[1] < 0)
                {
                    // The shallows: deeper the farther out, but for a bar of sand here and there, which lies along the shore.
                    float bar = out_ > 4 ? Smooth(0.56f, 0.74f, 0.5f * Field(out_ / 23, (wx + 0.4f * wy) / 75, 0x5EB1) + 0.5f * Field(out_ / 23 + 7.3f, (wy - 0.4f * wx) / 75, 0x5EB2)) * MathF.Min(out_ / 60, 1) : 0;
                    depth = 0.02f + 0.24f * MathF.Pow(MathF.Min(out_ / look.Wide, 1), 0.9f) - 0.07f * bar;
                }
                else if (edge[1] < 5) depth = look.ShelfSteps[0];
                else if (edge[1] < 12) depth = look.ShelfSteps[1];
                else if (edge[2] < 0) depth = look.ShelfSteps[2];
                else if (edge[2] < 6) depth = look.DeepSteps[0];
                else if (edge[2] < 14) depth = look.DeepSteps[1];
                else depth = look.DeepSteps[2];
                int dark = (edge[3] > 0 ? 1 : 0) + (edge[4] > 0 ? 1 : 0) + (edge[5] > 0 ? 1 : 0);

                // The bed there.
                float cold = 0;
                if (coldSand != null)
                {
                    float cu = (px + 0.5f) / TS - 0.5f;
                    int near = cu < 0 ? lx - 1 : lx;
                    cold = Between(w.Colder, near, cy, cu - (near - lx), v);
                    if (cold is > 0 and < 1) cold = Smooth(0.18f, 0.82f, cold + (0.34f * (Field((0.8f * wx + 0.6f * wy) / 37, (0.8f * wy - 0.6f * wx) / 29, 0x5EC7) - 0.5f) + 0.16f * (Field((0.6f * wx - 0.8f * wy) / 11, (0.8f * wx + 0.6f * wy) / 13, 0x5EC8) - 0.5f)) * MathF.Min(1, 5 * cold * (1 - cold)));
                }
                if (coldSand != null) Chill[i] = (byte)MathF.Round(255 * cold);
                uint p = cold >= 1 ? coldSand!.At(wx, wy) : sand.At(wx, wy);
                Vector3 bed = new Vector3(p & 255, (p >> 8) & 255, (p >> 16) & 255) * cast;
                if (cold is > 0 and < 1)
                {
                    uint other = coldSand!.At(wx, wy);
                    bed = Vector3.Lerp(bed, new Vector3(other & 255, (other >> 8) & 255, (other >> 16) & 255) * cast, cold);
                }
                if (look.Weed.Length > 0 && s > 46 && edge[1] < -10 && Weedy(look, wx, wy) is var weed && weed > look.WeedFrom)
                {
                    int stalk = (wx >> 1) + (int)MathF.Round(2 * MathF.Sin(wy / 3f)), high = Num.FloorDiv(wy, 5), up = wy - high * 5;
                    if (Hash.Below(stalk, high, 0x5EC1, 100) >= 16 || weed > look.WeedFrom + 0.03f)
                    {
                        // Darker along the top of a bed, where it begins; lighter at the top of each blade.
                        bool begins = Weedy(look, wx, wy - 3) <= look.WeedFrom && Weedy(look, wx, wy + 3) > look.WeedFrom;
                        float tone = 1.2f + 3.2f * ((float)Hash.Hash2(stalk, high, 0x5EC2) - 0.5f) + (up < 2 ? 1.5f : 0) - (begins ? 1.2f : 0);
                        bed = Of(look.Weed[Math.Clamp((int)MathF.Round(tone), 0, look.Weed.Length - 1)]);
                        blade = true;
                    }
                }
                if (thing != null && !blade && px >= thingX && py >= thingY && px < thingX + thing.Width && py < thingY + thing.Height && thing.Rows[py - thingY][px - thingX] is var letter and not '.')
                {
                    bed = Of(thing.Colours[letter]);
                    lies = true;
                }
                if (edge[1] > 0) bed *= new Vector3(0.60f, 0.72f, 0.80f);
                if (rocks && s > 0 && Stone(w, lx, ly, px, py, wx, wy))
                {
                    // A stone at the foot of rock: light along its upper left, dark along its lower right.
                    bed = Of(look.Stones[!Stone(w, lx, ly, px + 2, py + 2, wx + 2, wy + 2) ? 2 : Stone(w, lx, ly, px - 2, py - 2, wx - 2, wy - 2) ? 1 : 0]);
                    stone = true;
                }
                if (edge[1] is > -5 and <= 0 && !stone) bed = Vector3.Min(bed * 1.08f, new Vector3(255));

                // The water over it: its tone by its depth, and how much of the bed is seen through it, in steps.
                int at_ = Math.Clamp((int)MathF.Round(Math.Clamp(depth, 0, 1) * (tones.Length - 1)), 0, tones.Length - 1);
                Vector3 hue = Of(tones[at_]);
                if (cold > 0) hue = Vector3.Lerp(hue, Of(others[at_]), cold);
                float see = MathF.Floor((Math.Clamp(look.Clear - 0.80f * depth, 0.06f, 0.66f) + 0.26f * Math.Clamp(1 - out_ / 14, 0, 1)) * 12) / 12;
                if (lies) see = MathF.Max(see, 0.62f);
                Vector3 wash = Vector3.One - Math.Clamp(depth * 2.2f, 0, 1) * new Vector3(0.34f, 0.06f, 0);
                Vector3 body = bed * see * wash * (new Vector3(0.42f) + hue * (0.58f * 1.3f / 255)) + hue * (1 - see);
                // (Lighter than its tones from some way out: SeaLook.Lift.)
                body *= Vector3.One + (lift - Vector3.One) * Math.Clamp((out_ - 4) / 20, 0, 1);
                if (dark > 0) body *= 1 - (1 - look.Night) * MathF.Pow(dark / 3f, 0.8f);
                // What stands in it shades it, down and to the right; and lies in it upside down, dark, for most of a tile below its foot.
                if (rocks && (Stands(w, lx * TS + px - 5, ly * TS + py - 6) || Stands(w, lx * TS + px - 9, ly * TS + py - 3))) body *= new Vector3(0.74f, 0.78f, 0.84f);
                if (below && py < Mirrored && s > 0) body = Vector3.Lerp(body, body * new Vector3(0.30f, 0.44f, 0.50f) + new Vector3(4, 16, 20), 0.62f * MathF.Pow(1 - py / (float)Mirrored, 0.8f));
                body = Vector3.Clamp(body, Vector3.Zero, new Vector3(255));
                Body[i] = (uint)body.X | ((uint)body.Y << 8) | ((uint)body.Z << 16) | 0xFF000000u;

                // How open the sea is here: between the tiles' middles.
                float u = (px + 0.5f) / TS - 0.5f;
                int cx = u < 0 ? lx - 1 : lx;
                u -= cx - lx;
                float shelf = Between(w.Shelf, cx, cy, u, v), deep = Between(w.Deep, cx, cy, u, v);
                Open[i] = (byte)MathF.Round(100 * Smooth(-10, 40, shelf) + 100 * Smooth(-10, 50, deep));
                int net = edge[1] < -3 && s > 5 && !blade ? (int)MathF.Round(15 * MathF.Min(s / 30, 1) * MathF.Min(see / 0.66f, 1)) : 0;
                Aux[i] = (byte)(aux | dark | (net << NetShift));
                Tone[i] = (byte)Math.Clamp((int)MathF.Round(Math.Clamp(depth, 0, 1) * (tones.Length - 1) * ToneStep), 0, 255);
            }
        }
        Noted(lx, ly, comes);
    }

    // How much of the sea's shallows round a tile are of a coast of their own, from 0 to 1, the nearer the more; so that the one water runs into the other over some tiles.
    static float ColderAt(Work w, int lx, int ly)
    {
        const int reach = 5;
        float cold = 0, all = 0;
        for (int oy = -reach; oy <= reach; oy++)
            for (int ox = -reach; ox <= reach; ox++)
            {
                int k = T(lx + ox, ly + oy), far = ox * ox + oy * oy;
                if (w.Kind[k] != 0 || far > reach * reach) continue;
                float near = 1 - far / (reach * reach + 1f);
                all += near;
                if (w.Cold[k]) cold += near;
            }
        return all == 0 ? 0 : cold / all;
    }

    static Vector3 Of(Rgba c) => new(c.R, c.G, c.B);

    // How far below its foot a rock that stands in the sea is seen in it, in pixels.
    const int Mirrored = 12;

    // (After the last pixel of a tile: whether the sea comes and goes anywhere in it.)
    void Noted(int lx, int ly, bool comes) => Comes[ly * Size + lx] = (byte)(comes ? 1 : 0);

    static float Between(float[] tiles, int cx, int cy, float u, float v)
    {
        float top = tiles[C(cx, cy)] + (tiles[C(cx + 1, cy)] - tiles[C(cx, cy)]) * u, low = tiles[C(cx, cy + 1)] + (tiles[C(cx + 1, cy + 1)] - tiles[C(cx, cy + 1)]) * u;
        return top + (low - top) * v;
    }

    // Where weed grows on the bed: a soft field, over the share of it the look says.
    static float Weedy(SeaLook look, int wx, int wy) => 0.8f * Field(wx / 50f, wy / 36f, 0x5EC3) + 0.2f * Field(wx / 12f, wy / 10f, 0x5EC4);

    // True for a pixel of a wall's picture: its tile, and half a tile north of it, where its top is drawn. In its own pixels, which may lie past it.
    static bool Stands(Work w, int x, int y) => w.Rock[T(Num.FloorDiv(x, TS), Num.FloorDiv(y, TS))] || w.Rock[T(Num.FloorDiv(x, TS), Num.FloorDiv(y + TS / 2, TS))];

    // How far a pixel of a tile lies from the nearest tile within two that a wall stands on, in pixels: 99 for none. (What stands in the sea, to the pixel: SeaChunk.Rocks.cs.)
    static float Nearest(Work w, int lx, int ly, int px, int py)
    {
        float best = 99, x = px + 0.5f, y = py + 0.5f;
        for (int oy = -2; oy <= 2; oy++)
            for (int ox = -2; ox <= 2; ox++)
            {
                if (!w.Rock[T(lx + ox, ly + oy)]) continue;
                float ax = MathF.Max(MathF.Max(ox * TS - x, x - (ox + 1) * TS), 0), ay = MathF.Max(MathF.Max(oy * TS - y, y - (oy + 1) * TS), 0);
                best = MathF.Min(best, MathF.Sqrt(ax * ax + ay * ay));
            }
        return best;
    }

    // True where a stone lies on the bed at the foot of rock: in handfuls, fewer the farther from it. The pixel may lie a little past its tile.
    static bool Stone(Work w, int lx, int ly, int px, int py, int wx, int wy)
    {
        float near = Nearest(w, lx, ly, px, py);
        return near is > 0 and < 20 && 0.6f * Field(wx / 26f, wy * 1.2f / 26, 0x5ED1) + 0.4f * Field(wx / 8f, wy * 1.2f / 8, 0x5ED2) > 0.47f + 0.02f * near;
    }

    // How far a pixel lies past the line where a kind of sea begins, in pixels: its tiles and those beside them weighed softly, so the line keeps to the tiles and rounds their corners.
    static float Soft(Work w, int lx, int ly, int px, int py, int kind)
    {
        float sum = 0;
        for (int oy = 0; oy < 3; oy++)
        {
            float row = 0;
            for (int ox = 0; ox < 3; ox++)
                if (w.Kind[T(lx + ox - 1, ly + oy - 1)] >= kind) row += Weights[px * 3 + ox];
            sum += row * Weights[py * 3 + oy];
        }
        return Probit[(int)MathF.Round(Math.Clamp(sum, 0, 1) * (Probit.Length - 1))];
    }

    // How a line between two kinds of sea wanders by its place, in pixels: the shelf's edge least, the deep's most.
    static float Wander(int wx, int wy, int kind)
    {
        (float much, float fine, float cell) = kind == 1 ? (1f, 3f, 9f) : kind == 2 ? (2f, 4f, 11f) : (1.6f, 3f, 9f);
        return 11.5f * much * (0.34f * (Field(wx / 14f, wy / 14f, 0x5E10 + kind) - 0.5f) + 0.16f * (Field(wx / 5f, wy / 5f, 0x5E20 + kind) - 0.5f)) + fine * (Field(wx / cell, wy / cell, 0x5E30 + kind) - 0.5f);
    }

    static float Smooth(float a, float b, float x)
    {
        x = Math.Clamp((x - a) / (b - a), 0, 1);
        return x * x * (3 - 2 * x);
    }

    // Soft chance over the plane, from 0 to 1, a cell of 1.
    static float Field(float x, float y, int salt)
    {
        int ix = (int)MathF.Floor(x), iy = (int)MathF.Floor(y);
        float u = x - ix, v = y - iy;
        (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
        float a = Chance(ix, iy, salt), b = Chance(ix + 1, iy, salt), c = Chance(ix, iy + 1, salt), d = Chance(ix + 1, iy + 1, salt);
        return (a + (b - a) * u) * (1 - v) + (c + (d - c) * u) * v;
    }

    static float Chance(int x, int y, int salt) => (Hash.Bits(x, y, salt) >> 8) * (1f / 16777216);

    // How broadly a line between two kinds of sea is rounded, in pixels: a bell of this breadth over the tiles.
    const double Round = 6;

    // The share of that bell that falls on the tile before a pixel's own, on its own and on the one after, by where the pixel lies in its tile; and how far from the bell's middle a share of it is reached, in pixels.
    static readonly float[] Weights = MakeWeights();
    static readonly float[] Probit = MakeProbit();

    static float[] MakeWeights()
    {
        var weights = new float[TS * 3];
        Span<double> part = stackalloc double[3];
        for (int l = 0; l < TS; l++)
        {
            double sum = 0;
            for (int o = 0; o < 3; o++) sum += part[o] = Bell(((o - 1) * TS + TS - (l + 0.5)) / Round) - Bell(((o - 1) * TS - (l + 0.5)) / Round);
            for (int o = 0; o < 3; o++) weights[l * 3 + o] = (float)(part[o] / sum);
        }
        return weights;
    }

    static float[] MakeProbit()
    {
        var table = new float[1025];
        for (int k = 0; k < table.Length; k++)
        {
            double share = k / (table.Length - 1.0), low = -3, high = 3;
            for (int n = 0; n < 40; n++)
            {
                double middle = (low + high) / 2;
                if (Bell(middle) < share) low = middle;
                else high = middle;
            }
            table[k] = (float)((low + high) / 2 * Round);
        }
        return table;
    }

    // The share of a bell that lies before a place, in its own breadths (the error function, by Abramowitz and Stegun's fit).
    static double Bell(double z)
    {
        double x = Math.Abs(z) / Math.Sqrt(2), t = 1 / (1 + 0.3275911 * x);
        double erf = 1 - ((((1.061405429 * t - 1.453152027) * t + 1.421413741) * t - 0.284496736) * t + 0.254829592) * t * Math.Exp(-x * x);
        return z < 0 ? 0.5 * (1 - erf) : 0.5 * (1 + erf);
    }
}
