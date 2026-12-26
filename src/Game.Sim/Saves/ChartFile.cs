// map.bin, in a world's folder: every tile the player has seen, as their map shows it (Sim/Chart.cs, decision 0155). It decides nothing, so it need not be of the same save as world.json: one a little later or earlier is as good, and one that cannot be read is
// begun again, with a word to the player. A save writes it whole when something new is on it, on its worker, from sheets that no longer change.
//
// After four letters and a version it is packed (Deflate): the names of the kinds of tile it speaks of; then each sheet, a chunk's size, in order of place: where it lies, and a number for each of its tiles, 0 for one that was not seen, else the kind's place
// among the names, from 1.

using System.IO.Compression;
using System.Text;
using Game.Content;
using Game.Worlds;

namespace Game.Saves;

public static class ChartFile
{
    /// <summary>What a world's map is called in its folder.</summary>
    public const string Name = "map.bin";

    const string Letters = "MAP\n";
    const byte Version = 1;

    public static byte[] Pack(IReadOnlyList<(int Cx, int Cy, ushort[] Kinds)> sheets)
    {
        var place = new Dictionary<ushort, int>();
        var names = new List<string>();
        foreach ((_, _, ushort[] kinds) in sheets)
            foreach (ushort kind in kinds)
                if (kind != Tiles.None && place.TryAdd(kind, names.Count + 1)) names.Add(Tiles.Of(kind).Name);
        using var all = new MemoryStream();
        all.Write(Encoding.ASCII.GetBytes(Letters));
        all.WriteByte(Version);
        using (var w = new BinaryWriter(new DeflateStream(all, CompressionLevel.Optimal, leaveOpen: true), Encoding.UTF8))
        {
            w.Write((ushort)names.Count);
            foreach (string name in names) w.Write(name);
            w.Write(sheets.Count);
            foreach ((int cx, int cy, ushort[] kinds) in sheets.OrderBy(static q => q.Cy).ThenBy(static q => q.Cx))
            {
                w.Write(cx);
                w.Write(cy);
                foreach (ushort kind in kinds) w.Write((ushort)(kind == Tiles.None ? 0 : place[kind]));
            }
        }
        return all.ToArray();
    }

    /// <summary>What a map's bytes hold. It throws InvalidDataException for what is no map; a kind of tile there is no longer counts as not seen.</summary>
    public static List<(int Cx, int Cy, ushort[] Kinds)> Unpack(byte[] bytes)
    {
        int head = Letters.Length + 1;
        if (bytes.Length < head || Encoding.ASCII.GetString(bytes, 0, Letters.Length) != Letters) throw new InvalidDataException("it is not a map");
        if (bytes[Letters.Length] != Version) throw new InvalidDataException($"it is a map of version {bytes[Letters.Length]}, and this version of the game reads {Version}");
        try
        {
            using var r = new BinaryReader(new DeflateStream(new MemoryStream(bytes, head, bytes.Length - head), CompressionMode.Decompress), Encoding.UTF8);
            var kinds = new ushort[r.ReadUInt16() + 1];
            for (int k = 1; k < kinds.Length; k++) kinds[k] = Tiles.Named(r.ReadString())?.Id ?? Tiles.None;
            int many = r.ReadInt32();
            if (many < 0) throw new InvalidDataException("it says that it has fewer sheets than none");
            var sheets = new List<(int, int, ushort[])>();
            for (int n = 0; n < many; n++)
            {
                int cx = r.ReadInt32(), cy = r.ReadInt32();
                var sheet = new ushort[Chunk.Area];
                for (int i = 0; i < sheet.Length; i++)
                {
                    int kind = r.ReadUInt16();
                    if (kind >= kinds.Length) throw new InvalidDataException($"tile {i} of sheet ({cx}, {cy}) is of a kind it does not name");
                    sheet[i] = kinds[kind];
                }
                sheets.Add((cx, cy, sheet));
            }
            return sheets;
        }
        catch (EndOfStreamException)
        {
            throw new InvalidDataException("it ends too soon");
        }
    }
}
