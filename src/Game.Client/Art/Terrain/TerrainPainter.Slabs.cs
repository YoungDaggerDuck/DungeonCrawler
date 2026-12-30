// The temple's floor (milestone 19, decision 0120): slabs laid tile by tile over the ground GroundTile has painted, wherever that ground is their own, so
// that the grass laps over them by the rule it laps over everything by (TerrainPainter.Autotile.cs). TerrainPainter.cs is the hub.
//
// A slab is a tile across, or two by one, one by two or two by two: which, by the place of its two tiles by two, where all it would cover is whole floor. A tile
// that is broken or ruined shows what is under it in its gaps: earth, or grass where grass is beside it. The signs of the lock, the star, the channels light runs in
// and the basin are pictures over so many tiles, each tile showing the part its state says (TileKind.Across). They are drawn by tools/mockups/sanctuary.py
// and written out into SlabDesigns.g.cs.
//
// The walls' shade on it is broader and softer than on a cave's floor: the shadow a wall casts by the rule of every shadow (ObjectArt.Cast), and the dark where floor
// and wall meet.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>True for a ground that is laid of the temple's slabs.</summary>
    public static bool IsSlab(ushort ground) => ground is >= Tiles.TempleFloor and <= Tiles.OldPavingBroken or Tiles.VigilRing or Tiles.DrownedFloor or Tiles.DrownedWater or Tiles.HallPaving or Tiles.HallPavingBroken || Tiles.IsHouseFloor(ground);

    static readonly uint[] slabTones = [.. Palette.Slab.Select(Pack)];
    static readonly PixelCanvas basin = SlabDesigns.Basin.Colour();

    // How much plum a wall lays over each pixel of a slab beside it, in 256ths: by which of the tiles north (1), west (2), north-west (4) and east (8) hold one.
    static readonly byte[][] slabShade = [.. Enumerable.Range(0, 16).Select(ShadeBy)];

    static byte[] ShadeBy(int walls)
    {
        var shade = new byte[TS * TS];
        bool n = (walls & 1) != 0, w = (walls & 2) != 0, nw = (walls & 4) != 0, e = (walls & 8) != 0;
        ReadOnlySpan<double> near = [0.30, 0.22, 0.15, 0.10, 0.06];
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
            {
                bool cast = false;
                for (int z = 1; z <= TS && !cast; z++)
                {
                    int fx = x - (int)Math.Round(z * ObjectArt.CastAcross), fy = y - (int)Math.Round(z * ObjectArt.CastDown);
                    cast = fx < 0 && fy < 0 ? nw : fx < 0 ? w : fy < 0 && n;
                }
                double close = 0;
                if (n && y < near.Length) close = near[y];
                if (w && x < near.Length) close = Math.Max(close, near[x]);
                if (e && TS - 1 - x < 3) close = Math.Max(close, near[TS - 1 - x] * 0.7);
                shade[y * TS + x] = (byte)Math.Round(256 * (1 - (cast ? 0.58 : 1) * (1 - close)));
            }
        return shade;
    }

    static void Slabs(World world, in Around a, ReadOnlySpan<ushort> what, int whatStride, Span<uint> pixels, int stride, int tx0, int ty0, int tx1, int ty1)
    {
        for (int ty = ty0; ty <= ty1; ty++)
        {
            for (int tx = tx0; tx <= tx1; tx++)
            {
                ushort ground = a.Ground(tx, ty);
                if (!IsSlab(ground) || a.IsWall(tx, ty)) continue;
                // What is cut into the floor of the place of five fires, over the slabs it is cut into (VigilFloor.g.cs, decision 0226).
                bool cut = ground == Tiles.VigilRing, laid = ground is Tiles.DrownedFloor or Tiles.DrownedWater;
                int which = laid ? world.GetState(TileLayer.Ground, tx, ty) : 0, laidX = which % DrownedFloor.Across * TS, laidY = which / DrownedFloor.Across % DrownedFloor.Down * TS;
                int part = cut ? world.GetState(TileLayer.Ground, tx, ty) : 0, cutX = part % VigilFloor.Across * TS, cutY = part / VigilFloor.Across % VigilFloor.Down * TS;
                (string[]? rows, int ox, int oy) = SlabAt(a, tx, ty, ground, world.GetState(TileLayer.Ground, tx, ty));
                byte[] shade = slabShade[(a.IsWall(tx, ty - 1) ? 1 : 0) | (a.IsWall(tx - 1, ty) ? 2 : 0) | (a.IsWall(tx - 1, ty - 1) ? 4 : 0) | (a.IsWall(tx + 1, ty) ? 8 : 0)];
                // What is under a slab: the grass, if any is beside it; the cave's mould under the old paving; else earth.
                ushort under = ground is Tiles.OldPaving or Tiles.OldPavingBroken or Tiles.VigilRing or Tiles.HallPaving or Tiles.HallPavingBroken || Tiles.IsHouseFloor(ground) ? Tiles.Loam : GrassBeside(a, tx, ty) ? Tiles.SkyGrass : Tiles.SkyEarth;
                GroundLook underLook = TerrainLooks.Ground(under);
                ushort texture = TerrainLooks.Texture(under);
                for (int y = 0; y < TS; y++)
                {
                    int at = ((ty - ty0) * TS + y) * stride + (tx - tx0) * TS, of = ((ty - ty0) * TS + y) * whatStride + (tx - tx0) * TS;
                    for (int x = 0; x < TS; x++)
                    {
                        ushort is_ = what[of + x];
                        if ((is_ & ~Shaded) != ground) continue; // the grass that laps over it
                        // In the shade of the blades that hang over it.
                        int dark = Math.Max(shade[y * TS + x], (is_ & Shaded) != 0 ? 90 : 0);
                        uint colour = rows == null ? basin.GetPacked(ox + x, oy + y) : SlabTone(rows[oy + y][ox + x], underLook, texture, tx * TS + x, ty * TS + y);
                        if (cut && VigilFloor.Rows[cutY + y][cutX + x] is not '0' and var how) colour = how switch { '1' => slabTones[1], '2' => slabTones[6], _ => slabTones[0] };
                        if (laid) colour = DrownedTone(laidX + x, laidY + y);
                        pixels[at + x] = dark == 0 ? colour : Shaded_(colour, dark);
                    }
                }
            }
        }
    }

    static readonly uint[] drownedTones = [.. DrownedFloor.Tones.Select(static t => Pack(t))];

    /// <summary>The colour of a pixel of the floor of the drowned room, from its corner (DrownedFloor.g.cs, decision 0228).</summary>
    public static uint DrownedTone(int x, int y) => drownedTones[DrownedFloor.Letters.IndexOf(DrownedFloor.Rows[y][x], StringComparison.Ordinal)];

    // The colour a letter of a slab's design stands for (SlabDesigns.g.cs).
    static uint SlabTone(char letter, GroundLook under, ushort texture, int wx, int wy) => letter switch
    {
        <= '9' and >= '0' => slabTones[letter - '0'],
        '*' => slabTones[1],
        'w' => Pack(Palette.TempleLight[0]),
        _ => Dimmed(GroundColour(under, texture, wx, wy), letter switch { 'e' => 220, 's' => 172, _ => 123 }),
    };

    // A colour so many 256ths as bright.
    static uint Dimmed(uint c, int by) => (c & 0xFF000000) | (((c & 0xFF) * (uint)by >> 8) & 0xFF) | (((c >> 8 & 0xFF) * (uint)by >> 8 & 0xFF) << 8) | (((c >> 16 & 0xFF) * (uint)by >> 8 & 0xFF) << 16);

    // A colour so many 256ths of the way to plum.
    static uint Shaded_(uint c, int by)
    {
        uint p = ObjectArt.ShadePlum.Packed, a = (uint)(256 - by), b = (uint)by;
        return 0xFF000000 | ((c & 0xFF) * a + (p & 0xFF) * b) >> 8 | ((c >> 8 & 0xFF) * a + (p >> 8 & 0xFF) * b) >> 8 << 8 | ((c >> 16 & 0xFF) * a + (p >> 16 & 0xFF) * b) >> 8 << 16;
    }

    static bool GrassBeside(in Around a, int tx, int ty) => Grassy(a, tx, ty - 1) || Grassy(a, tx - 1, ty) || Grassy(a, tx + 1, ty) || Grassy(a, tx, ty + 1);

    static bool Grassy(in Around a, int tx, int ty) => !a.IsWall(tx, ty) && Tiles.Of(a.Ground(tx, ty)).Family == "grass";

    // Which picture a tile of the floor shows, and where in it the tile begins; no rows for the basin, which is a picture of colours.
    static (string[]? Rows, int X, int Y) SlabAt(in Around a, int tx, int ty, ushort ground, byte state)
    {
        string[] One(string[][] of, int salt) => of[Hash.Below(tx, ty, salt, of.Length)];
        switch (ground)
        {
            case Tiles.TempleSign: return (SlabDesigns.Signs[state & 3], 0, 0);
            case Tiles.TempleStar: return (SlabDesigns.Star[0], state % 7 * TS, state / 7 % 7 * TS);
            case Tiles.TempleBasin: return (null, state % 3 * TS, state / 3 % 3 * TS);
            case Tiles.TempleChannelAcross or Tiles.HouseChannelAcross: return (SlabDesigns.Channels[0], 0, 0);
            case Tiles.TempleChannelDown or Tiles.HouseChannelDown: return (SlabDesigns.Channels[1], 0, 0);
            case Tiles.TempleSillDown: return (SlabDesigns.Sills[0], 0, 0);
            case Tiles.TempleSillAcross: return (SlabDesigns.Sills[1], 0, 0);
            case Tiles.TempleFloorBroken: return (One(SlabDesigns.Broken, 0x51A1), 0, 0);
            case Tiles.TempleFloorRuined: return (One(SlabDesigns.Ruined, 0x51A2), 0, 0);
            case Tiles.OldPavingBroken or Tiles.HallPavingBroken: return ((Hash.Bits(tx, ty, 0x51A3) & 1) == 0 ? One(SlabDesigns.Broken, 0x51A1) : One(SlabDesigns.Ruined, 0x51A2), 0, 0);
        }
        // Whole floor: by its two tiles by two, one great slab, or two broad ones, or two long ones, or one to a tile.
        int cx = tx & ~1, cy = ty & ~1, n = Hash.Below(cx, cy, 0x51A4, 100);
        bool here = true, beside = a.Ground(tx ^ 1, ty) == ground, across = a.Ground(tx, ty ^ 1) == ground, corner = a.Ground(tx ^ 1, ty ^ 1) == ground;
        if (n < 14 && here && beside && across && corner) return (SlabDesigns.Great[Hash.Below(cx, cy, 0x51A5, SlabDesigns.Great.Length)], (tx & 1) * TS, (ty & 1) * TS);
        if (n is >= 14 and < 38 && beside) return (SlabDesigns.Wide[Hash.Below(cx, ty, 0x51A6, SlabDesigns.Wide.Length)], (tx & 1) * TS, 0);
        if (n is >= 38 and < 58 && across) return (SlabDesigns.Long[Hash.Below(tx, cy, 0x51A7, SlabDesigns.Long.Length)], 0, (ty & 1) * TS);
        int kind = Hash.Below(tx, ty, 0x51A8, 100);
        return (kind < 6 ? One(SlabDesigns.Small, 0x51A9) : kind < 20 ? One(SlabDesigns.Cracked, 0x51AA) : One(SlabDesigns.Whole, 0x51AB), 0, 0);
    }

    /// <summary>
    /// What can shine in a tile of the temple's floor (decision 0120): a sign of the lock, in the light's own tones, or the light in a channel, white for the
    /// renderer to tint as it runs. Nothing for any other ground.
    /// </summary>
    public static PixelCanvas? SlabLight(ushort ground, byte state)
    {
        string[]? rows = ground switch
        {
            Tiles.TempleSign => SlabDesigns.Signs[state & 3],
            Tiles.TempleChannelAcross or Tiles.HouseChannelAcross => SlabDesigns.Channels[0],
            Tiles.TempleChannelDown or Tiles.HouseChannelDown => SlabDesigns.Channels[1],
            _ => null,
        };
        if (rows == null) return null;
        var canvas = new PixelCanvas(TS, TS);
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
                if (rows[y][x] is '*' or 'w') canvas.SetPixel(x, y, Rgba.White);
        return canvas;
    }
}
