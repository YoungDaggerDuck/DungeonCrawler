// A region file as read (RegionFile.cs): its place, the number of the save that wrote it, the names its
// records were written with, and each record by its place in the region.

namespace Game.Saves;

/// <param name="Rx">The region's place across, counted in regions of 32 chunks.</param>
/// <param name="Ry">And down.</param>
/// <param name="Save">The number of the save that wrote it.</param>
/// <param name="Names">The names its records' layers and tile ids stand for.</param>
/// <param name="Records">Each chunk's record (ChunkRecord.cs), by its place in the region: y · 32 + x.</param>
public sealed record RegionData(int Rx, int Ry, int Save, RegionNames Names, IReadOnlyDictionary<int, byte[]> Records);
