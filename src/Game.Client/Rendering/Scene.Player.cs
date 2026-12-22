// The player in the scene: which picture of the figure shows this moment (decision 0113). It walks by its own stride, a foot to
// each tile walked; it stands with its hands empty; and for the moment of a blow, a shot or a reach it is seen doing it, the
// tool in its hand, and a sword's path through the air. All of it is read from the session: how long ago the last use
// was (Player.SinceUse) and whether the button is held. Nothing here decides anything. Scene.cs is the hub.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>Seconds a blow is seen on its way before it is down, how long it stays down, and how long a hand is held out.</summary>
    const double Swinging = 0.06, Resting = 0.18, Reaching = 0.15, Loosing = 0.28;

    // Which foot comes down next: the scene counts the strides itself, by seeing each begin.
    bool other;
    double lastStride;

    /// <summary>What the player's hands are seen doing, so many seconds after they last used what they hold.</summary>
    public static Doing DoingOf(Player player, double since)
    {
        ItemKind held = player.Held.IsEmpty ? Items.Of(Items.None) : Items.Of(player.Held.Item);
        if (held.Places.Length > 0) return since < Reaching ? Doing.Reaching : Doing.Nothing;
        if (held.Shoots.Length > 0) return since < Loosing ? Doing.Shooting : Doing.Nothing;
        double lands = Blows.Named(held.Blow)?.LandsAt ?? 0;
        if (since < lands - Swinging / 2) return Doing.Raised;
        if (since < lands + Swinging) return Doing.Over;
        if (since < lands + Swinging + Resting) return Doing.Down;
        // With the button still held the arm comes up for the next; let go, the tool is put away at once.
        return player.Using && since < held.Swing + 0.05 ? Doing.Raised : Doing.Nothing;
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
        Doing doing = DoingOf(player, since);
        (Facing facing, bool mirrored) = FacingOf(player.Heading);
        PixelCanvas figure = doing != Doing.Nothing ? art.Using(FigureLook.Player, facing, doing, player.Held.IsEmpty ? Items.None : player.Held.Item, step, mirrored)
            : step >= 0 ? Walking(player.Heading, step) : Figure(player.Heading);
        bool flash = player.FlashFor > 0;
        // The body is the feet; the picture stands on their south edge.
        double y = PlayerY + player.Body.HalfH;
        Movers.Add(new Mover
        {
            Picture = flash ? art.Flash(figure) : figure, Glow = flash ? art.Flash(figure) : null,
            OriginX = doing == Doing.Nothing ? FigureArt.FeetX : FigureArt.BlowFeetX, OriginY = doing == Doing.Nothing ? FigureArt.FeetY : FigureArt.BlowFeetY,
            X = PlayerX, Y = y, H = passing ? 1 : 0,
            Order = WorldRenderer.PlayerOrder, ShadowWidth = 10,
        });

        if (doing is not (Doing.Over or Doing.Down) || player.Held.IsEmpty) return;
        if (Blows.Named(Items.Of(player.Held.Item).Blow) is not { Sweeps: true } blow || since >= blow.LandsAt + Swinging * 2) return;
        Movers.Add(new Mover
        {
            Picture = art.Slash(facing, doing == Doing.Down, mirrored), OriginX = SlashArt.FeetX, OriginY = SlashArt.FeetY,
            // Struck away from the camera it is beyond the figure, else before it.
            X = PlayerX, Y = y, Depth = facing == Facing.Back ? y - 0.5 : y + 0.5, Order = WorldRenderer.PlayerOrder, Id = 1,
        });
    }
}
