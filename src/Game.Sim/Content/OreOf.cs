// What lies in rock (decisions 0187 and 0203): two metals to begin with, then what stands in harder rock. Tiles.Ores.cs says which tile is of which.

namespace Game.Content;

public enum OreOf : byte
{
    None,
    Copper,
    Tin,

    /// <summary>In rimstone: what every fire past bronze burns.</summary>
    Coal,

    /// <summary>In slate: with coal it is steel.</summary>
    Iron,

    /// <summary>In slate too: black, eight sides, and it pulls.</summary>
    Lodestone,

    /// <summary>In deeprock, seven kinds (Tiles.GemOf).</summary>
    Gem,
}
