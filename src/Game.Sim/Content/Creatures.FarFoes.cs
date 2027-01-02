// Who one knows already, dressed for the far lands (milestone 30; Creatures.cs is the hub): the owner chose both on sheets of 31 December 2026, and wanted them so: "like terraria has Eskimo zombie, raincoat zombie, etc. I think it adds coherence and consistency to have some reappear
// across biomes! Maybe this is the goblins for us!" The bats of the snow, the marsh, the mushrooms and the palms; and a goblin in furs, and one under a lily leaf. What only lives there and nowhere else comes after them.

namespace Game.Content;

public static partial class Creatures
{
    public const ushort FrostBat = RoofGargoyle + 1, MarshBat = FrostBat + 1, GlowBat = FrostBat + 2, FruitBat = FrostBat + 3, SnowGoblin = FrostBat + 4, MarshGoblin = FrostBat + 5;

    static CreatureKind[] FarFoes()
    {
        CreatureKind bat = Bats()[0], goblin = Goblins()[0];
        return
        [
            // Its wings are so cold that whoever it goes through is slow for a while.
            bat with { Id = FrostBat, Name = "bat-frost", Title = "Frost bat", Health = 34, Armour = 1, Blow = "bat-chill", OfTheCold = true, Also = "frost-dust", AlsoOneIn = 2, Treasure = "silver-coin", TreasureOneIn = 6 },
            // They come four at once, and what they have been drinking out of does one no good.
            bat with { Id = MarshBat, Name = "bat-marsh", Title = "Marsh bat", Health = 20, Blow = "bat-sickens" },
            // It goes from light to light, and after nobody; until somebody strikes it.
            bat with { Id = GlowBat, Name = "bat-glow", Title = "Glow bat", Health = 30, LetsBe = true, Blow = "bat-bite", RestsFrom = 0.6, RestsTo = 1.4, Drops = "glow-wing", Also = "glow-berry", AlsoOneIn = 3 },
            bat with { Id = FruitBat, Name = "bat-date", Title = "Fruit bat", Health = 26, LetsBe = true, Blow = "bat-bite" },
            // In furs to the ears, with an axe of ice: whom it meets has cold in their bones.
            goblin with { Id = SnowGoblin, Name = "snow-goblin", Title = "Snow goblin", Health = 130, Armour = 3, Blow = "goblin-ice", RestsFrom = 0.5, RestsTo = 1.2, OfTheCold = true, Drops = "silver-coin", DropsUpTo = 2, Also = "fur", AlsoOneIn = 2 },
            // Under a leaf against the rain, with a spear that reaches farther than one thinks.
            goblin with { Id = MarshGoblin, Name = "marsh-goblin", Title = "Marsh goblin", Health = 110, Armour = 1, KeepsOff = 1.5, Blow = "goblin-spear", StrikesWithin = 2.9, RestsFrom = 0.6, RestsTo = 1.3, Drops = "coin", DropsUpTo = 7, Also = "rag", AlsoOneIn = 2 },
        ];
    }
}
