// What the strokes of one sword or another look like (decision 0244; the owner, 30 December 2026: "each weapon has a modular animation ... Should somewhat mimic the weapon of course", and of the first film of them: "very fucking good animations!"): the five tones its arc is painted in, what its edge is of, how heavy it is, how much
// of it gives light, and what flies off it. A line for each sword, in the order of SwordArt; SwingPainter.cs paints with it, and Scene.Swings.cs moves by how heavy it is. How far each reaches and how long it takes is in Content's Blows.Swords.cs. tools/mockups/swordart/arc.py has the same in Python.

using Engine.Graphics;

namespace Game.Art;

public enum SwingEdge
{
    /// <summary>A clean edge: metal's.</summary>
    Clean,

    /// <summary>Broken off in chips: a sword of stone.</summary>
    Chips,

    /// <summary>Stones thrown out on a line of light, and mint light behind them.</summary>
    Stones,

    /// <summary>The barbs of a feather.</summary>
    Barbs,

    /// <summary>Jelly, that hangs in waves.</summary>
    Jelly,

    /// <summary>Tongues of fire.</summary>
    Tongues,

    /// <summary>A crystal's sides, one bright and one dark.</summary>
    Facets,

    /// <summary>A clean edge with stars on it.</summary>
    Stars,

    /// <summary>Foam, in lumps: the sea's.</summary>
    Foam,

    /// <summary>Petals side by side.</summary>
    Petals,

    /// <summary>Honey, that runs together in drops.</summary>
    Drops,

    /// <summary>Two rails and what lies under them.</summary>
    Track,

    /// <summary>A row of bones, and the cord through them.</summary>
    Spine,
}

public sealed class SwingLook
{
    readonly uint[] tones, hazes;

    /// <param name="five">Its five tones, from dark to light: what little is dark in it, its inner part, its middle, its outer part, its edge.</param>
    public SwingLook(string five)
    {
        Rgba[] each = [.. five.Split(' ').Select(static t => Rgba.Hex("#" + t))];
        tones = [.. each.Select(static t => t.Packed)];
        hazes = [each[2].WithAlpha(206).Packed, each[2].WithAlpha(132).Packed, each[1].WithAlpha(82).Packed];
    }

    public ReadOnlySpan<uint> Tones => tones;

    /// <summary>What of a trail one sees through: its middle tone, much of it and less, and its inner one, little of it.</summary>
    public ReadOnlySpan<uint> Hazes => hazes;

    public SwingEdge Edge { get; init; }

    /// <summary>How heavy it is, from 0, a light blade, to 1: it is drawn back further, comes round a little slower, and takes whoever swings it along.</summary>
    public double Heavy { get; init; }

    /// <summary>How much of a stroke gives light by itself, from 0 to 1: what is seen of it where it is dark.</summary>
    public double Shines { get; init; } = 0.45;

    /// <summary>The light it throws on all about it as it goes by, and how strong that is; none for most.</summary>
    public Rgba Light { get; init; }
    public double Lights { get; init; }

    /// <summary>What flies off it as it strikes: a few bits, in these tones.</summary>
    public Rgba[] Bits { get; init; } = Of("ffffff ffe9a0 dfeafd");

    static Rgba[] Of(string tones) => [.. tones.Split(' ').Select(static t => Rgba.Hex("#" + t))];

    static readonly SwingLook[] all =
    [
        // Of wood, stone, copper, bronze, iron and steel.
        new("6a4428 a8743c dcb070 f4dca4 fff8e0") { Bits = Of("f6dc98 c8944e fff4d0") }, new("4c4870 7d7aa8 b0b0d0 dcdcec ffffff") { Edge = SwingEdge.Chips }, new("7a3a2c c4683c f0a468 ffd8a8 fffaec"), new("6a4a24 b08c3c e4c46c f8eab0 fffdf0"), new("4c5a86 7d92c4 b4cbee dfeafd ffffff"), new("35588a 5c90cc 9cc8f0 d4ecff ffffff"),
        // Old Stone's Tooth, the Stranger's Quill, Gulper, the Warden's Lamp.
        new("147a78 2fc4a8 7cf2d0 dcfff4 ffffff") { Edge = SwingEdge.Stones, Heavy = 0.6, Shines = 0.8, Light = new(140, 246, 206), Lights = 0.55, Bits = Of("aaa5c2 807b9c 7cf2d0") },
        new("33285e 5246a6 8c7cec c8c0ff ffffff") { Edge = SwingEdge.Barbs, Shines = 0.6, Bits = Of("7e72de b8b0ff 58a0ff") },
        new("1f6b3c 2f9444 58cf52 a4f484 efffe0") { Edge = SwingEdge.Jelly, Heavy = 0.1, Shines = 0.5, Bits = Of("98f07a 58cf52 ffd860") },
        new("a4481c f08c28 ffc44a ffeaa0 ffffff") { Shines = 0.9, Light = new(255, 214, 124), Lights = 0.9, Bits = Of("ffe894 ffc44a ffffff") },
        // The Fifth Ember, the Geode Heart, Starfall, Tidecutter.
        new("9c2420 f0561c ffa030 ffd860 fffbe0") { Edge = SwingEdge.Tongues, Heavy = 0.3, Shines = 0.95, Light = new(255, 150, 66), Lights = 0.9, Bits = Of("ffd860 ffa030 f4681e") },
        new("4a2a90 8c54e0 c094fc eed6ff ffffff") { Edge = SwingEdge.Facets, Heavy = 0.2, Shines = 0.75, Light = new(206, 160, 255), Lights = 0.5, Bits = Of("e0c4ff 90ecff ffb0e4") },
        new("20307e 3a5cd0 78a4ff c4e0ff ffffff") { Edge = SwingEdge.Stars, Heavy = 0.2, Shines = 0.85, Light = new(150, 190, 255), Lights = 0.6, Bits = Of("ffe9a0 ffffff 9cc4ff") },
        new("14566a 2090a4 60d0c4 b4f2e0 ffffff") { Edge = SwingEdge.Foam, Heavy = 0.1, Shines = 0.6, Bits = Of("d8fbee 92e6d2 ffffff") },
        // Petalfall, Honeysting, the Railcutter, Whalebone.
        new("a03a70 ee78a8 ffb0cc ffdce8 ffffff") { Edge = SwingEdge.Petals, Shines = 0.6, Bits = Of("ffb0cc ffdce8 f082ae") },
        new("8a4516 d8821e ffb83c ffe28a fffbe0") { Edge = SwingEdge.Drops, Shines = 0.7, Bits = Of("ffc84c ffea98 ee9a2a") },
        new("6a4a3c 906248 a6b6cc dae4f0 ffffff") { Edge = SwingEdge.Track, Heavy = 0.6, Shines = 0.6, Light = new(255, 220, 130), Lights = 0.4, Bits = Of("ffe48c ffcc54 ffffff") },
        new("2a5ea8 4aa4e4 d8ccb8 f8f0dc ffffff") { Edge = SwingEdge.Spine, Heavy = 0.2, Shines = 0.6, Light = new(120, 188, 255), Lights = 0.4, Bits = Of("94d8f8 ffffff eee2ca") },
    ];

    /// <summary>What a sword's strokes look like; null for what is none.</summary>
    public static SwingLook? For(ushort item) => SwordArt.Of(item) is >= 0 and var sword ? all[sword] : null;
}
