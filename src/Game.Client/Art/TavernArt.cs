// The pictures of what moves in Amberhollow and in its tavern, or changes (decision 0140): made once, when the place is first come to, from TavernDrawings.g.cs. Rendering/Scene.Tavern.cs says where each is and when. What only stands there is in ObjectArt.Tavern.cs, and
// the people are in FolkArt.cs.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class TavernArt
{
    public readonly Reel Hearth = new(TavernDrawings.Hearth), Fire = new(TavernDrawings.Fire), Mole = new(TavernDrawings.Mole), Stove = new(TavernDrawings.Stove), Oven = new(TavernDrawings.Oven), Kettle = new(TavernDrawings.Kettle), Boiler = new(TavernDrawings.Boiler),
        IronStove = new(TavernDrawings.IronStove), LowStove = new(TavernDrawings.LowStove), Tub = new(TavernDrawings.Tub), Brew = new(TavernDrawings.Brew), Sign = new(TavernDrawings.Sign), DonkeyStands = new(TavernDrawings.DonkeyStands), DonkeyEats = new(TavernDrawings.DonkeyEats), DonkeyBows = new(TavernDrawings.DonkeyBows);

    /// <summary>The beds, each empty, and with somebody in it, or either or both of two.</summary>
    public readonly Reel[] Beds = [.. TavernDrawings.Beds.Select(static b => new Reel(b))];

    /// <summary>The lights in jars, three kinds, then the same lit; the two stalls, bare; hens; what the windows shine with, and where the day falls on them within; what stands before a guest; the lute.</summary>
    public readonly Picture[] Jars = GroveArt.All(TavernDrawings.Jars), Stalls = GroveArt.All(TavernDrawings.Stalls), Hens = GroveArt.All(TavernDrawings.Hens), Windows = GroveArt.All(TavernDrawings.Windows), Sunny = GroveArt.All(TavernDrawings.Sunny), Tabled = GroveArt.All(TavernDrawings.Tabled);
    public readonly Picture Lute = GroveArt.One(TavernDrawings.LuteStands);

    /// <summary>What each of those who trade lays out on a stall, in thirds from the west; whose they are, as TavernDrawings.g.cs has them.</summary>
    public const int Thirds = 3;
    readonly Picture[] wares = GroveArt.All(TavernDrawings.Wares);
    static readonly Folk[] whose = [Folk.Pernille, Folk.Mikkel, Folk.Yrsa, Folk.Torben, Folk.Osvald, Folk.Kaj];
    public Picture WaresOf(Folk who, int third) => wares[Math.Max(0, Array.IndexOf(whose, who)) * Thirds + third];

    /// <summary>The old maple, in pieces a tile large, each lit where it is; how far over its foot it reaches, and how broad it is; and the shade it throws.</summary>
    public readonly GroveArt.Part[] Maple;
    public readonly int MapleFoot = TavernDrawings.Maple.OriginY, MapleWide = TavernDrawings.Maple.Width;
    public readonly PixelCanvas MapleShade = GroveArt.Canopy(66, 0.52, new Rgba(26, 14, 16, 84), 3);

    /// <summary>The strings the lights hang on.</summary>
    public readonly (PixelCanvas Picture, int X, int Y)[] Cords = [.. TavernPlaces.Cords.Select(GroveArt.Cord)];

    /// <summary>A leaf in the air, by the tree it is off and its turn: flat, aslant, on its edge, aslant the other way; a small one and a larger.</summary>
    public readonly PixelCanvas[,,] Leaves = new PixelCanvas[4, 4, 2];
    static readonly string[][] small = [["dc", "bb"], [".d", "cb"], ["dcb"], ["d.", "bc"]], large = [[".dc.", "cddb", ".ab."], ["dc.", "bdc", ".ab"], ["dcbb"], [".cd", "cdb", "ba."]];

    /// <summary>Nothing: for what only shines, and has no picture of its own.</summary>
    public readonly PixelCanvas Blank = new(1, 1);

    public TavernArt()
    {
        PixelCanvas colour = TavernDrawings.Maple.Colour();
        var parts = new List<GroveArt.Part>();
        for (int j = 0; j < colour.Height; j += GroveArt.Piece)
            for (int i = 0; i < colour.Width; i += GroveArt.Piece)
            {
                PixelCanvas part = GroveArt.Cut(colour, i, j);
                bool any = false;
                foreach (uint pixel in part.Pixels) any |= pixel != 0;
                if (any) parts.Add(new GroveArt.Part(part, null, i - TavernDrawings.Maple.OriginX, j - TavernDrawings.Maple.OriginY));
            }
        Maple = [.. parts];
        for (int tree = 0; tree < 4; tree++)
            for (int turn = 0; turn < 4; turn++)
                for (int size = 0; size < 2; size++)
                {
                    string[] rows = (size == 0 ? small : large)[turn];
                    var leaf = new PixelCanvas(rows[0].Length, rows.Length);
                    for (int y = 0; y < rows.Length; y++)
                        for (int x = 0; x < rows[y].Length; x++)
                            if (rows[y][x] != '.') leaf.SetPixel(x, y, Rendering.Strewn.Leaves.Tones[tree][rows[y][x] - 'a']);
                    Leaves[tree, turn, size] = leaf;
                }
    }
}
