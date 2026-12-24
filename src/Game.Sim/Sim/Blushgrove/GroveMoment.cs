// What is seen and heard in the Blushgrove as it happens (decision 0137), told by Blushgrove.Told with a number and a place in art pixels: the client answers with a picture and dust, the session with a sound.

namespace Game.Sim;

public enum GroveMoment : byte
{
    /// <summary>The old man thinks of something: the number is a GroveThought.</summary>
    Thinks,
    ManGoes, TakesLeaves, Pours, CupReady, Drinks,

    /// <summary>Young leaves are picked of a tile of tea.</summary>
    Picks,
    Crumbs, KoiLeaps, LightsSet, StepsIn, Mends, StepsOut,

    /// <summary>A bell rings: the number is which. It is right, and goes on glowing, or the tune is broken.</summary>
    Rings, TuneBreaks, ChestComes, ChestOpens,

    /// <summary>The wind rings one, softly: it plays the tune to whoever stands and listens.</summary>
    WindRings,
    FlameTaken, FlameOut,

    /// <summary>A light is lit: the number is which of the plan's lanterns; which group of cords; and the rest are one of a kind.</summary>
    LanternLit, CordLit, PapersLit, AltarLit,
    FoxComes, FoxGives, TreeWakes, EveningFalls, DayComes, SitsDown, GetsUp,
}

/// <summary>What the old man thinks of.</summary>
public enum GroveThought : byte { Leaf, Heart, Hat, Koi, Bell, Flame, Lantern }
