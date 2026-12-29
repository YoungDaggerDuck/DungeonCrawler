// Items: what is carried, and what lies on the ground as a drop. Each is a small picture with hard edges and
// no outline, ending in a darker shade of its own colour (docs/art/style.md). A thing that is also an object
// in the world (a torch, a fence) is shown by that object's own picture, so the two cannot drift apart. The tools are the
// owner's own drawings (ToolArt.cs).
//
// What is gathered and worn is drawn on a square of sixteen in three or four flat tones laid in large clusters, with one thing
// to look at (decision 0115; the owner: "you are adding too much detail/pixels that can read as noise"). Those pictures are
// made in tools/mockups/look_items.py and written into ItemArt.g.cs by export_items.py.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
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

    // What the shore gives (decision 0168; ItemArt.Shore.g.cs), or null for what it does not.
    static PixelCanvas? Shore(ushort item)
    {
        Func<PixelCanvas>[] all = [SeaLetter, FloatGreen, FloatAmber, FloatBlue, OldIron, Driftwood, Pearl, MoonPearl, CaptainsHat, Cutlass, Harpoon, CaptainsCompass, JellyJar, GullWhistle, CrabClaw, SeaChart, ShellHorn, PearlString, MoonPendant, LampGreen, LampAmber, LampBlue, static () => BuiltIcons.Floor(Tiles.DriftFloor), CopperOre, TinOre, SilverOre, ShipBiscuit, PiratesGun, Bullets, SeaChest, CaptainsChest];
        return item >= Items.SeaLetter && item - Items.SeaLetter < all.Length ? all[item - Items.SeaLetter]() : null;
    }

    /// <summary>The picture of an item by its kind.</summary>
    public static PixelCanvas Paint(ushort item) => ToolArt.Paint(item) ?? FishArt.Item(item, false) ?? FlowerArt.Item(item, false) ?? item switch
    {
        Items.Earth => Earth(),
        Items.Stone => Stone(),
        Items.Torch => TorchDrawings.Held.Colour(),
        Items.Fence => ObjectArt.FenceIcon(Tiles.Fence),
        Items.PicketFence => ObjectArt.FenceIcon(Tiles.PicketFence),
        Items.WattleFence => ObjectArt.FenceIcon(Tiles.WattleFence),
        Items.Moss => Moss(),
        Items.MossHood => MossHood(),
        Items.MossTunic => MossTunic(),
        Items.MossLeggings => MossLeggings(),
        Items.PebbleCharm => PebbleCharm(),
        Items.Wood => Wood(),
        Items.Workbench => Workbench(),
        Items.Bloom => Bloom(),
        Items.Blossom => Blossom(),
        Items.Mushroom => Mushroom(),
        Items.PalmWood => PalmWood(),
        Items.CherryWood => CherryWood(),
        Items.PineWood => PineWood(),
        Items.Gel => Gel(),
        Items.Ember => Ember(),
        Items.OakFloor => BuiltIcons.Floor(Tiles.OakFloor),
        Items.PalmFloor => BuiltIcons.Floor(Tiles.PalmFloor),
        Items.CherryFloor => BuiltIcons.Floor(Tiles.CherryFloor),
        Items.PineFloor => BuiltIcons.Floor(Tiles.PineFloor),
        Items.OakDoor => ObjectArt.DoorIcon(Tiles.OakDoor),
        Items.PalmDoor => ObjectArt.DoorIcon(Tiles.PalmDoor),
        Items.CherryDoor => ObjectArt.DoorIcon(Tiles.CherryDoor),
        Items.PineDoor => ObjectArt.DoorIcon(Tiles.PineDoor),
        Items.CastleDoor => ObjectArt.DoorIcon(Tiles.CastleDoor),
        Items.CastleWall => BuiltIcons.Wall(Tiles.CastleWall),
        Items.TimberWall => BuiltIcons.Wall(Tiles.TimberWall),
        Items.TempleWall => BuiltIcons.Wall(Tiles.TempleWall),
        Items.GlowcapCrown => GlowcapCrown(),
        Items.StoneMask => StoneMask(),
        Items.TeaLeaves => TeaLeaves(),
        Items.TeaFlask => TeaFlask(),
        Items.Coin => Coin(),
        Items.Lantern => Lantern(),
        Items.FryingPan => FryingPan(),
        Items.Cheese => Cheese(),
        Items.RedPepper => RedPepper(),
        Items.PlumJug => PlumJug(),
        Items.GlowRing => GlowRing(),
        Items.OldBoot => OldBoot(),
        Items.WoolBall => WoolBall(),
        Items.MusicBox => MusicBox(),
        Items.RavenCloak => RavenCloak(),
        Items.MoleDie => MoleDie(),
        Items.BlossomHat => BlossomHat(),
        Items.BlossomRobe => BlossomRobe(),
        Items.BlossomSandals => BlossomSandals(),
        Items.KoiPearl => KoiPearl(),
        Items.CherryHeart => CherryHeart(),
        // (Its numbers are counted on from the pots', so they are no constants.)
        _ when Shore(item) is { } shore => shore,
        _ when item == Items.BasaltColumn => ColumnsIcon(),
        _ when item == Items.SpringStone => SpringIcon(),
        _ when item == Items.Emberheart => HeartIcon(BorderDrawings.Warm),
        _ when item == Items.Moonheart => HeartIcon(BorderDrawings.Cold),
        _ when OfLayers(item) is { } layers => layers,
        _ when OfHollows(item) is { } hollows => hollows,
        _ when OfOres(item) is { } metal => metal,
        // What is worn of copper and of bronze (decision 0196; ItemArt.Metal.g.cs).
        _ when item == Items.LampCap => LampCap(),
        _ when item == Items.CandleHat => CandleHat(),
        _ when item == Items.MoleCap => MoleCap(),
        _ when item == Items.LampJacket => LampJacket(),
        _ when item == Items.QuiltedJacket => QuiltedJacket(),
        _ when item == Items.DiggersApron => DiggersApron(),
        _ when item == Items.CopperBoots => CopperBoots(),
        _ when item == Items.CrestedHelmet => CrestedHelmet(),
        _ when item == Items.OwlHelmet => OwlHelmet(),
        _ when item == Items.WatchHat => WatchHat(),
        _ when item == Items.Breastplate => Breastplate(),
        _ when item == Items.FeatherMail => FeatherMail(),
        _ when item == Items.WatchCoat => WatchCoat(),
        _ when item == Items.BronzeGreaves => BronzeGreaves(),
        _ => throw new ArgumentException($"There is no picture for the item '{Items.Of(item).Name}'."),
    };
}
