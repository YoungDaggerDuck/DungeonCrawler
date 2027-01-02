// How fast the player goes, and how much better they do, with what lies in the far lands' chests (decision 0283; Player.cs is the hub): skates on ice, sandals that get into their stride, and a stone that is of use where the sun is.
using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Player
{
    /// <summary>How much faster skates are on ice, and a messenger's sandals once they are in their stride; after how many seconds they are; how much better whoever has the sun stone on hits and digs under the open sky, and after how many seconds there a heart comes back.</summary>
    public const double Skates = 0.80, Flies = 1.0 / 3, FliesAfter = 3, Suns = 0.15, SunsEvery = 14;

    /// <summary>For how long they have walked without a stop, in seconds, as far as it matters to what they wear. Saved and hashed.</summary>
    public double RunFor { get; private set; }

    /// <summary>True once they are in their stride.</summary>
    public bool InStride => RunFor >= FliesAfter && Bag.Has(Trick.Runs);

    /// <summary>True while they skate: on ice, with no boards over it.</summary>
    public bool Skating => Bag.Has(Trick.Skates) && Slip.Smooth(s.World, Body.X, Body.Y) && s.World.GetTile(TileLayer.Floor, Num.FloorToInt(Body.X / World.TS), Num.FloorToInt(Body.Y / World.TS)) == Tiles.None;

    /// <summary>How much better they do for the sun stone they wear: under the open sky, and nowhere else.</summary>
    public double Sunned => Bag.Has(Trick.Suns) && Tiles.IsSky[s.World.GetTile(TileLayer.Ground, Num.FloorToInt(Body.X / World.TS), Num.FloorToInt(Body.Y / World.TS))] ? Suns : 0;

    // What is added to how fast they walk.
    double FarPace => (Skating ? Skates : 0) + (InStride ? Flies : 0) + s.Trinkets.Hastens;

    // Once the step is done: whether they have gone on. (Whoever leans on a wall is not running.)
    void StepStride(double dt) => RunFor = Walking && Striding ? Math.Min(FliesAfter, RunFor + dt) : 0;
}
