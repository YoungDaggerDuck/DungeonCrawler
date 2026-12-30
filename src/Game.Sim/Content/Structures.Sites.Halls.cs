// The sites that are halls of old stone, with something in them that has been there a long time (milestone 29, decisions 0219 and 0220; Structures.cs is the hub):
//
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
                new() { Letter = 'H', Ground = "old-paving", Wall = "castle-wall" }, new() { Letter = 'v', Ground = "old-paving" }, new() { Letter = 'x', Ground = "old-paving-broken" },
                new() { Letter = 'I', Ground = "old-paving", Object = "temple-pillar" }, new() { Letter = 'B', Ground = "old-paving", Object = "temple-pillar-broken" },
                new() { Letter = 's', Ground = "old-paving", Object = "fallen-stone" }, new() { Letter = 'l', Ground = "old-paving", Object = "temple-lamp" }, new() { Letter = 'p', Ground = "old-paving", Object = "potsherds" },
                .. ChestOf('1', '2', "watchers", "old-paving"),
            ],
            Rows = WatcherPlan.Rows, Moss = WatcherPlan.Moss,
        },
    ];
}
