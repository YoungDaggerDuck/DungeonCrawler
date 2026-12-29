// A pick's stroke (Scene.Player.cs; it changes decisions 0113 and 0116): the pick comes down on what it strikes, stays there a moment, and is lifted again, whichever of the four ways one digs, and never leaps. The owner, 28 December 2026: "something
// with the pickaxe swing animation looks off?" To the west every tool had been turned the wrong way about, into whoever held it.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class StrokeTests
{
    const int TS = World.TS;

    static readonly (string Name, int X, int Y)[] ways = [("east", 1, 0), ("south", 0, 1), ("west", -1, 0), ("north", 0, -1)];

    // A room of three tiles by three in rock too hard for the pick, somebody in the middle of it with a tool in hand.
    static Hands InARoom(ushort tool)
    {
        World world = new TextMap("ddddddddd", "ddddddddd", "ddddddddd", "ddd,,,ddd", "ddd,,,ddd", "ddd,,,ddd", "ddddddddd", "ddddddddd", "ddddddddd").ToWorld();
        var h = new Hands(new Play(world, (4, 4)).Session);
        h.Session.Spawning.Quiet = true;
        h.Player.Bag.Put(0, new ItemStack(tool, 1));
        return h.Hold(tool).RestPointer().For(0.3);
    }

    // Where the far end of what is swung is seen, in art pixels from the feet of whoever swings it, over 0 to the east and down, and where the middle of it is; null while nothing is in their hand.
    static (double X, double Y, double MiddleX, double MiddleY)? End(Hands h)
    {
        foreach (Mover part in h.Playing.Scene.Movers)
        {
            if (part.Order != WorldRenderer.PlayerOrder || part.Id != 1 || part.OriginX != ToolArt.Middle) continue;
            (int X, int Y) far = default;
            int most = -1, n = 0;
            double sumX = 0, sumY = 0;
            for (int y = 0; y < part.Picture.Height; y++)
                for (int x = 0; x < part.Picture.Width; x++)
                {
                    int dx = x - ToolArt.Middle, dy = y - ToolArt.Middle, d = dx * dx + dy * dy;
                    if (part.Picture.GetPixel(x, y).A <= 127) continue;
                    if (d > most) (most, far) = (d, (dx, dy));
                    (sumX, sumY, n) = (sumX + dx, sumY + dy, n + 1);
                }
            double handX = part.X - h.Playing.Scene.PlayerX;
            return (handX + far.X, far.Y - part.H, handX + sumX / Math.Max(1, n), sumY / Math.Max(1, n) - part.H);
        }
        return null;
    }

    [Test]
    public static void APickComesDownOnWhatItStrikesInAllFourDirections()
    {
        double[] reach = new double[4];
        for (int way = 0; way < 4; way++)
        {
            (string name, int dx, int dy) = ways[way];
            Hands h = InARoom(Items.CopperPick);
            h.PointAtTile(4 + 2 * dx, 4 + 2 * dy).For(0.3).Button();
            double lasts = Items.Of(Items.CopperPick).Swing, leap = 0, lifts = 0, before = 0, down = 0, all = 0;
            (double X, double Y)? was = null; // the middle of it
            h.AfterFrame = _ =>
            {
                if (End(h) is not { } end) return;
                all++;
                // Toward what is struck: so far from the middle of the figure, which is some eleven pixels over its feet.
                double toward = end.X * dx + (end.Y + 11) * dy;
                if (was is { } from)
                {
                    double moved = Math.Sqrt((end.MiddleX - from.X) * (end.MiddleX - from.X) + (end.MiddleY - from.Y) * (end.MiddleY - from.Y));
                    if (toward >= before) leap = Math.Max(leap, moved);
                    else lifts = Math.Max(lifts, moved);
                }
                (was, before) = ((end.MiddleX, end.MiddleY), toward);
                if (toward > 12) down++;
                reach[way] = Math.Max(reach[way], toward);
            };
            h.For(4 * lasts);
            Check.That(reach[way] > 14, $"To the {name} the pick reaches what it strikes ({reach[way]:0.0} pixels from the middle of whoever digs).");
            Check.That(down > 0.2 * all && down < 0.7 * all, $"To the {name} it is down for a part of each stroke and lifted for the rest ({down} of {all} frames).");
            // It falls in four frames, and is lifted again in a dozen. (Gone once round and begun again it was thirty pixels away from one frame to the next, going back.)
            Check.That(leap < 28, $"To the {name} it falls in a few frames and not in one ({leap:0.0} pixels in a frame at the most).");
            Check.That(lifts < 14, $"To the {name} it is lifted again and never leaps back to where a stroke begins ({lifts:0.0} pixels in a frame at the most).");
            // Let go, it is soon put away, and hands are empty.
            h.Button(false).For(lasts);
            Check.That(End(h) == null, "Once one stops digging the pick is put away.");
        }
        Check.That(Math.Abs(reach[0] - reach[2]) <= 1.5, $"To the west it goes as it does to the east ({reach[2]:0.0} and {reach[0]:0.0}).");
    }

    [Test]
    public static void EveryToolPointsAwayFromWhoeverSwingsItToTheWestAsToTheEast()
    {
        foreach (ushort tool in new[] { Items.StonePick, Items.CopperPick, Items.StoneSword })
        {
            double[] most = new double[2], least = new double[2];
            for (int k = 0; k < 2; k++)
            {
                int dx = 1 - 2 * k;
                Hands h = InARoom(tool);
                h.PointAtTile(4 + 2 * dx, 4).For(0.3);
                h.AfterFrame = _ =>
                {
                    if (End(h) is not { } end) return;
                    (most[k], least[k]) = (Math.Max(most[k], end.X * dx), Math.Min(least[k], end.X * dx));
                };
                h.Button().For(0.1).Button(false).For(1);
            }
            Check.That(Math.Abs(most[0] - most[1]) <= 1.5 && Math.Abs(least[0] - least[1]) <= 1.5, $"{Items.Of(tool).Title}: a swing to the west is that to the east the other way about ({least[0]:0.0} to {most[0]:0.0}, and {least[1]:0.0} to {most[1]:0.0}).");
        }
    }
}
