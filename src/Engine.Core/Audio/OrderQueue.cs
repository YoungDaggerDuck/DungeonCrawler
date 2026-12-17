// The queue between the game's thread and the mixer's (engine guide §10): one thread puts orders in, the other
// takes them out, and neither ever waits for the other. It is a ring of a fixed size, made once; each side
// moves only its own end, and reads the other's with a volatile read. A queue that is full refuses an order
// rather than wait, and says so.

namespace Engine.Audio;

public sealed class OrderQueue
{
    readonly MixOrder[] ring;
    readonly int mask;
    long head; // the next to take: the mixer's
    long tail; // the next to put: the game's

    /// <summary>A queue of room for a power of two of orders.</summary>
    public OrderQueue(int room = 1024)
    {
        if (room < 2 || (room & (room - 1)) != 0) throw new ArgumentException("A queue's room is a power of two.", nameof(room));
        ring = new MixOrder[room];
        mask = room - 1;
    }

    /// <summary>Puts an order in, from the one thread that posts. False if the queue is full; it never waits.</summary>
    public bool TryPost(in MixOrder order)
    {
        long t = tail;
        if (t - Volatile.Read(ref head) >= ring.Length) return false;
        ring[t & mask] = order;
        Volatile.Write(ref tail, t + 1); // the order is written before the mixer can see it
        return true;
    }

    /// <summary>Takes the next order out, from the one thread that mixes. False if there is none.</summary>
    public bool TryTake(out MixOrder order)
    {
        long h = head;
        if (h == Volatile.Read(ref tail))
        {
            order = default;
            return false;
        }
        order = ring[h & mask];
        Volatile.Write(ref head, h + 1); // the slot is read before the game can write over it
        return true;
    }
}
