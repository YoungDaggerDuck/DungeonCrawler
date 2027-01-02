// The backs (decision 0170, the owner's): beasts under a shell of their land. Four carry Mossdeep about, moss and all: a beetle, a stone with glowcaps on it, one in plates, one with a horn; and the Cinderways have the same four in black stone with fire between. They are sculptures, written out (BackPictures.cs); here is
// what all of them share, and which kinds they are. What each is seen doing is Scene.Backs.cs's.

using Engine.Graphics;
using Game.Content;
using Game.Sim;

namespace Game.Art;

public static class BackArt
{
    /// <summary>How broad its shadow is, in pixels.</summary>
    public const int Broad = 21;

    /// <summary>How far it goes in a whole walk of six steps, in pixels: a small quick one less, and a run more. By that, and not by the clock, its feet go, so that they never slide.</summary>
    public const double Way = 21, SmallWay = 17, RunWay = 31;

    // By creature id: what it is made of, or nothing for one that is no back.
    static readonly BackStuff[] stuff = [.. Creatures.All.Select(kind => kind.Name switch
    {
        "mossback" or "plateback" or "hornback" or "oreback" => BackStuff.Moss,
        "stoneback" => BackStuff.Glowcaps,
        "cinderback" or "slagback" or "emberback" or "scorchback" => BackStuff.Fire,
        _ => BackStuff.None,
    })];

    /// <summary>True for a kind that is one of them.</summary>
    public static bool Draws(ushort kind) => stuff[kind] != BackStuff.None;

    /// <summary>What it carries: moss, moss with glowcaps that give light, or cinders that do.</summary>
    public static BackStuff Of(ushort kind) => stuff[kind];

    public static double WayOf(ushort kind) => kind is Creatures.Plateback or Creatures.Emberback ? SmallWay : Way;

    /// <summary>True for one that lowers a horn to run, and does not bite.</summary>
    public static bool Horned(ushort kind) => kind is Creatures.Hornback or Creatures.Scorchback;

    /// <summary>One that stands, for whoever wants a picture of the kind: a note on the board, the art lab.</summary>
    public static Picture Standing(ushort kind, Facing facing) =>
        new BackPictures(Creatures.Of(kind).Name).Of(facing switch { Facing.Front => Heading.South, Facing.Side => Heading.East, _ => Heading.North }, BackPose.Stand);
}
