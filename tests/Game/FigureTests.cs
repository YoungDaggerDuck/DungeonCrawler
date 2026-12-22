// The player's figure (decision 0113): its hands are empty but for the moment of a use, its walk goes by its stride, a foot to
// a tile, and its pictures are saved to be looked at: build/shots/figure/sheet.png has every way it stands, walks and strikes,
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
        h.Tap(Keys.D1).For(0.5);
        return (h, play);
    }

    static Mover Figure(Hands h) => h.Playing.Scene.Movers[0];

    [Test]
    public static void ItsHandsAreEmptyButForTheMomentOfAUse()
    {
        foreach (ushort item in new[] { Items.None, Items.WoodPick, Items.StonePick, Items.WoodSword, Items.StoneSword, Items.WoodBow, Items.Torch })
        {
            (Hands h, _) = Standing(item);
            string name = Items.Of(item).Name;
            Check.That(Figure(h).Picture.Width == FigureArt.FrameWidth, $"Standing with a {name} chosen, its hands are empty.");
            h.Down(Keys.D);
            for (int i = 0; i < 40; i++)
            {
                h.Frame();
                Check.That(Figure(h).Picture.Width == FigureArt.FrameWidth, $"Walking with a {name} chosen, its hands are empty.");
            }
            h.Up(Keys.D).For(0.2);

            h.PointAt((h.Player.Body.X / TS) + 1.6, h.Player.Body.Y / TS).Button().Frame().Frame().Frame();
            Check.That(Figure(h).Picture.Width == FigureArt.UseWidth, $"The moment a {name} is used it is seen using it.");
            bool tool = item is not (Items.None or Items.Torch);
            Check.Equal(tool, h.Playing.Scene.Movers.Any(m => m.Order == WorldRenderer.PlayerOrder && m.Id == 1), $"And the {name} is {(tool ? "" : "not ")}in its hand.");
            h.Button(false).For(0.7);
            Check.That(Figure(h).Picture.Width == FigureArt.FrameWidth, $"And a moment after the {name} is put away.");
            Check.That(h.Playing.Scene.Movers.All(m => m.Order != WorldRenderer.PlayerOrder || m.Id == 0), "Nothing is left in its hand.");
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
        // Down, pass, the other down, pass: two pictures to a tile, four to a round of the walk.
        List<PixelCanvas> walk = [.. seen.Skip(2).Take(12)];
        Check.That(walk.Count == 12, $"Over eight tiles the picture changes twice a tile ({seen.Count} times).");
        for (int i = 4; i < walk.Count; i++) Check.That(ReferenceEquals(walk[i], walk[i - 4]), "The walk comes round every four steps.");
        Check.That(walk.Take(4).Distinct().Count() == 4, "A foot down is not the other foot down, nor its passing.");
    }

    [Test]
    public static void EveryWayItIsSeen()
    {
        var art = new ArtLibrary();
        var sheet = new PixelCanvas(15 * 44, 4 * 60);
        sheet.Fill(Palette.Clay[4]);
        void Show(PixelCanvas picture, int column, int y, int fx, int fy)
        {
            Check.That(picture.Pixels.ToArray().All(p => p >> 24 is 0 or 255), "Every pixel of a figure is wholly there or wholly not.");
            sheet.DrawImage(picture, column * 44 + 22 - fx, y - fy, picture.Width, picture.Height);
        }
        (Facing Facing, bool Mirrored)[] ways = [(Facing.Front, false), (Facing.Side, false), (Facing.Back, false), (Facing.Side, true)];
        for (int j = 0; j < 4; j++)
        {
            (Facing facing, bool mirrored) = ways[j];
            int y = j * 60 + 44;
            Show(art.Figure(FigureLook.Player, facing, mirrored), 0, y, FigureArt.FeetX, FigureArt.FeetY);
            for (int step = 0; step < 4; step++) Show(art.Walking(FigureLook.Player, facing, step, mirrored), 1 + step, y - (step & 1), FigureArt.FeetX, FigureArt.FeetY);
            void Used(int column, int arm, ushort item, int way)
            {
                PixelCanvas? tool = art.Tool(item, way, mirrored && item != Items.WoodBow);
                (int hx, int hy) = FigureArt.Hand(facing, arm);
                void InHand() { if (tool != null) Show(tool, column, y + hy, ToolArt.Middle - (mirrored ? -hx - 1 : hx), ToolArt.Middle); }
                if (FigureArt.Beyond(facing, arm)) InHand();
                Show(art.Using(FigureLook.Player, facing, arm, mirrored: mirrored), column, y, FigureArt.UseFeetX, FigureArt.UseFeetY);
                if (!FigureArt.Beyond(facing, arm)) InHand();
            }
            for (int arm = 0; arm < FigureArt.Arms; arm++) Used(5 + arm, arm, j == 1 ? Items.StonePick : Items.StoneSword, FigureArt.Way(facing, arm));
            Used(5 + FigureArt.Arms, FigureArt.HeldOut, Items.WoodBow, facing switch { Facing.Front => 4, Facing.Back => 12, _ => mirrored ? 8 : 0 });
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
