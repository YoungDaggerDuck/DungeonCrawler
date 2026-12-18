// Water sunk into the ground as a hole (decision 0088; the look is WaterLook.Sunken, the hub TerrainPainter.cs), after the
// owner's own picture of a pond (reference 32): drawn tile by tile from which of the tiles round it are bank, as a wall
// reads its neighbours, but turned inside out. Along a far (north) bank each tile is a block, a tile wide with a dark
// gap either side: the bank's lip over its top, a cap of stone with moss along its top and its corners rounded, a face of
// earth under it, darker to its right and its foot; then a wavy pale line where it meets the water, and its reflection,
// dark, for a few rows. Along a west or east bank a side of stone blocks, a gap between each; at the near (south) bank,
// the bank's lip over the water's foot, a dark line above it. The rest is the water's body, one flat tone with ripples.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // Rows of a tile from the top along a far bank: the lip, the cap of stone, the face of earth, the water's line.
    const int CapTop = 1, CapEnd = 7, FaceEnd = 11, WaveRow = 11, ReflectionEnd = 15;

    // A water tile sunk into the ground, every pixel of it.
    static void SunkenTile(in Around a, int tx, int ty, GroundLook look, SunkenLook sunk, ushort material,
        Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        bool north = !IsWater(a, tx, ty - 1), south = !IsWater(a, tx, ty + 1), west = !IsWater(a, tx - 1, ty), east = !IsWater(a, tx + 1, ty);
        // A bank of open ground has a face; a wall north of the water shows its own face on its own tile, and here only
        // its reflection.
        bool face = north && a.Wall(tx, ty - 1) == Tiles.None && a.Ground(tx, ty - 1) != Tiles.None;
        uint body = Pack(look.Tones[1]), line = Pack(look.Edge), reflection = Pack(sunk.Reflection), foam = Pack(sunk.Foam);
        for (int ly = 0; ly < TS; ly++)
        {
            for (int lx = 0; lx < TS; lx++)
            {
                int wx = tx * TS + lx, wy = ty * TS + ly, at = ly * stride + lx;
                uint colour = body;
                bool water = true;
                if (face && ly < WaveRow)
                {
                    water = false;
                    colour = Block(a, tx, ty, sunk, lx, ly, wx, wy);
                }
                else if (face && ly <= WaveRow + 1)
                {
                    // The line where the face meets the water: a wave three pixels up and three down, pale on its crests.
                    int phase = (wx + 1) % 6;
                    bool crest = ly == WaveRow ? phase < 3 : phase >= 3;
                    colour = crest ? foam : reflection;
                }
                else if (north && ly < (face ? ReflectionEnd : 3))
                    // The bank's dark lying in the water: a block's ghost, lighter in the gaps between blocks.
                    colour = face && (lx == 0 || lx == TS - 1) && ly > WaveRow + 2 ? body : reflection;
                if (water && west && lx < 2 && !(face && ly < WaveRow + 2)) colour = Side(sunk, ly, wy, lx == 0 ? 2 : 1);
                else if (water && east && lx > TS - 3 && !(face && ly < WaveRow + 2)) colour = Side(sunk, ly, wy, lx == TS - 1 ? 3 : 2);
                else if (water && ((west && lx == 2) || (east && lx == TS - 3)) && !(face && ly < WaveRow + 2)) colour = line;
                if (south && ly >= TS - 2 && !(face && ly < WaveRow + 2))
                {
                    // The near bank's lip over the water's foot, its blades reaching a pixel further here and there.
                    if (ly == TS - 1 || Hash.Below(wx, ty, 0x5E3, 2) == 0) { colour = BankAt(a, tx, ty + 1, wx, wy); water = false; }
                    else colour = line;
                }
                else if (south && ly == TS - 3 && water) colour = line;
                pixels[at] = colour;
                what[ly * whatStride + lx] = water && colour == body ? material : (ushort)(material | Shaded);
            }
        }
    }

    // A pixel of the block along a far bank, above the water's line.
    static uint Block(in Around a, int tx, int ty, SunkenLook sunk, int lx, int ly, int wx, int wy)
    {
        // The bank's lip over its top: the bank's own ground, its blades reaching a pixel down here and there.
        if (ly < CapTop || (ly == CapTop && Hash.Below(wx, ty, 0x5E1, 3) == 0)) return BankAt(a, tx, ty - 1, wx, wy);
        // The dark gap between two blocks, at the tile's sides.
        bool edgeCol = lx == 0 || lx == TS - 1;
        if (edgeCol) return Pack(sunk.Stone[0]);
        // Corners rounded: the cap's top corners and the face's foot corners are the gap's.
        bool inner = lx == 1 || lx == TS - 2;
        if (inner && (ly == CapTop || ly == FaceEnd - 1)) return Pack(sunk.Stone[0]);
        if (ly < CapEnd)
        {
            // The cap: moss along its top, the stone lit to its upper left and shaded at its foot.
            if (ly == CapTop) return Pack(Hash.Below(wx, wy, 0x5E5, 4) == 0 ? sunk.Moss[1] : sunk.Moss[0]);
            if (ly == CapTop + 1) return Pack(Hash.Below(wx, wy, 0x5E6, 2) == 0 ? sunk.Moss[0] : sunk.Stone[3]);
            if (ly == CapEnd - 1) return Pack(sunk.Stone[1]);
            // The stone's body, lit to its upper left, a crack or two of shade.
            if (Hash.Below(wx, wy, 0x5E8, 9) == 0) return Pack(sunk.Stone[1]);
            return Pack(lx > TS - 5 || ly == CapEnd - 2 ? sunk.Stone[2] : sunk.Stone[3]);
        }
        // The face of earth: its body, darker towards its right and at its foot, a streak or two of shade down it.
        if (ly == FaceEnd - 1 || lx > TS - 4) return Pack(sunk.Earth[0]);
        if (Hash.Below(wx, ty, 0x5E7, 7) == 0) return Pack(sunk.Earth[0]);
        return Pack(ly == CapEnd ? sunk.Earth[1] : sunk.Earth[2]);
    }

    // A pixel of the side of stone along a west or east bank: blocks half a tile high with a dark gap between.
    static uint Side(SunkenLook sunk, int ly, int wy, int tone) => (wy & 7) == 7 ? Pack(sunk.Stone[0]) : Pack(sunk.Stone[tone]);

    // The bank's own ground at a pixel, as it is anywhere: its tile, or its body.
    static uint BankAt(in Around a, int tx, int ty, int wx, int wy)
    {
        ushort ground = a.Ground(tx, ty);
        if (ground == Tiles.None || a.Wall(tx, ty) != Tiles.None) return Pack(Palette.Void);
        GroundLook look = TerrainLooks.Ground(ground);
        return GroundColour(look, TerrainLooks.Texture(ground), wx, wy);
    }
}
