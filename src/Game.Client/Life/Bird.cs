// One of the meadow's birds (decision 0101): where it is and what it is doing. Flock makes and moves them; nothing of them
// is saved, as nothing of what a place gives of itself is (decision 0075): they are the client's, and decide nothing.

namespace Game.Life;

public enum BirdState { Perched, Ground, Flying, Away }

public sealed class Bird
{
    public required BirdKind Kind { get; init; }
    public required int Id { get; init; }

    /// <summary>Its boldness, drawn as it came.</summary>
    public required double Bold { get; init; }

    public BirdState State;

    /// <summary>Where it is over the ground, in art pixels, and how high over it.</summary>
    public double X, Y, H;

    /// <summary>Which way it faces: 1 east, -1 west.</summary>
    public int Face = 1;

    /// <summary>The tree it sits in, and which perch of it (perched, or flying to one).</summary>
    public Roost? Tree;
    public int Perch;

    /// <summary>How long until it chooses again.</summary>
    public double Timer;

    /// <summary>A small thing it is doing (a blink, a chirp, a peck: a BirdArt frame), for how much longer, and when the next comes.</summary>
    public int Event;
    public double EventLeft, NextEvent;

    /// <summary>A hop on the grass, if it is hopping: from, to, how far into it and how long it takes.</summary>
    public bool Hopping;
    public double HopX0, HopY0, HopX1, HopY1, HopT, HopFor;

    /// <summary>A flight, if it is flying: from, to, how far into it, how long, how high its arc, and what it does at its end.</summary>
    public double FromX, FromY, FromH, ToX, ToY, ToH, FlownFor, FlightFor, Apex, Wings;
    public BirdState Then;
    public Roost? ToTree;
    public int ToPerch;

    /// <summary>A fright it has felt, if any: when it takes flight.</summary>
    public double AlarmAt = -1;

    /// <summary>Whether the player is near, and nearer still: each rolls its chance once, as the player comes.</summary>
    public bool Near, Closer;

    /// <summary>The bird it follows, for one of a pair.</summary>
    public Bird? Leader;
}
