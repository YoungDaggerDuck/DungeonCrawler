// The house of yesterday (decision 0227; Content's YesterdayPlan; picture 121). In a hall in ruins stands a lantern on a stone. In its light the hall is as it once was, and the light goes with whoever carries it (E at the stone): so far round them there are boards under their feet, a fire on the hearth, food on the tables and people who dance; past it there is moss and rubble. What is rubble now was open then:
// so with the lantern one walks into a room that is not there any more, to a chest. What one takes out of its light one keeps.
//
// Once the chest is open they all wave, and a little later the light goes out: the evening is over. The next evening is a day away. Nobody carries the lantern out of the house: past its door it is on its stone again.
//
// The simulation knows of two of these things alone: where the light is, and what of the rubble is not there in it. How the hall looks in it is the client's (Rendering/Yesterday.cs). All of it is saved and hashed. Nothing here draws a chance.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed class Yesterdays(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How far the light goes round whoever carries it, and round its stone while nobody does, in art pixels; how long it takes to go out so far, and to come back.</summary>
    public const double Far = 5.5 * TS, Hint = 1.6 * TS, OpensFor = 1.3, ShutsFor = 0.8;

    /// <summary>How long they wave before the light goes out, and how long until it burns again, in seconds; how long what one has eaten there is good for.</summary>
    public const double WavesFor = 5, DarkFor = 1200, FeastFor = 240;

    readonly GameSession s = session;
    readonly List<YesterHouse> all = [];
    (int Cx, int Cy)? looked;

    public IReadOnlyList<YesterHouse> All => all;

    public event Action<YesterMoment, double, double>? Told;

    /// <summary>The house whose light is out over its hall now, or about to be; the nearest if there were two.</summary>
    public YesterHouse? Lit()
    {
        for (int k = 0; k < all.Count; k++)
            if (all[k] is { Here: true } h && (h.Carried || h.Open > 0)) return h;
        return null;
    }

    /// <summary>Where the light of one is, and how far it goes, in art pixels: none once it is out.</summary>
    public (double X, double Y, double Reach) Light(YesterHouse h)
    {
        (double x, double y) = h.Carried ? (s.Player.Body.X, s.Player.Body.Y) : h.Stone;
        double u = h.Open * h.Open * (3 - 2 * h.Open);
        return (x, y, h.Dark > 0 ? Far * u : Hint + (Far - Hint) * u);
    }

    /// <summary>One tick, after the player has moved.</summary>
    public void Step(double dt)
    {
        if (s.Generation.Plan is not { } plan) return;
        (int, int) chunk = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        if (looked != chunk)
        {
            looked = chunk;
            int x = Num.FloorToInt(s.Player.Body.X / TS), y = Num.FloorToInt(s.Player.Body.Y / TS);
            foreach (Laid laid in plan.PlacedIn(x - Rings.Ready, y - Rings.Ready, x + Rings.Ready, y + Rings.Ready))
                if (plan.Structures.All[laid.Kind].Kind.Name == "yesterday" && !all.Exists(h => h.X == laid.X && h.Y == laid.Y)) all.Add(new YesterHouse { X = laid.X, Y = laid.Y });
        }
        for (int k = 0; k < all.Count; k++) StepOne(all[k], dt);
    }

    void StepOne(YesterHouse h, double dt)
    {
        if (h.Dark > 0)
        {
            h.Dark = Math.Max(0, h.Dark - dt);
            if (h.Dark == 0) Tell(YesterMoment.Burns, h.Stone.X, h.Stone.Y);
        }
        h.Here = Rings.Within(s.Player.Body, h.X, h.Y, YesterdayPlan.Wide, YesterdayPlan.High, h.Here ? Rings.Leaves : Rings.Ready);
        if (!h.Here && !h.Carried && h.Open == 0) return;
        int px = Num.FloorToInt(s.Player.Body.X / TS) - h.X, py = Num.FloorToInt(s.Player.Body.Y / TS) - h.Y;
        bool inside = h.Here && s.Player.Alive && YesterdayPlan.Within(px, py);
        // Nobody carries it out of the house.
        if (h.Carried && !inside) PutsBack(h);
        h.Open = Math.Clamp(h.Open + (h.Carried ? dt / OpensFor : -dt / ShutsFor), 0, 1);
        if (!inside) (h.Ate, h.Waves) = (false, h.Waves > WavesFor - 0.5 ? h.Waves : h.Waves >= 0 ? WavesFor : -1);
        Clears(h, px, py);
        if (h.Waves < 0) return;
        // They wave; and with nobody left in the room that is not there, the light goes out.
        h.Waves += dt;
        if (h.Waves < WavesFor || inside && px >= YesterdayPlan.Rubble[0].X) return;
        (double x, double y, _) = Light(h);
        (h.Carried, h.Waves, h.Dark) = (false, -1, DarkFor);
        s.Note(new Note(NoteKind.Told, "The evening is over. The lantern burns again tomorrow"));
        s.Sounds.At(Cues.LanternOut, x, y);
        Tell(YesterMoment.Out, x, y);
    }

    // What is rubble now is not there in the light, nor where somebody stands; and the chest is there in it alone.
    void Clears(YesterHouse h, int px, int py)
    {
        (double lx, double ly, double reach) = Light(h);
        if (h.Open == 0) reach = 0;
        // Whoever stands among it all the same (the light went out over them) has room round them, and can walk out.
        bool among = px is >= 24 and <= 28 && Array.IndexOf(YesterdayPlan.Rubble, (px, py)) >= 0;
        foreach ((int x, int y) in YesterdayPlan.Rubble)
        {
            // (A tile that is wholly in the light, so that nobody sees it come or go.)
            double dx = (h.X + x + 0.5) * TS - lx, dy = (h.Y + y + 0.5) * TS - ly, clear = reach - 15;
            bool lit = clear > 0 && dx * dx + dy * dy < clear * clear;
            ushort was = s.World.GetTile(TileLayer.Object, h.X + x, h.Y + y), then = YesterdayPlan.Then(x, y);
            // (Whatever anybody has set down there stays.)
            if (was != Tiles.YesterRubble && was != Tiles.None && was != then) continue;
            ushort will = lit ? then : among && Math.Abs(x - px) <= 1 && Math.Abs(y - py) <= 1 || s.Player.Body.Covers(h.X + x, h.Y + y) || s.Mobs.All.Any(m => m.Alive && m.Body.Covers(h.X + x, h.Y + y)) ? Tiles.None : Tiles.YesterRubble;
            if (will != was) s.World.SetTile(TileLayer.Object, h.X + x, h.Y + y, will, will == Tiles.YesterChest && h.Emptied ? (byte)1 : (byte)0);
        }
    }

    void PutsBack(YesterHouse h)
    {
        h.Carried = false;
        s.Sounds.At(Cues.LanternBack, h.Stone.X, h.Stone.Y);
        Tell(YesterMoment.Back, h.Stone.X, h.Stone.Y);
    }

    YesterHouse? Of(int x, int y) => all.Find(h => h.Here && x >= h.X && y >= h.Y && x < h.X + YesterdayPlan.Wide && y < h.Y + YesterdayPlan.High);

    /// <summary>E at the stone: the lantern is taken, or put back.</summary>
    internal bool Takes(int x, int y)
    {
        if (Of(x, y) is not { } h) return false;
        if (h.Dark > 0)
        {
            s.Sounds.At(Cues.LockHolds, h.Stone.X, h.Stone.Y);
            s.Note(new Note(NoteKind.Told, "Its light is out. The evening is over"));
            return true;
        }
        if (h.Carried)
        {
            PutsBack(h);
            return true;
        }
        h.Carried = true;
        if (!h.Known) s.Note(new Note(NoteKind.Told, "A fiddle, quite near. It smells of bread"));
        h.Known = true;
        s.Sounds.At(Cues.LanternTaken, h.Stone.X, h.Stone.Y);
        Tell(YesterMoment.Taken, h.Stone.X, h.Stone.Y);
        return true;
    }

    /// <summary>E at the chest of the room that is not there.</summary>
    internal bool Opens(int x, int y)
    {
        if (Of(x, y) is not { Emptied: false } h) return false;
        h.Emptied = true;
        s.World.SetTile(TileLayer.Object, x, y, Tiles.YesterChest, 1);
        double fx = (x + 0.5) * TS, fy = (y + 1) * TS;
        s.Sounds.At(Cues.ChestCreaks, fx, fy);
        s.Chests.Fills(x, y, s.Chests.DrawnFrom("yesterday"));
        h.Waves = 0;
        s.Note(new Note(NoteKind.Told, "They have all turned round. They are waving"));
        Tell(YesterMoment.Waves, fx, fy);
        return true;
    }

    /// <summary>What can be used in there that is no tile: a place at the long table, once an evening, in the light.</summary>
    internal void Offers(ref Wild.Search look)
    {
        if (Lit() is not { Ate: false, Open: > 0.6 } h) return;
        look.Offer(WildThing.Feast, 0, h.X * TS + 7 * TS, h.Y * TS + 8 * TS, 90, 30, 46);
    }

    internal bool Eats()
    {
        if (Lit() is not { Ate: false } h) return false;
        h.Ate = true;
        s.Player.Drinks(MealKind.Feast, FeastFor);
        s.Player.Health = Math.Min(s.Player.MaxHealth, s.Player.Health + 60);
        double x = h.X * TS + 7 * TS, y = h.Y * TS + 8 * TS;
        s.Sounds.At(Cues.FeastCheers, x, y);
        Tell(YesterMoment.Eats, x, y);
        return true;
    }

    void Tell(YesterMoment moment, double x, double y) => Told?.Invoke(moment, x, y);

    internal void Resume(IEnumerable<YesterHouse> kept)
    {
        all.Clear();
        all.AddRange(kept);
    }

    internal ulong Mixed(ulong hash)
    {
        foreach (YesterHouse h in all)
        {
            if (!h.Told) continue;
            hash = Hashing.Mix(Hashing.Mix(hash, (ulong)(uint)h.X << 32 | (uint)h.Y), (h.Carried ? 1UL : 0) | (h.Emptied ? 2UL : 0) | (h.Ate ? 4UL : 0) | (h.Known ? 8UL : 0));
            foreach (double v in (ReadOnlySpan<double>)[h.Open, h.Waves, h.Dark]) hash = Hashing.Mix(hash, v);
        }
        return hash;
    }
}
