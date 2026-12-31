// Shooting with a bow (decision 0198): the string does the stretching and the wood hardly gives, the bow points where one aims whichever way one walks, both hands are on it, and the arrow leaves from it.
//
// The owner, 29 December 2026: "Bow animation is off and backwards"; and of the new one: "New bow animation good! Looks like wood/bow stretches more than the string though! Have string stretch more and wood only a tiny bit".

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BowTests
{
    static readonly TextMap Field = new(
        "#########################",
        "#.......................#",
        "#.......................#",
        "#.......................#",
        "#.......................#",
        "#.......................#",
        "#.......................#",
        "#...........@...........#",
        "#.......................#",
        "#.......................#",
        "#.......................#",
        "#.......................#",
        "#.......................#",
        "#.......................#",
        "#########################");

    static ushort[] Bows => [Items.WoodBow, .. Items.All.Where(i => i.Id != Items.WoodBow && ToolArt.IsBow(i.Id)).Select(i => i.Id)];

    [Test]
    public static void TheStringGivesAndTheWoodHardly()
    {
        foreach (ushort bow in Bows)
        {
            // Pointing to the right, about the hand that holds it: how far back the string's middle is, and how far back the tips of the wood are.
            (double String, double Tips) At(BowString how)
            {
                PixelCanvas picture = ToolArt.Bow(bow, 0, how);
                int back = 0, tips = 0;
                for (int y = 0; y < picture.Height; y++)
                {
                    int first = -1;
                    for (int x = 0; x < picture.Width && first < 0; x++)
                        if (picture.GetPixel(x, y).A > 0) first = x;
                    if (first < 0) continue;
                    back = Math.Max(back, ToolArt.Middle - first);
                    if (tips == 0) tips = ToolArt.Middle - first;
                }
                return (back, tips);
            }
            ((double rests, double tips), (double drawn, double drawnTips)) = (At(BowString.Rests), At(BowString.Drawn));
            Check.That(drawn - rests is >= 5 and <= 7, $"The string of the {Items.Of(bow).Name} is drawn five or six pixels farther back than it rests ({rests}, then {drawn}).");
            Check.That(Math.Abs(tips - drawnTips) <= 1, $"And its wood gives a pixel at the most ({tips}, then {drawnTips}).");
            Check.That(Math.Abs(rests - ToolArt.StringRests) <= 1.2 && Math.Abs(drawn - ToolArt.StringDrawn) <= 1.2, "The string is where the other hand is.");
        }
    }

    [Test]
    public static void BothHandsAreOnIt()
    {
        // In each pose of shooting there is something of the figure within two pixels of the hand that holds the bow, and of where the string is held.
        var parts = new FigureParts();
        foreach (Heading heading in Enum.GetValues<Heading>())
            for (FigurePose pose = FigurePose.Nock; pose <= FigurePose.Aim4; pose++)
            {
                Picture whole = parts.Whole(FigureLook.Player, heading, pose, FigurePose.Stand);
                (int x, int y, _) = parts.Hand(heading, pose);
                (double backX, double backY) = ToolArt.StringHand(heading, pose)!.Value;
                Check.That(Near(x, y), $"Looking {heading}, {pose}: a hand is at the grip.");
                Check.That(Near(x + backX, y + backY), $"Looking {heading}, {pose}: and one at the string.");
                bool Near(double px, double py)
                {
                    for (int v = -2; v <= 2; v++)
                        for (int u = -2; u <= 2; u++)
                        {
                            int a = whole.OriginX + Num.FloorToInt(px) + u, b = whole.OriginY + Num.FloorToInt(py) + v;
                            if (a >= 0 && b >= 0 && a < whole.Width && b < whole.Height && whole.Colour.GetPixel(a, b).A > 0) return true;
                        }
                    return false;
                }
            }
    }

    [Test]
    public static void OneBacksOffAndShoots()
    {
        // Walking away from what one shoots at, one faces it all the while; and the way one walks again once one has let go.
        foreach ((double wx, double wy, double ax, double ay, Heading faces, Heading walks) in new[]
            { (-1.0, 0.0, 6.0, 0.0, Heading.East, Heading.West), (1, 0, -6, 0, Heading.West, Heading.East), (0, -1, 0, 5, Heading.South, Heading.North), (0, 1, 0, -5, Heading.North, Heading.South), (0, 1, 6, 1, Heading.East, Heading.South) })
        {
            var play = new Play(Field);
            play.Session.Spawning.Quiet = true;
            play.Give(Items.WoodBow).Hold(Items.WoodBow).Walk(wx * 0.6, wy * 0.6).Use();
            for (int i = 0; i < 170; i++)
            {
                play.AimAt(play.Player.Body.X / World.TS + ax, play.Player.Body.Y / World.TS + ay).Ticks(1);
                Check.Equal(faces, play.Player.Heading, $"Walking ({wx}, {wy}) and shooting ({ax}, {ay}), after {i + 1} ticks: they face what they shoot at.");
            }
            Check.That(play.Session.Flight.NextId > 3, $"Arrows were shot all the while ({play.Session.Flight.NextId - 1}).");
            play.Use(false).Step(1.2);
            Check.Equal(walks, play.Player.Heading, "And then they look where they go.");
        }
    }

    // Whether what is in the hand is this picture: the picture itself, or, where it is behind them, all of it but what they hide (ArtLibrary.Behind).
    static bool IsSeen(Mover held, PixelCanvas whole, Mover figure)
    {
        if (ReferenceEquals(held.Picture, whole)) return true;
        if (held.Picture.Width != whole.Width || held.Picture.Height != whole.Height) return false;
        int left = (int)Math.Round(held.X - held.OriginX - figure.X + figure.OriginX), top = (int)Math.Round(held.Y - held.H - held.OriginY - figure.Y + figure.H + figure.OriginY);
        for (int y = 0; y < whole.Height; y++)
            for (int x = 0; x < whole.Width; x++)
                if (held.Picture.GetPacked(x, y) != (figure.Picture.GetPacked(x + left, y + top) != 0 ? 0 : whole.GetPacked(x, y))) return false;
        return true;
    }

    [Test]
    public static void TheBowPointsWhereOneAims()
    {
        // Each of the sixteen ways, in the window: the bow pointing that way, the body turned to the side it is of, the string drawn, let go, at rest, an arrow laid on it, drawn again; and each arrow leaving from the bow's own line.
        var art = new ArtLibrary();
        var hands = new Hands(new Play(Field).Session, art);
        hands.Session.Spawning.Quiet = true;
        hands.Player.Bag.Put(0, new ItemStack(Items.WoodBow, 1));
        hands.Player.Bag.Add(Items.Arrow, 99);
        hands.Hold(Items.WoodBow);
        double x = hands.Player.Body.X / World.TS, y = hands.Player.Body.Y / World.TS;
        for (int way = 0; way < ToolArt.Ways; way++)
        {
            double turn = way * 2 * Math.PI / ToolArt.Ways;
            hands.PointAt(x + 3.5 * Math.Cos(turn), y + 3.5 * Math.Sin(turn)).For(0.8);
            hands.Button();
            var seen = new List<BowString>();
            int before = hands.Session.Flight.NextId;
            bool left = false;
            for (int frame = 0; frame < 64; frame++)
            {
                hands.Frame();
                Mover? bow = Held(hands);
                Check.That(bow != null, $"Way {way}, frame {frame}: the bow is in their hands as long as the button is held.");
                BowString? state = null;
                foreach (BowString is_ in Enum.GetValues<BowString>())
                    if (IsSeen(bow!.Value, art.Bow(Items.WoodBow, way, is_), hands.Playing.Scene.Movers.First(m => m.Order == WorldRenderer.PlayerOrder && m.Id == 0))) state = is_;
                Check.That(state != null, $"Way {way}, frame {frame}: it points that way.");
                if (seen.Count == 0 || seen[^1] != state!.Value) seen.Add(state!.Value);
                // The first arrow, while it is still at the bow.
                if (left || hands.Session.Flight.All.FirstOrDefault(s => s.Id == before) is not { } shot) continue;
                Mover arrow = hands.Playing.Scene.Movers.First(m => m.Order == 5 && m.Id == shot.Id);
                double off = Math.Abs((arrow.X - bow!.Value.X) * shot.DirY - (arrow.Y - arrow.H - (bow.Value.Y - bow.Value.H)) * shot.DirX);
                Check.That(off < 2.5, $"Way {way}: the arrow leaves from the bow, not from beside it ({off:0.0} pixels off its line).");
                left = true;
            }
            Check.That(left, "An arrow was seen.");
            Check.That(seen.Count >= 6 && seen[0] == BowString.Drawn && seen[1] == BowString.Loosed && seen[2] == BowString.Rests && seen[3] == BowString.Nocked && seen[4] == BowString.Drawn && seen[5] == BowString.Loosed, $"Way {way}: drawn, let go, at rest, an arrow laid on, drawn again ({string.Join(", ", seen)}).");
            hands.Button(false).For(0.7);
            Check.That(Held(hands) == null, "And it is put away once they are done.");
        }

        static Mover? Held(Hands h)
        {
            foreach (Mover mover in h.Playing.Scene.Movers)
                if (mover.Order == WorldRenderer.PlayerOrder && mover.Id == 1) return mover;
            return null;
        }
    }
}
