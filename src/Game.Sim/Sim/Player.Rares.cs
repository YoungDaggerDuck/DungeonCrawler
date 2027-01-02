// What the rare things creatures leave make of the player themselves (decision 0284; Player.cs is the hub, Trinkets.Rares.cs what goes on by itself): who is stone, who is not seen, who is mist; what comes from behind; and how fast one goes in water, or in a jar.
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Player
{
    /// <summary>After how long on one spot a veil hides them, and they are stone, in seconds; and from how near they are seen all the same, in tiles: under a veil, and in a jar.</summary>
    public const double VeilsAfter = 0.6, StoneAfter = 1.2, VeilSeen = 0.75, JarSeen = 0.55;

    /// <summary>How much of their pace is left to somebody who wades, and to one in a jar; and how much quicker mist is.</summary>
    public const double WadePace = 0.84, JarPace = 0.42, MistPace = 1.0 / 3;

    /// <summary>How much of what comes from behind gets through a moss back, and how much more a salve mends in old wraps.</summary>
    public const double BehindTakes = 0.5, WrapsMend = 1.5;

    /// <summary>They stand there under a grey veil, and have struck at nothing for a moment.</summary>
    public bool Veiled => StillFor >= VeilsAfter && SinceUse >= VeilsAfter && Alive && Bag.Has(Trick.Veils);

    /// <summary>They are a statue.</summary>
    public bool IsStatue => StillFor >= StoneAfter && SinceUse >= StoneAfter && Alive && Bag.Has(Trick.Statue);

    /// <summary>They are mist: for as long as nothing can hit them after a hit.</summary>
    public bool Misty => SafeFor > 0 && Alive && Bag.Has(Trick.Mists);

    /// <summary>From how near somebody sees them, in tiles, at the most; as far as it sees anybody if nothing hides them.</summary>
    public double SeenFrom => s.Trinkets.InJar ? JarSeen : Veiled ? VeilSeen : Leafy ? SeenWithin : double.PositiveInfinity;

    // What is left of their pace by what they walk in, and are in.
    double RarePace => (InWater && !Bag.Has(Trick.Wades) ? WadePace : 1) * (s.Trinkets.InJar ? JarPace : 1);

    // What came the way they look came from behind.
    bool Behind(in Hit hit)
    {
        (double x, double y) = Heading switch { Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), Heading.South => (0.0, 1.0), _ => (0.0, -1.0) };
        double push = Math.Sqrt(hit.PushX * hit.PushX + hit.PushY * hit.PushY);
        return push > 1 && (hit.PushX * x + hit.PushY * y) / push > 0.35;
    }
    /// <summary>What a spade does to earth, whoever wields it: a stroke of it is a block gone.</summary>
    const int SpadeHarm = 900;

    /// <summary>And what a hammer for ore does to a lump of it (decision 0286).</summary>
    const int LumpHarm = 100_000;

    // What goes along with a block of rock they have struck (decision 0284): of earth the two beside it, by a spade; and every so-manyth time all that are round it, by a pick with powder in it.
    void GoesAlong(int x, int y, ushort rock, bool broke)
    {
        ItemKind tool = Held.IsEmpty ? Items.Of(Items.None) : Items.Of(Held.Item);
        if (tool.BurstsEvery > 0 && s.Trinkets.GoesOff(tool.BurstsEvery)) s.Kit.Pops(x, y, tool.Harm);
        if (!tool.Spade || !broke || !Tiles.IsEarthen(rock)) return;
        // Beside it as they face it.
        double dx = Math.Abs((x + 0.5) * World.TS - Body.X), dy = Math.Abs((y + 0.5) * World.TS - Body.Y);
        (int ax, int ay) = dx > dy ? (0, 1) : (1, 0);
        for (int side = -1; side <= 1; side += 2)
            if (Tiles.IsEarthen(s.World.GetTile(TileLayer.Wall, x + ax * side, y + ay * side))) s.Digging.Strike(x + ax * side, y + ay * side, SpadeHarm, heard: false);
    }
}
