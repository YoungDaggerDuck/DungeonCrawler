// Items: what is carried, and what lies on the ground as a drop. Each is a small picture with hard edges and
// no outline, ending in a darker shade of its own colour (docs/art/style.md). A thing that is also an object
// in the world (a torch, a fence) is shown by that object's own picture, so the two cannot drift apart.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class ItemArt
{
    /// <summary>Something felted of moss (decision 0034): its body, its light, and its edge a darker green.</summary>
    // A thing woven of moss, in the moss's own lit greens, lighter along its top so that it reads in a dark well.
    static PixelCanvas Moss(string[] rows) =>
        Sprites.Sprite(rows, new Pal { { 'a', Palette.Leaf[2] }, { 'B', Palette.Leaf[3] }, { 'L', Palette.Leaf[4] } });

    /// <summary>A pebble charm: a stone hung on a cord of wood fibre.</summary>
    static PixelCanvas PebbleCharm() => Sprites.Sprite(
    [
        "..wW.Ww..",
        ".w.....w.",
        ".w.....w.",
        "..w...w..",
        "...wWw...",
        "...sSs...",
        "..sSLSs..",
        "..sSSSs..",
        "...sss...",
    ], new Pal { { 'w', Palette.Wood[2] }, { 'W', Palette.Wood[3] }, { 's', Palette.Stone[2] }, { 'S', Palette.Stone[3] }, { 'L', Palette.Stone[4] } });

    /// <summary>A wooden pick: a pale head on a darker handle.</summary>
    public static PixelCanvas WoodPick()
    {
        Rgba[] w = Palette.Wood;
        var pal = new Pal { { 'h', w[2] }, { 'H', w[3] }, { 'L', w[4] }, { 'G', w[5] }, { 'b', w[1] }, { 'B', w[2] } };
        return Sprites.Sprite(
        [
            "...hHHHHh...",
            ".hHLGGLLHHh.",
            "hHLh.bB.hLHh",
            "hh...bB...Hh",
            "....bBb...hh",
            "....bBb.....",
            "...bBb......",
            "...bBb......",
            "..bBb.......",
            "..bBb.......",
            ".bBb........",
            ".bb.........",
        ], pal);
    }

    /// <summary>A wooden sword: a pale blade, a guard and a grip.</summary>
    public static PixelCanvas WoodSword()
    {
        Rgba[] w = Palette.Wood, l = Palette.Leather;
        var pal = new Pal { { 'w', w[2] }, { 'L', w[4] }, { 'G', w[5] }, { 'h', l[2] }, { 'H', l[3] }, { 'b', l[1] }, { 'B', l[2] } };
        return Sprites.Sprite(
        [
            ".........wL.",
            "........wLGw",
            ".......wLGw.",
            "......wLGw..",
            ".....wLGw...",
            "....wLGw....",
            ".h.wLGw.....",
            ".hHLGw......",
            "..hHw.......",
            ".bBhH.......",
            "bBb.hh......",
            "bb..........",
        ], pal);
    }

    /// <summary>A wooden bow: a curved limb and its string.</summary>
    public static PixelCanvas WoodBow()
    {
        Rgba[] w = Palette.Wood;
        var pal = new Pal { { 'h', w[2] }, { 'H', w[3] }, { 'L', w[4] }, { 's', Palette.Bone[2] }, { 'b', Palette.Leather[2] } };
        return Sprites.Sprite(
        [
            "....hLs.",
            "...hH.s.",
            "..hH..s.",
            ".hH...s.",
            ".hH...s.",
            "bb....s.",
            "bb....s.",
            ".hH...s.",
            ".hH...s.",
            "..hH..s.",
            "...hH.s.",
            "....hLs.",
        ], pal);
    }

    /// <summary>
    /// An arrow in flight, for one of eight ways: 0 is east, 2 south, 4 west, 6 north, and the odd ones
    /// between. A pale head, a wooden shaft, a feather.
    /// </summary>
    public static PixelCanvas Arrow(int octant)
    {
        (int dx, int dy) = (octant & 7) switch
        {
            0 => (1, 0), 1 => (1, 1), 2 => (0, 1), 3 => (-1, 1), 4 => (-1, 0), 5 => (-1, -1), 6 => (0, -1), _ => (1, -1),
        };
        var picture = new PixelCanvas(9, 9);
        for (int i = -4; i <= 4; i++)
        {
            Rgba colour = i >= 3 ? Palette.Metal[4] : i <= -3 ? Palette.Bone[2] : Palette.Wood[3];
            // A slanted arrow is as long to the eye as a level one: its ends are a step shorter.
            if (dx != 0 && dy != 0 && Math.Abs(i) == 4) continue;
            picture.SetPixel(4 + dx * i, 4 + dy * i, colour);
        }
        return picture;
    }

    /// <summary>A lump of a material, in four tones from its edge to its light.</summary>
    public static PixelCanvas Lump(Rgba edge, Rgba shade, Rgba body, Rgba light)
    {
        var pal = new Pal { { 's', edge }, { 'm', shade }, { 'M', body }, { 'L', light } };
        return Sprites.Sprite(
        [
            "...sMMs...",
            "..sMLLMs..",
            ".sMLLLMMs.",
            "sMMLLMMMms",
            "sMMMMMMmms",
            "smMMMMmmms",
            ".smmmmmms.",
            "..ssssss..",
        ], pal);
    }

    /// <summary>Two split logs, their cut ends towards the light.</summary>
    public static PixelCanvas Wood() => Logs(Palette.Wood[1], Palette.Wood[2], Palette.Wood[3], Palette.Wood[4], Palette.Wood[5]);

    // Two logs, of any tree's wood: the bark's three tones, then the cut end's ring and its heart.
    static PixelCanvas Logs(Rgba dark, Rgba bark, Rgba lit, Rgba ring, Rgba heart)
    {
        var pal = new Pal { { 'd', dark }, { 'm', bark }, { 'l', lit }, { 'h', ring }, { 'L', heart } };
        return Sprites.Sprite(
        [
            "..dmmmmmmlhl",
            ".dmlllllmhLh",
            ".dmmmmmmmlhl",
            "..dddddddll.",
            "dmmmmmmmlhl.",
            "dmlllllmhLh.",
            "dmmmmmmmlhl.",
            ".ddddddd.l..",
        ], pal);
    }

    /// <summary>A mushroom picked (decision 0086): a tan cap lit from the upper left over a pale stem.</summary>
    public static PixelCanvas Mushroom()
    {
        Rgba[] m = Palette.Mushroom;
        var pal = new Pal { { 'd', m[0] }, { 'm', m[1] }, { 'M', m[2] }, { 'L', m[3] }, { 's', m[4] }, { 'S', Palette.Bone[3] } };
        return Sprites.Sprite(
        [
            "...MLLm...",
            ".MLLLMMm..",
            "MLLMMMMmd.",
            "MMMMMmmmd.",
            ".ddddddd..",
            "...Ssm....",
            "...Ssm....",
            "...Sss....",
            "..SSssm...",
            "...ssm....",
        ], pal);
    }

    /// <summary>A bloom picked (decision 0076): a violet flower head with a gold heart, on a short green stem with a leaf.</summary>
    public static PixelCanvas Bloom()
    {
        Rgba[] v = Palette.Bloom, l = Palette.Leaf, f = Palette.Flame;
        var pal = new Pal { { 'v', v[1] }, { 'V', v[2] }, { 'p', v[3] }, { 'P', v[4] }, { 'y', f[3] }, { 'Y', f[4] }, { 'g', l[1] }, { 'G', l[2] }, { 'L', l[3] } };
        return Sprites.Sprite(
        [
            "...pP.....",
            ".pPPpVp...",
            "pPpYyVVv..",
            ".pVyyVv...",
            "..VvVv....",
            "....G.....",
            "..LgG.....",
            ".LGgG.....",
            ".....G....",
            ".....g....",
        ], pal);
    }

    /// <summary>Blossoms gathered (decision 0076): a small heap of pink petals, the lightest on top, the light from the upper left.</summary>
    public static PixelCanvas Blossom()
    {
        Rgba[] b = Palette.Blossom;
        var pal = new Pal { { 'd', b[1] }, { 'm', b[2] }, { 'r', b[3] }, { 'p', b[4] }, { 'P', b[5] } };
        return Sprites.Sprite(
        [
            "...pP.....",
            "..pPPr.pP.",
            ".rpPpr.Ppr",
            "..rrm.prrm",
            ".pP.rmmrm.",
            "pPPpr.mm..",
            "rpprrm.pP.",
            ".mrmmd.rm.",
            "..dd......",
        ], pal);
    }

    /// <summary>A stone pick: a grey head of stone on a wooden handle, the wooden pick's shape.</summary>
    public static PixelCanvas StonePick()
    {
        Rgba[] s = Palette.Stone, w = Palette.Wood;
        var pal = new Pal { { 'h', s[2] }, { 'H', s[3] }, { 'L', s[4] }, { 'G', s[5] }, { 'b', w[1] }, { 'B', w[2] } };
        return Sprites.Sprite(
        [
            "...hHHHHh...",
            ".hHLGGLLHHh.",
            "hHLh.bB.hLHh",
            "hh...bB...Hh",
            "....bBb...hh",
            "....bBb.....",
            "...bBb......",
            "...bBb......",
            "..bBb.......",
            "..bBb.......",
            ".bBb........",
            ".bb.........",
        ], pal);
    }

    /// <summary>A stone sword: a grey blade, a leather guard and grip, the wooden sword's shape.</summary>
    public static PixelCanvas StoneSword()
    {
        Rgba[] s = Palette.Stone, l = Palette.Leather;
        var pal = new Pal { { 'w', s[2] }, { 'L', s[4] }, { 'G', s[5] }, { 'h', l[2] }, { 'H', l[3] }, { 'b', l[1] }, { 'B', l[2] } };
        return Sprites.Sprite(
        [
            ".........wL.",
            "........wLGw",
            ".......wLGw.",
            "......wLGw..",
            ".....wLGw...",
            "....wLGw....",
            ".h.wLGw.....",
            ".hHLGw......",
            "..hHw.......",
            ".bBhH.......",
            "bBb.hh......",
            "bb..........",
        ], pal);
    }

    /// <summary>The picture of an item by its kind.</summary>
    public static PixelCanvas Paint(ushort item) => item switch
    {
        Items.WoodPick => WoodPick(),
        Items.Earth => Lump(Palette.Ochre[2], Palette.Ochre[3], Palette.Ochre[4], Palette.Ochre[5]),
        Items.Stone => Lump(Rgba.Hex("#3a3552"), Palette.Stone[2], Palette.Stone[3], Palette.Stone[4]),
        Items.Torch => ObjectArt.Torch(0).Colour,
        Items.Fence => ObjectArt.FenceIcon(Tiles.Fence),
        Items.PicketFence => ObjectArt.FenceIcon(Tiles.PicketFence),
        Items.WattleFence => ObjectArt.FenceIcon(Tiles.WattleFence),
        Items.WoodSword => WoodSword(),
        Items.WoodBow => WoodBow(),
        Items.Moss => Lump(Palette.Leaf[1], Palette.Leaf[2], Palette.Leaf[3], Palette.Leaf[4]),
        Items.MossHood => Moss(["....aBBBa...", "..aBLLBBBa..", ".aBLBBBBBBa.", ".aBB....BBa.", ".aB......Ba.", ".aB......Ba.", ".aa......aa.", "..a......a.."]),
        Items.MossTunic => Moss(["..aBa..aBa..", ".aBBBaaBBBa.", "aBBLBBBBBBBa", "aBLB.BBB.BBa", "aa..aBBBa.aa", "....aBLBa...", "....aBBBa...", "....aBBBa...", "....aaaaa..."]),
        Items.MossLeggings => Moss(["aBBBBBBBBa", "aBLLBBBBBa", "aBLBaaBBBa", "aBLBa.aBBa", "aBBBa.aBBa", "aBBBa.aBBa", "aBBBa.aBBa", "aaaaa.aaaa"]),
        Items.PebbleCharm => PebbleCharm(),
        Items.Wood => Wood(),
        Items.StonePick => StonePick(),
        Items.StoneSword => StoneSword(),
        Items.Workbench => ObjectArt.Workbench().Colour,
        Items.Bloom => Bloom(),
        Items.Blossom => Blossom(),
        Items.Mushroom => Mushroom(),
        Items.PalmWood => Logs(Palette.Bark[1], Palette.Bark[3], Palette.Bark[4], Palette.Honey[5], Palette.Honey[6]),
        Items.CherryWood => Logs(Palette.Cherry[1], Palette.Cherry[2], Palette.Cherry[4], Palette.Cherry[5], Palette.Cherry[6]),
        Items.PineWood => Logs(Palette.Walnut[1], Palette.Walnut[2], Palette.Walnut[3], Palette.Walnut[5], Palette.Walnut[6]),
        Items.OakFloor => BuiltIcons.Floor(Tiles.OakFloor),
        Items.PalmFloor => BuiltIcons.Floor(Tiles.PalmFloor),
        Items.CherryFloor => BuiltIcons.Floor(Tiles.CherryFloor),
        Items.PineFloor => BuiltIcons.Floor(Tiles.PineFloor),
        Items.CastleWall => BuiltIcons.Wall(Tiles.CastleWall),
        Items.TimberWall => BuiltIcons.Wall(Tiles.TimberWall),
        _ => throw new ArgumentException($"There is no picture for the item '{Items.Of(item).Name}'."),
    };
}
