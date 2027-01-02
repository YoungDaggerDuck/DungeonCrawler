// The blade of a sword on its way through a stroke (decision 0246; Player.cs is the hub): from when it sets off until it is there it hits, tick for tick, whoever it comes to (Fighting.Blades.cs), and as it meets the first of them it
// stands still for a moment, as it is seen to (Rendering/Scene.Swings.cs). What a sword does beside comes when a blow of it lands; what a blow strikes that is nobody, once it is over.

using Game.Content;

namespace Game.Sim;

public sealed partial class Player
{
    // Whom a stroke has hit: kept with the stroke, and here only while it is gone through.
    readonly List<int> hitNow = [];

    /// <summary>The tick of their last stroke in which it first met somebody, or -1: there it stands still for a moment (BlowKind.Now).</summary>
    public double StruckMet { get; private set; } = -1;

    void GoesOn(Swing begun)
    {
        BlowKind blow = begun.Blow!;
        double tick = blow.Now(Math.Round(SinceUse / GameSession.Tick), begun.Met);
        begun = HitsTo(begun, tick);
        if (!begun.Came && tick >= Math.Round(blow.LandsAt / GameSession.Tick))
        {
            begun = begun with { Came = true };
            Comes(begun, begun.Hits?.Length ?? 0, over: false, lands: true);
        }
        swing = begun;
        if (tick >= blow.Blade!.Ends) Ends(begun);
    }

    // Everybody it comes to by a tick of it, whom it has not hit before.
    Swing HitsTo(Swing begun, double tick)
    {
        hitNow.Clear();
        if (begun.Hits != null) hitNow.AddRange(begun.Hits);
        int hit = s.Fighting.Blade(this, begun.Blow!, begun.DirX, begun.DirY, begun.Side, tick, hitNow);
        if (hit == 0) return begun;
        Meets(begun.Blow!, hit, first: begun.Met < 0);
        return begun with { Hits = [.. hitNow], Met = begun.Met < 0 ? tick : begun.Met };
    }

    // It is over, or the next has begun: all that was still to come of it comes now.
    void Ends(Swing begun)
    {
        begun = HitsTo(begun, begun.Blow!.Blade!.Ends);
        swing = null;
        int hit = begun.Hits?.Length ?? 0;
        Comes(begun, hit, over: true, lands: !begun.Came);
        AlsoStrikes(begun, hit);
    }
}
