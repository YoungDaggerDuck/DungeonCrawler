// A region file (engine guide §8.9: chunks kept once generated, run-length packed, in region files of
// 32 × 32 chunks): the records of the chunks in one region (ChunkRecord.cs), under one table of names
// (RegionNames.cs), with a checksum at the end so that a torn or damaged file is known for what it is.
//
//   "SBXR"              4 bytes
//   u16                 the format: 2 (1 had no timers in its records: an earlier version's, decision 0065)
//   i32                 the number of the save that wrote it (world.json's "save")
//   i32, i32            the region's place, counted in regions
//   u8 n                then n layer names, each a u8 length and UTF-8
//   u16 n               then n tile names, each a u8 length and UTF-8: a record's tile id is an index here
//   u16 n               then n records, each a u16 place in the region (y · 32 + x), a u32 length, its bytes
//   u64                 FNV-1a of every byte before it
//
// A file whose save is later than the saves trusted is from a save that did not finish: Read refuses it like
// a damaged one, and Storage reads the copy kept before it (decision 0024). A file of another format is another
// game's, an earlier or a later: Read throws AnotherVersionException, and it is left as it is (decisions 0050 and
// 0065). Peek reads only the header, so that a world being opened can be looked over before anything of it is read
// (SavedGame).

using System.Text;
using Engine;

namespace Game.Saves;

public static class RegionFile
{
    /// <summary>Chunks along a side of a region.</summary>
    public const int Size = 32;

    /// <summary>
    /// The format written, and the only one read: a later one is refused, so that an older game never misreads a newer
    /// save; an earlier one too, since its records have no timers (decision 0065).
    /// </summary>
    public const int Format = 2;

    static ReadOnlySpan<byte> Magic => "SBXR"u8;

    /// <summary>The file's name for a region: r.x.y.bin.</summary>
    public static string NameOf(int rx, int ry) => $"r.{rx}.{ry}.bin";

    /// <summary>The region a chunk is in, and its place in that region (y · 32 + x).</summary>
    public static (int Rx, int Ry, int Slot) Place(int cx, int cy)
    {
        int rx = Num.FloorDiv(cx, Size), ry = Num.FloorDiv(cy, Size);
        return (rx, ry, (cy - ry * Size) * Size + (cx - rx * Size));
    }

    /// <summary>The chunk at a place in a region.</summary>
    public static (int Cx, int Cy) ChunkAt(int rx, int ry, int slot) => (rx * Size + slot % Size, ry * Size + slot / Size);

    /// <summary>A region file's bytes, with today's names, holding these records by their place in the region.</summary>
    public static byte[] Write(int rx, int ry, int save, IReadOnlyDictionary<int, byte[]> records) =>
        Write(rx, ry, save, records, RegionNames.Today);

    /// <summary>
    /// A region file's bytes under a table of names: the game writes today's; a test writes another's, as an
    /// older game would have, to show that ids that moved are read by their names.
    /// </summary>
    public static byte[] Write(int rx, int ry, int save, IReadOnlyDictionary<int, byte[]> records, RegionNames names)
    {
        using var stream = new MemoryStream();
        using (var w = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
        {
            w.Write(Magic);
            w.Write((ushort)Format);
            w.Write(save);
            w.Write(rx);
            w.Write(ry);
            w.Write((byte)names.LayerNames.Count);
            foreach (string name in names.LayerNames) Name(w, name);
            w.Write((ushort)names.TileNames.Count);
            foreach (string name in names.TileNames) Name(w, name);
            w.Write((ushort)records.Count);
            foreach (int slot in records.Keys.Order())
            {
                if (slot < 0 || slot >= Size * Size) throw new ArgumentOutOfRangeException(nameof(records), $"{slot} is not a place in a region.");
                w.Write((ushort)slot);
                w.Write((uint)records[slot].Length);
                w.Write(records[slot]);
            }
        }
        ulong sum = Checksum(stream.GetBuffer().AsSpan(0, (int)stream.Length));
        stream.Write(BitConverter.GetBytes(sum));
        return stream.ToArray();

        static void Name(BinaryWriter w, string name)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(name);
            if (bytes.Length > byte.MaxValue) throw new ArgumentException($"The name '{name}' is too long for a region file.");
            w.Write((byte)bytes.Length);
            w.Write(bytes);
        }
    }

    /// <summary>
    /// Reads a region file's bytes. It throws AnotherVersionException if another version of the game wrote them, and
    /// InvalidDataException if they are not a whole region file, or were written by a save later than the latest the
    /// world knows.
    /// </summary>
    public static RegionData Read(byte[] bytes, int latestSave)
    {
        if (bytes.Length < Magic.Length + 2 + 8) throw new InvalidDataException($"a region file of {bytes.Length} bytes is too short to be one");
        // Its format is known before anything else is checked: a newer game may check its files otherwise.
        if (!bytes.AsSpan(0, Magic.Length).SequenceEqual(Magic)) throw new InvalidDataException("it is not a region file");
        int format = BitConverter.ToUInt16(bytes, Magic.Length);
        if (format > Format) throw new AnotherVersionException(true, $"the region file is of format {format}, which a later version of the game wrote (this one reads {Format})");
        if (format < 1) throw new InvalidDataException($"the region file says it is of format {format}, which no game wrote");
        if (format < Format) throw new AnotherVersionException(false, $"the region file is of format {format}, which an earlier version of the game wrote (this one reads {Format})");
        ulong sum = BitConverter.ToUInt64(bytes, bytes.Length - 8);
        if (sum != Checksum(bytes.AsSpan(0, bytes.Length - 8))) throw new InvalidDataException("the region file is damaged: its checksum does not match");
        try
        {
            using var r = new BinaryReader(new MemoryStream(bytes, 0, bytes.Length - 8, writable: false), Encoding.UTF8);
            r.ReadBytes(Magic.Length + 2);
            int save = r.ReadInt32(), rx = r.ReadInt32(), ry = r.ReadInt32();
            if (save > latestSave) throw new InvalidDataException($"the region file is from save {save}, which did not finish (the world was last saved as {latestSave})");
            var layers = new string[r.ReadByte()];
            for (int i = 0; i < layers.Length; i++) layers[i] = Name(r);
            var tiles = new string[r.ReadUInt16()];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = Name(r);
            int count = r.ReadUInt16();
            var records = new Dictionary<int, byte[]>(count);
            for (int i = 0; i < count; i++)
            {
                int slot = r.ReadUInt16();
                uint length = r.ReadUInt32();
                if (slot >= Size * Size || records.ContainsKey(slot)) throw new InvalidDataException($"the place {slot} in a region is not one, or is there twice");
                if (length > r.BaseStream.Length - r.BaseStream.Position) throw new InvalidDataException($"a record of {length} bytes runs past the file's end");
                records[slot] = r.ReadBytes((int)length);
            }
            if (r.BaseStream.Position != r.BaseStream.Length) throw new InvalidDataException("the region file has bytes after its last record");
            return new RegionData(rx, ry, save, new RegionNames(layers, tiles), records);
        }
        catch (Exception e) when (e is EndOfStreamException or DecoderFallbackException)
        {
            throw new InvalidDataException($"the region file ends too soon: {e.Message}", e);
        }

        static string Name(BinaryReader r) => Encoding.UTF8.GetString(r.ReadBytes(r.ReadByte()));
    }

    /// <summary>
    /// A region file's format and the number of the save that wrote it, from its first bytes alone, without
    /// reading the rest or checking it whole. Nothing if the file is not there, cannot be read just now, is too
    /// short, or is not a region file.
    /// </summary>
    public static (int Format, int Save)? Peek(string path)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            Span<byte> head = stackalloc byte[Magic.Length + 2 + 4];
            if (stream.ReadAtLeast(head, head.Length, throwOnEndOfStream: false) < head.Length || !head[..Magic.Length].SequenceEqual(Magic)) return null;
            return (BitConverter.ToUInt16(head[Magic.Length..]), BitConverter.ToInt32(head[(Magic.Length + 2)..]));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Not there, or held by another program just now: nothing can be said of it from here.
            return null;
        }
    }

    /// <summary>FNV-1a over bytes: 64 bits that change if any byte does.</summary>
    public static ulong Checksum(ReadOnlySpan<byte> bytes)
    {
        ulong h = 14695981039346656037UL;
        foreach (byte b in bytes) h = (h ^ b) * 1099511628211UL;
        return h;
    }
}
