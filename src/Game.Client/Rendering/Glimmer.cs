// The faint light that the hollows of the harder rock have of themselves (decision 0182), before anything in them that shines and before any torch: so that whoever breaks through to one sees at once that there is a room, and how large. It is the floor's that generation
// laid there (Tiles.OfAHollow, its state); what somebody dug out is dark. LightField.Begin lays it.

using Game.Content;

namespace Game.Rendering;

public static class Glimmer
{
    /// <summary>By ground, the light its floor has in a hollow; nothing for any other.</summary>
    static readonly (float R, float G, float B)[] of = Table();

    static (float R, float G, float B)[] Table()
    {
        var table = new (float, float, float)[Tiles.Count];
        table[Tiles.RimstoneGround] = table[Tiles.RimstonePool] = (0.26f, 0.37f, 0.385f);
        table[Tiles.SlateGround] = (0.36f, 0.40f, 0.51f);
        table[Tiles.DeeprockGround] = (0.42f, 0.33f, 0.46f);
        return table;
    }

    /// <summary>True for a ground that has any; and what light it has.</summary>
    public static bool Has(ushort ground) => of[ground].B > 0;
    public static (float R, float G, float B) Of(ushort ground) => of[ground];
}
