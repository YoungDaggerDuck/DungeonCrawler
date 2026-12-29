// A kind of mass of harder rock (Game.Content's MassKinds), resolved for generation: its layers, each a wall and the ground under it, from the outside in; its hollows, layer by layer; and the one at its heart, if it has one.

using Game.Content;

namespace Game.Gen;

public sealed record MassRule(MassKind Kind, MassLayerRule[] Layers, StructureRule? Heart)
{
    /// <summary>Which layer a place is in, by how deep in the mass it lies and how deep the whole mass goes; `thick` says how much thicker or thinner its layers are there than elsewhere (1: as they are).</summary>
    public int LayerAt(double deep, double deepest, double thick = 1)
    {
        double from = 0;
        for (int k = 0; k < Layers.Length - 1; k++)
        {
            from += Layers[k].Thick(deepest) * thick;
            if (deep < from) return k;
        }
        return Layers.Length - 1;
    }

    /// <summary>How deep a layer begins, in a mass that goes so deep.</summary>
    public double Begins(int layer, double deepest)
    {
        double from = 0;
        for (int k = 0; k < layer; k++) from += Layers[k].Thick(deepest);
        return from;
    }
}
