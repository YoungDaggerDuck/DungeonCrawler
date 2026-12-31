// What one folk sets up in a clearing of one shape, and who of them is where (CampPlan.cs; decisions 0216 and 0258). It can be laid the other way round with its clearing, west for east.

namespace Game.Content;

/// <summary>`Chest` is where their chest stands, from the camp's second stage: its west tile.</summary>
public sealed record CampSetting(CampThing[] Things, CampPost[] Posts, (int X, int Y) Chest)
{
    /// <summary>Where their bell hangs, and the west end of the front of their cage; nothing for a folk that has none.</summary>
    public (int X, int Y)? Bell { get; init; }
    public (int X, int Y)? Cage { get; init; }

    /// <summary>What they live in, in the order it is set up: with all of it down, the camp is no more.</summary>
    public CampThing[] Homes { get; } = [.. Things.Where(t => IsHome(t.Tile))];

    /// <summary>The tower one of them is up in (CampAct.Perches); nothing for a folk that has none.</summary>
    public CampThing? Tower { get; } = Things.Any(t => t.Tile == "goblin-tower") ? Things.First(t => t.Tile == "goblin-tower") : null;

    public static bool IsHome(string tile) => tile is "raven-tent" or "goblin-hut";

    /// <summary>The same the other way round, in a clearing so many tiles broad.</summary>
    public CampSetting Turned(int wide)
    {
        int last = wide * World;
        return new CampSetting([.. Things.Select(t => t with { X = wide - t.X - Tiles.Named(t.Tile)!.Wide })],
            [.. Posts.Select(p => p with { X = last - p.X, Way = Other(p.Way), Else = p.Else == default ? default : (last - p.Else.X, p.Else.Y) })], (wide - Chest.X - 2, Chest.Y))
        {
            Bell = Bell is { } b ? (wide - 1 - b.X, b.Y) : null, Cage = Cage is { } g ? (wide - g.X - 3, g.Y) : null,
        };
    }

    // Art pixels to a tile: the simulation's World.TS, which content may not name.
    const int World = 16;

    static SpotWay Other(SpotWay way) => way switch { SpotWay.East => SpotWay.West, SpotWay.West => SpotWay.East, _ => way };
}
