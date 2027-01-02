// The sites that are halls of old stone, with something in them that has been there a long time (milestone 29, decisions 0219 and 0220; Structures.cs is the hub):
//
//   old-shell       a hollow with a hill in it that is none (OldShellPlan.cs)
//   drowned-room    a hall whose floor is under water, and a chain that lets it out for a while (DrownedPlan.cs)

namespace Game.Content;

public static partial class Structures
{
    static StructureKind[] HallSites() =>
    [
        new()
        {
            Name = "drowned-room", Title = "Drowned room", Form = StructureForm.Stamp, Turns = false, Small = true, Sites = InBothLands(1, 30),
            Legend = [new() { Letter = 'H', Ground = "hall-paving", Wall = "castle-wall" }, new() { Letter = 'v', Ground = "hall-paving" }, new() { Letter = 'x', Ground = "hall-paving-broken" }],
            Rows = DrownedPlan.Rows, Moss = DrownedPlan.Moss, Sets = DrownedPlan.Sets,
        },
        new()
        {
            Name = "old-shell", Title = "Snoring hill", Form = StructureForm.Stamp, Turns = false, Small = true, Sites = [new() { Biome = "mossdeep", InWorld = 1, OneIn = 30 }],
            Rows = OldShellPlan.Rows, Sets = OldShellPlan.Sets,
        },
    ];
}
