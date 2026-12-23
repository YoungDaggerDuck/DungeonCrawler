// The player in the scene: which picture of the figure shows this moment (decision 0113). It walks by its own stride, a foot to
// each tile walked; it stands with its hands empty; and for the moment of a blow, a shot or a reach it is seen doing it. A tool
// is a picture of its own, turned round the hand through the swing and laid over the figure or behind it. All of it is read
// from the session: how long ago the last use was (Player.SinceUse) and where the player aims. Nothing here decides
// anything. Scene.cs is the hub.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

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

    /// <summary>The player's picture standing, for a heading: its front, its back, its side, or its side mirrored.</summary>
    public PixelCanvas Figure(Heading heading)
    {
        (Facing facing, bool mirrored) = FacingOf(heading);
        return art.Figure(FigureLook.Player, facing, mirrored);
    }

    /// <summary>The same at a step of its walk.</summary>
    public PixelCanvas Walking(Heading heading, int step)
    {
        (Facing facing, bool mirrored) = FacingOf(heading);
        return art.Walking(FigureLook.Player, facing, step, mirrored);
    }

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
        PixelCanvas figure = arm >= 0 ? art.Using(FigureLook.Player, facing, arm, step, mirrored)
            : step >= 0 ? Walking(player.Heading, step) : Figure(player.Heading);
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
}
