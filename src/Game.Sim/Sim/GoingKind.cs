// How the player is on their way when it is not by their own feet (Player.Hook.cs; decision 0211).

namespace Game.Sim;

public enum GoingKind
{
    None,

    /// <summary>The hook is on its way to what it was thrown at; it has bitten, and pulls them there; it found nothing, and comes back.</summary>
    Throws,
    Hauled,
    Slips,

    /// <summary>Thrown by a bounce cap; thrown on top of a great glowcap, by its tile (Going.AtX, AtY); standing up there; and on the way down again.</summary>
    Tossed,
    TossedUp,
    Perched,
    TossedDown,
}
