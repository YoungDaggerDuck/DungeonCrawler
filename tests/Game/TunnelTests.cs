// Digging on through rock with the button held (decision 0248): whoever digs a tunnel goes on along it, looks along it, and takes nothing out of its walls, wherever before them the pointer is, near or far.
//
// What went wrong first was the view, which came after whoever walked: a pointer held still on the screen slid toward their feet and beside them as they went, so for a moment it lay on the tunnel's wall or on the floor at their side. The camera keeps to them now (WorldRendererTests.TheCameraKeepsToItsTargetAndLandsOnWholePixels).
//
// The owner, 31 December 2026: "When mining eg straight down, and walking downward, sometimes character animations shows mining to the side for 1-2 frames"; "Can mine block behind other blocks? Dont!"; and of the first answer to it: ""closest block" in a tunnel seems it can also be wrong?"

using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class TunnelTests
{
    const int TS = World.TS, Long = 26;

    static readonly (string Name, int X, int Y, Keys Key, Heading Heading)[] ways = [("down", 0, 1, Keys.S, Heading.South), ("up", 0, -1, Keys.W, Heading.North), ("to the right", 1, 0, Keys.D, Heading.East), ("to the left", -1, 0, Keys.A, Heading.West)];

    // Earth all round a cell so many tiles broad across the way that is to be dug, and somebody in it with a pick.
    static Hands InRock(int dx, int dy, int broad, double across)
    {
        const int side = 2 * Long + 1;
        var rows = new string[side];
        for (int y = 0; y < side; y++)
        {
            var row = new char[side];
            for (int x = 0; x < side; x++)
            {
                int along = (x - Long) * dx + (y - Long) * dy, aside = (x - Long) * Math.Abs(dy) + (y - Long) * Math.Abs(dx);
                row[x] = along is 0 or -1 && aside >= 0 && aside < broad ? '.' : 'e';
            }
            rows[y] = new string(row);
        }
        var play = new Play(new TextMap(rows).ToWorld(), (Long, Long));
        play.Stand(Long + (dy != 0 ? across : 0.5), Long + (dx != 0 ? across : 0.5));
        var h = new Hands(play.Session);
        h.Session.Spawning.Quiet = true;
        h.Player.Bag.Put(0, new ItemStack(Items.CopperPick, 1));
        return h.Hold(Items.CopperPick).For(0.2);
    }

    [Test]
    public static void WhoeverDigsATunnelGoesOnAlongIt()
    {
        int tried = 0, turned = 0, beside = 0, least = int.MaxValue;
        var wrong = new List<string>();
        foreach ((string name, int dx, int dy, Keys key, Heading heading) in ways)
            foreach (int broad in new[] { 1, 2 })
                foreach (double across in new[] { 0.3, 0.5, 0.7 })
                    foreach (int far in new[] { 27, 42, 60, 84 })                 // how far ahead the pointer is, and how much of that aside, in pixels of the window
                        foreach (double share in new[] { -0.7, -0.45, -0.3, -0.15, 0, 0.15, 0.3, 0.45, 0.7 })
                        {
                            // (Pointed at something beside the lane they walk in it is that which is dug, as anywhere.)
                            if (across * TS + far * share / 3 is < 0.5 or >= TS - 0.5) continue;
                            Hands h = InRock(dx, dy, broad, across);
                            int turns = 0;
                            h.Down(key);
                            for (int k = 0; k < 60 * 4; k++)
                            {
                                double aside = far * share;
                                // (A wall is seen half a tile up the screen from where it stands, so whoever digs to a side points so much higher.)
                                h.PointAtScreen(h.Wide / 2.0 + dx * far + Math.Abs(dy) * aside, h.High / 2.0 + dy * far + Math.Abs(dx) * (aside - 3 * Look.TopRise)).Button(true).Frame();
                                if (h.Player.Heading != heading) turns++;
                            }
                            // What is gone of the rock beside the way: the tunnel is the lane they walk in, or the one or two beside it that they stood in.
                            int dug = 0, off = 0, lane = 0;
                            for (int y = 0; y < 2 * Long + 1; y++)
                                for (int x = 0; x < 2 * Long + 1; x++)
                                {
                                    if (h.World.IsWall(x, y)) continue;
                                    int along = (x - Long) * dx + (y - Long) * dy, side = (x - Long) * Math.Abs(dy) + (y - Long) * Math.Abs(dx);
                                    if (along > 0) dug++;
                                    if (side < 0 || side >= broad) off++;
                                    lane = Math.Max(lane, along);
                                }
                            tried++;
                            turned += turns > 0 ? 1 : 0;
                            beside += off > 0 ? 1 : 0;
                            least = Math.Min(least, lane);
                            if (turns > 0 || off > 0 || lane < 6) wrong.Add($"{name}, {broad} broad, {across:0.0} across, the pointer {far} ahead and {far * share:0} aside: {turns} frames another way, {off} blocks out of the walls, {lane} tiles on");
                        }
        Console.WriteLine($"  {tried} tunnels dug: {turned} in which they turned aside, {beside} with a hole in a wall, {least} tiles the shortest");
        foreach (string w in wrong.Take(12)) Console.WriteLine("    " + w);
        Check.Equal(0, wrong.Count, "Whoever digs a tunnel looks along it, takes nothing out of its walls, and gets on.");
    }

    // Whoever stands still picks one block out of many, and gets at none that is behind another.
    [Test]
    public static void WhoeverStandsStillDigsWhatTheyPointAtAndNothingBehindIt()
    {
        World world = new TextMap("eeeeeee", "eeeeeee", "ee...ee", "ee...ee", "ee...ee", "eeeeeee", "eeeeeee").ToWorld();
        var play = new Play(world, (3, 3)).Give(Items.CopperPick).Hold(Items.CopperPick);
        for (int y = 0; y < 7; y++)
            for (int x = 0; x < 7; x++)
            {
                play.AimAt(x + 0.5, y + 0.5).Step(GameSession.Tick);
                if (play.Player.Target is not { } at) continue;
                bool inTheWall = x is 1 or 5 || y is 1 or 5, behind = x is 0 or 6 || y is 0 or 6;
                if (!behind && !(x is 1 or 5 && y is 1 or 5)) Check.Equal((x, y), at, $"Pointed at ({x}, {y}), which can be seen, it is that tile.");
                else Check.That(!behind || at.X is >= 1 and <= 5 && at.Y is >= 1 and <= 5 && world.IsWall(at.X, at.Y), $"Pointed at ({x}, {y}), which is behind another, it is the one in the way ({at}); {inTheWall}");
            }
        // The one behind is not dug through the one before it.
        play.AimAt(5.95, 3.5);
        play.Use().Step(0.35 * 2);
        Check.That(!world.IsWall(5, 3) && world.IsWall(6, 3) || world.IsWall(5, 3), "The nearer one goes first.");
    }

    // The owner, 31 December 2026: "Pushed back when mining? Both stuff you can and cant mine".
    [Test]
    public static void NobodyIsPushedBackByWhatTheyDig()
    {
        foreach (char rock in "e#d")
            foreach ((string name, int dx, int dy, _, Heading heading) in ways)
            {
                World world = new TextMap(["eeeee", "e...e", "e...e", "e...e", "eeeee"]).ToWorld();
                (int bx, int by) = (2 + 2 * dx, 2 + 2 * dy);
                world.SetTile(TileLayer.Wall, bx, by, rock == 'e' ? Tiles.EarthWall : rock == '#' ? Tiles.StoneWall : Tiles.DeeprockWall);
                var play = new Play(world, (2, 2));
                play.Stand(2.5 + dx * 1.24, 2.5 + dy * 1.24);
                var h = new Hands(play.Session);
                h.Session.Spawning.Quiet = true;
                h.Player.Bag.Put(0, new ItemStack(Items.WoodPick, 1));
                h.Hold(Items.WoodPick).PointAtTile(bx, by).For(0.3);
                (double x, double y) = (h.Player.Body.X, h.Player.Body.Y);
                double seen = Figure(h).X, most = 0;
                h.AfterFrame = _ => most = Math.Max(most, Math.Abs(Figure(h).X - seen));
                h.Button().For(1.0);
                Check.Equal((x, y), (h.Player.Body.X, h.Player.Body.Y), $"Digging {rock} {name} they stay where they are.");
                if (world.IsWall(bx, by)) Check.That(most < 1.01, $"And are seen to: the figure moves {most:0.0} pixels aside at the most.");
            }

        static Mover Figure(Hands h) => h.Playing.Scene.Movers.First(static m => m.Order == WorldRenderer.PlayerOrder && m.Id == 0);
    }
}
