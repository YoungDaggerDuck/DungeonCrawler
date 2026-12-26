// Agnete's green book from its first page to its last (decision 0158): each of the twelve errands is asked for and told at the tavern, and done out in the world in the way it wants to be done: a flower is won by its own trick and by nothing else. FlowerLooksTests.cs has how they look.

using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class HerbalTests
{
    const int TS = World.TS;

    [Test]
    public static void TheGreenBookIsFilled()
    {
        var play = new LinePlay(ErrandLines.GreenBook);
        Hands h = play.Hands;
        GameSession s = h.Session;
        Check.Equal(12, play.Line.Line.Errands.Length, "There are twelve.");
        Check.That(!h.Interface.Pages((int)BookPage.Flowers), "Before one has the book it has no page.");
        while (play.Line.Now is { } now)
        {
            play.Asked();
            Check.That(h.Interface.Pages((int)BookPage.Flowers), "It lies with the map.");
            foreach (RecipeKind recipe in Recipes.All.Where(static r => r.Learnt != null))
                Check.Equal(play.Line.Past(recipe.Learnt!.Value.Errand), s.Crafting.Known(recipe), $"How {recipe.Name} is made is known once {recipe.Learnt!.Value.Errand} is done, and not before.");
            switch (now.Kind)
            {
                case ErrandKind.Bring when now.Leads.Length == 0:
                    h.Player.Bag.Add(Items.Named(now.What)!.Id, now.Count);
                    break;
                case ErrandKind.Bring:
                    Finds(h, play.Line, now);
                    break;
                case ErrandKind.Deed when now.What == "letter":
                    Letter(h, play.Line);
                    break;
                default:
                    Wins(h, play.Line, now.Leads[0].Flower);
                    break;
            }
            play.Told();
        }
        Check.That(play.Line.Over && Flowers.All.ToArray().All(f => s.Herbal.Has(f.Is)), "All eight pages are full.");
        Check.That(Flowers.All.ToArray().All(f => play.Given.Contains("pot-" + f.Name)), "And there is one of each in a pot.");
        Check.That(play.Given.Contains("flower-wreath"), "And the wreath.");
    }

    // The player is where an errand leads to, and the world is made there.
    static void Go(Hands h, ErrandState line)
    {
        (int X, int Y, int Wide, int High) at = line.Places[0].At;
        Check.That(at.Wide > 0, $"{line.Now!.Name} leads somewhere.");
        double x = (at.X + at.Wide / 2.0) * TS, y = (at.Y + at.High / 2.0) * TS;
        h.Session.Generation.EnsureAround(x, y);
        h.Player.StandAt(x, y);
        h.For(0.5);
    }

    // Something that was put down there, far in: it is seen, and taken with E; and whoever loses it finds it there again.
    static void Finds(Hands h, ErrandState line, Errand now)
    {
        GameSession s = h.Session;
        Go(h, line);
        ushort thing = Items.Named(now.What)!.Id;
        Check.That(h.Until(() => line.Places[0].Spot != null, 3), $"{now.What} lies there.");
        for (int round = 0; round < 2; round++)
        {
            (int tx, int ty) = line.Places[0].Spot!.Value;
            h.Player.StandAt((tx + 0.5) * TS, (ty + 0.9) * TS);
            Check.That(h.Until(() => s.Wild.Chosen.Thing == WildThing.Found, 3), "One can take it.");
            h.Tap(Keys.E).For(3);
            Check.Equal(1, h.Player.Bag.CountInSlots(thing), "It is had.");
            Check.That(line.Places[0].Met && s.Errands.Ready(line), "And that is all of it.");
            if (round > 0) break;
            h.Player.Bag.TakeOut(thing, 1, h.Player.Slot);
            Check.That(h.Until(() => !line.Places[0].Met, 2), "Lost, it lies there again.");
        }
    }

    // The old man reads what is sixty years late, and pours tea without being asked.
    static void Letter(Hands h, ErrandState line)
    {
        GameSession s = h.Session;
        Go(h, line);
        Check.That(h.Until(() => s.Blushgrove.State != null, 3), "It is the Blushgrove.");
        GroveState st = s.Blushgrove.State!;
        (st.Told, st.Man, st.ManFrom, st.ManGone) = (true, GroveSeat.Counter, GroveSeat.Counter, 0);
        (double x, double y) = Blushgrove.ManAt(st);
        Check.That(s.Blushgrove.Use(new GroveUse(GroveSpot.Man, 0, x, y, 16, 30)), "One gives it to him.");
        Check.Equal(0, h.Player.Bag.CountInSlots(Items.OldLetter), "He has the letter.");
        Check.That(s.Errands.Ready(line), "And reads it.");
        Check.Equal(1, st.Tea, "He puts the kettle on, though nobody has brought any leaves.");
    }

    // Each in its own way, and first in one that will not do.
    static void Wins(Hands h, ErrandState line, Flower flower)
    {
        GameSession s = h.Session;
        Go(h, line);
        Check.That(h.Until(() => s.Herbal.Find(flower) is { Stands: true }, 5), $"{flower} grows there.");
        FlowerState f = s.Herbal.Find(flower)!;
        bool Offered() => s.Wild.Chosen is { Thing: WildThing.Flower } use && use.Index % 16 == (int)flower;
        // A lily is touched: E uses the nearest, so this is as a click on it.
        void Touches(int lily)
        {
            (double lx, double ly) = Herbal.LilyAt(lily);
            WildUse use = s.Wild.Pointed(f.X + lx, f.Y + ly - 14) ?? throw new InvalidOperationException($"Lily {lily} cannot be touched ({f.Act}).");
            Check.Equal((int)flower + 16 * lily, use.Index, "It is that one.");
            s.Wild.Use(use);
        }
        void Beside(double dx = 0, double dy = 14) => h.Player.StandAt(f.X + dx, f.Y - h.Player.Body.HalfH + dy);
        switch (flower)
        {
            case Flower.Shybell:
                Beside(40);
                h.Down(Keys.A).For(0.25).Up(Keys.A);
                Check.That(f.Open < 0.2 && !Offered(), "It shuts for whoever walks.");
                Beside();
                h.For(4);
                Check.That(f.Open >= 1 && Offered(), "It opens for whoever stands still.");
                break;
            case Flower.Nightlamp:
                h.For(1);
                Beside();
                h.For(0.4).Tap(Keys.E).For(0.3);
                Check.That(f.Open <= 0 && s.Herbal.Grows.Contains(f), "Something burns by it, and it stays shut.");
                int torches = 0;
                for (int y = -7; y <= 7; y++)
                    for (int x = -7; x <= 7; x++)
                    {
                        (int tx, int ty) = ((int)Math.Floor(f.X / TS) + x, (int)Math.Floor(f.Y / TS) + y);
                        if (!Tiles.IsFire[h.World.GetTile(TileLayer.Object, tx, ty)]) continue;
                        h.World.SetTile(TileLayer.Object, tx, ty, Tiles.None);
                        torches++;
                    }
                Check.That(torches > 0, "Somebody had put torches there.");
                h.Player.Bag.Add(Items.Torch, 1);
                h.Hold(Items.Torch).For(3.5);
                Check.That(f.Open <= 0, "Nor does it open for one in the hand.");
                h.Hold(Items.WoodPick).For(3.5);
                break;
            case Flower.Emberwort:
                Beside();
                h.Hold(Items.WoodPick).For(0.3).Tap(Keys.E).For(0.5);
                Check.Equal(FlowerAct.Rests, f.Act, "Without a flame it sleeps.");
                h.Player.Bag.Add(Items.Torch, 1);
                h.Hold(Items.Torch).For(0.3).Tap(Keys.E).For(0.5);
                Check.Equal(FlowerAct.Wakes, f.Act, "Fire wakes it.");
                h.Player.SafeFor = 60;
                Check.That(h.Until(() => f.Act == FlowerAct.Ripe, 14), "And then it flowers.");
                Check.Equal(Herbal.Drawn, f.Count, "Meanwhile others came to warm themselves.");
                foreach (Mob mob in s.Mobs.All.ToArray()) if (mob.Kind.Id == Creatures.EmberSlime) s.Mobs.LetGo(mob);
                Beside();
                break;
            case Flower.Skypad:
                // Birger's old rod is enough for it, from one bank or another.
                (int px, int py) = ((int)Math.Floor(f.X / TS), (int)Math.Floor(f.Y / TS));
                (int bx, int by) = Enumerable.Range(0, 225).Select(k => (px + k % 15 - 7, py + k / 15 - 7)).Where(p => !Body.Blocked(h.World, p.Item1, p.Item2) && h.World.IsOpen(p.Item1, p.Item2) && h.World.GetTile(TileLayer.Object, p.Item1, p.Item2) == Tiles.None && s.Angling.WaterAt((p.Item1 + 0.5) * TS, (p.Item2 + 0.5) * TS) == FishWater.None)
                    .MinBy(p => Math.Abs((p.Item1 + 0.5) * TS - f.X) + Math.Abs((p.Item2 + 0.5) * TS - f.Y));
                h.Player.StandAt((bx + 0.5) * TS, (by + 0.5) * TS);
                h.Player.Bag.Add(Items.OldRod, 1);
                h.Hold(Items.OldRod).For(0.4);
                AnglingFilmTests.Fish(h, (f.X, f.Y), leans: true);
                Check.That(s.Errands.Ready(line), "The line brings it in.");
                return;
            case Flower.QueensPetal:
                h.Player.StandAt(f.HomeX, f.HomeY + 6 * TS);
                Check.That(h.Until(() => s.Mobs.All.Any(static m => m.Kind.Id == Creatures.PetalQueen), 3), "She sits in her glade.");
                Check.That(!Offered(), "And does not give it away.");
                h.Player.SafeFor = 30;
                h.For(1);
                Check.Equal(1, s.Mobs.All.Count(static m => m.Kind.Id == Creatures.PetalQueen), "There is one of her.");
                s.Fighting.Land(s.Mobs.All.First(static m => m.Kind.Id == Creatures.PetalQueen), new Hit(9999, 0, 0, h.Player));
                Check.Equal(FlowerAct.Ripe, f.Act, "Struck down, she leaves it.");
                h.For(1.2);
                Beside();
                break;
            case Flower.CrabThrift:
                Beside(44, 0);
                h.For(0.1);
                Check.Equal(FlowerAct.Runs, f.Act, "It runs from whoever comes from the side.");
                h.Player.StandAt(f.X, f.Y + 9 * TS);
                Check.That(h.Until(() => f.Act == FlowerAct.Rests, 6), "And stands again, once nobody is about.");
                Beside(0, 20);
                h.For(0.1);
                Check.That(Offered(), "It does not see who stands before it.");
                break;
            case Flower.EchoLily:
                h.Player.StandAt(f.X, f.Y - 4);
                h.For(0.3);
                Touches(1);
                int wrong = 0;
                for (int k = 0; k < 60 && f.Act != FlowerAct.Ripe; k++)
                {
                    Check.That(h.Until(() => f.Act is FlowerAct.Listens or FlowerAct.Ripe, 12), "They sing, and listen.");
                    if (f.Act == FlowerAct.Ripe) break;
                    if (f.Heard == Herbal.NotesOf(f)) { h.For(0.2); continue; }
                    int note = f.Song >> (2 * f.Heard) & 3;
                    // Once it is sung wrong: they sulk, and sing it again.
                    if (wrong == 0 && f.Count == 1)
                    {
                        wrong++;
                        note = (note + 1) % Herbal.Lilies;
                        Touches(note);
                        Check.Equal(FlowerAct.Wrong, f.Act, "That was wrong.");
                        continue;
                    }
                    Touches(note);
                    h.For(0.1);
                }
                Check.Equal(FlowerAct.Ripe, f.Act, "Three songs, and they are friends.");
                h.For(0.5);
                break;
            case Flower.Rockheart:
                (int hx, int hy) = ((int)Math.Floor(f.X / TS), (int)Math.Floor((f.Y - 1) / TS));
                Check.That(h.World.IsWall(hx, hy) && Tiles.Of(h.World.GetTile(TileLayer.Wall, hx, hy)).Threshold < Items.Of(Items.StonePick).Harm, "It is in rock, and a stone pick goes through that.");
                int beats = 0;
                s.Herbal.Told += (moment, _, _, _) => beats += moment == FlowerMoment.Beats ? 1 : 0;
                h.Player.StandAt(f.X, f.Y + 5 * TS);
                h.For(4);
                Check.That(beats >= 3, $"One hears it ({beats} beats in four seconds).");
                h.World.SetTile(TileLayer.Wall, hx, hy, Tiles.None);
                h.World.SetTile(TileLayer.Wall, hx, hy + 1, Tiles.None);
                h.For(0.2);
                Check.Equal(FlowerAct.Ripe, f.Act, "Dug for, it lies open.");
                Beside();
                break;
        }
        h.For(0.2);
        Check.That(Offered(), $"{flower} can be taken.");
        h.Tap(Keys.E).For(2.6);
        Check.That(s.Errands.Ready(line) && !s.Herbal.Grows.Contains(f), $"{flower} is in the book.");
    }
}
