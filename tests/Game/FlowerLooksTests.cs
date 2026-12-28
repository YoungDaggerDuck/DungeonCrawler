// How the flowers of the green book look (decision 0158): the queen of the slimes in all she does, on a sheet; and each flower in its place in the real window, in what it does. Pictures go to build/shots/flowers/.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class FlowerLooksTests
{
    const int TS = World.TS;

    [Test]
    public static void TheQueenInAllSheDoes()
    {
        SlimePose[] poses = [SlimePose.Stand, SlimePose.Squat, SlimePose.Crouch, SlimePose.Launch, SlimePose.Fall, SlimePose.Splat, SlimePose.Hurt];
        var sheet = new PixelCanvas(56 * poses.Length, 62 * 4);
        Span<uint> all = sheet.Edit();
        for (int i = 0; i < all.Length; i++) all[i] = new Rgba(104, 150, 62).Packed;
        for (int row = 0; row < 4; row++)
            for (int k = 0; k < poses.Length; k++)
            {
                Picture picture = SlimeArt.Paint(Creatures.PetalQueen, row switch { 1 => Facing.Side, 2 => Facing.Back, _ => Facing.Front }, poses[k], row == 3 ? SlimeMood.Angry : SlimeMood.Calm, k % SlimeArt.Ticks);
                for (int y = 0; y < picture.Colour.Height; y++)
                    for (int x = 0; x < picture.Colour.Width; x++)
                        if (picture.Colour.GetPixel(x, y) is { A: > 0 } c) sheet.SetPixel(56 * k + 28 - picture.OriginX + x, 62 * row + 58 - picture.OriginY + y, c);
            }
        Repo.SaveShot("flowers/queen.png", Pixels.Enlarged(sheet, 3));
        Check.That(SlimeArt.SizeOf(Creatures.PetalQueen, SlimePose.Stand, false).Wide > 1.6 * SlimeArt.SizeOf(Creatures.PetalSlime, SlimePose.Stand, false).Wide, "She is a good deal larger than hers.");
    }

    /// <summary>One errand of the green book is under way, all before it done, and the player stands by the flower it asks for, so many tiles to the south of it.</summary>
    public static FlowerState Grow(Hands h, string errand, double south = 2.4, double east = 0)
    {
        GameSession s = h.Session;
        if (s.Tavern.State == null) TavernViewTests.Come(h);
        ErrandState line = s.Errands[ErrandLines.GreenBook];
        (line.Step, line.Taken) = (Array.FindIndex(line.Line.Errands, e => e.Name == errand), false);
        Check.That(s.Errands.Take(line), $"{errand} is taken on.");
        Lead lead = line.Now!.Leads[0];
        (int X, int Y, int Wide, int High) at = line.Places[0].At;
        Check.That(at.Wide > 0, $"{errand} leads somewhere.");
        if (lead.Where != Lead.Rock) h.Say("/go " + lead.Where).For(0.5);
        s.Generation.EnsureAround((at.X + at.Wide / 2.0) * TS, (at.Y + at.High / 2.0) * TS);
        h.Player.StandAt((at.X + at.Wide / 2.0) * TS, (at.Y + at.High / 2.0) * TS);
        Check.That(h.Until(() => s.Herbal.Find(lead.Flower) is { Stands: true }, 5), $"{lead.Flower} grows there.");
        FlowerState f = s.Herbal.Find(lead.Flower)!;
        (double x, double y) = By(h, f, south, east);
        h.Player.StandAt(x * TS, y * TS);
        return f;
    }

    /// <summary>
    /// Where to stand by a flower, in tiles: so far south and east of it if feet can stand there, else the nearest place round it where they can (a flower by a pond has water on one side or another, by the world
    /// it grows in).
    /// </summary>
    public static (double X, double Y) By(Hands h, FlowerState f, double south, double east)
    {
        // (With room for a body: a place whose every corner, most of half a tile off it, is open to feet.)
        bool Open(double x, double y) => (Collision.At(h.World, (int)Math.Floor(x), (int)Math.Floor(y)) & Layers.Feet) == 0;
        bool Free(double x, double y) => Open(x - 0.4, y - 0.4) && Open(x + 0.4, y - 0.4) && Open(x - 0.4, y + 0.4) && Open(x + 0.4, y + 0.4);
        (double fx, double fy) = (f.X / TS, f.Y / TS);
        foreach ((double dx, double dy) in ((double, double)[])[(east, south), (0, 0.75), (-1.0, 0.9), (1.0, 0.9), (-1.2, 0.1), (1.2, 0.1), (0.2, -1.1), (-1.0, -1.0), (1.0, -1.0), (-2.0, 0.6), (2.0, 0.6)])
            if (Free(fx + dx, fy + dy)) return (fx + dx, fy + dy);
        return (fx + east, fy + south);
    }

    [GpuTest]
    public static void EachInItsPlace(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        GameSession s = h.Session;
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "flowers", "out"));
        TavernViewTests.Come(h);
        s.Spawning.Quiet = true;
        h.PointAtScreen(1180, 90);

        Grow(h, "shy-one");
        h.For(4);
        window.Save("01-shybell");
        h.Down(Keys.D).For(0.3).Up(Keys.D).For(0.1);
        window.Save("02-it-shuts");

        FlowerState lamp = Grow(h, "afraid-of-lamps", 2.2);
        h.For(3);
        window.Save("03-nightlamp-and-torches");
        for (int y = -8; y <= 8; y++)
            for (int x = -8; x <= 8; x++)
                if (h.World.GetTile(TileLayer.Object, (int)(lamp.X / TS) + x, (int)(lamp.Y / TS) + y) == Tiles.Torch) h.World.SetTile(TileLayer.Object, (int)(lamp.X / TS) + x, (int)(lamp.Y / TS) + y, Tiles.None);
        h.For(1.4);
        window.Save("04-it-opens");
        h.For(3);
        window.Save("05-nightlamp");

        FlowerState coal = Grow(h, "coal", 1.4);
        h.For(3);
        window.Save("06-a-coal");
        h.Hold(Items.Torch).For(0.4).Tap(Keys.E).For(3.4);
        window.Save("07-it-wakes");
        h.Player.StandAt(coal.X + 14, coal.Y + 6);
        for (int k = 0; k < 12 && coal.Act != FlowerAct.Ripe; k++)
        {
            foreach (Mob mob in s.Mobs.All.ToArray()) if (mob.Kind.Id == Creatures.EmberSlime) s.Mobs.LetGo(mob);
            h.For(0.8);
        }
        h.For(0.3);
        window.Save("08-emberwort");

        Grow(h, "star-on-the-water", 5);
        h.For(3);
        window.Save("09-skypad");

        FlowerState petal = Grow(h, "queen", 5);
        h.For(1.2);
        window.Save("10-the-queen");
        Mob queen = s.Mobs.All.First(static m => m.Kind.Id == Creatures.PetalQueen);
        h.For(1.5);
        window.Save("11-she-leaps");
        s.Fighting.Land(queen, new Hit(9999, 0, 0, h.Player));
        h.For(0.4);
        window.Save("12-her-petal-falls");
        h.Player.StandAt(petal.X, petal.Y + 24);
        h.For(1.4);
        window.Save("13-her-petal");

        FlowerState crab = Grow(h, "runaway-garden", 3);
        h.For(1.2);
        window.Save("14-crab");
        h.Player.StandAt(crab.X + 60, crab.Y);
        h.For(0.35);
        window.Save("15-it-runs");

        FlowerState lilies = Grow(h, "four-that-sing", 3.4);
        h.For(3);
        window.Save("16-lilies");
        h.Player.StandAt(lilies.X, lilies.Y + 8);
        h.For(0.3).Tap(Keys.E).For(1.9);
        window.Save("17-they-sing");

        FlowerState heart = Grow(h, "heart-in-the-rock", 6);
        window.Save("18-in-the-rock");
        for (int y = 0; y <= 7; y++)
            for (int x = -1; x <= 1; x++) h.World.SetTile(TileLayer.Wall, (int)(heart.X / TS) + x, (int)((heart.Y - 1) / TS) + y, Tiles.None);
        h.For(0.6);
        window.Save("19-laid-bare");
        h.Player.StandAt(heart.X, heart.Y + 40);
        h.For(2);
        window.Save("20-rockheart");
    }

    [GpuTest]
    public static void InTheBookAndAtHome(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        GameSession s = h.Session;
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "flowers", "home"));
        h.For(0.5);
        (int hx, int hy) = ((int)Math.Floor(h.Player.Body.X / TS), (int)Math.Floor(h.Player.Body.Y / TS));
        for (int k = 0; k < Flowers.All.Length; k++) h.World.SetTile(TileLayer.Object, hx - 4 + k + (k > 3 ? 1 : 0), hy - 2, (ushort)(Tiles.FirstPot + k));
        h.PointAtScreen(1180, 90).For(0.6);
        window.Save("01-in-pots");
        ErrandState agnete = s.Errands[ErrandLines.GreenBook], birger = s.Errands["birger"];
        (agnete.Step, birger.Step) = (9, 17);
        s.Errands.Take(agnete);
        s.Errands.Take(birger);
        h.Tap(Keys.J).For(0.4);
        window.Save("02-asked-for");
        h.ClickAt(h.Layout.BookTabs[(int)BookPage.Flowers]).For(0.3);
        Check.Equal(BookPage.Flowers, h.Interface.Page, "There is a page for them.");
        window.Save("03-the-green-book");
        Rect one = h.Layout.FlowerCells[1];
        h.PointAtScreen(one.CenterX, one.CenterY).For(0.2);
        window.Save("04-nightlamp");
        one = h.Layout.FlowerCells[7];
        h.PointAtScreen(one.CenterX, one.CenterY).For(0.2);
        window.Save("05-not-yet");
        h.Tap(Keys.Escape).For(0.2);
        (agnete.Step, agnete.Taken) = (3, false);
        h.Tap(Keys.C).For(0.4);
        Check.That(!s.Crafting.Known(Recipes.Named("tonic")!) && s.Crafting.Known(Recipes.Named("salve")!), "Salve is written down, tonic is not.");
        h.PointAtScreen(h.Layout.RecipeWells[4].CenterX, h.Layout.RecipeWells[4].CenterY).For(0.1);
        for (int k = 0; k < 14; k++) h.Turn(-1).For(0.05);
        Rect well = h.Layout.RecipeWells[Recipes.Named("tonic")!.Id];
        h.PointAtScreen(well.CenterX, well.CenterY).For(0.2);
        window.Save("06-she-knows-how");
    }

    [GpuTest]
    public static void AVaseOnHerTable(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        (Hands h, TavernState st) = TavernYouTests.Evening(new Hands(NewGame.Start(1), art), 19, 60);
        GameSession s = h.Session;
        s.Errands[ErrandLines.GreenBook].Step = s.Errands[ErrandLines.GreenBook].Line.Errands.Length;
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "flowers", "tavern"));
        h.Player.StandAt((st.X + 33.6) * TS, (st.Y + 13.4) * TS);
        h.PointAtScreen(1180, 90).For(12);
        window.Save("01-the-vase");
        Check.That(s.Tavern.Deals(Folk.Agnete), "She sells what she has learnt.");
        if (s.Tavern.Find(Folk.Agnete) is not { There: true }) h.Until(() => s.Tavern.Find(Folk.Agnete) is { There: true }, 60);
        ErrandTests.TalkTo(h, Folk.Agnete);
        ErrandTests.Say(h, TavernAnswer.Trade).For(0.4);
        window.Save("02-her-wares");
    }
}
