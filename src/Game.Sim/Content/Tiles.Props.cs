// What the places of people and of old things are furnished with (milestone 29, decision 0215; Structures.Sites.Folk.cs lays them; Tiles.cs is the hub): the hermit's stove, books and kettle, and so on, a section to a place. What lies over several tiles is one
// thing (TileKind.Wide, Deep), whose state says which part of it a tile is. Nothing of it is taken away unless its line says so: it belongs to whoever lives there. ObjectArt.Props.cs has their pictures.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    // ---- The hermit's ----

    /// <summary>An iron stove, his books, his desk, candles, a sack, and his bed.</summary>
    public const ushort HermitStove = LastMine + 1, HermitBooks = LastMine + 2, HermitDesk = LastMine + 3, HermitCandles = LastMine + 4, HermitSack = LastMine + 5, HermitBed = LastMine + 6;

    /// <summary>A rug, three tiles by two, which lies on the floor: its state says which of the six a tile is.</summary>
    public const ushort HermitRug = LastMine + 7;

    /// <summary>The kettle one puts three things in: its state says what it looks like (Brews).</summary>
    public const ushort Kettle = LastMine + 8;

    /// <summary>The last of these tiles.</summary>
    public const ushort LastProp = Kettle;

    static TileKind[] PropKinds() =>
    [
        new() { Id = HermitStove, Name = "hermit-stove", Title = "Stove", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Light = new LightKind(4.4, new Rgba(255, 168, 92), Flicker: 0.08), Fire = true },
        new() { Id = HermitBooks, Name = "hermit-books", Title = "Books", Layer = TileLayer.Object, Family = "wood", Blocks = true, Wide = 2 },
        new() { Id = HermitDesk, Name = "hermit-desk", Title = "Desk", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Light = new LightKind(3.8, new Rgba(255, 206, 132), Flicker: 0.05) },
        new() { Id = HermitCandles, Name = "hermit-candles", Title = "Candles", Layer = TileLayer.Object, Family = "metal", Blocks = true, Light = new LightKind(6.4, new Rgba(255, 206, 132), Flicker: 0.05) },
        new() { Id = HermitSack, Name = "hermit-sack", Title = "Sack", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true },
        new() { Id = HermitBed, Name = "hermit-bed", Title = "His bed", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Deep = 3 },
        new() { Id = HermitRug, Name = "hermit-rug", Title = "Rug", Layer = TileLayer.Object, Family = "leaf", Flat = true },
        new() { Id = Kettle, Name = "kettle", Title = "Kettle", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Light = new LightKind(4.6, new Rgba(255, 150, 78), Flicker: 0.1), Fire = true, Handy = 30 },
    ];
}
