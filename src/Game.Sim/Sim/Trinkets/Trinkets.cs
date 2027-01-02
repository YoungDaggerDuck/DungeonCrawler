// What the player's trinkets do beside their numbers (decision 0211; the table is Content's Items.Found.cs, and what each does Trick.cs). The numbers of what is worn are the bag's (Bag.Of), and asked wherever they count: a blow, a shot, a stroke of the pick, a hit. Here is the rest:
//   Trinkets.Blows.cs   the echo stone, the thorn collar and the grey feather, asked by the one function that lands a hit
//   Trinkets.Dark.cs    the glove that sets torches down, the canary that sings of ore, and what a warm stone gives beside a fire
//   Trinkets.Aids.cs    what is made for iron and steel: a belt, boots, a shield, a bell for chests, a flask, silver
//   Trinkets.Hand.cs    what is used from the hand: the bell and the jar (what comes of the hook is the player's own: Player.Hook.cs)
//
// It is one small state, saved and hashed: how many hits have been counted, on which day the feather last held somebody up, how long the bell has been ringing, where the firefly is.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Trinkets(GameSession session)
{
    const int TS = World.TS;

    readonly GameSession s = session;

    /// <summary>Raised for what is to be seen: what it was, and where, in art pixels.</summary>
    public event Action<TrinketMoment, double, double>? Told;

    internal void Tell(TrinketMoment what, double x, double y)
    {
        if (CueOf(what) is { Length: > 0 } cue) s.Sounds.At(cue, x, y);
        Told?.Invoke(what, x, y);
    }

    static string CueOf(TrinketMoment what) => what switch
    {
        TrinketMoment.Echoes => Cues.HitEchoes, TrinketMoment.Misses => Cues.HitMisses, TrinketMoment.Feather => Cues.FeatherHolds, TrinketMoment.Stings => Cues.ThornStings,
        TrinketMoment.Thrown => Cues.HookThrown, TrinketMoment.Bites => Cues.HookBites, TrinketMoment.Slips => Cues.HookSlips,
        TrinketMoment.Sings => Cues.CanarySings, TrinketMoment.Rings => Cues.HomeBell, TrinketMoment.Breaks => Cues.BellBreaks, TrinketMoment.Home => Cues.HomeAgain,
        TrinketMoment.VaseBreaks => Cues.GlassBreaks, TrinketMoment.VaseWhole => Cues.GlassSet, TrinketMoment.Rimes => Cues.ColdGoesOut, TrinketMoment.HopsAside => Cues.HareGlides, TrinketMoment.StatueRings => Cues.ShieldRings,
        TrinketMoment.JarShuts => Cues.LidDown, TrinketMoment.JarOpens => Cues.LidUp, TrinketMoment.EmberBurns => Cues.EmberCatches,
        TrinketMoment.Tolls => Cues.ChestTolls, TrinketMoment.ShieldStops => Cues.ShieldRings, TrinketMoment.Fills => Cues.FlaskFills,
        TrinketMoment.LetOut => Cues.FlyLetOut, TrinketMoment.Finds => Cues.FlyFinds, TrinketMoment.Leaves => Cues.FlyLeaves,
        _ => "",
    };

    /// <summary>Which day of the world it is, counted from the first.</summary>
    int Day => (int)Math.Floor(s.Tavern.Hours / 24);

    /// <summary>One tick.</summary>
    public void Step(double dt)
    {
        StepDark();
        StepFar();
        StepRares(dt);
        StepAids(dt);
        StepHand(dt);
    }

    // ---- what is kept ----

    internal void Resume(TrinketsKept kept)
    {
        (counted, heldUpOn) = (kept.Counted, kept.HeldUpOn);
        (RingsFor, rungAt, Fly, waits, aids) = (kept.RingsFor, kept.RungAt, kept.Fly, kept.Waits, kept.Aids);
    }

    /// <summary>What a save holds of them.</summary>
    public TrinketsKept Keep() => new(counted, heldUpOn, RingsFor, RingsFor >= 0 ? rungAt : (0, 0), Fly, waits, aids);

    internal ulong Mixed(ulong h)
    {
        h = MixedAids(MixedRares(Hashing.Mix(h, ((ulong)(uint)counted << 32) | (uint)heldUpOn)));
        if (RingsFor >= 0) h = Hashing.Mix(Hashing.Mix(Hashing.Mix(h, RingsFor), rungAt.X), rungAt.Y);
        return Fly is { } f ? Hashing.Mix(Hashing.Mix(Hashing.Mix(Hashing.Mix(Hashing.Mix(h, f.X), f.Y), f.For), ((ulong)(uint)f.TileX << 32) | (uint)f.TileY), (ulong)(f.Leads ? 1 : 0) + (f.There ? 2UL : 0)) : h;
    }
}
