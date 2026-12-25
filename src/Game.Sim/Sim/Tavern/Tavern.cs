// The tavern of the Sleepy Mole, in Amberhollow (decision 0141; the owner, 24 December 2026: "Tavern, Tavernkeeper, guests and regulars. Actual lively NPCs that come and go, stay random time from 1-4 days! Can chat, some want to trade, some can be paid
// to follow you and help you in battle for a few days!", and: "alive with NPCs also talking to each other and doing stuff!").
//
//   Tavern.Days.cs     the calendar's part in it: who has a bed and for how long, who comes of an evening, who is up and who is out
//   Tavern.Rounds.cs   what somebody does next, of all there is to do, and for how long
//   Tavern.Walks.cs    how they get there
//   Tavern.Breath.cs   what is heard there of itself
//   Tavern.Board.cs    what they ask for on the notice board, and what they give for it
//   Tavern.Hire.cs     who comes along for some days, and talking with them on the way
//   Tavern.Along.cs    how they sit down with the player
//   Tavern.Panic.cs    how they run and hide when the Stranger gets up (Sim/Dare)
//   Tavern.Stranger.cs the Stranger at his table, before and after
//   Tavern.House.cs    the house at work: Holger at his taps, Berit at her stove, Liv with the tray, Nils and the lamps, Ebbe and his songs
//   Tavern.Stalls.cs   who sells at the stalls in the yard, and whose things lie there
//
// People are there only while the player is near enough to see any of them (Near). Nothing goes on while they are away: who would be there by now, and where, is made up as they come back, and nobody can tell. So whatever is to outlast a visit is in the state apart from
// its people. All of it is worked out in pixels from the hollow's north-west corner.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Tavern(GameSession session)
{
    const int TS = World.TS;

    readonly GameSession s = session;
    readonly TavernMap map = new();

    /// <summary>All of it, once somebody has been there; nothing before.</summary>
    public TavernState? State { get; private set; }

    /// <summary>True while the player is in the hollow; and while they are near enough to see any of it.</summary>
    public bool Here => State is { } st && Within(st, 2, 2);
    public bool Near => State is { } st && Within(st, 26, 18);

    /// <summary>All the hours since midnight of the world's first day; and the hour of this day.</summary>
    public double Hours => Calendar.HoursAt(s.Clock + (State?.Slept ?? 0));
    public double Hour => Hours - Math.Floor(Hours / 24) * 24;

    /// <summary>Which day it is, the first being 1.</summary>
    public int DayNo => (int)Math.Floor(Hours / 24) + 1;

    /// <summary>One tick, after everybody has moved.</summary>
    public void Step(in PlayerInput input, double dt)
    {
        if (State == null && s.TickNo % 10 == 0) Look();
        if (State is not { } st) return;
        Sees(st);
        if (!Near)
        {
            st.People.Clear();
            (st.Plays, st.PlaysFor, Chosen) = (false, 0, default);
            if (st.You.Seat >= 0) Empty(st.You);
            if (Talking && !Walks(st.You.With)) Part(st);
            OnTheRoad(st, input, dt);
            return;
        }
        Converse(st, input, dt);
        Sitting(st, input, dt);
        Along(st);
        if (input.InteractPressed && Chosen.Thing != TavernThing.None) Use(Chosen);
        if (st.You.CheersFor > 0) st.You.CheersFor -= dt;
        Days(st);
        Pin(st);
        Music(st, dt);
        Breathe(st, dt);
        for (int k = 0; k < st.People.Count; k++)
            if (!Frightened(st, st.People[k], dt)) Live(st, st.People[k], dt);
        // Whoever goes is gone at the foot of the road, and nowhere else.
        for (int k = st.People.Count - 1; k >= 0; k--)
            if (st.People[k] is { Going: true, There: true } gone && gone.Spot == road) st.People.RemoveAt(k);
        Chosen = Here ? Nearest(st) : Met(st, input);
    }

    // Whether the player is in the hollow, or no further from it than so many tiles, to a side and up or down.
    bool Within(TavernState st, int wide, int high)
    {
        double px = s.Player.Body.X - st.X * TS, py = s.Player.Body.Y - st.Y * TS;
        return px > -wide * TS && py > -high * TS && px < (AmberhollowPlan.Wide + wide) * TS && py < (AmberhollowPlan.High + high) * TS;
    }

    // Away from it there is only whoever walks with the player to be talked to.
    void OnTheRoad(TavernState st, in PlayerInput input, double dt)
    {
        Converse(st, input, dt);
        if (st.You.With == Folk.None) choices.Clear();
        Chosen = Met(st, input);
        if (input.InteractPressed && Chosen.Thing == TavernThing.Person) Talk(st, (Folk)Chosen.Index);
    }

    // Whoever it is, for one tick: they walk, or they are at something, and go on to the next when it has lasted.
    void Live(TavernState st, Guest g, double dt)
    {
        // Whoever talks with the player stops at what they are doing.
        if (st.You.With == g.Who)
        {
            if (g.There) Before(st, g, dt);
            return;
        }
        double before = g.For;
        g.For += dt;
        if (g.Step != GuestStep.There)
        {
            Walk(st, g, dt);
            return;
        }
        Work(st, g, before);
        Before(st, g, dt);
        if (g.For >= g.Stays) Next(st, g);
    }

    // What stands before somebody gets less, and is wanted again when it is gone.
    static void Before(TavernState st, Guest g, double dt)
    {
        if (g.Spot < 0 || !AmberhollowPlan.Spots[g.Spot].Tabled) return;
        if (g.Before is TavernServed.None or TavernServed.EmptyMug or TavernServed.EmptyPlate) g.Waits += dt;
        else if ((g.Lasts -= dt) <= 0)
        {
            (g.Before, g.Lasts) = g.Before switch
            {
                TavernServed.Mug => (TavernServed.HalfMug, st.Chance.Between(24.0, 44.0)),
                TavernServed.HalfMug or TavernServed.Tea => (TavernServed.EmptyMug, 0),
                _ => (TavernServed.EmptyPlate, 0),
            };
            g.Waits = 0;
        }
    }

    /// <summary>Somebody who is there now; nobody if they are not.</summary>
    public Guest? Find(Folk who)
    {
        if (State is { } st)
            foreach (Guest g in st.People)
                if (g.Who == who) return g;
        return null;
    }

    // Whether the player has come to it: there is one in a world, found by the maple in its court.
    void Look()
    {
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS), cx = Num.FloorDiv(px, Chunk.Size), cy = Num.FloorDiv(py, Chunk.Size);
        for (int j = -4; j <= 4; j++)
            for (int i = -4; i <= 4; i++)
            {
                if (s.Census.Count(cx + i, cy + j, Tiles.TavernMaple) == 0 || s.World.GetChunk(cx + i, cy + j) is not { } chunk) continue;
                int at = Array.IndexOf(chunk.Tiles(TileLayer.Object), Tiles.TavernMaple), x = chunk.TileX + at % Chunk.Size - AmberhollowPlan.Tree.X, y = chunk.TileY + at / Chunk.Size - AmberhollowPlan.Tree.Y;
                if (px < x - 26 || py < y - 18 || px >= x + AmberhollowPlan.Wide + 26 || py >= y + AmberhollowPlan.High + 18) continue;
                // One draw of the session's own luck, and from then on the house has its own.
                uint seed = s.Random.NextUInt();
                State = new TavernState { X = x, Y = y, Seed = seed, Chance = new Mulberry32(seed ^ 0x51EE9u) };
                return;
            }
    }

    /// <summary>Puts back what a save says of it.</summary>
    public void Resume(TavernState? state) => State = state;

    /// <summary>All of it that decides what comes next, mixed into a hash; nothing while nobody has been there.</summary>
    internal ulong Mixed(ulong h)
    {
        if (State is not { } st) return h;
        h = Hashing.Mix(h, ((ulong)(uint)st.X << 32) | (uint)st.Y);
        h = Hashing.Mix(h, ((ulong)st.Seed << 32) | st.Chance.State);
        h = Hashing.Mix(h, ((ulong)(uint)st.Day << 32) | (st.Plays ? 1u : 0));
        h = Hashing.Mix(Hashing.Mix(Hashing.Mix(Hashing.Mix(h, st.Slept), st.PlaysFor), st.StrangerBack), st.StrangerStays);
        h = Hashing.Mix(h, ((ulong)(uint)st.Dared << 32) | ((ulong)(uint)st.Hinted << 8) | ((ulong)(uint)st.HintedOf << 2) | (st.Cloaked ? 1u : 0) | (st.Carried ? 2u : 0));
        TavernVisit you = st.You;
        h = Hashing.Mix(h, ((ulong)(uint)you.Seat << 32) | ((ulong)(uint)you.Before << 24) | ((ulong)(uint)you.Left << 20) | ((ulong)(uint)you.Ordered << 12) | ((ulong)(uint)you.Page << 4) | (you.Stood ? 1u : 0));
        h = Hashing.Mix(h, ((ulong)(uint)you.With << 48) | ((ulong)(uint)you.Treated << 24) | (uint)you.Patted);
        h = Hashing.Mix(h, (ulong)(uint)Hash.Text(you.Says));
        foreach (double v in (ReadOnlySpan<double>)[you.SeatFor, you.OutFor, you.FromX, you.FromY, you.TakesFor, you.Waits, you.AskedFor, you.TalksFor, you.RoomUntil, you.SleepsFor, you.CheersFor]) h = Hashing.Mix(h, v);
        for (int k = 0; k < Folks.All.Length; k++)
            if (st.Tie(Folks.All[k].Who) is { } tie) h = Hashing.Mix(Hashing.Mix(h, ((ulong)(uint)Folks.All[k].Who << 32) | tie.Heard), ((ulong)(uint)tie.Met << 40) | ((ulong)(uint)tie.Helped << 20) | (uint)tie.Day ^ ((ulong)tie.Asked << 32) ^ ((ulong)(uint)tie.HelpedOn << 10));
        foreach (TavernShelf shelf in st.Shelves)
        {
            h = Hashing.Mix(Hashing.Mix(h, ((ulong)(uint)shelf.Who << 32) | shelf.Wants), shelf.Since);
            foreach ((ushort item, int price, int left) in shelf.Wares) h = Hashing.Mix(h, ((ulong)item << 48) | ((ulong)(uint)price << 24) | (uint)left);
        }
        h = Hashing.Mix(h, ((ulong)(uint)st.Pinned << 32) | ((ulong)you.Gift << 8) | (uint)you.Gifts);
        h = Hashing.Mix(h, (ulong)(uint)st.PinsIn);
        foreach (TavernNote note in st.Notes)
        {
            h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)Hash.Text(note.Wish.Name)), ((ulong)(uint)note.Place << 56) | ((ulong)(uint)note.Count << 40) | ((ulong)(uint)note.Coins << 20) | ((ulong)(uint)note.Done << 1) | (note.Taken ? 1u : 0));
            h = Hashing.Mix(Hashing.Mix(Hashing.Mix(h, note.Until), ((ulong)(uint)note.At.X << 32) | (uint)note.At.Y), ((ulong)(uint)note.At.Wide << 32) | (uint)note.At.High);
        }
        foreach (Folk keeps in st.Stalls) h = Hashing.Mix(h, (ulong)(uint)keeps);
        foreach (Stay stay in st.Stays) h = Hashing.Mix(Hashing.Mix(Hashing.Mix(h, ((ulong)(uint)stay.Who << 32) | (uint)stay.Bed), stay.From), stay.Until);
        foreach (Guest g in st.People)
        {
            h = Hashing.Mix(h, ((ulong)(uint)g.Who << 48) | ((ulong)(uint)g.Way << 44) | ((ulong)(uint)g.Step << 40) | ((ulong)(uint)g.Before << 36) | ((ulong)(uint)g.Carries << 32) | (uint)g.Spot);
            h = Hashing.Mix(h, ((ulong)(uint)(g.GoalY * AmberhollowPlan.Wide + g.GoalX) << 32) | ((uint)g.ToWay << 28) | ((uint)g.Serves << 16) | ((uint)g.Last << 9) | ((uint)g.Before2 << 1) | (g.Going ? 1u : 0) | (g.ForYou ? 1ul << 63 : 0));
            h = Hashing.Mix(h, ((ulong)(uint)g.Nearest << 32) | (uint)(g.Hide + 1));
            foreach (double v in (ReadOnlySpan<double>)[g.X, g.Y, g.ToX, g.ToY, g.BackX, g.BackY, g.For, g.Stays, g.Walked, g.Lasts, g.Waits, g.Pushes]) h = Hashing.Mix(h, v);
        }
        return h;
    }
}
