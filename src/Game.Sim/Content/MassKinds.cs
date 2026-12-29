// What the masses of harder rock are made of (decision 0181): a table. A small one is rimstone through and through; a middling one has a heart of slate, a great one of deeprock. In a few there is marble where others have slate, so that one digs through rimstone and
// comes out in a shining hall (decision 0183): one white and one rose near home in every world, more of them farther out; and navy, the rarest, deep in a great one.
//
// The hollows in them are structures that stand in a mass (StructureSite.InMass), and Structures.Masses.cs has them.

namespace Game.Content;

public static class MassKinds
{
    public static readonly MassKind[] All =
    [
        new() { Name = "small-mass", From = 0, Layers = [new("rimstone-wall")] },
        new() { Name = "slate-mass", From = 20, Layers = [new("rimstone-wall", 0.30, 8, 12), new("slate-wall")] },
        new() { Name = "great-mass", From = 42, Layers = [new("rimstone-wall", 0.22, 10, 17), new("slate-wall", 0.30, 13, 24), new("deeprock-wall")] },
        new() { Name = "white-mass", Instead = "slate-mass", OneIn = 26, NearHome = 1, Heart = "white-marble-hall", Layers = [new("rimstone-wall", 0.22, 5, 8), new("white-marble-wall")] },
        new() { Name = "rose-mass", Instead = "slate-mass", OneIn = 26, NearHome = 1, Heart = "rose-marble-hall", Layers = [new("rimstone-wall", 0.22, 5, 8), new("rose-marble-wall")] },
        new() { Name = "navy-mass", Instead = "great-mass", OneIn = 12, Heart = "navy-marble-hall", Layers = [new("rimstone-wall", 0.18, 9, 14), new("slate-wall", 0.24, 10, 18), new("navy-marble-wall")] },
    ];
}
