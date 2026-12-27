// The shore's finds, and what comes of them (decision 0168; the owner, 27 December 2026: "Maybe some chests and other cool finds too!"). What lies there is Game.Gen's to lay (Washed) and is tiles; each is used with E or a click on the thing itself (Wild.cs), and with nothing else. This holds what is not in the tiles:
// which treasures have been dealt out, which crosses a letter has told of, which squares of the shore have been taken from, and what is under way. By subject:
//
//   Shore.cs           what can be used from where the player is, using it, the step, and what is saved and hashed
//   Shore.Chests.cs    a chest opening, and digging at a cross
//   Shore.Hoards.cs    what a chest or a cask holds, drawn from the table (Hoards.cs), and how it is given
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

    /// <summary>What lies about the player that they could take, open or dig at: one of each thing, whichever of its tiles is near. A clam only while it stands open with its pearl in it.</summary>
    internal void Offers(ref Wild.Search look)
    {
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
        for (int y = py - 3; y <= py + 3; y++)
            for (int x = px - 3; x <= px + 3; x++)
            {
                if (At(x, y) is not { } find || find.X != x || !Ready(find.Kind, x, y)) continue;
                (double fx, double fy) = FootOf(find.Kind, x, y);
                look.Offer(WildThing.Washed, Pack(x, y), fx, fy, find.Kind.Broad, find.Kind.High, 25 + find.Kind.Broad * 0.36);
            }
    }

    /// <summary>The find that lies over a tile, and the tile it itself is on; nothing if none does.</summary>
    public (FindKind Kind, int X)? At(int x, int y)
    {
        ushort tile = s.World.GetTile(TileLayer.Object, x, y);
        if (tile is < Tiles.SeaChest or > Tiles.LastFind) return null;
        int root = Tiles.RootOf(tile, s.World.GetState(TileLayer.Object, x, y), x);
        return Kind(s.World.GetTile(TileLayer.Object, root, y)) is { } kind ? (kind, root) : null;
    }

    // The find a tile is: the captain's chest, which lies under a cross, is opened as any is.
    static FindKind? Kind(ushort tile) => tile == Tiles.CaptainsChest ? Finds.Named("sea-chest") : Finds.Of(tile);

    bool Ready(FindKind kind, int x, int y)
    {
        ushort tile = s.World.GetTile(TileLayer.Object, x, y);
        if (tile is Tiles.SeaChest or Tiles.CaptainsChest or Tiles.SunkenChest) return s.World.GetState(TileLayer.Object, x, y) == 0;
        return !Tiles.IsClam(tile) || Finds.Openness(s.Clock, x, y) >= Finds.OpenEnough;
    }

    // A tile in one number, for Wild: fifteen bits each way.
    static int Pack(int x, int y) => (x & 0x7FFF) | (y & 0x7FFF) << 15;
    static (int X, int Y) Unpack(int packed) => ((packed & 0x7FFF) << 17 >> 17, (packed >> 15 & 0x7FFF) << 17 >> 17);

    /// <summary>The player puts their hands to a find. It says whether anything came of it.</summary>
    internal bool Use(int packed)
    {
        (int x, int y) = Unpack(packed);
        if (At(x, y) is not { } find || find.X != x || !Ready(find.Kind, x, y)) return false;
        ushort tile = s.World.GetTile(TileLayer.Object, x, y);
        (double fx, double fy) = FootOf(find.Kind, x, y);
        switch (tile)
        {
            case Tiles.SeaChest or Tiles.CaptainsChest or Tiles.SunkenChest: return Unlocks(x, y, tile);
            case Tiles.BuriedCross: return DigsAt(x, y);
            case Tiles.CoralClam or Tiles.VioletClam:
                // It goes to the hand; and the clam makes another, by and by (Growths.cs).
                s.World.SetTile(TileLayer.Object, x, y, tile == Tiles.CoralClam ? Tiles.CoralClamBare : Tiles.VioletClamBare);
                s.Sounds.At(Cues.PearlTaken, fx, fy);
                Told?.Invoke(ShoreMoment.PearlTaken, fx, fy, tile);
                Gives(tile == Tiles.CoralClam ? Items.Pearl : Items.MoonPearl, fx, fy - 8);
                return true;
            case Tiles.LetterBottle:
                Clears(find.Kind, x, y);
                ReadsLetter(fx, fy);
                return true;
            case Tiles.GreatShell:
                Clears(find.Kind, x, y);
                s.Sounds.At(Cues.ShellTaken, fx, fy);
                Told?.Invoke(ShoreMoment.ShellTaken, fx, fy, tile);
                Gives(Items.ShellHorn, fx, fy - 6);
                return true;
            default:
                Clears(find.Kind, x, y);
                s.Sounds.At(tile == Tiles.SeaCask ? Cues.CaskBursts : tile == Tiles.NetFloats ? Cues.NetTaken : Cues.TakenApart, fx, fy);
                Told?.Invoke(tile == Tiles.SeaCask ? ShoreMoment.CaskBursts : ShoreMoment.TakenApart, fx, fy, tile);
                Spills(Hoards.Named(find.Kind.Hoard)!, fx, fy - 6);
                return true;
        }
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
        StepChests();
        StepGulls();
        StepChart();
        if (s.TickNo % WashesEvery == 0) Washes();
    }

    internal void Resume(ShoreKept kept)
    {
        dealt.AddRange(kept.Dealt);
        crosses.AddRange(kept.Crosses);
        foreach (ShoreTaken t in kept.Taken) taken[(t.X, t.Y, t.Lies)] = t;
        opening.AddRange(kept.Opening);
        chart = kept.Chart;
    }

    /// <summary>What a save holds of it. The gulls in the air are not saved: they are gone within a second or two, as shots are.</summary>
    public ShoreKept Keep() => new([.. dealt], [.. crosses], [.. taken.Values.OrderBy(t => t.X).ThenBy(t => t.Y).ThenBy(t => t.Lies)], [.. opening], chart);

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
        foreach (ShoreChest c in opening) h = Hashing.Mix(Hashing.Mix(Hashing.Mix(h, (ulong)(uint)c.X), (ulong)(uint)c.Y), (ulong)(uint)c.For);
        foreach (GullDive g in gulls)
        {
            h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)g.In), (ulong)(uint)g.After);
            h = Hashing.Mix(Hashing.Mix(h, g.X), g.Y);
        }
        return chart is { } c_ ? Hashing.Mix(Hashing.Mix(Hashing.Mix(h, (ulong)(uint)c_.X), (ulong)(uint)c_.Y), (ulong)(uint)c_.Row) : h;
    }
}
