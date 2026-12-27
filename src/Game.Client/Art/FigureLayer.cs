// The layers the player is laid together from (decision 0177), in the order tools/mockups/export_figure.py writes them. The order says nothing of what is seen: each pixel knows how near it lies, and the nearest is seen (FigureParts.cs).

namespace Game.Art;

public enum FigureLayer
{
    /// <summary>What they have on their feet, and on their legs.</summary>
    Feet, Legs,

    /// <summary>A coat, a robe, armour, with its sleeves and their hands; what is round their neck; and what they carry on their back.</summary>
    Body, Neck, Pack,

    /// <summary>Their face, their hair, and what is on their head: goggles, or a hat.</summary>
    Face, Hair, Hat,

    /// <summary>What hangs over all of it from their shoulders.</summary>
    Cloak,
}
