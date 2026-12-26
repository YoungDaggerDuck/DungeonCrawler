// What the player's map is drawn with (decision 0155): paper, ink, and a wash for every kind of tile, taken from the colours the game itself paints it in, so that a map is of the same world: a meadow is green on it, a skywell yellow, and a cherry pink. Each kind has
// two tones of its wash. What a tree's crown is like is read from its picture, the first time one is on the map.

using Engine;
using Engine.Graphics;
using Game.Art.Terrain;
using Game.Content;

namespace Game.Art;

public sealed class MapInks
{
    public static readonly Rgba Paper = Rgba.Hex("#ecdcb4"), PaperDark = Rgba.Hex("#e2cfa3"), PaperStain = Rgba.Hex("#d6c092"), PaperEdge = Rgba.Hex("#b99a68"), Ink = Rgba.Hex("#4c3428"), InkLight = Rgba.Hex("#8a6a4c"), InkFaint = Rgba.Hex("#bfa67a"),
        Rock = Rgba.Hex("#d3bd90"), Shore = Rgba.Hex("#4c8290"), Water = Rgba.Hex("#86b9ba"), WaterLight = Rgba.Hex("#a9d2cc"), Beam = Rgba.Hex("#7a5036"), BeamLight = Rgba.Hex("#b07f50"), Red = Rgba.Hex("#c0432f"), RedLight = Rgba.Hex("#ea7a54"), Gold = Rgba.Hex("#e8a92c");

    readonly ArtLibrary art;
    readonly MapClass[] classes;
    readonly uint[] light, dark;
    readonly bool[] known;

    public MapInks(ArtLibrary art)
    {
        this.art = art;
        int many = Tiles.All.Max(static t => t.Id) + 1;
        (classes, light, dark, known) = (new MapClass[many], new uint[many], new uint[many], new bool[many]);
    }

    /// <summary>What a kind of tile is on the map, and the two tones of its wash.</summary>
    public (MapClass Class, uint Light, uint Dark) Of(ushort kind)
    {
        if (kind == Tiles.None || kind >= classes.Length) return default;
        if (!known[kind]) Learn(kind);
        return (classes[kind], light[kind], dark[kind]);
    }

    void Learn(ushort id)
    {
        TileKind kind = Tiles.Of(id);
        known[id] = true;
        (MapClass c, Rgba a, Rgba b) = kind.Layer switch
        {
            TileLayer.Wall when kind.Built => (MapClass.House, BeamLight, Beam),
            TileLayer.Wall => (MapClass.Rock, Rock, InkLight),
            TileLayer.Object => Stands(kind),
            TileLayer.Floor => (MapClass.Ground, Wash(Rgba.Hex(kind.Family == "stone" ? "#a59d94" : "#b98a58"), 170), Wash(Rgba.Hex(kind.Family == "stone" ? "#8f8880" : "#a57848"), 170)),
            _ => Lies(kind),
        };
        (classes[id], light[id], dark[id]) = (c, a.Packed, b.Packed);
    }

    // The ground: its own body tone, thinned as colour on paper is.
    static (MapClass, Rgba, Rgba) Lies(TileKind kind)
    {
        if (Tiles.NoFooting(kind.Id) || kind.Family == "water" || TerrainLooks.HasGround(kind.Id) && TerrainLooks.Ground(kind.Id).Water != null) return (MapClass.Water, WaterLight, Water);
        if (kind.Family == "wood") return (MapClass.Ground, Wash(Rgba.Hex("#c79a66"), 180), Wash(Rgba.Hex("#b4834f"), 180));
        if (!TerrainLooks.HasGround(kind.Id)) return (MapClass.Ground, PaperStain, PaperStain);
        Rgba[] tones = TerrainLooks.Ground(kind.Id).Tones;
        return (MapClass.Ground, Wash(tones[Math.Min(3, tones.Length - 1)], 150), Wash(tones[Math.Min(2, tones.Length - 1)], 158));
    }

    (MapClass, Rgba, Rgba) Stands(TileKind kind)
    {
        // On the mean of its first few pictures: no two trees of a kind are alike.
        bool tree = kind.Family == "bough" && !kind.Low;
        int r = 0, g = 0, b = 0, many = Math.Min(tree ? 5 : 1, ObjectArt.Pictures(kind.Id));
        for (int k = 0; k < many; k++)
        {
            Rgba one = Crown(art.Object(kind.Id, k).Colour);
            (r, g, b) = (r + one.R, g + one.G, b + one.B);
        }
        var tone = new Rgba((byte)(r / many), (byte)(g / many), (byte)(b / many));
        return (tree ? MapClass.Tree : MapClass.Thing, Rgba.Lerp(tone, Rgba.White, 48), Rgba.Lerp(tone, Ink, 70));
    }

    static Rgba Wash(Rgba tone, int much) => Rgba.Lerp(Paper, tone, much);

    // The colour of the upper part of a picture, on the mean.
    static Rgba Crown(PixelCanvas picture)
    {
        long r = 0, g = 0, b = 0, n = 0;
        for (int y = 0; y < Math.Max(1, picture.Height * 6 / 10); y++)
            for (int x = 0; x < picture.Width; x++)
                if (picture.GetPixel(x, y) is { A: > 0 } c) (r, g, b, n) = (r + c.R, g + c.G, b + c.B, n + 1);
        return n == 0 ? InkLight : new Rgba((byte)(r / n), (byte)(g / n), (byte)(b / n));
    }
}
