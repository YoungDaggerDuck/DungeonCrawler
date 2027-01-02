// The structures as the game shows them (decisions 0052 to 0054), for the owner to judge: a screen of real cave
// round each structure a fresh plan of seed 1 places, painted by the overview's painter (Overview.Paint) and put under
// a torch, with what kind it is, the biome it is laid in and where. The hub is Subjects.cs; the sheet is written by
// Lab.Report.cs as structures.png.

using Engine.Graphics;
using Game.Art;
using Game.Gen;

namespace ArtLab;

public static partial class Subjects
{
    /// <summary>The structure screens of seed 1, and of seed 2 for what is missing there, with their names: the first of each kind in each biome it stands in.</summary>
    public static List<(string Name, PixelCanvas Picture)> Structures()
    {
        var art = new ArtLibrary();
        var screens = new List<(string, PixelCanvas)>();
        var shown = new HashSet<(int Kind, int Biome)>();
        int far = RoundHome + 16;
        // What does not stand round home in seed 1 is shown from seed 2: a place on a border lies in plots of either land, and one world may have it in one alone.
        // (And of the rooms in the masses of harder rock the nearest of each, however far out: decision 0182.)
        foreach (Plan plan in new[] { new Plan(1), new Plan(2) })
            foreach (Laid laid in plan.PlacedIn(-far, -far, far, far).Concat(plan.Structures.All.Where(r => r.InMass >= 0 && !shown.Contains((r.Index, r.InMass))).Select(r => plan.Masses!.Nearest(r.Index, 0, 0, 900)?.Laid(plan)).OfType<Laid>()))
                Add(plan, laid);
        // And what stands in a far land or on an isle alone: the one nearest that land's middle (decisions 0271 and 0272).
        foreach (Plan plan in new[] { new Plan(1), new Plan(2) })
            foreach (StructureRule rule in plan.Structures.All)
                foreach ((int biome, _, _) in rule.Sites)
                {
                    if (shown.Contains((rule.Index, biome)) || plan.Rules.Biomes[biome] is { OfPlaces: true } or { Zone: 0 }) continue;
                    Laid? near = null;
                    foreach ((int mx, int my) in plan.Map.MiddlesOf(biome))
                    {
                        long Off(Laid l) => (l.Go.X - (long)mx) * (l.Go.X - mx) + (l.Go.Y - (long)my) * (l.Go.Y - my);
                        near ??= plan.PlacedIn(mx - RoundHome, my - RoundHome, mx + RoundHome, my + RoundHome).Union(rule.OnIsle.Length > 0 ? plan.IsleMarks.Everywhere() : [])
                            .Where(l => l.Kind == rule.Index && l.Biome == biome).OrderBy(Off).FirstOrDefault();
                    }
                    if (near != null) Add(plan, near);
                }
        return screens;

        void Add(Plan plan, Laid laid)
        {
            if (!shown.Add((laid.Kind, laid.Biome))) return;
            string name = $"{plan.Structures.All[laid.Kind].Kind.Title} in {plan.Rules.Biomes[laid.Biome].Kind.Title}, at ({laid.X}, {laid.Y})";
            // A screen of the game, or larger where the structure is: it is shown whole, with the cave round it.
            (int x, int y) = laid.Middle;
            int wide = Math.Max(ScreenWide, laid.Width + 8), high = Math.Max(ScreenHigh, laid.Height + 6);
            screens.Add((name, Under(Screen(plan, art, x, y, wide, high), TorchLight)));
        }
    }
}
