// What the player has drunk out of the lands' chests, and for how long it works yet (Player.cs is the hub; decision 0236; the numbers are Content's Draughts.cs). They work side by side, each for its own time; drunk again before it is over, one lasts as long as a fresh one, and no longer.
// Water that bears whoever has drunk of it bears them until the draught is over: whoever is out on it then is carried back to where they last stood on dry ground, and is the worse for it.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Player
{
    readonly double[] draughts = new double[Draughts.Count];

    // Where they last stood with their whole weight on dry ground, while water bears them.
    (double X, double Y)? lastDry;

    /// <summary>What being out on the water as it stops bearing them costs, and from how far out they are not carried over the water but wake on the shore, in tiles.</summary>
    public const double SinkHarm = 10, CarriedWithin = 7;

    /// <summary>How much longer what they eat and drink works for what they wear (Trick.Hours, decision 0283).</summary>
    public double Lasting => Bag.Has(Trick.Hours) ? 4.0 / 3 : 1;

    /// <summary>For how many seconds a draught works yet.</summary>
    public double DraughtFor(Draught what) => draughts[(int)what];

    /// <summary>True while a draught works.</summary>
    public bool Drank(Draught what) => draughts[(int)what] > 0;

    /// <summary>True while they stand on water that bears them.</summary>
    public bool OnWater { get; private set; }

    /// <summary>True while they stand on a pad (Trick.Pads, decision 0283).</summary>
    public bool OnPad => OnWater && Bag.Has(Trick.Pads) && Tiles.IsPad(s.World.GetTile(TileLayer.Object, Num.FloorToInt(Body.X / World.TS), Num.FloorToInt((Body.Y + Body.HalfH - 1) / World.TS)));

    /// <summary>True while they go along the bottom of water that is over their heads, with air about them (Bag.Breathes, decision 0268); and how fast, as a share of their walk.</summary>
    public bool Under => OnWater && !Drank(Draught.WaterWalk) && !OnPad;
    public const double UnderPace = 0.62;

    /// <summary>They drink one. It says whether it was any good to them: not if the last of its kind has hardly begun.</summary>
    public bool Drinks(Draught what)
    {
        double lasts = Draughts.Lasts(what) * Lasting;
        if (what == Draught.None || draughts[(int)what] > lasts * 0.8) return false;
        draughts[(int)what] = lasts;
        s.Kit.Drunk(what);
        return true;
    }

    public override double Suffers(in Hit hit) => (Drank(Draught.Stoneskin) ? Draughts.StoneTakes : 1) * (Drank(Draught.Berserk) ? Draughts.BerserkTakes : 1) * (Bag.Has(Trick.Backs) && Behind(hit) ? BehindTakes : 1);

    // One tick of them all.
    void StepDraughts(double dt)
    {
        for (int k = 1; k < draughts.Length; k++)
        {
            double was = draughts[k];
            if (was <= 0) continue;
            draughts[k] = was - dt < dt / 2 ? 0 : was - dt;
            if (draughts[k] <= 0) s.Kit.Tell(KitMoment.WoreOff, Body.X, Body.Y, k);
            else if (was > Draughts.Warns && draughts[k] <= Draughts.Warns) s.Kit.Tell(KitMoment.WearsOff, Body.X, Body.Y, k);
        }
        // (With air about their head they go through it on its bottom, decision 0268: not through the sea, which is too deep for anybody.)
        bool wades = Alive && Bag.Breathes && !Tiles.IsCoast(s.World.GetTile(TileLayer.Ground, Num.FloorToInt(Body.X / World.TS), Num.FloorToInt((Body.Y + Body.HalfH - 1) / World.TS)));
        bool pads = Alive && Bag.Has(Trick.Pads), bears = Drank(Draught.WaterWalk) || wades || pads;
        Body.Crosses = Layers.None;
        bool dry = !Body.Overlaps(s.World, Body.X, Body.Y);
        OnWater = !dry && s.World.GetTile(TileLayer.Ground, Num.FloorToInt(Body.X / World.TS), Num.FloorToInt((Body.Y + Body.HalfH - 1) / World.TS)) is var under && under != Tiles.None && Tiles.IsEdge[under] && (bears || lastDry != null);
        if (dry) lastDry = bears ? (Body.X, Body.Y) : null;
        else if (!bears && lastDry is { } bank && !IsGoing && !IsRavens && SwallowedBy == 0) Sinks(bank);
        if (bears) Body.Crosses = Drank(Draught.WaterWalk) || wades ? Layers.AnyWater : Layers.Padded;
    }

    // It bears them no longer. (Whoever goes down for good in it lies where they fell, and wakes as anybody does.)
    void Sinks((double X, double Y) bank)
    {
        (lastDry, OnWater) = (null, false);
        s.Kit.Tell(KitMoment.Sinks, Body.X, Body.Y, 0);
        s.Fighting.Land(this, new Hit(SinkHarm, 0, 0, null, Slight: true));
        if (!Alive) return;
        double dx = bank.X - Body.X, dy = bank.Y - Body.Y;
        if (dx * dx + dy * dy <= CarriedWithin * CarriedWithin * World.TS * World.TS && Washed(bank.X, bank.Y)) return;
        StandAt(bank.X, bank.Y);
        SafeFor = Math.Max(SafeFor, SafeOnWaking);
    }
}
