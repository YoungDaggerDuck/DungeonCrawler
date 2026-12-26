// What a tile is on the player's map (MapInks.cs, decision 0155).

namespace Game.Art;

public enum MapClass : byte
{
    /// <summary>Nothing has been seen there: bare paper.</summary>
    None,

    /// <summary>What one walks on: a wash of its own colour. Water: a wash with a shore. Rock: ink where it ends, and strokes behind it. A wall somebody built: drawn whole.</summary>
    Ground, Water, Rock, House,

    /// <summary>A tree, by its crown's colour; and anything else that stands in the way, a dot.</summary>
    Tree, Thing,
}
