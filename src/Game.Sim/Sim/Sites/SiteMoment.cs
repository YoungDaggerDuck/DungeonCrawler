// What happens at a site that is to be seen (Sites.cs; decision 0213): the client shows it (Rendering/Scene.Sites.cs), and nothing in the simulation hears it.

namespace Game.Sim;

public enum SiteMoment
{
    /// <summary>The player goes into warm water, comes out of it, and has a heart back from it.</summary>
    StepsIn,
    StepsOut,
    Mends,

    /// <summary>Something is thrown into a spring (the number is what); and what was in it goes over into whoever sits there (the number is which MealKind).</summary>
    Steeps,
    Soaks,

    /// <summary>A chest from the bottom of the lake stands on its shore.</summary>
    ChestHauled,

    /// <summary>A great glowcap is shaken, and its dust comes down.</summary>
    DustFalls,

    /// <summary>A fire poppy has been brushed, and swells; and spits.</summary>
    PoppySwells,
    PoppySpits,

    /// <summary>Honey is taken out of a hive; its bees come out, all of them; and are gone home again.</summary>
    HoneyTaken,
    BeesRise,
    BeesGo,

    /// <summary>Something of crystal has been struck, and rings.</summary>
    Rings,

    /// <summary>A pick comes out of the stone it was driven into (decision 0214).</summary>
    PickComes,
}
