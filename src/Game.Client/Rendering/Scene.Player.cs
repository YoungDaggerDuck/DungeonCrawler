// The player in the scene: which picture of the figure shows this moment (decision 0113). It walks by its own stride, a foot to
// each tile walked; it stands with its hands empty; and for the moment of a blow, a shot or a reach it is seen doing it. A tool
// is a picture of its own, turned round the hand through the swing and laid over the figure or behind it. All of it is read
// from the session: how long ago the last use was (Player.SinceUse) and where the player aims. They are seen in what they wear
// (decision 0138); they carry a flame held up, hold up what they are given, and sit, in a spring or on a cushion. Nothing here
// decides anything. Scene.cs is the hub.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>Seconds a swing takes at most, a hand is held out, and a bow is seen after its arrow has gone.</summary>
    const double SwingLasts = 0.4, Reaching = 0.15, Loosing = 0.28;

    // Which foot comes down next: the scene counts the strides itself, by seeing each begin.
    bool other;
    double lastStride;

    /// <summary>
    /// Where the player's arm is, so many seconds after they last used what they hold: a place of a swing, held out, or -1 for
    /// hanging, the hands empty. A swing is quick at first and slows as it comes down, and with the button held the next begins
    /// where a tool's own time says.
    /// </summary>
    public static int ArmOf(Player player, double since)
    {
        ItemKind held = player.Held.IsEmpty ? Items.Of(Items.None) : Items.Of(player.Held.Item);
        if (held.Places.Length > 0) return since < Reaching ? FigureArt.HeldOut : -1;
        if (held.Shoots.Length > 0) return since < Loosing ? FigureArt.HeldOut : -1;
        double lasts = Math.Min(SwingLasts, held.Swing);
        if (since >= lasts) return -1;
        double left = 1 - since / lasts;
        return Math.Min(FigureArt.Arms - 1, (int)((1 - left * left) * FigureArt.Arms));
    }

    // A heading's facing, and whether it is the side seen from the west.
    static (Facing Facing, bool Mirrored) FacingOf(Heading heading) => heading switch
    {
        Heading.South => (Facing.Front, false),
        Heading.North => (Facing.Back, false),
        Heading.East => (Facing.Side, false),
        _ => (Facing.Side, true),
    };

    /// <summary>The player's picture standing, for a heading, in what they wear or nothing if not said: its front, its back, its side, or its side mirrored.</summary>
    public PixelCanvas Figure(Heading heading, FigureLook? look = null)
    {
        (Facing facing, bool mirrored) = FacingOf(heading);
        return art.Figure(look ?? FigureLook.Player, facing, mirrored);
    }

    /// <summary>The same at a step of its walk.</summary>
    public PixelCanvas Walking(Heading heading, int step, FigureLook? look = null)
    {
        (Facing facing, bool mirrored) = FacingOf(heading);
        return art.Walking(look ?? FigureLook.Player, facing, step, mirrored);
    }

    /// <summary>The player as they are dressed.</summary>
    public FigureLook LookOf(Player player) => art.Dressed(player.Bag[Bag.FirstGear].Item, player.Bag[Bag.FirstGear + 1].Item, player.Bag[Bag.FirstGear + 2].Item);

    void AddPlayer(GameSession session, double between)
    {
        Player player = session.Player;
        if (player.Stride < lastStride) other = !other;
        lastStride = player.Stride;

        // A foot comes down as a stride begins and is heard; through its second half the body passes over it, a pixel up
        // (Player.Stride). Pressed into a wall, going nowhere, it stands on the ground (Player.Striding).
        bool passing = player.Striding && player.Stride >= 0.5;
        int step = player.Striding ? (other ? 2 : 0) + (passing ? 1 : 0) : -1;
        double since = player.SinceUse + between * GameSession.Tick;
        int arm = ArmOf(player, since);
        (Facing facing, bool mirrored) = FacingOf(player.Heading);
        FigureLook look = LookOf(player);
        // Led into the spring or to a cushion they have no stride of their own: they walk by the clock (Player.Lead).
        bool rests = session.Blushgrove is { Holds: true, State.Sits: > 0 };
        if (rests && player.Walking) (step, passing) = ((int)(session.Clock * 7) & 3, ((int)(session.Clock * 7) & 1) == 1);
        if (rests && AddResting(session, look, step, passing)) return;
        // Holding up what they were given, both arms up; carrying a flame, one.
        if (session.Giving.Now is { For: > Giving.Comes * 0.9 })
        {
            Movers.Add(new Mover { Picture = art.Cheering(look), OriginX = FigureArt.UseFeetX, OriginY = FigureArt.UseFeetY, X = PlayerX, Y = PlayerY + player.Body.HalfH, Order = WorldRenderer.PlayerOrder, ShadowWidth = 10 });
            return;
        }
        if (session.Blushgrove.Flame && player.SwallowedBy == 0)
        {
            AddBearer(session, look, facing, mirrored, step, passing);
            return;
        }
        PixelCanvas figure = arm >= 0 ? art.Using(look, facing, arm, step, mirrored)
            : step >= 0 ? Walking(player.Heading, step, look) : Figure(player.Heading, look);
        // Inside a slime they are seen through it, off their feet (decision 0114).
        Mob? holder = player.SwallowedBy != 0 ? session.Mobs.Holding(player.SwallowedBy) : null;
        if (holder != null) figure = art.Tinted(figure, SlimeArt.Tone(holder.Kind.Id, 3), 0.32);
        bool flash = player.FlashFor > 0;
        // The body is the feet; the picture stands on their south edge.
        double y = PlayerY + player.Body.HalfH, h = passing ? 1 : 0;
        if (holder != null) (y, h) = (Num.Lerp(holder.PreviousY, holder.Body.Y, between) + holder.Body.HalfH, 2 + Math.Sin(session.Clock * 5));
        // On a Starwell's water, a hand deep, their feet are under it and they lie in it upside down (decision 0125).
        int feetX = arm < 0 ? FigureArt.FeetX : FigureArt.UseFeetX, feetY = arm < 0 ? FigureArt.FeetY : FigureArt.UseFeetY, sunk = 0;
        if (holder == null && Pool is { Ready: true } pool && pool.Wet(PlayerX, y))
        {
            (InPool.Figure, InPool.FeetX, InPool.FeetY, InPool.FigureX, InPool.FigureY) = (figure, feetX, feetY, PlayerX, y);
            (figure, sunk) = (art.Wading(figure, feetY), 3);
        }
        Movers.Add(new Mover
        {
            Picture = flash ? art.Flash(figure) : figure, Glow = flash ? art.Flash(figure) : null,
            OriginX = feetX, OriginY = feetY - sunk,
            X = PlayerX, Y = y, H = h,
            Depth = holder != null ? y + 0.4 : 0, Order = WorldRenderer.PlayerOrder, ShadowWidth = holder != null || sunk > 0 ? 0 : 10,
        });
        if (arm < 0 || player.Held.IsEmpty) return;

        // What is in the hand. A bow points where the player aims; a tool where its swing has got to.
        ushort item = player.Held.Item;
        bool bow = Items.Of(item).Shoots.Length > 0;
        int way = FigureArt.Way(facing, Math.Min(arm, FigureArt.Arms - 1));
        if (bow)
        {
            double aim = Math.Atan2(session.Input.AimY - player.Body.Y, session.Input.AimX - player.Body.X) / (2 * Math.PI);
            way = (int)Math.Round((aim + 1) * ToolArt.Ways) % ToolArt.Ways;
        }
        if (art.Tool(item, way, mirrored && !bow) is not { } tool) return;
        if (holder != null) tool = art.Tinted(tool, SlimeArt.Tone(holder.Kind.Id, 3), 0.32);
        (int handX, int handY) = FigureArt.Hand(facing, arm);
        Movers.Add(new Mover
        {
            Picture = tool, OriginX = ToolArt.Middle, OriginY = ToolArt.Middle,
            X = PlayerX + (mirrored ? -handX - 1 : handX), Y = y, H = h - handY - sunk,
            Depth = holder != null ? y + (FigureArt.Beyond(facing, arm) ? 0.3 : 0.5) : FigureArt.Beyond(facing, arm) ? y - 0.5 : y + 0.5, Order = WorldRenderer.PlayerOrder, Id = 1,
        });
    }

    // Somebody with a torch held up: the figure and the stick, what the flame's light does to them, the flame, which leans back from the way they go, and its light on all about them.
    void AddBearer(GameSession session, FigureLook look, Facing facing, bool mirrored, int step, bool passing)
    {
        double y = PlayerY + session.Player.Body.HalfH, h = passing ? 1 : 0, clock = session.Clock;
        Picture bears = art.Bearing(look, facing, step, mirrored);
        Movers.Add(new Mover { Picture = bears.Colour, Glow = bears.Glow, OriginX = FigureArt.UseFeetX, OriginY = FigureArt.UseFeetY, X = PlayerX, Y = y, H = h, Order = WorldRenderer.PlayerOrder, ShadowWidth = 10 });
        (int flameX, int flameY) = FigureArt.FlameAt(look, facing);
        if (mirrored) flameX = -flameX - 1;
        int lean = facing == Facing.Side && step >= 0 ? mirrored ? 2 : -2 : 0;
        PixelCanvas flame = art.CarriedFlame((int)(clock * FigureArt.FlameRate) % FigureArt.FlameFrames, lean);
        Movers.Add(new Mover { Picture = flame, Glow = flame, OriginX = FigureArt.FlameX, OriginY = FigureArt.FlameHeight, X = PlayerX + flameX, Y = y, H = h - flameY, Depth = y + 0.4, Order = WorldRenderer.PlayerOrder, Id = 1 });
        double flicker = 0.035 * Math.Sin(clock * 13) + 0.03 * Math.Sin(clock * 7.3 + 1);
        Lights.Add(new MovingLight { X = PlayerX + flameX * 0.6, Y = PlayerY, Reach = 5.4 + 0.12 * Math.Sin(clock * 9.1), Colour = TorchLight, Strength = 0.80 + flicker, HaloRadius = 26, HaloHeight = -flameY + 2 });
    }

    static readonly Rgba TorchLight = new(255, 194, 112);

    // Sitting: up to the shoulders in the hot spring, a towel on their head; on the cushion at the table; or on the way to either. It says whether that is what is seen.
    bool AddResting(GameSession session, FigureLook look, int step, bool passing)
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
            Movers.Add(new Mover { Picture = art.Wading(Walking(player.Heading, step, look), FigureArt.FeetY, deep), OriginX = FigureArt.FeetX, OriginY = FigureArt.FeetY - deep, X = PlayerX, Y = y, H = passing ? 1 : 0, Order = WorldRenderer.PlayerOrder });
            return true;
        }
        if (st.Sits == 1)
        {
            Picture bathes = art.Grove.Bathes;
            Movers.Add(new Mover { Picture = bathes.Colour, OriginX = bathes.OriginX, OriginY = bathes.OriginY, X = PlayerX, Y = y - 2, H = Math.Round(0.8 * Math.Sin(clock * 1.1 + 8.5)), Depth = y, Order = WorldRenderer.PlayerOrder });
            return true;
        }
        Movers.Add(new Mover { Picture = art.Sitting(look), OriginX = FigureArt.FeetX, OriginY = FigureArt.FeetY - FigureArt.Folded, X = PlayerX, Y = y - 1, Depth = y - 0.5, Order = WorldRenderer.PlayerOrder });
        return true;
    }
}
