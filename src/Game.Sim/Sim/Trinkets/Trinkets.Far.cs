// What comes of the things to wear out of the far lands' chests (decision 0283; Trinkets.cs is the hub, Items.FarFinds.cs has their lines): spores that hang behind their wearer, and shots that go back to where they came from. What the others do is asked where it matters: how fast one goes (Player.Far.cs), what a
// making takes (Crafting.Takes), what burns on the ground (Fires), what bears one over water (Body.Pads).
using Game.Content;

namespace Game.Sim;

public sealed partial class Trinkets
{
    /// <summary>How often spores are let go as their wearer walks, in ticks, and one shot in how many goes back.</summary>
    public const int TrailsEvery = 26, MirrorsOneIn = 4;

    static readonly CloudKind trail = CloudKinds.Named("own-spores")!;

    void StepFar()
    {
        Player player = s.Player;
        if (player.Alive && player.Striding && !player.Airborne && s.TickNo % TrailsEvery == 0 && player.Bag.Has(Trick.Trails)) s.Clouds.Begins(trail, player.Body.X, player.Body.Y + player.Body.HalfH - 1, player);
    }

    /// <summary>Whether a shot that has met the player goes back: one in four, for whoever has the mirror on. What leaps and what bursts where it comes down does not.</summary>
    internal bool Mirrors(Player player, Shot shot) =>
        shot.Kind.Leaps == 0 && !shot.Kind.Returns && !shot.Kind.Hauls && shot.Owner.Side != Side.Player && player.Bag.Has(Trick.Mirrors) && s.Random.Below(MirrorsOneIn) == 0;
}
