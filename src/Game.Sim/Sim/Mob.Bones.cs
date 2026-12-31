// What only those of bones have about them, and one with a shield (decision 0256; Mob.cs is the hub, States/Heap.cs says what a heap does, States/Calling.cs who calls it up).

using Game.Content;

namespace Game.Sim;

public sealed partial class Mob
{
    /// <summary>True while the lights are on in it, as it lies there: it means to get up again.</summary>
    public bool Lit { get; internal set; }

    /// <summary>For how long it has been getting up, in seconds, from the first stir of it; under 0 while it lies still.</summary>
    public double Up { get; internal set; } = -1;

    /// <summary>True once it has left what it had about it: whoever is called up again has nothing more.</summary>
    public bool Spent { get; internal set; }

    /// <summary>The number of the one that called it up again; 0 for one that walks of itself. As that one falls, so does it.</summary>
    public int CalledBy { get; internal set; }

    /// <summary>Whether it calls somebody at this moment, and whom, by its number.</summary>
    public int Calling { get; internal set; }

    /// <summary>
    /// It has been struck down, or struck as it lay there. The first time one that gets up by itself falls with its light on, and lies there so that it can be struck once more (with next to no health); any other, and that one the second time, is out.
    /// </summary>
    void Falls()
    {
        bool again = State != MobState.Fallen && Kind.GetsUpAfter > 0 && CalledBy == 0, lay = State == MobState.Fallen;
        (Lit, Up, Health) = (again, -1, again ? 1 : 0);
        (Held, BoundFor, StungFor, Leafy) = (0, 0, 0, 0);
        // (Struck as it lies, it does not fall once more: it lies there, and its light is out.)
        if (lay) StateTime = Heap.FallsFor;
        else
        {
            Enter(MobState.Fallen);
            SafeFor = Heap.FallsFor;
        }
    }

    /// <summary>It is put out, and falls where it stands: whoever called it up is no more.</summary>
    internal void Collapses()
    {
        if (State == MobState.Fallen) (Lit, Up, Health) = (false, -1, 0);
        else
        {
            (Lit, Up, Health, CalledBy) = (false, -1, 0, 0);
            Enter(MobState.Fallen);
        }
    }

    /// <summary>It stands again.</summary>
    internal void Stands(double health)
    {
        (Lit, Up, Health, SafeFor) = (false, -1, health, 0.15);
        (Rest, Mind, Taken, Struck) = (0.35, (Ploy.Comes, 0, Mind.Way, 0), 0, 0);
        Enter(MobState.Chase);
    }

    /// <summary>High up under the roof it cannot be got at (BlowKind.Hovers); it is down again before its blow lands.</summary>
    internal void Soars(bool high) => Airborne = high;

    /// <summary>True while its shield is before it: not while it strikes, from the moment its arm is up, nor while it has been knocked silly.</summary>
    public bool ShieldUp => Kind.Shielded && Alive && State is MobState.Idle or MobState.Chase or MobState.Stagger && !Dazed || Kind.Shielded && State == MobState.Attack && StateTime < 0.2;

    /// <summary>Whether its shield stops a hit: one that comes from where it looks, and is nothing heavy, nor all round it.</summary>
    public bool Wards(in Hit hit)
    {
        if (!ShieldUp || hit.Breaks || hit.Within) return false;
        (double hx, double hy) = Heading switch { Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), Heading.South => (0.0, 1.0), _ => (0.0, -1.0) };
        (double px, double py) = hit.By is { } by && Math.Abs(hit.PushX) + Math.Abs(hit.PushY) < 1e-6 ? (Body.X - by.Body.X, Body.Y - by.Body.Y) : (hit.PushX, hit.PushY);
        double far = Math.Sqrt(px * px + py * py);
        return far > 1e-6 && (px * hx + py * hy) / far < -0.45;
    }
}
