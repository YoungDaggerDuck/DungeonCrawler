// The roof of the mother lode (Game.Sim's Sites.Roof.cs, decision 0231): its ore holds it up, and whoever takes too much of it has eight seconds.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class RoofTests
{
    const int TS = World.TS;

    static (GameSession S, Laid Room, (int X, int Y) Heart) Inside(int seed)
    {
        GameSession s = NewGame.Start(seed);
        Laid room = SiteLookTests.In(s.Generation.Plan!, Structures.MotherLode);
        s.Generation.EnsureAround(room.Middle.X * TS, room.Middle.Y * TS);
        s.Spawning.Quiet = true;
        (int X, int Y) heart = Sites.Heart(room);
        s.Player.StandAt((heart.X + 0.5) * TS, (heart.Y + 0.5) * TS);
        s.Player.MaxHealth = s.Player.Health = 4000;
        for (int k = 0; k < 6; k++) s.Step();
        return (s, room, heart);
    }

    // Takes the next lump of ore there is, whole or in part.
    static bool Take(GameSession s, Laid room)
    {
        for (int y = room.Y; y < room.Y + room.Height; y++)
            for (int x = room.X; x < room.X + room.Width; x++)
                if (Tiles.IsLump(s.World.GetTile(TileLayer.Object, x, y))) return s.Digging.Strike(x, y, 5000) == Strike.Broke;
        return false;
    }

    [Test]
    public static void ItGroansThenDropsThenGivesAndComesDown()
    {
        for (int seed = 1; seed <= 5; seed++)
        {
            (GameSession s, Laid room, (int X, int Y) heart) = Inside(seed);
            var told = new List<SiteMoment>();
            s.Sites.Told += (moment, _, _, _) => told.Add(moment);
            for (int k = 1; k <= Sites.GivesAt; k++)
            {
                Check.That(Take(s, room), $"seed {seed}: there is ore enough for {Sites.GivesAt} of them; {k} taken");
                Check.Equal(k >= Sites.GroansAt && k < Sites.GivesAt, told.Remove(SiteMoment.RoofGroans), $"seed {seed}: it groans or not after {k}");
                Check.Equal(k >= Sites.DropsAt && k < Sites.GivesAt, s.Sites.Falling.Count > 0, $"seed {seed}: stones come or not after {k}");
                for (int tick = 0; tick < 150 && k < Sites.GivesAt; tick++) s.Step();
            }
            Check.That(told.Contains(SiteMoment.RoofGives) && !told.Contains(SiteMoment.RoofFalls), $"seed {seed}: now it gives way");
            double was = s.Player.Health;
            for (int tick = 0; tick < 60 * (Sites.GivesFor + 0.1); tick++) s.Step();
            Check.That(told.Contains(SiteMoment.RoofFalls), $"seed {seed}: it is down");
            Check.That(s.Player.Health <= was - Sites.RoofHarm, $"seed {seed}: whoever stayed felt it");
            Check.That(Tiles.IsSky[s.World.GetTile(TileLayer.Ground, heart.X, heart.Y)], $"seed {seed}: over the middle of it is the sky");
            Check.That(!s.Player.Body.Overlaps(s.World, s.Player.Body.X, s.Player.Body.Y), $"seed {seed}: nobody stands in the rock");
            int open = 0, rock = 0, sky = 0;
            for (int y = room.Y; y < room.Y + room.Height; y++)
                for (int x = room.X; x < room.X + room.Width; x++)
                    if (room.Rows[y - room.Y][x - room.X] is not (Letters.Keep or 'R'))
                    {
                        if (s.World.GetTile(TileLayer.Wall, x, y) != Tiles.None) rock++;
                        else open++;
                        if (Tiles.IsSky[s.World.GetTile(TileLayer.Ground, x, y)]) sky++;
                    }
            Console.WriteLine($"  seed {seed}: {open} open, {sky} of them under the sky, {rock} of rock");
            Check.That(sky is >= 14 and <= 34 && rock > 0 && rock < 1.2 * open, $"seed {seed}: a hole in the roof and heaps round it: {sky} under the sky, {rock} of rock, {open} open");
            // And it stays as it is: nothing more comes down whatever one takes.
            told.Clear();
            while (Take(s, room)) s.Step();
            Check.That(s.Sites.Roofs.Count == 0 && told.Count == 0, $"seed {seed}: it does not come down twice");
        }
    }

    [Test]
    public static void AStoneIsSeenComingAndCanBeLeft()
    {
        (GameSession s, Laid room, _) = Inside(2);
        foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
        for (int k = 1; k < Sites.DropsAt; k++) Take(s, room);
        double was = s.Player.Health;
        Take(s, room);
        for (int tick = 0; tick < 20; tick++) s.Step();
        // Two steps aside, whichever way there is room.
        (int px, int py) = ((int)Math.Floor(s.Player.Body.X / TS), (int)Math.Floor(s.Player.Body.Y / TS));
        (int wx, int wy) = ((int, int)[])[(1, 0), (-1, 0), (0, 1), (0, -1)] is var ways && ways.First(w => Enumerable.Range(1, 3).All(k => Wayfinding.Open(s.World, px + k * w.Item1, py + k * w.Item2))) is var way ? way : default;
        s.Input = s.Input with { MoveX = wx, MoveY = wy };
        for (int tick = 0; tick < 24; tick++) s.Step();
        s.Input = s.Input with { MoveX = 0, MoveY = 0 };
        for (int tick = 0; tick < 60; tick++) s.Step();
        Check.Equal(was, s.Player.Health, "whoever walks on is not struck");
        Take(s, room);
        for (int tick = 0; tick < 90; tick++) s.Step();
        Check.That(s.Player.Health < was, "whoever stays is");
    }

    [Test]
    public static void ItIsKeptWhileItGives() => SavedOn.Ends("a roof that is giving way", 3, s =>
    {
        Laid room = SiteLookTests.In(s.Generation.Plan!, Structures.MotherLode);
        s.Generation.EnsureAround(room.Middle.X * TS, room.Middle.Y * TS);
        s.Spawning.Quiet = true;
        (int X, int Y) heart = Sites.Heart(room);
        s.Player.StandAt((heart.X + 0.5) * TS, (heart.Y + 0.5) * TS);
        for (int k = 0; k < Sites.GivesAt; k++) Take(s, room);
        for (int k = 0; k < 90; k++)
        {
            s.Player.Health = s.Player.MaxHealth;
            s.Step();
        }
        Check.That(s.Sites.Roofs.Any(r => r.Gives > 1) && s.Sites.Falling.Count > 0, "it gives way");
    }, (s, _) => (s.Spawning.Quiet, s.Player.Health) = (true, s.Player.MaxHealth), 700);
}
