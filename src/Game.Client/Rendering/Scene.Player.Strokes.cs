// How what is swung is seen (decisions 0113, 0193 and 0196): the place of the arm at each moment of a stroke, by its kind (BlowStroke, a word of each blow's line in Blows.cs). A sword goes round before them; a pick and an axe go down and are lifted again for as long as one goes on;
// a hammer is lifted first and then comes down with all its weight, and dust flies; a dagger and a spear go straight out to where one aims and back. What is in the hand is a picture turned round it (ToolArt.cs). Scene.Player.cs is the hub.

using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>What is seen of whoever swings something, so many seconds after they began, when it takes them so long until the next; null once it is put away.</summary>
    static FigurePose? StrokeAt(Heading heading, ItemKind held, double lasts, double since, bool goesOn, RoomToDig room)
    {
        BlowKind? blow = Blows.Named(held.Blow);
        if (blow is { Stroke: BlowStroke.Chop })
        {
            bool side = heading is Heading.East or Heading.West;
            return !side ? PickAt(heading, since / lasts, goesOn) + (room == RoomToDig.Against ? FigurePose.Peck - FigurePose.Chop : 0)
                : room == RoomToDig.Plenty ? PickAt(heading, since / lasts, goesOn) : DigAt(room is RoomToDig.Against or RoomToDig.Wedged ? FigurePose.Peck : FigurePose.Dig, since / lasts, goesOn, room is RoomToDig.Tight or RoomToDig.Wedged ? 2 : 0);
        }
        if (blow is { Stroke: BlowStroke.Slam }) return SlamAt(heading, blow, since);
        if (blow is { Stroke: BlowStroke.Lash }) return since < LashGoes + LashStands + LashBack + 0.04 ? FigurePose.Out : null;
        if (blow is { Stroke: BlowStroke.Stab or BlowStroke.Thrust })
        {
            // From the hip, seen from the side, so that the shaft never crosses the face; from beside them, seen from before and behind.
            bool side = heading is Heading.East or Heading.West, back = since < blow.LandsAt * 0.7 || since > blow.Lasts * 0.75;
            return since >= blow.Lasts ? null : back ? side ? FigurePose.Blow8 : FigurePose.Bear : side ? FigurePose.Blow7 : FigurePose.Out;
        }
        lasts = SwingSeen(held, lasts);
        if (since >= lasts) return null;
        double left = 1 - since / lasts;
        return FigurePose.Blow + Math.Min(FigureArt.Blows - 1, (int)((1 - left * left) * FigureArt.Blows));
    }

    // For how long a swing is seen: a common sword's is over soon; one of those there is only one of is long, and takes nearly all of its time to come round (decision 0238).
    static double SwingSeen(ItemKind held, double lasts) => held.Feat != Feat.None ? 0.88 * lasts : Math.Min(SwingLasts, lasts);

    /// <summary>How far a swing has come so long after it began, in places of it and parts of a place (FigureArt.Blows; Turn): the same swing as StrokeAt shows, for a blade so long that it must not leap.</summary>
    static double PlaceIn(BlowKind blow, double seen, double since)
    {
        if (blow.Stroke == BlowStroke.Slam)
        {
            const double lands = 7;
            double lifts = blow.LandsAt - HammerFalls;
            return since < lifts ? lands * 0.6 * Math.Pow(1 - Math.Max(0, since) / lifts, 2) : since < blow.LandsAt ? lands * Math.Pow((since - lifts) / HammerFalls, 1.5) : since < blow.LandsAt + HammerLies ? lands : lands - 1;
        }
        double left = 1 - Math.Clamp(since / seen, 0, 1);
        return Math.Clamp((1 - left * left) * FigureArt.Blows - 0.5, 0, FigureArt.Blows - 1);
    }

    // A bow (decision 0198). The arrow goes the moment one asks for it, so what is seen first is the end of a draw: the string flies, both hands stay where they were, and is still. If the next is to follow, as long as the button is held, an arrow is laid on it and drawn, in the time there is until
    // then (shares of it); if not, it is put away.
    const double StringHeld = 0.026, StringFlies = 0.085, BowStays = 0.42, BowNocked = 0.70, BowSeen = 0.3;

    /// <summary>What is seen of whoever shoots with a bow, so many seconds after the last arrow, when the next may follow after so long: whether both hands are drawn back or laying an arrow on, and the string; null once it is put away.</summary>
    static (bool Drawn, BowString String)? BowAt(double since, double lasts, bool goesOn) =>
        since < StringHeld ? (true, BowString.Drawn)
        : since < StringFlies ? (true, BowString.Loosed)
        : !goesOn || since > lasts + 0.1 ? since < BowSeen ? (true, BowString.Rests) : null
        : since < BowStays * lasts ? (true, BowString.Rests)
        : since < BowNocked * lasts ? (false, BowString.Nocked) : (true, BowString.Drawn);

    // How high an arrow flies, and over how much of its way, in art pixels, it comes from the bow's own line to the one it is told to fly along (which begins in the middle of whoever shot it).
    const double ArrowHigh = 7, ComesOverFrom = 12, ComesOverBy = 76;

    // What flies points where it flies (decision 0249): the picture of it that points to the right, or, going to the left, the one that points there, so that it is lit from above whichever way it goes; and how far that is turned.
    static (int Way, double Turn) Tilt(double dx, double dy)
    {
        double angle = Math.Atan2(dy, dx);
        return Math.Abs(angle) <= Math.PI / 2 ? (0, angle) : (ToolArt.Ways / 2, angle > 0 ? angle - Math.PI : angle + Math.PI);
    }

    // How far beside its line an arrow is seen, across and up, that has just left the player's bow: beside as the bow is held beside them, less and less.
    (double X, double Up) FromTheBow(Player player, Shot shot, double between)
    {
        int way = (int)Math.Round(Math.Atan2(shot.DirY, shot.DirX) * ToolArt.Ways / Math.Tau);
        double flown = (shot.Kind.Life - shot.Life + (between - 1) * GameSession.Tick) * shot.Kind.Speed * World.TS;
        if (flown >= ComesOverBy || shot.Bounced > 0) return (0, 0);
        Heading heading = Player.Points(shot.DirX, shot.DirY, player.Heading);
        (int handX, int handY, _) = art.Figures.Hand(heading, FigurePose.Aim + PlaceOf((way + ToolArt.Ways) % ToolArt.Ways, heading));
        double x = handX, y = player.Body.HalfH + handY + ArrowHigh, along = x * shot.DirX + y * shot.DirY, left = 1 - Math.Clamp((flown - ComesOverFrom) / (ComesOverBy - ComesOverFrom), 0, 1);
        left = left * left * (3 - 2 * left);
        return ((x - along * shot.DirX) * left, -(y - along * shot.DirY) * left);
    }

    // Which of the five places to a side of theirs a way is.
    static int PlaceOf(int way, Heading heading)
    {
        int off = (way - ToolArt.BowWay(heading, ToolArt.BowPlaces / 2) + ToolArt.Ways) % ToolArt.Ways;
        return Math.Clamp((off > ToolArt.Ways / 2 ? off - ToolArt.Ways : off) + ToolArt.BowPlaces / 2, 0, ToolArt.BowPlaces - 1);
    }

    /// <summary>Whether they walk away from what they look at.</summary>
    static bool Backwards(Player player) => player.Heading switch { Heading.East => player.Body.VX < -8, Heading.West => player.Body.VX > 8, Heading.South => player.Body.VY < -8, _ => player.Body.VY > 8 };

    // A pick's stroke, as shares of the time from one to the next. What it strikes is struck as the stroke begins, so it is down at once: from over the shoulder, faster and faster, in a few frames. There it stays a moment, comes off the rock by a little, and is
    // lifted again, so that while one digs it goes up and down and never leaps from the end of a stroke to the beginning of the next. Struck once, it is put away from there. (Until 28 December 2026 it went once round from behind to in front, and to the west it
    // was turned the wrong way about: the owner, "something with the pickaxe swing animation looks off?")
    const double PickFalls = 0.17, PickStays = 0.36, PickLifted = 0.94, PickPutAway = 0.66;

    /// <summary>
    /// What is seen of whoever swings a pick, so much of its time after it struck; null once it is put away. To a side it goes round the hand, from over the shoulder to before them (Blow); up and down the screen over the head, its narrow side to us (Chop; the owner, 29 December 2026: "Like overhead?").
    /// </summary>
    static FigurePose? PickAt(Heading heading, double share, bool goesOn)
    {
        (FigurePose raised, int lands) = heading is Heading.East or Heading.West ? (FigurePose.Blow1, 6) : (FigurePose.Chop, FigureArt.Chops - 1);
        if (share < PickFalls) return raised + (int)Math.Round(lands * Math.Pow(share / PickFalls, 1.6));
        if (share < PickStays) return raised + lands;
        if (!goesOn) return share < PickPutAway ? raised + lands - 1 : null;
        double up = Math.Clamp((share - PickStays) / (PickLifted - PickStays), 0, 1);
        return raised + lands - 1 - (int)Math.Round((lands - 1) * (up * up * (3 - 2 * up)));
    }

    /// <summary>The same on rock close before them (decisions 0201 and 0248), at the end of an arm or right before the chest: from the first of its places, where the pick is lifted, forward until its tip meets the side of the block; it goes in a little, comes loose, and is lifted.</summary>
    static FigurePose? DigAt(FigurePose first, double share, bool goesOn, int from)
    {
        const int lands = 3;
        if (share < PickFalls) return first + from + (int)Math.Round((lands - from) * Math.Pow(share / PickFalls, 1.6));
        if (share < PickStays) return first + lands + (share < DigBites ? 1 : 0);
        if (!goesOn) return share < PickPutAway ? first + lands - 1 : null;
        double up = Math.Clamp((share - PickStays) / (PickLifted - PickStays), 0, 1);
        return first + lands - 1 - (int)Math.Round((lands - 1 - from) * (up * up * (3 - 2 * up)));
    }

    const double DigBites = 0.30;

    // How much farther down the screen than their feet what comes down before them counts as standing, in art pixels: past the foot of the block they strike.
    const double ComesOver = 30;

    /// <summary>Whether a pick bites just now: the one who strikes leans a pixel into it.</summary>
    static bool Bites(double share) => share is >= 0.12 and < PickStays;

    // A hammer's: seconds it takes to fall, and how long it lies where it fell before it is put away.
    const double HammerFalls = 0.07, HammerLies = 0.24;

    // It is lifted for as long as its blow takes to land, and falls at the end of that.
    static FigurePose? SlamAt(Heading heading, BlowKind blow, double since)
    {
        (FigurePose raised, int lands) = heading is Heading.East or Heading.West ? (FigurePose.Blow, 7) : (FigurePose.Chop, FigureArt.Chops - 1);
        double lifts = blow.LandsAt - HammerFalls;
        if (since < lifts) return raised + (int)Math.Round((lands * 0.6) * Math.Pow(1 - since / lifts, 2));
        if (since < blow.LandsAt) return raised + (int)Math.Round(lands * Math.Pow((since - lifts) / HammerFalls, 1.5));
        return since < blow.LandsAt + HammerLies ? raised + lands : since < blow.Lasts ? raised + lands - 1 : null;
    }

    /// <summary>How far out of the hand's own place a dagger or a spear is, along the way it points, in art pixels: drawn back a little, then out at once, and back.</summary>
    static double Slides(BlowKind blow, double since)
    {
        (double back, double far) = blow.Stroke == BlowStroke.Thrust ? (5.0, 9.0) : (1.0, 1.0);
        if (since < blow.LandsAt * 0.7) return -back * since / (blow.LandsAt * 0.7);
        double stays = blow.LandsAt + 0.35 * (blow.Lasts - blow.LandsAt);
        if (since < stays) return far;
        return far * Math.Clamp(1 - (since - stays) / (blow.Lasts - stays), 0, 1);
    }

    // Which of the sixteen ways the player aims, and which way they aimed as the thrust that is seen now began: it does not turn on the way.
    static int WayTo(Player player, in PlayerInput input) => (int)Math.Round((Math.Atan2(input.AimY - player.Body.Y, input.AimX - player.Body.X) / (2 * Math.PI) + 1) * ToolArt.Ways) % ToolArt.Ways;

    int thrustWay;
    double thrustSince = double.PositiveInfinity, thrustTurn;

    int ThrustWay(Player player, in PlayerInput input)
    {
        if (player.SinceUse <= thrustSince) (thrustWay, thrustTurn) = (WayTo(player, input), Math.Atan2(input.AimY - player.Body.Y, input.AimX - player.Body.X) / Math.Tau * ToolArt.Ways);
        thrustSince = player.SinceUse;
        return thrustWay;
    }

    // Dust flies from where a hammer comes down, once for each stroke: the client's alone.
    double slamSince;

    void ThrowsUp(GameSession session, Player player, BlowKind blow, double since)
    {
        bool lands = since >= blow.LandsAt && slamSince < blow.LandsAt;
        slamSince = since;
        if (!lands) return;
        (double dx, double dy) = player.Heading switch { Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), Heading.South => (0.0, 1.0), _ => (0.0, -1.0) };
        double x = PlayerX + dx * blow.Ahead * World.TS * 1.2, y = PlayerY + player.Body.HalfH + dy * blow.Ahead * World.TS;
        Temple.Dust.Burst(x, y, 16, 74, 34, 0.45, DustTones, 2, 7);
        Temple.Dust.Burst(x, y - 2, 7, 40, 78, 0.55, RockMotes, 2, 5);
        // (One that knocks them over shakes the ground, and dust goes out from it as far as it is felt: decision 0284.)
        if (blow.Floors <= 0) return;
        Shaking(1.8, 0.18);
        for (int k = 0; k < 26; k++)
        {
            double turn = 2 * Math.PI * k / 26, fast = blow.Radius * World.TS * fishChance.Between(3.6, 4.6);
            Temple.Dust.Add(new Dust.Speck { X = x, Y = y, H = 1, VX = Math.Cos(turn) * fast, VY = Math.Sin(turn) * fast * 0.75, VH = fishChance.Between(8.0, 30.0), Weight = 130, Lasts = fishChance.Between(0.26, 0.38), Colour = DustTones[fishChance.Below(DustTones.Length)], Size = 1 + fishChance.Below(2) });
        }
    }

    static readonly Rgba[] DeepMotes = [Rgba.Hex("#fff8dc"), Rgba.Hex("#ffe48a"), Rgba.Hex("#ff9a5a")], DazedMotes = [Rgba.Hex("#fffbe6"), Rgba.Hex("#ffe48a"), Rgba.Hex("#bfe8ff")];

    // What is seen of a blow that did more than others: sparks where a dagger went deep, and stars over whoever a hammer has put off their attack.
    void Struck(GameSession session, HitLanded hit)
    {
        (double x, double y) = (hit.Target.Body.X, hit.Target.Body.Y);
        if (hit.Deep) Temple.Dust.Burst(x, y - 7, 11, 84, 54, 0.32, DeepMotes, 2, 3, shines: true);
        if (hit.PutOff) Temple.Dust.Burst(x, y - 16, 9, 34, 92, 0.75, DazedMotes, 2, 5, shines: true);
    }
}
