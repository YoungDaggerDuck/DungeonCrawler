// The six who can be hired at the Sleepy Mole, filmed at work in the real window (decision 0148; tests/Support/Film.cs): a meadow by day, slimes that come, and each of them going for them in a way of their own, the player beside them with a sword. A scene each, a folder each:
// build/shots/tavern/hired/<scene>/. In the suite it is only a few pictures; SANDBOX_FILM=1 films all of it, with its sound.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class FriendFilmTests
{
    const int TS = World.TS;

    /// <summary>The most open place under the sky near the player: a tile with the fewest things standing round it, and none that stops feet close by.</summary>
    public static (int X, int Y) Open(GameSession s)
    {
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
        (int X, int Y) best = (px, py);
        double least = double.MaxValue;
        for (int y = py - 30; y <= py + 30; y++)
            for (int x = px - 30; x <= px + 30; x++)
            {
                double much = 0.05 * (Math.Abs(x - px) + Math.Abs(y - py));
                for (int j = -5; j <= 5 && much < least; j++)
                    for (int i = -9; i <= 9 && much < least; i++)
                    {
                        ushort stands = s.World.GetTile(TileLayer.Object, x + i, y + j);
                        double near = Math.Abs(i) <= 5 && Math.Abs(j) <= 3 ? 1 : 0.25;
                        ushort ground = s.World.GetTile(TileLayer.Ground, x + i, y + j);
                        if (s.World.IsWall(x + i, y + j) || !Tiles.IsSky[ground] || Tiles.NoFooting(ground)) much += 12 * near;
                        else if (stands != Tiles.None && (Tiles.Of(stands).Blocks || Tiles.Of(stands).Low)) much += 5 * near;
                    }
                if (much < least) (least, best) = (much, (x, y));
            }
        return best;
    }

    [GpuTest]
    public static void EachOfTheSixInAMeadow(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), pointer: true, ["tavern", "hired"]) { Step = Film.Watched ? 2 : 45 };
        film.Cut();
        Hands h = film.Hands;
        GameSession s = h.Session;
        s.Spawning.Quiet = true;
        h.Player.Bag.Add(Items.StoneSword, 1);
        h.Say("/go meadow");
        h.For(0.5);
        (int mx, int my) = Open(s);
        int number = 0;
        foreach (FriendKind kind in Friends.All)
        {
            film.Cut();
            foreach (Mob mob in s.Mobs.All.ToList()) s.Mobs.LetGo(mob);
            s.Company.Resume(null);
            h.Player.StandAt((mx + 0.5) * TS, (my + 0.5) * TS);
            h.Hold(Items.StoneSword);
            h.For(0.4);
            Friend f = s.Company.Join(kind, h.Player.Body.X - 22, h.Player.Body.Y + 4, s.Tavern.Hours + 30, 5);
            f.NextWords = s.Clock + 400;
            film.Scene($"{++number:00}-{kind.Who.ToString().ToLowerInvariant()}");
            h.PointAt(mx + 3, my).For(0.6);
            foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(7, -2), (7, 2), (8, 0), (-7, 1)]) s.Mobs.Spawn(Creatures.MossSlime, (mx + dx + 0.5) * TS, (my + dy + 0.5) * TS);
            if (kind.Heals > 0) h.Player.Health = 34;
            else h.Player.Health = h.Player.MaxHealth;
            // The player keeps by them, and strikes what comes near.
            for (int k = 0; k < (Film.Watched ? 60 * 9 : 60 * 4); k++)
            {
                Mob? near = s.Mobs.All.Where(static m => m.Alive).MinBy(m => Math.Abs(m.Body.X - h.Player.Body.X) + Math.Abs(m.Body.Y - h.Player.Body.Y));
                if (near == null) break;
                double dx = near.Body.X - h.Player.Body.X, dy = near.Body.Y - h.Player.Body.Y;
                h.PointAt(near.Body.X / TS, near.Body.Y / TS);
                h.Button(k > 100 && Math.Sqrt(dx * dx + dy * dy) < 26 && k % 48 < 4);
                h.Frame();
            }
            h.Button(false).For(1.2);
            Check.That(f.Alive || f.Act == FriendAct.Down, "Nobody dies of being the player's friend.");
        }
        film.Cut();
    }
}
