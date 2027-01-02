// The bars of the great foes (decision 0253; the interface's BossBars.cs and BossView.cs): each is there from when its foe is roused until a moment after it has fallen, says how much is left and what the last blow took, and stands clear of all else at every size of window. The owner, 30 December 2026: "Bosses should
// generally have health bars!"

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class BossBarTests
{
    const int TS = World.TS;

    static readonly TextMap Field = new([.. Enumerable.Repeat(new string('.', 60), 18), new string('.', 30) + "@" + new string('.', 29), .. Enumerable.Repeat(new string('.', 60), 18)]);

    static Hands InAField()
    {
        var play = new Play(Field);
        return new Hands(play.Session);
    }

    [Test]
    public static void ItIsThereOnceItsFoeIsRousedAndSaysWhatIsLeft()
    {
        Hands h = InAField();
        h.Player.MaxHealth = h.Player.Health = 5000;
        GameSession s = h.Session;
        Mob captain = s.Mobs.Spawn(Creatures.RavenCaptain, s.Player.Body.X + 15 * TS, s.Player.Body.Y);
        Mob slime = s.Mobs.Spawn(Creatures.MossSlime, s.Player.Body.X - 4 * TS, s.Player.Body.Y);
        h.For(0.1);
        Check.Equal(0, h.Interface.Bosses.Count, "Fifteen tiles off, with no idea of anybody, a captain has no bar.");
        s.Fighting.Land(captain, new Hit(1, 0, 0, s.Player));
        s.Fighting.Land(slime, new Hit(1, 0, 0, s.Player));
        h.For(0.5);
        BossBars bars = h.Interface.Bosses;
        Check.Equal(1, bars.Count, "Struck, it has one, and a slime of the caves never.");
        Check.That(bars[0].Name == captain.Kind.Title && bars[0].Look == BossLook.Raven && bars[0].Seen == 1, "It says whose it is.");
        double was = bars[0].Left[0];
        Check.Near(captain.Health / captain.MaxHealth, was, 1e-9, "And how much is left.");
        captain.SafeFor = 0;
        s.Fighting.Land(captain, new Hit(captain.MaxHealth * 0.3, 0, 0, s.Player));
        h.Frame();
        Check.That(bars[0].Left[0] < was - 0.2 && bars[0].Pale[0] == was, "What a blow takes is gone at once, and pale for a moment,");
        h.For(1.2);
        Check.Near(bars[0].Left[0], bars[0].Pale[0], 1e-9, "and then gone altogether.");

        // It falls: the bar is empty, and a moment later it is no more.
        for (int i = 0; i < 20 && captain.Alive; i++)
        {
            captain.SafeFor = 0;
            s.Fighting.Land(captain, new Hit(captain.MaxHealth * 0.1, 0, 0, s.Player));
        }
        h.Frame();
        Check.That(!captain.Alive && bars.Count == 1 && bars[0].Left[0] == 0, "Beaten, its bar is empty,");
        Check.That(h.Until(() => bars.Count == 0, 3), "and soon gone.");
    }

    [Test]
    public static void TwoAreShownAndTheNearerOfMore()
    {
        Hands h = InAField();
        h.Player.MaxHealth = h.Player.Health = 5000;
        GameSession s = h.Session;
        Mob[] queens = [.. ((int, int)[])[(20, 0), (-9, 0), (0, 13)] is var at ? at.Select(p => s.Mobs.Spawn(Creatures.PetalQueen, s.Player.Body.X + p.Item1 * TS, s.Player.Body.Y + p.Item2 * TS)) : []];
        foreach (Mob queen in queens) s.Fighting.Land(queen, new Hit(1, 0, 0, s.Player));
        h.Frame();
        BossBars bars = h.Interface.Bosses;
        Check.That(bars.Count == 2 && bars[0].Key == queens[1].Id && bars[1].Key == queens[2].Id, "Of three, the two nearest have a bar, the nearest first.");
        Check.Equal(2, h.Layout.BossesShown, "The layout is told, so that notices stand under them.");
        Check.That(h.Layout.PlaceName.Y >= h.Layout.BossBar(1).Bottom, "And the name of a place too.");
    }

    [Test]
    public static void EachOfTheGreatFightsHasOne()
    {
        // The slime that ate a chest: asleep it has none.
        (Hands h, GameSession s, _, _) = GulpTests.By(1);
        Check.Equal(0, h.Interface.Bosses.Count, "Asleep, the slime that ate a chest has no bar.");
        GulpTests.Strikes(s, 40);
        h.For(0.4);
        BossBar bar = h.Interface.Bosses[0];
        Check.That(h.Interface.Bosses.Count == 1 && bar.Look == BossLook.Gulp && bar.Marks == 1, "Woken, it has one, with a line where it tears loose.");
        Check.Near((Gulps.Holds - 40) / Gulps.Holds, bar.Left[0], 0.02, "It says what is left.");

        // The waking stone, in three parts: a cuff, the mask, a cuff.
        GameSession stone = WakingTests.Stage();
        var fighter = new TempleFighter(stone);
        var bars = new BossBars();
        double least = 1;
        for (int tick = 0; tick < 60 * 120 && stone.World.GetTile(TileLayer.Object, 20, 14) != Tiles.FreedStone; tick++)
        {
            WakingTests.Step(stone, fighter.Next());
            bars.Read(stone, GameSession.Tick);
            if (!stone.Waking.Awake) continue;
            Check.That(bars.Count == 1 && bars[0].Look == BossLook.Stone && bars[0].Parts == 3 && Math.Abs(bars[0].Weight.Sum() - 1) < 1e-9, "Awake, the stone has a bar in three parts.");
            least = Math.Min(least, bars[0].Left.Sum());
        }
        Check.That(least < 0.4, $"It is as good as empty when the stone is free ({least:F2} of 3).");

        // The Stranger, in thirds.
        (Play play, _) = DareTests.Evening(3);
        DareTests.SitDown(play);
        bars.Clear();
        play.Player.MaxHealth = play.Player.Health = 9999;
        Check.That(play.StepUntil(() => play.Session.Dare.On, 12), "He gets up.");
        bars.Read(play.Session, 0.1);
        Check.That(bars.Count == 1 && bars[0].Look == BossLook.Skull && bars[0].Marks == Dare.Crowned - 1 && bars[0].Left[0] == 1, $"The Stranger's is whole, with a line at each third ({bars[0].Marks}).");
    }

    [Test]
    public static void TheyStandClearOfAllElseAtEverySize()
    {
        foreach ((int w, int h) in ((int, int)[])[(640, 360), (800, 600), (1024, 768), (1280, 720), (1366, 768), (1920, 1080), (2560, 1080), (2560, 1440)])
            foreach (Open open in (Open[])[Open.None, Open.Bag, Open.Chat])
                for (int many = 1; many <= (open == Open.Chat ? 1 : BossBars.Most); many++)
                {
                    Layout layout = Layout.For(w, h, forBag: open == Open.Bag);
                    layout.BossesShown = many;
                    var parts = layout.Parts(open).ToList();
                    foreach ((string name, Rect at, _) in parts.Where(static p => p.Name.StartsWith("boss", StringComparison.Ordinal)))
                    {
                        Check.That(at.X >= 0 && at.Y >= 0 && at.Right <= w && at.W >= 90 * layout.Scale, $"At {w} by {h}, the {name} is in the window, and broad enough ({at}).");
                        foreach ((string other, Rect there, _) in parts)
                            if (other != name) Check.That(!at.Intersects(there), $"At {w} by {h} with {open} open, the {name} and the {other} do not overlap.");
                    }
                }
    }

    [GpuTest]
    public static void AFrameWithABarMakesNothingNew(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        Hands h = InAField();
        h.Player.MaxHealth = h.Player.Health = 5000;
        Mob queen = h.Session.Mobs.Spawn(Creatures.PetalQueen, h.Player.Body.X + 6 * TS, h.Player.Body.Y);
        h.Session.Fighting.Land(queen, new Hit(30, 0, 0, h.Player));
        h.For(0.1);
        using var canvas = new GpuCanvas(renderer, Hands.Width, Hands.Height);
        BossBars bars = h.Interface.Bosses;
        void Draw()
        {
            bars.Read(h.Session, GameSession.Tick);
            renderer.Begin(canvas);
            BossView.Draw(renderer, WindowShots.Lettering, art, h.Layout, bars);
            renderer.End();
        }
        for (int i = 0; i < 90; i++) Draw();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 240; i++) Draw();
        Check.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - before, "240 frames of a bar make nothing new.");
    }
}
