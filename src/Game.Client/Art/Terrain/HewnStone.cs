// One stone, as eight planes cut it out (decision 0190), each a little its own way, and a ninth that takes a corner off. It says for a place how far the stone stands out there and which way it faces. TerrainPainter.Mass.cs sets them at the foot of rock and in the front of dirt.

using System.Runtime.CompilerServices;
using Engine;

namespace Game.Art.Terrain;

struct HewnStone
{
    [InlineArray(8)]
    struct Planes { float first; }

    float x, y, high, leansX, leansY, cutX, cutY, cutAt, cutBy;
    Planes wayX, wayY, at, steep;

    /// <summary>A number of its own, by which its tone and its cuts are told.</summary>
    public int Id { get; private set; }

    /// <summary>How light its stuff is among its fellows, from 0 to 1.</summary>
    public float Tone { get; private set; }

    static float Of(int id, int k, int salt, float from, float to) => from + (to - from) * ((Hash.Bits(id, k, salt) >> 8) / 16777216f);

    /// <summary>A stone with its middle here, so broad and so tall to each side, that stands so far out; how much of its corners is left; and how far its face may lean.</summary>
    public static HewnStone At(float x, float y, float wide, float tall, float high, int id, float corners, float lean)
    {
        var s = new HewnStone { x = x, y = y, high = high, Id = id };
        for (int k = 0; k < 8; k++)
        {
            float way = k * 0.7853982f + Of(id, k, 101, -0.20f, 0.20f), c = MathF.Cos(way), n = MathF.Sin(way);
            (s.wayX[k], s.wayY[k]) = (c, n);
            s.at[k] = (wide * Math.Abs(c) + tall * Math.Abs(n)) * ((k & 1) != 0 ? Of(id, k, 102, corners - 0.07f, corners + 0.07f) : Of(id, k, 103, 0.94f, 1.04f));
            s.steep[k] = Of(id, k, 104, 1.05f, 1.75f) * (n < -0.5f ? 0.85f : 1); // (its upper side slopes more gently, so more of it is seen)
        }
        (s.leansX, s.leansY) = (Of(id, 0, 105, -lean, lean), Of(id, 0, 106, -lean, lean * 0.6f));
        float cut = Of(id, 0, 107, 0, 6.2832f);
        (s.cutX, s.cutY, s.cutAt, s.cutBy) = (MathF.Cos(cut), MathF.Sin(cut), Of(id, 0, 108, -0.10f, 0.35f) * Math.Min(wide, tall), Of(id, 0, 109, 0.25f, 0.55f));
        s.Tone = Of(id, 0, 110, 0, 1);
        return s;
    }

    /// <summary>How far it stands out at a place, under 0 beside it; and how steeply it falls there, east and south.</summary>
    public readonly float Stands(float px, float py, out float east, out float south)
    {
        float dx = px - x, dy = py - y, z = high - leansX * dx - leansY * dy;
        (east, south) = (leansX, leansY);
        float over = dx * cutX + dy * cutY - cutAt;
        if (over > 0) (z, east, south) = (z - cutBy * over, leansX + cutBy * cutX, leansY + cutBy * cutY);
        for (int k = 0; k < 8; k++)
        {
            float other = (at[k] - dx * wayX[k] - dy * wayY[k]) * steep[k];
            if (other < z) (z, east, south) = (other, steep[k] * wayX[k], steep[k] * wayY[k]);
        }
        return z;
    }
}
