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

    /// <summary>A bounce cap throws somebody (the number is which note of the scale); they are down again; or on top of a great glowcap.</summary>
    Bounces,
    Lands,
    Perches,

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

    /// <summary>A stone in the water shakes under somebody; goes down; is up again; and somebody who was on it is washed ashore (decision 0230).</summary>
    StoneShakes,
    StoneSinks,
    StoneRises,
    WashesOut,

    /// <summary>The roof of the mother lode groans (with how much of its ore has been taken); a stone off it strikes the floor; it begins to give way; and it is down (decision 0231).</summary>
    RoofGroans,
    RoofStone,
    RoofGives,
    RoofFalls,

    /// <summary>Bees come along with somebody who brought them a flower (decision 0233).</summary>
    BeesCome,

    /// <summary>A great bell is rung (decision 0234).</summary>
    BellRings,
}
