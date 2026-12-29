// Round the blind lake, as a frame shows it (decision 0221; Scene.cs is the hub; its water is OpenWater.Lights.cs): whoever walks at its edge wakes it a step at a time, and the light weed on its shores and wherever else somebody has set it; drops that fall from the roof; the float that comes down in it, and what comes up on the line.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba LakeLight = new(96, 214, 226);
    static readonly Rgba[] LakeSparks = [Rgba.Hex("#a2f4e4"), Rgba.Hex("#eefff6"), Rgba.Hex("#4fcfd0")];

    /// <summary>How fast the light goes from weed to weed, in pixels a second; how far; and how long one that has woken takes to go to sleep.</summary>
    const double WeedRuns = 74, WeedReach = 86, WeedLasts = 1.9;

    // The last steps, whoever's: where and when. A ring, so that nothing is made as somebody walks.
    readonly (double X, double Y, double At)[] lakeSteps = new (double, double, double)[24];
    int lakeStep;
    double steppedX = double.NaN, steppedY;

    void AttachLake(GameSession session)
    {
        for (int k = 0; k < lakeSteps.Length; k++) lakeSteps[k].At = -99;
        session.Angling.Told += (moment, x, y) =>
        {
            if (LakeAt(x, y) is not { } water) return;
            switch (moment)
            {
                case AngleMoment.Falls: water.Stirs(x, y, 2.8, 1.15); break;
                case AngleMoment.Dips: water.Wake(x, y, 0.8, 9); break;
                case AngleMoment.Under or AngleMoment.Struck: water.Stirs(x, y, 3.2, 1.2); break;
            }
            StepsAt(x, y, session.Clock);
        };
    }

    OpenWater? LakeAt(double x, double y)
    {
        for (int w = 0; w < Waters.Count; w++)
            if (Waters[w].Kind == Tiles.BlindWater && Waters[w].Ready && Waters[w].Wet(x, y)) return Waters[w];
        return null;
    }

    void StepsAt(double x, double y, double now)
    {
        lakeSteps[lakeStep] = (x, y, now);
        lakeStep = (lakeStep + 1) % lakeSteps.Length;
    }

    /// <summary>How much of a weed's light is seen just now, by its tile: a ring that runs out from each step wakes it as it comes by, less the farther it has come; and it is never quite dark.</summary>
    double WeedGlow(int tx, int ty)
    {
        double x = (tx + 0.5) * World.TS, y = (ty + 0.7) * World.TS, now = lakeNow, most = 0.20 + 0.10 * Math.Sin(now * 0.9 + tx * 1.3 + ty * 0.7);
        for (int k = 0; k < lakeSteps.Length; k++)
        {
            (double sx, double sy, double at) = lakeSteps[k];
            double gone = now - at;
            if (gone is < 0 or > WeedReach / WeedRuns + WeedLasts) continue;
            double dx = sx - x, dy = (sy - y) * 1.25, far = Math.Sqrt(dx * dx + dy * dy), since = gone - far / WeedRuns;
            if (far > WeedReach || since < 0 || since > WeedLasts) continue;
            most = Math.Max(most, (1.3 - 0.75 * far / WeedReach) * Math.Pow(1 - since / WeedLasts, 1.1));
        }
        return Math.Min(1, most);
    }

    double lakeNow;

    void AddLake(GameSession session, double clock)
    {
        lakeNow = clock;
        Temple.WeedGlow = weedGlow ??= WeedGlow;
        double feetY = PlayerY + session.Player.Body.HalfH;
        // A step each stride's length or so; and in a jump none.
        double gone = double.IsNaN(steppedX) ? 99 : Math.Abs(PlayerX - steppedX) + Math.Abs(feetY - steppedY);
        if (gone > 13)
        {
            if (gone < 60)
            {
                StepsAt(PlayerX, feetY, clock);
                WakesTheEdge(PlayerX, feetY);
            }
            (steppedX, steppedY) = (PlayerX, feetY);
        }
        for (int k = 0; k < lakeSteps.Length; k++)
        {
            double since = clock - lakeSteps[k].At;
            if (since is >= 0 and < 1.6 && (WeedNear(session, lakeSteps[k].X, lakeSteps[k].Y) || LakeAt(lakeSteps[k].X, lakeSteps[k].Y) != null))
                Lights.Add(new MovingLight { X = lakeSteps[k].X, Y = lakeSteps[k].Y, Reach = 2.2 + 1.6 * since, Colour = LakeLight, Strength = 0.40 * Math.Pow(1 - since / 1.6, 1.4) });
        }
        for (int w = 0; w < Waters.Count; w++)
        {
            OpenWater water = Waters[w];
            if (water.Kind != Tiles.BlindWater || !water.Ready) continue;
            AnglingState? line = session.Angling.State is { } st && st.Act != AngleAct.Lands && water.Wet(st.X, st.Y) ? st : null;
            water.Called = line is { Thing: not (> 0) } ? (line.X, line.Y) : null;
            // What is heavy comes along under the water with all the light it stirs.
            if (line is { Act: AngleAct.Fights } && line.Thing == Items.Sunken)
            {
                water.Wake(line.X, line.Y, 1.0, 15);
                if ((int)(clock * 6) != (int)((clock - 1 / 60.0) * 6)) water.Surface?.Press(line.X, line.Y, 1.6, 5);
                Shines_(line.X, line.Y, 3.6, LakeLight, 0.6);
            }
            foreach ((double x, double y, double at) in water.Falling)
            {
                double left = at - clock, high = 170 * left;
                if (left < 0 || Math.Abs(x - PlayerX) > seenX + 10 || Math.Abs(y - PlayerY) > seenY + 80) continue;
                for (int n = 0; n < 5; n++) Temple.Lights.Add(new TempleView.Point(Math.Round(x), Math.Round(y - high - n), LakeSparks[n == 0 ? 1 : 0], 0.75 - 0.13 * n));
            }
            foreach ((double x, double y, double bright) in water.Brights) Shines_(x, y, 2.6, LakeLight, 0.5 * bright);
        }
    }

    Func<int, int, double>? weedGlow;

    static bool WeedNear(GameSession session, double x, double y)
    {
        int tx = Num.FloorToInt(x / World.TS), ty = Num.FloorToInt(y / World.TS);
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                if (session.World.GetTile(TileLayer.Object, tx + i, ty + j) == Tiles.LightWeed) return true;
        return false;
    }

    // Somebody's foot at the edge: the water nearest to it, of eight ways, is stirred a little.
    void WakesTheEdge(double x, double y)
    {
        for (int off = 6; off <= 26; off += 5)
            for (int k = 0; k < 8; k++)
            {
                (double sin, double cos) = Math.SinCos(k * Math.PI / 4);
                double px = x + cos * off, py = y + sin * off * 0.85;
                if (LakeAt(px, py) is not { } water) continue;
                water.Stirs(px + cos * 3, py + sin * 3, 1.3, 0.85 - 0.02 * off);
                return;
            }
    }

    void Hauled(GameSession session, double x, double y)
    {
        Dust dust = Temple.Dust;
        dust.Burst(x, y - 8, 34, 90, 90, 0.7, LakeSparks, 2, 5, shines: true);
        for (int k = 0; k < 24; k++) Sparkle(x, y - 10, 24, 18, LakeSparks, 1.4);
        bursts.Add((x, y - 6, session.Clock, 8, 1.0, LakeLight));
        for (int w = 0; w < Waters.Count; w++) if (Waters[w].Kind == Tiles.BlindWater) Waters[w].SinkAgain();
    }
}
