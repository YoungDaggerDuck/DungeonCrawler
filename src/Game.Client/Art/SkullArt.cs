// A bird's skull (decision 0149): what is left of the Stranger while he is up, a third of him each (Ui/DareView.cs). Whole, with a light in its eyes; and dark, when that third has been fought out of him.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class SkullArt
{
    /// <summary>How broad and high it is, in art pixels.</summary>
    public const int Wide = 14, High = 17;

    static readonly string[] rows =
    [
        "....bbbbbb....", "..bbBBBBBBbb..", ".bBBWWWWWWBBb.", ".bBWWWWWWWWBb.", "bBBWWWWWWWWBBb", "bBddWWWWWWddBb", "bBdeWWWWWWedBb", "bBddWWWWWWddBb", ".bbdBWWWWBdbb.", "..bbBWWWWBbb..",
        "....sBWWBs....", "....sBWWBs....", ".....BWWB.....", ".....sWWs.....", ".....sWBs.....", "......WB......", "......ss......",
    ];

    static readonly IReadOnlyDictionary<char, Rgba>
        whole = new Dictionary<char, Rgba> { ['b'] = Rgba.Hex("#a39aa8"), ['B'] = Rgba.Hex("#dfd9ca"), ['W'] = Rgba.Hex("#fbf7ea"), ['s'] = Rgba.Hex("#7a7086"), ['d'] = Rgba.Hex("#2b254a"), ['e'] = Rgba.Hex("#ffb63e") },
        dark = new Dictionary<char, Rgba> { ['b'] = Rgba.Hex("#3f3a58"), ['B'] = Rgba.Hex("#4a4564"), ['W'] = Rgba.Hex("#544f70"), ['s'] = Rgba.Hex("#383350"), ['d'] = Rgba.Hex("#262042"), ['e'] = Rgba.Hex("#262042") };

    public static PixelCanvas Of(bool lit) => Sprites.Sprite(rows, lit ? whole : dark);
}
