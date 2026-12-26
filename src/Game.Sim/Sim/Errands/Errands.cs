// The lines of errands (decision 0156; the owner, 25 December 2026: "Quest lines with some of the NPCs (e.g., fishing, finding flowers for herbologist, etc. that also rewards exploring)", "some should be "lines" where you do one thing, then they ask for next, then next"). Somebody of the
// tavern has something on their mind, which is seen over their head; one asks, they tell it, one says yes or not now, and it is done out in the world; then they are told, give what is due, and have the next thing to ask. What they ask for and say is ErrandLines; talking about it is
// Tavern.Errands.cs; here is what is under way, and how it is known to be done.
//
// Nothing of it begins or ends by itself, and nothing runs out: whoever has said yes has as long as they like.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Errands
{
    const int TS = World.TS;

    readonly GameSession s;
    readonly ErrandState[] lines;

    public Errands(GameSession session)
    {
        s = session;
        lines = [.. Enumerable.Select(ErrandLines.All.ToArray(), static line => new ErrandState { Line = line })];
    }

    /// <summary>Which of them a line is, by its name; −1 if there is none of it.</summary>
    public static int IndexOf(string name)
    {
        for (int k = 0; k < ErrandLines.All.Length; k++)
            if (ErrandLines.All[k].Name == name) return k;
        return -1;
    }

    /// <summary>Every line there is, begun or not; and the same for whoever goes through them each tick.</summary>
    public IReadOnlyList<ErrandState> Lines => lines;
    internal ReadOnlySpan<ErrandState> Each => lines;

    /// <summary>How many errands have been done, of all the lines.</summary>
    public int Finished
    {
        get
        {
            int many = 0;
            foreach (ErrandState line in lines) many += line.Step;
            return many;
        }
    }

    /// <summary>A line by its name.</summary>
    public ErrandState this[string name]
    {
        get
        {
            foreach (ErrandState line in lines)
                if (line.Line.Name == name) return line;
            throw new ArgumentException($"There is no line of errands called '{name}'.");
        }
    }

    /// <summary>True once a line may begin: so many errands are done, and the lines it waits for.</summary>
    public bool Open(ErrandState line)
    {
        if (line.Step > 0 || line.Taken) return true;
        foreach (string name in line.Line.Needs)
            if (!this[name].Over) return false;
        return Finished >= line.Line.After;
    }

    /// <summary>The line somebody has something to ask in, not said yes to yet; the one whose errand is under way that they asked for; and the one whose errand is done and theirs to take. Nothing if there is none.</summary>
    public ErrandState? AskedBy(Folk who)
    {
        foreach (ErrandState line in lines)
            if (line.Line.Who == who && line is { Over: false, Taken: false } && Open(line)) return line;
        return null;
    }

    public ErrandState? UnderWay(Folk who)
    {
        foreach (ErrandState line in lines)
            if (line.Line.Who == who && line is { Over: false, Taken: true } && !(Ready(line) && line.Taker == who)) return line;
        return null;
    }

    public ErrandState? TakenBy(Folk who)
    {
        foreach (ErrandState line in lines)
            if (line is { Over: false, Taken: true } && line.Taker == who && Ready(line)) return line;
        return null;
    }

    /// <summary>What is seen over somebody's head.</summary>
    public ErrandMark MarkOf(Folk who)
    {
        foreach (ErrandState line in lines)
            if (line is { Over: false, Taken: true } && line.Taker == who && Ready(line)) return ErrandMark.Takes;
        foreach (ErrandState line in lines)
            if (line.Line.Who == who && line is { Over: false, Taken: false } && Open(line)) return ErrandMark.Asks;
        return ErrandMark.None;
    }

    /// <summary>True for somebody who is to be found at the tavern by day too, because they have something to ask, or are waiting for something.</summary>
    public bool Wanted(Folk who)
    {
        foreach (ErrandState line in lines)
            if (!line.Over && (line.Line.Who == who && Open(line) || line.Taken && line.Taker == who)) return true;
        return false;
    }

    /// <summary>How much of what is asked for there is: in the bag, or done.</summary>
    public int Has(ErrandState line) => line.Now is not { } now ? 0 : now.Kind == ErrandKind.Bring ? s.Player.Bag.CountInSlots(Items.Named(now.What)!.Id) : now.What == Kinds ? s.Angling.Kinds : line.Done;

    /// <summary>The deed that is to have so many kinds of fish in the book: it counts all there are, whenever they were caught.</summary>
    public const string Kinds = "kinds";

    /// <summary>True once all of it is there.</summary>
    public bool Ready(ErrandState line) => line is { Taken: true, Now: { } now } && Has(line) >= now.Count;

    /// <summary>The errand under way, as the corner of the screen shows it.</summary>
    public Pledge PledgeOf(ErrandState line)
    {
        Errand now = line.Now!;
        return new Pledge(now.Title, now.Kind, now.What, Math.Min(now.Count, Has(line)), now.Count, line.Taker, Nearest(line), Ready(line), line.Line.Who, now.Picture);
    }

    /// <summary>Of the places a line leads to, where nothing has been found yet, the nearest to the player; nowhere if there is none.</summary>
    public (int X, int Y, int Wide, int High) Nearest(ErrandState line)
    {
        (int X, int Y, int Wide, int High) best = default;
        double least = double.MaxValue, px = s.Player.Body.X / TS, py = s.Player.Body.Y / TS;
        foreach (ErrandPlace place in line.Places)
        {
            if (place.Met || place.At.Wide == 0) continue;
            double dx = place.At.X + place.At.Wide / 2.0 - px, dy = place.At.Y + place.At.High / 2.0 - py, far = dx * dx + dy * dy;
            if (far < least) (least, best) = (far, place.At);
        }
        return best;
    }

    /// <summary>The player says yes to what a line asks for now. It says whether that was so.</summary>
    public bool Take(ErrandState line)
    {
        if (line is not { Taken: false, Now: { } now } || !Open(line)) return false;
        (line.Taken, line.Done, line.Shown) = (true, 0, true);
        line.Places = [.. now.Leads.Select(lead => new ErrandPlace(Where(lead)))];
        Begins(line, now);
        return true;
    }

    /// <summary>What a line asked for is handed over: the next of it is there to be asked for, or it is over. It gives back what was done; nothing if it was not.</summary>
    public Errand? HandOver(ErrandState line)
    {
        if (line.Now is not { } now || !Ready(line)) return null;
        if (now is { Kind: ErrandKind.Bring, Keeps: false }) s.Player.Bag.TakeOut(Items.Named(now.What)!.Id, now.Count, s.Player.Slot);
        if (now.TakesBack)
            foreach ((string item, int count) in now.Lends) s.Player.Bag.TakeOut(Items.Named(item)!.Id, count, s.Player.Slot);
        (line.Step, line.Taken, line.Done, line.Places) = (line.Step + 1, false, 0, []);
        Ends(line, now);
        return now;
    }

    // Where a lead leads to: the nearest such place to the tavern, or a stretch of rock; nowhere if there is none.
    (int X, int Y, int Wide, int High) Where(Lead lead) =>
        lead.Where == Lead.Rock ? s.Herbal.RockNear() : s.Tavern.Lies(lead.Where, lead.With.Length > 0 ? Tiles.Named(lead.With)!.Id : Tiles.None) is { } laid ? (laid.X, laid.Y, laid.Width, laid.Height) : default;

    /// <summary>A flower has been found: its place leads nobody there any more, and it counts for the errand that asked for it.</summary>
    internal void Found(Flower flower)
    {
        foreach (ErrandState line in lines)
            if (line is { Taken: true, Now: { } now })
                for (int k = 0; k < now.Leads.Length && k < line.Places.Length; k++)
                    if (now.Leads[k].Flower == flower && !line.Places[k].Met)
                    {
                        line.Places[k] = line.Places[k] with { Met = true };
                        Did("flower");
                        return;
                    }
    }

    // What an errand sets going in the world as it is taken on, and what it leaves behind: each line's own (Errands.Who.cs).
    partial void Begins(ErrandState line, Errand errand);
    partial void Ends(ErrandState line, Errand errand);

    /// <summary>Something has been done that an errand may ask for, by its name.</summary>
    public void Did(string deed, int count = 1) => Counts(ErrandKind.Deed, deed, count);

    /// <summary>A creature has been struck down by the player, or by whoever walks with them.</summary>
    internal void Fell(CreatureKind kind) => Counts(ErrandKind.Slay, kind.Name, 1);

    void Counts(ErrandKind kind, string what, int count)
    {
        foreach (ErrandState line in lines)
            if (line is { Taken: true, Now: { } now } && now.Kind == kind && now.What == what && line.Done < now.Count)
            {
                line.Done = Math.Min(now.Count, line.Done + count);
                if (line.Done == now.Count) Told();
            }
    }

    // All of what an errand asks for is there.
    void Told() => s.Sounds.At(Cues.NoteTaken, s.Player.Body.X, s.Player.Body.Y);

    /// <summary>One tick: three times a second, whether the player stands where they were sent.</summary>
    public void Step()
    {
        if (s.TickNo % 20 != 0) return;
        Wait();
        Dawns();
        Lays();
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
        foreach (ErrandState line in lines)
            if (line is { Taken: true, Done: 0, Now.Kind: ErrandKind.Visit })
                foreach (ErrandPlace place in line.Places)
                    if (px >= place.At.X && py >= place.At.Y && px < place.At.X + place.At.Wide && py < place.At.Y + place.At.High && line.Done == 0)
                    {
                        line.Done = 1;
                        Told();
                    }
    }

    /// <summary>Puts back what a save says of a line.</summary>
    public void Resume(string name, int step, bool taken, int done, IEnumerable<ErrandPlace> places, bool shown)
    {
        ErrandState line = this[name];
        (line.Step, line.Taken, line.Done, line.Shown) = (Math.Clamp(step, 0, line.Line.Errands.Length), taken && step < line.Line.Errands.Length, Math.Max(0, done), shown);
        // One to a lead, however many a save says there were; and where somebody still sits after the last (Errands.Waits.cs).
        int leads = line is { Taken: true, Now: { } now } ? now.Leads.Length : line is { Over: true, Done: > 0 } ? Math.Min(1, places.Count()) : 0;
        line.Places = [.. places.Take(leads), .. Enumerable.Repeat(default(ErrandPlace), Math.Max(0, leads - places.Count()))];
    }

    /// <summary>All of it that decides what comes next, mixed into a hash; nothing of a line nobody has begun.</summary>
    internal ulong Mixed(ulong h)
    {
        for (int k = 0; k < lines.Length; k++)
        {
            ErrandState line = lines[k];
            if (line is { Step: 0, Taken: false }) continue;
            h = Hashing.Mix(h, ((ulong)(uint)k << 48) | ((ulong)(uint)line.Step << 40) | ((ulong)(uint)line.Done << 1) | (line.Taken ? 1u : 0));
            foreach (ErrandPlace place in line.Places)
            {
                h = Hashing.Mix(Hashing.Mix(h, ((ulong)(uint)place.At.X << 32) | (uint)place.At.Y), ((ulong)(uint)place.At.Wide << 32) | ((ulong)(uint)place.At.High << 1) | (place.Met ? 1u : 0));
                if (place.Spot is { } spot) h = Hashing.Mix(h, ((ulong)(uint)spot.X << 32) | (uint)(spot.Y * 8 + place.Dug));
            }
        }
        return h;
    }
}
