// A layer of a mass of harder rock, resolved: its wall and the ground under it; and the hollows that stand in rock of that kind, each with how many of all of them it is, and the rare ones, each in one mass of how many.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed record MassLayerRule(MassLayer Kind, ushort Wall, ushort Ground, (StructureRule Rule, int Weight)[] Hollows, (StructureRule Rule, int OneIn)[] Rare)
{
    /// <summary>How thick it is in a mass that goes so deep, in tiles.</summary>
    public double Thick(double deepest) => Num.Clamp(Kind.Share * deepest, Kind.Least, Kind.Most);
}
