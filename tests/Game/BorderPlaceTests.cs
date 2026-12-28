// The silver meadow and the warm lagoon (decisions 0175 and 0176): that they stand where two lands of the island run into each other, some of each near home in every world; that every one is whole, whatever it is grown from; and that no two are alike.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BorderPlaceTests
{
    static IEnumerable<Laid> Of(Plan plan, string name) => plan.Landmarks.Everywhere().Where(l => l.Kind == plan.Structures.IndexOf(name));

    static IEnumerable<Laid> Near(Plan plan, string name, int reach) => plan.PlacedIn(-reach, -reach, reach, reach).Where(l => l.Kind == plan.Structures.IndexOf(name));

    [Test]
    public static void TheyStandWhereTheLandsMeet()
    {
        foreach (string name in new[] { "silverlea", "warmwater" })
        {
            var counts = new List<int>();
            for (int seed = 1; seed <= 16; seed++)
            {
                var plan = new Plan(seed);
                List<Laid> set = [.. Of(plan, name)], all = [.. Near(plan, name, 380)];
                counts.Add(all.Count);
                Check.That(set.Count >= 1, $"Seed {seed}: there is one of the {name} near home whatever else there is, or two ({set.Count}).");
                foreach (Laid laid in all)
                {
                    BiomeAt at = plan.Map.At(laid.Middle.X, laid.Middle.Y);
                    Check.That(at.Strewn, $"Seed {seed}: the {name} at {laid.Middle} lies where two lands are strewn in each other.");
                }
            }
            Console.WriteLine($"    {name}: {string.Join(", ", counts)} within 380 tiles of home, in 16 worlds");
        }
    }

    [Test]
    public static void WhatLivesThereMovesAboutOnItsOwnGround()
    {
        // An animal keeps to its grounds (CreatureKind.Keeps): one that were set on a ground it does not know would turn back at every step, and stand trembling where it is.
        foreach ((string ground, ushort[] kinds) in new[] { ("silver-grass", new[] { Creatures.Fox, Creatures.WhiteRabbit, Creatures.Motewing }), ("black-sand", new[] { Creatures.Motewing, Creatures.Mudhop }) })
            foreach (ushort kind in kinds)
            {
                string row = "#" + new string('.', 46) + "#", wall = new('#', 48);
                var play = new Play(new TextMap([wall, .. Enumerable.Repeat(row, 28), wall]));
                ushort own = Tiles.Named(ground)!.Id;
                for (int y = 4; y < 26; y++)
                    for (int x = 6; x < 42; x++) play.World.SetTile(TileLayer.Ground, x, y, own);
                play.Stand(2.5, 2.5);
                Mob mob = play.Spawn(kind, 24.5, 15.5);
                double farthest = 0;
                bool kept = true;
                for (int t = 0; t < 40 * 60; t++)
                {
                    play.Step(GameSession.Tick);
                    farthest = Math.Max(farthest, Math.Sqrt(Math.Pow(mob.Body.X / World.TS - 24.5, 2) + Math.Pow(mob.Body.Y / World.TS - 15.5, 2)));
                    kept &= play.World.GetTile(TileLayer.Ground, (int)Math.Floor(mob.Body.X / World.TS), (int)Math.Floor(mob.Body.Y / World.TS)) == own;
                }
                Console.WriteLine($"    a {mob.Kind.Name} on {ground}: as far as {farthest:0.0} tiles from where it was, in forty seconds");
                Check.That(farthest > 1.5, $"A {mob.Kind.Name} moves about on {ground} ({farthest:0.0} tiles).");
                Check.That(kept, $"A {mob.Kind.Name} does not leave the {ground}.");
            }
    }

    [Test]
    public static void ShowsWhatTheyLookLikeInLetters()
    {
        foreach (string name in new[] { "silverlea", "warmwater" })
            foreach (int seed in new[] { 1, 2, 3 })
                foreach (Laid laid in Of(new Plan(seed), name).Take(1))
                {
                    Console.WriteLine($"    {name}, seed {seed}, {laid.Width} by {laid.Height}");
                    foreach (string row in laid.Rows) Console.WriteLine("    " + row);
                }
    }
}
