// A chunk as a save holds it (engine guide §8.9): the version of generation that made it, its tiles packed in
// runs, each layer in turn, its tiles' timers (decision 0065), and the JSON of the creatures and drops that stood in
// it if it was put away (ThingsJson.cs). A chunk of rock is a handful of runs. RegionFile.cs holds many of these.
// This is the record of region files of format 2; format 1 had no timers, and is an earlier version's (0065).
//
//   u16                      the version of generation that made it (Chunk.MadeBy; 0 for one made by hand)
//   for each layer:          runs until the layer's 256 tiles are covered, each:
//                              7-bit count (1 to 256), u16 tile id, u8 state
//   7-bit n, then n timers   each: u8 its place in the chunk (y · 16 + x), u8 its layer, i64 the tick it is due,
//                              u32 its lot; in the chunk's order (Chunk.Timers)
//   7-bit n, then n bytes    the JSON of what stands in it; n = 0 when nothing is kept with it
//
// The layers and tile ids are the region file's (RegionNames.cs). Unpack turns them into today's, and lets a timer of
// a layer not known any more go with what was in it; Pack writes today's, or for a test another game's. Anything that
// does not add up is InvalidDataException.

using Game.Content;
using Game.Worlds;

namespace Game.Saves;

public static class ChunkRecord
{
    /// <summary>Packs a chunk's tiles, layer by layer in today's order, its timers, and the JSON of what stands in it.</summary>
    public static byte[] Pack(int madeBy, ushort[][] tiles, byte[][] states, ReadOnlySpan<TileTimer> timers, ReadOnlySpan<byte> things) =>
        Pack(madeBy, tiles, states, timers, things, RegionNames.Today);

    /// <summary>
    /// Packs a chunk under a table of names: the game writes today's; a test writes another's, as an older game would
    /// have, to show that what moved is read by its name. Every layer and tile of today's must have a name there.
    /// </summary>
    public static byte[] Pack(int madeBy, ushort[][] tiles, byte[][] states, ReadOnlySpan<TileTimer> timers, ReadOnlySpan<byte> things, RegionNames names)
    {
        using var stream = new MemoryStream(64 + timers.Length * 14 + things.Length);
        using (var w = new BinaryWriter(stream))
        {
            w.Write((ushort)madeBy);
            for (int fileLayer = 0; fileLayer < names.LayerNames.Count; fileLayer++)
            {
                int layer = names.LayerOf[fileLayer];
                if (layer < 0) throw new ArgumentException($"The layer '{names.LayerNames[fileLayer]}' is not one of today's, and a chunk cannot be written under it.", nameof(names));
                ushort[] t = tiles[layer];
                byte[] st = states[layer];
                for (int i = 0; i < Chunk.Area;)
                {
                    int run = 1;
                    while (i + run < Chunk.Area && t[i + run] == t[i] && st[i + run] == st[i]) run++;
                    w.Write7BitEncodedInt(run);
                    w.Write(names.IdOf(t[i]));
                    w.Write(st[i]);
                    i += run;
                }
            }
            w.Write7BitEncodedInt(timers.Length);
            foreach (TileTimer timer in timers)
            {
                w.Write(timer.Index);
                w.Write((byte)names.FileLayerOf((int)timer.Layer));
                w.Write(timer.Due);
                w.Write(timer.Lot);
            }
            w.Write7BitEncodedInt(things.Length);
            w.Write(things);
        }
        return stream.ToArray();
    }

    /// <summary>Packs a chunk as it stands, with its timers and the JSON of what stands in it.</summary>
    public static byte[] Pack(Chunk chunk, ReadOnlySpan<byte> things) => Pack(chunk, things, RegionNames.Today);

    /// <summary>Packs a chunk as it stands under a table of names: today's, or for a test another game's.</summary>
    public static byte[] Pack(Chunk chunk, ReadOnlySpan<byte> things, RegionNames names)
    {
        var tiles = new ushort[Chunk.Layers][];
        var states = new byte[Chunk.Layers][];
        for (int layer = 0; layer < Chunk.Layers; layer++)
        {
            tiles[layer] = chunk.Tiles((TileLayer)layer);
            states[layer] = chunk.States((TileLayer)layer);
        }
        return Pack(chunk.MadeBy, tiles, states, chunk.Timers, things, names);
    }

    /// <summary>
    /// A new chunk at a place from a record written with a region file's names, with its timers, and the JSON kept
    /// with it (empty if none). It throws InvalidDataException if the record does not add up.
    /// </summary>
    public static Chunk Unpack(byte[] record, int cx, int cy, RegionNames names, out byte[] things)
    {
        try
        {
            using var r = new BinaryReader(new MemoryStream(record, writable: false));
            var chunk = new Chunk(cx, cy) { MadeBy = r.ReadUInt16() };
            for (int fileLayer = 0; fileLayer < names.LayerNames.Count; fileLayer++)
            {
                int layer = names.LayerOf[fileLayer];
                ushort[]? tiles = layer >= 0 ? chunk.Tiles((TileLayer)layer) : null;
                byte[]? states = layer >= 0 ? chunk.States((TileLayer)layer) : null;
                for (int i = 0; i < Chunk.Area;)
                {
                    int run = r.Read7BitEncodedInt();
                    ushort id = r.ReadUInt16();
                    byte state = r.ReadByte();
                    if (run < 1 || run > Chunk.Area - i) throw new InvalidDataException($"a run of {run} tiles does not fit the {Chunk.Area - i} left");
                    if (id >= names.TileOf.Length) throw new InvalidDataException($"the tile id {id} is not in the file's table of {names.TileOf.Length}");
                    if (tiles != null)
                    {
                        Array.Fill(tiles, names.TileOf[id], i, run);
                        Array.Fill(states!, state, i, run);
                    }
                    i += run;
                }
            }
            int timers = r.Read7BitEncodedInt();
            if (timers < 0 || timers > Chunk.Area * names.LayerNames.Count) throw new InvalidDataException($"{timers} timers are more than the chunk has tiles");
            for (int n = 0; n < timers; n++)
            {
                byte index = r.ReadByte();
                int fileLayer = r.ReadByte();
                long due = r.ReadInt64();
                uint lot = r.ReadUInt32();
                if (fileLayer >= names.LayerNames.Count) throw new InvalidDataException($"a timer is of the layer {fileLayer}, and the file names {names.LayerNames.Count}");
                int layer = names.LayerOf[fileLayer];
                if (layer < 0) continue; // its layer is not known any more: it goes with what was in it
                if (chunk.TimerAt(index, (TileLayer)layer) != null) throw new InvalidDataException($"the tile {index} of the layer '{names.LayerNames[fileLayer]}' has two timers");
                chunk.SetTimer(new TileTimer(index, (TileLayer)layer, due, lot));
            }
            int length = r.Read7BitEncodedInt();
            if (length < 0 || length != record.Length - r.BaseStream.Position)
                throw new InvalidDataException($"what stands in it should be {length} bytes, and {record.Length - r.BaseStream.Position} are left");
            things = r.ReadBytes(length);
            return chunk;
        }
        catch (Exception e) when (e is EndOfStreamException or FormatException)
        {
            throw new InvalidDataException($"the chunk ({cx}, {cy}) ends too soon: {e.Message}", e);
        }
    }

    /// <summary>A record written with older names, written again with today's. Its timers, and what stands in it, are kept as they were.</summary>
    public static byte[] Recode(byte[] record, RegionNames names, int cx, int cy)
    {
        Chunk chunk = Unpack(record, cx, cy, names, out byte[] things);
        return Pack(chunk, things);
    }
}
