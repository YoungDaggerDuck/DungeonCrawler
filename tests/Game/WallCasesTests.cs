// Walls in the cases docs/art/walls.md lists, drawn by the real renderer under torches: a block alone, a
// thick block, a thin wall, and tunnels one tile wide both ways. The world is the art lab's own scene of
// walls (tools/ArtLab/Subjects.cs, Walls) with torches set in it, so the sheet the owner sees and this test
// are of the same walls. The picture is saved to build/shots/walls: open it.
//
// What a wall hides and where the pointer finds it are in WorldRendererTests.cs; how it is lit, value by
// value, is in LightTests.cs. This file checks what the screen shows in each case.

using ArtLab;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Worlds;

namespace Tests.Game;

public static class WallCasesTests
{
    const int TS = World.TS;
    const int S = 3;

    // Three torches in the room of blocks, one in each tunnel, one in the room of slate.
    static readonly (int X, int Y)[] Torches = [(7, 2), (4, 7), (7, 11), (17, 2), (15, 5), (12, 7), (18, 10)];

    static World Scene()
    {
        World world = Subjects.Walls.ToWorld();
        foreach ((int x, int y) in Torches)
        {
            Check.That(!world.IsWall(x, y), $"The torch at ({x}, {y}) stands on open ground.");
            world.SetTile(TileLayer.Object, x, y, Tiles.Torch);
        }
        return world;
    }

    // The mean brightness, of 255, of a box of the picture given in art pixels of the world.
    static double Mean(PixelCanvas picture, in View view, int x, int y, int width, int height)
    {
        long sum = 0;
        for (int v = 0; v < height * view.S; v++)
        {
            for (int u = 0; u < width * view.S; u++)
            {
                Rgba c = picture.GetPixel(x * view.S - view.CamX + u, y * view.S - view.CamY + v);
                sum += c.R + c.G + c.B;
            }
        }
        return sum / (3.0 * width * height * view.S * view.S);
    }

    [GpuTest]
    public static void EveryCaseOfAWallShowsWhatItShould(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = Scene();
        var view = new View(Subjects.Walls.Width * TS * S, (Subjects.Walls.Height * TS + Look.TopRise) * S, S, 0, -Look.TopRise * S);
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        renderer.Begin(canvas);
        worldRenderer.Draw(view, 0, default);
        renderer.End();
        PixelCanvas shown = canvas.Read();
        Repo.SaveShot("walls/cases-lit.png", shown);

        // A block alone, (3, 2): its picture is from half a tile above its tile to its tile's foot.
        int bx = 3 * TS, by = 2 * TS;
        double face = Mean(shown, view, bx + 4, by + 4, 8, 8);
        // Its top is lit from the side the torch is on: the brighter of its two sides is looked at.
        double top = Math.Max(Mean(shown, view, bx + 1, by - Look.TopRise + 3, 2, 3), Mean(shown, view, bx + TS - 3, by - Look.TopRise + 3, 2, 3));
        double front = Mean(shown, view, bx + 4, by - 1, 8, 1);
        double darkest = double.MaxValue;
        for (int y = 1; y < Look.TopRise - 1; y++)
            for (int x = 3; x < TS - 3; x++)
                darkest = Math.Min(darkest, Mean(shown, view, bx + x, by - Look.TopRise + y, 1, 1));
        Check.That(face > 25, $"A block alone under a torch shows a lit face ({face:0}).");
        Check.That(top > face * 1.2, $"Above the face it shows its top, a lit surface and lighter than the face, or one could not tell the one from the other ({top:0} against the face's {face:0}),");
        Check.That(front > top * 0.8, $"bright along its front edge ({front:0}),");
        Check.That(darkest > top / 3, $"and plain, with nothing dark in it ({darkest:0}).");
        double corner = Mean(shown, view, bx, by - Look.TopRise, 1, 1), floorBeside = Mean(shown, view, bx - 3, by - Look.TopRise, 2, 1);
        Check.That(Math.Abs(corner - floorBeside) < floorBeside / 3 + 4, $"Its shoulders are round: at the corner of its top the floor behind it shows ({corner:0} against the floor's {floorBeside:0}).");

        // A thick block, (5..6, 4..5): the middle of its top is where its four walls meet.
        double thickFace = Mean(shown, view, 5 * TS + 4, 5 * TS + 4, 24, 8);
        double thickMiddle = Mean(shown, view, 6 * TS - 4, 5 * TS - Look.TopRise - 8, 8, 6);
        double thickRim = Mean(shown, view, 5 * TS + 4, 4 * TS - Look.TopRise + 2, 24, 1);
        Check.That(thickFace > 25, $"A thick block shows a lit face along its south side ({thickFace:0}).");
        Check.That(thickRim > 15, $"Its top has a lit rim along its far edge ({thickRim:0}).");
        Check.That(thickMiddle < 12, $"The middle of its top, more than half a tile from every edge, is dark, however lit the room ({thickMiddle:0}).");

        // A thin wall running north to south, (2, 6..8): the top of (2, 7) is drawn half a tile up.
        int ty = 7 * TS - Look.TopRise + 5;
        double east = Mean(shown, view, 2 * TS + 13, ty, 2, 6), inside = Mean(shown, view, 2 * TS + 9, ty, 2, 6);
        Check.That(east > 20, $"A thin wall's top is lit along the side the torch is on ({east:0}).");
        Check.That(inside > east / 3, $"It is seen half a tile in from that side, which is all the way to its middle ({inside:0} against {east:0}).");

        // A tunnel running east to west, one tile high: row 2, with (12, 3) south of it.
        double far = Mean(shown, view, 12 * TS + 4, 2 * TS + 2, 8, 4);
        double near = Mean(shown, view, 12 * TS + 4, 2 * TS + 10, 8, 5);
        double beyond = Mean(shown, view, 12 * TS + 4, 3 * TS + 4, 8, 3);
        double north = Mean(shown, view, 12 * TS + 4, 1 * TS + 4, 8, 8);
        Check.That(far > 20, $"In a tunnel running east to west the far half of the floor shows, lit ({far:0}).");
        Check.That(north > 12, $"The wall north of it shows its face ({north:0}).");
        Check.That(near > 15, $"The near half of the floor is behind the top of the wall south of it, seen half a tile in and lit from the tunnel ({near:0}),");
        Check.That(beyond < 6, $"and past that the top is dark ({beyond:0}).");

        // A tunnel running north to south, one tile wide: column 15, rows 3 to 6.
        double upper = Mean(shown, view, 15 * TS + 5, 4 * TS + 2, 6, 4), lower = Mean(shown, view, 15 * TS + 5, 4 * TS + 10, 6, 4);
        Check.That(upper > 30 && lower > 30, $"In a tunnel running north to south the whole floor shows, lit ({upper:0} and {lower:0}).");
        double westRim = Mean(shown, view, 14 * TS + 11, 4 * TS + 2, 4, 4), westDeep = Mean(shown, view, 14 * TS, 4 * TS + 2, 3, 4);
        Check.That(westRim > 15, $"The top of the wall beside it is seen half a tile in, lit from the tunnel ({westRim:0}),");
        Check.That(westDeep < 6, $"and is dark beyond that ({westDeep:0}).");
    }
}
