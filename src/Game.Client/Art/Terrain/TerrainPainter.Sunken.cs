// Water sunk into the ground as a hole (decision 0088; the look is WaterLook.Sunken, the hub TerrainPainter.cs): drawn
// tile by tile from which of the eight tiles round it are bank, as a wall reads its neighbours, but turned inside out.
// From its top down, where the tile north of it is bank:
//   the lip        the bank's own ground run on over the water's top row or two, its blades' undersides in shade
//   the face       a row of stones (a light top, a body, a shaded foot, a dark gap between each), then earth
//   the foam       a pale line where the face meets the water, broken here and there
//   the reflection the bank's dark lying in the water for two rows
// then the water's body: its own flat tone, with its ripples (the ground's details). Along a west or east bank a side
// of stone a pixel wide, then a dark line; at the near (south) bank, the bank's lip over the water's foot, a dark line
// above it. Where the face meets a side, the side wins below the face and the face above it.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // Rows of a tile from the top: the lip, the stones, the earth, the foam; then two of reflection.
    const int LipEnd = 2, StonesEnd = 6, EarthEnd = 8, FoamRow = 8, ReflectionEnd = 11;

    // A water tile sunk into the ground, every pixel of it.
    static void SunkenTile(in Around a, int tx, int ty, GroundLook look, SunkenLook sunk, ushort material,
        Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        bool north = !IsWater(a, tx, ty - 1), south = !IsWater(a, tx, ty + 1), west = !IsWater(a, tx - 1, ty), east = !IsWater(a, tx + 1, ty);
        // A bank of open ground has a face; a wall north of the water shows its own face on its own tile, and here only
        // its reflection.
        bool face = north && a.Wall(tx, ty - 1) == Tiles.None && a.Ground(tx, ty - 1) != Tiles.None;
        // The face's ends, where the bank stands out over water on that side (its corner).
        bool faceWestEnd = face && !west && IsWater(a, tx - 1, ty - 1), faceEastEnd = face && !east && IsWater(a, tx + 1, ty - 1);
        uint body = Pack(look.Tones[1]), line = Pack(look.Edge), reflection = Pack(sunk.Reflection), foam = Pack(sunk.Foam);
        for (int ly = 0; ly < TS; ly++)
        {
            for (int lx = 0; lx < TS; lx++)
            {
                int wx = tx * TS + lx, wy = ty * TS + ly, at = ly * stride + lx;
                uint colour = body;
                bool water = true;
                if (face && ly < EarthEnd + 1)
                {
                    water = ly == FoamRow;
                    colour = ly < LipEnd || (ly == LipEnd && Hash.Below(wx, ty, 0x5E1, 3) == 0) ? BankAt(a, tx, ty - 1, wx, wy)
                        : ly == LipEnd ? Pack(TerrainLooks.Ground(a.Ground(tx, ty - 1)).Edge)
                        : ly < StonesEnd ? Stone(sunk, wx, ly - LipEnd - 1, tx)
                        : ly < EarthEnd ? Pack(sunk.Earth[ly == StonesEnd ? 1 : 0])
                        : Hash.Below(wx >> 1, ty, 0x5E2, 5) == 0 ? reflection : foam;
                    // The face's end where the bank's corner stands out over the water: its side, in shade.
                    if (ly > LipEnd && ly < FoamRow && ((faceWestEnd && lx == 0) || (faceEastEnd && lx == TS - 1)))
                        colour = Pack(sunk.Stone[1]);
                }
                else if (north && ly < ReflectionEnd + (face ? 0 : -FoamRow))
                    colour = reflection;
                else if (west && lx == 0) colour = Pack(sunk.Stone[2]);
                else if (east && lx == TS - 1) colour = Pack(sunk.Stone[3]);
                else if ((west && lx == 1) || (east && lx == TS - 2)) colour = line;
                if (south && ly >= TS - 2 && !(face && ly < EarthEnd + 1))
                {
                    // The near bank's lip over the water's foot, its blades reaching a pixel further here and there.
                    if (ly == TS - 1 || Hash.Below(wx, ty, 0x5E3, 2) == 0) { colour = BankAt(a, tx, ty + 1, wx, wy); water = false; }
                    else colour = line;
                }
                else if (south && ly == TS - 3) colour = line;
                pixels[at] = colour;
                what[ly * whatStride + lx] = water && colour == body ? material : (ushort)(material | Shaded);
            }
        }
    }

    // A pixel of the stones along the face: rows of three, each stone five or six pixels wide on a course of its own,
    // light along its top, its body, shaded at its foot, a dark gap between stones. `row` is 0 to 2.
    static uint Stone(SunkenLook sunk, int wx, int row, int tx)
    {
        int offset = Hash.Below(tx, 0, 0x5E4, 6);
        int along = (wx + offset) % 6;
        if (along == 0) return Pack(sunk.Stone[0]);
        return Pack(sunk.Stone[row == 0 ? 3 : row == 1 ? 2 : 1]);
    }

    // The bank's own ground at a pixel, as it is anywhere: its tile, or its body.
    static uint BankAt(in Around a, int tx, int ty, int wx, int wy)
    {
        ushort ground = a.Ground(tx, ty);
        if (ground == Tiles.None || a.Wall(tx, ty) != Tiles.None) return Pack(Palette.Void);
        GroundLook look = TerrainLooks.Ground(ground);
        return GroundColour(look, TerrainLooks.Texture(ground), wx, wy);
    }
}
