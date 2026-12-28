// The table of borders (decision 0173): what the place where two lands run into each other has of its own. A new one is a line here. Two lands with no line here lie strewn in each other all the same.

namespace Game.Content;

public static class Borders
{
    public static readonly BorderKind[] All =
    [
        // Mossdeep and the Cinderways: where the fire once ran up under the moss and stood still, basalt in columns (decision 0172; the owner, 27 December 2026: "that is 100% a go!").
        new()
        {
            Name = "stillfire", Damp = "mossdeep", Dry = "cinderways", Wall = "column-wall", Ground = "column-ground",
            Share = 0.27, Across = 88, Broad = 1.0, Paved = 0.62, Opens = 0.09,
            Loose =
            [
                // Stands over two tiles, hot where the ground is and cold where it is not; stubs; caps that give light; and ferns turned gold, by handfuls.
                new() { Object = "ember-stand", Ground = "column-ground", OneIn = 46, HeatFrom = 4 },
                new() { Object = "column-stand", Ground = "column-ground", OneIn = 46, HeatTo = 3 },
                new() { Object = "ember-stub", Ground = "column-ground", Where = LooseWhere.AwayFromWalls, OneIn = 80, HeatFrom = 4 },
                new() { Object = "column-stub", Ground = "column-ground", Where = LooseWhere.AwayFromWalls, OneIn = 70, HeatTo = 3 },
                new() { Object = "amber-caps", Where = LooseWhere.Anywhere, OneIn = 62 },
                new() { Object = "gold-fern", Where = LooseWhere.Anywhere, OneIn = 4, ClumpAcross = 4, ClumpOneIn = 9 },
                new() { Object = "gold-fern", Where = LooseWhere.Anywhere, OneIn = 90 },
            ],
        },
    ];
}
