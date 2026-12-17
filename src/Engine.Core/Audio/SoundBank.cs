// Every sound effect, made from its recipe once, before anything is played (engine guide §10). Take n of a
// sound is made from a source seeded by the sound's name and n, so a bank made twice is the same to the bit,
// and a new sound added to the list changes no other's takes. The mixer reads the bank from its own thread;
// nothing in it changes after it is made.

namespace Engine.Audio;

public sealed class SoundBank
{
    readonly Sound[] all;
    readonly Dictionary<string, int> byName;

    public SoundBank(IEnumerable<SoundDef> defs)
    {
        var made = new List<Sound>();
        byName = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (SoundDef def in defs)
        {
            if (def.Takes < 1) throw new ArgumentException($"The sound \"{def.Name}\" has no takes.");
            if (!byName.TryAdd(def.Name, made.Count)) throw new ArgumentException($"The sound \"{def.Name}\" is named twice.");
            var takes = new Tape[def.Takes];
            for (int i = 0; i < takes.Length; i++) takes[i] = def.Recipe(new Mulberry32(SeedOf(def.Name, i)));
            made.Add(new Sound(made.Count, def, takes));
        }
        all = made.ToArray();
    }

    public IReadOnlyList<Sound> All => all;

    public int Count => all.Length;

    public Sound this[int id] => all[id];

    /// <summary>The sound of a name, or null.</summary>
    public Sound? Named(string name) => byName.TryGetValue(name, out int id) ? all[id] : null;

    /// <summary>The seed take n of a sound is made from: the name's own hash (never the runtime's, which changes from run to run) and n.</summary>
    public static uint SeedOf(string name, int take)
    {
        uint h = 2166136261u; // FNV-1a over the characters
        foreach (char c in name) h = unchecked((h ^ c) * 16777619u);
        return Hash.Bits(unchecked((int)h), take, 0x50D);
    }
}
