// The Blushgrove's ground (decision 0137, tools/mockups/blushgrove.py): what lies on it is a picture to a tile, written out by tools/mockups/export_grove.py (GrovePatches.g.cs) and chosen by the tile's state. The stones one steps on, with the grass
// lapping over their near side; the banks of the brook, the pond and the spring, their moss, their cut stones and their pebbles; the floors of the house, with the shade of all that stands in it; the mats under the old cherry; the bridge; and the
// walls of the house, a block to a tile as every wall is. The hub is TerrainPainter.Ground.cs.
//
// A letter of a picture is a colour, or: '.' nothing of it, so the grass or the water shows; '%' shade on whatever lies there; '~' water, in a tile of land; ',' land, in a tile of water. So which pixel is water is told by the same picture that draws
// its bank, and Rendering/Water/OpenWater.cs asks it here.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // One list of pictures and the colours its letters stand for.
    sealed class Patchwork(string[] tiles, string tones)
    {
        readonly uint[] colours = Read(tones);

        static uint[] Read(string tones)
        {
            var read = new uint[128];
            foreach (string tone in tones.Split(' ')) read[tone[0]] = Pack(Rgba.Hex("#" + tone[1..]));
            return read;
        }

        public string this[int index] => index < tiles.Length ? tiles[index] : tiles[0];

        public uint Colour(char letter) => colours[letter];
    }

    static readonly Patchwork paths = new(GrovePatches.Path, GrovePatches.PathTones), banks = new(GrovePatches.Bank, GrovePatches.BankTones), shores = new(GrovePatches.Shore, GrovePatches.ShoreTones), rooms = new(GrovePatches.Room, GrovePatches.RoomTones),
        mats = new(GrovePatches.Mats, GrovePatches.MatsTones), bridges = new(GrovePatches.Bridge, GrovePatches.BridgeTones), stones = new(GrovePatches.Step, GrovePatches.StepTones), houseWalls = new(GrovePatches.Walls, GrovePatches.WallsTones),
        yards = new(TavernPatches.Path, TavernPatches.PathTones), halls = new(TavernPatches.Room, TavernPatches.RoomTones), tavernWalls = new(TavernPatches.Walls, TavernPatches.WallsTones);

    // The first kind of path has as many pictures as a state can tell apart; the second goes on from there.
    const int PathsOfAKind = 255;

    // What lies on a tile, and which of its list; nothing on most.
    static (Patchwork Work, int Index)? PatchAt(World world, int tx, int ty)
    {
        ushort floor = world.GetTile(TileLayer.Floor, tx, ty);
        if (Tiles.IsGroveLaid(floor))
        {
            int laid = world.GetState(TileLayer.Floor, tx, ty);
            return floor switch
            {
                Tiles.GrovePath1 => (paths, laid),
                Tiles.GrovePath2 => (paths, PathsOfAKind + laid),
                Tiles.GroveBank => (banks, laid),
                Tiles.GroveBoards => (rooms, laid),
                _ => (mats, laid),
            };
        }
        // The tavern's (decision 0140, TavernPatches.g.cs): the stones of its court, and the floors of its house, which are more than a state tells apart: the ground's says which sheet.
        if (Tiles.IsTavernLaid(floor))
        {
            int laid = world.GetState(TileLayer.Floor, tx, ty);
            return floor switch
            {
                Tiles.TavernPath1 => (yards, laid),
                Tiles.TavernPath2 => (yards, PathsOfAKind + laid),
                _ => (halls, PathsOfAKind * world.GetState(TileLayer.Ground, tx, ty) + laid),
            };
        }
        ushort ground = world.GetTile(TileLayer.Ground, tx, ty);
        if (ground is not (Tiles.GroveWater or Tiles.GroveSpring or Tiles.GroveBridge or Tiles.GroveStep)) return null;
        int state = world.GetState(TileLayer.Ground, tx, ty);
        return ground switch
        {
            Tiles.GroveBridge => (bridges, state),
            Tiles.GroveStep => (stones, state),
            _ => state == 0 ? null : (shores, state - 1),
        };
    }

    // The colour of ground in the shade of what lies on it.
    static uint InShade(uint p) => (p & 0xFF000000) | (((p >> 16 & 255) * 184 >> 8) << 16) | (((p >> 8 & 255) * 169 >> 8) << 8) | ((p & 255) * 159 >> 8);

    static void Patches(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1)
    {
        for (int ty = ty0; ty <= ty1; ty++)
            for (int tx = tx0; tx <= tx1; tx++)
            {
                if (world.IsWall(tx, ty) || PatchAt(world, tx, ty) is not { } patch) continue;
                Span<uint> pixels = into.Edit();
                string picture = patch.Work[patch.Index];
                for (int k = 0; k < TS * TS; k++)
                {
                    char letter = picture[k];
                    if (letter == '.') continue;
                    int at = ((ty - originTy) * TS + k / TS) * into.Width + (tx - originTx) * TS + k % TS;
                    pixels[at] = letter switch
                    {
                        '%' => InShade(pixels[at]),
                        '~' => Pack(TerrainLooks.Ground(WaterBeside(world, tx, ty)).Tones[2]),
                        ',' => TerrainLooks.Ground(Tiles.GroveGrass).Tile!.At(tx * TS + k % TS, ty * TS + k / TS),
                        _ => patch.Work.Colour(letter),
                    };
                }
            }
    }

    // Which water comes into a tile of land: the spring's if any of it lies beside the tile, or the brook's.
    static ushort WaterBeside(World world, int tx, int ty)
    {
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
                if (world.GetTile(TileLayer.Ground, tx + ox, ty + oy) == Tiles.GroveSpring) return Tiles.GroveSpring;
        return Tiles.GroveWater;
    }

    /// <summary>True for a water whose shore is drawn tile by tile (GrovePatches), and not worked out from its tiles.</summary>
    public static bool IsPatched(ushort water) => water is Tiles.GroveWater or Tiles.GroveSpring;

    /// <summary>
    /// Which pixels of a tile are such a water; what stands in it (the bridge, its rails, a stone to step on) counts as the water it is in, and is taken away after how deep it is has been worked out (StandsIn).
    /// </summary>
    public static void PatchWater(World world, ushort water, int tx, int ty, Span<bool> pixels)
    {
        pixels.Clear();
        if (world.IsWall(tx, ty)) return;
        ushort ground = world.GetTile(TileLayer.Ground, tx, ty);
        bool own = WaterUnder(ground) == water;
        if (PatchAt(world, tx, ty) is not { } patch)
        {
            if (own) pixels.Fill(true);
            return;
        }
        if (!own && (ground is Tiles.GroveWater or Tiles.GroveSpring || WaterBeside(world, tx, ty) != water)) return;
        bool stands = own && (ground != water || patch.Index >= GrovePatches.RailsFrom);
        string picture = patch.Work[patch.Index];
        for (int k = 0; k < pixels.Length; k++) pixels[k] = own ? picture[k] == '.' || (stands && picture[k] != ',') : picture[k] == '~';
    }

    /// <summary>What stands in the water at a pixel of the world: the bridge, one of its rails, a stone to step on; or 0.</summary>
    static uint StandsIn(World world, int wx, int wy)
    {
        int tx = Num.FloorDiv(wx, TS), ty = Num.FloorDiv(wy, TS);
        ushort ground = world.GetTile(TileLayer.Ground, tx, ty);
        if (ground is not (Tiles.GroveBridge or Tiles.GroveStep or Tiles.GroveWater) || PatchAt(world, tx, ty) is not { } patch || (ground == Tiles.GroveWater && patch.Index < GrovePatches.RailsFrom)) return 0;
        char letter = patch.Work[patch.Index][(wy - ty * TS) * TS + wx - tx * TS];
        return letter is '.' or ',' or '%' or '~' ? 0 : patch.Work.Colour(letter);
    }

    // One of a house's walls: eight rows of its top over its face, or its top alone.
    static void PatchWall(World world, ushort wall, int tx, int ty, Span<uint> cell, int stride)
    {
        Patchwork house = wall == Tiles.GroveWall ? houseWalls : tavernWalls;
        string picture = house[world.GetState(TileLayer.Ground, tx, ty) + (wall == Tiles.TavernWall2 ? PathsOfAKind : 0)];
        for (int k = 0; k < picture.Length; k++)
            if (picture[k] != '.') cell[k / BlockWidth * stride + k % BlockWidth] = house.Colour(picture[k]);
    }
}
