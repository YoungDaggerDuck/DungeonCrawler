// One save, as the main thread hands it to the worker that writes it (Saving.cs): copies of every chunk that
// changed since it was last written (its tiles and their timers), grouped by region with what each region file held before, and the bytes
// of world.json. Nothing in it is shared with the running session but what never changes (a region file's
// records once read), so the worker can take its time. What it wrote comes back as a SaveResult.

using Game.Worlds;

namespace Game.Saves;

public sealed class SaveJob(int save, byte[] world)
{
    /// <summary>A chunk's tiles, states and timers, copied, with the version that made it and the JSON kept with it.</summary>
    public sealed record ChunkCopy(int Cx, int Cy, int MadeBy, ushort[][] Tiles, byte[][] States, TileTimer[] Timers, byte[] Things, long Stamp);

    /// <summary>
    /// A region to write: what its file held before (nothing if there was none, or it could not be read) and the
    /// chunks to write into it. Unfinished if that file was written by a save of this session that did not
    /// finish: it is written over in place, so that the copy kept before stays the one world.json belongs with.
    /// </summary>
    public sealed class Region(int rx, int ry, RegionData? before, bool unfinished = false)
    {
        public int Rx { get; } = rx;
        public int Ry { get; } = ry;
        public RegionData? Before { get; } = before;
        public bool Unfinished { get; } = unfinished;
        public List<ChunkCopy> Chunks { get; } = [];
    }

    /// <summary>The number of this save, written into every file it writes.</summary>
    public int Save { get; } = save;

    /// <summary>world.json's bytes, written last.</summary>
    public byte[] World { get; } = world;

    /// <summary>The regions to write, in order of place.</summary>
    public List<Region> Regions { get; } = [];

    /// <summary>The player's map, whole, if something new is on it since the last save (ChartFile.cs, decision 0155): sheets that no longer change.</summary>
    public IReadOnlyList<(int Cx, int Cy, ushort[] Kinds)>? Chart { get; set; }

    /// <summary>How many chunks this save writes.</summary>
    public int ChunkCount => Regions.Sum(r => r.Chunks.Count);
}
