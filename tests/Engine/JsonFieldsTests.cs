// Reading JSON field by field (engine guide §8.9: every field has a default, so an older save still loads): a
// field that is missing gives its default quietly, one of the wrong kind gives its default and is noted as
// lost, one not known is left alone and noted; bytes that are not a JSON object cannot be read at all. And
// numbers written by Utf8JsonWriter come back to the very same bits, which saves need.

using System.Text;
using System.Text.Json;
using Engine;
using Engine.Platform;
using Engine.Testing;

namespace Tests.Engine;

public static class JsonFieldsTests
{
    static JsonFields Of(string json, JsonNotes notes) => JsonFields.Parse(Encoding.UTF8.GetBytes(json), notes, "save");

    [Test]
    public static void AFieldThatIsMissingGivesItsDefault()
    {
        var notes = new JsonNotes();
        JsonFields f = Of("""{ "seed": 7 }""", notes);
        Check.Equal(7, f.Whole("seed", 1), "A field that is there is read.");
        Check.Equal(2.5, f.Number("clock", 2.5), "A number that is missing is its default.");
        Check.Equal(3, f.Whole("tick", 3), "So is a whole number.");
        Check.Equal(true, f.Flag("calm", true), "And a flag.");
        Check.Equal("none", f.Text("name", "none"), "And text.");
        Check.Equal(0, f.List("mobs").Count, "A missing list is empty.");
        Check.Equal(4.0, f.Object("player").Number("x", 4.0), "A missing object's fields are their defaults.");
        Check.That(!notes.Damaged, "Nothing missing is anything lost: an older save simply lacks newer fields.");
        Check.That(notes.Missing.Contains("save.clock") && notes.Missing.Contains("save.player"), "What was missing is noted, quietly.");
        Check.That(!notes.Missing.Contains("save.player.x"), "A missing object is noted once, not again for each of its fields.");
        Check.Equal(5.0, Of("""{ "x": null }""", new JsonNotes()).Number("x", 5.0), "A null is as good as missing.");
    }

    [Test]
    public static void AFieldOfTheWrongKindGivesItsDefaultAndIsNotedAsLost()
    {
        var notes = new JsonNotes();
        JsonFields f = Of("""{ "seed": "seven", "clock": true, "tick": 1.5, "calm": 1, "name": 3, "player": [], "mobs": [ {}, 2, "x" ], "big": 99999999999, "bits": -1 }""", notes);
        Check.Equal(1, f.Whole("seed", 1), "Text is not a whole number.");
        Check.Equal(0.0, f.Number("clock", 0), "True is not a number.");
        Check.Equal(0, f.Whole("tick", 0), "1.5 is not a whole number.");
        Check.Equal(false, f.Flag("calm", false), "1 is not a flag.");
        Check.Equal("", f.Text("name", ""), "3 is not text.");
        Check.Equal(9.0, f.Object("player").Number("x", 9), "A list is not an object.");
        Check.Equal(1, f.List("mobs").Count, "What in a list is not an object is left out.");
        Check.Equal(0, f.Whole("big", 0), "A number too big for an int is not one.");
        Check.Equal(5u, f.Bits("bits", 5), "−1 is not thirty-two bits.");
        Check.That(notes.Damaged, "Each was something lost.");
        Check.Equal(10, notes.Wrong.Count, $"And each was noted: {string.Join("; ", notes.Wrong)}");
        Check.That(notes.Wrong.Contains("save.seed was not a whole number"), "A note says which field and what it should have been.");
    }

    [Test]
    public static void AFieldAFileCannotDoWithoutMakesItUnreadableIfItIsNotThere()
    {
        Check.Equal(7, Of("{ \"seed\": 7 }", new JsonNotes()).Required("seed"), "A whole number that is there is read.");
        foreach (string json in new[] { "{ }", "{ \"seed\": null }", "{ \"seed\": \"x\" }", "{ \"seed\": 1.5 }", "{ \"seed\": 99999999999 }" })
        {
            bool unreadable = false;
            try
            {
                Of(json, new JsonNotes()).Required("seed");
            }
            catch (InvalidDataException)
            {
                unreadable = true;
            }
            Check.That(unreadable, $"A file of {json} cannot do without its seed: it is unreadable, not given a seed of 0 or 1.");
        }
    }

    [Test]
    public static void AFieldNotKnownIsLeftAloneAndNoted()
    {
        var notes = new JsonNotes();
        JsonFields f = Of("""{ "seed": 2, "fromANewerGame": { "a": 1 }, "typo": 3 }""", notes);
        f.OnlyKnown("seed");
        Check.Equal(2, f.Whole("seed", 0), "What is known is read.");
        Check.That(notes.Unknown.SequenceEqual(["save.fromANewerGame", "save.typo"]), $"What is not known is noted: {string.Join(", ", notes.Unknown)}.");
        Check.That(!notes.Damaged, "And is not anything lost.");
    }

    [Test]
    public static void BytesThatAreNotAJsonObjectCannotBeRead()
    {
        foreach (string bytes in new[] { "", "{", "[1, 2]", "42", "{ \"a\": }", "\u0000\u0001" })
        {
            bool unreadable = false;
            try
            {
                JsonFields.Parse(Encoding.UTF8.GetBytes(bytes), new JsonNotes(), "save");
            }
            catch (InvalidDataException)
            {
                unreadable = true;
            }
            Check.That(unreadable, $"'{bytes}' cannot be read as a save.");
        }
        Check.Equal(1, Of("""{ "a": 1, /* said */ }""", new JsonNotes()).Whole("a", 0), "A comment and a trailing comma, as a hand might leave, are let be.");
    }

    [Test]
    public static void NumbersWrittenComeBackToTheSameBits()
    {
        var values = new List<double> { 0.0, -0.0, 1.0, -1.0, 0.1, 1.0 / 3, Math.PI, double.Epsilon, -double.Epsilon, double.MaxValue, double.MinValue, 1e-310, 123456789.123456789, 16.000000000000004 };
        var random = new Mulberry32(99);
        while (values.Count < 60_000)
        {
            ulong bits = ((ulong)random.NextUInt() << 32) | random.NextUInt();
            double value = BitConverter.UInt64BitsToDouble(bits);
            if (double.IsFinite(value)) values.Add(value);
            // And values of the size a game has: places in pixels, seconds, speeds.
            values.Add((random.Next() - 0.5) * 20000);
            values.Add(random.Next() / 60);
        }
        using var stream = new MemoryStream();
        using (var w = new Utf8JsonWriter(stream))
        {
            w.WriteStartObject();
            for (int i = 0; i < values.Count; i++) w.WriteNumber("v" + i, values[i]);
            w.WriteEndObject();
        }
        var notes = new JsonNotes();
        JsonFields f = JsonFields.Parse(stream.ToArray(), notes, "numbers");
        int differ = 0;
        for (int i = 0; i < values.Count; i++)
            if (BitConverter.DoubleToUInt64Bits(f.Number("v" + i, double.NaN)) != BitConverter.DoubleToUInt64Bits(values[i])) differ++;
        Check.Equal(0, differ, $"Every one of {values.Count} numbers, written and read again, has the same bits, −0 and the smallest among them.");
        Check.That(!notes.Damaged, "None was taken for anything but a number.");
    }
}
