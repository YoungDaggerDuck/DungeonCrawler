// What a creature leaves that is worth coming for (decision 0254; the owner, 31 December 2026, of places one goes to once: "I think I like terraria's style more!"). A few kinds have something, now and then, that nobody else has (CreatureKind.Treasure): one in so many of them. How often it was in vain is kept for each kind, and
// whoever has had no luck twice as often as it should take has it with the next for certain, so that nobody hunts for ever. What there is only one of in a world (Items.IsRelic) is left once, and no more after that.

using Engine;
using Game.Content;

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

    /// <summary>As it was when the world was saved.</summary>
    internal void Resume(IEnumerable<(string Kind, int Fell)> saved)
    {
        inVain.Clear();
        foreach ((string kind, int fell) in saved)
            if (Creatures.Named(kind) is { Treasure.Length: > 0 } && fell > 0) inVain[kind] = fell;
    }

    internal ulong Mixed(ulong h)
    {
        foreach ((string kind, int fell) in inVain) h = Hashing.Mix(Hashing.Mix(h, Hash.Text(kind)), fell);
        return h;
    }
}
