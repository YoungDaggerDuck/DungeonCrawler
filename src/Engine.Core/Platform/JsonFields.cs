// Reading a JSON object field by field, each with a default (engine guide §8.9: every new field has a default,
// so an older save still loads). Nothing here throws for a field that is missing or of the wrong kind: it
// gives the default and notes what it did (JsonNotes.cs), so that a caller can say so. A file that is not
// JSON at all is another matter: Parse throws, and Storage takes the file for unreadable.
//
// It is written by hand on JsonDocument rather than by reflection, so that every field's default is in the
// code beside its name, and nothing depends on what a trimmed build keeps (decision 0025).

using System.Text.Json;

namespace Engine.Platform;

public sealed class JsonFields
{
    static readonly JsonDocumentOptions Tolerant = new() { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip };

    readonly JsonElement element;
    readonly bool isObject, quiet;

    /// <summary>Where what was not as it should be is noted. Every object read from one file shares it.</summary>
    public JsonNotes Notes { get; }

    /// <summary>Where this object is in its file, for the notes: "player", "mobs[2]".</summary>
    public string Where { get; }

    public JsonFields(JsonElement element, JsonNotes notes, string where) : this(element, notes, where, quiet: false) { }

    JsonFields(JsonElement element, JsonNotes notes, string where, bool quiet)
    {
        this.element = element;
        isObject = element.ValueKind == JsonValueKind.Object;
        this.quiet = quiet;
        Notes = notes;
        Where = where;
    }

    /// <summary>
    /// The object a file holds. It throws InvalidDataException if the bytes are not JSON or not an object:
    /// the file cannot be read at all.
    /// </summary>
    public static JsonFields Parse(byte[] bytes, JsonNotes notes, string where)
    {
        JsonElement root;
        try
        {
            using JsonDocument document = JsonDocument.Parse(bytes, Tolerant);
            root = document.RootElement.Clone();
        }
        catch (JsonException e)
        {
            throw new InvalidDataException($"{where} is not JSON: {e.Message}", e);
        }
        if (root.ValueKind != JsonValueKind.Object) throw new InvalidDataException($"{where} does not hold a JSON object.");
        return new JsonFields(root, notes, where);
    }

    /// <summary>
    /// A whole number the file cannot do without, such as which world it is. If it is missing or not a whole
    /// number, InvalidDataException: the file is taken for unreadable, and the copy kept before it is read.
    /// </summary>
    public int Required(string name)
    {
        if (isObject && element.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int n)) return n;
        throw new InvalidDataException($"{Where}.{name} is not there or is not a whole number, and it cannot do without it");
    }

    /// <summary>True if the object has a field of this name.</summary>
    public bool Has(string name) => isObject && element.TryGetProperty(name, out _);

    bool TryGet(string name, out JsonElement value)
    {
        value = default;
        if (isObject && element.TryGetProperty(name, out value) && value.ValueKind != JsonValueKind.Null) return true;
        if (!quiet) Notes.Missing.Add($"{Where}.{name}");
        return false;
    }

    T Wrong<T>(string name, string wanted, T fallback)
    {
        Notes.Wrong.Add($"{Where}.{name} was not {wanted}");
        return fallback;
    }

    /// <summary>A number. One that is not finite is wrong.</summary>
    public double Number(string name, double fallback)
    {
        if (!TryGet(name, out JsonElement v)) return fallback;
        return v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out double d) && double.IsFinite(d) ? d : Wrong(name, "a number", fallback);
    }

    /// <summary>A whole number that fits an int.</summary>
    public int Whole(string name, int fallback)
    {
        if (!TryGet(name, out JsonElement v)) return fallback;
        return v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int n) ? n : Wrong(name, "a whole number", fallback);
    }

    /// <summary>A whole number that fits a long.</summary>
    public long Long(string name, long fallback)
    {
        if (!TryGet(name, out JsonElement v)) return fallback;
        return v.ValueKind == JsonValueKind.Number && v.TryGetInt64(out long n) ? n : Wrong(name, "a whole number", fallback);
    }

    /// <summary>Thirty-two bits, as a whole number from 0 to 4294967295.</summary>
    public uint Bits(string name, uint fallback)
    {
        if (!TryGet(name, out JsonElement v)) return fallback;
        return v.ValueKind == JsonValueKind.Number && v.TryGetUInt32(out uint n) ? n : Wrong(name, "a whole number from 0 to 4294967295", fallback);
    }

    /// <summary>True or false.</summary>
    public bool Flag(string name, bool fallback)
    {
        if (!TryGet(name, out JsonElement v)) return fallback;
        return v.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => Wrong(name, "true or false", fallback),
        };
    }

    /// <summary>A string.</summary>
    public string Text(string name, string fallback)
    {
        if (!TryGet(name, out JsonElement v)) return fallback;
        return v.ValueKind == JsonValueKind.String ? v.GetString() ?? fallback : Wrong(name, "text", fallback);
    }

    /// <summary>
    /// An object inside this one. If it is missing or not an object, what comes back is an empty object whose
    /// every field gives its default without a further note.
    /// </summary>
    public JsonFields Object(string name)
    {
        string where = $"{Where}.{name}";
        if (!TryGet(name, out JsonElement v)) return new JsonFields(default, Notes, where, quiet: true);
        if (v.ValueKind == JsonValueKind.Object) return new JsonFields(v, Notes, where, quiet);
        Notes.Wrong.Add($"{where} was not an object");
        return new JsonFields(default, Notes, where, quiet: true);
    }

    /// <summary>A list of objects. What in it is not an object is noted and left out; a missing list is empty.</summary>
    public IReadOnlyList<JsonFields> List(string name)
    {
        if (!TryGet(name, out JsonElement v)) return [];
        if (v.ValueKind != JsonValueKind.Array) return Wrong<IReadOnlyList<JsonFields>>(name, "a list", []);
        var list = new List<JsonFields>();
        int i = 0;
        foreach (JsonElement item in v.EnumerateArray())
        {
            string where = $"{Where}.{name}[{i++}]";
            if (item.ValueKind == JsonValueKind.Object) list.Add(new JsonFields(item, Notes, where, quiet));
            else Notes.Wrong.Add($"{where} was not an object");
        }
        return list;
    }

    /// <summary>A list of strings. What in it is not one is noted and left out; a missing list is empty.</summary>
    public IReadOnlyList<string> Texts(string name)
    {
        if (!TryGet(name, out JsonElement v)) return [];
        if (v.ValueKind != JsonValueKind.Array) return Wrong<IReadOnlyList<string>>(name, "a list", []);
        var list = new List<string>();
        int i = 0;
        foreach (JsonElement item in v.EnumerateArray())
        {
            string where = $"{Where}.{name}[{i++}]";
            if (item.ValueKind == JsonValueKind.String && item.GetString() is { } text) list.Add(text);
            else Notes.Wrong.Add($"{where} was not text");
        }
        return list;
    }

    /// <summary>Notes every field that is not one of these: a newer file's, or a mistake. They are left alone.</summary>
    public void OnlyKnown(params string[] known)
    {
        if (!isObject) return;
        foreach (JsonProperty field in element.EnumerateObject())
            if (Array.IndexOf(known, field.Name) < 0) Notes.Unknown.Add($"{Where}.{field.Name}");
    }
}
