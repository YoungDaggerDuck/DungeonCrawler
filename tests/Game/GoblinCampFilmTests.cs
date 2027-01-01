// The goblins' camps in the window (milestone 29, decision 0258), played as a player would, with the stick and the button alone (build/shots/sites/camps/<scene>/): walked into by day, with all of them about; the one in the tower shot down; come to at night, when they sleep in their huts; in the ash; and on the shore, in half boats, and what
// the chief's key opens. SANDBOX_FILM=1 for one to send, SANDBOX_SCENES=1,5 for some of them.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class GoblinCampFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void ByDayAndByNightInEachLand(Renderer2D renderer)
    {
        var v = new SiteFilmTests.Visit(renderer, 3, "sites", "camps");
        Hands h = v.H;
        GameSession s = v.Session;
        h.Say("/time 12").For(9);
        SiteFolkFilmTests.Dressed(h, "iron");
        if (v.Rolls("1"))
        {
            // Up the way in, by day: whoever is in the tower has seen them long before.
            Camp c = Grown(v, s.Camps.All.First(k => k.Shape == 0), 12);
            Outside(v, c, 4);
            v.Film.Scene("1-by-day");
            h.For(0.8);
            h.Follow(SiteFolkFilmTests.Way(s, c.X + c.Layout.WayIn.X, c.Y + c.Layout.WayIn.Y), secondsATile: 1.2);
            Fights(h, c, 110);
            Check.That(!Afoot(s, c).Any(), "All of them have fallen but whoever is up there.");
            h.For(0.8);
        }
        if (v.Rolls("2"))
        {
            // The tower itself, with a pick, while whoever is up there shoots down: it comes down with them.
            Camp c = Grown(v, s.Camps.All.First(k => k.Shape == 0), 12);
            CampThing tower = c.Setting.Tower!.Value;
            Stands(v, c, tower.X + 1, 24);
            foreach (Mob mob in Afoot(s, c).ToList()) s.Mobs.LetGo(mob);
            h.Player.StandAt((c.X + 8.6) * TS, (c.Y + 10.6) * TS);
            h.Hold(Items.IronPick).For(0.3);
            Whole(h);
            v.Film.Scene("2-the-tower");
            h.For(0.7);
            h.WalkTo(c.X + tower.X - 0.6, c.Y + tower.Y + 0.6, 5);
            h.PointAt(c.X + tower.X + 0.5, c.Y + tower.Y + 0.5).Button(true);
            h.Until(() => { Whole(h); return s.World.GetTile(TileLayer.Object, c.X + tower.X, c.Y + tower.Y) != Tiles.GoblinTower; }, 12);
            h.Button(false).For(0.4);
            h.Hold(Items.Arm(ArmKind.Sword, Metal.Iron));
            for (int k = 0; k < 60 * 4 && s.Mobs.All.Any(m => m.Camp == c.Number && m.Alive); k++)
            {
                Mob last = s.Mobs.All.First(m => m.Camp == c.Number && m.Alive);
                double dx = last.Body.X - h.Player.Body.X, dy = last.Body.Y - h.Player.Body.Y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
                h.LeftStick(far > 20 ? dx / far : 0, far > 20 ? dy / far : 0).PointAt(last.Body.X / TS, last.Body.Y / TS).Button(far < 30);
                h.Frame();
            }
            h.LeftStick(0, 0).Button(false).RestPointer().For(0.9);
        }
        if (v.Rolls("3"))
        {
            // At night: through the rock behind their huts, with a pick; from the far end of the clearing an arrow takes down the one who is awake, and the others sleep on; and a hut is broken with whoever is in it.
            Camp c = Grown(v, s.Camps.All.First(k => k.Shape == 0), 1);
            ushort bow = Items.Named("iron-bow")!.Id;
            h.Player.Bag.Put(6, new ItemStack(bow, 1));
            h.Player.Bag.Add(Items.Named("arrow")!.Id, 60);
            CampThing tower = c.Setting.Tower!.Value;
            s.Generation.EnsureAround(c.X * TS, (c.Y + 7) * TS);
            (int row, int west) = Enumerable.Range(6, 3).SelectMany(y => Enumerable.Range(2, 7).Select(x => (y, -x))).Where(at => s.World.IsOpen(c.X + at.Item2, c.Y + at.y) && s.World.IsOpen(c.X + at.Item2 - 1, c.Y + at.y)).MaxBy(at => at.Item2 * 10 - Math.Abs(at.y - 7));
            Stands(v, c, west + 0.5, row + 0.6);
            h.Hold(Items.IronPick).For(0.2);
            v.Film.Scene("3-by-night");
            h.For(0.7);
            for (int x = west + 1; x < 3; x++)
            {
                if (s.World.IsWall(c.X + x, c.Y + row))
                {
                    h.PointAtTile(c.X + x, c.Y + row).Button(true);
                    h.Until(() => !s.World.IsWall(c.X + x, c.Y + row), 6);
                    h.Button(false);
                }
                h.WalkTo(c.X + x + 0.5, c.Y + row + 0.6, 3);
            }
            h.Hold(bow).For(0.5);
            h.PointAt(c.X + tower.X + 1, c.Y + tower.Y - 1.6).Button(true);
            h.Until(() => !s.Mobs.All.Any(m => m.Camp == c.Number && m.Perched && m.Alive), 9);
            h.Button(false).For(2.4);
            CampThing hut = c.Setting.Homes[0];
            h.Hold(Items.IronPick);
            h.Follow(SiteFolkFilmTests.Way(s, c.X + hut.X + 1, c.Y + hut.Y + 2), secondsATile: 1.2);
            h.PointAt(c.X + hut.X + 1.0, c.Y + hut.Y + 0.4).Button(true);
            h.Until(() => { Whole(h); return s.World.GetTile(TileLayer.Object, c.X + hut.X, c.Y + hut.Y) != Tiles.GoblinHut; }, 12);
            h.Button(false).For(0.7);
            h.Hold(Items.Arm(ArmKind.Sword, Metal.Iron));
            Fights(h, c, 14);
            h.For(0.6);
        }
        if (v.Rolls("4"))
        {
            Camp c = Grown(v, s.Camps.All.First(k => k.Land == CampLand.Ash), 12);
            Outside(v, c, 5);
            v.Film.Scene("4-in-the-ash");
            h.For(0.6);
            h.Follow(SiteFolkFilmTests.Way(s, c.X + c.Layout.WayIn.X, c.Y + c.Layout.WayIn.Y), secondsATile: 1.2);
            Fights(h, c, 40);
            h.For(0.8);
        }
        if (v.Rolls("5"))
        {
            // Where they have come ashore; and their chest, with the key the chief had about it.
            v.Film.Cut();
            h.Say("/go shore-camp").For(1.6);
            Camp c = Grown(v, s.Camps.All.First(k => k.Layout.Ashore), 12);
            Stands(v, c, 6.5, 15.5);
            v.Film.Scene("5-on-the-shore");
            h.For(1.2);
            h.WalkTo(c.X + 6.5, c.Y + 11.5, 6);
            Fights(h, c, 45);
            h.For(0.6);
            Mob? up = s.Mobs.All.FirstOrDefault(m => m.Camp == c.Number && m.Perched);
            if (up != null) up.Health = 0;
            h.Player.Bag.Add(Items.GoblinKey, 1);
            (int chestX, int chestY) = c.Setting.Chest;
            h.Follow(SiteFolkFilmTests.Way(s, c.X + chestX, c.Y + chestY + 1), secondsATile: 1.2);
            h.PointAtTile(c.X + chestX, c.Y + chestY).For(0.2);
            h.Tap(Keys.E).For(3.4);
            h.RestPointer();
        }
        if (v.Rolls("6"))
        {
            // All of it in iron, and nobody mends anybody: first his folk, then the chief himself (decision 0263).
            Camp c = Grown(v, s.Camps.All.First(k => k.Shape == 0), 12);
            Outside(v, c, 2);
            v.Film.Scene("6-in-iron");
            h.For(0.6);
            h.Follow(SiteFolkFilmTests.Way(s, c.X + c.Layout.WayIn.X, c.Y + c.Layout.WayIn.Y), secondsATile: 1.2);
            Fights(h, c, 90, least: 0);
            Console.WriteLine($"  in iron: {h.Player.Health / Player.PerHeart:0.0} hearts left, {Afoot(s, c).Count()} of them on their feet");
            h.For(1.2);
        }
        if (v.Rolls("7"))
        {
            // And in copper.
            SiteFolkFilmTests.Dressed(h, "copper");
            Camp c = Grown(v, s.Camps.All.First(k => k.Shape == 0), 12);
            Outside(v, c, 2);
            v.Film.Scene("7-in-copper");
            h.For(0.6);
            h.Follow(SiteFolkFilmTests.Way(s, c.X + c.Layout.WayIn.X, c.Y + c.Layout.WayIn.Y), secondsATile: 1.2);
            Fights(h, c, 90, least: 0);
            Console.WriteLine($"  in copper: {h.Player.Health / Player.PerHeart:0.0} hearts left, {Afoot(s, c).Count()} of them on their feet");
            h.For(2.6);
        }
        if (v.Rolls("8"))
        {
            // The raven thieves in theirs, by somebody in iron (decision 0264): their captain leaves it to them first, and then he comes himself.
            SiteFolkFilmTests.Dressed(h, "iron");
            Camp c = Grown(v, s.Camps.All.First(k => k.Shape == 1), 12, CampFolk.Ravens);
            Outside(v, c, 2);
            v.Film.Scene("8-the-thieves");
            h.For(0.6);
            h.Follow(SiteFolkFilmTests.Way(s, c.X + c.Layout.WayIn.X, c.Y + c.Layout.WayIn.Y), secondsATile: 1.2);
            Fights(h, c, 90, least: 0);
            Console.WriteLine($"  the thieves, in iron: {h.Player.Health / Player.PerHeart:0.0} hearts left, {Afoot(s, c).Count()} of them on their feet");
            h.For(1.6);
        }
        v.Film.Cut();
    }

    static IEnumerable<Mob> Afoot(GameSession s, Camp c) => s.Mobs.All.Where(m => m.Camp == c.Number && m.Alive && !m.Perched);

    static void Whole(Hands h) => h.Player.Health = h.Player.MaxHealth;

    // A week old, at an hour, with all that belongs to it.
    static Camp Grown(SiteFilmTests.Visit v, Camp c, int hour, CampFolk folk = CampFolk.Goblins)
    {
        v.Film.Cut();
        v.H.Say("/go start").For(0.4);
        v.H.Say($"/time {hour}").For(0.4);
        (c.Folk, c.Since, c.Beaten, c.Stage, c.Alive) = (folk, v.Session.Tavern.Hours - 24 * 7, null, 0, 0);
        return c;
    }

    // The player at a place told from its corner, in tiles, and whole. Until then they wait far off in the rock, where nobody sees them, while the camp is set up and what they said to the console goes.
    static void Stands(SiteFilmTests.Visit v, Camp c, double x, double y)
    {
        Hands h = v.H;
        v.Session.Generation.EnsureAround((c.X + x) * TS, (c.Y + y) * TS);
        for (int k = 0; k < 60 * 12; k++)
        {
            Whole(h);
            h.Player.StandAt((c.X + x) * TS, (c.Y + y + (c.Layout.Ashore ? -30 : 24)) * TS);
            h.Frame();
        }
        h.Player.StandAt((c.X + x) * TS, (c.Y + y) * TS);
        h.For(0.1);
    }

    // The same on the way in, so many steps before one is there: as far out as one can walk in so many.
    static void Outside(SiteFilmTests.Visit v, Camp c, int steps)
    {
        GameSession s = v.Session;
        (int X, int Y) from = (c.X + c.Layout.WayIn.X, c.Y + c.Layout.WayIn.Y);
        s.Generation.EnsureAround((from.X + 0.5) * TS, (from.Y + 0.5) * TS);
        var far = new Dictionary<(int X, int Y), int> { [from] = 0 };
        var next = new Queue<(int X, int Y)>([from]);
        (int X, int Y) best = from;
        while (next.Count > 0)
        {
            (int X, int Y) at = next.Dequeue();
            if (far[at] > far[best]) best = at;
            if (far[at] == steps) break;
            foreach ((int dx, int dy) in new[] { (0, 1), (-1, 0), (1, 0), (0, -1) })
            {
                (int X, int Y) to = (at.X + dx, at.Y + dy);
                bool inside = to.X >= c.X && to.X < c.X + c.Layout.Wide && to.Y >= c.Y && to.Y < c.Y + c.Layout.High && c.Layout.Rows[to.Y - c.Y][to.X - c.X] == 'G';
                if (inside || far.ContainsKey(to) || !s.World.IsOpen(to.X, to.Y)) continue;
                far[to] = far[at] + 1;
                next.Enqueue(to);
            }
        }
        Stands(v, c, best.X - c.X + 0.5, best.Y - c.Y + 0.5);
    }

    // Fights with the stick and the button, by what can be seen, for as long as there is anybody of them on their feet.
    static void Fights(Hands h, Camp c, double atMost, double least = 45)
    {
        var who = new BeastFighter(0.22);
        GameSession s = h.Session;
        for (double t = 0; t < atMost && Afoot(s, c).Any() && h.Player.Alive; t += 1 / 60.0)
        {
            h.Player.Health = Math.Max(h.Player.Health, least);
            (double x, double y, double ax, double ay, bool strikes) = who.Tick(s, 1 / 60.0);
            // Round whatever stands in the way of whoever is nearest, and to them if nobody comes.
            Mob? first = Afoot(s, c).Where(m => !m.Inside).MinBy(m => Math.Abs(m.Body.X - s.Player.Body.X) + Math.Abs(m.Body.Y - s.Player.Body.Y));
            bool goes = first != null && !strikes && Math.Abs(first.Body.X - s.Player.Body.X) + Math.Abs(first.Body.Y - s.Player.Body.Y) > 2.6 * TS && x * (first.Body.X - s.Player.Body.X) + y * (first.Body.Y - s.Player.Body.Y) >= 0;
            if (goes && Afoot(s, c).Where(m => !m.Inside).MinBy(m => Math.Abs(m.Body.X - s.Player.Body.X) + Math.Abs(m.Body.Y - s.Player.Body.Y)) is { } next)
            {
                double half = s.Player.Body.HalfH;
                if (s.Wayfinding.Next((int)Math.Floor(s.Player.Body.X / TS), (int)Math.Floor((s.Player.Body.Y + half) / TS), (int)Math.Floor(next.Body.X / TS), (int)Math.Floor((next.Body.Y + next.Body.HalfH) / TS), out (int X, int Y) to))
                    (x, y) = ((to.X + 0.5) * TS - s.Player.Body.X, (to.Y + 0.5) * TS - s.Player.Body.Y);
                double n = Math.Max(1, Math.Sqrt(x * x + y * y));
                (x, y, ax, ay) = (x / n, y / n, next.Body.X, next.Body.Y);
            }
            h.LeftStick(x, y);
            h.PointAt(ax / TS, ay / TS);
            h.Button(strikes);
            h.Frame();
        }
        h.LeftStick(0, 0).Button(false).RestPointer();
    }
}
