// WAV files of 16-bit samples at 48 kHz, so that what the game plays can be listened to outside it (the renders
// for the owner, engine guide §10). Writing only: the game reads no sound from files.

using System.Buffers.Binary;

namespace Engine.Audio;

public static class Wav
{
    /// <summary>The bytes of a WAV file of samples in [-1, 1] (some channels in turn); what is beyond is held at full scale.</summary>
    public static byte[] Encode(ReadOnlySpan<float> samples, int channels)
    {
        int data = samples.Length * 2;
        var bytes = new byte[44 + data];
        Span<byte> b = bytes;
        "RIFF"u8.CopyTo(b);
        BinaryPrimitives.WriteInt32LittleEndian(b[4..], 36 + data);
        "WAVEfmt "u8.CopyTo(b[8..]);
        BinaryPrimitives.WriteInt32LittleEndian(b[16..], 16);
        BinaryPrimitives.WriteInt16LittleEndian(b[20..], 1); // whole numbers
        BinaryPrimitives.WriteInt16LittleEndian(b[22..], (short)channels);
        BinaryPrimitives.WriteInt32LittleEndian(b[24..], Tape.Rate);
        BinaryPrimitives.WriteInt32LittleEndian(b[28..], Tape.Rate * channels * 2);
        BinaryPrimitives.WriteInt16LittleEndian(b[32..], (short)(channels * 2));
        BinaryPrimitives.WriteInt16LittleEndian(b[34..], 16);
        "data"u8.CopyTo(b[36..]);
        BinaryPrimitives.WriteInt32LittleEndian(b[40..], data);
        for (int i = 0; i < samples.Length; i++)
            BinaryPrimitives.WriteInt16LittleEndian(b[(44 + i * 2)..], (short)Math.Round(Math.Clamp(samples[i], -1f, 1f) * 32767));
        return bytes;
    }

    public static void Write(string path, ReadOnlySpan<float> samples, int channels)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllBytes(path, Encode(samples, channels));
    }
}
