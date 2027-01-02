// What is in an old mine (milestone 29, decision 0214; Tiles.cs is the hub; Structures.Mine.cs lays it, Game.Sim's Riding says what a cart does): rails, which are a layer over the ground as boards are and join by themselves; a cart, which is a tile while it
// stands and a thing that moves while somebody rides in it; props with a jar of glowcap dust, which wakes when it is shaken; and what is left of the work. Rails and a cart can be taken up and laid again: they belong to whoever finds them.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    /// <summary>A length of rail, a tile of it, over the ground.</summary>
    public const ushort Rail = LastSite + 1;

    /// <summary>A cart that stands on them, empty, its state which way it stands (Riding's Rails.YawAt); and one heaped with ore, across or down.</summary>
    public const ushort MineCart = LastSite + 2, MineCartFull = LastSite + 3;

    /// <summary>Two props and a beam over a gallery, their jar asleep, and awake. One walks through under them.</summary>
    public const ushort MineProp = LastSite + 4, MinePropLit = LastSite + 5;

    /// <summary>Where rails end: its state says on which side of its tile (0 east, 1 south, 2 west, 3 north).</summary>
    public const ushort RailBuffer = LastSite + 6;

    /// <summary>A crate, a heap of what was broken out, and a pick in a stone.</summary>
    public const ushort MineCrate = LastSite + 7, MineSpoil = LastSite + 8, StuckPick = LastSite + 9;

    /// <summary>The same as the props over a gallery that runs across: a beam that lies from the rock behind to the rock before, on the south tile of the gallery (the owner, 29 December 2026: "The mine cart wooden beams should also be vertical some places (to match tunnel)"); its jar asleep, and awake.</summary>
    public const ushort MineBeam = LastSite + 10, MineBeamLit = LastSite + 11;

    /// <summary>The last of the mine's tiles.</summary>
    public const ushort LastMine = MineBeamLit;

    /// <summary>What a jar that is asleep is once it is awake; Tiles.None for whatever has none, or one that is awake.</summary>
    public static ushort Awake(ushort tile) => tile switch { MineProp => MinePropLit, MineBeam => MineBeamLit, _ => None };

    static TileKind[] MineKinds() =>
    [
        new() { Id = Rail, Name = "rail", Title = "Rail", Layer = TileLayer.Floor, Family = "wood", Health = 40, Threshold = 10, Drops = "rail" },
        new() { Id = MineCart, Name = "mine-cart", Title = "Mine cart", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 60, Drops = "mine-cart", Upon = "rail", Handy = 30 },
        new() { Id = MineCartFull, Name = "mine-cart-full", Title = "Mine cart", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Handy = 30 },
        new() { Id = MineProp, Name = "mine-prop", Title = "Mine prop", Layer = TileLayer.Object, Family = "wood", Health = 80, Threshold = 10, Drops = "wood", DropCount = 2, DropsUpTo = 4 },
        new() { Id = MinePropLit, Name = "mine-prop-lit", Title = "Mine prop", Layer = TileLayer.Object, Family = "wood", Health = 80, Threshold = 10, Drops = "wood", DropCount = 2, DropsUpTo = 4, Light = new LightKind(6.2, new Rgba(186, 236, 214)) },
        new() { Id = RailBuffer, Name = "rail-buffer", Title = "Rail buffer", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 40, Drops = "wood" },
        new() { Id = MineCrate, Name = "mine-crate", Title = "Crate", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 24, Hoard = "mine-crate" },
        new() { Id = MineSpoil, Name = "mine-spoil", Title = "Heap of stones", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 90, Threshold = StoneThreshold, Drops = "stone", DropCount = 2, DropsUpTo = 4, Also = "iron-ore", AlsoOneIn = 2 },
        new() { Id = StuckPick, Name = "stuck-pick", Title = "Pick in a stone", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Handy = 28 },
        new() { Id = MineBeam, Name = "mine-beam", Title = "Mine prop", Layer = TileLayer.Object, Family = "wood", Health = 80, Threshold = 10, Drops = "wood", DropCount = 2, DropsUpTo = 4 },
        new() { Id = MineBeamLit, Name = "mine-beam-lit", Title = "Mine prop", Layer = TileLayer.Object, Family = "wood", Health = 80, Threshold = 10, Drops = "wood", DropCount = 2, DropsUpTo = 4, Light = new LightKind(6.2, new Rgba(186, 236, 214)) },
    ];
}
