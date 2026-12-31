// A being: something of the simulation that has a body, a side and health, and can be hit: the player, a
// creature. What every being has is here; what hitting one does is in Fighting.Land.

using Game.Content;

namespace Game.Sim;

/// <summary>Whose side a being is on. Hostile says who fights whom.</summary>
public enum Side
{
    Player,
    Wild,
    /// <summary>A critter's (decision 0074): hostile to none, and none to it.</summary>
    Critter,
}

public static class Sides
{
    /// <summary>The one small table every hit asks (engine guide §8.5): a being fights only those that are not its friends.</summary>
    public static bool Hostile(Side a, Side b) => a != b && a != Side.Critter && b != Side.Critter;
}

public abstract class Being
{
    /// <summary>Its own number among beings, so that a tie between two goes the same way every time.</summary>
    public int Id { get; init; }

    public Body Body;

    /// <summary>Where the body was a tick ago, for the client to draw it between ticks.</summary>
    public double PreviousX { get; protected set; }
    public double PreviousY { get; protected set; }

    public Side Side { get; init; }

    public double Health { get; set; }
    public double MaxHealth { get; set; }
    public double Armour { get; set; }

    /// <summary>The radius of the circle round its middle that it can be hit in, in art pixels.</summary>
    public virtual double HurtRadius { get; init; }

    public Heading Heading { get; protected set; } = Heading.South;

    /// <summary>Seconds of safety left after the last hit: until it is over, nothing can hit it.</summary>
    public double SafeFor { get; set; }

    /// <summary>Seconds of flash left after the last hit: the client draws it white for as long.</summary>
    public double FlashFor { get; set; }

    /// <summary>True while it is off the ground: it blocks nothing and cannot be hit until it lands.</summary>
    public bool Airborne { get; protected set; }

    public bool Alive => Health > 0;

    /// <summary>How many times as much a hit harms it now as it would another: 1, but for one that has let its guard down, or has some way of keeping it up.</summary>
    public virtual double Suffers(in Hit hit) => 1;

    /// <summary>The being that last hit it.</summary>
    public Being? LastHitBy { get; set; }

    /// <summary>The sounds of its body, by its family: being hurt, and dying.</summary>
    public abstract BodySounds Voice { get; }

    /// <summary>What it does of its own on being hit. What every being does is in Fighting.Land.</summary>
    public virtual void WasHit(in Hit hit) { }

    /// <summary>
    /// Puts back what a save holds of every being beside its body: which way it faces and what follows a hit.
    /// It stands where its body is, as if it had not moved since the last tick.
    /// </summary>
    internal void Resume(Heading heading, double safeFor, double flashFor)
    {
        (Heading, SafeFor, FlashFor) = (heading, safeFor, flashFor);
        (PreviousX, PreviousY) = (Body.X, Body.Y);
    }

    /// <summary>Counts down what follows a hit. Every being's step begins with it.</summary>
    protected void StepHits(double dt)
    {
        SafeFor = Math.Max(0, SafeFor - dt);
        FlashFor = Math.Max(0, FlashFor - dt);
    }
}
