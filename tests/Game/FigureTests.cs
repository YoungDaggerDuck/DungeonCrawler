// The player's figure (decisions 0113 and 0144): its hands are empty but for the moment of a use, its walk goes by its stride, a foot to
// a tile, whatever it wears goes with whatever it does, and its pictures are saved to be looked at: build/shots/figure/sheet.png has every way it stands, walks and strikes,
// and film/ a walk and some blows played through the window.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class FigureTests
{
    const int TS = World.TS;

    static readonly TextMap Field = new(
        "####################",
        "#,,,,,,,,,,,,,,,,,,#",
        "#..................#",
        "#..................#",
        "#.........@........#",
        "#..................#",
        "#..................#",
        "#..................#",
        "####################");

    static (Hands H, Play Play) Standing(ushort item)
    {
        var play = new Play(Field);
        var h = new Hands(play.Session);
        play.Stand(10.5, 4.5);
        play.Player.Bag.Put(0, item == Items.None ? ItemStack.Empty : new ItemStack(item, Items.Of(item).Stack > 1 ? 9 : 1));
        Play.HasArrows(play.Player.Bag, item);
        h.Tap(Keys.D1).For(0.5);
        return (h, play);
    }

    static Mover Figure(Hands h) => h.Playing.Scene.Movers[0];

    // True while it is seen standing or walking, its hands empty.
    static bool Empty(Hands h)
    {
        PixelCanvas now = Figure(h).Picture;
        foreach (Heading heading in Enum.GetValues<Heading>())
            for (FigurePose pose = FigurePose.Stand; pose < FigurePose.Blow; pose++)
                if (ReferenceEquals(now, h.Playing.Scene.Figure(heading, pose))) return true;
        return false;
    }

    [Test]
    public static void ItsHandsAreEmptyButForTheMomentOfAUse()
    {
        foreach (ushort item in new[] { Items.None, Items.WoodPick, Items.StonePick, Items.WoodSword, Items.StoneSword, Items.WoodBow, Items.Torch })
        {
            (Hands h, _) = Standing(item);
            string name = Items.Of(item).Name;
            Check.That(Empty(h), $"Standing with a {name} chosen, its hands are empty.");
            h.Down(Keys.D);
            for (int i = 0; i < 40; i++)
            {
                h.Frame();
                Check.That(Empty(h), $"Walking with a {name} chosen, its hands are empty.");
            }
            h.Up(Keys.D).For(0.2);

            h.PointAt((h.Player.Body.X / TS) + 1.6, h.Player.Body.Y / TS).Button().Frame().Frame().Frame();
            Check.That(!Empty(h), $"The moment a {name} is used it is seen using it.");
            bool tool = item is not (Items.None or Items.Torch);
            Check.Equal(tool, h.Playing.Scene.Movers.Any(m => m.Order == WorldRenderer.PlayerOrder && m.Id == 1), $"And the {name} is {(tool ? "" : "not ")}in its hand.");
            h.Button(false).For(0.7);
            Check.That(Empty(h), $"And a moment after the {name} is put away.");
            Check.That(h.Playing.Scene.Movers.All(m => m.Order != WorldRenderer.PlayerOrder || m.Id == 0), "Nothing is left in its hand.");
        }
    }

    [Test]
    public static void WhateverOneStrikesOrShootsWithIsSeenInTheHand()
    {
        // (The frying pan was not, for six days: nobody had looked at one being swung.)
        // (What comes out of the lands' chests has pictures of its own, and half of it is thrown: the next test. The harpoon is thrown on a line, and is held.)
        ItemKind[] used = [.. Items.All.Where(i => i.Id != Items.None && (i.Id < Items.ThrowingStick || i.Id > Items.BerserkHorn) && i.Id != Items.SnowSling && (i.Blow.Length > 0 || i.Shoots.Length > 0) && (!Thrown(i) || i.Id == Items.Harpoon))];
        var sheet = new PixelCanvas(ToolArt.Side * 8, ToolArt.Side * used.Length);
        sheet.Fill(Rgba.Hex("#5b6a4a"));
        int row = 0;
        foreach (ItemKind item in used)
        {
            Check.That(ToolArt.Turned(item.Id, 0) != null, $"A {item.Name} is seen in the hand that uses it.");
            for (int k = 0; k < 8; k++) sheet.DrawImage(ToolArt.Turned(item.Id, k * 2)!, k * ToolArt.Side, row * ToolArt.Side);
            row++;
        }
        Repo.SaveShot("figure/tools.png", Pixels.Enlarged(sheet, 4));
    }

    // What is thrown is out of the hand that threw it, whether or not it comes back; and so is what there is always more of (decision 0284).
    static readonly ushort[] flung = [Items.WitchsBrew, Items.Icicles, Items.IceHatchet, Items.WeaversNeedle, Items.PetalKnives];
    static bool Thrown(ItemKind item) => item.Throws || Shots.Named(item.Shoots)?.Returns == true || flung.Contains(item.Id);

    [Test]
    public static void WhatIsThrownLeavesTheHandAndTheRestIsSeenInIt()
    {
        foreach (ushort item in (ushort[])[Items.Slingshot, Items.LeafWand, Items.WrenStaff, Items.ThrowingStick, Items.ThrowingKnife, Items.Bomb, Items.FireJar, Items.GlowBerry, Items.Trident, Items.Antler, Items.SnowSling, Items.BogClub, Items.LightLash, Items.HandCannon, Items.Discus, Items.TwinBoomerangs, Items.GrannysNeedles,
            .. flung, Items.RavenDarts, Items.EelSpear, Items.AnchorAndChain, Items.BoneCrossbow, Items.CrookedBow, Items.RattleClub, Items.BrutesMaul, Items.GoblinOar, Items.CaptainsFoil, Items.FangDagger, Items.BoardingAxe, Items.PowderPick, Items.GravediggersSpade])
        {
            (Hands h, Play play) = Standing(item);
            string name = Items.Of(item).Name;
            play.Player.Bag.Put(2, new ItemStack(Items.Stone, 20));
            play.Player.Bag.Put(3, new ItemStack(Items.Snowball, 20));
            play.Player.Bag.Put(Bag.FirstLoad, new ItemStack(Items.Bullets, 20));
            play.Player.Bag.Put(Bag.FirstLoad + 1, new ItemStack(Items.Arrow, 20));
            h.PointAt((h.Player.Body.X / TS) + 5, h.Player.Body.Y / TS).Button();
            bool held = false, flies = false;
            for (int k = 0; k < 9; k++)
            {
                h.Frame();
                held |= h.Playing.Scene.Movers.Any(m => m.Order == WorldRenderer.PlayerOrder && m.Id == 1);
                flies |= h.Playing.Scene.Movers.Any(m => m.Order == 5 && m.X > h.Player.Body.X);
            }
            h.Button(false).For(0.2);
            bool thrown = Thrown(Items.Of(item));
            Check.Equal(!thrown, held, $"A {name} is {(thrown ? "out of" : "in")} the hand that uses it.");
            if (item != Items.WrenStaff && Items.Of(item).Blow.Length == 0) Check.That(flies, $"And what a {name} throws or shoots is seen in the air.");
        }
    }

    [Test]
    public static void ItWalksAFootToATile()
    {
        (Hands h, _) = Standing(Items.None);
        h.WalkTo(3.5, 4.5);
        h.Down(Keys.D);
        var seen = new List<PixelCanvas>();
        double from = h.Player.Body.X;
        while (h.Player.Body.X < from + 8 * TS)
        {
            h.Frame();
            PixelCanvas now = Figure(h).Picture;
            if (seen.Count == 0 || seen[^1] != now) seen.Add(now);
        }
        // Four pictures to a tile, eight to a round of the walk: a foot comes down at the first, the other at the fifth.
        List<PixelCanvas> walk = [.. seen.Skip(2).Take(24)];
        Check.That(walk.Count == 24, $"Over eight tiles the picture changes four times a tile ({seen.Count} times).");
        for (int i = 8; i < walk.Count; i++) Check.That(ReferenceEquals(walk[i], walk[i - 8]), "The walk comes round every eight steps.");
        Check.That(walk.Take(8).Distinct().Count() == 8, "No step of it is another.");
    }

    [Test]
    public static void ItIsLaidTogetherFromPartsTheNearestSeen()
    {
        var parts = new FigureParts();
        foreach (Heading heading in Enum.GetValues<Heading>())
            for (FigurePose pose = FigurePose.Stand; pose <= FigurePose.SitDrink; pose++)
                foreach (ushort head in new[] { Items.None, Items.BlossomHat, Items.MossHood, Items.GlowcapCrown })
                    foreach ((ushort body, ushort legs) in new[] { (Items.None, Items.None), (Items.BlossomRobe, Items.BlossomSandals), (Items.MossTunic, Items.MossLeggings) })
                    {
                        Picture whole = parts.Whole(FigureLook.Wearing(head, body, legs), heading, pose, pose);
                        Check.That(whole.Width is > 11 and < 40 && whole.Height is > 23 and < 50, $"In {Items.Of(head).Name} and {Items.Of(body).Name}, {pose} to the {heading}, there is a figure ({whole.Width} by {whole.Height}).");
                        Check.That(whole.OriginY >= whole.Height - 6 && whole.OriginX > 4 && whole.OriginX < whole.Width - 3, $"Its feet are at its foot, under its middle ({pose} to the {heading}: {whole.OriginX}, {whole.OriginY} of {whole.Width} by {whole.Height}).");
                    }
        // Drinking, the mug is before the face; from behind nothing of a face is seen; and drawn back over the head, the hand is behind the hair.
        Check.That(parts.Hand(Heading.East, FigurePose.Blow).Beyond && !parts.Hand(Heading.East, FigurePose.Blow8).Beyond, "A blow begins behind the head and ends before the body.");
        for (FigurePose blow = FigurePose.Blow; blow <= FigurePose.Blow8; blow++)
        {
            Check.That(parts.Hand(Heading.North, blow).Beyond, "Seen from behind, what they strike with is beyond them.");
            (int ex, int ey, _) = parts.Hand(Heading.East, blow);
            (int wx, int wy, _) = parts.Hand(Heading.West, blow);
            Check.That(Math.Abs(ex + wx) <= 2 && Math.Abs(ey - wy) <= 2, $"To the west a blow goes as to the east, turned about ({blow}: {ex}, {ey} and {wx}, {wy}).");
        }
    }

    [Test]
    public static void EveryWayItIsSeen()
    {
        var art = new ArtLibrary();
        const int cell = 52, high = 60, poses = (int)FigurePose.SitDrink + 1;
        var sheet = new PixelCanvas(poses * cell, 4 * high);
        sheet.Fill(Palette.Clay[4]);
        void Show(PixelCanvas picture, int x, int y)
        {
            Check.That(picture.Pixels.ToArray().All(p => p >> 24 is 0 or 255), "Every pixel of a figure is wholly there or wholly not.");
            sheet.DrawImage(picture, x, y, picture.Width, picture.Height);
        }
        Heading[] ways = [Heading.South, Heading.East, Heading.North, Heading.West];
        for (int j = 0; j < 4; j++)
            for (FigurePose pose = FigurePose.Stand; pose <= FigurePose.SitDrink; pose++)
            {
                Heading way = ways[j];
                int x = (int)pose * cell + cell / 2, y = j * high + high - 8;
                bool blow = pose is >= FigurePose.Blow and <= FigurePose.Blow8;
                bool shoots = pose is >= FigurePose.Nock and <= FigurePose.Aim4;
                ushort item = blow ? j == 1 ? Items.StonePick : Items.StoneSword : shoots ? Items.WoodBow : pose == FigurePose.Out ? Items.BloomWand : Items.None;
                (int hx, int hy, bool beyond) = art.Figures.Hand(way, pose);
                PixelCanvas? tool = item == Items.None ? null : shoots ? art.Bow(item, ToolArt.BowWay(way, (pose - FigurePose.Nock) % ToolArt.BowPlaces), pose < FigurePose.Aim ? BowString.Nocked : BowString.Drawn) : art.Tool(item, blow ? FigureArt.Way(way, pose - FigurePose.Blow) : way switch { Heading.South => 4, Heading.North => 12, Heading.West => 8, _ => 0 }, blow && way == Heading.West);
                Picture whole = art.Figure(FigureLook.Player, way, pose);
                if (tool != null && beyond) Show(tool, x + hx - ToolArt.Middle, y + hy - ToolArt.Middle);
                Show(whole.Colour, x - whole.OriginX, y - whole.OriginY);
                if (tool == null || beyond) continue;
                Show(tool, x + hx - ToolArt.Middle, y + hy - ToolArt.Middle);
                if (art.Fist(FigureLook.Player, way, pose) is { } fist) Show(fist.Colour, x - fist.OriginX, y - fist.OriginY);
            }
        Repo.SaveShot("figure/sheet.png", Pixels.Enlarged(sheet, 3));
    }

    [GpuTest]
    public static void AFilmOfTheExplorer(Renderer2D renderer)
    {
        // Played through the window with keys and the pointer, in a real world's meadow: a walk each way, a bough struck with a
        // pick, the sword each way, an arrow. A frame of the window for each fifteenth of a second: build/shots/figure/film/.
        string folder = Repo.PathOf("build", "shots", "figure", "film");
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        h.Session.Spawning.Quiet = true;
        using var window = new WindowShots(renderer, art, h, folder);
        h.Say("/go meadow").For(0.6);
        (int px, int py) = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        (int X, int Y) at = Nearest.Tile(px, py, 60, (x, y) =>
        {
            for (int v = -3; v <= 3; v++)
                for (int u = -5; u <= 5; u++)
                    if (h.World.IsWall(x + u, y + v) || !Tiles.IsSky[h.World.GetTile(TileLayer.Ground, x + u, y + v)] || Tiles.NoFooting(h.World.GetTile(TileLayer.Ground, x + u, y + v))) return false;
            return true;
        }) ?? throw new InvalidOperationException("There is no broad place in the meadow.");
        for (int v = -2; v <= 2; v++)
            for (int u = -4; u <= 4; u++) h.World.SetTile(TileLayer.Object, at.X + u, at.Y + v, Tiles.None);
        h.World.SetTile(TileLayer.Object, at.X + 3, at.Y, Tiles.Boulder);
        (ushort, int)[] carried = [(Items.StoneSword, 1), (Items.StonePick, 1), (Items.WoodBow, 1)];
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, i < carried.Length ? new ItemStack(carried[i].Item1, carried[i].Item2) : ItemStack.Empty);
        h.Player.StandAt((at.X - 2.5) * TS, (at.Y + 0.5) * TS);
        h.Tap(Keys.D1).RestPointer().For(1.5);

        int saved = 0;
        void Roll(double seconds)
        {
            for (int i = 0; i < (int)Math.Round(seconds * 15); i++)
            {
                for (int k = 0; k < 4; k++) h.Frame();
                window.Save($"{saved++:000}", pointer: false);
            }
        }
        void Walk(Keys key, double seconds) { h.Down(key); Roll(seconds); h.Up(key); }
        void Strike(ushort item, double dx, double dy, double seconds)
        {
            h.Hold(item).PointAt(h.Player.Body.X / TS + dx, h.Player.Body.Y / TS + dy).Button();
            Roll(seconds);
            h.Button(false).RestPointer();
            Roll(0.3);
        }

        Roll(0.4);
        Walk(Keys.D, 0.9);
        Walk(Keys.S, 0.4);
        Walk(Keys.A, 0.5);
        Walk(Keys.W, 0.4);
        Roll(0.2);
        Strike(Items.StoneSword, 2, 0, 0.6);
        Strike(Items.StoneSword, 0, 2, 0.6);
        Strike(Items.StoneSword, -2, 0, 0.6);
        Strike(Items.StoneSword, 0, -2, 0.6);
        Walk(Keys.D, 0.35);
        Strike(Items.StonePick, at.X + 3.5 - h.Player.Body.X / TS, at.Y + 0.6 - h.Player.Body.Y / TS, 1.3);
        Strike(Items.WoodBow, -3, 0, 0.4);
        Roll(0.4);
        Check.That(saved > 100, $"The film is {saved} frames.");
    }
}
