// What lives on the shore of the hidden beach (decision 0130, tools/mockups/cove.py; Scene.cs is the hub): a crab that goes sideways to and fro just above the waves, and out of the way of whoever comes; and, the first time somebody walks near,
// three small turtles that come up out of the sand one after another and make for the water, and swim off. They are the client's, as the birds are (decision 0101): they decide nothing, and nothing of them is saved.

using Engine;
using Game.Art;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How near somebody comes before the turtles do, in pixels; how fast they go; and how long until there are more.
    const double TurtlesNear = 110, TurtlePace = 9, TurtlesAgain = 240;

    // The life of the one shore near the player: whose it is, the crab, and the turtles' nest.
    OpenWater? shoreOf;
    double crabX, crabFast, crabWay = 1, beachClock = double.NaN;
    double nestX, nestY, hatchedAt = double.NegativeInfinity;

    static readonly Lazy<Picture[]> Crabs = new(() => [.. BeachDrawings.Crab.Select(Small)]), Turtles = new(() => [.. BeachDrawings.Turtle.Select(Small)]);

    static Picture Small(Drawing d) => new(d.Colour(), d.OriginX, d.OriginY);

    void AddShoreLife(GameSession session, double clock)
    {
        OpenWater? sea = null;
        foreach (OpenWater water in Waters) if (water.Ready && water.HasSurf) sea = water;
        if (sea == null)
        {
            shoreOf = null;
            return;
        }
        double dt = double.IsNaN(beachClock) || clock - beachClock is < 0 or > 0.5 ? 0 : clock - beachClock;
        beachClock = clock;
        if (sea != shoreOf)
        {
            shoreOf = sea;
            (crabX, crabFast) = (sea.Left + sea.Wide * 0.42, 0);
            hatchedAt = double.NegativeInfinity;
            // The nest: some way up the sand, east of the middle, where nothing stands.
            (nestX, nestY) = (double.NaN, 0);
            for (int k = 0; k < 40 && double.IsNaN(nestX); k++)
            {
                double x = sea.Left + sea.Wide * (0.66 + 0.004 * k), y = Shore(sea, x) - 38;
                int tx = (int)(x / World.TS), ty = (int)(y / World.TS);
                bool bare = true;
                for (int j = 0; j < 4; j++) bare &= session.World.GetTile(Game.Content.TileLayer.Object, tx, ty + j) == Game.Content.Tiles.None && !session.World.IsWall(tx, ty + j);
                if (bare) (nestX, nestY) = (x, y);
            }
        }
        // The crab: to and fro, at rest now and then; from somebody near it runs.
        double gapX = crabX - PlayerX, gapY = Shore(sea, crabX) - 10 - PlayerY;
        bool runs = Math.Abs(gapX) < 44 && Math.Abs(gapY) < 40;
        if (runs) crabWay = gapX >= 0 ? 1 : -1;
        else if (crabX < sea.Left + sea.Wide * 0.22) crabWay = 1;
        else if (crabX > sea.Left + sea.Wide * 0.62) crabWay = -1;
        double wants = runs ? 62 : Math.Sin(clock * 0.55) + 0.6 * Math.Sin(clock * 1.7) > 0.1 ? 14 : 0;
        crabFast += (wants - crabFast) * Math.Min(1, dt * 6);
        crabX = Math.Clamp(crabX + crabWay * crabFast * dt, sea.Left + 40, sea.Left + sea.Wide - 40);
        Picture crab = Crabs.Value[crabFast > 4 ? (int)(clock * (runs ? 16 : 8)) & 1 : 0];
        Movers.Add(new Mover { Picture = crab.Colour, OriginX = crab.OriginX, OriginY = crab.OriginY, X = crabX, Y = Shore(sea, crabX) - 5 - Math.Max(0, sea.Reaches(crabX)), Order = 3, Id = 3_000_000, ShadowWidth = 7 });

        if (double.IsNaN(nestX)) return;
        if (clock - hatchedAt > TurtlesAgain && Math.Abs(nestX - PlayerX) < TurtlesNear && Math.Abs(nestY - PlayerY) < TurtlesNear && Math.Abs(nestX - PlayerX) + Math.Abs(nestY - PlayerY) > 24) hatchedAt = clock;
        for (int k = 0; k < 3; k++)
        {
            double u = clock - hatchedAt - 0.8 * k;
            if (u is < 0 or > 60) continue;
            double y = nestY + 4 * (k % 2) + u * TurtlePace, x = nestX + 14 * (k - 1) + 1.2 * Math.Sin(y / 4);
            float up = sea.Up(x, y);
            if (up < -34) continue;
            bool swims = up < sea.Reaches(x) - 3;
            Picture turtle = Turtles.Value[(int)(clock * (swims ? 3 : 5) + k) & 1];
            if (swims && dt > 0 && waterChance.Below(9) == 0) sea.Surface!.Press(x, y, 0.10, 3);
            Movers.Add(new Mover { Picture = turtle.Colour, OriginX = turtle.OriginX, OriginY = turtle.OriginY, X = x, Y = y + 4, Order = 3, Id = 3_000_001 + k, ShadowWidth = swims ? 0 : 5 });
        }
    }

    // Where the sea begins, down a column of its shore.
    static double Shore(OpenWater sea, double x)
    {
        for (int y = sea.Top + 2; y < sea.Top + sea.High; y++) if (sea.Up(x, y) <= 0) return y;
        return sea.Top + sea.High;
    }
}
