// The explorer with a torch, carried round some rock: what the light of the game does to it (milestone 26). The room and the way are written in tools/mockups/relief-room.txt, so that a mock-up of another light can walk the same way in the same room.
// The pictures are in build/shots/light/now/, one art pixel to a pixel; and for a mock-up, the bearer and the flame as the game draws them (build/shots/sprites/).

using System.Globalization;
using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class LightFilmTests
{
    const int TS = World.TS;
    const double Pace = 3.0, Rate = 30; // tiles a second, pictures a second

    static (World World, string[] Walls, (double X, double Y)[] Way) Room()
    {
        string[] lines = File.ReadAllLines(Repo.PathOf("tools", "mockups", "relief-room.txt"));
        int gap = Array.IndexOf(lines, ""), next = Array.IndexOf(lines, "", gap + 1), last = Array.IndexOf(lines, "", next + 1);
        string[] walls = lines[..gap], floors = lines[(gap + 1)..next];
        World world = new TextMap(floors).ToWorld();
        for (int y = 0; y < walls.Length; y++)
            for (int x = 0; x < walls[y].Length; x++)
                world.SetTile(TileLayer.Wall, x, y, walls[y][x] switch { '#' => Tiles.StoneWall, 'E' => Tiles.EarthWall, 'O' => Tiles.StoneCopper, _ => Tiles.None });
        foreach (string[] thing in lines[(last + 1)..].Where(l => l.Length > 0).Select(l => l.Split(' ')))
            world.SetTile(TileLayer.Object, int.Parse(thing[0], CultureInfo.InvariantCulture), int.Parse(thing[1], CultureInfo.InvariantCulture), Tiles.Named(thing[2] switch
            {
                "lump-small" => Tiles.Of(Tiles.LumpFirst).Name, "lump-small-earth" => Tiles.Of((ushort)(Tiles.LumpFirst + 4)).Name,
                "lump-middle" => Tiles.Of((ushort)(Tiles.LumpFirst + Tiles.LumpRocks)).Name, "lump-middle-earth" => Tiles.Of((ushort)(Tiles.LumpFirst + Tiles.LumpRocks + 4)).Name,
                var name => name,
            })!.Id);
        (double, double)[] way = [.. lines[(next + 1)..last].Where(l => l.Length > 0).Select(l => l.Split(' ')).Select(p => (double.Parse(p[0], CultureInfo.InvariantCulture), double.Parse(p[1], CultureInfo.InvariantCulture)))];
        return (world, walls, way);
    }

    /// <summary>The place on the way after so many tiles walked, and which way that goes.</summary>
    static (double X, double Y, Heading Heading) At((double X, double Y)[] way, double gone)
    {
        for (int k = 0; ; k = (k + 1) % way.Length)
        {
            (double x, double y) = way[k];
            (double tx, double ty) = way[(k + 1) % way.Length];
            double dx = tx - x, dy = ty - y, far = Math.Sqrt(dx * dx + dy * dy);
            if (gone > far)
            {
                gone -= far;
                continue;
            }
            return (x + dx * gone / far, y + dy * gone / far, Math.Abs(dx) >= Math.Abs(dy) ? dx > 0 ? Heading.East : Heading.West : dy > 0 ? Heading.South : Heading.North);
        }
    }

    [Test]
    public static void TheBearerForMockUps()
    {
        var art = new ArtLibrary();
        foreach (Heading heading in Enum.GetValues<Heading>())
            for (int step = -1; step < FigureArt.Steps; step++)
            {
                Picture p = art.Bearing(FigureLook.Player, heading, step >= 0 ? FigurePose.Walk + step : FigurePose.Bear);
                Repo.SaveShot($"sprites/bearer-{heading}-{step + 1}.{p.OriginX}.{p.OriginY}.png", p.Colour);
                (int x, int y) = FigureArt.FlameAt(art.Figures, FigureLook.Player, heading);
                File.WriteAllText(Repo.PathOf("build", "shots", "sprites", $"flame-at-{heading}.txt"), $"{x} {y}");
            }
        for (int k = 0; k < FigureArt.FlameFrames; k++)
            foreach (int lean in new[] { -2, 0, 2 })
                Repo.SaveShot($"sprites/flame-{k}{(lean < 0 ? "w" : lean > 0 ? "e" : "")}.{FigureArt.FlameX}.{FigureArt.FlameHeight}.png", art.CarriedFlame(k, lean));
        Check.That(File.Exists(Repo.PathOf("build", "shots", "sprites", "flame-at-South.txt")), "The bearer is painted.");
    }

    /// <summary>The same room open to the sky, with grass for a floor: what the day does to its rock.</summary>
    [GpuTest]
    public static void TheSameRoomByDay(Renderer2D renderer)
    {
        (World world, string[] walls, _) = Room();
        for (int y = 0; y < walls.Length; y++)
            for (int x = 0; x < walls[y].Length; x++)
            {
                world.SetTile(TileLayer.Ground, x, y, Tiles.SkyGrass);
                world.SetTile(TileLayer.Object, x, y, Tiles.None);
            }
        foreach ((int x, int y, ushort kind) in new[] { (6, 8, Tiles.Boulder), (13, 7, Tiles.Boulder), (4, 4, Tiles.Flowers), (5, 4, Tiles.WhiteFlowers), (12, 4, Tiles.Bush), (8, 6, Tiles.TallGrass) }) world.SetTile(TileLayer.Object, x, y, kind);
        int wide = walls[0].Length * TS, high = walls.Length * TS;
        using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
        using var drawn = new WorldRenderer(world, renderer, new ArtLibrary());
        renderer.Begin(canvas);
        drawn.Draw(new View(wide, high, 1, 0, 0), 3, []);
        renderer.End();
        Repo.SaveShot("light/day.png", canvas.Read());
        Check.That(drawn.ChunksPainted > 0, "The room is seen by day.");
    }

    [GpuTest]
    public static void ATorchCarriedRoundRock(Renderer2D renderer)
    {
        (World world, string[] walls, (double X, double Y)[] way) = Room();
        int wide = walls[0].Length * TS, high = walls.Length * TS;
        double round = 0;
        for (int k = 0; k < way.Length; k++) round += Math.Sqrt(Math.Pow(way[(k + 1) % way.Length].X - way[k].X, 2) + Math.Pow(way[(k + 1) % way.Length].Y - way[k].Y, 2));
        int frames = Film.Watched ? (int)(round / Pace * Rate) : 6;
        var art = new ArtLibrary();
        using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
        using var drawn = new WorldRenderer(world, renderer, art);
        for (int f = 0; f < frames; f++)
        {
            double clock = f / (Film.Watched ? Rate : 0.6), gone = clock * Pace;
            (double tx, double ty, Heading heading) = At(way, gone);
            double x = Math.Round(tx * TS), y = Math.Round(ty * TS);
            int step = (int)(gone * 4) % FigureArt.Steps;
            Picture bears = art.Bearing(FigureLook.Player, heading, FigurePose.Walk + step);
            (int flameX, int flameY) = FigureArt.FlameAt(art.Figures, FigureLook.Player, heading);
            int lean = heading switch { Heading.East => -2, Heading.West => 2, _ => 0 };
            PixelCanvas flame = art.CarriedFlame((int)(clock * FigureArt.FlameRate) % FigureArt.FlameFrames, lean);
            renderer.Begin(canvas);
            drawn.Draw(new View(wide, high, 1, 0, 0), clock,
                [
                    new Mover { Picture = bears.Colour, Glow = bears.Glow, OriginX = bears.OriginX, OriginY = bears.OriginY, X = x, Y = y, Order = WorldRenderer.PlayerOrder, ShadowWidth = FigureArt.Shadow },
                    new Mover { Picture = flame, Glow = flame, OriginX = FigureArt.FlameX, OriginY = FigureArt.FlameHeight, X = x + flameX, Y = y, H = -flameY, Depth = y + 0.4, Order = WorldRenderer.PlayerOrder, Id = 1 },
                ],
                [new MovingLight { X = x + flameX * 0.6, Y = y - 4, Reach = 7.5, Colour = new Rgba(255, 204, 143), Strength = 0.85, HaloRadius = 26, HaloHeight = -flameY + 2 }]);
            renderer.End();
            Repo.SaveShot($"light/now/{f:0000}.png", canvas.Read());
        }
        Check.That(frames > 0, "The torch is carried round.");
    }
}
