// The player in the scene: which picture of the figure shows this moment (decisions 0113 and 0144). It walks by its own stride, a foot to
// each tile walked; it stands with its hands empty; and for the moment of a blow, a shot or a reach it is seen doing it. A tool
// is a picture of its own, turned round the hand through the swing, laid over the figure or behind it, the hand closed round it. All of it is read
// from the session: how long ago the last use was (Player.SinceUse) and where the player aims. They are seen in what they wear
// (decision 0138); they carry a flame held up, hold up what they are given, and sit, in a spring or on a cushion; and as ravens they are Scene.Player.Ravens.cs's. Nothing here
// decides anything. Scene.cs is the hub.

using System.Runtime.InteropServices;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>Seconds a swing takes at most, a hand is held out, and a bow is seen after its arrow has gone; and how often, and for how long, their eyes are shut.</summary>
    const double SwingLasts = 0.4, Reaching = 0.15, Loosing = 0.28, Calling = 0.8, EyesShutEvery = 3.7, EyesShutFor = 0.13;

    // Which foot comes down next: the scene counts the strides itself, by seeing each begin.
    bool other;
    double lastStride;

    /// <summary>
    /// What the player is seen doing so many seconds after they last used what they hold: a place of a swing, a hand held out, a bow
    /// drawn, or nothing, their hands empty. A swing is quick at first and slows as it comes down, and with the button held the next begins
    /// where a tool's own time says. A pick goes as a pick does (PickAt); `goesOn` says that the button is held.
    /// </summary>
    public static FigurePose? UseOf(Player player, double since, bool goesOn)
    {
        ItemKind held = player.Held.IsEmpty ? Items.Of(Items.None) : Items.Of(player.Held.Item);
        // Held over a fire, for as long as it takes.
        if (player.Grilled != Items.None) return since < Player.GrillTime ? FigurePose.Out : null;
        if (held.Grills.Length > 0) return null;
        if (held.Places.Length > 0) return since < Reaching ? FigurePose.Out : null;
        // What is blown or unrolled is held up before them for as long as that takes (decision 0168).
        if (held.Calls.Length > 0) return since < Calling ? FigurePose.Out : null;
        if (held.Shoots.Length > 0) return since >= Loosing ? null : held.Id == Items.WoodBow ? FigurePose.Draw : FigurePose.Out;
        double lasts = Math.Min(SwingLasts, held.Swing);
        if (IsPick(held)) return PickAt(player.Heading, since / lasts, goesOn);
        if (since >= lasts) return null;
        double left = 1 - since / lasts;
        return FigurePose.Blow + Math.Min(FigureArt.Blows - 1, (int)((1 - left * left) * FigureArt.Blows));
    }

    static bool IsPick(ItemKind held) => held.Blow == "pick";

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

    // How much farther down the screen a pick counts as standing that is swung toward us, in art pixels: past the foot of the block it strikes.
    const double PickComesOver = 30;

    /// <summary>Whether a pick bites just now: the one who strikes leans a pixel into it.</summary>
    static bool Bites(double share) => share is >= 0.12 and < PickStays;

    // A heading's facing, and whether it is the side seen from the west: a creature's picture is mirrored for that; the player has four sides of their own.
    static (Facing Facing, bool Mirrored) FacingOf(Heading heading) => heading switch
    {
        Heading.South => (Facing.Front, false),
        Heading.North => (Facing.Back, false),
        Heading.East => (Facing.Side, false),
        _ => (Facing.Side, true),
    };

    /// <summary>The player facing a way with nothing worn, standing or doing something.</summary>
    public PixelCanvas Figure(Heading heading, FigurePose pose = FigurePose.Stand) => art.Figure(FigureLook.Player, heading, pose).Colour;

    /// <summary>The player as they are dressed: everything in their gear slots that is seen when it is worn (FigureWears.cs).</summary>
    public static FigureLook LookOf(Player player)
    {
        FigureLook look = FigureLook.Player;
        for (int slot = Bag.FirstGear; slot < Bag.AllSlots; slot++) look = look.With(player.Bag[slot].Item);
        return look;
    }

    /// <summary>How far a step of the walk has lifted whoever walks: nothing as a foot comes down, a pixel between.</summary>
    static int LiftOf(int step) => step >= 0 && step % 4 != 0 ? 1 : 0;

    void AddPlayer(GameSession session, double between)
    {
        Player player = session.Player;
        int first = Movers.Count;
        if (AsRavens(player, between))
        {
            ShakeOffPlayer(session, LookOf(player), seen: true);
            return;
        }
        if (player.Stride < lastStride) other = !other;
        lastStride = player.Stride;

        // A foot comes down as a stride begins and is heard; through the rest of it the other leg passes and the body is lifted
        // over it (Player.Stride). Pressed into a wall, going nowhere, it stands on the ground (Player.Striding).
        int step = player.Striding ? (other ? 4 : 0) + Math.Min(3, (int)(player.Stride * 4)) : -1;
        double since = player.SinceUse + between * GameSession.Tick;
        FigurePose? use = session.Angling.State is { } line ? PoseOf(line, session.Input.UseHeld) : UseOf(player, since, session.Input.UseHeld);
        FigureLook look = LookOf(player);
        // Led into the spring or to a cushion they have no stride of their own: they walk by the clock (Player.Lead).
        bool rests = session.Blushgrove is { Holds: true, State.Sits: > 0 };
        bool seated = session.Tavern.State is { You.Seat: >= 0 };
        if ((rests || seated) && player.Walking) step = (int)(session.Clock * 11) & 7;
        FigurePose legs = step >= 0 ? FigurePose.Walk + step : FigurePose.Stand;
        if (rests && AddResting(session, look, legs) || seated && AddSeated(session, look, session.Tavern.State!))
        {
            // Whoever sits down has brushed off what lay on them.
            ShakeOffPlayer(session, look, seen: false);
            return;
        }
        // Holding up what they were given, both arms up; carrying a flame, one.
        if (session.Giving.Now is { For: > Giving.Comes * 0.9 })
        {
            Put(art.Figure(look, Heading.South, FigurePose.Cheer), PlayerX, PlayerY + player.Body.HalfH);
            SettleOnPlayer(session, look, Heading.South, FigurePose.Cheer, FigurePose.Cheer, 0);
            return;
        }
        if ((session.Blushgrove.Flame || TorchInHand && player.Held.Item == Items.Torch && session.Angling.State == null) && player.SwallowedBy == 0)
        {
            AddBearer(session, look, step);
            return;
        }
        // Striking as they walk, their legs walk and the rest of them strikes; standing, they shut their eyes now and then.
        FigurePose pose = use ?? (step >= 0 ? legs : session.Clock % EyesShutEvery < EyesShutFor ? FigurePose.Shut : FigurePose.Stand);
        if (step < 0) legs = pose;
        int up = use != null ? LiftOf(step) : 0;
        Picture whole = art.Figure(look, player.Heading, pose, legs, up);
        PixelCanvas figure = whole.Colour;
        // Inside a slime they are seen through it, off their feet (decision 0114).
        Mob? holder = player.SwallowedBy != 0 ? session.Mobs.Holding(player.SwallowedBy) : null;
        if (holder != null) figure = art.Tinted(figure, SlimeArt.Tone(holder.Kind.Id, 3), 0.32);
        bool flash = player.FlashFor > 0;
        // The body is the feet; the picture stands on their south edge.
        double y = PlayerY + player.Body.HalfH, h = 0;
        if (holder != null) (y, h) = (Num.Lerp(holder.PreviousY, holder.Body.Y, between) + holder.Body.HalfH, 2 + Math.Sin(session.Clock * 5));
        // On a Starwell's water, a hand deep, their feet are under it and they lie in it upside down (decision 0125).
        int sunk = 0;
        if (holder == null && Pool is { Ready: true } pool && pool.Wet(PlayerX, y))
        {
            (InPool.Figure, InPool.FeetX, InPool.FeetY, InPool.FigureX, InPool.FigureY) = (figure, whole.OriginX, whole.OriginY, PlayerX, y);
            (figure, sunk) = (art.Wading(figure, whole.OriginY), 3);
        }
        // In the open sea they stand in it to the shins (decision 0162): a little lower, with no shadow, and what of them is under the water is seen in it (OpenSea.Sink).
        int wades = holder == null && sunk == 0 ? Wades(PlayerX, y) : 0;
        y += wades / 2;
        Movers.Add(new Mover
        {
            Picture = flash ? art.Flash(figure) : figure, Glow = flash ? art.Flash(figure) : null,
            OriginX = whole.OriginX, OriginY = whole.OriginY - sunk,
            X = PlayerX, Y = y, H = h, Sunk = wades,
            Depth = holder != null ? y + 0.4 : 0, Order = WorldRenderer.PlayerOrder, ShadowWidth = holder != null || sunk > 0 || wades > 0 ? 0 : FigureArt.Shadow,
        });
        SettleOnPlayer(session, look, player.Heading, pose, legs, up, shows: !flash && holder == null && sunk == 0);
        if (use == null || player.Held.IsEmpty) return;
        if (session.Angling.State is { } out_)
        {
            (RodFeet, RodUp) = (y, up);
            AddRod(session, out_, look, pose, legs, between);
            return;
        }

        // What is in the hand. A bow and a wand point where the player aims; a tool where its swing has got to.
        ushort item = player.Held.Item;
        bool aimed = Items.Of(item).Shoots.Length > 0;
        // A harpoon that has been thrown is on its line (Scene.Finds.Shots.cs), not in the hand.
        if (item == Items.Harpoon && session.Flight.IsOut(player)) return;
        if (Items.Of(item).Calls.Length > 0)
        {
            (int atX, int atY, bool behind) = art.Figures.Hand(player.Heading, pose);
            PixelCanvas thing = art.Item(item);
            bool turned = player.Heading == Heading.East && Items.Of(item).Calls != "chart";
            Movers.Add(new Mover { Picture = turned ? art.Turned(item) : thing, OriginX = thing.Width / 2, OriginY = thing.Height / 2 + 2, X = PlayerX + atX, Y = y, H = h - atY + up - sunk, Depth = behind ? y - 0.1 : y + 0.1, Order = WorldRenderer.PlayerOrder, Id = 1 });
            return;
        }
        int way = aimed ? (int)Math.Round((Math.Atan2(session.Input.AimY - player.Body.Y, session.Input.AimX - player.Body.X) / (2 * Math.PI) + 1) * ToolArt.Ways) % ToolArt.Ways
            : FigureArt.Way(player.Heading, Math.Clamp(pose - FigurePose.Blow, 0, FigureArt.Blows - 1));
        if ((pose is >= FigurePose.Chop and <= FigurePose.Chop4 ? art.Chop(item, player.Heading == Heading.South, pose - FigurePose.Chop) : art.Tool(item, way, player.Heading == Heading.West && !aimed)) is not { } tool) return;
        (int handX, int handY, bool beyond) = art.Figures.Hand(player.Heading, pose);
        Rgba slime = holder != null ? SlimeArt.Tone(holder.Kind.Id, 3) : default;
        if (holder != null) tool = art.Tinted(tool, slime, 0.32);
        // A pick that comes down before one's feet is seen over what it strikes, which stands farther down the screen than they do.
        bool pick = IsPick(Items.Of(item));
        double front = (holder != null ? y + 0.4 : y) + (pick && player.Heading == Heading.South ? PickComesOver : 0);
        Movers.Add(new Mover
        {
            Picture = tool, OriginX = ToolArt.Middle, OriginY = ToolArt.Middle, X = PlayerX + handX, Y = y, H = h - handY + up - sunk,
            Depth = beyond ? front - 0.1 : front + 0.1, Order = WorldRenderer.PlayerOrder, Id = 1,
        });
        // Their fingers, closed round it.
        if (!beyond && art.Fist(look, player.Heading, pose, legs, up) is { } fist) AddFingers(fist);
        if (pick && Bites(since / Math.Min(SwingLasts, Items.Of(item).Swing)))
            foreach (ref Mover part in CollectionsMarshal.AsSpan(Movers)[first..])
            {
                part.X += player.Heading == Heading.East ? 1 : player.Heading == Heading.West ? -1 : 0;
                part.H += player.Heading == Heading.North ? 1 : player.Heading == Heading.South ? -1 : 0;
            }
        return;

        void AddFingers(Picture fist)
        {
            PixelCanvas fingers = holder != null ? art.Tinted(fist.Colour, slime, 0.32) : fist.Colour;
            Movers.Add(new Mover { Picture = flash ? art.Flash(fingers) : fingers, Glow = flash ? art.Flash(fingers) : null, OriginX = fist.OriginX, OriginY = fist.OriginY - sunk, X = PlayerX, Y = y, H = h, Depth = front + 0.15, Order = WorldRenderer.PlayerOrder, Id = 2 });
        }

        void Put(Picture picture, double x, double at) => Movers.Add(new Mover { Picture = picture.Colour, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = at, Order = WorldRenderer.PlayerOrder, ShadowWidth = FigureArt.Shadow });
    }

    /// <summary>Whether a torch in hand is held up and lights the way; from Look.TorchInHand, and a film may turn it on.</summary>
    public bool TorchInHand { get; set; } = Look.TorchInHand;

    // Somebody with a torch held up: the figure and the stick, what the flame's light does to them, the flame, which leans back from the way they go, and its light on all about them.
    void AddBearer(GameSession session, FigureLook look, int step)
    {
        Heading heading = session.Player.Heading;
        double y = PlayerY + session.Player.Body.HalfH, clock = session.Clock;
        int up = LiftOf(step), wades = Wades(PlayerX, y);
        y += wades / 2;
        Picture bears = art.Bearing(look, heading, step >= 0 ? FigurePose.Walk + step : FigurePose.Bear, up);
        Movers.Add(new Mover { Picture = bears.Colour, Glow = bears.Glow, OriginX = bears.OriginX, OriginY = bears.OriginY, X = PlayerX, Y = y, Sunk = wades, Order = WorldRenderer.PlayerOrder, ShadowWidth = wades > 0 ? 0 : FigureArt.Shadow });
        SettleOnPlayer(session, look, heading, FigurePose.Bear, step >= 0 ? FigurePose.Walk + step : FigurePose.Bear, up);
        (int flameX, int flameY) = FigureArt.FlameAt(art.Figures, look, heading);
        int lean = step < 0 ? 0 : heading switch { Heading.East => -2, Heading.West => 2, _ => 0 };
        PixelCanvas flame = art.CarriedFlame((int)(clock * FigureArt.FlameRate) % FigureArt.FlameFrames, lean);
        Movers.Add(new Mover { Picture = flame, Glow = flame, OriginX = FigureArt.FlameX, OriginY = FigureArt.FlameHeight, X = PlayerX + flameX, Y = y, H = up - flameY, Depth = y + 0.4, Order = WorldRenderer.PlayerOrder, Id = 1 });
        double flicker = 0.035 * Math.Sin(clock * 13) + 0.03 * Math.Sin(clock * 7.3 + 1);
        Lights.Add(new MovingLight { X = PlayerX + flameX * 0.6, Y = PlayerY, Reach = 5.4 + 0.12 * Math.Sin(clock * 9.1), Colour = TorchLight, Strength = 0.80 + flicker, HaloRadius = 18, HaloHeight = -flameY + 2 });
    }

    static readonly Rgba TorchLight = new(255, 194, 112);

    // Sitting: up to the shoulders in the hot spring, a towel on their head; on the cushion at the table; or on the way to either. It says whether that is what is seen.
    bool AddResting(GameSession session, FigureLook look, FigurePose legs)
    {
        Player player = session.Player;
        GroveState st = session.Blushgrove.State!;
        double y = PlayerY + player.Body.HalfH, clock = session.Clock;
        bool wet = session.World.GetTile(TileLayer.Ground, Num.FloorToInt(PlayerX / World.TS), Num.FloorToInt(y / World.TS)) == Tiles.GroveSpring;
        if (player.Walking)
        {
            if (!wet) return false;
            // Waist deep on the way through it.
            const int deep = 8;
            Picture wades = art.Figure(look, player.Heading, legs);
            Movers.Add(new Mover { Picture = art.Wading(wades.Colour, wades.OriginY, deep), OriginX = wades.OriginX, OriginY = wades.OriginY - deep, X = PlayerX, Y = y, Order = WorldRenderer.PlayerOrder });
            return true;
        }
        if (st.Sits == 1)
        {
            const int deep = 9;
            Picture bathes = art.Figure(FigureLook.Bathing, Heading.South, FigurePose.Shut);
            Movers.Add(new Mover { Picture = art.Wading(bathes.Colour, bathes.OriginY, deep), OriginX = bathes.OriginX, OriginY = bathes.OriginY - deep, X = PlayerX, Y = y - 2, H = Math.Round(0.8 * Math.Sin(clock * 1.1 + 8.5)), Depth = y, Order = WorldRenderer.PlayerOrder });
            return true;
        }
        Picture sits = art.Figure(look, Heading.South, clock % EyesShutEvery < EyesShutFor ? FigurePose.SitShut : FigurePose.Sit);
        Movers.Add(new Mover { Picture = art.Wading(sits.Colour, sits.OriginY, FigureArt.Folded), OriginX = sits.OriginX, OriginY = sits.OriginY - FigureArt.Folded, X = PlayerX, Y = y - 1, Depth = y - 0.5, Order = WorldRenderer.PlayerOrder });
        return true;
    }
}
