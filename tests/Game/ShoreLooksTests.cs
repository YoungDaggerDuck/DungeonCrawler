// The finds of the shore as the game draws them (decision 0168): each on the game's own beach, a chest at every step of its lid, a clam open, a chest that sank seen through the water, the lamps, boards of driftwood, and the captain's hat, the jelly and the needle on the explorer. Saved to build/shots/shore/ to be looked at. The rules are ShoreTests.cs.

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

public static class ShoreLooksTests
{
    const int TS = World.TS;

    internal static void Put(World w, int x, int y, ushort tile, byte state = 0)
    {
        w.SetTile(TileLayer.Object, x, y, tile, state);
        if (Finds.Of(tile) is not { Wide: > 1 } kind) return;
        int west = x - Washed.Lead(kind.Wide);
        for (int i = 0; i < kind.Wide; i++)
            if (west + i != x) w.SetTile(TileLayer.Object, west + i, y, Tiles.FindSide, (byte)(Tiles.SideMiddle + west + i - x));
    }

    // The player on the south shore of seed 1, the sand about them swept.
    internal static Hands OnTheBeach(ArtLibrary art, out int px, out int py)
    {
        var h = new Hands(NewGame.Start(1), art);
        h.Session.Spawning.Quiet = true;
        h.Say("/go -105 1000").For(2.5);
        (px, py) = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        for (int y = py - 14; y <= py + 14; y++)
            for (int x = px - 24; x <= px + 24; x++)
                if (h.World.GetTile(TileLayer.Object, x, y) is not (Tiles.None or Tiles.SeaRock or Tiles.SeaCragWest or Tiles.SeaCragEast)) h.World.SetTile(TileLayer.Object, x, y, Tiles.None);
        return h;
    }

    [GpuTest]
    public static void EveryFindLiesOnTheBeachAsTheOwnerChoseIt(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        Hands h = OnTheBeach(art, out int px, out int py);
        World w = h.World;
        int x = px - 13;
        foreach (ushort t in (ushort[])[Tiles.SeaChest, Tiles.CaptainsChest, Tiles.SeaCask, Tiles.LetterBottle, Tiles.BuriedCross, Tiles.GreatShell]) { Put(w, x, py - 5, t); x += 5; }
        x = px - 12;
        foreach (ushort t in (ushort[])[Tiles.NetFloats, Tiles.OldAnchor, Tiles.Driftlog, Tiles.OldBoat]) { Put(w, x, py - 1, t); x += 7; }
        // Out in the shallows, where there are two tiles of them each way: the clams, with their pearls and without.
        ushort[] wet = [Tiles.CoralClam, Tiles.CoralClamBare, Tiles.VioletClam, Tiles.VioletClamBare];
        (int X, int Y)[] at = [.. Enumerable.Range(-13, 28).SelectMany(ox => Enumerable.Range(1, 8).Select(oy => (X: px + ox, Y: py + oy))).Where(t => Enumerable.Range(-1, 3).All(a => Enumerable.Range(-1, 3).All(b => w.GetTile(TileLayer.Ground, t.X + a, t.Y + b) == Tiles.SeaShallows && w.GetTile(TileLayer.Object, t.X + a, t.Y + b) == Tiles.None)))];
        Check.That(at.Length > 0, "There is room in the shallows.");
        int laid = 0;
        for (int k = 0; k < at.Length && laid < wet.Length; k++)
            if (Enumerable.Range(0, laid).All(n => Math.Abs(at[k].X - spots[n]) >= 5)) { spots[laid] = at[k].X; Put(w, at[k].X, at[k].Y, wet[laid++]); }
        Check.Equal(wet.Length, laid, "Each of them has its place in the shallows.");
        (int cx, int cy) = at.First(t => w.GetTile(TileLayer.Object, t.X, t.Y) == Tiles.VioletClam);
        h.For(3);
        Check.That(h.Until(() => Finds.Openness(h.Session.Clock, cx, cy) > 0.98, 60), "The clam opens.");
        using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "shore"));
        PixelCanvas all = shots.Save("01-all-of-them", pointer: false);

        // The pearl's light: the water beside an open clam is paler than the same water with the clam shut.
        double Light(PixelCanvas p) { double sum = 0; int n = 0; View v = h.View; for (int oy = -3; oy <= 3; oy++) for (int ox = 14; ox <= 19; ox++) { Rgba c = p.GetPixel(v.TileX(cx) + (8 + ox) * v.S, v.TileY(cy + 1) + (oy - 10) * v.S); sum += c.R + c.G + c.B; n++; } return sum / n / 3; }
        double open = Light(all);
        Check.That(h.Until(() => Finds.Openness(h.Session.Clock, cx, cy) < 0.02, 60), "And shuts.");
        double shut = Light(shots.Save("02-the-clams-shut", pointer: false));
        Check.That(open > shut + 5, $"A pearl lights the water about its clam ({open:0} open, {shut:0} shut).");
    }

    static readonly int[] spots = new int[4];
}
