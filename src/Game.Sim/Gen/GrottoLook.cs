// How far one square of the shore has been looked at for a grotto (Grottos.Further; decision 0169): what is left of its generator, how often it has looked and may still dig in thought, what it has asked of its tiles, and
// the best it has found. It is kept only until the square is told, so that looking can be spread over many ticks.

using Engine;

namespace Game.Gen;

sealed class GrottoLook
{
    /// <summary>The square's own generator.</summary>
    public required Mulberry32 Chance { get; init; }

    public int Looked { get; set; }
    public int Digs { get; set; }
    public Grotto? Best { get; set; }

    /// <summary>For each tile of the square, what was found when it was asked after: 0 if it was not yet.</summary>
    public required byte[] Asked { get; init; }
}
