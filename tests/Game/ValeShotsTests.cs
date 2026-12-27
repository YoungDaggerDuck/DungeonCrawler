// The island's valleys as the window shows them (decision 0165), for the owner to judge and for the lead to look at after any change to them: frames of the game itself where a gate's way opens into its valley, in
// a dell, in a gorge, in a dry valley, and where a valley comes down to the sea. They are saved to build/shots/vales/.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class ValeShotsTests
{
    [GpuTest]
    public static void TheValleysAsTheWindowShowsThem(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        h.Session.Spawning.Quiet = true;
        Plan plan = h.Session.Generation.Plan!;
        Vales vales = plan.Vales!;
        Island island = plan.Map.Island!;
        int reach = island.Reach, dry = h.Session.Rules.IndexOf("cinderways"), strand = h.Session.Rules.IndexOf("strand");
        for (int y = -reach; y <= reach; y += 128)
            for (int x = -reach; x <= reach; x += 128) vales.At(x, y);
        using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "vales"));
        int saved = 0;
        void Shot(string name, double x, double y)
        {
            h.Say($"/go {(int)Math.Floor(x)} {(int)Math.Floor(y)}").For(2.5);
            shots.Save(name, pointer: false);
            saved++;
        }

        // Where the first gate's way opens into its valley, and a little way down it.
        (int ex, int ey) = plan.Keys[0].End;
        IReadOnlyList<(double X, double Y, double Half)> gate = vales.Walked.First(w => Math.Abs(w[0].X - ex - 0.5) < 0.01 && Math.Abs(w[0].Y - ey - 0.5) < 0.01);
        Shot("01-out-of-the-gate", gate[1].X, gate[1].Y);
        Shot("02-down-the-valley", gate[Math.Min(8, gate.Count - 1)].X, gate[Math.Min(8, gate.Count - 1)].Y);

        // The broadest dell and the narrowest gorge of the green valleys, a dry valley at its broadest, and where one comes down to the sea.
        (double X, double Y, double Half) dell = default, gorge = (0, 0, 99), wadi = default;
        (double X, double Y)? sea = null;
        foreach (IReadOnlyList<(double X, double Y, double Half)> line in vales.Walked)
        {
            for (int k = 3; k < line.Count - 3; k++)
            {
                bool sand = plan.Map.At((int)Math.Floor(line[k].X), (int)Math.Floor(line[k].Y)).Biome == dry;
                if (sand && line[k].Half > wadi.Half) wadi = line[k];
                if (!sand && line[k].Half > dell.Half) dell = line[k];
                if (!sand && line[k].Half < gorge.Half) gorge = line[k];
            }
            (double lx, double ly, _) = line[^1];
            if (sea == null && !island.Home((int)lx, (int)ly) && island.Shore((int)Math.Floor(lx), (int)Math.Floor(ly)) is > 0 and < 14 && island.Beach((int)Math.Floor(lx), (int)Math.Floor(ly)) > 4) sea = (line[^2].X, line[^2].Y);
        }
        Shot("03-a-dell", dell.X, dell.Y);
        Shot("04-a-gorge", gorge.X, gorge.Y);
        if (wadi.Half > 0) Shot("05-a-dry-valley", wadi.X, wadi.Y);
        if (sea is var (sx, sy)) Shot("06-down-to-the-sea", sx, sy);
        Check.That(saved >= 5, $"The valleys of seed 1 were found and shown ({saved} frames).");
    }
}
