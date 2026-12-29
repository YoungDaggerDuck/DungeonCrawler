// The sites that somebody built or lives in (milestone 29, decision 0215; Structures.cs is the hub; what nobody made is in Structures.Sites.cs):
//
//   hermit          his hollow: a timber house, a kettle and mushrooms behind a fence (HermitPlan.cs); one to a world
//   wick-den        the light thieves' room, with their heap in it (WickPlan.cs)
//   raven-camp      a clearing with an old fireplace, in four shapes (CampPlan.cs): the raven thieves settle in one or another of them, and come and go (Game.Sim's Camps)

namespace Game.Content;

public static partial class Structures
{
    static StructureKind[] FolkSites() =>
    [
        new()
        {
            Name = "hermit", Title = "The hermit's hollow", Form = StructureForm.Stamp, Turns = false, Small = true, Sites = [new() { Biome = "mossdeep", InWorld = 1 }],
            Legend =
            [
                new() { Letter = 'H', Ground = "loam", Wall = "timber-wall" }, new() { Letter = 'i', Ground = "loam", Over = "oak-floor" }, new() { Letter = 'D', Ground = "loam", Over = "oak-floor", Object = "oak-door" },
                new() { Letter = 'w', Ground = "loam", Object = "wattle-fence" }, new() { Letter = 'm', Ground = "loam", Object = "mushrooms" }, new() { Letter = 'c', Ground = "loam", Object = "glowcap" },
                new() { Letter = 'F', Ground = "loam", Object = "fern" }, new() { Letter = 'K', Ground = "loam", Object = "kettle" }, new() { Letter = 'T', Ground = "loam", Object = "torch" },
                new() { Letter = 'n', Ground = "loam", Object = "moss-clump" }, new() { Letter = 'a', Ground = "loam", Object = "amber-caps" }, new() { Letter = 'x', Ground = "loam", Object = "log-short-west" }, new() { Letter = 'y', Ground = "loam", Object = "log-short-east" },
            ],
            Rows = HermitPlan.Rows, Sets = HermitPlan.Sets,
        },
        new()
        {
            Name = "wick-den", Title = "Den of the light thieves", Form = StructureForm.Stamp, Turns = false, Small = true, Sites = InBothLands(1, 30),
            Legend = [new() { Letter = 'c', Ground = "stone-ground", Object = "wick-candles" }, new() { Letter = 's', Ground = "stone-ground", Object = "spent-torch" }],
            Rows = WickPlan.Rows, Sets = WickPlan.Sets,
        },
        .. CampPlan.Layouts.Select(l => new StructureKind
        {
            Name = l.Name, Title = "Raven camp", Form = StructureForm.Stamp, Turns = false, Small = true, Sites = InBothLands(1, 34), Rows = l.Rows,
            Legend = [new() { Letter = 'x', Ground = "G", Object = "camp-fire-out" }, new() { Letter = 'y', Ground = "G", Object = "camp-fire-out", State = 1 }],
        }),
    ];
}
