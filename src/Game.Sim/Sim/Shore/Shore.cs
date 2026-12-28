// The shore's finds, and what comes of them (decisions 0168 and 0169; the owner, 27 December 2026: "Maybe some chests and other cool finds too!", and of how one gets at them: "Other misc things should drop their items once mined - not e clicked. Clams still e", "Bottle also e!"). What lies there is Game.Gen's to lay (Washed) and is tiles. Most of it is struck
// to pieces as anything is (Digging) and throws out what is in it; a bottle and a clam are taken with E or a click on the thing itself (Wild.cs); a chest is opened (Chests.cs). This holds what is not in the tiles: which treasures have been dealt out, which crosses a letter has told of, which squares of the shore have been taken from, and what is under way. By subject:
//
//   Shore.cs           what can be taken by hand from where the player is, taking it, the step, and what is saved and hashed
//   Shore.Breaks.cs    what is struck to pieces, and digging at a cross
//   Shore.Hoards.cs    what a chest, a cask or a boat holds, drawn from the table (Hoards.cs), and how it is thrown out
//   Shore.Letters.cs   the letters and their crosses, and what the captain's compass points to
//   Shore.Washes.cs    what the sea brings again
//   Shore.Calls.cs     what is called with a horn, a whistle and a chart

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Shore(GameSession session)
{
    const int TS = World.TS;

    readonly GameSession s = session;

    /// <summary>Raised as something happens that is to be seen: what, where in the world in art pixels, and the tile it is about.</summary>
    public event Action<ShoreMoment, double, double, ushort>? Told;

    // ---- what can be used ----

    /// <summary>Where a find's foot is, in art pixels: the middle of the south edge of all its tiles.</summary>
    public static (double X, double Y) FootOf(FindKind kind, int x, int y) => ((x + 0.5 + (kind.Wide % 2 == 0 ? 0.5 : 0)) * TS, (y + 1) * TS - 1);

    /// <summary>What lies about the player that they could take by hand: a letter in its bottle, and a clam's pearl, but only while the clam stands open with it.</summary>
    internal void Offers(ref Wild.Search look)
    {
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
        for (int y = py - 3; y <= py + 3; y++)
            for (int x = px - 3; x <= px + 3; x++)
            {
                if (!Ready(x, y)) continue;
                FindKind find = Finds.Of(s.World.GetTile(TileLayer.Object, x, y))!;
                (double fx, double fy) = FootOf(find, x, y);
                look.Offer(WildThing.Washed, Wild.Pack(x, y), fx, fy, find.Broad, find.High, 25 + find.Broad * 0.36);
            }
    }

    bool Ready(int x, int y) => s.World.GetTile(TileLayer.Object, x, y) switch
    {
        Tiles.LetterBottle => true,
        Tiles.CoralClam or Tiles.VioletClam => Finds.Openness(s.Clock, x, y) >= Finds.OpenEnough,
        _ => false,
    };

    /// <summary>The player puts their hands to one of them. It says whether anything came of it.</summary>
    internal bool Use(int x, int y)
    {
        if (!Ready(x, y)) return false;
        ushort tile = s.World.GetTile(TileLayer.Object, x, y);
        FindKind find = Finds.Of(tile)!;
        (double fx, double fy) = FootOf(find, x, y);
        if (tile == Tiles.LetterBottle)
        {
            Clears(find, x, y);
            ReadsLetter(fx, fy);
            return true;
        }
        // A pearl goes to the hand; and the clam makes another, by and by (Growths.cs).
        s.World.SetTile(TileLayer.Object, x, y, tile == Tiles.CoralClam ? Tiles.CoralClamBare : Tiles.VioletClamBare);
        s.Sounds.At(Cues.PearlTaken, fx, fy);
        Told?.Invoke(ShoreMoment.PearlTaken, fx, fy, tile);
        Gives(tile == Tiles.CoralClam ? Items.Pearl : Items.MoonPearl, fx, fy - 8);
        return true;
    }

    // Something of its own: held up for a moment the first time there is one, and after that picked up as any thing is.
    void Gives(ushort item, double x, double y)
    {
        if (!Has(item)) s.Giving.Give(item, x, y);
        else Drops(item, 1, x, y);
    }

    bool Has(ushort item) => s.Player.Bag.CountOf(item) > 0 || s.Giving.Gives(item);

    // Takes a find off every tile it lies over, and remembers its square.
    void Clears(FindKind kind, int x, int y)
    {
        int west = x - Gen.Washed.Lead(kind.Wide);
        for (int i = 0; i < kind.Wide; i++) s.World.SetTile(TileLayer.Object, west + i, y, Tiles.None);
        Takes(kind, x, y);
    }

    // ---- the step, and what is kept ----

    /// <summary>One tick.</summary>
    public void Step(double dt)
    {
        StepGulls();
        StepChart();
        if (s.TickNo % WashesEvery == 0) Washes();
    }

    internal void Resume(ShoreKept kept)
    {
        dealt.AddRange(kept.Dealt);
        crosses.AddRange(kept.Crosses);
        foreach (ShoreTaken t in kept.Taken) taken[(t.X, t.Y, t.Lies)] = t;
        chart = kept.Chart;
    }

    /// <summary>What a save holds of it. The gulls in the air are not saved: they are gone within a second or two, as shots are.</summary>
    public ShoreKept Keep() => new([.. dealt], [.. crosses], [.. taken.Values.OrderBy(t => t.X).ThenBy(t => t.Y).ThenBy(t => t.Lies)], chart);

    internal ulong Mixed(ulong h)
    {
        foreach (string name in dealt) h = Hashing.Mix(h, (ulong)(uint)Hash.Text(name));
        foreach ((int x, int y) in crosses) h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)x), (ulong)(uint)y);
        // In no order: a table's own is not to be counted on.
        ulong all = 0;
        foreach (ShoreTaken t in taken.Values)
        {
            ulong one = Hashing.Mix(Hashing.Mix(Hashing.Mix(0x5E4FUL, (ulong)(uint)t.X), (ulong)(uint)t.Y), (ulong)t.Lies);
            all += Hashing.Mix(Hashing.Mix(Hashing.Mix(one, (ulong)t.At), (ulong)(uint)t.Times), t.Back ? 1UL : 0UL) * 0x9E3779B97F4A7C15UL;
        }
        h = Hashing.Mix(h, all);
        foreach (GullDive g in gulls)
        {
            h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)g.In), (ulong)(uint)g.After);
            h = Hashing.Mix(Hashing.Mix(h, g.X), g.Y);
        }
        return chart is { } c_ ? Hashing.Mix(Hashing.Mix(Hashing.Mix(h, (ulong)(uint)c_.X), (ulong)(uint)c_.Y), (ulong)(uint)c_.Row) : h;
    }
}
