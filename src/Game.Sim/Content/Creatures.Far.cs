// The small animals of the far lands (milestone 30; Creatures.cs is the hub, Creatures.Small.cs has those of the island). The owner chose the penguins and the frosthorn on 31 December 2026 (sheet 259).

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>The first of them, and how many there are.</summary>
    public const ushort FirstFarSmall = FirstSmall + SmallCount, FarSmallCount = 14;

    public const ushort Penguin = FirstFarSmall, SnowHare = FirstFarSmall + 1, Frosthorn = FirstFarSmall + 2, MereStrider = FirstFarSmall + 3, LanternFrog = FirstFarSmall + 4, CapSnail = FirstFarSmall + 5, CapSnailRose = FirstFarSmall + 6, SporeMite = FirstFarSmall + 7, Parrot = FirstFarSmall + 8, ParrotBlue = FirstFarSmall + 9, ParrotGreen = FirstFarSmall + 10, Tortoise = FirstFarSmall + 11, Sheep = FirstFarSmall + 12, Lamb = FirstFarSmall + 13;

    static string[] OnSnow => ["snow", "pond-ice", "frozen-earth"];

    static CreatureKind[] FarSmalls()
    {
        CreatureKind Each(ushort id, string name, string title, double radius = 0.2) => new() { Id = id, Name = name, Title = title, Family = "critter", Health = 1, Radius = radius, Speed = 40, Notices = 0, Critter = true, Small = true };
        CreatureKind Bird(ushort id, string name, string title) => Each(id, name, title, 0.22) with { Flies = true, Speed = 46, Restless = 0.3, Shy = 2.8, FleeFor = 1.4, FleeSpeed = 110, Pauses = 0.8, Keeps = ["jungle-grass", "shore-sand"], Loses = "parrot-feather", LosesOneIn = 6 };
        return
        [
            // Some of them about a pond, each going its own way (no row: the owner, 1 January 2027); and once in a good while one that walks over the ice slips. Whoever comes too near makes them lie down and slide away.
            Each(Penguin, "penguin", "Penguin", 0.3) with { Speed = 26, Restless = 0.55, Shy = 1.1, FleeFor = 1.2, FleeSpeed = 84, Pauses = 1.5, Flocks = 4, Slips = 90, Loses = "penguin-down", LosesOneIn = 2, OfTheCold = true, Keeps = [.. OnSnow, "rime-sand"] },
            // White in the snow: one sees its ears first. Off in long leaps.
            Each(SnowHare, "snow-hare", "Snow hare", 0.24) with { Speed = 54, Restless = 0.35, Shy = 3.4, FleeFor = 1.1, FleeSpeed = 118, Pauses = 0.5, Keeps = OnSnow },
            // A beetle with ice on its back.
            Each(Frosthorn, "frosthorn", "Frosthorn", 0.24) with { Speed = 18, Restless = 0.7, Keeps = OnSnow },
            // A bird on legs as long as reeds that walks on the water. It does not stir until something swims by.
            Each(MereStrider, "mere-strider", "Mere-strider", 0.3) with { Flies = true, Loses = "strider-quill", LosesOneIn = 4, Speed = 16, Restless = 0.25, Shy = 2.6, FleeFor = 1.4, FleeSpeed = 96, Pauses = 1.5, Keeps = ["bog-water", "marsh-grass", "peat"] },
            // They sing together, and what they blow up to sing is a light.
            Each(LanternFrog, "lantern-frog", "Lantern frog", 0.2) with { Flies = true, Speed = 20, Restless = 0.15, Shy = 1.7, FleeFor = 0.5, FleeSpeed = 84, Pauses = 1.0, Keeps = ["bog-water", "marsh-grass", "peat"] },
            // A snail that wears a mushroom; and a spore that has got legs.
            Each(CapSnail, "cap-snail", "Cap snail", 0.24) with { Speed = 8, Restless = 0.8, Loses = "snail-silver", LosesEvery = 150, Keeps = ["threadsoil"] }, Each(CapSnailRose, "cap-snail-rose", "Rose cap snail", 0.24) with { Speed = 8, Restless = 0.8, Loses = "snail-silver", LosesEvery = 150, Keeps = ["threadsoil"] },
            Each(SporeMite, "spore-mite", "Spore mite", 0.2) with { Loses = "spore-dust", LosesOneIn = 5, Speed = 34, Restless = 0.5, Files = true, Shy = 2.2, FleeFor = 0.9, FleeSpeed = 76, Pauses = 0.6, Keeps = ["threadsoil"] },
            // They sit on the ground and talk, and are off over the trees when somebody comes.
            Bird(Parrot, "parrot", "Parrot"), Bird(ParrotBlue, "parrot-blue", "Blue parrot"), Bird(ParrotGreen, "parrot-green", "Green parrot"),
            Each(Tortoise, "tortoise", "Tortoise", 0.28) with { Speed = 7, Restless = 0.7, Keeps = ["jungle-grass", "shore-sand"] },
            // They eat, and go on a little, and eat.
            Each(Sheep, "sheep", "Sheep", 0.34) with { Plural = "Sheep", Speed = 12, Restless = 0.6, Keeps = OnGrass }, Each(Lamb, "lamb", "Lamb", 0.24) with { Speed = 22, Restless = 0.7, Files = true, Keeps = OnGrass },
        ];
    }
}
