// One way a clearing for a raven camp is laid out (CampPlan.cs; decision 0216): the clearing itself, and what stands and who is where in it as the camp grows. A layout can be laid the other way round, west for east.

namespace Game.Content;

public sealed record CampLayout(string Name, string[] Rows, CampThing[] Things, CampPost[] Posts, (int X, int Y) Bell, (int X, int Y) Cage)
{
    public int Wide => Rows[0].Length;
    public int High => Rows.Length;

    /// <summary>The same the other way round, by another name.</summary>
    public CampLayout Turned(string name)
    {
        int wide = Wide, last = wide * World;
        return new CampLayout(name, [.. Rows.Select(r => new string([.. r.Reverse().Select(c => c switch { 'x' => 'y', 'y' => 'x', _ => c })]))],
            [.. Things.Select(t => t with { X = wide - t.X - Tiles.Named(t.Tile)!.Wide })],
            [.. Posts.Select(p => p with { X = last - p.X, Way = Other(p.Way), Else = p.Else == default ? default : (last - p.Else.X, p.Else.Y) })], (wide - 1 - Bell.X, Bell.Y), (wide - Cage.X - 3, Cage.Y));
    }

    // Art pixels to a tile: the simulation's World.TS, which content may not name.
    const int World = 16;

    static SpotWay Other(SpotWay way) => way switch { SpotWay.East => SpotWay.West, SpotWay.West => SpotWay.East, _ => way };
}
