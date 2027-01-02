// Where goblins have come ashore (decision 0258, Gen/Landings.cs): that such a place lies on the strand and on nothing else, that generation keeps it bare, and that it is the same whoever asks first; and the camp that stands there: who lives in it, that it comes on the map, and what comes of tearing it down.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class LandingTests
{
    const int TS = World.TS;

    static List<Landing> All(Plan plan, bool backwards = false)
    {
        int n = plan.Map.Island!.Reach / Landings.Across + 1;
        IEnumerable<(int X, int Y)> squares = Enumerable.Range(-n, 2 * n + 1).SelectMany(y => Enumerable.Range(-n, 2 * n + 1).Select(x => (x, y)));
        return [.. (backwards ? squares.Reverse() : squares).Select(at => plan.Landings!.In(at.X, at.Y)).OfType<Landing>().OrderBy(l => l.Y).ThenBy(l => l.X)];
    }

    [Test]
    public static void TheyLieOnTheStrandAndOnNothingElse()
    {
        int many = 0;
        for (int seed = 1; seed <= 5; seed++)
        {
            var plan = new Plan(seed);
            List<Landing> all = All(plan);
            many += all.Count;
            Check.That(all.Count is >= 5 and <= 40, $"Seed {seed}: there are some, and not many: {all.Count}.");
            Check.That(all.SequenceEqual(All(new Plan(seed), backwards: true)), $"Seed {seed}: they are the same whichever is asked for first.");
            Check.That(all.All(a => all.All(b => a == b || Math.Pow(a.X + a.Layout.Wide / 2 - b.X - b.Layout.Wide / 2, 2) + Math.Pow(a.Y + a.Layout.High / 2 - b.Y - b.Layout.High / 2, 2) >= Landings.Apart * Landings.Apart)), $"Seed {seed}: no two of them lie beside each other.");
            ushort sand = plan.Rules.Biomes[plan.Rules.Zones.First(z => z.Kind.Island != null).Strand].Ground;
            foreach (Landing l in all.Take(6))
            {
                for (int y = 0; y < l.Layout.High; y++)
                    for (int x = 0; x < l.Layout.Wide; x++)
                    {
                        (ushort ground, ushort wall, ushort obj) = ChunkGen.Tile(plan, l.X + x, l.Y + y);
                        Check.That(ground == sand && wall == Tiles.None && obj == Tiles.None, $"Seed {seed}: at {l.X + x}, {l.Y + y} there is bare sand, and not {Tiles.Of(ground).Name}, {Tiles.Of(wall).Name}, {Tiles.Of(obj).Name}.");
                    }
                double far = plan.Map.Island!.Shore(l.X + l.Layout.Wide / 2, l.Y + l.Layout.High / 2);
                Check.That(far is > 3 and < 24, $"Seed {seed}: it lies {far:0.0} tiles from the water.");
                Check.That(plan.Landings!.At(l.X, l.Y) == l && plan.Landings.At(l.X - 1, l.Y) == null && plan.Landings.At(l.X + l.Layout.Wide, l.Y) == null, "And its tiles know it.");
            }
        }
        Console.WriteLine($"  over five worlds {many} places where goblins come ashore");
        Check.That(many > 30, $"Over five worlds there are {many}.");
    }

    // At the nearest of them, its people about; the player a little way off it, and out of their sight for so long as it takes to be made.
    static Camp Comes(GameSession s)
    {
        s.Spawning.Quiet = true;
        s.Step();
        s.Commands.Run("/time 12");
        s.Commands.Run("/go shore-camp");
        for (int k = 0; k < 4; k++) s.Step();
        return s.Camps.All.First(c => c.Layout.Ashore);
    }

    [Test]
    public static void GoblinsHaveComeAshore()
    {
        GameSession s = NewGame.Start(3);
        Camp c = Comes(s);
        Check.That(c.Lived && c.Folk == CampFolk.Goblins && c.Land == CampLand.Shore, "Goblins live there, and nobody else.");
        (c.Since, c.Stage, c.Alive) = (s.Tavern.Hours - 24 * 7, 0, 0);
        s.Commands.Run("/go start");
        for (int k = 0; k < 4; k++) s.Step();
        s.Commands.Run("/go shore-camp");
        for (int k = 0; k < 4; k++) s.Step();
        string who = string.Join(' ', s.Mobs.All.Where(m => m.Camp == c.Number).Select(m => m.Kind.Name).Order());
        Check.Equal("goblin-archer goblin-archer goblin-brute goblin-chief goblin-runt shore-goblin shore-goblin shore-goblin", who, "After a week all of these are there.");
        foreach (CampThing thing in c.Setting.Things)
            Check.Equal(Tiles.Named(thing.Tile)!.Id, s.World.GetTile(TileLayer.Object, c.X + thing.X, c.Y + thing.Y), $"And {thing.Tile} is at {thing.X}, {thing.Y}.");
        int own = Tiles.OwnOf(s.World.GetState(TileLayer.Object, c.X + c.Setting.Homes[0].X, c.Y + c.Setting.Homes[0].Y));
        Check.That(own % Tiles.HutCold >= Tiles.HutsOfHides + Tiles.HutsOfBasalt, "They live in half boats.");
        // On the map, once one has been in it.
        s.Player.StandAt((c.X + 5.5) * TS, (c.Y + 6.5) * TS);
        for (int k = 0; k < 20; k++)
        {
            s.Player.Health = s.Player.MaxHealth;
            s.Step();
        }
        Check.That(s.Chart.Places.Any(p => p.Name == c.Layout.Name && (p.X, p.Y) == (c.X, c.Y)) && s.Chart.Inside == Chart.Ashore, "It is on the map.");
        // Torn down, it is empty for some days; then they come ashore there again, or somewhere else on the strand, and never in a clearing.
        int inland = s.Camps.All.Count(k => k.Lived && !k.Layout.Ashore);
        foreach (Mob mob in s.Mobs.All.Where(m => m.Camp == c.Number)) mob.Health = 0;
        foreach (CampThing hut in c.Setting.Homes) s.World.SetTile(TileLayer.Object, c.X + hut.X, c.Y + hut.Y, Tiles.None);
        for (int k = 0; k < 70; k++) s.Step();
        Check.That(!c.Lived, "Without their huts they are gone.");
        s.Commands.Run("/go start");
        s.Commands.Run("/time 2d");
        for (int k = 0; k < 130; k++) s.Step();
        Check.That(!c.Lived, "Two days later nobody has come back there.");
        s.Commands.Run("/time 6d");
        for (int k = 0; k < 130; k++) s.Step();
        Check.That(s.Camps.All.Any(k => k.Lived && k.Layout.Ashore) && s.Camps.All.Count(k => k.Lived && !k.Layout.Ashore) == inland, "After a week they have come ashore again, and no clearing inland has changed hands for it.");
    }

    [Test]
    public static void ItIsSavedAsItStands() => SavedOn.Ends("A camp on the shore", 3, s =>
    {
        Camp c = Comes(s);
        s.Player.StandAt((c.X + 6.5) * TS, (c.Y + 9.5) * TS);
    }, (s, k) => s.Player.Health = s.Player.MaxHealth, 300);
}
