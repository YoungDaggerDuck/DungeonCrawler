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
    // What the shore gives (decision 0168; ItemArt.Shore.g.cs), or null for what it does not.
    static PixelCanvas? Shore(ushort item)
    {
        Func<PixelCanvas>[] all = [SeaLetter, FloatGreen, FloatAmber, FloatBlue, OldIron, Driftwood, Pearl, MoonPearl, CaptainsHat, Cutlass, Harpoon, CaptainsCompass, JellyJar, GullWhistle, CrabClaw, SeaChart, ShellHorn, PearlString, MoonPendant, LampGreen, LampAmber, LampBlue, static () => BuiltIcons.Floor(Tiles.DriftFloor), CopperOre, TinOre, SilverOre, ShipBiscuit, PiratesGun, Bullets, SeaChest, CaptainsChest];
        return item >= Items.SeaLetter && item - Items.SeaLetter < all.Length ? all[item - Items.SeaLetter]() : null;
    }

    /// <summary>The picture of an item by its kind.</summary>
    public static PixelCanvas Paint(ushort item) => ToolArt.Paint(item) ?? FishArt.Item(item, false) ?? FlowerArt.Item(item, false) ?? Harvest(item) ?? FarFinds(item) ?? Rare(item) ?? Arsenal(item) ?? Aid(item) ?? item switch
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
        Items.Coin => CopperCoin(),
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
        _ when item == Items.SilverCoin => SilverCoin(),
        _ when item == Items.GoldCoin => GoldCoin(),
        _ when item == Items.Arrow => Arrow(),
        // What the creatures of the wide world leave (decision 0256; ItemArt.Spoils.g.cs).
        _ when item == Items.Bone => Bone(),
        _ when item == Items.BatWing => BatWing(),
        _ when item == Items.BoneArrow => BoneArrow(),
        _ when item == Items.Rag => Rag(),
        _ when item == Items.Bandage => Bandage(),
        _ when item == Items.Linen => Linen(),
        _ when item == Items.Trident => Trident(),
        _ when item == Items.Lens => Lens(),
        _ when item == Items.GlassEye => GlassEye(),
        _ when item == Items.Needles => Needles(),
        _ when item == Items.CactusFlower => CactusFlower(),
        _ when item == Items.SnapTrap => SnapTrap(),
        _ when item == Items.Rootling => Rootling(),
        _ when item == Items.RoastRootling => RoastRootling(),
        _ when item == Items.LeafCap => LeafCap(),
        _ when item == Items.StumpersBranch => StumpersBranch(),
        _ when item == Items.SourSap => SourSap(),
        _ when item == Items.Silk => Silk(),
        _ when item == Items.SilkBall => SilkBall(),
        _ when item == Items.SilkString => SilkString(),
        _ when item == Items.FineSilk => FineSilk(),
        _ when item == Items.WeaversGloves => WeaversGloves(),
        _ when item == Items.AirBubble => AirBubble(),
        _ when item == Items.Antler => Antler(),
        _ when item == Items.LuckyFoot => LuckyFoot(),
        _ when item == Items.RainBottle => RainBottle(),
        _ when NetArt.Held(item) is { } net => net,
        _ when OfOres(item) is { } metal => metal, // (before the shore's, which had copper and tin first)
        _ when OfJewels(item) is { } jewel => jewel,
        _ when OfTheLands(item) is { } found => found,
        _ when item >= Items.OakChest && item < Items.OakChest + HomeChests.All.Length => HomeDrawings.ChestsHeld[item - Items.OakChest].Colour(),
        _ when item >= Items.MossBed && item < Items.MossBed + Beds.All.Length => HomeDrawings.BedsHeld[item - Items.MossBed].Colour(),
        _ when Shore(item) is { } shore => shore,
        _ when item == Items.BasaltColumn => ColumnsIcon(),
        _ when item == Items.SpringStone => SpringIcon(),
        _ when item == Items.Emberheart => HeartIcon(BorderDrawings.Warm),
        _ when item == Items.Moonheart => HeartIcon(BorderDrawings.Cold),
        _ when OfLayers(item) is { } layers => layers,
        _ when OfHollows(item) is { } hollows => hollows,
        // Armour of plain metal (decision 0196; ItemArt.Metal.g.cs).
        _ when item == Items.CopperHelmet => CopperHelmet(),
        _ when item == Items.CopperBreastplate => CopperBreastplate(),
        _ when item == Items.CopperLeggings => CopperLeggings(),
        _ when item == Items.BronzeHelmet => BronzeHelmet(),
        _ when item == Items.BronzeBreastplate => BronzeBreastplate(),
        _ when item == Items.BronzeLeggings => BronzeLeggings(),
        _ when item == Items.IronHelmet => IronHelmet(),
        _ when item == Items.IronBreastplate => IronBreastplate(),
        _ when item == Items.IronLeggings => IronLeggings(),
        _ when item == Items.SteelHelmet => SteelHelmet(),
        _ when item == Items.SteelBreastplate => SteelBreastplate(),
        _ when item == Items.SteelLeggings => SteelLeggings(),
        _ => throw new ArgumentException($"There is no picture for the item '{Items.Of(item).Name}'."),
    };
}
