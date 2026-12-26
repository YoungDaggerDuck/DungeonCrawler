// What somebody or some place gives the player, and how it is given (decision 0138; the owner, 23 December 2026: "The place should also be rewarding"): it comes to their hand from whoever gives it, they hold it up for a moment, and then it is put on, if
// it is worn and there is room for it, or put into the bag, or taken in, if it is a heart. Meanwhile they stand still and nothing hurts them. One thing at a time: what is given meanwhile waits its turn. How it looks is the client's
// (Rendering/Scene.Giving.cs).

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Giving(GameSession session)
{
    /// <summary>How long it takes to come to the hand, and until it is put on or away, in seconds.</summary>
    public const double Comes = 0.42, Lasts = 2.1;

    readonly GameSession s = session;
    readonly List<Given> waiting = [];

    /// <summary>What is being given now; nothing most of the time.</summary>
    public Given? Now => waiting.Count > 0 ? waiting[0] : null;

    /// <summary>What is given now and what waits, in turn: what a save holds.</summary>
    public IReadOnlyList<Given> All => waiting;

    /// <summary>True while something of a kind is being given, or waits to be.</summary>
    public bool Gives(ushort item)
    {
        foreach (Given given in waiting)
            if (given.Item == item) return true;
        return false;
    }

    /// <summary>Raised as something begins to be given.</summary>
    public event Action<ushort>? Gave;

    /// <summary>Raised as something has been put on, put away or taken in: what it was, and whether that made a set whole.</summary>
    public event Action<ushort, WornSet?>? Took;

    /// <summary>Gives the player something, from a place.</summary>
    public void Give(ushort item, double fromX, double fromY) => waiting.Add(new Given { Item = item, FromX = fromX, FromY = fromY });

    /// <summary>Puts back what was being given as the world was saved.</summary>
    public void Resume(IEnumerable<Given> given)
    {
        waiting.Clear();
        waiting.AddRange(given);
    }

    public void Step(double dt)
    {
        if (Now is not { } now) return;
        Player player = s.Player;
        if (!player.Alive) return;
        if (now.For == 0)
        {
            s.Sounds.At(Cues.GiftGiven, player.Body.X, player.Body.Y);
            Gave?.Invoke(now.Item);
        }
        now.For += dt;
        player.SafeFor = Math.Max(player.SafeFor, 0.2);
        if (now.For < Lasts) return;
        waiting.RemoveAt(0);
        // They go on looking out at us, as they did while they held it up.
        player.LookTo(0, 1);
        WornSet? before = player.Bag.WornSet;
        Put(now.Item);
        WornSet? whole = player.Bag.WornSet is { } set && set != before ? set : null;
        if (whole != null) s.Sounds.At(Cues.SetWhole, player.Body.X, player.Body.Y);
        Took?.Invoke(now.Item, whole);
    }

    // On, in or away.
    void Put(ushort item)
    {
        Player player = s.Player;
        ItemKind kind = Items.Of(item);
        if (kind.Hearts > 0)
        {
            player.GiveHearts(kind.Hearts);
            s.Sounds.At(Cues.HeartGiven, player.Body.X, player.Body.Y);
            return;
        }
        // Into the book, which lies with the map.
        if (kind.Booked)
        {
            s.Angling.Gain(kind.Tackle);
            s.Sounds.At(Cues.PagePressed, player.Body.X, player.Body.Y);
            return;
        }
        s.Sounds.At(Cues.PutOn, player.Body.X, player.Body.Y);
        if (kind.Wear != Wear.None)
            for (int slot = Bag.FirstGear; slot < Bag.AllSlots; slot++)
                if (Bag.WearOf(slot) == kind.Wear && player.Bag[slot].IsEmpty)
                {
                    player.Bag.Put(slot, new ItemStack(item, 1));
                    return;
                }
        if (player.Bag.Add(item, 1) > 0) s.Drops.Spawn(item, 1, player.Body.X, player.Body.Y);
        else s.Note(new Note(NoteKind.Took, Item: item, Count: 1));
    }

    internal ulong Mixed(ulong h)
    {
        foreach (Given given in waiting)
        {
            h = Hashing.Mix(h, 0x617EUL + given.Item);
            foreach (double v in (ReadOnlySpan<double>)[given.FromX, given.FromY, given.For]) h = Hashing.Mix(h, v);
        }
        return h;
    }
}
