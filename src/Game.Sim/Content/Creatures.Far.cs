// The small animals of the far lands (milestone 30; Creatures.cs is the hub, Creatures.Small.cs has those of the island). The owner chose the penguins and the frosthorn on 31 December 2026 (sheet 259).

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>The first of them, and how many there are.</summary>
    public const ushort FirstFarSmall = FirstSmall + SmallCount, FarSmallCount = 3;

    public const ushort Penguin = FirstFarSmall, SnowHare = FirstFarSmall + 1, Frosthorn = FirstFarSmall + 2;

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
        ];
    }
}
