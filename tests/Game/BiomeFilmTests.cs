// A border of the ring, played and looked at (decision 0047; engine guide §11: "for anything that moves, save frames
// and look at them in order"). The player goes by /go to open ground of mossdeep beside its border with
// cinderways, and walks over it into cinderways on open ground found by searching the tiles, every frame drawn as
// the window draws it. Crossing a border costs a frame no more than walking anywhere does: no frame paints more
// than the one strip it paints ahead, nor works out more than a dozen light stamps (decision 0051).

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;

namespace Tests.Game;

public static class BiomeFilmTests
{
    const int TS = World.TS;

    /// <summary>The most light stamps a frame of the walk may work out: glowcaps and the player's own coming into reach.</summary>
    public const int MostStamps = 12;

    // Where the film begins: open ground of mossdeep by the border with cinderways, from which there is a way on foot
    // into cinderways past the blend. Looked for where the island's lands meet round home (decision 0160), a chunk
    // apart from the inside out, in a world a fresh plan makes round each place; the first with a way wins.
    static (int X, int Y) Crossing(Plan plan)
    {
        int mossdeep = plan.Rules.IndexOf("mossdeep"), cinderways = plan.Rules.IndexOf("cinderways");
        var places = new List<(int X, int Y)>();
        for (int y = -RoundHome.Far; y <= RoundHome.Far; y += Chunk.Size)
            for (int x = -RoundHome.Far; x <= RoundHome.Far; x += Chunk.Size)
                if (plan.Map.At(x, y) is { Weight: >= 0.35 } at && at.Biome == mossdeep && at.Other == cinderways) places.Add((x, y));
        foreach ((int px, int py) in places.OrderBy(p => (long)p.X * p.X + (long)p.Y * p.Y))
        {
            if (ChunkGen.OpenNear(plan, mossdeep, px, py, 12, Commands.GoRoom) is not { } start) continue;
            var world = new World(plan.Seed);
            int cx = Num.FloorDiv(start.X, Chunk.Size), cy = Num.FloorDiv(start.Y, Chunk.Size);
            for (int j = cy - Generation.AtOnce; j <= cy + Generation.AtOnce; j++)
                for (int i = cx - Generation.AtOnce; i <= cx + Generation.AtOnce; i++)
                    world.AddChunk(ChunkGen.Make(plan, i, j));
            if (Hands.WayTo(world, start, Into(plan, cinderways), furthest: 90) != null) return start;
        }
        throw new InvalidOperationException("No border of mossdeep and cinderways has a way over it on foot near it.");
    }

    // A tile of cinderways open to feet, past the blend of the border: well into it.
    static Func<int, int, bool> Into(Plan plan, int biome) => (x, y) => plan.Map.At(x, y) is { Weight: 0 } at && at.Biome == biome;

    [GpuTest]
    public static void ABorderIsPaintedAStripAFrameAtMost(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        var hands = new Hands(NewGame.Start(1), art);
        Plan plan = hands.Session.Generation.Plan!;
        int mossdeep = plan.Rules.IndexOf("mossdeep"), cinderways = plan.Rules.IndexOf("cinderways");
        (int X, int Y) start = Crossing(plan);

        using var canvas = new GpuCanvas(renderer, Hands.Width, Hands.Height, depth: true);
        WorldRenderer? worldRenderer = null;
        var frames = new List<PixelCanvas>();
        PixelCanvas? crossing = null;
        int drawn = 0, mostTiles = 0, mostStamps = 0, mostWhere = 0, crossedAt = -1;
        void Draw(Hands h)
        {
            worldRenderer ??= new WorldRenderer(h.World, renderer, art);
            View view = h.View;
            Scene scene = h.Playing.Scene;
            renderer.Begin(canvas);
            worldRenderer.Draw(view, h.Session.Clock, scene.Movers.ToArray(), scene.Lights.ToArray(), scene.Marks.ToArray());
            h.Playing.Interface.Draw(renderer, lettering, art, h.Playing.Notices, view, h.Mouse);
            renderer.End();
            worldRenderer.PaintAhead(view, h.Player.Body.VX, h.Player.Body.VY);
            // The first frame after the jump paints the whole view; after that, walking, a strip at most.
            if (drawn++ > 0)
            {
                mostTiles = Math.Max(mostTiles, worldRenderer.TilesPainted);
                if (worldRenderer.StampsMade > mostStamps) (mostStamps, mostWhere) = (worldRenderer.StampsMade, drawn);
            }
            (int X, int Y) tile = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
            bool over = plan.Map.At(tile.X, tile.Y).Biome == cinderways;
            if (over && crossedAt < 0)
            {
                crossedAt = drawn;
                crossing = canvas.Read();
            }
            if (drawn == 1 || drawn % 20 == 0) frames.Add(canvas.Read());
        }

        hands.Say($"/go {start.X} {start.Y}");
        hands.Frame();
        (int X, int Y) landed = (Num.FloorToInt(hands.Player.Body.X / TS), Num.FloorToInt(hands.Player.Body.Y / TS));
        Check.Equal(start, landed, "/go to a place lands on the open ground of mossdeep that generation made there.");
        Check.Equal(mossdeep, plan.Map.At(landed.X, landed.Y).Biome, "In mossdeep.");

        // The way is the game's own world's, and the same in a world a fresh plan makes of the same chunks.
        List<(int X, int Y)>? way = Hands.WayTo(hands.World, landed, Into(plan, cinderways), furthest: 90);
        var fresh = new World(plan.Seed);
        var again = new Plan(plan.Seed);
        foreach (Chunk chunk in hands.World.Chunks) fresh.AddChunk(ChunkGen.Make(again, chunk.Cx, chunk.Cy));
        int steps = Hands.WayTo(fresh, landed, Into(plan, cinderways), furthest: 90)?.Count ?? -1;
        Check.That(way != null && way.Count == steps, $"The world the game made there has the way a fresh plan has ({way?.Count} steps of {steps}).");
        hands.AfterFrame = Draw;
        Draw(hands);
        bool walked = hands.Follow(way!);
        hands.For(0.5);
        hands.AfterFrame = null;
        worldRenderer?.Dispose();
        frames.Add(canvas.Read());

        (int X, int Y) end = (Num.FloorToInt(hands.Player.Body.X / TS), Num.FloorToInt(hands.Player.Body.Y / TS));
        Check.That(walked, $"The player walked the way over the border ({way!.Count} tiles), to ({end.X}, {end.Y}).");
        Check.Equal(cinderways, plan.Map.At(end.X, end.Y).Biome, "And stands in cinderways at the end.");
        Check.That(crossedAt > 0 && drawn > 60, $"Every frame of the walk was drawn ({drawn}), over the border at frame {crossedAt}.");
        Check.That(mostTiles <= WorldRenderer.AheadRows * Chunk.Size,
            $"Over the border no frame painted more than the one strip it paints ahead ({WorldRenderer.AheadRows * Chunk.Size} tiles), but one painted {mostTiles}.");
        Check.That(mostStamps <= MostStamps, $"No frame worked out more than {MostStamps} light stamps (the most was {mostStamps}, at frame {mostWhere}).");

        // A frame every third of a second in order on one sheet at half size; the first, the one over the border,
        // and the last whole.
        const int perRow = 4, gap = 6, wide = Hands.Width / 2, high = Hands.Height / 2;
        int rows = (frames.Count + perRow - 1) / perRow;
        var sheet = new PixelCanvas(perRow * (wide + gap) + gap, rows * (high + gap) + gap) { Smooth = true };
        sheet.Fill(Rgba.Hex("#2a2438"));
        for (int i = 0; i < frames.Count; i++)
            sheet.DrawImage(frames[i], gap + i % perRow * (wide + gap), gap + i / perRow * (high + gap), wide, high);
        Repo.SaveShot("world/border-film.png", sheet);
        Repo.SaveShot("world/border-1-mossdeep.png", frames[0]);
        if (crossing != null) Repo.SaveShot("world/border-2-crossing.png", crossing);
        Repo.SaveShot("world/border-3-cinderways.png", frames[^1]);
    }
}
