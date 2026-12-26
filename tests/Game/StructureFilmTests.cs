// Structures, played and looked at (decisions 0052 to 0054; engine guide §11: "for anything that moves, save frames
// and look at them in order"). The player goes by /go to a warren of cinderways, looks at it from the clearing before
// its door, and walks from where /go stands them to the room furthest in; then to a gate, walks its hall to two steps short of the seal, breaks the seal (as the next pick will), and goes
// out along its way through the rimstone into the ring. Every frame is drawn as the window draws it, and none paints
// more than the strip it paints ahead or works out more than a dozen light stamps (decision 0051).

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;

namespace Tests.Game;

public static class StructureFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void AWarrenAndAGateArePaintedAStripAFrameAtMost(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        var hands = new Hands(NewGame.Start(1), art);
        Plan plan = hands.Session.Generation.Plan!;

        using var canvas = new GpuCanvas(renderer, Hands.Width, Hands.Height, depth: true);
        WorldRenderer? worldRenderer = null;
        var frames = new List<PixelCanvas>();
        int drawn = 0, sinceJump = 0, mostTiles = 0, mostStamps = 0;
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
            // The first frame after a jump paints the whole view; after that, walking, a strip at most.
            drawn++;
            if (sinceJump++ > 0)
            {
                mostTiles = Math.Max(mostTiles, worldRenderer.TilesPainted);
                mostStamps = Math.Max(mostStamps, worldRenderer.StampsMade);
            }
            if (sinceJump == 1 || drawn % 20 == 0) frames.Add(canvas.Read());
        }
        (int X, int Y) Tile() => (Num.FloorToInt(hands.Player.Body.X / TS), Num.FloorToInt(hands.Player.Body.Y / TS));

        // A warren: from where /go stands the player to the furthest of its rooms' places for a creature.
        hands.Say("/go warren");
        hands.Frame();
        Laid warren = plan.PlacedIn(Tile().X, Tile().Y, Tile().X, Tile().Y).Single(l => l.Kind == plan.Structures.IndexOf("warren"));
        Check.Equal(warren.Go, Tile(), "/go warren stands the player where the warren stands them.");
        // First a look at it from the clearing before its door; then back to where /go stood the player.
        (int X, int Y) clearing = warren.Doors[0].Out(Clearing.Step);
        hands.Player.StandAt((clearing.X + 0.5) * TS, (clearing.Y + 0.5) * TS);
        hands.For(1.5); // the camera comes after the player before anything is drawn
        Draw(hands);
        Check.That(Hands.WayTo(hands.World, clearing, (x, y) => (x, y) == warren.Go, furthest: 300) != null, "From the clearing before its door the warren is walked into.");
        hands.Player.StandAt((warren.Go.X + 0.5) * TS, (warren.Go.Y + 0.5) * TS);
        hands.For(1.5);
        sinceJump = 0;
        (int X, int Y) furthest = warren.Creatures.OrderByDescending(c => Nearest.Far(c.X, c.Y, warren.Go.X, warren.Go.Y)).First();
        List<(int X, int Y)>? way = Hands.WayTo(hands.World, warren.Go, (x, y) => (x, y) == furthest, furthest: 200);
        Check.That(way != null && way.Count > 6, $"The warren's rooms are joined: there is a way from its door's room to ({furthest.X}, {furthest.Y}).");
        hands.AfterFrame = Draw;
        Draw(hands);
        bool walked = hands.Follow(way!);
        hands.For(0.3);
        int warrenFrames = frames.Count;
        Check.That(walked, $"The player walked through the warren ({way!.Count} tiles) to ({Tile().X}, {Tile().Y}).");

        // A gate: from its hall to its seal, which is broken, then out along its way into the ring.
        hands.AfterFrame = null;
        hands.Say("/go gate");
        hands.Frame();
        Key key = plan.Keys.Single(k => k.Laid.Go == Tile());
        (int X, int Y) seal = (key.Outer.X, key.Outer.Y);
        for (int k = 1; key.Laid.At(seal.X, seal.Y) is not { Wall: Tiles.RimstoneWall }; k++) seal = (key.Outer.X - key.Outer.Dx * k, key.Outer.Y - key.Outer.Dy * k);
        // Two steps short of it, so that the seal is seen in the player's light, not hidden behind them.
        (int X, int Y) before = (seal.X - 2 * key.Outer.Dx, seal.Y - 2 * key.Outer.Dy);
        sinceJump = 0;
        hands.AfterFrame = Draw;
        Draw(hands);
        List<(int X, int Y)>? toSeal = Hands.WayTo(hands.World, key.Laid.Go, (x, y) => (x, y) == before, furthest: 40);
        Check.That(toSeal != null && hands.Follow(toSeal), $"The player walked the gate's hall to its seal ({before.X}, {before.Y}).");
        hands.For(0.3);
        PixelCanvas sealed_ = canvas.Read();
        // Then up to it, a step short.
        (int X, int Y) beside = (seal.X - key.Outer.Dx, seal.Y - key.Outer.Dy);
        List<(int X, int Y)>? toBeside = Hands.WayTo(hands.World, before, (x, y) => (x, y) == beside, furthest: 10);
        Check.That(toBeside != null && hands.Follow(toBeside), $"The player walked up to the seal ({beside.X}, {beside.Y}).");
        Check.Equal(Tiles.RimstoneWall, hands.World.GetTile(TileLayer.Wall, seal.X, seal.Y), "The seal is rimstone.");
        hands.World.SetTile(TileLayer.Wall, seal.X, seal.Y, Tiles.None);
        List<(int X, int Y)>? outWay = Hands.WayTo(hands.World, Tile(), (x, y) => (x, y) == key.End, furthest: 120);
        Check.That(outWay != null, "With the seal broken, the gate's way leads through the band to its end in the ring.");
        bool through = hands.Follow(outWay!);
        hands.For(0.5);
        hands.AfterFrame = null;
        worldRenderer?.Dispose();
        frames.Add(canvas.Read());
        Check.That(through && Plot.Ground(plan, Tile().X, Tile().Y), $"The player went out through the gate into the ring, to ({Tile().X}, {Tile().Y}).");

        // (And the tiles about one that has changed in view: the seal broken.)
        const int changed = (2 * ChunkBaker.Reach + 1) * (2 * ChunkBaker.Reach + 1);
        Check.That(mostTiles <= WorldRenderer.AheadRows * Chunk.Size + changed,
            $"No frame of the walks painted more than the one strip it paints ahead ({WorldRenderer.AheadRows * Chunk.Size} tiles) and what a change makes ({changed}), but one painted {mostTiles}.");
        Check.That(mostStamps <= BiomeFilmTests.MostStamps, $"No frame worked out more than {BiomeFilmTests.MostStamps} light stamps (the most was {mostStamps}).");

        // A frame every third of a second in order, on two sheets at half size; and the moments whole.
        void Sheet(string name, IReadOnlyList<PixelCanvas> shown)
        {
            const int perRow = 4, gap = 6, wide = Hands.Width / 2, high = Hands.Height / 2;
            int rows = (shown.Count + perRow - 1) / perRow;
            var sheet = new PixelCanvas(perRow * (wide + gap) + gap, rows * (high + gap) + gap) { Smooth = true };
            sheet.Fill(Rgba.Hex("#2a2438"));
            for (int i = 0; i < shown.Count; i++)
                sheet.DrawImage(shown[i], gap + i % perRow * (wide + gap), gap + i / perRow * (high + gap), wide, high);
            Repo.SaveShot(name, sheet);
        }
        Sheet("structures/warren-film.png", frames.Take(warrenFrames).ToList());
        Sheet("structures/gate-film.png", frames.Skip(warrenFrames).ToList());
        Repo.SaveShot("structures/warren-1-door.png", frames[0]);
        Repo.SaveShot("structures/warren-2-in.png", frames[warrenFrames - 1]);
        Repo.SaveShot("structures/gate-1-hall.png", frames[warrenFrames]);
        Repo.SaveShot("structures/gate-2-seal.png", sealed_);
        Repo.SaveShot("structures/gate-3-ring.png", frames[^1]);
    }
}
