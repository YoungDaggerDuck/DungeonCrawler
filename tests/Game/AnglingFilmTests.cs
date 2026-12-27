// Fishing, filmed in the real window (decision 0157; tests/Support/Film.cs): a pool in the grass, a leaping fish at a skywell, the dark pond at night, and Grandfather. Pictures go to build/shots/fishing/film/<scene>/. In the suite it is only a few; SANDBOX_FILM=1 films all of it, with its sound.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class AnglingFilmTests
{
    const int TS = World.TS;

    /// <summary>Stands the player at a bank of the water nearest to them, on a side of it (0, −1 for one who looks north), with as much of it before them as there is anywhere, and gives back where to throw, in the world's art pixels.</summary>
    public static (double X, double Y) AtTheBank(Hands h, FishWater water, int wayX = 0, int wayY = -1, int round = 40)
    {
        World world = h.World;
        int px = (int)Math.Floor(h.Player.Body.X / TS), py = (int)Math.Floor(h.Player.Body.Y / TS);
        FishWater At(int x, int y) => h.Session.Angling.WaterAt((x + 0.5) * TS, (y + 0.5) * TS);
        (int X, int Y, int Much) best = (0, 0, -1);
        for (int y = py - round; y <= py + round; y++)
            for (int x = px - round; x <= px + round; x++)
            {
                if (world.ChunkAt(x, y) == null || !world.IsOpen(x, y) || world.GetTile(TileLayer.Object, x, y) != Tiles.None || At(x + wayX, y + wayY) != water) continue;
                int much = 0;
                for (int j = 1; j <= 5; j++)
                    for (int i = -3; i <= 3; i++) much += At(x + j * wayX + i * wayY, y + j * wayY + i * wayX) == water ? 1 : 0;
                if (much > best.Much) best = (x, y, much);
            }
        Check.That(best.Much > 4, $"There is {water} water to stand at.");
        h.Player.StandAt((best.X + 0.5) * TS + 2 * wayX, (best.Y + 0.5) * TS + 2 * wayY);
        h.For(0.4);
        for (int far = 5; far >= 1; far--)
            if (h.Session.Angling.Wet((best.X + 0.5 + far * wayX) * TS, (best.Y + 0.5 + far * wayY) * TS)) return ((best.X + 0.5 + far * wayX) * TS, (best.Y + 0.5 + far * wayY) * TS);
        throw new InvalidOperationException("No water to throw into.");
    }

    /// <summary>The first world whose nearest meadow has a pool to fish in.</summary>
    public static int WithAPool() => Enumerable.Range(1, 40).First(seed =>
    {
        var plan = new Plan(seed);
        int meadow = plan.Structures.IndexOf("meadow");
        Laid? near = plan.PlacedIn(-320, -320, 320, 320).Where(l => l.Kind == meadow).MinBy(l => (long)l.Go.X * l.Go.X + (long)l.Go.Y * l.Go.Y);
        return near?.Rows.Sum(row => row.Count(letter => letter == 'w')) >= 30;
    });

    /// <summary>One throw with the mouse, until the line is in again and what was caught is put away.</summary>
    public static void Fish(Hands h, (double X, double Y) at, double notices = 0.26, bool leans = false, Action<Hands>? each = null)
    {
        var hand = new Angler(h.Session, notices, leans);
        h.PointAt(at.X / TS, at.Y / TS).For(0.5);
        h.Button().Frame();
        h.Button(false).Frame();
        for (int k = 0; k < 60 * 100 && h.Session.Angling.State != null; k++)
        {
            Angler.Wish wish = hand.Next();
            h.Button(wish.Hold);
            Keys? key = wish.X > 0.4 ? Keys.D : wish.X < -0.4 ? Keys.A : wish.Y > 0.4 ? Keys.S : wish.Y < -0.4 ? Keys.W : null;
            foreach (Keys k2 in (Keys[])[Keys.A, Keys.D, Keys.S, Keys.W])
                if (k2 == key) h.Down(k2); else h.Up(k2);
            h.Frame();
            each?.Invoke(h);
        }
        h.Button(false).Up(Keys.A, Keys.D, Keys.S, Keys.W).For(0.3);
        h.Until(() => h.Session.Giving.Now == null, 4);
    }

    /// <summary>What will come next is a fish of one kind, so long.</summary>
    static void Next(Hands h, string fish, double long_, double soon = 2.6)
    {
        AnglingState st = h.Session.Angling.State!;
        (st.Fish, st.Long, st.Thing, st.Next, st.Nibbles) = (Fishes.Named(fish), long_, Items.None, soon, 1);
    }

    /// <summary>A throw of which it is known what will bite.</summary>
    public static void Known(Hands h, (double X, double Y) at, string fish, double long_, bool leans = false)
    {
        bool set = false;
        Fish(h, at, leans: leans, each: hands =>
        {
            if (set || hands.Session.Angling.State is not { Act: AngleAct.Waits }) return;
            set = true;
            Next(hands, fish, long_);
        });
    }

    [GpuTest]
    public static void ALineInTheWater(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(WithAPool()), ["fishing", "film"]) { Step = Film.Watched ? 2 : 30 };
        film.Cut();
        Hands h = film.Hands;
        h.Say("/give old-rod").Say("/go meadow").For(4);
        (double X, double Y)? pool = null;
        foreach ((string place, FishWater water, string scene, string fish, double long_) in ((string, FishWater, string, string, double)[])
            [("meadow", FishWater.Pool, "01-meadow", "reed-perch", 24), ("skywell", FishWater.Spring, "02-skywell", "sunscale", 30), ("pond", FishWater.Still, "03-pond", "lampfish", 20), ("beach", FishWater.Sea, "04-beach", "little-sailor", 33)])
        {
            film.Cut();
            h.Say("/go " + place).For(5);
            pool = place switch { "beach" => AtTheBank(h, water, 0, 1), "skywell" => AtTheBank(h, water, 1, 0), "pond" => AtTheBank(h, water, -1, 0), _ => AtTheBank(h, water) };
            h.Hold(Items.OldRod).For(5);
            film.Scene(scene);
            h.For(1);
            Known(h, pool.Value, fish, long_);
            h.For(1);
            Check.That(h.Session.Angling.Caught(Fishes.Named(fish)!).Count == 1, $"The {fish} is caught.");
        }
    }

    [GpuTest]
    public static void AFishOverAFire(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), ["fishing", "fire"]) { Step = Film.Watched ? 2 : 12 };
        film.Cut();
        Hands h = film.Hands;
        ushort raw = Items.Named("sunscale")!.Id, done = Items.Named("grilled-sunscale")!.Id;
        h.Say("/give campfire").Say("/give sunscale 3").Say("/give reed-perch 2").For(1);
        int px = (int)Math.Floor(h.Player.Body.X / TS), py = (int)Math.Floor(h.Player.Body.Y / TS);
        h.Hold(Items.Campfire).PointAtTile(px + 1, py).Button().Frame().Button(false).For(0.3);
        Check.Equal(Tiles.Campfire, h.World.GetTile(TileLayer.Object, px + 1, py), "A campfire is set.");
        film.Scene("01");
        h.For(0.6);
        h.Hold(raw).PointAtTile(px + 1, py).Button().For(2 * Player.GrillTime + 0.3).Button(false).For(0.6);
        Check.Equal(3, h.Player.Bag.CountInSlots(done), "Three are done, one after the other.");
        h.Hold(done).For(0.4).Button().Frame().Button(false).For(1);
        Check.That(h.Player.Ate(MealKind.Strides), "Eaten, it does something.");
        h.For(0.5);
    }
}
