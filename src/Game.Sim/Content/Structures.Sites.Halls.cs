// The sites that are halls of old stone, with something in them that has been there a long time (milestone 29, decisions 0219 and 0220; Structures.cs is the hub):
//
//   five-fires      five bowls of coals about a chest that nobody can force: a fight as hard as one dares, and as good a chest (VigilPlan.cs)
//   yesterday       a hall in ruins, and a lantern in whose light it is as it once was (YesterdayPlan.cs)
//   old-shell       a hollow with a hill in it that is none (OldShellPlan.cs)
//   drowned-room    a hall whose floor is under water, and a chain that lets it out for a while (DrownedPlan.cs)
//   watchers        six hooded figures that move only while nobody looks at them, and a chest at the far end (WatcherPlan.cs)

namespace Game.Content;

public static partial class Structures
{
    static StructureKind[] HallSites() =>
    [
        new()
        {
            Name = "watchers", Title = "Hall of the watchers", Form = StructureForm.Stamp, Turns = false, Small = true, Sites = InBothLands(1, 28),
            Legend =
            [
                new() { Letter = 'H', Ground = "hall-paving", Wall = "castle-wall" }, new() { Letter = 'v', Ground = "hall-paving" }, new() { Letter = 'x', Ground = "hall-paving-broken" },
                new() { Letter = 'I', Ground = "hall-paving", Object = "temple-pillar" }, new() { Letter = 'B', Ground = "hall-paving", Object = "temple-pillar-broken" },
                new() { Letter = 's', Ground = "hall-paving", Object = "fallen-stone" }, new() { Letter = 'l', Ground = "hall-paving", Object = "temple-lamp" }, new() { Letter = 'p', Ground = "hall-paving", Object = "potsherds" },
                .. ChestOf('1', '2', "watchers", "hall-paving"),
            ],
            Rows = WatcherPlan.Rows, Moss = WatcherPlan.Moss,
        },
        new()
        {
            Name = "five-fires", Title = "Place of five fires", Form = StructureForm.Stamp, Turns = false, Small = true, Sites = InBothLands(1, 26),
            Legend =
            [
                new() { Letter = 'H', Ground = "hall-paving", Wall = "castle-wall" }, new() { Letter = 'v', Ground = "hall-paving" }, new() { Letter = 'x', Ground = "hall-paving-broken" },
                new() { Letter = 'I', Ground = "hall-paving", Object = "temple-pillar" }, new() { Letter = 'B', Ground = "hall-paving", Object = "temple-pillar-broken" }, new() { Letter = 's', Ground = "hall-paving", Object = "fallen-stone" },
            ],
            Rows = VigilPlan.Rows, Moss = VigilPlan.Moss, Sets = VigilPlan.Sets,
        },
        new()
        {
            Name = "yesterday", Title = "House of yesterday", Form = StructureForm.Stamp, Turns = false, Small = true, Sites = [new() { Biome = "mossdeep", InWorld = 1, OneIn = 34 }],
            Legend = [new() { Letter = 'H', Ground = "hall-paving", Wall = "castle-wall" }, new() { Letter = 'v', Ground = "hall-paving" }, new() { Letter = 'x', Ground = "hall-paving-broken" }],
            Rows = YesterdayPlan.Rows, Moss = YesterdayPlan.Moss, Sets = YesterdayPlan.Sets,
        },
        new()
        {
            Name = "drowned-room", Title = "Drowned room", Form = StructureForm.Stamp, Turns = false, Small = true, Sites = InBothLands(1, 30),
            Legend = [new() { Letter = 'H', Ground = "hall-paving", Wall = "castle-wall" }, new() { Letter = 'v', Ground = "hall-paving" }, new() { Letter = 'x', Ground = "hall-paving-broken" }],
            Rows = DrownedPlan.Rows, Moss = DrownedPlan.Moss, Sets = DrownedPlan.Sets,
        },
        new()
        {
            Name = "great-bell", Title = "The great bell", Form = StructureForm.Stamp, Small = true, Turns = false, Sites = InBothLands(1, 30),
            Legend =
            [
                new() { Letter = 'v', Ground = "hall-paving" }, new() { Letter = 'x', Ground = "hall-paving-broken" }, new() { Letter = 'I', Ground = "hall-paving", Object = "temple-pillar" }, new() { Letter = 'B', Ground = "hall-paving", Object = "temple-pillar-broken" },
            ],
            Rows = BellPlan.Rows, Moss = BellPlan.Moss, Sets = BellPlan.Sets,
        },
        new()
        {
            Name = "old-shell", Title = "Snoring hill", Form = StructureForm.Stamp, Turns = false, Small = true, Sites = [new() { Biome = "mossdeep", InWorld = 1, OneIn = 30 }],
            Rows = OldShellPlan.Rows, Sets = OldShellPlan.Sets,
        },
    ];
}
