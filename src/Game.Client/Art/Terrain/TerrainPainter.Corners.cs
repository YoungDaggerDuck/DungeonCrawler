// The corner of a wall: where its front ends beside open floor (decision 0190). The walls' hub is TerrainPainter.Walls.cs.
//
// The owner, 28 December 2026, of a wall that steps down a tile at a time: "Still looks a bit off? Not as natural and rugged as it can and does on other corners". A front that ends along its tile is a panel that was set there. Rock breaks off at
// a corner. Seen from as high up as everything is seen here, that is a flat which goes aslant from the front back along the wall's side:
//
//   its lines     the top of the front rises toward its end, by as much as the flat goes back, and so does its foot; the ground shows under it
//   its light     it faces between the front and the side, so it is lighter with a torch on that side of it and darker with one on the other
//   its edge      runs down the wall between front and flat, and is no straight line; here and there it catches the light
//   its end       has lost chips: it goes in and out by a pixel or two, in short straight stretches
//
// And where a front ends at the side of a wall that comes toward us, that wall's top hangs over it a little, in the same broken way (TopBeside, TerrainPainter.Tops.cs).

using Engine;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // A line that is broken: it goes from one of its knots to the next, straight, or in a step. From 0 to `most`, and oftener near 0. `line` says which line it is.
    static float Broken(float at, int line, int salt, float each, float most)
    {
        float q = at / each;
        int k = (int)MathF.Floor(q);
        float a = Of(k, line, salt), b = Of(k + 1, line, salt), f = q - k;
        if (Of(k, line, salt + 1) < 0.45f) f = f < 0.5f ? 0 : 1;
        (a, b) = (a * a, b * b);
        return most * (a + (b - a) * f);
    }

    // How far the far side of a top stands back that is one block deep, at a place along it, in pixels: its corners are off by a pixel or two, and between them it is a line that is hardly uneven.
    static float TopBack(in RockCorner ends, int row, float px)
    {
        float from = ends.From(px, out int side), back = Broken(px, row, 0x71C1, 6, 1.2f) - 0.4f;
        return from < 1 ? Math.Max(back, 2 + (side > 0 ? 0 : 0.6f)) : from < 2.5f ? Math.Max(back, 1) : back;
    }

    // How far such a flat is turned from the front, as light sees it: how much lighter it is with all light from its side.
    const float CornerTurns = 0.80f;

    // The free ends of a stretch of front, from tile to tile: either, both or none. Places are in pixels of the world; far off says there is no end near.
    readonly record struct RockCorner(int West, int East, int Ty, bool FreeWest, bool FreeEast)
    {
        /// <summary>The ends of one tile of front.</summary>
        public static RockCorner Of(in Around a, int tx, int ty) => new(tx, tx, ty, a.IsFaced(tx, ty) && !a.IsWall(tx - 1, ty), a.IsFaced(tx, ty) && !a.IsWall(tx + 1, ty));

        /// <summary>Those of a run of front of one rock.</summary>
        public static RockCorner Of(in RockRun run, int ty) => new((int)MathF.Floor(run.West / TS), (int)MathF.Floor(run.East / TS) - 1, ty, run.FreeWest, run.FreeEast);

        /// <summary>True if either end stands free.</summary>
        public bool Any => FreeWest || FreeEast;

        int Line(int side) => side > 0 ? 2 * East + 1 : 2 * West;

        /// <summary>How far a place is from the end it is nearer to, and which that is: 1 the east one, -1 the west one. Far off if none stands free.</summary>
        public float From(float x, out int side)
        {
            float toWest = FreeWest ? x - West * TS : 99, toEast = FreeEast ? (East + 1) * TS - x : 99;
            side = toWest < toEast ? -1 : 1;
            return Math.Min(toWest, toEast);
        }

        /// <summary>True for a block that stands alone. It turns a corner to us, not a side: one flat is broad, the other narrow, or it looks like a barrel.</summary>
        public bool Lone => FreeWest && FreeEast && West == East;
        bool Great(int side) => TerrainPainter.Of(West, Ty, 0x71A8) < 0.5f == side > 0;

        // How broad the flat at an end is, and how far its lines rise.
        float Broad(int side) => !Lone ? TerrainPainter.Of(Line(side), Ty, 0x71A1, 5.0f, 7.0f) : Great(side) ? TerrainPainter.Of(West, Ty, 0x71A1, 5.6f, 8.2f) : TerrainPainter.Of(West, Ty, 0x71AA, 2.2f, 3.6f);
        float Rise(int side) => !Lone ? TerrainPainter.Of(Line(side), Ty, 0x71A2, 1.8f, 3.0f) : Great(side) ? TerrainPainter.Of(West, Ty, 0x71A2, 2.0f, 3.0f) : TerrainPainter.Of(West, Ty, 0x71AB, 1.0f, 1.8f);

        /// <summary>How many pixels the lines of the front rise at so far from an end.</summary>
        public float Up(float from, int side) => Broad(side) is var broad && from >= broad ? 0 : Rise(side) * (1 - from / broad);

        /// <summary>The same at a place; and one that stands alone lies a little aslant.</summary>
        public float UpAt(float x) => !Any ? 0 : Up(From(x, out int side), side) + (Lone ? TerrainPainter.Of(West, Ty, 0x71AC, -0.05f, 0.05f) * (x - (West + 0.5f) * TS) : 0);

        /// <summary>How broad the flat is so many pixels down the front, and how much is chipped off its end there.</summary>
        public float Flat(float down, int side) => Broad(side) + Broken(down, 40 * Ty + Line(side), 0x71A3, 5.5f, 1.8f) - 0.5f;
        public float Chipped(float down, int side, bool clean) => Broken(down, 40 * Ty + Line(side), 0x71A5, 5.0f, clean ? 1.3f : 2.3f) - 0.2f;

        /// <summary>Whether the edge between front and flat catches the light so many pixels down.</summary>
        public bool Catches(float down, int side) => TerrainPainter.Of((int)MathF.Floor(down / 3.5f), 40 * Ty + Line(side), 0x71A7) < 0.62f;
    }
}
