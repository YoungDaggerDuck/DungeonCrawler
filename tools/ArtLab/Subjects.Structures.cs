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
    /// <summary>The structure screens of seed 1, with their names: the first of each kind in each biome it stands in.</summary>
    public static List<(string Name, PixelCanvas Picture)> Structures()
    {
        var art = new ArtLibrary();
        var plan = new Plan(1);
        var screens = new List<(string, PixelCanvas)>();
        var shown = new HashSet<(int Kind, int Biome)>();
        int far = plan.Rules.Zones[^1].Inner + 16;
        foreach (Laid laid in plan.PlacedIn(-far, -far, far, far))
        {
            if (!shown.Add((laid.Kind, laid.Biome))) continue;
            string name = $"{plan.Structures.All[laid.Kind].Kind.Title} in {plan.Rules.Biomes[laid.Biome].Kind.Title}, at ({laid.X}, {laid.Y})";
            (int x, int y) = laid.Middle;
            screens.Add((name, Under(Screen(plan, art, x, y), TorchLight)));
        }
        return screens;
    }
}
