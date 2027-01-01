// The small animals of the far lands (milestone 30; Creatures.cs is the hub, Creatures.Small.cs has those of the island). The owner chose the penguins and the frosthorn on 31 December 2026 (sheet 259).

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>The first of them, and how many there are.</summary>
    public const ushort FirstFarSmall = FirstSmall + SmallCount, FarSmallCount = 8;

    public const ushort Penguin = FirstFarSmall, SnowHare = FirstFarSmall + 1, Frosthorn = FirstFarSmall + 2, MereStrider = FirstFarSmall + 3, LanternFrog = FirstFarSmall + 4, CapSnail = FirstFarSmall + 5, CapSnailRose = FirstFarSmall + 6, SporeMite = FirstFarSmall + 7;

    static string[] OnSnow => ["snow", "pond-ice", "frozen-earth"];

    static CreatureKind[] FarSmalls()
    {
        CreatureKind Each(ushort id, string name, string title, double radius = 0.2) => new() { Id = id, Name = name, Title = title, Family = "critter", Health = 1, Radius = radius, Speed = 40, Notices = 0, Critter = true, Small = true };
        return
        [
            // A row of them, one behind another; on ice they lie down and slide. Whoever comes too near makes them slide away.
            Each(Penguin, "penguin", "Penguin", 0.3) with { Speed = 26, Restless = 0.7, Files = true, Shy = 1.1, FleeFor = 1.2, FleeSpeed = 84, Pauses = 1.5, Keeps = OnSnow },
            // White in the snow: one sees its ears first. Off in long leaps.
            Each(SnowHare, "snow-hare", "Snow hare", 0.24) with { Speed = 54, Restless = 0.35, Shy = 3.4, FleeFor = 1.1, FleeSpeed = 118, Pauses = 0.5, Keeps = OnSnow },
            // A beetle with ice on its back.
            Each(Frosthorn, "frosthorn", "Frosthorn", 0.24) with { Speed = 18, Restless = 0.7, Keeps = OnSnow },
            // A bird on legs as long as reeds that walks on the water. It does not stir until something swims by.
            Each(MereStrider, "mere-strider", "Mere-strider", 0.3) with { Flies = true, Speed = 16, Restless = 0.25, Shy = 2.6, FleeFor = 1.4, FleeSpeed = 96, Pauses = 1.5, Keeps = ["bog-water", "marsh-grass", "peat"] },
            // They sing together, and what they blow up to sing is a light.
            Each(LanternFrog, "lantern-frog", "Lantern frog", 0.2) with { Flies = true, Speed = 20, Restless = 0.15, Shy = 1.7, FleeFor = 0.5, FleeSpeed = 84, Pauses = 1.0, Keeps = ["bog-water", "marsh-grass", "peat"] },
            // A snail that wears a mushroom; and a spore that has got legs.
            Each(CapSnail, "cap-snail", "Cap snail", 0.24) with { Speed = 8, Restless = 0.8, Keeps = ["threadsoil"] }, Each(CapSnailRose, "cap-snail-rose", "Rose cap snail", 0.24) with { Speed = 8, Restless = 0.8, Keeps = ["threadsoil"] },
            Each(SporeMite, "spore-mite", "Spore mite", 0.2) with { Speed = 34, Restless = 0.5, Files = true, Shy = 2.2, FleeFor = 0.9, FleeSpeed = 76, Pauses = 0.6, Keeps = ["threadsoil"] },
        ];
    }
}
