// A walk past every rock with a torch in hand, in the game's own window (decision 0190): what is lit and what is not turns on each stone as one goes by. A gallery written here, a dozen tiles to a rock: a back wall that steps, a block that stands
// alone, four together and a thin wall, on that rock's own floor; its last stretch lies under the sky. The pictures are in build/shots/rocks/film/ (tests/Support/Film.cs says how to make one to be watched).

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class RocksFilmTests
{
    const int TS = World.TS;

    static readonly (ushort Rock, ushort Ore, ushort Floor)[] rocks =
    [
        (Tiles.StoneWall, Tiles.StoneCopper, Tiles.StoneGround), (Tiles.EarthWall, Tiles.StoneCopper, Tiles.EarthGround), (Tiles.MossrockWall, Tiles.MossrockCopper, Tiles.Loam), (Tiles.BasaltWall, Tiles.BasaltCopper, Tiles.Ash),
        (Tiles.RimstoneWall, Tiles.RimstoneTin, Tiles.RimstoneGround), (Tiles.SlateWall, Tiles.SlateWall, Tiles.SlateGround), (Tiles.DeeprockWall, Tiles.DeeprockWall, Tiles.DeeprockGround), (Tiles.WhiteMarbleWall, Tiles.WhiteMarbleWall, Tiles.WhiteMarble),
        (Tiles.RoseMarbleWall, Tiles.RoseMarbleWall, Tiles.RoseMarble), (Tiles.SandstoneWall, Tiles.SandstoneWall, Tiles.SandstoneGround), (Tiles.TurfEarthWall, Tiles.TurfEarthWall, Tiles.SkyGrass),
    ];

    // One stretch: R its rock, O the same with ore in it where it has any, a dot floor; and the way through it, a digit for each place in turn.
    static readonly string[] stretch =
    [
        "RRRRRRRRRRRR",
        "RRRRRRRRRRRR",
        "RRRRRRRRRRRR",
        "RRRRRRRRRRRR",
        "RRRRRRRRRRRR",
        "RRRRRRRRRRRR",
        "RRRRROORRRRR",
        "RR.....RRRRR",
        "R...1......R",
        "............",
        "0...RR....3.",
        "..R.RR......",
        ".........RR.",
        "......2.....",
        "R..........R",
        "RRR......RRR",
        "RRRRRRRRRRRR",
        "RRRRRRRRRRRR",
        "RRRRRRRRRRRR",
        "RRRRRRRRRRRR",
        "RRRRRRRRRRRR",
    ];

    [GpuTest]
    public static void PastEveryRock(Renderer2D renderer)
    {
        int across = stretch[0].Length, wide = rocks.Length * across + 8, high = stretch.Length;
        World world = new TextMap([.. Enumerable.Repeat(new string(',', wide), high)]).ToWorld();
        var places = new List<(int X, int Y)>();
        for (int k = -1; k <= rocks.Length; k++)
        {
            (ushort rock, ushort ore, ushort floor) = rocks[Math.Clamp(k, 0, rocks.Length - 1)];
            var through = new List<(int Turn, int X, int Y)>();
            for (int y = 0; y < high; y++)
                for (int x = 0; x < across; x++)
                {
                    int tx = 4 + k * across + x;
                    if (tx < 0 || tx >= wide) continue;
                    bool past = k < 0 || k == rocks.Length;
                    char c = past ? 'R' : stretch[y][x];
                    world.SetTile(TileLayer.Ground, tx, y, floor);
                    world.SetTile(TileLayer.Wall, tx, y, c == 'R' ? rock : c == 'O' ? ore : Tiles.None);
                    if (char.IsDigit(c)) through.Add((c - '0', tx, y));
                }
            places.AddRange(through.OrderBy(p => p.Turn).Select(p => (p.X, p.Y)));
        }
        var play = new Play(world, places[0]);
        using var film = new Film(renderer, play.Session, false, ["rocks", "film"]) { Step = Film.Watched ? Film.Every : 60 };
        Hands h = film.Hands;
        film.Cut();
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, i == 0 ? new ItemStack(Items.Torch, 12) : ItemStack.Empty);
        h.Tap(Keys.D1).RestPointer();
        // (A torch in hand lights the way in this film, whether it does so in the game yet or not: Look.TorchInHand.)
        h.Playing.Scene.TorchInHand = true;
        h.For(1);
        film.Scene("01-past-every-rock");
        h.For(0.8);
        for (int k = 1; k < places.Count; k++) Check.That(h.Follow(Way(world, places[k - 1], places[k])), $"The explorer walks to ({places[k].X}, {places[k].Y}).");
        h.For(1.2);
        film.Cut();
        Check.That(film.Pictures > 5, "The walk is filmed.");
    }

    // The shortest way from one tile to another over open floor, tile by tile, turning as seldom as may be.
    static List<(int X, int Y)> Way(World world, (int X, int Y) from, (int X, int Y) to)
    {
        var came = new Dictionary<(int, int), (int X, int Y)> { [from] = from };
        var next = new Queue<(int X, int Y)>([from]);
        while (next.Count > 0 && !came.ContainsKey(to))
        {
            (int x, int y) = next.Dequeue();
            foreach ((int dx, int dy) in new[] { (1, 0), (0, 1), (0, -1), (-1, 0) })
                if (!world.IsWall(x + dx, y + dy) && !came.ContainsKey((x + dx, y + dy)))
                {
                    came[(x + dx, y + dy)] = (x, y);
                    next.Enqueue((x + dx, y + dy));
                }
        }
        var way = new List<(int X, int Y)> { to };
        while (way[^1] != from) way.Add(came[way[^1]]);
        way.Reverse();
        return way;
    }
}
