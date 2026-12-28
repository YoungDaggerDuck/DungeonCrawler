// What a back is seen doing (decision 0170), in the order tools/mockups/export_backs.py writes them out in. Which of them shows at a moment is Scene.Backs.cs's to say.

namespace Game.Art;

public enum BackPose
{
    /// <summary>Standing, and with its breath drawn.</summary>
    Stand, Breath,

    /// <summary>Six steps of its walk.</summary>
    Walk, Walk1, Walk2, Walk3, Walk4, Walk5,

    /// <summary>On its way up and reared up, before it bites; on its way forward, and biting.</summary>
    Warns, Rears, Lunges, Bites,

    /// <summary>Lying there as a stone, and looking up from it: those of stone alone. The others stand.</summary>
    Stone, Looks,

    /// <summary>Six steps of its run, its horn down: those with a horn alone. The others stand.</summary>
    Charge, Charge1, Charge2, Charge3, Charge4, Charge5,
}
