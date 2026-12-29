// What is made at the jeweller's bench (milestone 27, decision 0205; Items.cs is the hub, and has their numbers): the rings (GemRings.cs says what each does), a charm of lodestone that draws what is dropped, and a compass whose needle points home.

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheJeweller()
    {
        int[] worth = [120, 190, 300, 460];
        return
        [
            .. from gem in Enumerable.Range(0, Gems.Count)
               from metal in Enum.GetValues<Metal>()
               let title = $"{TitleOf(metal)} {Gems.Names[gem]} ring"
               select new ItemKind { Id = GemRings.Of(gem, metal), Name = $"{NameOf(metal)}-{Gems.Names[gem]}-ring", Title = title, Stack = 1, Wear = Wear.Ring, Worth = worth[(int)metal], Says = GemRings.All[gem].Said(metal).Replace("1 more hearts", "One more heart") },
            new() { Id = LodeCharm, Name = "lodestone-charm", Title = "Lodestone charm", Stack = 1, Wear = Wear.Trinket, Draws = 6, Worth = 320, Says = "What you dig and drop flies to you from 6 tiles" },
            new() { Id = Compass, Name = "compass", Title = "Compass", Plural = "Compasses", Stack = 1, Swing = 0.5, Homes = true, Worth = 260, Says = "Its needle points home. Use it, and home is here" },
        ];
    }
}
