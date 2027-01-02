// A film of coming home (decisions 0209 and 0210; HomeFilmTests.cs has the other), in a whole world: a small home set into the rock beside a passage of Mossdeep. The player goes to bed in it, and it is morning; out in the caves three beasts are more than they can take, and their bag stays where they fell; they wake in their bed, see on the map where it lies, and go and fetch it.
// In build/shots/home/falls/.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static partial class HomeFilmTests
{
    const int TS = World.TS;

    // A home of oak boards and timber, twelve tiles by eight with its walls, whose north-west corner is a tile; its door in the south wall so many tiles along. It gives back the tile before the door.
    static (int X, int Y) Home(World w, int x, int y, int door)
    {
        for (int j = 0; j < 8; j++)
            for (int i = 0; i < 12; i++)
            {
                bool rim = i is 0 or 11 || j is 0 or 7;
                w.SetTile(TileLayer.Object, x + i, y + j, Tiles.None);
                w.SetTile(TileLayer.Wall, x + i, y + j, rim ? Tiles.TimberWall : Tiles.None);
                w.SetTile(TileLayer.Ground, x + i, y + j, Tiles.Loam);
                if (!rim) w.SetTile(TileLayer.Floor, x + i, y + j, Tiles.OakFloor);
            }
        w.SetTile(TileLayer.Wall, x + door, y + 7, Tiles.None);
        w.SetTile(TileLayer.Floor, x + door, y + 7, Tiles.OakFloor);
        w.SetTile(TileLayer.Object, x + door, y + 7, Tiles.OakDoor);
        foreach ((int i, int j) in new[] { (1, 1), (10, 1), (1, 6), (10, 6) }) w.SetTile(TileLayer.Object, x + i, y + j, Tiles.Torch);
        BedTests.SetDown(w, Tiles.PatchworkBed, x + 2, y + 2);
        int Logo(string name) => Array.FindIndex(Logos.All, l => l.Name == name) + 1;
        HomeChestTests.SetDown(w, Tiles.OakChest, x + 5, y + 1, Logo("log"));
        HomeChestTests.SetDown(w, Tiles.Named("copper-chest")!.Id, x + 7, y + 1, Logo("bar"));
        w.SetTile(TileLayer.Object, x + 9, y + 4, Tiles.Workbench);
        return (x + door, y + 8);
    }

    [GpuTest]
    public static void WakingAtHome(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(2);
        using var film = new Film(renderer, session, false, ["home", "falls"]) { Step = Film.Watched ? Film.Every : 20 };
        Hands h = film.Hands;
        session.Spawning.Quiet = true;
        film.Cut();
        h.Say("/go mossdeep").For(12);
        World w = h.World;
        (int hx, int hy) = Site(w, (int)Math.Floor(h.Player.Body.X / TS), (int)Math.Floor(h.Player.Body.Y / TS));
        int door = Enumerable.Range(3, 6).First(d => !Body.Blocked(w, hx + d, hy + 8) && !Body.Blocked(w, hx + d, hy + 9));
        (int X, int Y) out_ = Home(w, hx, hy, door);
        Bag bag = h.Player.Bag;
        for (int i = 0; i < Bag.Slots; i++) bag.Put(i, ItemStack.Empty);
        bag.Put(0, new ItemStack(Items.IronPick, 1));
        bag.Put(1, new ItemStack(Items.StoneSword, 1));
        bag.Put(2, new ItemStack(Items.Torch, 24));

        // To bed, of an evening.
        while (session.Tavern.Hours % 24 < Tavern.DrowsyFrom) session.Step();
        (h.Player.Health, h.Player.Glow) = (60, 40);
        h.Player.StandAt((hx + 7.6) * TS, (hy + 5.2) * TS);
        h.Tap(Keys.D3).RestPointer().For(1);
        film.Scene("01-to-bed");
        h.For(0.5);
        Check.That(h.WalkTo(hx + 3.2, hy + 3.7), "They go over to their bed.");
        h.LetGo().For(0.3).Tap(Keys.E).For(6.2);
        Check.That(session.Rest is { Holds: false, Wakes: not null } && h.Player.Health == h.Player.MaxHealth, "They slept in it, and are whole.");

        // Out in the caves, with all they found.
        film.Cut();
        List<(int X, int Y)> way = Hands.WayTo(w, out_, (x, y) => x > out_.X + 26 && Roomy(w, x, y), 140)!;
        (string Item, int Count)[] found = [("copper-ore", 38), ("iron-ore", 21), ("coal", 26), ("ruby", 2), ("wood", 44), ("moss", 19), ("tin-ore", 17), ("sapphire", 1)];
        for (int i = 0; i < found.Length; i++) bag.Put(10 + i, new ItemStack(Items.Named(found[i].Item)!.Id, found[i].Count));
        (int X, int Y) end = way[^1], from = way[Math.Max(0, way.Count - 9)];
        Console.WriteLine($"  the way from the door is {way.Count} tiles, to {end}");
        // (They walk all of it, so that it is on their map.)
        h.Player.StandAt((out_.X + 0.5) * TS, (out_.Y + 0.5) * TS);
        Check.That(h.Tap(Keys.D2).Follow(way.GetRange(0, way.Count - 9)), "They walk out into the caves.");
        h.For(0.6);
        h.Player.Health = 30;
        film.Scene("02-falls");
        Mob[] three = [.. new[] { (5.5, 0.5), (4.5, 1.8), (6.5, 1.4) }.Select(at =>
        {
            // (Each on the nearest ground one can stand on, wherever there is rock.)
            (int mx, int my) = Nearest.Tile((int)Math.Floor(end.X + at.Item1), (int)Math.Floor(end.Y + at.Item2), 8, (a, b) => Roomy(w, a, b)) ?? end;
            return session.Mobs.Spawn(Creatures.Mossback, (mx + 0.5) * TS, (my + 0.5) * TS);
        })];
        h.Follow(way.GetRange(way.Count - 8, 8));
        bool fell = h.Until(() =>
        {
            Mob near = three.MinBy(m => (m.Alive ? 0 : 1e6) + Math.Abs(m.Body.X - h.Player.Body.X) + Math.Abs(m.Body.Y - h.Player.Body.Y))!;
            (double dx, double dy) = (near.Body.X - h.Player.Body.X, near.Body.Y - h.Player.Body.Y);
            double far = Math.Sqrt(dx * dx + dy * dy), push = far > 34 ? 0.8 : 0;
            h.LeftStick(dx / far * push, dy / far * push).PointAt(near.Body.X / TS, near.Body.Y / TS).Button(far < 60 && h.Frames % 90 < 30);
            return !h.Player.Alive;
        }, 14);
        h.LeftStick(0, 0).Button(false).RestPointer();
        Check.That(fell, "The three of them are more than anybody can take who has three hearts left.");
        h.Until(() => h.Player.DeadFor > Player.WakesAfter - 0.1, 6);
        Pack pack = session.Packs.All.Single();
        Check.Equal(found.Length, pack.Slots.Count(s => !s.IsEmpty), "All they found lies there.");

        // Awake at home, in bed; and the map.
        film.Scene("03-wakes");
        h.For(2.4);
        Check.That(Math.Abs(h.Player.Body.X / TS - hx - 3.2) < 0.6, "They wake beside their bed.");
        film.Scene("04-map");
        h.For(0.2).Tap(Keys.M).For(2.6).Tap(Keys.M).For(0.4);
        film.Cut();
        foreach (Mob mob in session.Mobs.All.ToList()) session.Mobs.LetGo(mob);
        h.For(1);

        // And back for it.
        h.Player.StandAt((from.X + 0.5) * TS, (from.Y + 0.5) * TS);
        h.Tap(Keys.D3).For(1);
        film.Scene("05-fetches");
        h.WalkTo(pack.X / TS - 1.3, pack.Y / TS + 0.2, 6);
        h.LetGo().For(0.5).Tap(Keys.E).For(2.6);
        Check.That(session.Packs.All.Count == 0 && Enumerable.Range(0, found.Length).All(i => bag[10 + i].Count == found[i].Count), "They have it all again, each thing where it was.");
        film.Cut();
    }

    // The nearest place for a house with open ground before its door and caves to the east of it, whatever generation has made of the land there.
    static (int X, int Y) Site(World w, int px, int py)
    {
        for (int r = 0; r <= 40; r += 4)
            for (int dy = -r; dy <= r; dy += 4)
                for (int dx = -r; dx <= r; dx += 4)
                {
                    if (Math.Max(Math.Abs(dx), Math.Abs(dy)) != r) continue;
                    (int x, int y) = (px + dx, py + dy);
                    int door = Enumerable.Range(3, 6).FirstOrDefault(d => !Body.Blocked(w, x + d, y + 8) && !Body.Blocked(w, x + d, y + 9), -1);
                    if (door < 0) continue;
                    (int X, int Y) before = (x + door, y + 8);
                    if (Hands.WayTo(w, before, (a, b) => a > before.X + 26 && Roomy(w, a, b), 140) is { Count: > 20 } way && way.TrueForAll(t => t.X < x - 1 || t.X > x + 12 || t.Y < y - 1 || t.Y > y + 7)) return (x, y);
                }
        throw new InvalidOperationException("There is a place for a house in the mossdeep.");
    }

    // A place with room about it.
    static bool Roomy(World w, int x, int y)
    {
        int open = 0;
        for (int j = -3; j <= 3; j++)
            for (int i = -4; i <= 4; i++) if (!Body.Blocked(w, x + i, y + j)) open++;
        return open >= 40;
    }
}
