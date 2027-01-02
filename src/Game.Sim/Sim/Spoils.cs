// What a creature leaves that is worth coming for (decision 0254; the owner, 31 December 2026, of places one goes to once: "I think I like terraria's style more!"). A few kinds have something, now and then, that nobody else has (CreatureKind.Treasure): one in so many of them. How often it was in vain is kept for each kind, and
// whoever has had no luck twice as often as it should take has it with the next for certain, so that nobody hunts for ever. What there is only one of in a world (Items.IsRelic) is left once, and no more after that.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Spoils(GameSession session)
{
    // How many of a kind have fallen since its treasure was last left, by the kind's name, in the order of the names, so that they are hashed and saved in one order.
    readonly SortedDictionary<string, int> inVain = new(StringComparer.Ordinal);

    /// <summary>How many of each kind have fallen in vain since its treasure was last left.</summary>
    public IReadOnlyDictionary<string, int> InVain => inVain;

    /// <summary>One time in how many, with what the player wears (ItemKind.Lucks, decision 0269): what is left every time is left every time.</summary>
    public int Oftener(int oneIn) => oneIn <= 1 ? oneIn : Math.Max(1, (int)Math.Round(oneIn / (1 + (session.Player.Bag.Of(static k => k.Lucks) + session.Player.Bag.Lucky))));

    /// <summary>A creature has just died: its treasure is thrown down beside it, if it had one.</summary>
    internal void Falls(Mob mob)
    {
        CreatureKind kind = mob.Kind;
        Seldom(mob);
        if (Items.Named(kind.Treasure) is not { } item) return;
        bool once = Items.IsRelic(item.Id);
        if (once && session.Shore.Had(item.Id)) return;
        int fell = inVain.GetValueOrDefault(kind.Name) + 1;
        if (fell < 2 * kind.TreasureOneIn && !Luck.One(session.Random, Oftener(kind.TreasureOneIn)))
        {
            inVain[kind.Name] = fell;
            return;
        }
        inVain.Remove(kind.Name);
        if (once) session.Shore.First(item.Id);
        session.Drops.Burst(item.Id, 1, mob.Body.X, mob.Body.Y);
    }

    // What only some kinds have, and seldom (Rares.cs, decision 0284): counted by the thing, whoever of them fell, and no nearer home than they have it.
    readonly SortedDictionary<string, int> seldom = new(StringComparer.Ordinal);

    /// <summary>How many have fallen in vain since each of the rare things was last left, by its name.</summary>
    public IReadOnlyDictionary<string, int> Seldomly => seldom;

    /// <summary>Raised as something rare has just been left: what, and where, in art pixels.</summary>
    public event Action<ushort, double, double>? Left;

    void Seldom(Mob mob)
    {
        Rare[] rares = Rares.Of(mob.Kind.Name);
        for (int k = 0; k < rares.Length; k++)
        {
            Rare rare = rares[k];
            double far = rare.Beyond * World.TS;
            if (mob.Body.X * mob.Body.X + mob.Body.Y * mob.Body.Y < far * far) continue;
            int fell = seldom.GetValueOrDefault(rare.Item) + 1;
            if (fell < 2 * rare.OneIn && !Luck.One(session.Random, Oftener(rare.OneIn)))
            {
                seldom[rare.Item] = fell;
                continue;
            }
            seldom.Remove(rare.Item);
            ushort item = Items.Named(rare.Item)!.Id;
            session.Drops.Burst(item, 1, mob.Body.X, mob.Body.Y);
            session.Sounds.At(Cues.RareCaught, mob.Body.X, mob.Body.Y);
            Left?.Invoke(item, mob.Body.X, mob.Body.Y);
        }
    }

    /// <summary>As it was when the world was saved.</summary>
    internal void Resume(IEnumerable<(string Kind, int Fell)> saved, IEnumerable<(string Kind, int Fell)> rarely)
    {
        seldom.Clear();
        foreach ((string item, int fell) in rarely)
            if (Rares.Named(item) != null && fell > 0) seldom[item] = fell;
        inVain.Clear();
        foreach ((string kind, int fell) in saved)
            if (Creatures.Named(kind) is { Treasure.Length: > 0 } && fell > 0) inVain[kind] = fell;
    }

    internal ulong Mixed(ulong h)
    {
        foreach ((string kind, int fell) in inVain) h = Hashing.Mix(Hashing.Mix(h, Hash.Text(kind)), fell);
        foreach ((string item, int fell) in seldom) h = Hashing.Mix(Hashing.Mix(h, Hash.Text(item)), -fell);
        return h;
    }
}
