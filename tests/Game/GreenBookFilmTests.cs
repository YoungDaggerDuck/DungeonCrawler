// Agnete's green book, filmed in the real window as it is played (decision 0158; tests/Support/Film.cs): what she asks for, each of the eight flowers won in its own way, the page they fill, a plant of each at home, and the vase on her table. Pictures go to
// build/shots/errands/agnete-film/<scene>/; in the suite it is only a few, and SANDBOX_FILM=1 makes it to be watched. HerbalTests holds what each wants; this is for the eye.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class GreenBookFilmTests
{
    const int TS = World.TS;

    static readonly Keys[] Ways = [Keys.D, Keys.A, Keys.S, Keys.W];

    // The four keys, as somebody holds them who wants to go some way.
    static void Goes(Hands h, double dx, double dy)
    {
        for (int k = 0; k < 4; k++)
            if (k switch { 0 => dx > 0.35, 1 => dx < -0.35, 2 => dy > 0.35, _ => dy < -0.35 }) h.Down(Ways[k]); else h.Up(Ways[k]);
    }

    /// <summary>Fights a creature as somebody does who has seen it before: away from it while it leaps, and at it while it lies there.</summary>
    static bool Duel(Hands h, Mob at, double atMost)
    {
        bool over = h.Until(() =>
        {
            if (!at.Alive) return true;
            Body me = h.Player.Body;
            double dx = at.Body.X - me.X, dy = at.Body.Y - me.Y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
            bool leaps = at.State == MobState.Attack;
            // Off to one side of where it will come down; else up to it, and round it a little.
            if (leaps && far < 62) Goes(h, -dx / far - dy / far * 0.7, -dy / far + dx / far * 0.7);
            else if (far > 32) Goes(h, dx / far, dy / far);
            else Goes(h, 0, 0);
            h.PointAt(at.Body.X / TS, (at.Body.Y - 8) / TS).Button(far < 44 && !(leaps && at.WindingUp));
            return false;
        }, atMost);
        Goes(h, 0, 0);
        h.Button(false);
        return over;
    }

    [GpuTest]
    public static void AgnetesLine(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), ["errands", "agnete-film"]) { Step = Film.Watched ? 2 : 60 };
        film.Cut();
        Hands h = film.Hands;
        GameSession s = h.Session;
        ErrandState line = s.Errands[ErrandLines.GreenBook];

        // What she has been looking for.
        TavernState st = ErrandFilmTests.At(h, 15, 26.5, 17.5);
        ErrandFilmTests.On(h, ErrandLines.GreenBook, "shy-one", false);
        ErrandFilmTests.Put(h, Folk.Agnete, ErrandFilmTests.Stool(2));
        h.Player.StandAt((st.X + 31.4) * TS, (st.Y + 12.2) * TS);
        h.For(0.5);
        film.Scene("01-the-green-book");
        h.For(1.2);
        ErrandFilmTests.WalkUp(h, Folk.Agnete, ErrandFilmTests.Stool(2));
        ErrandFilmTests.Answer(h, TavernAnswer.Errand, 3.2);
        ErrandFilmTests.Answer(h, TavernAnswer.On, 5);
        ErrandFilmTests.Answer(h, TavernAnswer.On, 5);
        ErrandFilmTests.Answer(h, TavernAnswer.Yes, 5);
        ErrandFilmTests.Answer(h, TavernAnswer.Bye, 3);
        h.For(1);
        film.Cut();
        s.Spawning.Quiet = true;
        ErrandFilmTests.Worn(h, Items.MossHood);
        for (int k = 0; k < Bag.Hotbar; k++) h.Player.Bag.Put(k, k switch { 0 => new ItemStack(Items.StonePick, 1), 1 => new ItemStack(Items.StoneSword, 1), 2 => new ItemStack(Items.Torch, 12), 3 => new ItemStack(Items.OldRod, 1), _ => default });

        // One that shuts for whoever walks.
        FlowerState f = FlowerLooksTests.Grow(h, "shy-one", 4.6, 1.5);
        h.Hold(Items.StonePick).PointAtScreen(1180, 90).For(5);
        film.Scene("02-shybell");
        h.For(1.6);
        h.WalkTo(f.X / TS + 0.4, f.Y / TS + 1.0, 4);
        h.For(4.4).Tap(Keys.E).For(3.4);
        film.Cut();
        Check.That(s.Errands.Ready(line), "It is in the book.");

        // One that opens where nothing burns.
        f = FlowerLooksTests.Grow(h, "afraid-of-lamps", 1.6, 0.4);
        h.Hold(Items.StonePick).PointAtScreen(1180, 90).For(3);
        film.Scene("03-nightlamp");
        h.For(1.4);
        (int fx, int fy) = ((int)(f.X / TS), (int)(f.Y / TS));
        for (int y = -8; y <= 8; y++)
            for (int x = -8; x <= 8; x++)
            {
                if (h.World.GetTile(TileLayer.Object, fx + x, fy + y) != Tiles.Torch) continue;
                (int tx, int ty) = (fx + x, fy + y);
                double dx = tx + 0.5 - h.Player.Body.X / TS, dy = ty + 0.5 - h.Player.Body.Y / TS, far = Math.Sqrt(dx * dx + dy * dy);
                if (far > 2.4) h.WalkTo(tx + 0.5 - dx / far * 1.9, ty + 0.5 - dy / far * 1.9, 3);
                h.PointAtTile(tx, ty).For(0.2).Button();
                h.Until(() => h.World.GetTile(TileLayer.Object, tx, ty) != Tiles.Torch, 3);
                h.Button(false).For(0.1);
            }
        h.PointAtScreen(1180, 90);
        (double byX, double byY) = FlowerLooksTests.By(h, f, 1.1, 0.3);
        h.WalkTo(byX, byY, 4);
        h.For(4.6).Tap(Keys.E).For(3.4);
        film.Cut();
        Check.That(s.Errands.Ready(line), "And that one.");

        // One that has to be set alight, and others come to be warm.
        f = FlowerLooksTests.Grow(h, "coal", 1.2, 0.2);
        h.Hold(Items.Torch).PointAtScreen(1180, 90).For(3);
        film.Scene("04-emberwort");
        h.For(1.2).Tap(Keys.E).For(1.4);
        h.Hold(Items.StoneSword);
        for (int round = 0; round < 10 && f.Act != FlowerAct.Ripe; round++)
            if (s.Mobs.All.Where(static m => m.Alive && m.Kind.Id == Creatures.EmberSlime).MinBy(m => Math.Abs(m.Body.X - h.Player.Body.X) + Math.Abs(m.Body.Y - h.Player.Body.Y)) is { } slime) Duel(h, slime, 4);
            else h.For(0.5);
        foreach (Mob mob in s.Mobs.All.ToArray()) if (mob.Kind.Id == Creatures.EmberSlime) Duel(h, mob, 4);
        h.Hold(Items.StonePick).PointAtScreen(1180, 90);
        h.WalkTo(f.X / TS + 0.3, f.Y / TS + 1.0, 4);
        h.For(0.6).Tap(Keys.E).For(3.4);
        film.Cut();
        Check.That(s.Errands.Ready(line), "And the third.");

        // One that only a line reaches.
        f = FlowerLooksTests.Grow(h, "star-on-the-water", 5);
        (int px, int py) = ((int)Math.Floor(f.X / TS), (int)Math.Floor(f.Y / TS));
        (int bx, int by) = Enumerable.Range(0, 225).Select(k => (px + k % 15 - 7, py + k / 15 - 7)).Where(p => !Body.Blocked(h.World, p.Item1, p.Item2) && h.World.IsOpen(p.Item1, p.Item2) && h.World.GetTile(TileLayer.Object, p.Item1, p.Item2) == Tiles.None && p.Item2 > py)
            .MinBy(p => Math.Abs((p.Item1 + 0.5) * TS - f.X) + Math.Abs((p.Item2 + 0.5) * TS - f.Y));
        h.Player.StandAt((bx + 0.5) * TS, (by + 0.5) * TS);
        h.Hold(Items.OldRod).PointAtScreen(1180, 90).For(2);
        film.Scene("05-skypad");
        h.For(1);
        AnglingFilmTests.Fish(h, (f.X, f.Y), leans: true);
        h.For(2.4);
        film.Cut();
        Check.That(s.Errands.Ready(line), "And the fourth.");

        // One that somebody wears.
        f = FlowerLooksTests.Grow(h, "queen", 7);
        h.Hold(Items.StoneSword).For(0.8);
        Mob queen = s.Mobs.All.First(static m => m.Kind.Id == Creatures.PetalQueen);
        h.Player.Bag.Add(Items.StoneSword, 1);
        film.Scene("06-the-queen");
        h.For(0.6);
        Duel(h, queen, Film.Watched ? 30 : 6);
        // (In the suite nobody watches her fall.)
        // (No blow lands on her while she is in the air.)
        h.Until(() => !queen.Alive || s.Fighting.Land(queen, new Hit(9999, 0, 0, h.Player)), 6);
        h.PointAtScreen(1180, 90).For(1.4);
        h.WalkTo(f.X / TS, f.Y / TS + 1.2, 6);
        h.For(0.5).Tap(Keys.E).For(3.2);
        foreach (Mob mob in s.Mobs.All.ToArray()) if (mob.Kind.Family == "slime") s.Mobs.LetGo(mob);
        film.Cut();
        Check.That(s.Errands.Ready(line), "And the fifth.");

        // One that runs away with its garden.
        f = FlowerLooksTests.Grow(h, "runaway-garden", 0, 5);
        h.Hold(Items.StonePick).PointAtScreen(1180, 90).For(2);
        film.Scene("07-the-garden-runs");
        h.For(0.8);
        h.WalkTo(f.X / TS + 1.6, f.Y / TS, 3);
        h.For(1.6);
        h.Until(() => f.Act == FlowerAct.Rests, 8);
        film.Cut();
        // (It does not see who comes from straight before it, or from straight behind.)
        bool Free(int side)
        {
            Body me = h.Player.Body;
            for (int k = 14; k <= 4 * TS; k += 2)
                if (me.Overlaps(h.World, f.X, f.Y + side * k - me.HalfH)) return false;
            return true;
        }
        // (With nobody near, it goes to and fro along its sand, until it is where one can come to it like that.)
        for (int k = 0; k < 90 && !Free(1) && !Free(-1); k++)
        {
            h.Player.StandAt((f.HomeX + f.HomeY) / 2, f.Y - 11 * TS);
            h.For(0.5);
        }
        int from = Free(1) ? 1 : -1;
        h.Player.StandAt(f.X, f.Y + from * 4 * TS);
        h.For(1);
        film.Scene("08-from-before");
        h.For(0.5);
        h.Until(() =>
        {
            double dx = f.X - h.Player.Body.X, dy = f.Y + from * 15 - h.Player.Body.Y - h.Player.Body.HalfH;
            Goes(h, Math.Abs(dx) > 4 ? Math.Sign(dx) : 0, Math.Abs(dy) > 4 ? Math.Sign(dy) : 0);
            return Math.Abs(dx) <= 4 && Math.Abs(dy) <= 4;
        }, 6);
        Goes(h, 0, 0);
        h.For(0.7).Tap(Keys.E).For(3.6);
        film.Cut();
        Check.That(s.Errands.Ready(line), "And the sixth.");

        // Four that sing, and want it sung back.
        f = FlowerLooksTests.Grow(h, "four-that-sing", 1.4);
        h.PointAtScreen(1180, 90).For(3);
        film.Scene("09-four-that-sing");
        h.For(0.8);
        void Touches(int lily)
        {
            (double lx, double ly) = Herbal.LilyAt(lily);
            h.PointAt((f.X + lx) / TS, (f.Y + ly - 14) / TS).For(0.24).Button().Frame().Button(false).For(0.12);
        }
        Touches(1);
        for (int k = 0; k < 60 && f.Act != FlowerAct.Ripe; k++)
        {
            if (!h.Until(() => f.Act is FlowerAct.Listens or FlowerAct.Ripe, 14) || f.Act == FlowerAct.Ripe) break;
            if (f.Heard == Herbal.NotesOf(f)) h.For(0.2);
            else Touches(f.Song >> (2 * f.Heard) & 3);
        }
        h.PointAtScreen(1180, 90).For(1.2).Tap(Keys.E).For(3.6);
        film.Cut();
        Check.That(s.Errands.Ready(line), "And the seventh.");

        // The last is in the rock, and has a heart.
        f = FlowerLooksTests.Grow(h, "heart-in-the-rock", 5);
        (int hx, int hy) = ((int)Math.Floor(f.X / TS), (int)Math.Floor((f.Y - 1) / TS));
        for (int y = 2; y <= 6; y++)
            for (int x = -2; x <= 2; x++) { h.World.SetTile(TileLayer.Wall, hx + x, hy + y, Tiles.None); h.World.SetTile(TileLayer.Object, hx + x, hy + y, Tiles.None); }
        h.World.SetTile(TileLayer.Object, hx - 2, hy + 4, Tiles.Torch);
        h.Player.StandAt(f.X, (hy + 5.5) * TS);
        h.Hold(Items.StonePick).For(2);
        film.Scene("10-a-heart-in-the-rock");
        h.For(3.4);
        for (int y = hy + 1; y >= hy; y--)
        {
            h.WalkTo(hx + 0.5, y + 1.9, 2);
            h.PointAtTile(hx, y).Button();
            int row = y;
            h.Until(() => !h.World.IsWall(hx, row), 12);
            h.Button(false);
        }
        h.PointAtScreen(1180, 90).For(0.7);
        h.WalkTo(f.X / TS, f.Y / TS + 1.0, 3);
        h.For(1).Tap(Keys.E).For(3.6);
        film.Cut();
        Check.That(s.Errands.Ready(line), "And that was the last page.");
        line.Step = line.Line.Errands.Length;

        // The page of it.
        h.Tap(Keys.M).For(0.2);
        h.ClickAt(h.Layout.BookTabs[(int)BookPage.Flowers]).For(0.3);
        film.Scene("11-eight-pages");
        foreach (int cell in (int[])[0, 2, 5, 7])
        {
            Rect at = h.Layout.FlowerCells[cell];
            h.PointAtScreen(at.X + at.W / 2.0, at.Y + at.H / 2.0).For(Film.Watched ? 1.3 : 0.1);
        }
        h.For(0.5);
        film.Cut();
        h.Tap(Keys.Escape).For(0.2);

        // One of each at home.
        h.Say("/go start").For(6);
        (hx, hy) = ((int)Math.Floor(h.Player.Body.X / TS), (int)Math.Floor(h.Player.Body.Y / TS));
        for (int y = -4; y <= 3; y++)
            for (int x = -6; x <= 6; x++)
            {
                h.World.SetTile(TileLayer.Object, hx + x, hy + y, Tiles.None);
                if (y > -4) h.World.SetTile(TileLayer.Wall, hx + x, hy + y, Tiles.None);
                h.World.SetTile(TileLayer.Floor, hx + x, hy + y, Tiles.OakFloor);
            }
        for (int k = 0; k < Flowers.All.Length; k++) h.World.SetTile(TileLayer.Object, hx - 5 + k + (k > 3 ? 3 : 0), hy - 3, (ushort)(Tiles.FirstPot + k));
        h.Player.StandAt((hx - 2) * TS, (hy + 1.4) * TS);
        h.For(3);
        film.Scene("12-at-home");
        h.For(0.6);
        h.WalkTo(hx - 0.5, hy + 0.2, 3);
        int lily = Flowers.All.ToArray().ToList().FindIndex(static q => q.Is == Flower.EchoLily);
        h.WalkTo(hx - 5 + lily + (lily > 3 ? 3 : 0) + 0.5, hy - 1.6, 4);
        h.For(0.4).Tap(Keys.E).For(2.6);
        film.Cut();

        // And what she did with hers.
        st = ErrandFilmTests.At(h, 19.5, 33.6, 14.6);
        ErrandFilmTests.Put(h, Folk.Agnete, ErrandFilmTests.Stool(3));
        h.For(2);
        film.Scene("13-the-vase");
        h.For(4);
        film.Cut();
    }
}
