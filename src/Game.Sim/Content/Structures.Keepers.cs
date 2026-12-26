// The keepers' house (milestone 20, decision 0126): a round hall with a stone flower in its floor, and three rooms with a thing asleep in each: a garden, a room full of sand, a court of water. One stamp in three maps laid over each
// other (KeepersPlan.cs); what happens there is Game.Sim's Keepers. It is built of the temple's own stone, for the same hands built it, but it has a roof: no day comes into it but on the garden's beds. Structures.cs is the hub.

namespace Game.Content;

public static partial class Structures
{
    static StructureKind Keepers() => new()
    {
        Name = "keepers", Title = "Keepers' house", Form = StructureForm.Stamp, Turns = false,
        Sites = [new() { Biome = "mossdeep", InWorld = 1 }, new() { Biome = "cinderways", InWorld = 1 }],
        Rows = KeepersPlan.Rows, Things = KeepersPlan.Things, Moss = KeepersPlan.Moss,
        Legend =
        [
            // ---- its ground and walls ----
            new() { Letter = 'T', Ground = "old-paving", Wall = "temple-wall" },
            new() { Letter = 'x', Ground = "old-paving" },
            new() { Letter = 'y', Ground = "old-paving-broken" },
            new() { Letter = 'z', Ground = "old-paving-broken" },
            new() { Letter = 'p', Ground = "old-paving" },
            new() { Letter = 'q', Ground = "old-paving-broken" },
            new() { Letter = 'v', Ground = "house-channel-down" },
            new() { Letter = '>', Ground = "house-channel-across", State = 0 },
            new() { Letter = '<', Ground = "house-channel-across", State = 1 },
            new() { Letter = 'w', Ground = "court-water" },
            new() { Letter = 'u', Ground = "court-way" },
            new() { Letter = '*', Ground = "bloom-heart" },

            // ---- what each room waits for ----
            new() { Letter = '1', Object = "sluice-stone" },
            new() { Letter = '2', Object = "grate-lid" },
            new() { Letter = '3', Object = "sun-glass", State = 5 },
            new() { Letter = '4', Object = "mural-garden" },
            new() { Letter = '5', Object = "mural-sun" },
            new() { Letter = '6', Object = "mural-court" },
            new() { Letter = '7', Object = "mural-side" },
            new() { Letter = '$', Object = "house-coffer" },

            // ---- what stands about, all of it the temple's or the game's ----
            new() { Letter = 'K', Object = "temple-keeper" },
            new() { Letter = 'D', Object = "temple-keeper-side" },
            new() { Letter = 'I', Object = "temple-pillar" },
            new() { Letter = 'i', Object = "temple-pillar-broken" },
            new() { Letter = '[', Object = "fallen-pillar-west" },
            new() { Letter = ']', Object = "fallen-pillar-east" },
            new() { Letter = 'l', Object = "temple-lamp" },
            new() { Letter = 'n', Object = "dead-lamp" },
            new() { Letter = 'U', Object = "pot-round" },
            new() { Letter = 'V', Object = "pot-tall" },
            new() { Letter = 'c', Object = "pot-wide" },
            new() { Letter = 'a', Object = "pot-small" },
            new() { Letter = 'J', Object = "potsherds" },
            new() { Letter = 's', Object = "fallen-stone" },
            new() { Letter = '8', Object = "temple-stub", State = 0 },
            new() { Letter = '9', Object = "temple-stub", State = 1 },
            new() { Letter = '0', Object = "temple-stub", State = 3 },
            new() { Letter = '(', Object = "temple-stub", State = 5 },
            new() { Letter = ')', Object = "temple-stub", State = 6 },
            new() { Letter = 'B', Object = "birch" },
            new() { Letter = 'F', Object = "fern" },
        ],
    };
}
