// The temple played with keys in the real window (milestone 19): the way up to it, by its three hints, and the fight with the waking stone, by TempleFighter, to what is in the coffer. The films are in
// build/shots/temple/way/ and film/ (Film: thin in the suite, whole and with sound under SANDBOX_FILM=1); how the stone fights is held by WakingTests, and how moss lives by MossTests.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class TempleFilmTests
{
    const int TS = World.TS;

    /// <summary>Holds the keys, the pointer and the button as somebody wishes them, for one frame.</summary>
    static void Play(Hands h, TempleFighter.Wish wish)
    {
        foreach ((Keys key, bool down) in new[] { (Keys.D, wish.X > 0), (Keys.A, wish.X < 0), (Keys.S, wish.Y > 0), (Keys.W, wish.Y < 0) })
            if (down) h.Down(key);
            else h.Up(key);
        h.PointAt(wish.AimX / TS, wish.AimY / TS);
        int slot = h.Player.Bag.SlotOf(wish.Item);
        if (slot is >= 0 and < Bag.Hotbar && h.Player.Slot != slot)
        {
            h.Button(false);
            h.Tap(Hands.SlotKeys[slot]);
            return;
        }
        h.Button(wish.Use);
        h.Frame();
    }

    /// <summary>
    /// The way up, in a world as it is played, as somebody goes who comes with a pick and no torch: from the dark of the cave to the door with firelight in it, past the torch in the moss, by the lamp that
    /// is failing, to the dead lamp and the way that is choked; a pot of torches broken, one set down, and through.
    /// </summary>
    [GpuTest]
    public static void TheWayUp(Renderer2D renderer)
    {
        GameSession s = NewGame.Start(1);
        s.Spawning.Quiet = true;
        for (int i = 0; i < Bag.AllSlots; i++) s.Player.Bag.Put(i, default);
        s.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
        s.Orders.Add(Order.Command("/go temple"));
        s.Step();
        (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
        Laid temple = s.Generation.Plan!.Landmarks.Everywhere().First(l => l.X <= px && l.X + l.Width > px && l.Y <= py && l.Y + l.Height > py);
        // Some steps out of its door, in the cave.
        for (int i = 0; i < 60; i++) s.Step();
        List<(int X, int Y)> out_ = Hands.WayTo(s.World, (px, py), (x, y) => y >= temple.Y + temple.Height + 5) ?? throw new CheckFailedException("There is a way out of its door.");
        s.Player.StandAt((out_[^1].X + 0.5) * TS, (out_[^1].Y + 0.5) * TS);

        using var film = new Film(renderer, s, "temple", "way");
        Hands h = film.Hands;
        // Places are given from the temple's own corner, as its maps are read.
        void Walk(double x, double y) => Check.That(h.WalkTo(temple.X + x, temple.Y + y), $"The player walks to ({x}, {y}) of the temple.");
        Hands Look(double x, double y) => h.PointAt(temple.X + x, temple.Y + y);
        Look(24.5, 53).For(1);
        Walk(24.5, 54.4);
        Look(24.5, 50).For(0.5);
        Walk(23.3, 51.6);
        h.For(1.4);
        Walk(19.4, 49.6);
        Look(13.5, 46);
        Walk(16.2, 48.2);
        h.For(10.5);
        Walk(15.4, 43.9);
        Look(20.5, 36);
        Walk(20.6, 40.6);
        h.For(0.9);
        Walk(21.6, 40.4);
        Look(22.5, 39.3).Tap(Hands.SlotKeys[0]);
        h.Button().For(0.35).Button(false).For(0.6);
        Walk(22.4, 39.6);
        h.For(0.5);
        Check.That(s.Player.Bag.CountInSlots(Items.Torch) >= 3, "There were torches in the pot.");
        Walk(20.7, 39.4);
        h.Hold(Items.Torch);
        Look(19.5, 38.5).For(0.5).Button().For(0.1).Button(false).For(1.7);
        Walk(20.6, 34.4);
        Look(20.5, 25);
        Walk(20.5, 27.4);
        h.For(0.8);
        Check.That(s.Player.Body.Y < (temple.Y + 28) * TS, "They have come out under the sky, before the temple.");
    }

    [GpuTest]
    public static void TheFight(Renderer2D renderer)
    {
        GameSession s = WakingTests.Stage(20.5, 23.5);
        s.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
        using var film = new Film(renderer, s, "temple", "film");
        Hands h = film.Hands;
        var fighter = new TempleFighter(s);
        while (h.Frames < 60 * 75 && s.World.GetTile(TileLayer.Object, 20, 14) != Tiles.FreedStone && s.Player.Alive) Play(h, fighter.Next());
        h.LetGo().For(2.5);
        Check.That(s.Player.Alive, "Somebody who knows how lives through it.");
        Check.Equal(Tiles.FreedStone, s.World.GetTile(TileLayer.Object, 20, 14), "The stone is freed.");
        // To the coffer behind the altar, and what lay in it put on.
        Check.That(h.WalkTo(18.5, 9.4) && h.WalkTo(18.5, 6.6), "The player goes round the altar.");
        h.For(0.6).Tap(Keys.E).For(1.6);
        Check.That(s.Chests.Open == (20, 5) && s.Chests.In(20, 5)!.Slots.Any(static i => i.Item == Items.OldStonesTooth), "They look into the coffer: one of the stone's teeth is in it.");
        h.Tap(Keys.R).For(1.2).Tap(Keys.Escape).For(0.6);
        int crown = s.Player.Bag.SlotOf(Items.GlowcapCrown);
        Check.That(crown >= 0 && s.Player.Bag.SlotOf(Items.OldStonesTooth) >= 0, "They have the crown, and the sword.");
        h.Tap(Keys.Tab).For(0.7).ClickAt(h.Layout.Slots[crown], shift: true).For(1).Tap(Keys.Tab).For(0.8);
        Check.Equal(Items.GlowcapCrown, s.Player.Bag[Bag.FirstGear].Item, "And wear it.");
    }
}
