// A sword's strokes as they are seen (decision 0244; the owner, 30 December 2026: "For swing go with arc. Some swords can have that three hit combo! Also, we are too limited by sword art, making the animation of hitting not as natural with hand and sword placement for example! Free yourself more from this!"). Right, then left, and with
// some a third that is their own: all the way round, a step in and one straight line, or over the head and down on the ground. Whichever way one aims, the stroke goes that way: whoever strikes has four sides, but their arm goes round them at the height of their chest, and their body with it, drawn back, gone through, and a little way
// along. The sword is in their fist all the way, and its trail behind it (SwingPainter.cs). Everything here is worked out from how long ago the stroke began, in ticks, and decides nothing: Content's Blows.Swords.cs says when a stroke lands and how far it is felt.
//   Scene.Swings.Kinds.cs  how each of the four goes
// tools/mockups/swordart/arc.py has the same in Python, a tick at a time.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    const double Ticks = 60;

    // A stroke under way: with what, and what its strokes look like; the blow, and the side of theirs it began on; which way it is aimed, in degrees, and round which way it goes (1 as the clock turns); where the one before left their arm and the blade, from where this one is aimed; when and where it began; how far it reaches from
    // the middle of them, in art pixels, and in how many ticks a cut of this sword lands; when it met somebody, if it did; and its number.
    struct SwordStroke
    {
        public ushort Item;
        public SwingLook Look;
        public BlowKind Blow;
        public Heading Heading;
        public double Aim, Arm, Point, Began, FootX, FootY, Reach, Lands, Met;
        public int Side, Number;
        public bool Threw, Struck;
    }

    // How whoever strikes is seen at a moment: which way they look and stand, how far they have gone with it and are lifted, and the sword: whether it is seen, before them or behind, which way it points, how long it seems, and how far it gives.
    struct SwordSeen
    {
        public Heading Heading;
        public FigurePose Pose;
        public double X, Y, Up, Degrees, Size, Bend;
        public bool Seen, Before, Over;
    }

    readonly SwingPainter swingPainter = new();
    SwordStroke stroke;
    // What of whoever strikes is asked for as a stroke is painted: when it is, how long they are yet seen to be hurt, and how far a step has lifted them.
    double clockNow, struckFor;
    int strokeLift;

    // Where their arm and the blade point just now, in degrees, or nothing after a stroke that leaves neither; and when that was seen.
    (double Arm, double Point)? leftAt;
    double strokeSeen = double.NegativeInfinity;

    // For how long after the last of a stroke another still goes on from where it left off, in seconds; and how much of the time a stroke stands still in as it meets somebody is one that is heavy: two ticks for a light one.
    const double GoesOn = 0.06;
    static double Stops(SwingLook look) => 2 + Math.Round(3 * look.Heavy);

    // The stroke to be seen now, painted; false if there is none. A new one is taken up as it begins.
    bool Swings(GameSession session, double since, double now, int lift, out SwordSeen seen)
    {
        seen = default;
        Player player = session.Player;
        if (player.Held.IsEmpty || player.Struck is not { Stroke: >= BlowStroke.Cut } blow || SwingLook.For(player.Held.Item) is not { } look || Items.Of(player.Held.Item).Blow != (blow.RowOf.Length > 0 ? blow.RowOf : blow.Name)) return false;
        double began = now - since;
        (clockNow, struckFor, strokeLift) = (now, player.FlashFor, lift);
        if (stroke.Blow != blow || Math.Abs(stroke.Began - began) > 0.03 || stroke.Item != player.Held.Item) Takes(player, blow, look, began);
        // As it meets somebody it stands still for a moment, and all the rest of it comes that much later.
        double t = since * Ticks, stops = Stops(look);
        if (stroke.Met - stroke.Began is >= 0 and < 1 and var met && met * Ticks + 1 is var at && t > at) t = Math.Max(at, t - stops);
        if (since > blow.Lasts + (stroke.Met >= stroke.Began ? stops / Ticks : 0)) return false;
        swingPainter.Begin(PlayerX, PlayerY + player.Body.HalfH);
        (int left, int top, int many) = swingPainter.Tiles;
        for (int y = top; y < top + many; y++)
            for (int x = left; x < left + many; x++)
                if (session.World.IsWall(x, y)) swingPainter.Rock(x, y);
        seen = blow.Stroke switch
        {
            BlowStroke.Round => GoesRound(t),
            BlowStroke.Lunge => Lunges(t, PlayerY + player.Body.HalfH),
            BlowStroke.Smash => ComesDown(session, t),
            _ => Cuts(t),
        };
        if (Blocked(session.World, player, seen.X, seen.Y)) (seen.X, seen.Y) = (0, 0);
        strokeSeen = now;
        return true;
    }

    void Takes(Player player, BlowKind blow, SwingLook look, double began)
    {
        BlowKind first = blow.RowOf.Length > 0 ? Blows.Named(blow.RowOf)! : blow;
        double aim = Math.Atan2(player.StruckY, player.StruckX) * 180 / Math.PI;
        // From their right as it is seen; and the second of a row the other way.
        int side = (player.Heading == Heading.West ? -1 : 1) * (blow.Stroke == BlowStroke.Back ? -1 : 1);
        (double arm, double point) = began - strokeSeen < GoesOn && leftAt is { } was ? (Turned(side * (was.Arm - aim)), Turned(side * (was.Point - aim))) : (-60, -70);
        stroke = new SwordStroke
        {
            Item = player.Held.Item, Look = look, Blow = blow, Heading = player.Heading, Aim = aim, Arm = arm, Point = point, Side = side, Began = began, FootX = PlayerX, FootY = PlayerY + player.Body.HalfH, Reach = first.Sweeps * World.TS, Lands = first.LandsAt * Ticks, Met = double.NegativeInfinity,
            Number = stroke.Number + 1,
        };
    }

    // Somebody is hurt by the player (Fighting.Landed): by the blade itself, if that is just when it lands.
    void MetSomebody(double now)
    {
        if (stroke.Blow != null && stroke.Met < stroke.Began && Math.Abs(now - stroke.Began - stroke.Blow.LandsAt) < 0.035) stroke.Met = now;
    }

    // Whether they would go into a wall if they were seen so much further along.
    static bool Blocked(World world, Player player, double x, double y)
    {
        if (x == 0 && y == 0) return false;
        double half = player.Body.HalfW;
        return Rock(Math.Sign(x), 0) || Rock(0, Math.Sign(y));

        bool Rock(int dx, int dy) => (dx != 0 || dy != 0) && world.IsWall(Num.FloorToInt((player.Body.X + dx * (half + 4)) / World.TS), Num.FloorToInt((player.Body.Y + dy * (player.Body.HalfH + 4)) / World.TS));
    }

    // ---- what is laid where ----

    // The stroke's own things about whoever strikes, whose feet are at (x, y) and who are seen h over them: its shade on the ground, what of the arc is beyond them, the sword in their hand, their fingers round it, and what of the arc is on this side of them, which goes over whoever it meets.
    void AddStroke(in SwordSeen seen, FigureLook look, FigurePose legs, double y, int up, Rock west, Rock east)
    {
        SwingLook of = stroke.Look;
        float dims = (float)(0.6 * (1 - of.Shines));
        // (They have moved along with it a little: what is before them and what is behind goes by where they are now.)
        double foot = y, line = y + seen.Y, before = y + stroke.Reach + 2;
        Temple.OnGround.Add(new TempleView.Laid(swingPainter.Ground, PlayerX, foot - SwingPainter.High));
        Mover Part(PixelCanvas picture, PixelCanvas glow, float dims, double depth, int id) => new()
        {
            Picture = picture, Glow = glow, Dims = dims, OriginX = SwingPainter.Far, OriginY = SwingPainter.Far, X = PlayerX, Y = foot, H = SwingPainter.High, Depth = depth, Order = WorldRenderer.PlayerOrder, Id = id,
        };
        Movers.Add(Part(swingPainter.Beyond, swingPainter.Beyond, dims, line - 0.2, StrokeId));
        Movers.Add(Part(swingPainter.Before, swingPainter.Before, dims, before, StrokeId + 1));
        // What one sees through is over all of it, and with a sword that shines there is light in it.
        Temple.Soft.Add(new TempleView.Laid(swingPainter.Haze, PlayerX, foot - SwingPainter.High, 1, of.Shines, true));
        if (of.Shines > 0.5) Temple.InAir.Add(new TempleView.Laid(swingPainter.Haze, PlayerX, foot - SwingPainter.High, 0.45 * of.Shines, Moves: true));
        // (While it flies it is at the head of its trail, and over it.)
        double blade = !seen.Before ? line - 0.1 : seen.Over ? before + 0.1 : line + 0.1;
        if (seen.Seen) Movers.Add(Part(swingPainter.Blade, swingPainter.BladeGlow, 0, blade, 1));
        if (seen.Seen && seen.Before && art.Fist(look, seen.Heading, seen.Pose, legs, up) is { } fist)
        {
            (PixelCanvas colour, PixelCanvas? glow) = Struck(fist.Colour, null, struckFor);
            var part = new Mover { Picture = colour, Glow = glow, OriginX = fist.OriginX, OriginY = fist.OriginY, X = PlayerX + seen.X, Y = foot, H = seen.Up - seen.Y, Depth = blade + 0.05, Order = WorldRenderer.PlayerOrder, Id = 2 };
            part.InRock = InRock(seen.Heading, part, west, east, 0);
            Movers.Add(part);
        }
    }

    const int StrokeId = 7_700_000;

    // The sword itself, in a fist that is there, seen from between their feet.
    void HoldSword(ref SwordSeen s, double clock, double apart)
    {
        (int handX, int handY, _) = art.Figures.Hand(s.Heading, s.Pose);
        s.Seen = true;
        double x = s.X + handX, y = s.Y - s.Up - strokeLift + handY + SwingPainter.High;
        if (SwordArt.IsAlight(stroke.Item)) swingPainter.Flames(x, y, s.Degrees + s.Bend * 0.6, clock);
        swingPainter.Sword(SwordArt.At(stroke.Item, clock, apart), x, y, Math.Round(s.Degrees / 3) * 3, Math.Round(s.Bend / 3) * 3, s.Size, stroke.Side < 0);
    }
}
