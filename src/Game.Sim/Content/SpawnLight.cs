// How lit a place must be for a spawn rule (SpawnRule.cs, decision 0062): the simulation's light, a yes or no from the
// tiles (Game.Sim's Census.Lit, decision 0061).

namespace Game.Content;

public enum SpawnLight
{
    /// <summary>Only where no light lights it: what lives in the cave comes out of the dark.</summary>
    Dark,

    /// <summary>Lit or not.</summary>
    Any,

    /// <summary>Only where a light lights it.</summary>
    Lit,
}
