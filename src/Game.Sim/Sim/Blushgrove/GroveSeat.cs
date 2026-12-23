// Where the old man of the Blushgrove is, or is on his way to (Blushgrove.Man.cs).

namespace Game.Sim;

public enum GroveSeat : byte
{
    /// <summary>By the way in, waiting for whoever comes.</summary>
    Gate,

    /// <summary>At his counter.</summary>
    Counter,

    /// <summary>In his chair by the fire.</summary>
    Chair,

    /// <summary>On a cushion at the table under the old cherry.</summary>
    Table,
}
