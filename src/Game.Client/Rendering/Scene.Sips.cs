// What is drunk, eaten or bound on, as it is taken (decision 0286; Scene.cs is the hub): it is lifted, goes to the mouth and comes down again, or is wound round an arm; the thing itself in the hand, small (SipArt.cs). Until then an empty arm was swung for all of it.
//
// The last of a stack is gone from its slot by the time it is seen, so the scene remembers what was in hand the moment before.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>Seconds until something is at the mouth, until it comes down again, and until the hand is empty; and how long something is wound, and how long each of its two pictures is seen.</summary>
    const double SipFrom = 0.10, SipUntil = 0.44, SipOver = 0.54, BindLasts = 0.6, BindTurns = 0.1;

    // What they took last; what was in their hand, and how long their last use was ago, as of the frame before.
    ushort taken, inHand;
    double usedAgo = 9;
    bool crumbs, fills;

    // Set as a flask is filled (Scene.Aids.cs), until the use it belongs to is seen.
    bool filled;

    /// <summary>What the player is seen doing with what they have just taken, and what of it is in their hand; nothing when they have taken nothing, or have done something else since.</summary>
    (FigurePose Pose, SipArt.Look Look, PixelCanvas? Held)? TakesAt(Player player, double since)
    {
        if (player.SinceUse < usedAgo)
        {
            taken = player.Held.IsEmpty ? inHand : player.Held.Item;
            (crumbs, fills, filled) = (true, filled, false);
        }
        (usedAgo, inHand) = (player.SinceUse, player.Held.IsEmpty ? Items.None : player.Held.Item);
        // (Something else in hand by now: they have put it away.)
        if (!player.Held.IsEmpty && player.Held.Item != taken || art.Sips.At(taken) is not { } look) return null;
        if (look.How == Taking.Binds) return since >= BindLasts ? null : ((int)(since / BindTurns) & 1) == 0 ? (FigurePose.Bind, look, look.Lifted) : (FigurePose.Bind1, look, look.Lifted);
        if (since >= SipOver) return null;
        // (A flask that is filled is held out to the water.)
        if (fills) return (FigurePose.Out, look, look.Lifted);
        bool eaten = look.How == Taking.Eats && since >= SipUntil;
        return since < SipFrom || since >= SipUntil ? (FigurePose.Bear, look, eaten ? null : look.Lifted) : (FigurePose.Sip, look, player.Heading is Heading.South or Heading.North ? look.Before : player.Heading == Heading.East ? look.Aside : look.AsideLeft);
    }

    // It in their hand, and their fingers round it.
    void AddTaken(GameSession session, (FigurePose Pose, SipArt.Look Look, PixelCanvas? Held) takes, FigureLook look, FigurePose legs, double y, double h, int up, double since)
    {
        Player player = session.Player;
        Heading heading = player.Heading;
        (int atX, int atY, bool behind) = art.Figures.Hand(heading, takes.Pose);
        bool sips = takes.Pose == FigurePose.Sip, binds = takes.Pose is FigurePose.Bind or FigurePose.Bind1;
        behind |= heading == Heading.North;
        if (crumbs && sips && since > SipFrom + 0.12)
        {
            crumbs = false;
            if (takes.Look.How == Taking.Eats && heading != Heading.North)
                for (int k = 0; k < 5; k++)
                    Temple.Dust.Add(new Dust.Speck
                    {
                        X = PlayerX + atX + fishChance.Between(-1.0, 1.0), Y = y + 1, H = h - atY + 3, VX = fishChance.Between(-16.0, 16.0), VY = fishChance.Between(0.0, 6.0), VH = fishChance.Between(4.0, 26.0), Weight = 130, Lasts = 0.42,
                        Colour = takes.Look.Bits[k % 3], Size = 1,
                    });
        }
        if (takes.Held is not { } thing) return;
        // (At the mouth it goes up a little as it is emptied.)
        int lifts = sips ? 2 + (takes.Look.How == Taking.Eats ? (int)(since * 11) & 1 : since > SipFrom + 0.12 ? 1 : 0) : 1;
        int aside = !sips || heading is Heading.South or Heading.North ? 0 : heading == Heading.East ? 2 : -2;
        Movers.Add(new Mover
        {
            Picture = thing, OriginX = thing.Width / 2, OriginY = thing.Height - 1, X = PlayerX + atX + aside, Y = y, H = h - atY + lifts - (sips ? 0 : 1), Depth = behind ? y - 0.1 : y + 0.1, Order = WorldRenderer.PlayerOrder, Id = 1,
        });
        if (!behind && art.Fist(look, heading, takes.Pose, legs, up) is { } fist)
            Movers.Add(new Mover { Picture = fist.Colour, OriginX = fist.OriginX, OriginY = fist.OriginY, X = PlayerX, Y = y, H = h - up, Depth = y + 0.15, Order = WorldRenderer.PlayerOrder, Id = 2 });
    }
}
