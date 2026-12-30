// Stones that sink (Sites.cs is the hub; decision 0230): basalt that stands in scalding water, a tile each. Whoever steps on one has not long: it shakes, and goes down under them, and after a while it is up again. Whoever is still on it is in the water, and out of it again at the nearest bank, wetter and a little worse off.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>For how long one bears somebody; and how long after that it is up again, in seconds; and what it costs to go down with it.</summary>
    public const double BearsFor = 0.75, UpAfter = 6, SinksCosts = 10;

    readonly List<SiteStep> stepped = [];

    /// <summary>The stones that have been stepped on and are not up again yet, each with for how long.</summary>
    public IReadOnlyList<SiteStep> Stepped => stepped;

    void StepStones(double dt)
    {
        Player p = s.Player;
        int px = Num.FloorToInt(p.Body.X / TS), py = Num.FloorToInt((p.Body.Y + p.Body.HalfH - 2) / TS);
        bool on = p.Alive && !p.Airborne && s.World.GetTile(TileLayer.Ground, px, py) == Tiles.BasaltStep;
        if (on && !Went(px, py) && s.World.GetTile(TileLayer.Object, px, py) == Tiles.None)
        {
            stepped.Add(new SiteStep(px, py, 0));
            s.Sounds.At(Cues.StoneShakes, (px + 0.5) * TS, (py + 1) * TS);
            Tell(SiteMoment.StoneShakes, (px + 0.5) * TS, (py + 1) * TS);
        }
        for (int k = stepped.Count - 1; k >= 0; k--)
        {
            SiteStep was = stepped[k], now = was with { For = was.For + dt };
            stepped[k] = now;
            double fx = (now.X + 0.5) * TS, fy = (now.Y + 1) * TS;
            if (was.For < BearsFor && now.For >= BearsFor)
            {
                s.World.SetTile(TileLayer.Object, now.X, now.Y, Tiles.BasaltStepDown);
                s.Sounds.At(Cues.StoneSinks, fx, fy);
                Tell(SiteMoment.StoneSinks, fx, fy);
            }
            // Whoever is on it goes down with it.
            if (now.For >= BearsFor && now.For < UpAfter && on && now.X == px && now.Y == py && !p.IsGoing && Bank(p.Body.X, p.Body.Y) is { } bank && s.Fighting.Land(p, new Hit(SinksCosts, 0, 0, null, Slight: true)) | p.Washed(bank.X, bank.Y))
            {
                s.Sounds.At(Cues.WashedOut, fx, fy);
                Tell(SiteMoment.WashesOut, fx, fy);
            }
            if (now.For < BearsFor + UpAfter) continue;
            if (s.World.GetTile(TileLayer.Object, now.X, now.Y) == Tiles.BasaltStepDown) s.World.SetTile(TileLayer.Object, now.X, now.Y, Tiles.None);
            s.Sounds.At(Cues.StoneRises, fx, fy);
            Tell(SiteMoment.StoneRises, fx, fy);
            stepped.RemoveAt(k);
        }
    }

    // Whether somebody has stepped on a stone, and it is not up again yet.
    bool Went(int x, int y)
    {
        for (int k = 0; k < stepped.Count; k++) if (stepped[k].X == x && stepped[k].Y == y) return true;
        return false;
    }

    // The nearest ground that is none of these stones, round about: where one is washed to.
    (double X, double Y)? Bank(double x, double y)
    {
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        (double X, double Y)? best = null;
        double least = double.MaxValue;
        for (int j = ty - 9; j <= ty + 9; j++)
            for (int i = tx - 9; i <= tx + 9; i++)
            {
                double cx = (i + 0.5) * TS, cy = (j + 0.5) * TS, far = (cx - x) * (cx - x) + (cy - y) * (cy - y);
                if (far >= least || s.World.GetTile(TileLayer.Ground, i, j) == Tiles.BasaltStep || !Wayfinding.Open(s.World, i, j) || s.Player.Body.Overlaps(s.World, cx, cy)) continue;
                (least, best) = (far, (cx, cy));
            }
        return best;
    }
}
