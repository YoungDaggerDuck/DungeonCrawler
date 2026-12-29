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

    // The owner, 29 December 2026: "There is something with the pick sometimes hiding behind block when mining sideways. Think it should almost always be on top?" A block beside somebody stands as far down the screen as its tile goes, so whoever stood high in theirs had their pick behind it.
    [Test]
    public static void WhatOneUsesIsSeenOverTheBlocksRoundThem()
    {
        foreach (ushort tool in new[] { Items.StonePick, Items.StoneSword, Items.Arm(ArmKind.Spear, false), Items.Arm(ArmKind.Hammer, false), Items.WoodBow })
            foreach ((string name, int dx, int dy) in ways)
                foreach (int feet in new[] { 7, 10, 13, 16 })
                {
                    // In a shaft a tile broad and three long, their feet so far down in the middle one of its tiles.
                    World world = new TextMap("ddddddddd", "ddddddddd", "ddddddddd", "dddd,dddd", "dddd,dddd", "dddd,dddd", "ddddddddd", "ddddddddd", "ddddddddd").ToWorld();
                    var play = new Play(world, (4, 4));
                    play.Stand(4.5, 4 + (feet - play.Player.Body.HalfH) / TS);
                    var h = new Hands(play.Session);
                    h.Session.Spawning.Quiet = true;
                    h.Player.Bag.Put(0, new ItemStack(tool, 1));
                    h.Hold(tool).PointAt(4.5 + 2 * dx, 4 + (feet - 8.0) / TS + 2 * dy).For(0.2);
                    // (The block beside them, and the foot of the row that is before their feet.)
                    double foot = 5 * TS;
                    int seen = 0, arms = 0;
                    h.AfterFrame = _ =>
                    {
                        foreach (Mover part in h.Playing.Scene.Movers)
                        {
                            if (part.Order != WorldRenderer.PlayerOrder || part.Id is not (1 or 2 or 3)) continue;
                            Check.That(part.Depth > foot, $"{Items.Of(tool).Title}, to the {name}, feet {feet} pixels down in their tile: what is in the hand, and the arm that holds it, stands at {part.Depth:0.0}, before the block beside them, which stands at {foot:0}.");
                            if (part.Id == 1) seen++;
                            if (part.Id == 3) arms++;
                        }
                    };
                    h.Button().For(0.7);
                    Check.That(seen > 8 && arms > 0, $"{Items.Of(tool).Title}, to the {name}: it is seen in use ({seen} frames), and so is the arm ({arms}).");
                }
    }

    // What is over a shoulder or beyond their head is behind them, though a wall beside them, which is before them, must not hide it: what they hide of it is cut out of it, and nothing else.
    [Test]
    public static void OfAToolBehindThemOnlyWhatTheyHideIsMissing()
    {
        var art = new ArtLibrary();
        int hidden = 0;
        foreach (Heading heading in new[] { Heading.East, Heading.West })
        {
            const FigurePose pose = FigurePose.Blow1;
            (int handX, int handY, bool beyond) = art.Figures.Hand(heading, pose);
            Check.That(beyond, "A pick that is lifted over the shoulder is behind them.");
            PixelCanvas tool = art.Tool(Items.StonePick, FigureArt.Way(heading, 1), heading == Heading.West)!;
            int left = handX - ToolArt.Middle, top = handY - ToolArt.Middle;
            Picture figure = art.Figure(FigureLook.Player, heading, pose);
            PixelCanvas seen = art.Behind(FigureLook.Player, heading, pose, pose, 0, tool, left, top);
            for (int y = 0; y < tool.Height; y++)
                for (int x = 0; x < tool.Width; x++)
                {
                    bool under = figure.Colour.GetPacked(x + left + figure.OriginX, y + top + figure.OriginY) != 0;
                    if (under && tool.GetPacked(x, y) != 0) hidden++;
                    Check.Equal(under ? 0u : tool.GetPacked(x, y), seen.GetPacked(x, y), $"Facing {heading}, the pick at {x}, {y} is there unless they are before it.");
                }
            Check.That(ReferenceEquals(seen, art.Behind(FigureLook.Player, heading, pose, pose, 0, tool, left, top)), "It is made once.");
        }
        Check.That(hidden > 4, $"They hide some of it ({hidden} pixels).");
    }
}
