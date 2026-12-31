// In through the layers of rock, played in the window (milestone 25, decisions 0180 to 0186): at a gate of home the stone pick rings off the rimstone, a copper one is made and opens it; then in through rimstone, slate and deeprock, each into one of its hollows and,
// where there is one, its rare room; the halls of white and rose marble; and a room dug in the sandstone beside an oasis. build/shots/layers/film/<scene>/; SANDBOX_FILM=1 and tools/film.sh for one to send.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class LayerFilmTests
{
    const int TS = World.TS;

    // The pointer in a corner of the window, where it aims at nothing.
    static void Idle(Hands h) => h.PointAtScreen(Hands.Width - 8, 10);

    static (int X, int Y) TileOf(Hands h) => ((int)Math.Floor(h.Player.Body.X / TS), (int)Math.Floor(h.Player.Body.Y / TS));

    static bool Free(World w, int x, int y) => !Body.Blocked(w, x, y) && !Tiles.NoFooting(w.GetTile(TileLayer.Ground, x, y));

    // By way of some places, or where one can stand nearest to each, at a walk's own pace.
    static void Go(Hands h, params (int X, int Y)[] by)
    {
        foreach ((int x, int y) in by)
        {
            (int X, int Y) to = Enumerable.Range(0, 121).Select(k => (X: x + k % 11 - 5, Y: y + k / 11 - 5)).Where(t => Free(h.World, t.X, t.Y)).MinBy(t => (t.X - x) * (t.X - x) + (t.Y - y) * (t.Y - y));
            if (Hands.WayTo(h.World, TileOf(h), (wx, wy) => (wx, wy) == to) is { } way) h.Follow(way, secondsATile: 5);
        }
    }

    // The nearest hollow of a kind to home that is not cut small.
    static Laid Hollow(Plan plan, string kind) => plan.Masses!.Nearest(plan.Structures.IndexOf(kind), 0, 0, 640)!.Laid(plan);

    // Before a hollow, in a short way dug toward its west side, the last tiles of rock still there: the row, and the first of them.
    static (int X, int Y) Before(Hands h, Laid laid, int thick)
    {
        World w = h.World;
        h.Session.Generation.EnsureAround((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
        for (int far = 0; far < laid.Height / 2; far++)
            foreach (int y in new[] { laid.Go.Y - far, laid.Go.Y + far })
            {
                int x = laid.Go.X;
                while (!w.IsWall(x, y) && x > laid.X - 2) x--;
                // Three tiles of floor behind it that one can walk onto, and rock before it.
                if (!Enumerable.Range(1, 3).All(k => Free(w, x + k, y)) || !Enumerable.Range(0, thick).All(k => w.IsWall(x - k, y) && w.IsWall(x - k, y - 1))) continue;
                for (int k = thick; k < thick + 6; k++)
                    for (int up = 0; up <= (k > thick ? 1 : 0); up++)
                    {
                        w.SetTile(TileLayer.Wall, x - k, y - up, Tiles.None);
                        w.SetTile(TileLayer.Object, x - k, y - up, Tiles.None);
                    }
                w.SetTile(TileLayer.Object, x - thick - 3, y - 1, Tiles.Torch);
                h.Player.StandAt((x - thick - 3 + 0.5) * TS, (y + 0.5) * TS);
                return (x - thick + 1, y);
            }
        for (int y = laid.Y - 2; y < laid.Y + laid.Height + 2; y++) Console.WriteLine(string.Concat(Enumerable.Range(laid.X - 6, laid.Width + 12).Select(x => (x, y) == laid.Go ? '@' : w.IsWall(x, y) ? '#' : Free(w, x, y) ? '.' : 'o')));
        throw new InvalidOperationException($"No way in to the hollow at {laid.Go}.");
    }

    // Digs so many tiles east of a place, in a row, one after another, walking after.
    static void DigEast(Hands h, (int X, int Y) from, int many)
    {
        for (int k = 0; k < many; k++)
        {
            (int x, int y) = (from.X + k, from.Y);
            h.WalkTo(x - 1 + 0.5, y + 0.5, 3);
            h.PointAtTile(x, y).For(0.1).Button();
            Check.That(h.Until(() => !h.World.IsWall(x, y), 9), $"The rock at ({x}, {y}) is dug out.");
            h.Button(false);
        }
        h.For(0.2);
    }

    static void PutTorch(Hands h, int x, int y)
    {
        for (int far = 0; far < 4; far++)
            for (int j = -far; j <= far; j++)
                for (int i = -far; i <= far; i++)
                {
                    if (!h.Session.Building.CanPlace(Tiles.Of(Tiles.Torch), x + i, y + j) || !Enumerable.Range(0, 4).Any(k => true)) continue;
                    h.Hold(Items.Torch).PointAtTile(x + i, y + j).For(0.15).Click();
                    Idle(h);
                    h.For(0.1);
                    return;
                }
    }

    static void Bagged(Hands h, params (ushort Item, int Many)[] held)
    {
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, i < held.Length ? new ItemStack(held[i].Item, held[i].Many) : ItemStack.Empty);
    }

    [GpuTest]
    public static void InThroughTheLayers(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(2), pointer: false, ["layers", "film"]) { Step = Film.Watched ? 2 : 60 };
        Hands h = film.Hands;
        World w = h.World;
        Plan plan = h.Session.Generation.Plan!;
        film.Cut();
        h.Session.Spawning.Quiet = true;
        Idle(h);

        // At a gate of home: the stone pick rings off its seal; a copper one is made at the workbench; and the way is open.
        Key gate = plan.Keys[0];
        h.Say($"/go {gate.Laid.Go.X} {gate.Laid.Go.Y}").For(1);
        List<(int X, int Y)> seal = [.. from y in Enumerable.Range(gate.Laid.Y, gate.Laid.Height) from x in Enumerable.Range(gate.Laid.X, gate.Laid.Width) where w.GetTile(TileLayer.Wall, x, y) == Tiles.RimstoneWall && gate.Laid.At(x, y) is { Wall: Tiles.RimstoneWall } select (x, y)];
        (int X, int Y) bar = seal.MinBy(s => (s.X - TileOf(h).X) * (s.X - TileOf(h).X) + (s.Y - TileOf(h).Y) * (s.Y - TileOf(h).Y));
        List<(int X, int Y)> beside = [.. from y in Enumerable.Range(bar.Y - 3, 7) from x in Enumerable.Range(bar.X - 3, 7) where Free(w, x, y) && Hands.WayTo(w, TileOf(h), (wx, wy) => (wx, wy) == (x, y)) != null orderby (x - bar.X) * (x - bar.X) + (y - bar.Y) * (y - bar.Y) select (x, y)];
        (int X, int Y) stand = beside[0];
        (int X, int Y) bench = beside.Last(b => Math.Abs(b.X - stand.X) + Math.Abs(b.Y - stand.Y) is 2 or 3);
        w.SetTile(TileLayer.Object, bench.X, bench.Y, Tiles.Workbench);
        Bagged(h, (Items.StonePick, 1), (Items.Torch, 40), (Items.CopperBar, 5), (Items.Wood, 12));
        h.Player.StandAt((stand.X + 0.5) * TS, (stand.Y + 0.5) * TS);
        h.For(12);
        film.Scene("01-a-pick-of-copper");
        h.For(0.5).Hold(Items.StonePick).PointAtTile(bar.X, bar.Y).For(0.3).Button().For(1.5).Button(false);
        Check.That(w.IsWall(bar.X, bar.Y), "A stone pick does nothing to the seal.");
        Idle(h);
        h.For(0.4).Tap(Keys.Tab).For(0.4);
        int copper = Recipes.Named("copper-pick")!.Id;
        for (int k = 0; k < 24 && !h.Layout.RecipeShown(copper); k++) h.PointAtScreen(h.Layout.RecipesPanel.CenterX, h.Layout.RecipesPanel.CenterY).Turn(-1).For(0.05);
        h.PointAtScreen(h.Layout.RecipeWells[copper].CenterX, h.Layout.RecipeWells[copper].CenterY).For(0.8).ClickAt(h.Layout.RecipeWells[copper]).For(0.8).Tap(Keys.Tab);
        Idle(h);
        Check.Equal(1, h.Player.Bag.CountOf(Items.CopperPick), "A copper pick is made.");
        h.For(0.3).Hold(Items.CopperPick).PointAtTile(bar.X, bar.Y).For(0.2).Button();
        Check.That(h.Until(() => !w.IsWall(bar.X, bar.Y), 9), "And opens the seal.");
        h.Button(false);
        Idle(h);
        h.For(0.9);

        // In through each layer of the rock, into a hollow of it.
        foreach ((string scene, string kind, ushort pick, (int X, int Y)[] by) in new (string, string, ushort, (int, int)[])[]
        {
            ("02-rimstone", "rimstone-pools", Items.CopperPick, [(2, -2), (6, 1), (3, 4)]),
            ("03-slate", "slate-hollow", Items.BronzePick, [(2, -1), (6, -2), (7, 3), (2, 4)]),
            ("04-deeprock", "deeprock-hollow", Items.IronPick, [(2, 1), (6, -2), (7, 3), (3, 3)]),
        })
        {
            film.Cut();
            Laid laid = Hollow(plan, kind);
            h.Say($"/go {laid.Go.X} {laid.Go.Y}").For(0.2);
            (int X, int Y) rock = Before(h, laid, 2);
            Bagged(h, (pick, 1), (Items.Torch, 40));
            Idle(h);
            h.For(12).Hold(pick);
            film.Scene(scene);
            h.For(0.6);
            DigEast(h, rock, 2);
            Idle(h);
            foreach ((int dx, int dy) in by.Take(2)) Go(h, (rock.X + 1 + dx, rock.Y + dy));
            PutTorch(h, TileOf(h).X + 1, TileOf(h).Y);
            foreach ((int dx, int dy) in by.Skip(2)) Go(h, (rock.X + 1 + dx, rock.Y + dy));
            h.For(1.2);
        }

        // The rare rooms, and the marble: a walk through each.
        foreach ((string scene, string kind, bool torch) in new[] { ("05-the-stone-forest", "stone-forest", true), ("06-the-stone-garden", "stone-garden", true), ("07-white-marble", "white-marble-hall", false), ("08-rose-marble", "rose-marble-hall", false) })
        {
            film.Cut();
            Laid laid = Hollow(plan, kind);
            h.Session.Generation.EnsureAround((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
            (int X, int Y) at = laid.Go;
            (int X, int Y) west = Enumerable.Range(0, 12).Select(k => (X: at.X - k, at.Y)).TakeWhile(t => Free(w, t.X, t.Y)).Last();
            h.Player.StandAt((west.X + 0.5) * TS, (west.Y + 0.5) * TS);
            Bagged(h, (Items.Torch, 40));
            Idle(h);
            h.For(12);
            film.Scene(scene);
            h.For(0.4);
            Go(h, (at.X - 2, at.Y - 2));
            if (torch) PutTorch(h, TileOf(h).X + 1, TileOf(h).Y);
            Go(h, (at.X + 3, at.Y - 1), (at.X + 6, at.Y + 2));
            if (torch) PutTorch(h, TileOf(h).X - 1, TileOf(h).Y);
            Go(h, (at.X + 2, at.Y + 4), (at.X - 1, at.Y + 2));
            h.For(1.2);
        }

        // By the oasis: a room of one's own in the sandstone.
        film.Cut();
        int skywell = plan.Structures.IndexOf("skywell");
        Laid oasis = plan.PlacedIn(-420, -420, 420, 420).Where(l => l.Kind == skywell).MinBy(l => l.Go.X * l.Go.X + l.Go.Y * l.Go.Y)!;
        h.Session.Generation.EnsureAround((oasis.Go.X + 0.5) * TS, (oasis.Go.Y + 0.5) * TS);
        // Where a wall of three tiles of sandstone faces the sand from the north.
        (int X, int Y) face = (from y in Enumerable.Range(oasis.Y - 1, oasis.Height / 2) from x in Enumerable.Range(oasis.X + 6, oasis.Width - 12)
            where Enumerable.Range(-1, 3).All(k => Enumerable.Range(0, 5).All(up => w.GetTile(TileLayer.Wall, x + k, y - up) == Tiles.SandstoneWall) && Free(w, x + k, y + 1) && Free(w, x + k, y + 2) && Tiles.IsSky[w.GetTile(TileLayer.Ground, x + k, y + 2)])
            orderby Math.Abs(x - oasis.Go.X) select (x, y)).First();
        for (int y = face.Y - 3; y < face.Y - 1; y++)
            for (int x = face.X - 2; x <= face.X + 2; x++) w.SetTile(TileLayer.Wall, x, y, Tiles.None);
        h.Player.StandAt((face.X + 0.5) * TS, (face.Y + 3.5) * TS);
        Bagged(h, (Items.StonePick, 1), (Items.Torch, 40));
        Idle(h);
        h.For(12);
        film.Scene("09-by-the-oasis");
        h.For(0.6).Hold(Items.StonePick).WalkTo(face.X + 0.5, face.Y + 1.5, 3);
        foreach (int y in new[] { face.Y, face.Y - 1 })
        {
            h.PointAtTile(face.X, y).For(0.1).Button();
            Check.That(h.Until(() => !w.IsWall(face.X, y), 9), "Sandstone is dug with a stone pick.");
            h.Button(false).WalkTo(face.X + 0.5, y + 0.5, 3);
        }
        Idle(h);
        Go(h, (face.X, face.Y - 2));
        PutTorch(h, face.X - 1, face.Y - 3);
        Go(h, (face.X + 1, face.Y - 2));
        h.For(0.8);
        Go(h, (face.X, face.Y + 3), (face.X + 2, face.Y + 5));
        h.For(1.4);
    }
}
