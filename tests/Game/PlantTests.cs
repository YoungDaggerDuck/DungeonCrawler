// The plant (decision 0067), by the game's own table: moss planted on earth or loam is a sprout, then a clump, then a
// glowcap, each in its time, and is refused on any other ground; a glowcap gives one or two moss, and moss taken up
// before it is grown gives back what was planted. And a garden of sixty glowcaps in the first area is felt as mossdeep
// (decision 0060), so a player can make a place feel like another.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class PlantTests
{
    // Earth, a row of loam, and a row of stone, rimstone and ash, the player at '@'.
    static readonly TextMap Beds = new(
        "eeeeeeeeeeeeeeeeeeee",
        "e@.................e",
        "e..................e",
        "ejjjjjjjjjjjjjjjjjje",
        "e,,,,,,;;;;;;hhhhhhe",
        "eeeeeeeeeeeeeeeeeeee");

    [Test]
    public static void MossPlantedOnSoftGroundGrowsIntoAGlowcap()
    {
        var play = new Play(Beds).Give(Items.Moss, 5).Hold(Items.Moss);
        TileKind sprout = Tiles.Of(Tiles.MossSprout);
        Check.That(Items.Of(Items.Moss).Places == "moss-sprout" && sprout.Flat && !sprout.Blocks && !Tiles.Of(Tiles.MossClump).Blocks, "Moss is planted as a sprout that lies flat; nothing of the plant blocks.");

        // The player plants one by hand.
        play.Stand(2.5, 1.5).PointAt(3, 2).Use().Step(0.1).Use(false);
        Check.That(play.World.GetTile(TileLayer.Object, 3, 2) == Tiles.MossSprout && play.Player.Bag.CountOf(Items.Moss) == 4, "Moss held and used on earth is planted, and taken from the bag.");
        play.Stand(3.5, 3.5).PointAt(3, 4).Use().Step(0.5).Use(false);
        Check.That(play.World.GetTile(TileLayer.Object, 3, 4) == Tiles.None && play.Player.Bag.CountOf(Items.Moss) == 4, "On stone it is not.");
        foreach ((char letter, string ground) in new[] { (',', "stone"), (';', "rimstone"), ('h', "ash") })
            foreach ((int x, int y) in Beds.Marks(letter))
                Check.That(!play.Session.Building.CanPlace(sprout, x, y), $"Moss is never planted on {ground}.");

        // A bed of earth and one of loam, planted at once; when each grew, by place.
        var planted = new List<(int X, int Y)>();
        foreach ((int x, int y) in Beds.Marks('.').Where(p => p.Y == 2 && p.X != 3).Concat(Beds.Marks('j')))
        {
            Check.That(play.Session.Building.Place(sprout, x, y), $"Moss is planted on {Tiles.Of(play.World.GetTile(TileLayer.Ground, x, y)).Name} at ({x}, {y}).");
            planted.Add((x, y));
        }
        long at = play.Session.TickNo;
        var clump = new Dictionary<(int, int), long>();
        var cap = new Dictionary<(int, int), long>();
        play.World.TileChanged += c =>
        {
            if (c.After == Tiles.MossClump) clump[(c.X, c.Y)] = play.Session.TickNo;
            if (c.After == Tiles.Glowcap) cap[(c.X, c.Y)] = play.Session.TickNo;
        };
        Check.That(play.StepUntil(() => planted.All(cap.ContainsKey), 9 * 60), "Within nine minutes every one is a glowcap.");
        long[] toClump = [.. planted.Select(p => clump[p] - at)], toCap = [.. planted.Select(p => cap[p] - at)];
        Check.That(toClump.All(t => t >= 2 * 3600 && t <= 3 * 3600), $"Each is a clump 2 to 3 minutes after it was planted: {toClump.Min() / 3600.0:0.00} to {toClump.Max() / 3600.0:0.00}.");
        Check.That(planted.All(p => cap[p] - clump[p] >= 3 * 3600 && cap[p] - clump[p] <= 5 * 3600), "And a glowcap 3 to 5 minutes after that.");
        Check.That(toCap.All(t => t >= 5 * 3600 && t <= 8 * 3600) && toCap.Max() - toCap.Min() > 3600,
            $"So a glowcap 5 to 8 minutes after it was planted, each in a time of its own: {toCap.Min() / 3600.0:0.0} to {toCap.Max() / 3600.0:0.0}.");
        int caps = play.Session.Census.Count(0, 0, Tiles.Glowcap) + play.Session.Census.Count(1, 0, Tiles.Glowcap);
        Check.That(caps >= planted.Count && caps == play.Session.Census.LightsIn(0, 0).Length + play.Session.Census.LightsIn(1, 0).Length,
            "Each glowcap grown gives light, as a glowcap does.");

        // A glowcap taken up gives one or two moss; a sprout taken up gives back the moss planted.
        var moss = new List<int>();
        foreach ((int x, int y) in planted)
        {
            int drops = play.Session.Drops.All.Count;
            Check.Equal(Strike.Broke, play.Session.Digging.Strike(x, y, 2), "A glowcap is taken up at a stroke.");
            Drop drop = play.Session.Drops.All[drops];
            Check.Equal(Items.Moss, drop.Item, "It gives moss.");
            moss.Add(drop.Count);
        }
        Check.That(moss.All(n => n is 1 or 2) && moss.Contains(1) && moss.Contains(2), $"One or two each: {moss.Count(n => n == 1)} gave one, {moss.Count(n => n == 2)} two.");
        Check.That(play.Session.Building.Place(sprout, 5, 2), "Moss is planted again where a glowcap was taken.");
        int before = play.Session.Drops.All.Count;
        play.Session.Digging.Strike(5, 2, 2);
        Check.That(play.Session.Drops.All.Count == before + 1 && play.Session.Drops.All[^1] is { Item: Items.Moss, Count: 1 }, "Taken up as a sprout, it gives back its moss.");
    }

    [Test]
    public static void AGardenOfGlowcapsIsFeltAsMossdeep()
    {
        GameSession s = NewGame.Start(1);
        s.Spawning.Quiet = true;
        int mossdeep = s.Rules.IndexOf("mossdeep"), hollows = s.Rules.IndexOf("hollows");
        (int sx, int sy) = (s.Generation.Plan!.Start.X, s.Generation.Plan.Start.Y);
        Check.Equal(hollows, s.Felt.At(sx, sy), "The start is felt as the clay hollows.");

        // Sixty moss planted on the earth round the start, within the chunks that are felt there.
        TileKind sprout = Tiles.Of(Tiles.MossSprout);
        var garden = new List<(int X, int Y)>();
        for (int r = 1; garden.Count < 60 && r < 16; r++)
            for (int y = sy - r; y <= sy + r && garden.Count < 60; y++)
                for (int x = sx - r; x <= sx + r && garden.Count < 60; x++)
                    if (Math.Max(Math.Abs(x - sx), Math.Abs(y - sy)) == r && s.Building.Place(sprout, x, y)) garden.Add((x, y));
        Check.Equal(60, garden.Count, "Sixty moss are planted round the start.");
        Check.Equal(hollows, s.Felt.At(sx, sy), "Sprouts are not glowcaps: the start is felt as the hollows still.");
        for (int i = 0; i < 9 * 60 * 60; i++) s.Step();
        Check.That(garden.All(p => s.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.Glowcap), "Nine minutes later all sixty are glowcaps.");
        Check.Equal(mossdeep, s.Felt.At(sx, sy), "And the start is felt as mossdeep: sixty glowcaps make it.");
        s.Digging.Strike(garden[^1].X, garden[^1].Y, 2);
        Check.Equal(hollows, s.Felt.At(sx, sy), "With one taken up, fifty-nine do not: it is the hollows again.");
    }
}
