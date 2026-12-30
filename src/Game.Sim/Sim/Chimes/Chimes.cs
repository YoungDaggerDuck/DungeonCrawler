// The singing stones (decision 0224; Content's structure `geode`). In the heart of a geode grows a great crystal with something shut up in it, and round it five crystals of other colours, each of which rings with one note. Whoever comes near hears the great one hum: three notes, and each time the crystal whose note it is lights up.
// Rung back in that order (E, or a pick), it hums them again with one more, and once more with another; and then it springs open and gives up what it held. A wrong one jars: it goes dark, and hums again from the first. It asks for nothing, hurts nobody, and waits for as long as one likes.
//
// The five are anybody's to ring at any time; once the great one is open they can be dug up and set down at home, in a row or a song. What is under way is saved and hashed.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Chimes(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How many notes there are; how many it hums the first time; and how many times it asks.</summary>
    public const int Notes = 5, First = 3, Rounds = 3;

    /// <summary>From how near it begins, and how far off the five may stand and somebody still be heard by it, in tiles.</summary>
    public const double Near = 6.5, Round = 11;

    /// <summary>How long before its first note, how long each is, how long it stays dark after a wrong one, how long after a right song before the next, how long it trembles, and how long it waits before it hums again by itself, in seconds.</summary>
    public const double Draws = 0.8, Each = 0.62, JarsFor = 1.3, AnswersFor = 1.5, OpensFor = 2.1, Forgets = 14;

    readonly GameSession s = session;

    public ChimeState? State { get; private set; }

    /// <summary>What there is to be seen and heard: what, where in art pixels, and a number that goes with it.</summary>
    public event Action<ChimeMoment, double, double, int>? Told;

    /// <summary>One tick, after the player has moved.</summary>
    public void Step(double dt)
    {
        if (State == null)
        {
            if (s.TickNo % 20 != 7 || Look() is not { } at) return;
            var song = new int[First + Rounds - 1];
            for (int k = 0; k < song.Length; k++)
            {
                song[k] = s.Random.Below(k == 0 ? Notes : Notes - 1);
                // (Never one twice running.)
                if (k > 0 && song[k] >= song[k - 1]) song[k]++;
            }
            State = new ChimeState { X = at.X, Y = at.Y, Song = song };
        }
        ChimeState st = State;
        double dx = s.Player.Body.X / TS - (st.X + 0.5), dy = s.Player.Body.Y / TS - (st.Y + 0.5), far = Math.Sqrt(dx * dx + dy * dy);
        if (far > Rings.Leaves + 6 || !Tiles.OfHues(s.World.GetTile(TileLayer.Object, st.X, st.Y), Tiles.GreatCrystalFirst))
        {
            State = null;
            return;
        }
        st.For += dt;
        switch (st.Act)
        {
            case ChimeAct.Quiet:
                if (far < Near && s.Player.Alive) Hums(st);
                return;
            case ChimeAct.Hums:
                if (st.For < Draws + Each * st.Hummed) return;
                if (st.Hummed == st.Long)
                {
                    st.Got = 0;
                    st.Does(ChimeAct.Listens);
                    return;
                }
                int note = st.Song[st.Hummed++];
                if (Place(st, note) is { } there)
                {
                    s.Sounds.At(Cues.Chime(note), (there.X + 0.5) * TS, (there.Y + 0.5) * TS, 0.8);
                    Tell(ChimeMoment.Hums, there.X, there.Y, note);
                }
                return;
            case ChimeAct.Listens:
                // Nobody rings anything: it hums it once more, if anybody is there to hear.
                if (st.For > Forgets && far < Near) Hums(st);
                return;
            case ChimeAct.Jars:
                if (st.For >= JarsFor) Hums(st);
                return;
            case ChimeAct.Answers:
                if (st.For >= AnswersFor) Hums(st);
                return;
            case ChimeAct.Opens:
                if (st.For >= OpensFor) Opens(st);
                return;
        }
    }

    static void Hums(ChimeState st)
    {
        (st.Hummed, st.Got) = (0, 0);
        st.Does(ChimeAct.Hums);
    }

    /// <summary>One of the five rung, by its tile, with E or with whatever strikes it. It says whether the great one was listening.</summary>
    internal bool Rings_(int x, int y)
    {
        ushort tile = s.World.GetTile(TileLayer.Object, x, y);
        if (!IsChime(tile)) return false;
        int note = tile - Tiles.ChimeFirst;
        s.Sounds.At(Cues.Chime(note), (x + 0.5) * TS, (y + 0.5) * TS);
        if (State is not { } st || Math.Abs(x - st.X) > Round || Math.Abs(y - st.Y) > Round || st.Act is ChimeAct.Jars or ChimeAct.Answers or ChimeAct.Opens || st.Act == ChimeAct.Hums && st.Hummed < st.Long)
        {
            Tell(ChimeMoment.Rings, x, y, note);
            return false;
        }
        // (Whoever has heard it all need not wait for the last to die away.)
        if (st.Act != ChimeAct.Listens) st.Does(ChimeAct.Listens);
        st.For = 0;
        if (st.Song[st.Got] != note)
        {
            st.Does(ChimeAct.Jars);
            s.Sounds.At(Cues.ChimeJars, (st.X + 0.5) * TS, (st.Y + 0.5) * TS);
            Tell(ChimeMoment.Wrong, x, y, note);
            return true;
        }
        Tell(ChimeMoment.Rings, x, y, note);
        if (++st.Got < st.Long) return true;
        st.Round++;
        bool last = st.Round == Rounds;
        st.Does(last ? ChimeAct.Opens : ChimeAct.Answers);
        s.Sounds.At(last ? Cues.ChimeOpens : Cues.ChimeAnswers, (st.X + 0.5) * TS, (st.Y + 0.5) * TS);
        Tell(last ? ChimeMoment.Trembles : ChimeMoment.Answers, st.X, st.Y, st.Round);
        return true;
    }

    /// <summary>E at the great one: it hums its song again.</summary>
    internal bool Asks(int x, int y)
    {
        if (State is not { } st || (st.X, st.Y) != (x, y) || st.Act is not (ChimeAct.Quiet or ChimeAct.Listens)) return false;
        Hums(st);
        return true;
    }

    // It springs open: what was in its heart is out.
    void Opens(ChimeState st)
    {
        int hue = s.World.GetTile(TileLayer.Object, st.X, st.Y) - Tiles.GreatCrystalFirst;
        s.World.SetTile(TileLayer.Object, st.X, st.Y, (ushort)(Tiles.GreatCrystalOpenFirst + hue));
        double x = (st.X + 0.5) * TS, y = (st.Y + 1) * TS;
        Tell(ChimeMoment.Opens, st.X, st.Y, hue);
        s.Shore.Spills("great-crystal", x, y + 6);
        s.Drops.Burst(Items.Named(Hues.Names[hue] + "-crystal")!.Id, 6, x, y + 4);
        State = null;
    }

    /// <summary>True for one of the five.</summary>
    public static bool IsChime(ushort tile) => tile is >= Tiles.ChimeFirst and < Tiles.ChimeFirst + Notes;

    /// <summary>Whether what a pick does to one of these tiles is to ring it and no more: the five while the great one near them is shut, and the great one itself, which opens for its song alone.</summary>
    internal bool Whole(ushort tile, int x, int y) =>
        Tiles.OfHues(tile, Tiles.GreatCrystalFirst) || IsChime(tile) && State is { } st && Math.Abs(x - st.X) <= Round && Math.Abs(y - st.Y) <= Round;

    // Where the crystal of a note stands: the nearest of its kind to the great one.
    (int X, int Y)? Place(ChimeState st, int note)
    {
        (int X, int Y)? best = null;
        int least = int.MaxValue, round = (int)Round;
        for (int y = st.Y - round; y <= st.Y + round; y++)
            for (int x = st.X - round; x <= st.X + round; x++)
            {
                if (s.World.GetTile(TileLayer.Object, x, y) != Tiles.ChimeFirst + note) continue;
                int far = (x - st.X) * (x - st.X) + (y - st.Y) * (y - st.Y);
                if (far < least) (least, best) = (far, (x, y));
            }
        return best;
    }

    // The nearest great crystal within sight that is shut.
    (int X, int Y)? Look()
    {
        (int cx, int cy) = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        const int round = Rings.Ready / Chunk.Size;
        for (int y = cy - round; y <= cy + round; y++)
            for (int x = cx - round; x <= cx + round; x++)
                for (int hue = 0; hue < Hues.Count; hue++)
                {
                    if (s.Census.Count(x, y, (ushort)(Tiles.GreatCrystalFirst + hue)) == 0) continue;
                    for (int i = 0; i < Chunk.Area; i++)
                    {
                        int tx = x * Chunk.Size + i % Chunk.Size, ty = y * Chunk.Size + i / Chunk.Size;
                        if (s.World.GetTile(TileLayer.Object, tx, ty) == Tiles.GreatCrystalFirst + hue) return (tx, ty);
                    }
                }
        return null;
    }

    void Tell(ChimeMoment moment, int x, int y, int number) => Told?.Invoke(moment, (x + 0.5) * TS, (y + 1) * TS, number);

    internal void Resume(ChimeState? state) => State = state;

    internal ulong Mixed(ulong h)
    {
        if (State is not { } st) return h;
        h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)st.X << 32 | (uint)st.Y), (uint)st.Act | (ulong)(uint)st.Round << 8 | (ulong)(uint)st.Got << 16 | (ulong)(uint)st.Hummed << 24);
        foreach (int note in st.Song) h = Hashing.Mix(h, (ulong)note);
        return Hashing.Mix(h, st.For);
    }
}
